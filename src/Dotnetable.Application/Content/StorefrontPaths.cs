using System.Globalization;
using Dotnetable.Domain.Enums;

namespace Dotnetable.Application.Content;

/// <summary>
/// Public storefront paths. Blog and shop segments match the named routes in the web app,
/// the sitemap, IndexNow, and the default social captions.
/// </summary>
public static class StorefrontPaths
{
    public static string Page(string slug) => "/page/" + Esc(slug);
    public static string Post(string slug) => "/Blog/Post/" + Esc(slug);
    public static string BlogCategory(string slug) => "/Blog/Category/" + Esc(slug);
    public static string BlogTag(string slug) => "/Blog/Tag/" + Esc(slug);
    public static string Product(string slug) => "/Shop/Product/" + Esc(slug);
    public static string ProductCategory(string slug) => "/Shop/Category/" + Esc(slug);
    public static string Brand(string slug) => "/Shop/Brand/" + Esc(slug);
    public static string Vendor(string slug) => "/Shop/Vendor/" + Esc(slug);
    public static string Quiz(int id) => "/quiz/" + id.ToString(CultureInfo.InvariantCulture);
    public static string QuizCategory(int id) => "/quiz/category/" + id.ToString(CultureInfo.InvariantCulture);

    public static string Esc(string slug) => Uri.EscapeDataString(slug.Trim());
}

/// <summary>What a menu item points at when its own URL box is empty.</summary>
public readonly record struct MenuLinkTarget(
    byte ItemType,
    string? ExplicitUrl,
    string? PageSlug,
    string? PostSlug,
    string? CategorySlug,
    string? ProductSlug,
    string? ProductCategorySlug,
    string? BrandSlug,
    string? VendorSlug,
    int? QuizId,
    int? QuizCategoryId);

/// <summary>Turns a menu item into the href the storefront should open.</summary>
public static class MenuUrls
{
    public static string Resolve(MenuLinkTarget item)
    {
        if (!string.IsNullOrWhiteSpace(item.ExplicitUrl))
            return item.ExplicitUrl.Trim();

        return (MenuItemType)item.ItemType switch
        {
            MenuItemType.Page when Has(item.PageSlug) => StorefrontPaths.Page(item.PageSlug!),
            MenuItemType.Post when Has(item.PostSlug) => StorefrontPaths.Post(item.PostSlug!),
            MenuItemType.Category when Has(item.CategorySlug) => StorefrontPaths.BlogCategory(item.CategorySlug!),
            MenuItemType.Product when Has(item.ProductSlug) => StorefrontPaths.Product(item.ProductSlug!),
            MenuItemType.ProductCategory when Has(item.ProductCategorySlug) => StorefrontPaths.ProductCategory(item.ProductCategorySlug!),
            MenuItemType.Brand when Has(item.BrandSlug) => StorefrontPaths.Brand(item.BrandSlug!),
            MenuItemType.Vendor when Has(item.VendorSlug) => StorefrontPaths.Vendor(item.VendorSlug!),
            MenuItemType.Quiz when item.QuizId is int quizId => StorefrontPaths.Quiz(quizId),
            MenuItemType.QuizCategory when item.QuizCategoryId is int quizCategoryId => StorefrontPaths.QuizCategory(quizCategoryId),
            _ => "#",
        };
    }

    /// <summary>Translated slug for the current language, otherwise the main slug.</summary>
    public static string? PickSlug(string? main, IEnumerable<(string LanguageCode, string? Slug)> translations, string? languageCode)
    {
        if (!string.IsNullOrWhiteSpace(languageCode))
        {
            foreach (var row in translations)
            {
                if (string.Equals(row.LanguageCode, languageCode, StringComparison.OrdinalIgnoreCase)
                    && !string.IsNullOrWhiteSpace(row.Slug))
                    return row.Slug.Trim();
            }
        }

        return string.IsNullOrWhiteSpace(main) ? null : main.Trim();
    }

    private static bool Has(string? slug) => !string.IsNullOrWhiteSpace(slug);
}
