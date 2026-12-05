using Dotnetable.Application.DTOs;
using Dotnetable.Domain.Entities;

namespace Dotnetable.Application.Interfaces;

public interface IChartOfAccountService
{
    Task<IReadOnlyList<ChartAccountDto>> GetTreeAsync(int websiteId, CancellationToken ct = default);
    Task<IReadOnlyList<ChartOfAccount>> GetFlatAsync(int websiteId, CancellationToken ct = default);
    /// <summary>Creates any missing standard account, ledger map, and an open period that covers today.</summary>
    Task EnsureSeededAsync(int websiteId, CancellationToken ct = default);
    /// <summary>Opens a fiscal year that covers <paramref name="date"/> when none does.</summary>
    Task EnsurePeriodForDateAsync(int websiteId, DateOnly date, CancellationToken ct = default);
    Task<ChartOfAccount> UpsertAsync(ChartOfAccount account, CancellationToken ct = default);
    Task SetActiveAsync(int accountId, bool active, CancellationToken ct = default);
}
