using Dotnetable.Application.DTOs;
using Dotnetable.Application.Financial;
using Dotnetable.Domain.Entities;
using Dotnetable.Domain.Enums;
using Dotnetable.Infrastructure.Data;
using Dotnetable.Infrastructure.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Dotnetable.Tests.Services;

public class PriceRuleTests
{
    [Fact]
    public void Markup_FixedPlusPercent_MatchesTheExample()
    {
        var result = PriceRuleMath.Apply(1_000_000m,
        [
            new PriceRuleMath.Input(1, (byte)PriceRuleKind.Markup, 10_000m, 1.5m, 1, false, false),
        ]);
        result.Price.Should().Be(1_025_000m);
        result.DiscountSetsCompareAt.Should().BeFalse();
    }

    [Fact]
    public void HigherPriorityExclusive_StopsLowerRules()
    {
        var result = PriceRuleMath.Apply(1_000_000m,
        [
            new PriceRuleMath.Input(1, (byte)PriceRuleKind.Markup, 0, 10m, 10, false, false),
            new PriceRuleMath.Input(2, (byte)PriceRuleKind.Discount, 0, 50m, 1, true, false),
        ]);
        result.Price.Should().Be(1_100_000m);
        result.DiscountSetsCompareAt.Should().BeFalse();
    }

    [Fact]
    public void ApplyWithOther_StacksOntoTheRunningPrice()
    {
        var result = PriceRuleMath.Apply(1_000_000m,
        [
            new PriceRuleMath.Input(1, (byte)PriceRuleKind.Markup, 0, 10m, 10, true, false),
            new PriceRuleMath.Input(2, (byte)PriceRuleKind.Discount, 0, 10m, 1, false, false),
        ]);
        result.Price.Should().Be(990_000m);
        result.DiscountSetsCompareAt.Should().BeTrue();
    }

    [Fact]
    public void Underlay_Lowers_AndDiscount_KeepsCompareAt()
    {
        PriceRuleMath.Adjust((byte)PriceRuleKind.Underlay, 1_000_000m, 10_000m, 1.5m).Should().Be(975_000m);
        PriceRuleMath.Adjust((byte)PriceRuleKind.Discount, 100m, 0, 10m).Should().Be(90m);
    }

