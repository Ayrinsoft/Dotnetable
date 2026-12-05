using Dotnetable.Application.DTOs;
using Dotnetable.Application.Financial;
using Dotnetable.Application.Interfaces;
using Dotnetable.Domain.Entities;
using Dotnetable.Domain.Enums;
using Dotnetable.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Dotnetable.Infrastructure.Services;

/// <summary>
/// Builds balanced journals from L1 without double-counting revenue.
/// Cash-basis sale: Dr Cash · Cr Sales/Shipping/Markup/Tax.
/// Inventory COGS is projected only from <see cref="FinancialTransactionTypes.InventoryCogs"/>
/// (stock-out / return) so GL inventory matches the warehouse book.
/// </summary>
public class GlProjector : IGlProjector
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;
    private readonly IChartOfAccountService _coa;
    private readonly IJournalService _journals;
    private readonly ILogger<GlProjector> _logger;
    private readonly IAdminNotificationService? _notifications;

    public GlProjector(
        IDbContextFactory<AppDbContext> contextFactory, IChartOfAccountService coa, IJournalService journals, ILogger<GlProjector> logger,
        IAdminNotificationService? notifications = null)
    {
        _contextFactory = contextFactory;
        _coa = coa;
        _journals = journals;
        _logger = logger;
        _notifications = notifications;
    }

    public async Task ProjectEventGroupAsync(int websiteId, Guid eventGroupId, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        await _coa.EnsureSeededAsync(websiteId, ct);
        var sourceKey = $"L1:{eventGroupId:N}";
        if (await _context.JournalEntries.AnyAsync(j => j.WebsiteID == websiteId && j.SourceKey == sourceKey, ct))
            return;

        var rows = await _context.FinancialLedgerEntries.AsNoTracking()
            .Where(e => e.WebsiteID == websiteId && e.EventGroupId == eventGroupId && e.IsCurrent)
            .ToListAsync(ct);
        if (rows.Count == 0) return;

        var accounts = await _context.ChartOfAccounts.AsNoTracking()
            .Where(a => a.WebsiteID == websiteId && a.IsSystem)
            .ToDictionaryAsync(a => a.Code, a => a.ChartOfAccountID, StringComparer.OrdinalIgnoreCase, ct);

        int Acc(GlAccount account) => accounts.TryGetValue(account.Code(), out var id) ? id : 0;

        var cash = Acc(GlAccount.Cash);
        var bank = Acc(GlAccount.Bank);
        var inventory = Acc(GlAccount.Inventory);
        var taxPay = Acc(GlAccount.VatPayable);
        var sales = Acc(GlAccount.Sales);
        var shippingInc = Acc(GlAccount.ShippingIncome);
        var markupInc = Acc(GlAccount.MarkupIncome);
        var otherInc = Acc(GlAccount.OtherIncome);
        var cogs = Acc(GlAccount.Cogs);
        var refunds = Acc(GlAccount.RefundsAndDiscounts);
        var vendorExp = Acc(GlAccount.VendorSettlements);
        var ap = Acc(GlAccount.AccountsPayable);
        var ar = Acc(GlAccount.AccountsReceivable);
        var deposits = Acc(GlAccount.CustomerDeposits);
        var gatewayExp = Acc(GlAccount.GatewayFees);
        var opEx = Acc(GlAccount.OperatingExpenses);
        var contractIncome = Acc(GlAccount.AgencyContractIncome);
        var contractFinancing = Acc(GlAccount.AgencyFinancingIncome);
        var contractCostAcc = Acc(GlAccount.AgencyContractCost);

        if (cash == 0 || sales == 0)
        {
            _logger.LogWarning("GL seed incomplete for website {WebsiteId}", websiteId);
            return;
        }

        var lines = new List<JournalLineDto>();
        decimal Sum(string type) => rows.Where(r => r.TransactionType == type).Sum(r => r.Amount);

        var paymentIds = rows.Where(r => r.PaymentID is int).Select(r => r.PaymentID!.Value).Distinct().ToList();
        var paymentRows = paymentIds.Count == 0
            ? new Dictionary<int, Payment>()
            : await _context.Payments.AsNoTracking().Where(p => paymentIds.Contains(p.PaymentID)).ToDictionaryAsync(p => p.PaymentID, ct);

        int AssetFor(int? paymentId, string? meta)
        {
            if (meta != null && meta.Contains("\"asset\":\"wallet\"", StringComparison.Ordinal)) return deposits > 0 ? deposits : cash;
            if (meta != null && meta.Contains("\"asset\":\"bank\"", StringComparison.Ordinal)) return bank > 0 ? bank : cash;
            if (meta != null && meta.Contains("\"asset\":\"cash\"", StringComparison.Ordinal)) return cash;
            if (paymentId is int pid && paymentRows.TryGetValue(pid, out var payment))
            {
                if (payment.Method == (byte)PaymentMethod.Wallet || payment.ClientWalletTransactionID is not null)
                    return deposits > 0 ? deposits : cash;
                if (payment.Method is (byte)PaymentMethod.BankTransfer or (byte)PaymentMethod.OnlineGateway || payment.BankAccountID is not null)
                    return bank > 0 ? bank : cash;
            }
            return cash;
        }

        void DebitAsset(int? paymentId, string? meta, decimal amount, string description)
        {
            var account = AssetFor(paymentId, meta);
            if (amount > 0 && account > 0) lines.Add(Dr(account, amount, description));
        }

        void CreditAsset(int? paymentId, string? meta, decimal amount, string description)
        {
            var account = AssetFor(paymentId, meta);
            if (amount > 0 && account > 0) lines.Add(Cr(account, amount, description));
        }

        foreach (var row in rows.Where(r => r.TransactionType is FinancialTransactionTypes.CustomerPayment or FinancialTransactionTypes.AdditionalCharge))
            DebitAsset(row.PaymentID, row.MetaJson, row.Amount, row.TransactionType == FinancialTransactionTypes.AdditionalCharge ? "Additional receipt" : "Customer receipt");

        var received = rows.Where(r => r.TransactionType is FinancialTransactionTypes.CustomerPayment or FinancialTransactionTypes.AdditionalCharge).Sum(r => r.Amount);
        var ship = Sum(FinancialTransactionTypes.OrderShipping);
        var markup = Sum(FinancialTransactionTypes.OrderMarkup);
        var revenue = Sum(FinancialTransactionTypes.OrderLineRevenue);
        var inventoryCogs = Sum(FinancialTransactionTypes.InventoryCogs);
        var inventoryCogsRev = Sum(FinancialTransactionTypes.InventoryCogsReversal);
        var tax = Sum(FinancialTransactionTypes.OrderTax);
        var discount = Sum(FinancialTransactionTypes.OrderDiscount);
        var netSales = Math.Max(0, (revenue > 0 ? revenue : received) - discount);
        if (received > 0)
        {
            var parts = new List<(int Account, decimal Amount, string Description)>();
            if (ship > 0 && shippingInc > 0) parts.Add((shippingInc, ship, "Shipping income"));
            if (markup > 0 && markupInc > 0) parts.Add((markupInc, markup, "Markup income"));
            if (tax > 0 && taxPay > 0) parts.Add((taxPay, tax, "VAT payable"));
            if (netSales > 0 && sales > 0) parts.Add((sales, netSales, "Sales"));
            var partSum = parts.Sum(p => p.Amount);
            if (partSum > received && partSum > 0)
            {
                decimal assigned = 0;
                for (var i = 0; i < parts.Count; i++)
                {
                    var share = i == parts.Count - 1
                        ? received - assigned
                        : Math.Round(parts[i].Amount * received / partSum, 4, MidpointRounding.AwayFromZero);
                    assigned += share;
                    parts[i] = (parts[i].Account, share, parts[i].Description);
                }
            }
            foreach (var part in parts.Where(p => p.Amount > 0))
                lines.Add(Cr(part.Account, part.Amount, part.Description));
            var credited = parts.Sum(p => p.Amount);
            if (received - credited > 0.0001m)
                lines.Add(Cr(otherInc > 0 ? otherInc : sales, received - credited, "Other income"));
        }

        foreach (var row in rows.Where(r => r.TransactionType == FinancialTransactionTypes.CustomerRefund))
        {
            if (refunds > 0) lines.Add(Dr(refunds, row.Amount, "Customer refund"));
            CreditAsset(row.PaymentID, row.MetaJson, row.Amount, "Refund paid");
        }

        if (inventoryCogs > 0 && cogs > 0 && inventory > 0)
        {
            lines.Add(Dr(cogs, inventoryCogs, "COGS (stock out)"));
            lines.Add(Cr(inventory, inventoryCogs, "Inventory issue"));
        }

        if (inventoryCogsRev > 0 && cogs > 0 && inventory > 0)
        {
            lines.Add(Dr(inventory, inventoryCogsRev, "Inventory return"));
            lines.Add(Cr(cogs, inventoryCogsRev, "COGS reverse"));
        }

        var inventoryReceipt = Sum(FinancialTransactionTypes.InventoryReceipt);
        if (inventoryReceipt > 0 && inventory > 0 && ap > 0)
        {
            lines.Add(Dr(inventory, inventoryReceipt, "Inventory receipt"));
            lines.Add(Cr(ap, inventoryReceipt, "Accounts payable"));
        }

        var inventoryIncrease = Sum(FinancialTransactionTypes.InventoryIncrease);
        if (inventoryIncrease > 0 && inventory > 0 && otherInc > 0)
        {
            lines.Add(Dr(inventory, inventoryIncrease, "Inventory increase"));
            lines.Add(Cr(otherInc, inventoryIncrease, "Inventory increase"));
        }

        var inventoryDecrease = Sum(FinancialTransactionTypes.InventoryDecrease);
        if (inventoryDecrease > 0 && inventory > 0 && cogs > 0)
        {
            lines.Add(Dr(cogs, inventoryDecrease, "Inventory decrease"));
            lines.Add(Cr(inventory, inventoryDecrease, "Inventory decrease"));
        }

        var productCost = Sum(FinancialTransactionTypes.ProductCost);
        if (productCost > 0 && inventoryCogs <= 0 && cogs > 0 && ap > 0)
        {
            lines.Add(Dr(cogs, productCost, "Product cost"));
            lines.Add(Cr(ap, productCost, "Product cost payable"));
        }

        var vendorAccrual = Sum(FinancialTransactionTypes.VendorSettlement);
        if (vendorAccrual > 0 && vendorExp > 0 && ap > 0)
        {
            lines.Add(Dr(vendorExp, vendorAccrual, "Vendor settlement"));
            lines.Add(Cr(ap, vendorAccrual, "Accounts payable"));
        }

        var vendorReversal = Sum(FinancialTransactionTypes.VendorSettlementReversal);
        if (vendorReversal > 0 && vendorExp > 0 && ap > 0)
        {
            lines.Add(Dr(ap, vendorReversal, "Vendor settlement reversed"));
            lines.Add(Cr(vendorExp, vendorReversal, "Vendor settlement reversed"));
        }

        foreach (var row in rows.Where(r => r.TransactionType == FinancialTransactionTypes.SettlementPaid))
        {
            if (ap > 0) lines.Add(Dr(ap, row.Amount, "Vendor settlement paid"));
            CreditAsset(null, row.MetaJson ?? "{\"asset\":\"bank\"}", row.Amount, "Bank out vendor settlement");
        }

        var returnShip = rows
            .Where(r => r.TransactionType == FinancialTransactionTypes.ReturnShipping && r.Flow == FinancialFlow.Out)
            .Sum(r => r.Amount);
        if (returnShip > 0 && opEx > 0 && cash > 0)
        {
            lines.Add(Dr(opEx, returnShip, "Return shipping"));
            lines.Add(Cr(cash, returnShip, "Cash out return shipping"));
        }

        foreach (var row in rows.Where(r => r.TransactionType == FinancialTransactionTypes.GatewayFee))
        {
            if (gatewayExp > 0) lines.Add(Dr(gatewayExp, row.Amount, "Payment gateway fee"));
            CreditAsset(row.PaymentID, row.MetaJson, row.Amount, "Gateway fee withheld");
        }

        foreach (var row in rows.Where(r => r.TransactionType == FinancialTransactionTypes.GatewayFeeReversal))
        {
            DebitAsset(row.PaymentID, row.MetaJson, row.Amount, "Gateway fee returned");
            if (gatewayExp > 0) lines.Add(Cr(gatewayExp, row.Amount, "Gateway fee reversed"));
        }

        var walletIn = Sum(FinancialTransactionTypes.WalletDeposit);
        if (walletIn > 0 && cash > 0 && deposits > 0)
        {
            lines.Add(Dr(cash, walletIn, "Wallet top-up"));
            lines.Add(Cr(deposits, walletIn, "Customer deposit"));
        }

        var walletOut = Sum(FinancialTransactionTypes.WalletWithdrawal);
        if (walletOut > 0 && deposits > 0)
        {
            lines.Add(Dr(deposits, walletOut, "Wallet withdrawal"));
            lines.Add(Cr(bank > 0 ? bank : cash, walletOut, "Wallet paid out"));
        }

        var contractRevenue = Sum(FinancialTransactionTypes.AgencyContractRevenue);
        var contractCost = Sum(FinancialTransactionTypes.AgencyContractCost);
        var contractReceipt = Sum(FinancialTransactionTypes.AgencyContractReceipt);
        var contractCostPay = Sum(FinancialTransactionTypes.AgencyContractCostPayment);
        var contractWaiver = Sum(FinancialTransactionTypes.AgencyContractWaiver);
        var contractFinancingAmt = Sum(FinancialTransactionTypes.AgencyContractFinancing);
        var contractFinancingWaiver = Sum(FinancialTransactionTypes.AgencyContractFinancingWaiver);
        var contractTax = Sum(FinancialTransactionTypes.AgencyContractTax);
        var contractTaxWaiver = Sum(FinancialTransactionTypes.AgencyContractTaxWaiver);
        if (contractRevenue > 0 && ar > 0 && contractIncome > 0)
        {
            lines.Add(Dr(ar, contractRevenue, "Agency contract receivable"));
            lines.Add(Cr(contractIncome, contractRevenue, "Agency contract income"));
        }
        if (contractCost > 0 && contractCostAcc > 0 && ap > 0)
        {
            lines.Add(Dr(contractCostAcc, contractCost, "Agency contract cost"));
            lines.Add(Cr(ap, contractCost, "Agency contract cost payable"));
        }
        if (contractReceipt > 0 && cash > 0 && ar > 0)
        {
            lines.Add(Dr(cash, contractReceipt, "Agency contract receipt"));
            lines.Add(Cr(ar, contractReceipt, "Agency contract receivable"));
        }
        if (contractCostPay > 0 && ap > 0 && cash > 0)
        {
            lines.Add(Dr(ap, contractCostPay, "Agency contract cost paid"));
            lines.Add(Cr(cash, contractCostPay, "Cash out agency contract cost"));
        }
        if (contractWaiver > 0 && contractIncome > 0 && ar > 0)
        {
            lines.Add(Dr(contractIncome, contractWaiver, "Agency contract waiver"));
            lines.Add(Cr(ar, contractWaiver, "Agency contract receivable waived"));
        }
        if (contractFinancingAmt > 0 && ar > 0 && contractFinancing > 0)
        {
            lines.Add(Dr(ar, contractFinancingAmt, "Agency contract financing receivable"));
            lines.Add(Cr(contractFinancing, contractFinancingAmt, "Agency contract financing income"));
        }
        if (contractFinancingWaiver > 0 && contractFinancing > 0 && ar > 0)
        {
            lines.Add(Dr(contractFinancing, contractFinancingWaiver, "Agency contract financing waived"));
            lines.Add(Cr(ar, contractFinancingWaiver, "Agency contract receivable waived"));
        }
        if (contractTax > 0 && ar > 0 && taxPay > 0)
        {
            lines.Add(Dr(ar, contractTax, "Agency contract tax receivable"));
            lines.Add(Cr(taxPay, contractTax, "Agency contract tax payable"));
        }
        if (contractTaxWaiver > 0 && taxPay > 0 && ar > 0)
        {
            lines.Add(Dr(taxPay, contractTaxWaiver, "Agency contract tax waived"));
            lines.Add(Cr(ar, contractTaxWaiver, "Agency contract receivable waived"));
        }

        lines = CollapseLines(lines);
        var debit = lines.Sum(l => l.Debit);
        var credit = lines.Sum(l => l.Credit);
        if (lines.Count == 0 || debit <= 0)
            return;
        if (debit != credit)
        {
            await FailAsync(websiteId, sourceKey, $"Journal does not balance (debit {debit}, credit {credit}).", ct);
            return;
        }

        var reportTax = rows.All(r => r.ReportToTax);
        var currency = rows[0].CurrencyCode;
        var date = rows.Min(r => r.OccurredDate);
        await _coa.EnsurePeriodForDateAsync(websiteId, date, ct);

        var description = $"Ledger {eventGroupId:N}";
        if (description.Length > 48)
            description = description[..48];
        var (ok, err, entry) = await _journals.CreateDraftAsync(
            websiteId, date, description, currency, reportTax, lines, null,
            "FinancialLedger", sourceKey, ct);
        if (!ok || entry is null)
        {
            await FailAsync(websiteId, sourceKey, err ?? "The journal draft was not created.", ct);
            return;
        }

        var post = await _journals.PostAsync(entry.JournalEntryID, null, ct);
        if (!post.Success)
            await FailAsync(websiteId, sourceKey, post.Error ?? "The journal was not posted.", ct);
    }

    private async Task FailAsync(int websiteId, string sourceKey, string error, CancellationToken ct)
    {
        _logger.LogWarning("GL project failed {Key}: {Error}", sourceKey, error);
        if (_notifications is null) return;
        try
        {
            await _notifications.NotifySiteAdminsAsync(
                websiteId, AdminNotificationType.AccountingBooks,
                "Journal was not posted",
                error, "/finance/journals", null, ct);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "GL failure notice was not sent for {Key}", sourceKey);
        }
    }

    public async Task ProjectLedgerEntryAsync(long financialLedgerEntryId, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        var row = await _context.FinancialLedgerEntries.AsNoTracking()
            .FirstOrDefaultAsync(e => e.FinancialLedgerEntryID == financialLedgerEntryId, ct);
        if (row is null || !row.IsCurrent) return;
        await ProjectEventGroupAsync(row.WebsiteID, row.EventGroupId, ct);
    }

    private static JournalLineDto Dr(int accountId, decimal amount, string? desc) =>
        new() { ChartOfAccountID = accountId, Debit = amount, Credit = 0, Description = desc };

    private static JournalLineDto Cr(int accountId, decimal amount, string? desc) =>
        new() { ChartOfAccountID = accountId, Debit = 0, Credit = amount, Description = desc };

    private static List<JournalLineDto> CollapseLines(List<JournalLineDto> lines) =>
        lines.Where(l => l.ChartOfAccountID > 0 && (l.Debit > 0 || l.Credit > 0))
            .GroupBy(l => l.ChartOfAccountID)
            .Select(g =>
            {
                var net = g.Sum(x => x.Debit) - g.Sum(x => x.Credit);
                return new JournalLineDto
                {
                    ChartOfAccountID = g.Key,
                    Debit = net > 0 ? net : 0,
                    Credit = net < 0 ? -net : 0,
                    Description = g.Select(x => x.Description).FirstOrDefault(d => !string.IsNullOrWhiteSpace(d)),
                };
            })
            .Where(l => l.Debit > 0 || l.Credit > 0)
            .ToList();
}
