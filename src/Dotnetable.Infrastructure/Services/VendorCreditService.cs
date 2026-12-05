using Dotnetable.Application.DTOs;
using Dotnetable.Application.Financial;
using Dotnetable.Application.Interfaces;
using Dotnetable.Domain.Entities;
using Dotnetable.Domain.Enums;
using Dotnetable.Infrastructure.Data;
using Dotnetable.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;

namespace Dotnetable.Infrastructure.Services;

public class VendorCreditService : IVendorCreditService
{
    // Contexts come from DbLease per operation: it joins an ambient transaction when one is in
    // flight and otherwise opens a short-lived context, so nothing is shared across a circuit.
    private readonly IDbContextFactory<AppDbContext> _contextFactory;

    private readonly IVendorService _vendors;
    private readonly ICurrencyConversionService _currency;
    private readonly ISupplierService _suppliers;
    private readonly ITaxService _tax;
    private readonly IFinancialLedgerService _ledger;

    public VendorCreditService(
        IDbContextFactory<AppDbContext> contextFactory,
        IVendorService vendors,
        ICurrencyConversionService currency,
        ISupplierService suppliers,
        ITaxService tax,
        IFinancialLedgerService ledger)
    {
        _contextFactory = contextFactory;
        _vendors = vendors;
        _currency = currency;
        _suppliers = suppliers;
        _tax = tax;
        _ledger = ledger;
    }

    public async Task<VendorCreditBalanceDto> GetBalanceAsync(int vendorId, CancellationToken ct = default)
    {
        await using var _lease = await DbLease.OpenAsync(_contextFactory, ct);
        var _context = _lease.Context;

        var vendor = await _context.Vendors.AsNoTracking().FirstOrDefaultAsync(v => v.VendorID == vendorId, ct)
                     ?? throw new InvalidOperationException("Vendor not found.");
        return new VendorCreditBalanceDto
        {
            VendorID = vendor.VendorID,
            AvailableCredit = vendor.AvailableCredit != 0 || vendor.AvailableCreditUsd == 0
                ? vendor.AvailableCredit
                : vendor.AvailableCreditUsd,
            AvailableCreditUsd = vendor.AvailableCreditUsd,
            CreditLimit = vendor.CreditLimit ?? vendor.CreditLimitUsd,
            CreditLimitUsd = vendor.CreditLimitUsd,
            SettlementMode = vendor.SettlementMode,
            VendorType = vendor.VendorType,
            LinkedWebsiteID = vendor.LinkedWebsiteID,
            CanExposeCatalog = _vendors.CanExposeCatalog(vendor),
        };
    }

    public async Task<(bool Success, string? Error, VendorCreditTransaction? Tx)> GrantAsync(
        int vendorId, decimal amountUsd, string? note, int? memberId, CancellationToken ct = default)
    {
        await using var _lease = await DbLease.OpenAsync(_contextFactory, ct);
        var _context = _lease.Context;

        // amountUsd param: site-currency operational amount (interface name retained).
        var amountLocal = amountUsd;
        if (amountLocal == 0) return (false, "Amount must be non-zero.", null);

        var vendor = await _context.Vendors.FirstOrDefaultAsync(v => v.VendorID == vendorId, ct);
        if (vendor is null) return (false, "Vendor not found.", null);

        var currentLocal = vendor.AvailableCredit != 0 || vendor.AvailableCreditUsd == 0
            ? vendor.AvailableCredit
            : vendor.AvailableCreditUsd;

        var afterLocal = currentLocal + amountLocal;
        if (afterLocal < 0)
            return (false, "Resulting credit balance cannot be negative.", null);

        decimal amountUsdDual;
        decimal afterUsd;
        try
        {
            amountUsdDual = await _currency.ToUsdAsync(vendor.WebsiteID, amountLocal, null, ct);
            afterUsd = await _currency.ToUsdAsync(vendor.WebsiteID, afterLocal, null, ct);
        }
        catch (InvalidOperationException)
        {
            amountUsdDual = amountLocal;
            afterUsd = afterLocal;
        }

        vendor.AvailableCredit = afterLocal;
        vendor.AvailableCreditUsd = afterUsd;

        if (vendor.CreditLimit is null || amountLocal > 0)
        {
            vendor.CreditLimit = Math.Max(vendor.CreditLimit ?? 0, afterLocal);
            vendor.CreditLimitUsd = Math.Max(vendor.CreditLimitUsd ?? 0, afterUsd);
        }

        var tx = new VendorCreditTransaction
        {
            VendorID = vendor.VendorID,
            WebsiteID = vendor.WebsiteID,
            Amount = amountLocal,
            AmountUsd = amountUsdDual,
            BalanceAfter = afterLocal,
            BalanceAfterUsd = afterUsd,
            SourceType = amountLocal > 0 ? (byte)VendorCreditSourceType.Grant : (byte)VendorCreditSourceType.Adjustment,
            Note = note,
            CreatedByMemberID = memberId,
            CreatedAt = DateTime.UtcNow,
        };
        _context.VendorCreditTransactions.Add(tx);
        await _context.SaveChangesAsync(ct);
        return (true, null, tx);
    }