    [Fact]
    public async Task Save_AppliesCategoryChild_Stock_Supplier_AndDate_OntoTheStoredPrice()
    {
        var opts = new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        await using var context = new AppDbContext(opts);
        var service = new PriceRuleService(new TestDbContextFactory(opts));
        var today = PriceRuleMath.CivilToday();

        context.Currencies.Add(new Currency { CurrencyCode = "IRR", Name = "Rial", Symbol = "﷼", DecimalDigits = 0, IsActive = true });
        context.Websites.Add(new Website
        {
            WebsiteID = 1, TradeName = "Shop", BrandName = "Shop", WebsiteAddress = "shop.local",
            AuthCode = Guid.NewGuid(), Active = true, Manager = "M", Mobile = "1", Email = "a@b.c",
            RegisterDate = DateOnly.FromDateTime(DateTime.Today), DefaultLanguageCode = "fa", DefaultCurrencyCode = "IRR",
        });
        context.CurrencyRates.Add(new CurrencyRate
        {
            WebsiteID = 1, CurrencyCode = "IRR", USDToCurrency = 500_000m, IsDefault = true, LastUpdate = DateTime.UtcNow,
        });
        context.ProductCategories.Add(new ProductCategory
        {
            ProductCategoryID = 5, WebsiteID = 1, Name = "Steel", Slug = "steel", IsActive = true,
        });
        context.ProductCategories.Add(new ProductCategory
        {
            ProductCategoryID = 6, WebsiteID = 1, ParentCategoryID = 5, Name = "Pipe", Slug = "pipe", IsActive = true,
        });
        context.Suppliers.Add(new Supplier { SupplierID = 4, WebsiteID = 1, Name = "Mill", IsActive = true, CreatedAt = DateTime.UtcNow });
        context.Products.AddRange(
            new Product { ProductID = 1, WebsiteID = 1, Slug = "pipe", Title = "Pipe", IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Product { ProductID = 2, WebsiteID = 1, Slug = "other", Title = "Other", IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow });
        context.ProductCategoryMaps.Add(new ProductCategoryMap { ProductID = 1, ProductCategoryID = 6, IsPrimary = true });
        context.ProductVariants.AddRange(
            Variant(1, 1, 1_000_000m),
            Variant(2, 2, 1_000_000m),
            Variant(3, 2, 1_000_000m));
        context.Vendors.Add(new Vendor { VendorID = 1, WebsiteID = 1, Name = "Store", Slug = "store", IsActive = true });
        context.VendorProducts.AddRange(
            Listing(1, 1, 1_000_000m, stock: 10),
            Listing(2, 2, 1_000_000m, stock: 49),
            Listing(3, 3, 1_000_000m, stock: 50));
        context.StockMovements.Add(new StockMovement
        {
            WebsiteID = 1, ProductVariantID = 3, Type = 1, Quantity = 1, UnitCost = 1, CurrencyCode = "IRR",
            ExchangeRateToUsd = 500_000m, SupplierID = 4, CreatedAt = DateTime.UtcNow,
        });
        await context.SaveChangesAsync();

        var category = await service.SaveAsync(Rule("Season", PriceRuleKind.Markup, 10_000m, 1.5m, priority: 10, categoryId: 5));
        category.Success.Should().BeTrue(category.Error);

        var stock = await service.SaveAsync(Rule("Low stock", PriceRuleKind.Discount, 0, 10m, priority: 1, stockBelow: 50, applyWithOther: true));
        stock.Success.Should().BeTrue(stock.Error);

        var supplier = await service.SaveAsync(Rule("Mill", PriceRuleKind.Underlay, 5_000m, 0, priority: 5, supplierId: 4, applyWithOther: true));
        supplier.Success.Should().BeTrue(supplier.Error);

        var later = await service.SaveAsync(Rule("Next season", PriceRuleKind.Markup, 99_000m, 0, priority: 50, startsOn: today.AddDays(10)));
        later.Success.Should().BeTrue(later.Error);

        context.ChangeTracker.Clear();
        var listings = await context.VendorProducts.AsNoTracking().OrderBy(v => v.VendorProductID).ToListAsync();
        listings[0].ReferencePrice.Should().Be(1_025_000m);
        listings[1].ReferencePrice.Should().Be(900_000m);
        listings[2].ReferencePrice.Should().Be(995_000m);

        var pipe = await context.ProductVariants.AsNoTracking().SingleAsync(v => v.ProductVariantID == 1);
        pipe.ReferencePrice.Should().Be(1_025_000m);
        pipe.CompareAtPrice.Should().BeNull();

        var low = await context.ProductVariants.AsNoTracking().SingleAsync(v => v.ProductVariantID == 2);
        low.CompareAtPrice.Should().Be(1_000_000m);
        low.ReferencePrice.Should().Be(900_000m);

        var future = await service.SaveAsync(new PriceRuleEditDto
        {
            PriceRuleID = later.PriceRuleID,
            WebsiteID = 1,
            Name = "Next season",
            Kind = (byte)PriceRuleKind.Markup,
            Amount = 99_000m,
            Priority = 50,
            IsActive = true,
            StartsOn = today.AddDays(-1),
            ApplyWithOther = false,
        });
        future.Success.Should().BeTrue(future.Error);
        context.ChangeTracker.Clear();
        (await context.VendorProducts.AsNoTracking().SingleAsync(v => v.VendorProductID == 1)).ReferencePrice.Should().Be(1_099_000m);
    }

    private static ProductVariant Variant(int id, int productId, decimal price) => new()
    {
        ProductVariantID = id,
        WebsiteID = 1,
        ProductID = productId,
        Sku = "S" + id,
        Title = "V" + id,
        ReferencePrice = price,
        ReferencePriceUsd = price / 500_000m,
        IsActive = true,
        CreatedAt = DateTime.UtcNow,
    };

    private static VendorProduct Listing(int id, int variantId, decimal price, int stock) => new()
    {
        VendorProductID = id,
        WebsiteID = 1,
        VendorID = 1,
        ProductVariantID = variantId,
        ReferencePrice = price,
        ReferencePriceUsd = price / 500_000m,
        StockQuantity = stock,
        IsActive = true,
    };

    private static PriceRuleEditDto Rule(
        string name, PriceRuleKind kind, decimal amount, decimal percent, int priority,
        int? categoryId = null, int? supplierId = null, int? stockBelow = null,
        bool applyWithOther = false, DateTime? startsOn = null) => new()
    {
        WebsiteID = 1,
        Name = name,
        Kind = (byte)kind,
        Amount = amount,
        Percent = percent,
        Priority = priority,
        ProductCategoryID = categoryId,
        SupplierID = supplierId,
        StockBelow = stockBelow,
        ApplyWithOther = applyWithOther,
        IsActive = true,
        StartsOn = startsOn,
    };
}
