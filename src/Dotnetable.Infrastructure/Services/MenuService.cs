using Dotnetable.Application.Content;
using Dotnetable.Application.DTOs;
using Dotnetable.Application.Interfaces;
using Dotnetable.Domain.Entities;
using Dotnetable.Domain.Enums;
using Dotnetable.Infrastructure.Data;
using Dotnetable.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;

namespace Dotnetable.Infrastructure.Services;

public class MenuService : IMenuService
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;

    public MenuService(IDbContextFactory<AppDbContext> contextFactory) => _contextFactory = contextFactory;

    // ── Menus ───────────────────────────────────────────────────────

    public async Task<List<Menu>> GetMenusAsync(int? websiteId, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        var q = _context.Menus.AsNoTracking();
        if (websiteId is int wid)
            q = q.Where(m => m.WebsiteID == wid);
        return await q.OrderBy(m => m.Location).ThenBy(m => m.Name).ToListAsync(ct);
    }

    public async Task<PagedResult<Menu>> GetMenusPagedAsync(int? websiteId, GridQuery query, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        var q = _context.Menus.AsNoTracking().Include(m => m.MenuItems).AsQueryable();
        if (websiteId is int wid)
            q = q.Where(m => m.WebsiteID == wid);

        if (query.GetSearch(nameof(Menu.Name)) is string name)
            q = q.Where(m => m.Name.Contains(name));
        if (query.GetSearch(nameof(Menu.Location)) is string loc && byte.TryParse(loc, out var location))
            q = q.Where(m => m.Location == location);
        if (query.GetSearch(nameof(Menu.IsActive)) is string active && bool.TryParse(active, out var isActive))
            q = q.Where(m => m.IsActive == isActive);

        var total = await q.CountAsync(ct);
        var items = await q
            .ApplyOrderBy(query.OrderBy, nameof(Menu.MenuID))
            .Skip(query.Skip).Take(query.Take)
            .ToListAsync(ct);

        return new PagedResult<Menu> { Items = items, TotalCount = total };
    }

    public async Task<Menu?> GetMenuAsync(int menuId, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        return await _context.Menus.FindAsync([menuId], ct);
    }

    public async Task<Menu> CreateMenuAsync(Menu menu, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        _context.Menus.Add(menu);
        await _context.SaveChangesAsync(ct);
        return menu;
    }

    public async Task UpdateMenuAsync(Menu menu, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        _context.Menus.Update(menu);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteMenuAsync(int menuId, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        var menu = await _context.Menus
            .Include(m => m.MenuItems).ThenInclude(i => i.MenuItemTranslations)
            .FirstOrDefaultAsync(m => m.MenuID == menuId, ct);
        if (menu is null) return;

        // Children reference their parent item (self FK), so clear translations, then items, then the menu.
        foreach (var item in menu.MenuItems)
            _context.MenuItemTranslations.RemoveRange(item.MenuItemTranslations);
        _context.MenuItems.RemoveRange(menu.MenuItems);
        _context.Menus.Remove(menu);
        await _context.SaveChangesAsync(ct);
    }

    // ── Items ───────────────────────────────────────────────────────

    public async Task<List<MenuItem>> GetItemsAsync(int menuId, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        return await _context.MenuItems.AsNoTracking()
            .Where(i => i.MenuID == menuId)
            .OrderBy(i => i.SortOrder).ThenBy(i => i.MenuItemID)
            .ToListAsync(ct);
    }

    public async Task<MenuItem?> GetItemAsync(int itemId, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        return await _context.MenuItems.FindAsync([itemId], ct);
    }

    public async Task<MenuItem> CreateItemAsync(MenuItem item, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        _context.MenuItems.Add(item);
        await _context.SaveChangesAsync(ct);
        return item;
    }

    public async Task UpdateItemAsync(MenuItem item, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        _context.MenuItems.Update(item);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteItemAsync(int itemId, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        var item = await _context.MenuItems
            .Include(i => i.MenuItemTranslations)
            .Include(i => i.InverseParentItem)
            .FirstOrDefaultAsync(i => i.MenuItemID == itemId, ct);
        if (item is null) return;

        // Promote any children to this item's parent so the FK never dangles.
        foreach (var child in item.InverseParentItem)
            child.ParentItemID = item.ParentItemID;

        _context.MenuItemTranslations.RemoveRange(item.MenuItemTranslations);
        _context.MenuItems.Remove(item);
        await _context.SaveChangesAsync(ct);
    }

    // ── Translations ────────────────────────────────────────────────

    public async Task<List<MenuItemTranslation>> GetItemTranslationsAsync(int itemId, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        return await _context.MenuItemTranslations.AsNoTracking()
            .Where(t => t.MenuItemID == itemId)
            .ToListAsync(ct);
    }

    public async Task SetItemTranslationsAsync(int itemId, IReadOnlyDictionary<string, string> titlesByLanguage, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        var existing = await _context.MenuItemTranslations
            .Where(t => t.MenuItemID == itemId)
            .ToListAsync(ct);

        foreach (var (languageCode, title) in titlesByLanguage)
        {
            var current = existing.FirstOrDefault(t =>
                string.Equals(t.LanguageCode, languageCode, StringComparison.OrdinalIgnoreCase));

            if (string.IsNullOrWhiteSpace(title))
            {
                if (current is not null) _context.MenuItemTranslations.Remove(current);
                continue;
            }

            if (current is null)
                _context.MenuItemTranslations.Add(new MenuItemTranslation
                {
                    MenuItemID = itemId,
                    LanguageCode = languageCode,
                    Title = title.Trim(),
                });
            else
                current.Title = title.Trim();
        }

        await _context.SaveChangesAsync(ct);
    }

    // ── Public read ─────────────────────────────────────────────────

    public async Task<MenuDto?> GetByLocationAsync(int websiteId, MenuLocation location, string? languageCode = null, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        var menu = await LoadActiveMenusQuery(_context, websiteId)
            .FirstOrDefaultAsync(m => m.Location == (byte)location, ct);
        return menu is null ? null : await ProjectAsync(_context, menu, languageCode, ct);
    }

    public async Task<List<MenuDto>> GetActiveMenusAsync(int websiteId, string? languageCode = null, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        var menus = await LoadActiveMenusQuery(_context, websiteId).ToListAsync(ct);
        var result = new List<MenuDto>(menus.Count);
        foreach (var menu in menus)
            result.Add(await ProjectAsync(_context, menu, languageCode, ct));
        return result;
    }

    // Takes the caller's context: an IQueryable is only valid while the context that built it is
    // alive, so it must not open one of its own.
    private static IQueryable<Menu> LoadActiveMenusQuery(AppDbContext _context, int websiteId) =>
        _context.Menus.AsNoTracking()
            .Where(m => m.WebsiteID == websiteId && m.IsActive)
            .Include(m => m.MenuItems.Where(i => i.IsActive))
                .ThenInclude(i => i.MenuItemTranslations)
            .OrderBy(m => m.Location);

    // ── Projection helpers ──────────────────────────────────────────

    private static async Task<MenuDto> ProjectAsync(AppDbContext context, Menu menu, string? languageCode, CancellationToken ct)
    {
        var items = menu.MenuItems.Where(i => i.IsActive).ToList();
        var slugs = await LoadSlugsAsync(context, items, languageCode, ct);
        var byParent = items.ToLookup(i => i.ParentItemID);

        return new MenuDto
        {
            MenuID = menu.MenuID,
            Name = menu.Name,
            Location = (MenuLocation)menu.Location,
            Items = BuildChildren(null, byParent, languageCode, slugs),
        };
    }

    private static IReadOnlyList<MenuItemDto> BuildChildren(
        int? parentId,
        ILookup<int?, MenuItem> byParent,
        string? languageCode,
        IReadOnlyDictionary<(byte Type, int Id), string> slugs)
    {
        var children = byParent[parentId].OrderBy(i => i.SortOrder).ThenBy(i => i.MenuItemID);

        return children.Select(item => new MenuItemDto
        {
            MenuItemID = item.MenuItemID,
            Title = LocalizedTitle(item, languageCode),
            Url = ResolveUrl(item, slugs),
            Icon = item.Icon,
            CssClass = item.CssClass,
            OpenInNewTab = item.OpenInNewTab,
            Children = BuildChildren(item.MenuItemID, byParent, languageCode, slugs),
        }).ToList();
    }

    private static string LocalizedTitle(MenuItem item, string? languageCode)
    {
        if (!string.IsNullOrWhiteSpace(languageCode))
        {
            var t = item.MenuItemTranslations.FirstOrDefault(x =>
                string.Equals(x.LanguageCode, languageCode, StringComparison.OrdinalIgnoreCase));
            if (t is not null && !string.IsNullOrWhiteSpace(t.Title)) return t.Title;
        }
        return item.Title;
    }

    /// <summary>
    /// A filled URL wins. Otherwise the public slug route for that type (quiz routes stay numeric).
    /// </summary>
    private static string ResolveUrl(MenuItem item, IReadOnlyDictionary<(byte Type, int Id), string> slugs)
    {
        string? Slug(MenuItemType type, int? id) =>
            id is int value && slugs.TryGetValue(((byte)type, value), out var slug) ? slug : null;

        return MenuUrls.Resolve(new MenuLinkTarget(
            item.ItemType,
            item.Url,
            Slug(MenuItemType.Page, item.PageID),
            Slug(MenuItemType.Post, item.PostID),
            Slug(MenuItemType.Category, item.CategoryID),
            Slug(MenuItemType.Product, item.ProductID),
            Slug(MenuItemType.ProductCategory, item.ProductCategoryID),
            Slug(MenuItemType.Brand, item.BrandID),
            Slug(MenuItemType.Vendor, item.VendorID),
            item.QuizID,
            item.QuizCategoryID));
    }

    private static async Task<Dictionary<(byte Type, int Id), string>> LoadSlugsAsync(
        AppDbContext context, IReadOnlyList<MenuItem> items, string? languageCode, CancellationToken ct)
    {
        var map = new Dictionary<(byte Type, int Id), string>();
        var pending = items.Where(i => string.IsNullOrWhiteSpace(i.Url)).ToList();
        if (pending.Count == 0) return map;

        void Put(MenuItemType type, int id, string? slug)
        {
            if (!string.IsNullOrWhiteSpace(slug))
                map[((byte)type, id)] = slug;
        }

        static List<int> Ids(IEnumerable<MenuItem> rows, MenuItemType type, Func<MenuItem, int?> id) =>
            rows.Where(i => i.ItemType == (byte)type).Select(id).Where(v => v is > 0).Select(v => v!.Value).Distinct().ToList();

        var pageIds = Ids(pending, MenuItemType.Page, i => i.PageID);
        if (pageIds.Count > 0)
        {
            var pages = await context.Pages.AsNoTracking().Include(p => p.PageTranslations)
                .Where(p => pageIds.Contains(p.PageID)).ToListAsync(ct);
            foreach (var page in pages)
                Put(MenuItemType.Page, page.PageID, MenuUrls.PickSlug(page.Slug, page.PageTranslations.Select(t => (t.LanguageCode, (string?)t.Slug)), languageCode));
        }

        var postIds = Ids(pending, MenuItemType.Post, i => i.PostID);
        if (postIds.Count > 0)
        {
            var posts = await context.Posts.AsNoTracking().Include(p => p.PostTranslations)
                .Where(p => postIds.Contains(p.PostID)).ToListAsync(ct);
            foreach (var post in posts)
                Put(MenuItemType.Post, post.PostID, MenuUrls.PickSlug(post.Slug, post.PostTranslations.Select(t => (t.LanguageCode, (string?)t.Slug)), languageCode));
        }

        var categoryIds = Ids(pending, MenuItemType.Category, i => i.CategoryID);
        if (categoryIds.Count > 0)
        {
            var categories = await context.Categories.AsNoTracking().Include(c => c.CategoryTranslations)
                .Where(c => categoryIds.Contains(c.CategoryID)).ToListAsync(ct);
            foreach (var category in categories)
                Put(MenuItemType.Category, category.CategoryID, MenuUrls.PickSlug(category.Slug, category.CategoryTranslations.Select(t => (t.LanguageCode, (string?)t.Slug)), languageCode));
        }

        var productIds = Ids(pending, MenuItemType.Product, i => i.ProductID);
        if (productIds.Count > 0)
        {
            var products = await context.Products.AsNoTracking().Include(p => p.ProductTranslations)
                .Where(p => productIds.Contains(p.ProductID)).ToListAsync(ct);
            foreach (var product in products)
                Put(MenuItemType.Product, product.ProductID, MenuUrls.PickSlug(product.Slug, product.ProductTranslations.Select(t => (t.LanguageCode, (string?)t.Slug)), languageCode));
        }

        var productCategoryIds = Ids(pending, MenuItemType.ProductCategory, i => i.ProductCategoryID);
        if (productCategoryIds.Count > 0)
        {
            var productCategories = await context.ProductCategories.AsNoTracking().Include(c => c.ProductCategoryTranslations)
                .Where(c => productCategoryIds.Contains(c.ProductCategoryID)).ToListAsync(ct);
            foreach (var category in productCategories)
                Put(MenuItemType.ProductCategory, category.ProductCategoryID, MenuUrls.PickSlug(category.Slug, category.ProductCategoryTranslations.Select(t => (t.LanguageCode, (string?)t.Slug)), languageCode));
        }

        var brandIds = Ids(pending, MenuItemType.Brand, i => i.BrandID);
        if (brandIds.Count > 0)
        {
            var brands = await context.Brands.AsNoTracking().Include(b => b.BrandTranslations)
                .Where(b => brandIds.Contains(b.BrandID)).ToListAsync(ct);
            foreach (var brand in brands)
                Put(MenuItemType.Brand, brand.BrandID, MenuUrls.PickSlug(brand.Slug, brand.BrandTranslations.Select(t => (t.LanguageCode, (string?)t.Slug)), languageCode));
        }

        var vendorIds = Ids(pending, MenuItemType.Vendor, i => i.VendorID);
        if (vendorIds.Count > 0)
        {
            var vendors = await context.Vendors.AsNoTracking()
                .Where(v => vendorIds.Contains(v.VendorID))
                .Select(v => new { v.VendorID, v.Slug })
                .ToListAsync(ct);
            foreach (var vendor in vendors)
                Put(MenuItemType.Vendor, vendor.VendorID, vendor.Slug);
        }

        return map;
    }

}