    public async Task<PagedResult<VendorCreditTransaction>> GetHistoryAsync(int vendorId, GridQuery query, CancellationToken ct = default)
    {
        await using var _lease = await DbLease.OpenAsync(_contextFactory, ct);
        var _context = _lease.Context;

        var q = _context.VendorCreditTransactions.AsNoTracking()
            .Where(t => t.VendorID == vendorId);
        var total = await q.CountAsync(ct);
        var items = await q
            .ApplyOrderBy(query.OrderBy, nameof(VendorCreditTransaction.CreatedAt), fallbackDescending: true)
            .Skip(query.Skip).Take(query.Take)
            .ToListAsync(ct);
        return new PagedResult<VendorCreditTransaction> { Items = items, TotalCount = total };
    }

    public async Task SettleHostOrderAsync(int hostOrderId, CancellationToken ct = default)
    {
        await using var _lease = await DbLease.OpenAsync(_contextFactory, ct);
        var _context = _lease.Context;

        var order = await _context.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.OrderID == hostOrderId, ct);
        if (order is null) return;

        var vendorLines = order.OrderItems
            .Where(i => i.VendorID is int && i.VendorProductID is int)
            .ToList();
        if (vendorLines.Count == 0) return;

        // Already settled?
        var already = await _context.VendorCreditTransactions.AsNoTracking()
            .AnyAsync(t => t.SourceOrderItemID != null
                           && vendorLines.Select(i => i.OrderItemID).Contains(t.SourceOrderItemID.Value)
                           && t.SourceType == (byte)VendorCreditSourceType.Sale, ct);
        if (already) return;

