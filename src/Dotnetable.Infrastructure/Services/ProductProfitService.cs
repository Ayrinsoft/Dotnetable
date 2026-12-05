using Dotnetable.Application.DTOs;
using Dotnetable.Application.Financial;
using Dotnetable.Application.Interfaces;
using Dotnetable.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Dotnetable.Infrastructure.Services;

public class ProductProfitService : IProductProfitService
{
    private static readonly byte[] PaidStatuses =
    [
        (byte)OrderStatus.Paid, (byte)OrderStatus.Processing, (byte)OrderStatus.Shipped, (byte)OrderStatus.Completed,
    ];

    private readonly IDbContextFactory<AppDbContext> _contextFactory;
    private readonly IExcelExporterRegistry _excel;

    public ProductProfitService(IDbContextFactory<AppDbContext> contextFactory, IExcelExporterRegistry excel)
    {
        _contextFactory = contextFactory;
        _excel = excel;
    }

    public async Task<ProductProfitReportDto> GetAsync(int websiteId, DateOnly from, DateOnly to, CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        var currency = await context.Websites.AsNoTracking()
            .Where(w => w.WebsiteID == websiteId)
            .Select(w => w.DefaultCurrencyCode)
            .FirstOrDefaultAsync(ct) ?? "USD";
        var rates = await context.CurrencyRates.AsNoTracking()
            .Where(r => r.WebsiteID == websiteId)
            .ToDictionaryAsync(r => r.CurrencyCode, r => r.USDToCurrency, StringComparer.OrdinalIgnoreCase, ct);

        var start = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var end = to.ToDateTime(new TimeOnly(23, 59, 59), DateTimeKind.Utc);
        var orders = await context.Orders.AsNoTracking()
            .Include(o => o.OrderItems)
            .Include(o => o.Payments)
            .Where(o => o.WebsiteID == websiteId
                        && PaidStatuses.Contains(o.Status)
                        && (o.PaidAt ?? o.CreatedAt) >= start
                        && (o.PaidAt ?? o.CreatedAt) <= end)
            .ToListAsync(ct);

        var lines = new List<ProductProfitLineDto>();
        var excluded = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var order in orders)
        {
            var factor = MoneyRates.ToDefault(order.CurrencyCode, currency, rates);
            if (factor is null)
            {
                excluded.Add(string.IsNullOrWhiteSpace(order.CurrencyCode) ? "?" : order.CurrencyCode.Trim().ToUpperInvariant());
                continue;
            }
            var items = order.OrderItems.ToList();
            if (items.Count == 0) continue;
            var bases = items.Select(LineBase).ToList();
            var baseSum = bases.Sum();
            var fee = order.Payments
                .Where(p => p.Status == (byte)PaymentStatus.Paid && p.GatewayFeeOnMerchant && p.GatewayFee > 0)
                .Sum(p => p.GatewayFee);
            for (var i = 0; i < items.Count; i++)
            {
                var item = items[i];
                var qty = item.Quantity <= 0 ? 1 : item.Quantity;
                var sales = bases[i];
                var share = baseSum > 0 ? sales / baseSum : 1m / items.Count;
                var discount = item.DiscountAmount;
                var vat = item.TaxAmount;
                var net = order.PricesIncludeTax
                    ? Math.Max(0, sales - discount - vat)
                    : Math.Max(0, sales - discount);
                var cost = Math.Max(0, ProductCost.Local(item.UnitCost, item.UnitCostUsd, item.UnitPrice, item.UnitPriceUsd, item.CatalogUnitPrice) * qty);
                var shipping = order.ShippingTotal * share;
                var gateway = fee * share;
                var profit = net - cost - shipping - gateway;
                var left = order.PricesIncludeTax ? profit : profit - vat;
                var when = order.PaidAt ?? order.CreatedAt;
                lines.Add(new ProductProfitLineDto
                {
                    OrderId = order.OrderID,
                    OrderNumber = order.OrderNumber,
                    Date = DateOnly.FromDateTime(when),
                    Sku = item.SkuSnapshot,
                    Title = item.TitleSnapshot,
                    Quantity = qty,
                    Sales = Scale(sales, factor.Value),
                    Discount = Scale(discount, factor.Value),
                    NetSales = Scale(net, factor.Value),
                    Cost = Scale(cost, factor.Value),
                    Shipping = Scale(shipping, factor.Value),
                    GatewayFee = Scale(gateway, factor.Value),
                    Vat = Scale(vat, factor.Value),
                    Profit = Scale(profit, factor.Value),
                    LeftAfterTax = Scale(left, factor.Value),
                });
            }
        }

