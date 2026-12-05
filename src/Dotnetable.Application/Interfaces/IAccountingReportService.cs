using Dotnetable.Application.DTOs;

namespace Dotnetable.Application.Interfaces;

public sealed class TaxReconciliationDto
{
    /// <summary>Tax on issued VAT invoices in the period. This is the filing figure.</summary>
    public decimal IssuedVatTax { get; init; }
    /// <summary>Account 2200 movement (credit minus debit), reversals included so they net.</summary>
    public decimal GlVatPayableMovement { get; init; }
    public decimal DiffVat => GlVatPayableMovement - IssuedVatTax;
    /// <summary>Account 2250 movement. Payroll tax is not VAT.</summary>
    public decimal PayrollTaxMovement { get; init; }
}

public interface IAccountingReportService
{
    Task<TrialBalanceReportDto> GetTrialBalanceAsync(
        int websiteId, DateOnly from, DateOnly to, bool taxOnly = false, CancellationToken ct = default);

    Task<ProfitAndLossDto> GetProfitAndLossAsync(
        int websiteId, DateOnly from, DateOnly to, bool taxOnly = false, CancellationToken ct = default);

    Task<BalanceSheetDto> GetBalanceSheetAsync(
        int websiteId, DateOnly through, bool taxOnly = false, CancellationToken ct = default);

    Task<TaxReconciliationDto> GetTaxReconciliationAsync(
        int websiteId, DateOnly from, DateOnly to, CancellationToken ct = default);

    Task<byte[]> ExportTrialBalanceExcelAsync(int websiteId, DateOnly from, DateOnly to, bool taxOnly = false, CancellationToken ct = default);
    Task<byte[]> ExportProfitAndLossExcelAsync(int websiteId, DateOnly from, DateOnly to, bool taxOnly = false, CancellationToken ct = default);
    Task<byte[]> ExportBalanceSheetExcelAsync(int websiteId, DateOnly through, bool taxOnly = false, CancellationToken ct = default);
    /// <param name="reportToTax">When set, only that book. Null with <paramref name="taxOnly"/> false exports every posted journal.</param>
    Task<byte[]> ExportJournalsExcelAsync(
        int websiteId, DateOnly from, DateOnly to, bool taxOnly = false, bool? reportToTax = null, CancellationToken ct = default);
}

