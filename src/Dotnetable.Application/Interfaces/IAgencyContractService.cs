using Dotnetable.Application.DTOs;

namespace Dotnetable.Application.Interfaces;

public interface IAgencyContractService
{
    Task<IReadOnlyList<AgencyContractListItem>> ListAsync(
        AgencyContractFilter filter, int viewerWebsiteId, bool viewerIsMaster, CancellationToken ct = default);

    Task<AgencyContractDetail?> GetAsync(
        int agencyContractId, int viewerWebsiteId, bool viewerIsMaster, CancellationToken ct = default);

    /// <summary>Creates or updates a draft. Master only. Active contracts keep their money and only notes can change through this method when still draft.</summary>
    Task<(bool Success, string? Error, int AgencyContractId)> SaveDraftAsync(
        AgencyContractSaveRequest request, int memberId, CancellationToken ct = default);

    /// <summary>Posts income and cost to website 1's ledger and general journal, then starts reminders.</summary>
    Task<(bool Success, string? Error)> ActivateAsync(
        int agencyContractId, int memberId, bool settleCost, CancellationToken ct = default);

    Task<(bool Success, string? Error)> CancelAsync(
        int agencyContractId, int memberId, string? reason, CancellationToken ct = default);

    Task<(bool Success, string? Error)> RecordPaymentAsync(
        int installmentId, decimal amount, DateOnly paidOn, string? note, int memberId, CancellationToken ct = default);

    Task<(bool Success, string? Error)> WaiveRemainingAsync(
        int installmentId, int memberId, string? note, CancellationToken ct = default);

    /// <summary>Records the supplier cost as paid (Dr accounts payable, Cr cash) on website 1.</summary>
    Task<(bool Success, string? Error)> SettleCostAsync(
        int agencyContractId, DateOnly paidOn, int memberId, CancellationToken ct = default);

    /// <summary>Confirms the next term's price so client expiry notices may start and the admin nag stops.</summary>
    Task<(bool Success, string? Error)> SetRenewalPriceAsync(
        AgencyRenewalPriceRequest request, int memberId, CancellationToken ct = default);

    /// <summary>Opens the next term at the confirmed price and stops reminders on this contract.</summary>
    Task<(bool Success, string? Error, int AgencyContractId)> RenewAsync(
        int agencyContractId, int memberId, CancellationToken ct = default);

    Task<IReadOnlyList<AgencyContractTariffDto>> ListTariffsAsync(CancellationToken ct = default);

    Task<(bool Success, string? Error, int TariffId)> SaveTariffAsync(
        AgencyContractTariffDto tariff, CancellationToken ct = default);

    Task<(bool Success, string? Error)> DeleteTariffAsync(int tariffId, CancellationToken ct = default);

    /// <summary>Sends payment, price, expiry, and support reminders that are due. Safe to run more than once a day.</summary>
    Task SweepRemindersAsync(CancellationToken ct = default);
}
