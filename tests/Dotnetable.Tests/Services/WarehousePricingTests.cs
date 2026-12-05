using Dotnetable.Application.DTOs;
using Dotnetable.Application.Financial;
using Dotnetable.Application.Interfaces;
using Dotnetable.Domain.Entities;
using Dotnetable.Domain.Enums;
using Dotnetable.Infrastructure.Data;
using Dotnetable.Infrastructure.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace Dotnetable.Tests.Services;

public class WarehousePricingTests
{
    [Fact]
    public void SellMargin_FixedPlusPercentOfCost_MatchesTheExample()
    {
        SellMargin.Price(1_000_000m, 10_000m, 1.5m).Should().Be(1_025_000m);
        SellMargin.IsConfigured(0, 0).Should().BeFalse();
    }

    [Fact]
    public void StockCost_DoesNotTreatACopiedRialAmountAsDollars()
    {
        StockCost.ToUsd(1_000_000m, 500_000m).Should().Be(2m);
        StockCost.TrustedUsd(1_000_000m, 1_000_000m, 500_000m).Should().Be(2m);
        StockCost.TrustedUsd(20m, 20m, 1m).Should().Be(20m);
        StockCost.FromInventory(1_000_000m, 1_000_000m, 500_000m).Should().Be((1_000_000m, 2m));
    }

