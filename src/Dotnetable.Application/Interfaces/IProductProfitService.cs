using Dotnetable.Application.DTOs;

namespace Dotnetable.Application.Interfaces;

public interface IProductProfitService
{
    Task<ProductProfitReportDto> GetAsync(int websiteId, DateOnly from, DateOnly to, CancellationToken ct = default);
    Task<byte[]> ExportExcelAsync(int websiteId, DateOnly from, DateOnly to, string view, CancellationToken ct = default);
}
