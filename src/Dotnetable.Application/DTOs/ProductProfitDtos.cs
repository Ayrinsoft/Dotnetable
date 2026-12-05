namespace Dotnetable.Application.DTOs;

public sealed class ProductProfitReportDto
{
    public string CurrencyCode { get; init; } = "";
    public IReadOnlyList<string> ExcludedCurrencies { get; init; } = Array.Empty<string>();
    public IReadOnlyList<ProductProfitLineDto> Lines { get; init; } = Array.Empty<ProductProfitLineDto>();
    public IReadOnlyList<ProductProfitBucketDto> Days { get; init; } = Array.Empty<ProductProfitBucketDto>();
    public IReadOnlyList<ProductProfitBucketDto> Weeks { get; init; } = Array.Empty<ProductProfitBucketDto>();
    public IReadOnlyList<ProductProfitBucketDto> Months { get; init; } = Array.Empty<ProductProfitBucketDto>();
}

public sealed class ProductProfitLineDto
{
    public int OrderId { get; init; }
    public string OrderNumber { get; init; } = "";
    public DateOnly Date { get; init; }
    public string? Sku { get; init; }
    public string Title { get; init; } = "";
    public int Quantity { get; init; }
    public decimal Sales { get; init; }
    public decimal Discount { get; init; }
    public decimal NetSales { get; init; }
    public decimal Cost { get; init; }
    public decimal Shipping { get; init; }
    public decimal GatewayFee { get; init; }
    public decimal Vat { get; init; }
    public decimal Profit { get; init; }
    public decimal LeftAfterTax { get; init; }
}

public sealed class ProductProfitBucketDto
{
    public DateOnly From { get; init; }
    public string Label { get; init; } = "";
    public int OrderCount { get; init; }
    public int UnitCount { get; init; }
    public decimal Sales { get; init; }
    public decimal Discount { get; init; }
    public decimal NetSales { get; init; }
    public decimal Cost { get; init; }
    public decimal Shipping { get; init; }
    public decimal GatewayFee { get; init; }
    public decimal Vat { get; init; }
    public decimal Profit { get; init; }
    public decimal LeftAfterTax { get; init; }
}