    [Fact]
    public async Task Inbound_RaisesTheOwnListing_BooksTheReceipt_AndConvertsCost()
    {
        var opts = new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        await using var context = new AppDbContext(opts);
        var factory = new TestDbContextFactory(opts);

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
        context.Warehouses.Add(new Warehouse
        {
            WarehouseID = 1, WebsiteID = 1, Code = "MAIN", Name = "Main", IsDefault = true, IsActive = true, CreatedAt = DateTime.UtcNow,
        });
        context.Suppliers.Add(new Supplier { SupplierID = 4, WebsiteID = 1, Name = "Mill" });
        context.Products.Add(new Product
        {
            ProductID = 1, WebsiteID = 1, Slug = "cloth", Title = "Cloth",
            ProductType = (byte)ProductType.Physical, RequiresShipping = true, IsActive = true, CreatedAt = DateTime.UtcNow,
        });
        context.ProductVariants.Add(new ProductVariant
        {
            ProductVariantID = 1, WebsiteID = 1, ProductID = 1, Sku = "CL-1", Title = "Cloth",
            Barcode = "629000111", IsActive = true, CreatedAt = DateTime.UtcNow,
        });
        context.Vendors.Add(new Vendor
        {
            VendorID = 1, WebsiteID = 1, Name = "Store", Slug = "store", IsActive = true, VendorType = (byte)VendorType.Display,
        });
        context.VendorProducts.Add(new VendorProduct
        {
            VendorProductID = 1, WebsiteID = 1, VendorID = 1, ProductVariantID = 1,
            ReferencePrice = 1, ReferencePriceUsd = 1, StockQuantity = 0, IsActive = true,
            PurchaseCost = 1_000_000m, MarginAmount = 10_000m, MarginPercent = 1.5m,
        });
        await context.SaveChangesAsync();

        var warehouses = new Mock<IWarehouseService>();
        warehouses.Setup(w => w.EnsureDefaultAsync(It.IsAny<int>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        warehouses.Setup(w => w.SumOnHandForVariantAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>())).ReturnsAsync(4);
        var inventory = new Mock<IInventoryService>();
        inventory.Setup(i => i.AdjustAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<decimal?>(), It.IsAny<string?>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        inventory.Setup(i => i.SyncOnHandFromWarehousesAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        var notes = new Mock<IAdminNotificationService>();
        notes.Setup(n => n.NotifyRoleAsync(
                It.IsAny<int>(), It.IsAny<IReadOnlyList<string>>(), It.IsAny<AdminNotificationType>(),
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<int?>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        var ledger = new Mock<IFinancialLedgerService>();
        ledger.Setup(l => l.PostStockValueAsync(
                It.IsAny<int>(), It.IsAny<int>(), It.IsAny<decimal>(), It.IsAny<decimal>(), It.IsAny<string>(),
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var docs = new StockDocumentService(factory, warehouses.Object, inventory.Object, new Mock<IVendorProductService>().Object, notes.Object, ledger.Object);
        var created = await docs.CreateAsync(1, StockDocumentType.Inbound, null, 1, 4,
            "buy", [new StockDocumentLineRequest { ProductVariantID = 1, Quantity = 4, UnitCost = 1_000_000m }], 1);
        created.Success.Should().BeTrue(created.Error);
        created.Doc!.StockDocumentLines.Single().UnitCostUsd.Should().Be(2m);

        (await docs.SubmitAsync(created.Doc.StockDocumentID, 1)).Success.Should().BeTrue();
        (await docs.ApproveAsync(created.Doc.StockDocumentID, 1)).Success.Should().BeTrue();
        var posted = await docs.PostAsync(created.Doc.StockDocumentID, 1);
        posted.Success.Should().BeTrue(posted.Error);

        context.ChangeTracker.Clear();
        (await context.VendorProducts.SingleAsync()).StockQuantity.Should().Be(4);
        (await context.VendorProducts.SingleAsync()).ReferencePrice.Should().Be(1_025_000m);
        var settlement = await context.Settlements.SingleAsync();
        settlement.SupplierID.Should().Be(4);
        settlement.Status.Should().Be((byte)SettlementStatus.Open);
        settlement.SourceTotalAmount.Should().Be(4_000_000m);
        settlement.PaidAmount.Should().Be(0);

        ledger.Verify(l => l.PostStockValueAsync(
            1, created.Doc.StockDocumentID, 4_000_000m, 8m, "IRR",
            FinancialTransactionTypes.InventoryReceipt, It.IsAny<string>(), 1, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ReserveAcross_UsesTheSecondWarehouse_AndOutboundSplits()
    {
        var opts = new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        await using var context = new AppDbContext(opts);
        var factory = new TestDbContextFactory(opts);
        context.Currencies.Add(new Currency { CurrencyCode = "USD", Name = "US Dollar", Symbol = "$", DecimalDigits = 2, IsActive = true });
        context.Websites.Add(new Website
        {
            WebsiteID = 1, TradeName = "Shop", BrandName = "Shop", WebsiteAddress = "shop.local",
            AuthCode = Guid.NewGuid(), Active = true, Manager = "M", Mobile = "1", Email = "a@b.c",
            RegisterDate = DateOnly.FromDateTime(DateTime.Today), DefaultLanguageCode = "en", DefaultCurrencyCode = "USD",
        });
        context.Warehouses.AddRange(
            new Warehouse { WarehouseID = 1, WebsiteID = 1, Code = "MAIN", Name = "Main", IsDefault = true, IsActive = true, CreatedAt = DateTime.UtcNow },
            new Warehouse { WarehouseID = 2, WebsiteID = 1, Code = "EAST", Name = "East", IsDefault = false, IsActive = true, CreatedAt = DateTime.UtcNow });
        context.WarehouseStocks.AddRange(
            new WarehouseStock { WarehouseID = 1, ProductVariantID = 1, QuantityOnHand = 1, QuantityReserved = 0, RowVersion = [] },
            new WarehouseStock { WarehouseID = 2, ProductVariantID = 1, QuantityOnHand = 2, QuantityReserved = 0, RowVersion = [] });
        context.Products.Add(new Product
        {
            ProductID = 1, WebsiteID = 1, Slug = "widget", Title = "Widget",
            ProductType = (byte)ProductType.Physical, RequiresShipping = true, IsActive = true, CreatedAt = DateTime.UtcNow,
        });
        context.ProductVariants.Add(new ProductVariant
        {
            ProductVariantID = 1, WebsiteID = 1, ProductID = 1, Sku = "SKU-1", Title = "Widget", Barcode = "123",
            IsActive = true, CreatedAt = DateTime.UtcNow,
        });
        context.WebsiteClients.Add(new WebsiteClient
        {
            WebsiteClientID = 10, WebsiteID = 1, Cellphone = "09", CountryCode = "98", Email = "c@t.local",
            Givenname = "C", Surname = "U", Active = true, RegisterDate = DateOnly.FromDateTime(DateTime.UtcNow),
            HashKey = Guid.NewGuid(), ClientLevel = 1, Password = "x",
        });
        var order = new Order
        {
            OrderID = 9, WebsiteID = 1, WebsiteClientID = 10, OrderNumber = "ORD-9",
            Status = (byte)OrderStatus.Paid, CurrencyCode = "USD", ExchangeRateToUsd = 1,
            SubTotal = 10, GrandTotal = 10, GrandTotalUsd = 10, CreatedAt = DateTime.UtcNow,
        };
        order.OrderItems.Add(new OrderItem
        {
            OrderItemID = 90, OrderID = 9, ProductVariantID = 1, Quantity = 3,
            UnitCost = 4, UnitCostUsd = 4, UnitPrice = 10, UnitPriceUsd = 10, TotalPrice = 30,
            TitleSnapshot = "Widget", SkuSnapshot = "SKU-1",
        });
        context.Orders.Add(order);
        await context.SaveChangesAsync();

        var warehouses = new WarehouseService(factory);
        var slices = await warehouses.ReserveAcrossAsync(1, 1, 3);
        slices.Should().NotBeNull();
        slices!.Sum(s => s.Quantity).Should().Be(3);
        slices.Should().Contain(s => s.WarehouseId == 2 && s.Quantity == 2);

        context.OrderWarehouseReservations.AddRange(slices.Select(s => new OrderWarehouseReservation
        {
            OrderID = 9, WarehouseID = s.WarehouseId, ProductVariantID = 1, Quantity = s.Quantity,
        }));
        await context.SaveChangesAsync();

        var inventory = new Mock<IInventoryService>();
        var notes = new Mock<IAdminNotificationService>();
        notes.Setup(n => n.NotifyRoleAsync(
                It.IsAny<int>(), It.IsAny<IReadOnlyList<string>>(), It.IsAny<AdminNotificationType>(),
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<int?>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        var ledger = new Mock<IFinancialLedgerService>();
        var docs = new StockDocumentService(factory, warehouses, inventory.Object, new Mock<IVendorProductService>().Object, notes.Object, ledger.Object);
        var created = await docs.EnsureOutboundForOrderAsync(9, 1);
        created.Success.Should().BeTrue(created.Error);

        context.ChangeTracker.Clear();
        var outbounds = await context.StockDocuments.Include(d => d.StockDocumentLines)
            .Where(d => d.OrderID == 9).ToListAsync();
        outbounds.Should().HaveCount(2);
        outbounds.Sum(d => d.StockDocumentLines.Sum(l => l.Quantity)).Should().Be(3);
        outbounds.Select(d => d.FromWarehouseID).Should().BeEquivalentTo([1, 2]);
        outbounds.SelectMany(d => d.StockDocumentLines).Should().OnlyContain(l => l.Note != null && l.Note.Contains("123"));

        (await warehouses.ReleaseOrderHoldsAsync(9)).Should().BeTrue();
        context.ChangeTracker.Clear();
        (await context.WarehouseStocks.SumAsync(s => s.QuantityReserved)).Should().Be(0);
    }
}
