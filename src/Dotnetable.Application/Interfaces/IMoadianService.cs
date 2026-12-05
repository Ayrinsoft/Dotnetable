using Dotnetable.Application.DTOs;

namespace Dotnetable.Application.Interfaces;

public interface IMoadianService
{
    Task<MoadianConnectionDto> GetConnectionAsync(int websiteId, CancellationToken ct = default);
    Task SaveConnectionAsync(int websiteId, string? fiscalId, string? apiBase, string? token, CancellationToken ct = default);
    Task<(string? Json, string? Error)> ExportAsync(int vatInvoiceId, CancellationToken ct = default);
    Task<(bool Ok, string? Error)> SubmitAsync(int vatInvoiceId, CancellationToken ct = default);
    Task<(bool Ok, string? Error)> InquiryAsync(int vatInvoiceId, CancellationToken ct = default);
}
