using Dotnetable.Application.DTOs;

namespace Dotnetable.Application.Interfaces;

/// <summary>
/// Catalog price rules. Shoppers never call this. It writes the sell price onto the listing
/// and the variant, which is what search and the product page already read.
/// </summary>
public interface IPriceRuleService
{
    Task<PagedResult<PriceRuleListItemDto>> GetPagedAsync(int? websiteId, GridQuery query, CancellationToken ct = default);
    Task<PriceRuleEditDto?> GetAsync(int priceRuleId, CancellationToken ct = default);
    Task<PriceRuleLookups> GetLookupsAsync(int websiteId, CancellationToken ct = default);
    Task<PriceRuleSaveResult> SaveAsync(PriceRuleEditDto model, CancellationToken ct = default);
    Task<PriceRuleSaveResult> DeleteAsync(int priceRuleId, CancellationToken ct = default);

    /// <summary>Rewrites stored prices for the website from the current rules.</summary>
    Task<int> ApplyWebsiteAsync(int websiteId, CancellationToken ct = default);

    /// <summary>Rewrites one variant and its listings after a price or margin edit.</summary>
    Task ApplyVariantAsync(int websiteId, int productVariantId, CancellationToken ct = default);

    /// <summary>Date windows once a civil day, and stock thresholds about once a minute.</summary>
    Task SweepAsync(CancellationToken ct = default);
}
