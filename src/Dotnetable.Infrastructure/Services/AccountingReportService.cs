using Dotnetable.Application.DTOs;
using Dotnetable.Application.Financial;
using Dotnetable.Application.Interfaces;
using Dotnetable.Domain.Enums;
using Dotnetable.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Dotnetable.Infrastructure.Services;

public class AccountingReportService : IAccountingReportService
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;
    private readonly IChartOfAccountService _coa;
    private readonly IExcelExporterRegistry _excel;

    public AccountingReportService(
        IDbContextFactory<AppDbContext> contextFactory,
        IChartOfAccountService coa,
        IExcelExporterRegistry excel)
    {
        _contextFactory = contextFactory;
        _coa = coa;
        _excel = excel;
    }

    public async Task<TrialBalanceReportDto> GetTrialBalanceAsync(
        int websiteId, DateOnly from, DateOnly to, bool taxOnly = false, CancellationToken ct = default)
    {
        var (rows, currency, excluded) = await SumAccountsAsync(websiteId, from, to, taxOnly, ct);
        return new TrialBalanceReportDto
        {
            CurrencyCode = currency,
            Rows = rows.Where(r => r.Debit != 0 || r.Credit != 0 || r.Balance != 0).ToList(),
            ExcludedCurrencies = excluded,
        };
    }

    public async Task<ProfitAndLossDto> GetProfitAndLossAsync(
        int websiteId, DateOnly from, DateOnly to, bool taxOnly = false, CancellationToken ct = default)
    {
        var report = await GetTrialBalanceAsync(websiteId, from, to, taxOnly, ct);
        var income = report.Rows.Where(r => r.AccountType == (byte)GlAccountType.Income).ToList();
        var expenses = report.Rows.Where(r => r.AccountType == (byte)GlAccountType.Expense).ToList();
        var totalIncome = income.Sum(r => r.Balance);
        var totalExpenses = expenses.Sum(r => r.Balance);
        return new ProfitAndLossDto
        {
            From = from,
            To = to,
            CurrencyCode = report.CurrencyCode,
            Income = income,
            Expenses = expenses,
            TotalIncome = totalIncome,
            TotalExpenses = totalExpenses,
            NetProfit = totalIncome - totalExpenses,
            ExcludedCurrencies = report.ExcludedCurrencies,
        };
    }

    public async Task<BalanceSheetDto> GetBalanceSheetAsync(
        int websiteId, DateOnly through, bool taxOnly = false, CancellationToken ct = default)
    {
        var (rows, currency, excluded) = await SumAccountsAsync(websiteId, new DateOnly(1900, 1, 1), through, taxOnly, ct);
        var assets = rows.Where(r => r.AccountType == (byte)GlAccountType.Asset && r.Balance != 0).ToList();
        var liabilities = rows.Where(r => r.AccountType == (byte)GlAccountType.Liability && r.Balance != 0).ToList();
        var equity = rows.Where(r => r.AccountType == (byte)GlAccountType.Equity && r.Balance != 0).ToList();
        var earnings = rows.Where(r => r.AccountType == (byte)GlAccountType.Income).Sum(r => r.Balance)
            - rows.Where(r => r.AccountType == (byte)GlAccountType.Expense).Sum(r => r.Balance);
        var totalAssets = assets.Sum(r => r.Balance);
        var totalLiabilities = liabilities.Sum(r => r.Balance);
        var totalEquity = equity.Sum(r => r.Balance);
        return new BalanceSheetDto
        {
            Through = through,
            CurrencyCode = currency,
            Assets = assets,
            Liabilities = liabilities,
            Equity = equity,
            TotalAssets = totalAssets,
            TotalLiabilities = totalLiabilities,
            TotalEquity = totalEquity,
            CurrentEarnings = earnings,
            Difference = totalAssets - totalLiabilities - totalEquity - earnings,
            ExcludedCurrencies = excluded,
        };
    }

    public async Task<TaxReconciliationDto> GetTaxReconciliationAsync(
        int websiteId, DateOnly from, DateOnly to, CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        var fromDt = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var toDt = to.ToDateTime(new TimeOnly(23, 59, 59), DateTimeKind.Utc);

        var issued = await context.VatInvoices.AsNoTracking()
            .Where(v => v.WebsiteID == websiteId
                        && v.Direction == (byte)VatInvoiceDirection.Issued
                        && v.InvoiceDate >= fromDt && v.InvoiceDate <= toDt)
            .SumAsync(v => (decimal?)v.TaxTotal, ct) ?? 0;

        await _coa.EnsureSeededAsync(websiteId, ct);
        var codes = await context.ChartOfAccounts.AsNoTracking()
            .Where(a => a.WebsiteID == websiteId && (a.Code == GlAccount.VatPayable.Code() || a.Code == GlAccount.PayrollTaxPayable.Code()))
            .Select(a => new { a.Code, a.ChartOfAccountID })
            .ToListAsync(ct);
        var vatId = codes.FirstOrDefault(a => a.Code == GlAccount.VatPayable.Code())?.ChartOfAccountID;
        var payrollId = codes.FirstOrDefault(a => a.Code == GlAccount.PayrollTaxPayable.Code())?.ChartOfAccountID;

        return new TaxReconciliationDto
        {
            IssuedVatTax = issued,
            GlVatPayableMovement = await MovementAsync(context, websiteId, vatId, from, to, ct),
            PayrollTaxMovement = await MovementAsync(context, websiteId, payrollId, from, to, ct),
        };
    }

    public async Task<byte[]> ExportTrialBalanceExcelAsync(int websiteId, DateOnly from, DateOnly to, bool taxOnly = false, CancellationToken ct = default)
    {
        var report = await GetTrialBalanceAsync(websiteId, from, to, taxOnly, ct);
        return _excel.Write("TrialBalance",
            new[] { "Code", "Name", "Type", "Debit", "Credit", "Balance", "Currency", "ExcludedCurrencies" },
            report.Rows.Select(r => (IReadOnlyList<object?>)new object?[]
            {
                r.Code, r.Name, r.AccountType, r.Debit, r.Credit, r.Balance, report.CurrencyCode, string.Join(",", report.ExcludedCurrencies),
            }));
    }

    public async Task<byte[]> ExportProfitAndLossExcelAsync(int websiteId, DateOnly from, DateOnly to, bool taxOnly = false, CancellationToken ct = default)
    {
        var pnl = await GetProfitAndLossAsync(websiteId, from, to, taxOnly, ct);
        var list = new List<IReadOnlyList<object?>>();
        list.Add(new object?[] { "INCOME", "", "" });
        foreach (var r in pnl.Income)
            list.Add(new object?[] { r.Code, r.Name, r.Balance });
        list.Add(new object?[] { "Total income", "", pnl.TotalIncome });
        list.Add(new object?[] { "EXPENSES", "", "" });
        foreach (var r in pnl.Expenses)
            list.Add(new object?[] { r.Code, r.Name, r.Balance });
        list.Add(new object?[] { "Total expenses", "", pnl.TotalExpenses });
        list.Add(new object?[] { "Net profit/(loss)", "", pnl.NetProfit });
        list.Add(new object?[] { "Currency", pnl.CurrencyCode, "" });
        if (pnl.ExcludedCurrencies.Count > 0)
            list.Add(new object?[] { "Excluded currencies", string.Join(",", pnl.ExcludedCurrencies), "" });
        return _excel.Write("PnL", new[] { "Code", "Name", "Amount" }, list);
    }

    public async Task<byte[]> ExportBalanceSheetExcelAsync(int websiteId, DateOnly through, bool taxOnly = false, CancellationToken ct = default)
    {
        var sheet = await GetBalanceSheetAsync(websiteId, through, taxOnly, ct);
        var list = new List<IReadOnlyList<object?>>();
        void Section(string title, IReadOnlyList<TrialBalanceRowDto> rows, decimal total)
        {
            list.Add(new object?[] { title, "", "" });
            foreach (var r in rows)
                list.Add(new object?[] { r.Code, r.Name, r.Balance });
            list.Add(new object?[] { "Total " + title, "", total });
        }
        Section("Assets", sheet.Assets, sheet.TotalAssets);
        Section("Liabilities", sheet.Liabilities, sheet.TotalLiabilities);
        Section("Equity", sheet.Equity, sheet.TotalEquity);
        list.Add(new object?[] { "Current earnings", "", sheet.CurrentEarnings });
        list.Add(new object?[] { "Difference", "", sheet.Difference });
        return _excel.Write("BalanceSheet", new[] { "Code", "Name", "Amount" }, list);
    }

    public async Task<byte[]> ExportJournalsExcelAsync(
        int websiteId, DateOnly from, DateOnly to, bool taxOnly = false, bool? reportToTax = null, CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);

        var q = context.JournalEntryLines.AsNoTracking()
            .Include(l => l.JournalEntry)
            .Include(l => l.ChartOfAccount)
            .Where(l => l.JournalEntry.WebsiteID == websiteId
                        && l.JournalEntry.IsPosted
                        && l.JournalEntry.EntryDate >= from
                        && l.JournalEntry.EntryDate <= to);
        var book = reportToTax ?? (taxOnly ? true : (bool?)null);
        if (book is bool flag) q = q.Where(l => l.JournalEntry.ReportToTax == flag);
        var lines = await q.OrderBy(l => l.JournalEntry.EntryDate).ThenBy(l => l.JournalEntryID).ToListAsync(ct);
        return _excel.Write("Journals",
            new[] { "Entry", "Date", "Account", "Debit", "Credit", "Description", "ReportToTax", "Reversed" },
            lines.Select(l => (IReadOnlyList<object?>)new object?[]
            {
                l.JournalEntry.EntryNumber,
                l.JournalEntry.EntryDate.ToString("yyyy-MM-dd"),
                $"{l.ChartOfAccount.Code} {l.ChartOfAccount.Name}",
                l.Debit, l.Credit, l.Description, l.JournalEntry.ReportToTax, l.JournalEntry.IsReversed,
            }));
    }

    private async Task<(List<TrialBalanceRowDto> Rows, string Currency, IReadOnlyList<string> Excluded)> SumAccountsAsync(
        int websiteId, DateOnly from, DateOnly to, bool taxOnly, CancellationToken ct)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        await _coa.EnsureSeededAsync(websiteId, ct);

        var currency = await context.Websites.AsNoTracking()
            .Where(w => w.WebsiteID == websiteId)
            .Select(w => w.DefaultCurrencyCode)
            .FirstOrDefaultAsync(ct) ?? "USD";

        var accounts = await context.ChartOfAccounts.AsNoTracking()
            .Where(a => a.WebsiteID == websiteId && a.IsActive)
            .OrderBy(a => a.Code)
            .ToListAsync(ct);

        var q = context.JournalEntryLines.AsNoTracking()
            .Where(l => l.JournalEntry.WebsiteID == websiteId
                        && l.JournalEntry.IsPosted
                        && l.JournalEntry.EntryDate >= from
                        && l.JournalEntry.EntryDate <= to);
        if (taxOnly)
            q = q.Where(l => l.JournalEntry.ReportToTax);

        var raw = await q.Select(l => new
        {
            l.JournalEntryID,
            l.JournalEntry.CurrencyCode,
            l.ChartOfAccountID,
            l.Debit,
            l.Credit,
        }).ToListAsync(ct);

        var rates = await context.CurrencyRates.AsNoTracking()
            .Where(r => r.WebsiteID == websiteId)
            .ToDictionaryAsync(r => r.CurrencyCode, r => r.USDToCurrency, StringComparer.OrdinalIgnoreCase, ct);

        var excluded = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var sums = new Dictionary<int, (decimal Debit, decimal Credit)>();
        foreach (var journal in raw.GroupBy(l => l.JournalEntryID))
        {
            var code = journal.First().CurrencyCode;
            var factor = MoneyRates.ToDefault(code, currency, rates);
            if (factor is null)
            {
                excluded.Add(string.IsNullOrWhiteSpace(code) ? "?" : code.Trim().ToUpperInvariant());
                continue;
            }
            foreach (var line in journal)
            {
                sums.TryGetValue(line.ChartOfAccountID, out var soFar);
                sums[line.ChartOfAccountID] = (soFar.Debit + line.Debit * factor.Value, soFar.Credit + line.Credit * factor.Value);
            }
        }

        var rows = accounts.Select(a =>
        {
            sums.TryGetValue(a.ChartOfAccountID, out var s);
            var balance = a.AccountType is (byte)GlAccountType.Asset or (byte)GlAccountType.Expense
                ? s.Debit - s.Credit
                : s.Credit - s.Debit;
            return new TrialBalanceRowDto
            {
                ChartOfAccountID = a.ChartOfAccountID,
                Code = a.Code,
                Name = a.Name,
                AccountType = a.AccountType,
                Debit = s.Debit,
                Credit = s.Credit,
                Balance = balance,
            };
        }).ToList();
        return (rows, currency, excluded.OrderBy(c => c).ToList());
    }

    private static async Task<decimal> MovementAsync(
        AppDbContext context, int websiteId, int? accountId, DateOnly from, DateOnly to, CancellationToken ct)
    {
        if (accountId is not int id) return 0;
        return await context.JournalEntryLines.AsNoTracking()
            .Where(l => l.ChartOfAccountID == id
                        && l.JournalEntry.WebsiteID == websiteId
                        && l.JournalEntry.IsPosted
                        && l.JournalEntry.EntryDate >= from
                        && l.JournalEntry.EntryDate <= to)
            .SumAsync(l => (decimal?)(l.Credit - l.Debit), ct) ?? 0;
    }
}
