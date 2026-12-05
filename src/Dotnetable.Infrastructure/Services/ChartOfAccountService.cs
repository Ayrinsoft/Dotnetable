using Dotnetable.Application.DTOs;
using Dotnetable.Application.Financial;
using Dotnetable.Application.Interfaces;
using Dotnetable.Domain.Entities;
using Dotnetable.Domain.Enums;
using Dotnetable.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Dotnetable.Infrastructure.Services;

public class ChartOfAccountService : IChartOfAccountService
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;

    public ChartOfAccountService(IDbContextFactory<AppDbContext> contextFactory) => _contextFactory = contextFactory;

    public async Task<IReadOnlyList<ChartAccountDto>> GetTreeAsync(int websiteId, CancellationToken ct = default)
    {
        await EnsureSeededAsync(websiteId, ct);
        var flat = await GetFlatAsync(websiteId, ct);
        return BuildTree(flat, null);
    }

    public async Task<IReadOnlyList<ChartOfAccount>> GetFlatAsync(int websiteId, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        return await _context.ChartOfAccounts.AsNoTracking()
            .Where(a => a.WebsiteID == websiteId)
            .OrderBy(a => a.SortOrder).ThenBy(a => a.Code)
            .ToListAsync(ct);
    }

    public async Task EnsureSeededAsync(int websiteId, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);
        await EnsureAccountsAsync(_context, websiteId, ct);
        await EnsurePeriodForDateAsync(_context, websiteId, DateOnly.FromDateTime(DateTime.UtcNow), ct);
        await _context.SaveChangesAsync(ct);
    }

    public async Task EnsurePeriodForDateAsync(int websiteId, DateOnly date, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);
        await EnsurePeriodForDateAsync(_context, websiteId, date, ct);
        await _context.SaveChangesAsync(ct);
    }

    private static async Task EnsureAccountsAsync(AppDbContext context, int websiteId, CancellationToken ct)
    {
        var existing = await context.ChartOfAccounts
            .Where(a => a.WebsiteID == websiteId)
            .ToListAsync(ct);
        var byCode = existing.ToDictionary(a => a.Code, StringComparer.OrdinalIgnoreCase);
        foreach (var account in Enum.GetValues<GlAccount>())
        {
            if (byCode.ContainsKey(account.Code())) continue;
            var row = new ChartOfAccount
            {
                WebsiteID = websiteId,
                Code = account.Code(),
                Name = account.NameEn(),
                AccountType = (byte)account.Type(),
                IsActive = true,
                IsSystem = true,
                SortOrder = account.Sort(),
            };
            context.ChartOfAccounts.Add(row);
            byCode[account.Code()] = row;
        }
        await context.SaveChangesAsync(ct);

        var mapped = await context.LedgerAccountMaps.AsNoTracking()
            .Where(m => m.WebsiteID == websiteId && m.IsActive)
            .Select(m => m.TransactionType)
            .ToListAsync(ct);
        var have = new HashSet<string>(mapped, StringComparer.OrdinalIgnoreCase);

        void Map(string type, byte? flow, GlAccount debit, GlAccount credit)
        {
            if (have.Contains(type)) return;
            if (!byCode.TryGetValue(debit.Code(), out var dr) || !byCode.TryGetValue(credit.Code(), out var cr)) return;
            context.LedgerAccountMaps.Add(new LedgerAccountMap
            {
                WebsiteID = websiteId,
                TransactionType = type,
                Flow = flow,
                DebitAccountID = dr.ChartOfAccountID,
                CreditAccountID = cr.ChartOfAccountID,
                IsActive = true,
            });
        }

        Map(FinancialTransactionTypes.CustomerPayment, FinancialFlow.In, GlAccount.Cash, GlAccount.Sales);
        Map(FinancialTransactionTypes.AdditionalCharge, FinancialFlow.In, GlAccount.Cash, GlAccount.OtherIncome);
        Map(FinancialTransactionTypes.CustomerRefund, FinancialFlow.Out, GlAccount.RefundsAndDiscounts, GlAccount.Cash);
        Map(FinancialTransactionTypes.OrderShipping, FinancialFlow.Component, GlAccount.AccountsReceivable, GlAccount.ShippingIncome);
        Map(FinancialTransactionTypes.OrderMarkup, FinancialFlow.Component, GlAccount.AccountsReceivable, GlAccount.MarkupIncome);
        Map(FinancialTransactionTypes.OrderLineRevenue, FinancialFlow.Component, GlAccount.AccountsReceivable, GlAccount.Sales);
        Map(FinancialTransactionTypes.OrderLineCost, FinancialFlow.Component, GlAccount.Cogs, GlAccount.Inventory);
        Map(FinancialTransactionTypes.ProductCost, FinancialFlow.Component, GlAccount.Cogs, GlAccount.AccountsPayable);
        Map(FinancialTransactionTypes.InventoryCogs, FinancialFlow.Component, GlAccount.Cogs, GlAccount.Inventory);
        Map(FinancialTransactionTypes.InventoryCogsReversal, FinancialFlow.Component, GlAccount.Inventory, GlAccount.Cogs);
        Map(FinancialTransactionTypes.InventoryReceipt, FinancialFlow.Component, GlAccount.Inventory, GlAccount.AccountsPayable);
        Map(FinancialTransactionTypes.InventoryIncrease, FinancialFlow.Component, GlAccount.Inventory, GlAccount.OtherIncome);
        Map(FinancialTransactionTypes.InventoryDecrease, FinancialFlow.Component, GlAccount.Cogs, GlAccount.Inventory);
        Map(FinancialTransactionTypes.OrderLineProfit, FinancialFlow.Component, GlAccount.AccountsReceivable, GlAccount.Sales);
        Map(FinancialTransactionTypes.OrderTax, FinancialFlow.Component, GlAccount.AccountsReceivable, GlAccount.VatPayable);
        Map(FinancialTransactionTypes.OrderDiscount, FinancialFlow.Component, GlAccount.RefundsAndDiscounts, GlAccount.AccountsReceivable);
        Map(FinancialTransactionTypes.VendorSettlement, FinancialFlow.Out, GlAccount.VendorSettlements, GlAccount.AccountsPayable);
        Map(FinancialTransactionTypes.VendorSettlementReversal, FinancialFlow.Out, GlAccount.AccountsPayable, GlAccount.VendorSettlements);
        Map(FinancialTransactionTypes.SettlementPaid, FinancialFlow.Out, GlAccount.AccountsPayable, GlAccount.Bank);
        Map(FinancialTransactionTypes.ReturnShipping, FinancialFlow.Out, GlAccount.OperatingExpenses, GlAccount.Cash);
        Map(FinancialTransactionTypes.GatewayFee, FinancialFlow.Out, GlAccount.GatewayFees, GlAccount.Cash);
        Map(FinancialTransactionTypes.GatewayFeeReversal, FinancialFlow.In, GlAccount.Cash, GlAccount.GatewayFees);
        Map(FinancialTransactionTypes.WalletDeposit, FinancialFlow.In, GlAccount.Cash, GlAccount.CustomerDeposits);
        Map(FinancialTransactionTypes.WalletWithdrawal, FinancialFlow.Out, GlAccount.CustomerDeposits, GlAccount.Cash);
    }

    private static async Task EnsurePeriodForDateAsync(AppDbContext context, int websiteId, DateOnly date, CancellationToken ct)
    {
        var covers = await context.FiscalPeriods.AnyAsync(p =>
            p.WebsiteID == websiteId && p.PeriodFrom <= date && p.PeriodTo >= date, ct);
        if (covers) return;

        var startMonth = await context.Websites.AsNoTracking()
            .Where(w => w.WebsiteID == websiteId)
            .Select(w => w.FiscalYearStartMonth)
            .FirstOrDefaultAsync(ct);
        if (startMonth is < 1 or > 12) startMonth = 1;
        var start = new DateOnly(date.Year, startMonth, 1);
        if (date < start) start = start.AddYears(-1);
        var end = start.AddYears(1).AddDays(-1);
        context.FiscalPeriods.Add(new FiscalPeriod
        {
            WebsiteID = websiteId,
            Name = $"{start:yyyy-MM-dd}",
            PeriodFrom = start,
            PeriodTo = end,
            IsClosed = false,
            CreatedAt = DateTime.UtcNow,
        });
    }

    public async Task<ChartOfAccount> UpsertAsync(ChartOfAccount account, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        if (account.ChartOfAccountID == 0)
        {
            account.IsSystem = false;
            _context.ChartOfAccounts.Add(account);
        }
        else
        {
            var existing = await _context.ChartOfAccounts.FirstOrDefaultAsync(a => a.ChartOfAccountID == account.ChartOfAccountID, ct)
                ?? throw new InvalidOperationException("Account not found.");
            if (existing.IsSystem)
            {
                existing.Name = account.Name;
                existing.IsActive = account.IsActive;
                existing.SortOrder = account.SortOrder;
            }
            else
            {
                existing.Code = account.Code;
                existing.Name = account.Name;
                existing.AccountType = account.AccountType;
                existing.ParentAccountID = account.ParentAccountID;
                existing.IsActive = account.IsActive;
                existing.SortOrder = account.SortOrder;
            }
            account = existing;
        }
        await _context.SaveChangesAsync(ct);
        return account;
    }

    public async Task SetActiveAsync(int accountId, bool active, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        var acc = await _context.ChartOfAccounts.FirstOrDefaultAsync(a => a.ChartOfAccountID == accountId, ct);
        if (acc is null) return;
        acc.IsActive = active;
        await _context.SaveChangesAsync(ct);
    }

    private static List<ChartAccountDto> BuildTree(IReadOnlyList<ChartOfAccount> flat, int? parentId)
    {
        return flat.Where(a => a.ParentAccountID == parentId)
            .Select(a => new ChartAccountDto
            {
                ChartOfAccountID = a.ChartOfAccountID,
                ParentAccountID = a.ParentAccountID,
                Code = a.Code,
                Name = a.Name,
                AccountType = a.AccountType,
                IsActive = a.IsActive,
                IsSystem = a.IsSystem,
                SortOrder = a.SortOrder,
                Children = BuildTree(flat, a.ChartOfAccountID),
            }).ToList();
    }
}
