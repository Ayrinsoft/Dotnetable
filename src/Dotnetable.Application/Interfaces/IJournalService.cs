using Dotnetable.Application.DTOs;
using Dotnetable.Domain.Entities;

namespace Dotnetable.Application.Interfaces;

public interface IJournalService
{
    Task<PagedResult<JournalEntryDto>> GetPagedAsync(
        int websiteId, DateOnly? from, DateOnly? to, bool? posted, GridQuery query,
        bool? reportToTax = null, CancellationToken ct = default);
    Task<JournalEntryDto?> GetByIdAsync(int journalEntryId, CancellationToken ct = default);

    Task<(bool Success, string? Error, JournalEntry? Entry)> CreateDraftAsync(
        int websiteId, DateOnly entryDate, string? description, string currencyCode,
        bool reportToTax, IReadOnlyList<JournalLineDto> lines, int? memberId,
        string? sourceType = null, string? sourceKey = null, CancellationToken ct = default);

    /// <summary>Replaces a draft that was typed by hand. Posted and system journals stay as they are.</summary>
    Task<(bool Success, string? Error)> UpdateDraftAsync(
        int journalEntryId, DateOnly entryDate, string? description, string currencyCode,
        bool reportToTax, IReadOnlyList<JournalLineDto> lines, CancellationToken ct = default);

    Task<(bool Success, string? Error)> PostAsync(int journalEntryId, int? memberId, CancellationToken ct = default);
    Task<(bool Success, string? Error, JournalEntry? Reversal)> ReverseAsync(int journalEntryId, int? memberId, string? note, CancellationToken ct = default);
}