        var vendorIds = vendorLines.Select(i => i.VendorID!.Value).Distinct().ToList();
        var vendors = await _context.Vendors
            .Where(v => vendorIds.Contains(v.VendorID))
            .ToDictionaryAsync(v => v.VendorID, ct);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        foreach (var group in vendorLines.GroupBy(i => i.VendorID!.Value))
        {
            if (!vendors.TryGetValue(group.Key, out var vendor)) continue;

            var amountLocal = group.Sum(VendorLineAmount);
            if (amountLocal < 0) amountLocal = 0;
            var amountUsd = group.Sum(VendorLineAmountUsd);
            if (amountUsd < 0) amountUsd = 0;
            if (amountUsd <= 0 && amountLocal > 0)
                amountUsd = UsdMirror(order, amountLocal);

            // Credit-mode site vendors: require and debit available credit.
            if (vendor.VendorType == (byte)VendorType.Site && vendor.SettlementMode == 1)
            {
                var availableLocal = vendor.AvailableCredit != 0 || vendor.AvailableCreditUsd == 0
                    ? vendor.AvailableCredit
                    : vendor.AvailableCreditUsd;
                if (availableLocal < amountLocal && vendor.AvailableCreditUsd < amountUsd)
                    throw new InvalidOperationException(
                        $"Insufficient inter-site credit for vendor '{vendor.Name}'. Need {amountLocal:0.####}, have {availableLocal:0.####}.");

                vendor.AvailableCredit = availableLocal - amountLocal;
                vendor.AvailableCreditUsd = Math.Max(0, vendor.AvailableCreditUsd - amountUsd);
                _context.VendorCreditTransactions.Add(new VendorCreditTransaction
                {
                    VendorID = vendor.VendorID,
                    WebsiteID = order.WebsiteID,
                    Amount = -amountLocal,
                    AmountUsd = -amountUsd,
                    BalanceAfter = vendor.AvailableCredit,
                    BalanceAfterUsd = vendor.AvailableCreditUsd,
                    SourceType = (byte)VendorCreditSourceType.Sale,
                    SourceOrderItemID = group.First().OrderItemID,
                    Note = $"Sale against host order {order.OrderNumber}",
                    CreatedAt = DateTime.UtcNow,
                });
            }
            else if (vendor.VendorType == (byte)VendorType.Site)
            {
                // Immediate mode still records a zero-impact ledger note via settlement only.
            }

            // Dual settlements: host pays source (or vendor), and source records receivable from host.
            // Inter-site linked vendors are also tax counterparties (suppliers) on the host.
            int? hostSupplierId = null;
            if (vendor.VendorType == (byte)VendorType.Site && vendor.LinkedWebsiteID is int linkedSiteIdForSupplier)
            {
                hostSupplierId = await _suppliers.EnsureLinkedWebsiteSupplierAsync(
                    order.WebsiteID, linkedSiteIdForSupplier, vendor.Name, ct);
            }

            var sourceCurrency = string.IsNullOrWhiteSpace(order.CurrencyCode)
                ? "USD"
                : order.CurrencyCode.Trim().ToUpperInvariant();
            var destCurrency = string.IsNullOrWhiteSpace(vendor.SettlementCurrencyCode)
                ? sourceCurrency
                : vendor.SettlementCurrencyCode.Trim().ToUpperInvariant();

            var hostTax = await _tax.ComputeTaxDetailedAsync(order.WebsiteID, null, null, amountLocal, 0, ct);
            var sourceNet = amountLocal;
            var sourceTaxAmt = hostTax.TaxAmount;
            var sourceGross = hostTax.PricesIncludeTax ? sourceNet : sourceNet + sourceTaxAmt;

            var fx = await ConvertPayableAsync(
                order.WebsiteID, sourceCurrency, destCurrency, sourceNet, sourceTaxAmt, sourceGross,
                amountUsd > 0 ? amountUsd : null, ct);

            var hostSettlement = new Settlement
            {
                WebsiteID = order.WebsiteID,
                TargetType = vendor.VendorType == (byte)VendorType.Site
                    ? (byte)SettlementTargetType.Website
                    : (byte)SettlementTargetType.Vendor,
                VendorID = vendor.VendorID,
                TargetWebsiteID = vendor.LinkedWebsiteID,
                SupplierID = hostSupplierId,
                PeriodFrom = today,
                PeriodTo = today,
                NetAmount = fx.DestNet,
                TaxAmount = fx.DestTax,
                TotalAmount = fx.DestGross,
                TaxRateSnapshot = hostTax.Lines.Count > 0 ? hostTax.Lines.Sum(l => l.Rate) : null,
                CurrencyCode = destCurrency,
                SourceCurrencyCode = sourceCurrency,
                SourceNetAmount = sourceNet,
                SourceTaxAmount = sourceTaxAmt,
                SourceTotalAmount = sourceGross,
                BridgeUsdAmount = fx.Usd,
                ExchangeRateToUsd = fx.RateFromPerUsd,
                ExchangeRateUsdToSettle = fx.RateToPerUsd,
                Status = 1,
                Note = $"Host order {order.OrderNumber}" +
                       (sourceCurrency != destCurrency
                           ? $" | {sourceGross:0.####} {sourceCurrency} → {fx.Usd:0.####} USD → {fx.DestGross:0.####} {destCurrency}"
                           : "") +
                       (hostTax.BreakdownJson is not null ? $" | tax:{hostTax.BreakdownJson}" : ""),
                CreatedAt = DateTime.UtcNow,
            };
            _context.Settlements.Add(hostSettlement);
            await _context.SaveChangesAsync(ct);

            foreach (var line in group)
            {
                var lineSrc = VendorLineAmount(line);
                var lineDest = sourceNet == 0 ? 0 : Math.Round(lineSrc * (fx.DestNet / sourceNet), 4, MidpointRounding.AwayFromZero);
                _context.SettlementItems.Add(new SettlementItem
                {
                    SettlementID = hostSettlement.SettlementID,
                    OrderItemID = line.OrderItemID,
                    Amount = lineDest,
                    Description = line.TitleSnapshot,
                });
            }

            try
            {
                // Vendor-visible settlement only (cost/payable) — no markup/profit.
                await _ledger.PostVendorSettlementAsync(
                    order.WebsiteID, vendor.VendorID, hostSettlement.SettlementID, order.OrderID,
                    group.First().OrderItemID, amountLocal, order.CurrencyCode, amountUsd,
                    $"Settlement for order {order.OrderNumber} → {vendor.Name}",
                    order.ReportToTax, null, ct);
            }
            catch { /* ledger optional */ }

            if (vendor.VendorType == (byte)VendorType.Site && vendor.LinkedWebsiteID is int sourceWebsiteId)
            {
                var mirrorOrderId = await CreateMirrorOrderAsync(_context, order, group.ToList(), sourceWebsiteId, vendor, ct);

                var sourceTax = await _tax.ComputeTaxDetailedAsync(sourceWebsiteId, null, null, amountLocal, 0, ct);
                var recvNet = amountLocal;
                var recvTaxAmt = sourceTax.TaxAmount;
                var recvGross = sourceTax.PricesIncludeTax ? recvNet : recvNet + recvTaxAmt;
                var recvFx = await ConvertPayableAsync(
                    order.WebsiteID, sourceCurrency, destCurrency, recvNet, recvTaxAmt, recvGross,
                    amountUsd > 0 ? amountUsd : null, ct);

                var sourceSettlement = new Settlement
                {
                    WebsiteID = sourceWebsiteId,
                    TargetType = (byte)SettlementTargetType.Website,
                    TargetWebsiteID = order.WebsiteID,
                    VendorID = null,
                    PeriodFrom = today,
                    PeriodTo = today,
                    NetAmount = recvFx.DestNet,
                    TaxAmount = recvFx.DestTax,
                    TotalAmount = recvFx.DestGross,
                    TaxRateSnapshot = sourceTax.Lines.Count > 0 ? sourceTax.Lines.Sum(l => l.Rate) : null,
                    CurrencyCode = destCurrency,
                    SourceCurrencyCode = sourceCurrency,
                    SourceNetAmount = recvNet,
                    SourceTaxAmount = recvTaxAmt,
                    SourceTotalAmount = recvGross,
                    BridgeUsdAmount = recvFx.Usd,
                    ExchangeRateToUsd = recvFx.RateFromPerUsd,
                    ExchangeRateUsdToSettle = recvFx.RateToPerUsd,
                    Status = 1,
                    Note = $"Mirror of host order {order.OrderNumber} (host site {order.WebsiteID})" +
                           (sourceTax.BreakdownJson is not null ? $" | tax:{sourceTax.BreakdownJson}" : ""),
                    CreatedAt = DateTime.UtcNow,
                };
                _context.Settlements.Add(sourceSettlement);
                await _context.SaveChangesAsync(ct);

                // Link sale ledger row to mirror order when we debited credit.
                var saleTx = await _context.VendorCreditTransactions
                    .OrderByDescending(t => t.VendorCreditTransactionID)
                    .FirstOrDefaultAsync(t => t.VendorID == vendor.VendorID
                                              && t.SourceType == (byte)VendorCreditSourceType.Sale
                                              && t.SourceOrderItemID == group.First().OrderItemID
                                              && t.MirrorOrderID == null, ct);
                if (saleTx is not null)
                    saleTx.MirrorOrderID = mirrorOrderId;

                foreach (var line in group)
                {
                    _context.SettlementItems.Add(new SettlementItem
                    {
                        SettlementID = sourceSettlement.SettlementID,
                        OrderItemID = line.OrderItemID,
                        Amount = sourceNet == 0 ? 0 : Math.Round(VendorLineAmount(line) * (recvFx.DestNet / sourceNet), 4, MidpointRounding.AwayFromZero),
                        Description = $"{line.TitleSnapshot} (from host {order.OrderNumber})",
                    });
                }
            }
        }

