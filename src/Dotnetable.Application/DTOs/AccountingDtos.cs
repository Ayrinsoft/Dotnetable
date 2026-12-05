namespace Dotnetable.Application.DTOs;

public sealed class ChartAccountDto
{
    public int ChartOfAccountID { get; init; }
    public int? ParentAccountID { get; init; }
    public string Code { get; init; } = "";
    public string Name { get; init; } = "";
    public byte AccountType { get; init; }
    public bool IsActive { get; init; }
    public bool IsSystem { get; init; }
    public int SortOrder { get; init; }
    public IReadOnlyList<ChartAccountDto> Children { get; init; } = Array.Empty<ChartAccountDto>();
}

public sealed class JournalLineDto
{
    public int ChartOfAccountID { get; set; }
    public string? AccountCode { get; set; }
    public string? AccountName { get; set; }
    public decimal Debit { get; set; }
    public decimal Credit { get; set; }
    public string? Description { get; set; }
    public byte? PartyKind { get; set; }
    public int? PartyId { get; set; }
}

public sealed class JournalEntryDto
{
    public int JournalEntryID { get; init; }
    public int WebsiteID { get; init; }
    public string EntryNumber { get; init; } = "";
    public DateOnly EntryDate { get; init; }
    public string? Description { get; init; }
    public string? SourceType { get; init; }
    public string? SourceKey { get; init; }
    public string CurrencyCode { get; init; } = "";
    public bool ReportToTax { get; init; }
    public bool IsPosted { get; init; }
    public bool IsReversed { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? PostedAt { get; init; }
    public decimal TotalDebit { get; init; }
    public decimal TotalCredit { get; init; }
    public IReadOnlyList<JournalLineDto> Lines { get; init; } = Array.Empty<JournalLineDto>();
}

public sealed class TrialBalanceReportDto
{
    public string CurrencyCode { get; init; } = "";
    public IReadOnlyList<TrialBalanceRowDto> Rows { get; init; } = Array.Empty<TrialBalanceRowDto>();
    public IReadOnlyList<string> ExcludedCurrencies { get; init; } = Array.Empty<string>();
}

public sealed class TrialBalanceRowDto
{
    public int ChartOfAccountID { get; init; }
    public string Code { get; init; } = "";
    public string Name { get; init; } = "";
    public byte AccountType { get; init; }
    public decimal Debit { get; init; }
    public decimal Credit { get; init; }
    public decimal Balance { get; init; }
}

public sealed class ProfitAndLossDto
{
    public DateOnly From { get; init; }
    public DateOnly To { get; init; }
    public string CurrencyCode { get; init; } = "";
    public IReadOnlyList<TrialBalanceRowDto> Income { get; init; } = Array.Empty<TrialBalanceRowDto>();
    public IReadOnlyList<TrialBalanceRowDto> Expenses { get; init; } = Array.Empty<TrialBalanceRowDto>();
    public decimal TotalIncome { get; init; }
    public decimal TotalExpenses { get; init; }
    public decimal NetProfit { get; init; }
    public IReadOnlyList<string> ExcludedCurrencies { get; init; } = Array.Empty<string>();
}

public sealed class BalanceSheetDto
{
    public DateOnly Through { get; init; }
    public string CurrencyCode { get; init; } = "";
    public IReadOnlyList<TrialBalanceRowDto> Assets { get; init; } = Array.Empty<TrialBalanceRowDto>();
    public IReadOnlyList<TrialBalanceRowDto> Liabilities { get; init; } = Array.Empty<TrialBalanceRowDto>();
    public IReadOnlyList<TrialBalanceRowDto> Equity { get; init; } = Array.Empty<TrialBalanceRowDto>();
    public decimal TotalAssets { get; init; }
    public decimal TotalLiabilities { get; init; }
    public decimal TotalEquity { get; init; }
    /// <summary>Income minus expenses still open on the books through this date.</summary>
    public decimal CurrentEarnings { get; init; }
    public decimal Difference { get; init; }
    public IReadOnlyList<string> ExcludedCurrencies { get; init; } = Array.Empty<string>();
}
