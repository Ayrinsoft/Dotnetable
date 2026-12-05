using Dotnetable.Application.DTOs;

namespace Dotnetable.Application.Interfaces;

/// <summary>Admin CRUD for per-website online payment gateways. Credentials stay in SettingsJSON.</summary>
public interface IPaymentGatewayAdminService
{
    Task<IReadOnlyList<PaymentGatewayAdminRow>> GetForWebsiteAsync(int websiteId, CancellationToken ct = default);

    Task<(bool Success, string? Error)> SaveAsync(PaymentGatewayAdminRow row, CancellationToken ct = default);

    Task<(bool Success, string? Error)> DeleteAsync(int id, CancellationToken ct = default);
}