        await _context.SaveChangesAsync(ct);
    }

    public async Task ReverseHostOrderAsync(int hostOrderId, CancellationToken ct = default)
    {
        await using var _lease = await DbLease.OpenAsync(_contextFactory, ct);
        var _context = _lease.Context;

        var order = await _context.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.OrderID == hostOrderId, ct);
        if (order is null) return;

        var itemIds = order.OrderItems.Select(i => i.OrderItemID).ToList();
        var sales = await _context.VendorCreditTransactions
            .Where(t => t.SourceOrderItemID != null
                        && itemIds.Contains(t.SourceOrderItemID.Value)
                        && t.SourceType == (byte)VendorCreditSourceType.Sale)
            .ToListAsync(ct);

        // Avoid double refund of credit. Settlement remainder is still released below.
        var alreadyRefunded = sales.Count > 0 && await _context.VendorCreditTransactions.AsNoTracking()
            .AnyAsync(t => t.SourceOrderItemID != null
                           && itemIds.Contains(t.SourceOrderItemID.Value)
                           && t.SourceType == (byte)VendorCreditSourceType.Refund, ct);

        if (sales.Count > 0 && !alreadyRefunded)
        {
        foreach (var sale in sales)
        {
            var vendor = await _context.Vendors.FirstOrDefaultAsync(v => v.VendorID == sale.VendorID, ct);
            if (vendor is null) continue;

            var restoreLocal = sale.Amount != 0 || sale.AmountUsd == 0 ? -sale.Amount : -sale.AmountUsd;
            var restoreUsd = -sale.AmountUsd;
            vendor.AvailableCredit += restoreLocal;
            vendor.AvailableCreditUsd += restoreUsd;
            _context.VendorCreditTransactions.Add(new VendorCreditTransaction
            {
                VendorID = vendor.VendorID,
                WebsiteID = vendor.WebsiteID,
                Amount = restoreLocal,
                AmountUsd = restoreUsd,
                BalanceAfter = vendor.AvailableCredit,
                BalanceAfterUsd = vendor.AvailableCreditUsd,
                SourceType = (byte)VendorCreditSourceType.Refund,
                SourceOrderItemID = sale.SourceOrderItemID,
                MirrorOrderID = sale.MirrorOrderID,
                Note = $"Refund host order {order.OrderNumber}",
                CreatedAt = DateTime.UtcNow,
            });

            if (sale.MirrorOrderID is int mid)
            {
                var mirror = await _context.Orders.FirstOrDefaultAsync(o => o.OrderID == mid, ct);
                if (mirror is not null && mirror.Status != (byte)OrderStatus.Cancelled && mirror.Status != (byte)OrderStatus.Refunded)
                    mirror.Status = (byte)OrderStatus.Cancelled;
            }
        }
        }

        var reversals = await DropUnpaidSettlementRemaindersAsync(_context, order, itemIds, ct);
        await _context.SaveChangesAsync(ct);

        foreach (var reversal in reversals)
        {
            try { await _ledger.PostAsync(reversal, ct); }
            catch { /* ledger optional */ }
        }
    }

    /// <summary>
    /// Drops whatever is still unpaid on settlements of this order.
    /// A partial payment stays recorded; only the unpaid slice is removed.
    /// Returns accrual reversals for settlements that actually posted <see cref="FinancialTransactionTypes.VendorSettlement"/>.
    /// </summary>
    private static async Task<List<PostFinancialEntryRequest>> DropUnpaidSettlementRemaindersAsync(
        AppDbContext context, Order order, List<int> itemIds, CancellationToken ct)
    {
        var reversals = new List<PostFinancialEntryRequest>();
        if (itemIds.Count == 0) return reversals;

        var settlementIds = await context.SettlementItems
            .Where(i => i.OrderItemID != null && itemIds.Contains(i.OrderItemID.Value))
            .Select(i => i.SettlementID)
            .Distinct()
            .ToListAsync(ct);
        if (settlementIds.Count == 0) return reversals;

        var docs = await context.Settlements
            .Where(s => settlementIds.Contains(s.SettlementID)
                        && s.Status != (byte)SettlementStatus.Cancelled
                        && s.Status != (byte)SettlementStatus.Paid)
            .ToListAsync(ct);

        foreach (var doc in docs)
        {
            var obligation = SettlementMoney.Obligation(doc);
            var paid = SettlementMoney.RecognizedPaid(doc);
            var open = obligation - paid;
            if (open <= SettlementMoney.Tolerance) continue;
            var bridge = doc.BridgeUsdAmount;

            if (paid <= SettlementMoney.Tolerance)
            {
                doc.Status = (byte)SettlementStatus.Cancelled;
                AppendNote(doc, "Cancelled because the order was cancelled or refunded.");
            }
            else
            {
                var ratio = obligation <= 0 ? 0 : paid / obligation;
                doc.SourceNetAmount = SettlementMoney.Round(doc.SourceNetAmount * ratio);
                doc.SourceTaxAmount = SettlementMoney.Round(doc.SourceTaxAmount * ratio);
                doc.SourceTotalAmount = paid;
                doc.NetAmount = SettlementMoney.Round(doc.NetAmount * ratio);
                doc.TaxAmount = SettlementMoney.Round(doc.TaxAmount * ratio);
                doc.TotalAmount = SettlementMoney.Round(doc.TotalAmount * ratio);
                doc.BridgeUsdAmount = SettlementMoney.Round(doc.BridgeUsdAmount * ratio);
                doc.PaidAmount = paid;
                doc.Status = (byte)SettlementStatus.Paid;
                doc.PaidAt ??= DateTime.UtcNow;
                AppendNote(doc, "Unpaid remainder dropped because the order was cancelled or refunded.");
            }

            var accrued = await context.FinancialLedgerEntries.AsNoTracking()
                .Where(e => e.SettlementID == doc.SettlementID && e.IsCurrent
                            && e.TransactionType == FinancialTransactionTypes.VendorSettlement)
                .SumAsync(e => (decimal?)e.Amount, ct) ?? 0;
            var already = await context.FinancialLedgerEntries.AsNoTracking()
                .Where(e => e.SettlementID == doc.SettlementID && e.IsCurrent
                            && e.TransactionType == FinancialTransactionTypes.VendorSettlementReversal)
                .SumAsync(e => (decimal?)e.Amount, ct) ?? 0;
            var room = accrued - already;
            if (room <= SettlementMoney.Tolerance) continue;
            var amount = open < room ? open : room;
            var usd = obligation > 0 ? SettlementMoney.Round(bridge * amount / obligation) : 0;
            reversals.Add(new PostFinancialEntryRequest
            {
                WebsiteId = doc.WebsiteID,
                TransactionType = FinancialTransactionTypes.VendorSettlementReversal,
                Flow = FinancialFlow.Out,
                Amount = SettlementMoney.Round(amount),
                AmountUsd = usd,
                CurrencyCode = SettlementMoney.CurrencyOf(doc),
                Title = $"Settlement S-{doc.SettlementID} reversed",
                Description = $"Order {order.OrderNumber} cancelled or refunded",
                ReportToTax = order.ReportToTax,
                VendorVisible = true,
                VendorId = doc.VendorID,
                OrderId = order.OrderID,
                SettlementId = doc.SettlementID,
            });
        }

        return reversals;
    }

    private static void AppendNote(Settlement doc, string text)
    {
        var next = string.IsNullOrWhiteSpace(doc.Note) ? text : doc.Note.Trim() + " | " + text;
        doc.Note = next.Length <= 500 ? next : next[..500];
    }

    /// <summary>
    /// Creates a mirror order on the source website so both sites see a purchase.
    /// Uses a synthetic inter-site system client; buyer wallet stays on the host only.
    /// </summary>
    private async Task<int> CreateMirrorOrderAsync(AppDbContext _context, 
        Order hostOrder, List<OrderItem> lines, int sourceWebsiteId, Vendor vendor, CancellationToken ct)
    {
        var client = await GetOrCreateInterSiteClientAsync(_context, sourceWebsiteId, hostOrder.WebsiteID, ct);
        var amountLocal = lines.Sum(VendorLineAmount);
        var amountUsd = lines.Sum(VendorLineAmountUsd);
        if (amountUsd <= 0 && amountLocal > 0)
            amountUsd = UsdMirror(hostOrder, amountLocal);

        var sourceCurrency = string.IsNullOrWhiteSpace(hostOrder.CurrencyCode)
            ? "USD"
            : hostOrder.CurrencyCode.Trim().ToUpperInvariant();
        var destCurrency = string.IsNullOrWhiteSpace(vendor.SettlementCurrencyCode)
            ? sourceCurrency
            : vendor.SettlementCurrencyCode.Trim().ToUpperInvariant();

        var sourceTax = await _tax.ComputeTaxDetailedAsync(sourceWebsiteId, null, null, amountLocal, 0, ct);
        var taxLocal = sourceTax.TaxAmount;
        var grandLocal = sourceTax.PricesIncludeTax ? amountLocal : amountLocal + taxLocal;
        var fx = await ConvertPayableAsync(
            hostOrder.WebsiteID, sourceCurrency, destCurrency, amountLocal, taxLocal, grandLocal,
            amountUsd > 0 ? amountUsd : null, ct);

        var mirror = new Order
        {
            WebsiteID = sourceWebsiteId,
            OrderNumber = $"M{hostOrder.WebsiteID}-{hostOrder.OrderNumber}",
            WebsiteClientID = client.WebsiteClientID,
            Status = (byte)OrderStatus.Paid,
            CurrencyCode = destCurrency,
            ExchangeRateToUsd = fx.RateToPerUsd > 0 ? fx.RateToPerUsd : (hostOrder.ExchangeRateToUsd <= 0 ? 1 : hostOrder.ExchangeRateToUsd),
            SubTotal = fx.DestNet,
            DiscountTotal = 0,
            ShippingTotal = 0,
            TaxTotal = fx.DestTax,
            PricesIncludeTax = sourceTax.PricesIncludeTax,
            TaxBreakdownJson = sourceTax.BreakdownJson,
            GrandTotal = fx.DestGross,
            GrandTotalUsd = fx.Usd,
            AddressSnapshot = hostOrder.AddressSnapshot,
            Note = $"Inter-site sale via host order {hostOrder.OrderNumber} (vendor {vendor.Name})",
            CreatedAt = DateTime.UtcNow,
            PaidAt = DateTime.UtcNow,
        };
        _context.Orders.Add(mirror);
        await _context.SaveChangesAsync(ct);

        foreach (var line in lines)
        {
            _context.OrderItems.Add(new OrderItem
            {
                OrderID = mirror.OrderID,
                WebsiteID = sourceWebsiteId,
                SourceWebsiteID = sourceWebsiteId,
                ProductVariantID = line.ProductVariantID,
                VendorProductID = null,
                VendorID = null,
                TitleSnapshot = line.TitleSnapshot,
                SkuSnapshot = line.SkuSnapshot,
                Quantity = line.Quantity,
                UnitPrice = amountLocal == 0 ? 0 : Math.Round(VendorUnitAmount(line) * (fx.DestNet / amountLocal), 4, MidpointRounding.AwayFromZero),
                UnitPriceUsd = line.UnitPriceUsd,
                UnitCostUsd = line.UnitCostUsd,
                CatalogUnitPrice = amountLocal == 0 ? 0 : Math.Round(VendorUnitAmount(line) * (fx.DestNet / amountLocal), 4, MidpointRounding.AwayFromZero),
                UnitMarkup = 0,
                DiscountAmount = 0,
                TotalPrice = amountLocal == 0 ? 0 : Math.Round(VendorLineAmount(line) * (fx.DestNet / amountLocal), 4, MidpointRounding.AwayFromZero),
            });
        }

        _context.OrderStatusHistories.Add(new OrderStatusHistory
        {
            OrderID = mirror.OrderID,
            FromStatus = null,
            ToStatus = (byte)OrderStatus.Paid,
            Note = $"Mirror of host order {hostOrder.OrderID}",
            CreatedAt = DateTime.UtcNow,
        });

        await _context.SaveChangesAsync(ct);
        return mirror.OrderID;
    }

    private sealed record PayableFx(
        decimal DestNet, decimal DestTax, decimal DestGross, decimal Usd,
        decimal RateFromPerUsd, decimal RateToPerUsd);

    private async Task<PayableFx> ConvertPayableAsync(
        int websiteId, string sourceCurrency, string destCurrency,
        decimal sourceNet, decimal sourceTax, decimal sourceGross,
        decimal? usdHint, CancellationToken ct)
    {
        if (string.Equals(sourceCurrency, destCurrency, StringComparison.OrdinalIgnoreCase))
        {
            var ident = await _currency.ConvertViaUsdAsync(websiteId, sourceGross, sourceCurrency, destCurrency, usdHint, ct);
            return new PayableFx(sourceNet, sourceTax, sourceGross, ident.UsdAmount, ident.RateFromPerUsd, ident.RateToPerUsd);
        }

        var netQ = await _currency.ConvertViaUsdAsync(websiteId, sourceNet, sourceCurrency, destCurrency, usdHint, ct);
        var taxQ = sourceTax == 0
            ? null
            : await _currency.ConvertViaUsdAsync(websiteId, sourceTax, sourceCurrency, destCurrency, null, ct);
        var destTax = taxQ?.ToAmount ?? 0;
        var destGross = netQ.ToAmount + destTax;
        return new PayableFx(netQ.ToAmount, destTax, destGross, netQ.UsdAmount, netQ.RateFromPerUsd, netQ.RateToPerUsd);
    }

    /// <summary>Vendor payable unit in the order currency (catalog / list, excluding store markup).</summary>
    private static decimal VendorUnitAmount(OrderItem i) =>
        i.CatalogUnitPrice > 0 ? i.CatalogUnitPrice : i.UnitPrice;

    /// <summary>Vendor payable line in the order currency.</summary>
    private static decimal VendorLineAmount(OrderItem i)
    {
        var line = VendorUnitAmount(i) * i.Quantity - i.DiscountAmount;
        return line < 0 ? 0 : line;
    }

    private static decimal VendorLineAmountUsd(OrderItem i)
    {
        var line = i.UnitPriceUsd * i.Quantity;
        return line < 0 ? 0 : line;
    }

    /// <summary>
    /// Optional USD mirror. <see cref="Order.ExchangeRateToUsd"/> is site units per 1 USD
    /// (same convention as payment recording).
    /// </summary>
    private static decimal UsdMirror(Order order, decimal amountLocal)
    {
        if (string.Equals(order.CurrencyCode, "USD", StringComparison.OrdinalIgnoreCase))
            return amountLocal;
        var rate = order.ExchangeRateToUsd;
        if (rate <= 0) return 0;
        return Math.Round(amountLocal / rate, 4, MidpointRounding.AwayFromZero);
    }

    private async Task<WebsiteClient> GetOrCreateInterSiteClientAsync(AppDbContext _context, int sourceWebsiteId, int hostWebsiteId, CancellationToken ct)
    {
        var email = $"intersite+host{hostWebsiteId}@system.local";
        var client = await _context.WebsiteClients
            .FirstOrDefaultAsync(c => c.WebsiteID == sourceWebsiteId && c.Email == email, ct);
        if (client is not null) return client;

        client = new WebsiteClient
        {
            WebsiteID = sourceWebsiteId,
            Email = email,
            Active = true,
            RegisterDate = DateOnly.FromDateTime(DateTime.UtcNow),
            Givenname = "Inter-site",
            Surname = $"Host-{hostWebsiteId}",
            HashKey = Guid.NewGuid(),
            ClientLevel = 0,
        };
        _context.WebsiteClients.Add(client);
        await _context.SaveChangesAsync(ct);
        return client;
    }
}
