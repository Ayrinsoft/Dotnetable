using Dotnetable.Application.DTOs;
using Dotnetable.Domain.Entities;

namespace Dotnetable.Application.Interfaces;

public interface ISettlementService
{
    Task<PagedResult<Settlement>> GetPagedAsync(int websiteId, GridQuery query, CancellationToken ct = default);
    Task<Settlement?> GetByIdAsync(int settlementId, CancellationToken ct = default);
    Task<bool> ApproveAsync(int settlementId, int? memberId, CancellationToken ct = default);

    /// <summary>
    /// Pay <paramref name="amount"/> of one settlement, or the whole remainder when <paramref name="amount"/> is null.
    /// Posts only the cash actually paid. A short payment leaves the rest open.
    /// </summary>
    Task<SettlementPayResult> MarkPaidAsync(
        int settlementId, int? bankAccountId, string? paymentRef, int? memberId, decimal? amount = null, CancellationToken ct = default);

    /// <summary>Pay part or all of one counterparty's outstanding balance, oldest accrual first.</summary>
    Task<SettlementPayResult> PayBalanceAsync(SettlementPayRequest request, CancellationToken ct = default);

    /// <summary>Per counterparty: last cash settlement, and what is still unpaid after it.</summary>
    Task<IReadOnlyList<SettlementBalanceRow>> GetBalancesAsync(int websiteId, CancellationToken ct = default);

    Task<bool> CancelAsync(int settlementId, string? note, int? memberId, CancellationToken ct = default);

    /// <summary>Vendor FX / cost report: how much site currency was spent for destination-currency payables.</summary>
    Task<IReadOnlyList<SettlementFxReportRow>> GetFxReportAsync(
        int websiteId, DateOnly? from, DateOnly? to, int? vendorId, CancellationToken ct = default);
}