        lines = lines.OrderBy(l => l.Date).ThenBy(l => l.OrderNumber).ToList();
        return new ProductProfitReportDto
        {
            CurrencyCode = currency,
            ExcludedCurrencies = excluded.OrderBy(c => c).ToList(),
            Lines = lines,
            Days = Bucket(lines, l => l.Date, d => d.ToString("yyyy-MM-dd")),
            Weeks = Bucket(lines, l => WeekStart(l.Date), d => d.ToString("yyyy-MM-dd")),
            Months = Bucket(lines, l => new DateOnly(l.Date.Year, l.Date.Month, 1), d => d.ToString("yyyy-MM")),
        };
    }

    public async Task<byte[]> ExportExcelAsync(int websiteId, DateOnly from, DateOnly to, string view, CancellationToken ct = default)
    {
        var report = await GetAsync(websiteId, from, to, ct);
        if (string.Equals(view, "line", StringComparison.OrdinalIgnoreCase))
        {
            return _excel.Write("ProductProfit",
                new[] { "Date", "Order", "Sku", "Title", "Qty", "Sales", "Discount", "Net", "Cost", "Shipping", "Gateway fee", "VAT", "Profit", "Left after tax" },
                report.Lines.Select(l => (IReadOnlyList<object?>)new object?[]
                {
                    l.Date.ToString("yyyy-MM-dd"), l.OrderNumber, l.Sku, l.Title, l.Quantity,
                    l.Sales, l.Discount, l.NetSales, l.Cost, l.Shipping, l.GatewayFee, l.Vat, l.Profit, l.LeftAfterTax,
                }));
        }

        var buckets = view.ToLowerInvariant() switch
        {
            "week" => report.Weeks,
            "month" => report.Months,
            _ => report.Days,
        };
        return _excel.Write("ProductProfit",
            new[] { "Period", "Orders", "Units", "Sales", "Discount", "Net", "Cost", "Shipping", "Gateway fee", "VAT", "Profit", "Left after tax" },
            buckets.Select(b => (IReadOnlyList<object?>)new object?[]
            {
                b.Label, b.OrderCount, b.UnitCount, b.Sales, b.Discount, b.NetSales, b.Cost, b.Shipping, b.GatewayFee, b.Vat, b.Profit, b.LeftAfterTax,
            }));
    }

    private static decimal LineBase(Domain.Entities.OrderItem item)
    {
        var qty = item.Quantity <= 0 ? 1 : item.Quantity;
        if (item.UnitPrice > 0) return item.UnitPrice * qty;
        return item.TotalPrice + item.DiscountAmount;
    }

    private static decimal Scale(decimal amount, decimal factor) =>
        Math.Round(amount * factor, 4, MidpointRounding.AwayFromZero);

    private static DateOnly WeekStart(DateOnly date)
    {
        var diff = ((int)date.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7;
        return date.AddDays(-diff);
    }

    private static List<ProductProfitBucketDto> Bucket(
        IReadOnlyList<ProductProfitLineDto> lines, Func<ProductProfitLineDto, DateOnly> key, Func<DateOnly, string> label)
    {
        return lines.GroupBy(key)
            .OrderBy(g => g.Key)
            .Select(g => new ProductProfitBucketDto
            {
                From = g.Key,
                Label = label(g.Key),
                OrderCount = g.Select(l => l.OrderId).Distinct().Count(),
                UnitCount = g.Sum(l => l.Quantity),
                Sales = g.Sum(l => l.Sales),
                Discount = g.Sum(l => l.Discount),
                NetSales = g.Sum(l => l.NetSales),
                Cost = g.Sum(l => l.Cost),
                Shipping = g.Sum(l => l.Shipping),
                GatewayFee = g.Sum(l => l.GatewayFee),
                Vat = g.Sum(l => l.Vat),
                Profit = g.Sum(l => l.Profit),
                LeftAfterTax = g.Sum(l => l.LeftAfterTax),
            })
            .ToList();
    }
}
