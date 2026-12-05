using Dotnetable.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Dotnetable.Infrastructure.Services;

/// <summary>Local units per 1 USD for a website. USD sites are 1. A missing rate is 0 so rials are not stored as dollars.</summary>
internal static class SiteFx
{
    public static async Task<decimal> UsdToLocalAsync(AppDbContext context, int websiteId, CancellationToken ct)
    {
        var code = await context.Websites.AsNoTracking()
            .Where(w => w.WebsiteID == websiteId)
            .Select(w => w.DefaultCurrencyCode)
            .FirstOrDefaultAsync(ct);
        if (string.IsNullOrWhiteSpace(code) || code.Equals("USD", StringComparison.OrdinalIgnoreCase))
            return 1m;

        var rate = await context.CurrencyRates.AsNoTracking()
            .Where(r => r.WebsiteID == websiteId && r.CurrencyCode == code)
            .OrderByDescending(r => r.IsDefault)
            .Select(r => (decimal?)r.USDToCurrency)
            .FirstOrDefaultAsync(ct);
        return rate is > 0 ? rate.Value : 0m;
    }

    public static async Task<string> CurrencyCodeAsync(AppDbContext context, int websiteId, CancellationToken ct)
    {
        var code = await context.Websites.AsNoTracking()
            .Where(w => w.WebsiteID == websiteId)
            .Select(w => w.DefaultCurrencyCode)
            .FirstOrDefaultAsync(ct);
        return string.IsNullOrWhiteSpace(code) ? "USD" : code.Trim().ToUpperInvariant();
    }
}
