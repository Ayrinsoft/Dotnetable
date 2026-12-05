using Dotnetable.Application.DTOs;
using Dotnetable.Application.Financial;
using Dotnetable.Application.Interfaces;
using Dotnetable.Domain.Entities;
using Dotnetable.Domain.Enums;
using Dotnetable.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Dotnetable.Infrastructure.Services;

public class PriceRuleService : IPriceRuleService
{
    private const int PageSize = 200;

    private readonly IDbContextFactory<AppDbContext> _contextFactory;

    public PriceRuleService(IDbContextFactory<AppDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<PagedResult<PriceRuleListItemDto>> GetPagedAsync(int? websiteId, GridQuery query, CancellationToken ct = default)
    {
        await using var lease = await DbLease.OpenAsync(_contextFactory, ct);
        var context = lease.Context;
        var q = context.PriceRules.AsNoTracking().AsQueryable();
        if (websiteId is int site)
            q = q.Where(r => r.WebsiteID == site);
        if (query.GetSearch("Name") is string name && name.Length > 0)
            q = q.Where(r => r.Name.Contains(name));

        var total = await q.CountAsync(ct);
        var rules = await q
            .OrderByDescending(r => r.Priority)
            .ThenBy(r => r.Name)
            .Skip(query.Skip)
            .Take(query.Take)
            .ToListAsync(ct);

        var categoryIds = rules.Where(r => r.ProductCategoryID != null).Select(r => r.ProductCategoryID!.Value).Distinct().ToList();
        var brandIds = rules.Where(r => r.BrandID != null).Select(r => r.BrandID!.Value).Distinct().ToList();
        var supplierIds = rules.Where(r => r.SupplierID != null).Select(r => r.SupplierID!.Value).Distinct().ToList();
        var vendorIds = rules.Where(r => r.VendorID != null).Select(r => r.VendorID!.Value).Distinct().ToList();

        var categories = categoryIds.Count == 0
            ? new Dictionary<int, string>()
            : await context.ProductCategories.AsNoTracking()
                .Where(c => categoryIds.Contains(c.ProductCategoryID))
                .ToDictionaryAsync(c => c.ProductCategoryID, c => c.Name, ct);
        var brands = brandIds.Count == 0
            ? new Dictionary<int, string>()
            : await context.Brands.AsNoTracking()
                .Where(b => brandIds.Contains(b.BrandID))
                .ToDictionaryAsync(b => b.BrandID, b => b.Name, ct);
        var suppliers = supplierIds.Count == 0
            ? new Dictionary<int, string>()
            : await context.Suppliers.AsNoTracking()
                .Where(s => supplierIds.Contains(s.SupplierID))
                .ToDictionaryAsync(s => s.SupplierID, s => s.Name, ct);
        var vendors = vendorIds.Count == 0
            ? new Dictionary<int, string>()
            : await context.Vendors.AsNoTracking()
                .Where(v => vendorIds.Contains(v.VendorID))
                .ToDictionaryAsync(v => v.VendorID, v => v.Name, ct);

        var items = rules.Select(r => new PriceRuleListItemDto
        {
            PriceRuleID = r.PriceRuleID,
            WebsiteID = r.WebsiteID,
            Name = r.Name,
            Kind = r.Kind,
            Amount = r.Amount,
            Percent = r.Percent,
            Priority = r.Priority,
            ApplyWithOther = r.ApplyWithOther,
            IsActive = r.IsActive,
            StartsOn = r.StartsOn,
            EndsOn = r.EndsOn,
            StockBelow = r.StockBelow,
            ProductID = r.ProductID,
            CategoryName = r.ProductCategoryID is int cid && categories.TryGetValue(cid, out var cn) ? cn : null,
            BrandName = r.BrandID is int bid && brands.TryGetValue(bid, out var bn) ? bn : null,
            SupplierName = r.SupplierID is int sid && suppliers.TryGetValue(sid, out var sn) ? sn : null,
            VendorName = r.VendorID is int vid && vendors.TryGetValue(vid, out var vn) ? vn : null,
        }).ToList();

        return new PagedResult<PriceRuleListItemDto> { Items = items, TotalCount = total };
    }

    public async Task<PriceRuleEditDto?> GetAsync(int priceRuleId, CancellationToken ct = default)
    {
        await using var lease = await DbLease.OpenAsync(_contextFactory, ct);
        var rule = await lease.Context.PriceRules.AsNoTracking()
            .FirstOrDefaultAsync(r => r.PriceRuleID == priceRuleId, ct);
        return rule is null ? null : ToEdit(rule);
    }

    public async Task<PriceRuleLookups> GetLookupsAsync(int websiteId, CancellationToken ct = default)
    {
        await using var lease = await DbLease.OpenAsync(_contextFactory, ct);
        var context = lease.Context;
        return new PriceRuleLookups
        {
            Categories = await context.ProductCategories.AsNoTracking()
                .Where(c => c.WebsiteID == websiteId)
                .OrderBy(c => c.Name)
                .Select(c => new PriceRuleLookupItem { Id = c.ProductCategoryID, Name = c.Name })
                .ToListAsync(ct),
            Brands = await context.Brands.AsNoTracking()
                .Where(b => b.WebsiteID == websiteId)
                .OrderBy(b => b.Name)
                .Select(b => new PriceRuleLookupItem { Id = b.BrandID, Name = b.Name })
                .ToListAsync(ct),
            Suppliers = await context.Suppliers.AsNoTracking()
                .Where(s => s.WebsiteID == websiteId)
                .OrderBy(s => s.Name)
                .Select(s => new PriceRuleLookupItem { Id = s.SupplierID, Name = s.Name })
                .ToListAsync(ct),
            Vendors = await context.Vendors.AsNoTracking()
                .Where(v => v.WebsiteID == websiteId)
                .OrderBy(v => v.Name)
                .Select(v => new PriceRuleLookupItem { Id = v.VendorID, Name = v.Name })
                .ToListAsync(ct),
        };
    }

    public async Task<PriceRuleSaveResult> SaveAsync(PriceRuleEditDto model, CancellationToken ct = default)
    {
        var error = Validate(model);
        if (error is not null)
            return new PriceRuleSaveResult { Error = error };

        await using var lease = await DbLease.OpenAsync(_contextFactory, ct);
        var context = lease.Context;
        var now = DateTime.UtcNow;
        PriceRule entity;
        if (model.PriceRuleID > 0)
        {
            entity = await context.PriceRules.FirstOrDefaultAsync(r => r.PriceRuleID == model.PriceRuleID, ct)
                     ?? throw new InvalidOperationException("Price rule not found.");
        }
        else
        {
            entity = new PriceRule { CreatedAt = now };
            context.PriceRules.Add(entity);
        }

        entity.WebsiteID = model.WebsiteID;
        entity.Name = model.Name.Trim();
        entity.Kind = model.Kind;
        entity.Amount = model.Amount;
        entity.Percent = model.Percent;
        entity.Priority = model.Priority;
        entity.ApplyWithOther = model.ApplyWithOther;
        entity.IsActive = model.IsActive;
        entity.StartsOn = Civil(model.StartsOn);
        entity.EndsOn = Civil(model.EndsOn);
        entity.ProductCategoryID = Positive(model.ProductCategoryID);
        entity.BrandID = Positive(model.BrandID);
        entity.SupplierID = Positive(model.SupplierID);
        entity.VendorID = Positive(model.VendorID);
        entity.ProductID = Positive(model.ProductID);
        entity.StockBelow = model.StockBelow;
        entity.UpdatedAt = now;
        await context.SaveChangesAsync(ct);

        var updated = await ApplyCoreAsync(context, entity.WebsiteID, variantId: null, stockSlice: false, ct);
        return new PriceRuleSaveResult
        {
            Success = true,
            PriceRuleID = entity.PriceRuleID,
            PricesUpdated = updated,
        };
    }

    public async Task<PriceRuleSaveResult> DeleteAsync(int priceRuleId, CancellationToken ct = default)
    {
        await using var lease = await DbLease.OpenAsync(_contextFactory, ct);
        var context = lease.Context;
        var entity = await context.PriceRules.FirstOrDefaultAsync(r => r.PriceRuleID == priceRuleId, ct);
        if (entity is null)
            return new PriceRuleSaveResult { Error = "Price rule not found." };
        var websiteId = entity.WebsiteID;
        context.PriceRules.Remove(entity);
        await context.SaveChangesAsync(ct);
        var updated = await ApplyCoreAsync(context, websiteId, variantId: null, stockSlice: false, ct);
        return new PriceRuleSaveResult { Success = true, PricesUpdated = updated };
    }

    public async Task<int> ApplyWebsiteAsync(int websiteId, CancellationToken ct = default)
    {
        await using var lease = await DbLease.OpenAsync(_contextFactory, ct);
        return await ApplyCoreAsync(lease.Context, websiteId, variantId: null, stockSlice: false, ct);
    }

    public async Task ApplyVariantAsync(int websiteId, int productVariantId, CancellationToken ct = default)
    {
        await using var lease = await DbLease.OpenAsync(_contextFactory, ct);
        await ApplyCoreAsync(lease.Context, websiteId, productVariantId, stockSlice: false, ct);
    }

    public async Task SweepAsync(CancellationToken ct = default)
    {
        await using var lease = await DbLease.OpenAsync(_contextFactory, ct);
        var context = lease.Context;
        var today = PriceRuleMath.CivilToday();
        var rules = await context.PriceRules.AsNoTracking()
            .Where(r => r.IsActive)
            .Select(r => new { r.WebsiteID, r.StartsOn, r.EndsOn, r.StockBelow })
            .ToListAsync(ct);
        if (rules.Count == 0) return;

        var states = await context.PriceRuleSiteStates.ToDictionaryAsync(s => s.WebsiteID, ct);
        foreach (var siteId in rules.Select(r => r.WebsiteID).Distinct())
        {
            var siteRules = rules.Where(r => r.WebsiteID == siteId).ToList();
            var open = siteRules.Where(r => PriceRuleMath.IsOpen(r.StartsOn, r.EndsOn, today)).ToList();
            states.TryGetValue(siteId, out var state);
            var dateDue = state is null || state.AppliedOn.Date != today;
            if (dateDue)
            {
                await ApplyCoreAsync(context, siteId, variantId: null, stockSlice: false, ct);
                continue;
            }

            if (open.Any(r => r.StockBelow != null))
                await ApplyCoreAsync(context, siteId, variantId: null, stockSlice: true, ct);
        }
    }

    private async Task<int> ApplyCoreAsync(
        AppDbContext context, int websiteId, int? variantId, bool stockSlice, CancellationToken ct)
    {
        var today = PriceRuleMath.CivilToday();
        var stored = await context.PriceRules.AsNoTracking()
            .Where(r => r.WebsiteID == websiteId && r.IsActive)
            .ToListAsync(ct);
        var open = stored.Where(r => PriceRuleMath.IsOpen(r.StartsOn, r.EndsOn, today)).ToList();
        var prepared = await PrepareAsync(context, websiteId, open, ct);
        var maxBelow = open.Where(r => r.StockBelow != null).Select(r => r.StockBelow!.Value).DefaultIfEmpty(0).Max();
        var rate = await SiteFx.UsdToLocalAsync(context, websiteId, ct);
        var changed = 0;

        changed += await ApplyListingsAsync(context, websiteId, variantId, stockSlice, maxBelow, prepared, rate, ct);
        changed += await ApplyVariantsAsync(context, websiteId, variantId, stockSlice, maxBelow, prepared, rate, ct);

        var state = await context.PriceRuleSiteStates.FirstOrDefaultAsync(s => s.WebsiteID == websiteId, ct);
        if (state is null)
        {
            state = new PriceRuleSiteState { WebsiteID = websiteId };
            context.PriceRuleSiteStates.Add(state);
        }
        state.AppliedOn = today;
        await context.SaveChangesAsync(ct);
        return changed;
    }

    private async Task<int> ApplyListingsAsync(
        AppDbContext context,
        int websiteId,
        int? variantId,
        bool stockSlice,
        int maxBelow,
        PreparedRules prepared,
        decimal rate,
        CancellationToken ct)
    {
        var changed = 0;
        var lastId = 0;
        while (true)
        {
            var q = context.VendorProducts
                .Where(vp => vp.WebsiteID == websiteId && vp.VendorProductID > lastId);
            if (variantId is int one)
                q = q.Where(vp => vp.ProductVariantID == one);
            if (stockSlice)
            {
                q = q.Where(vp => vp.PriceRuleUsesStock
                    || (maxBelow > 0 && vp.StockQuantity >= 0 && vp.StockQuantity < maxBelow));
            }

            var rows = await q.OrderBy(vp => vp.VendorProductID).Take(PageSize)
                .Include(vp => vp.ProductVariant)
                .ThenInclude(v => v.Product)
                .ToListAsync(ct);
            if (rows.Count == 0) break;
            lastId = rows[^1].VendorProductID;

            foreach (var row in rows)
            {
                if (row.OverridePriceLocal is not null)
                {
                    if (RevertListing(row)) changed++;
                    continue;
                }

                var stock = row.StockQuantity < 0 ? (int?)null : row.StockQuantity;
                var matched = Match(prepared, row.ProductVariant.ProductID, row.ProductVariant.Product.BrandID,
                    row.VendorID, row.ProductVariantID, stock);
                if (ApplyListing(row, matched, rate)) changed++;
            }

            await context.SaveChangesAsync(ct);
            if (rows.Count < PageSize) break;
        }

        return changed;
    }

    private async Task<int> ApplyVariantsAsync(
        AppDbContext context,
        int websiteId,
        int? variantId,
        bool stockSlice,
        int maxBelow,
        PreparedRules prepared,
        decimal rate,
        CancellationToken ct)
    {
        var stockByVariant = await LoadStockSumsAsync(context, websiteId, variantId, ct);
        var changed = 0;
        var lastId = 0;
        while (true)
        {
            var q = context.ProductVariants
                .Where(v => v.WebsiteID == websiteId && v.ProductVariantID > lastId);
            if (variantId is int one)
                q = q.Where(v => v.ProductVariantID == one);
            if (stockSlice)
            {
                var low = stockByVariant.Where(p => maxBelow > 0 && p.Value < maxBelow).Select(p => p.Key).ToList();
                q = q.Where(v => v.PriceRuleUsesStock || low.Contains(v.ProductVariantID));
            }

            var rows = await q.OrderBy(v => v.ProductVariantID).Take(PageSize)
                .Include(v => v.Product)
                .ToListAsync(ct);
            if (rows.Count == 0) break;
            lastId = rows[^1].ProductVariantID;

            foreach (var row in rows)
            {
                stockByVariant.TryGetValue(row.ProductVariantID, out var sum);
                int? stock = stockByVariant.ContainsKey(row.ProductVariantID) ? sum : null;
                var matched = Match(prepared, row.ProductID, row.Product.BrandID, vendorId: null, row.ProductVariantID, stock);
                if (ApplyVariant(row, matched, rate)) changed++;
            }

            await context.SaveChangesAsync(ct);
            if (rows.Count < PageSize) break;
        }

        return changed;
    }

    private static bool ApplyListing(VendorProduct row, List<PriceRuleMath.Input> matched, decimal rate)
    {
        if (matched.Count == 0 && !row.PriceRuleManaged)
            return false;

        var basePrice = row.PriceRuleManaged ? row.UnruledReferencePrice ?? row.ReferencePrice : row.ReferencePrice;
        var result = PriceRuleMath.Apply(basePrice, matched);
        if (matched.Count == 0)
        {
            row.ReferencePrice = basePrice;
            row.ReferencePriceUsd = ScaleUsd(row.ReferencePrice, row.ReferencePriceUsd, basePrice, rate);
            row.UnruledReferencePrice = null;
            row.PriceRuleManaged = false;
            row.PriceRuleUsesStock = false;
            return true;
        }

        var same = row.PriceRuleManaged
            && row.ReferencePrice == result.Price
            && row.UnruledReferencePrice == basePrice
            && row.PriceRuleUsesStock == result.UsedStockRule;
        if (same) return false;

        var oldLocal = row.ReferencePrice;
        var oldUsd = row.ReferencePriceUsd;
        row.UnruledReferencePrice = basePrice;
        row.PriceRuleManaged = true;
        row.PriceRuleUsesStock = result.UsedStockRule;
        row.ReferencePrice = result.Price;
        row.ReferencePriceUsd = ScaleUsd(oldLocal, oldUsd, result.Price, rate);
        return true;
    }

    private static bool RevertListing(VendorProduct row)
    {
        if (!row.PriceRuleManaged) return false;
        var basePrice = row.UnruledReferencePrice ?? row.ReferencePrice;
        row.ReferencePriceUsd = ScaleUsd(row.ReferencePrice, row.ReferencePriceUsd, basePrice, rate: 0);
        row.ReferencePrice = basePrice;
        row.UnruledReferencePrice = null;
        row.PriceRuleManaged = false;
        row.PriceRuleUsesStock = false;
        return true;
    }

    private static bool ApplyVariant(ProductVariant row, List<PriceRuleMath.Input> matched, decimal rate)
    {
        if (matched.Count == 0 && !row.PriceRuleManaged)
            return false;

        var basePrice = row.PriceRuleManaged ? row.UnruledReferencePrice ?? row.ReferencePrice : row.ReferencePrice;
        decimal? baseCompare = row.PriceRuleManaged ? row.UnruledCompareAtPrice : row.CompareAtPrice;
        decimal? baseCompareUsd = row.PriceRuleManaged ? row.UnruledCompareAtPriceUsd : row.CompareAtPriceUsd;
        var result = PriceRuleMath.Apply(basePrice, matched);
        if (matched.Count == 0)
        {
            row.ReferencePrice = basePrice;
            row.ReferencePriceUsd = ScaleUsd(row.ReferencePrice, row.ReferencePriceUsd, basePrice, rate);
            row.CompareAtPrice = baseCompare;
            row.CompareAtPriceUsd = baseCompareUsd;
            ClearVariantRule(row);
            return true;
        }

        var compare = result.DiscountSetsCompareAt ? basePrice : baseCompare;
        var compareUsd = result.DiscountSetsCompareAt
            ? (rate > 0 ? StockCost.ToUsd(basePrice, rate) : row.ReferencePriceUsd)
            : baseCompareUsd;
        if (compareUsd == 0) compareUsd = null;

        var same = row.PriceRuleManaged
            && row.ReferencePrice == result.Price
            && row.UnruledReferencePrice == basePrice
            && row.CompareAtPrice == compare
            && row.PriceRuleUsesStock == result.UsedStockRule;
        if (same) return false;

        var oldLocal = row.ReferencePrice;
        var oldUsd = row.ReferencePriceUsd;
        row.UnruledReferencePrice = basePrice;
        row.UnruledCompareAtPrice = baseCompare;
        row.UnruledCompareAtPriceUsd = baseCompareUsd;
        row.PriceRuleManaged = true;
        row.PriceRuleUsesStock = result.UsedStockRule;
        row.ReferencePrice = result.Price;
        row.ReferencePriceUsd = ScaleUsd(oldLocal, oldUsd, result.Price, rate);
        row.CompareAtPrice = compare;
        row.CompareAtPriceUsd = compareUsd;
        return true;
    }

    private static void ClearVariantRule(ProductVariant row)
    {
        row.UnruledReferencePrice = null;
        row.UnruledCompareAtPrice = null;
        row.UnruledCompareAtPriceUsd = null;
        row.PriceRuleManaged = false;
        row.PriceRuleUsesStock = false;
    }

    private static decimal ScaleUsd(decimal oldLocal, decimal oldUsd, decimal newLocal, decimal rate)
    {
        if (newLocal == oldLocal && oldUsd > 0) return oldUsd;
        if (rate > 0)
        {
            var usd = StockCost.ToUsd(newLocal, rate);
            if (usd > 0) return usd;
        }
        if (oldLocal > 0 && oldUsd > 0)
            return Math.Round(newLocal * oldUsd / oldLocal, 4, MidpointRounding.AwayFromZero);
        return oldUsd;
    }

    private static List<PriceRuleMath.Input> Match(
        PreparedRules prepared, int productId, int? brandId, int? vendorId, int variantId, int? stock)
    {
        var matched = new List<PriceRuleMath.Input>();
        foreach (var rule in prepared.Rules)
        {
            if (rule.ProductID is int product && product != productId) continue;
            if (rule.BrandID is int brand && brand != brandId) continue;
            if (rule.VendorID is int vendor && vendor != vendorId) continue;
            if (rule.CategoryIds is not null)
            {
                if (!prepared.Categories.TryGetValue(productId, out var cats) || !cats.Overlaps(rule.CategoryIds))
                    continue;
            }
            if (rule.SupplierID is int supplier)
            {
                if (!prepared.SupplierVariants.TryGetValue(supplier, out var variants) || !variants.Contains(variantId))
                    continue;
            }
            if (rule.StockBelow is int below && (stock is null || stock < 0 || stock >= below))
                continue;

            matched.Add(new PriceRuleMath.Input(
                rule.Id, rule.Kind, rule.Amount, rule.Percent, rule.Priority, rule.ApplyWithOther, rule.StockBelow != null));
        }

        return matched;
    }

    private static async Task<PreparedRules> PrepareAsync(
        AppDbContext context, int websiteId, List<PriceRule> open, CancellationToken ct)
    {
        var categories = new Dictionary<int, HashSet<int>>();
        var needsCategory = open.Any(r => r.ProductCategoryID != null);
        if (needsCategory)
        {
            var tree = await context.ProductCategories.AsNoTracking()
                .Where(c => c.WebsiteID == websiteId)
                .Select(c => new { c.ProductCategoryID, c.ParentCategoryID })
                .ToListAsync(ct);
            var children = tree.Where(c => c.ParentCategoryID != null)
                .GroupBy(c => c.ParentCategoryID!.Value)
                .ToDictionary(g => g.Key, g => g.Select(c => c.ProductCategoryID).ToList());

            var maps = await context.ProductCategoryMaps.AsNoTracking()
                .Where(m => m.Product.WebsiteID == websiteId)
                .Select(m => new { m.ProductID, m.ProductCategoryID })
                .ToListAsync(ct);
            foreach (var map in maps)
            {
                if (!categories.TryGetValue(map.ProductID, out var set))
                {
                    set = new HashSet<int>();
                    categories[map.ProductID] = set;
                }
                set.Add(map.ProductCategoryID);
            }

            HashSet<int> Expand(int root)
            {
                var set = new HashSet<int>();
                var stack = new Stack<int>();
                stack.Push(root);
                while (stack.Count > 0)
                {
                    var id = stack.Pop();
                    if (!set.Add(id)) continue;
                    if (children.TryGetValue(id, out var kids))
                    {
                        foreach (var kid in kids) stack.Push(kid);
                    }
                }
                return set;
            }

            var prepared = open
                .OrderByDescending(r => r.Priority)
                .ThenBy(r => r.PriceRuleID)
                .Select(r => new PreparedRule(
                    r.PriceRuleID, r.Kind, r.Amount, r.Percent, r.Priority, r.ApplyWithOther,
                    r.ProductID, r.BrandID, r.VendorID, r.SupplierID, r.StockBelow,
                    r.ProductCategoryID is int cid ? Expand(cid) : null))
                .ToList();
            var suppliers = await LoadSuppliersAsync(context, websiteId, open, ct);
            return new PreparedRules(prepared, categories, suppliers);
        }

        var plain = open
            .OrderByDescending(r => r.Priority)
            .ThenBy(r => r.PriceRuleID)
            .Select(r => new PreparedRule(
                r.PriceRuleID, r.Kind, r.Amount, r.Percent, r.Priority, r.ApplyWithOther,
                r.ProductID, r.BrandID, r.VendorID, r.SupplierID, r.StockBelow, null))
            .ToList();
        return new PreparedRules(plain, categories, await LoadSuppliersAsync(context, websiteId, open, ct));
    }

    private static async Task<Dictionary<int, HashSet<int>>> LoadSuppliersAsync(
        AppDbContext context, int websiteId, List<PriceRule> open, CancellationToken ct)
    {
        var result = new Dictionary<int, HashSet<int>>();
        var supplierIds = open.Where(r => r.SupplierID != null).Select(r => r.SupplierID!.Value).Distinct().ToList();
        if (supplierIds.Count == 0) return result;

        var pairs = await context.StockMovements.AsNoTracking()
            .Where(m => m.WebsiteID == websiteId && m.SupplierID != null && supplierIds.Contains(m.SupplierID.Value))
            .Select(m => new { SupplierID = m.SupplierID!.Value, m.ProductVariantID })
            .Distinct()
            .ToListAsync(ct);
        foreach (var pair in pairs)
        {
            if (!result.TryGetValue(pair.SupplierID, out var set))
            {
                set = new HashSet<int>();
                result[pair.SupplierID] = set;
            }
            set.Add(pair.ProductVariantID);
        }

        return result;
    }

    private static async Task<Dictionary<int, int>> LoadStockSumsAsync(
        AppDbContext context, int websiteId, int? variantId, CancellationToken ct)
    {
        var q = context.VendorProducts.AsNoTracking()
            .Where(vp => vp.WebsiteID == websiteId && vp.StockQuantity >= 0);
        if (variantId is int one)
            q = q.Where(vp => vp.ProductVariantID == one);
        var rows = await q.Select(vp => new { vp.ProductVariantID, vp.StockQuantity }).ToListAsync(ct);
        return rows
            .GroupBy(r => r.ProductVariantID)
            .ToDictionary(g => g.Key, g => g.Sum(r => r.StockQuantity));
    }

    private static string? Validate(PriceRuleEditDto model)
    {
        if (model.WebsiteID <= 0) return "Website is required.";
        if (string.IsNullOrWhiteSpace(model.Name)) return "Name is required.";
        if (model.Name.Trim().Length > 200) return "Name must be at most 200 characters.";
        if (model.Kind is not ((byte)PriceRuleKind.Markup or (byte)PriceRuleKind.Underlay or (byte)PriceRuleKind.Discount))
            return "Rule kind is required.";
        if (model.Amount < 0 || model.Percent < 0) return "Amount and percent cannot be negative.";
        if (model.Amount == 0 && model.Percent == 0) return "Enter a fixed amount, a percent, or both.";
        if (model.StartsOn is DateTime start && model.EndsOn is DateTime end && end.Date < start.Date)
            return "The end date is before the start date.";
        if (model.StockBelow is int below && below <= 0) return "Stock threshold must be at least 1.";
        return null;
    }

    private static PriceRuleEditDto ToEdit(PriceRule rule) => new()
    {
        PriceRuleID = rule.PriceRuleID,
        WebsiteID = rule.WebsiteID,
        Name = rule.Name,
        Kind = rule.Kind,
        Amount = rule.Amount,
        Percent = rule.Percent,
        Priority = rule.Priority,
        ApplyWithOther = rule.ApplyWithOther,
        IsActive = rule.IsActive,
        StartsOn = rule.StartsOn,
        EndsOn = rule.EndsOn,
        ProductCategoryID = rule.ProductCategoryID,
        BrandID = rule.BrandID,
        SupplierID = rule.SupplierID,
        VendorID = rule.VendorID,
        ProductID = rule.ProductID,
        StockBelow = rule.StockBelow,
    };

    private static DateTime? Civil(DateTime? value) =>
        value is DateTime date ? DateTime.SpecifyKind(date.Date, DateTimeKind.Utc) : null;

    private static int? Positive(int? id) => id is > 0 ? id : null;

    private sealed record PreparedRule(
        int Id,
        byte Kind,
        decimal Amount,
        decimal Percent,
        int Priority,
        bool ApplyWithOther,
        int? ProductID,
        int? BrandID,
        int? VendorID,
        int? SupplierID,
        int? StockBelow,
        HashSet<int>? CategoryIds);

    private sealed record PreparedRules(
        List<PreparedRule> Rules,
        Dictionary<int, HashSet<int>> Categories,
        Dictionary<int, HashSet<int>> SupplierVariants);
}
