namespace Dotnetable.Application.DTOs;

public sealed class VendorProductListItemDto
{
    public int VendorProductID { get; init; }
    public int VendorID { get; init; }
    public string VendorName { get; init; } = string.Empty;
    /// <summary>0=Display, 1=Member, 2=Site (see <c>VendorType</c>).</summary>
    public byte VendorType { get; init; }
    public int ProductVariantID { get; init; }
    public int ProductID { get; init; }
    public string ProductTitle { get; init; } = string.Empty;
    public string VariantTitle { get; init; } = string.Empty;
    public string Sku { get; init; } = string.Empty;
    /// <summary>Listing price in site operational currency.</summary>
    public decimal ReferencePrice { get; init; }
    public decimal? OverridePriceLocal { get; init; }
    public decimal ReferencePriceUsd { get; init; }
    public decimal? OverridePrice { get; init; }
    /// <summary>On-hand stock for this listing.</summary>
    public int StockQuantity { get; init; }
    /// <summary>Units reserved by unpaid orders.</summary>
    public int QuantityReserved { get; init; }
    /// <summary>Sellable units = StockQuantity - QuantityReserved.</summary>
    public int AvailableQuantity { get; init; }
    public int DeliveryDays { get; init; }
    public bool IsActive { get; init; }
    /// <summary>Purchase cost in the site currency. Zero means use the warehouse average when a margin is set.</summary>
    public decimal PurchaseCost { get; init; }
    /// <summary>Fixed profit added after the percent of the purchase cost.</summary>
    public decimal MarginAmount { get; init; }
    /// <summary>Percent of the purchase cost. 1.5 with cost 1,000,000 and fixed 10,000 sells at 1,025,000.</summary>
    public decimal MarginPercent { get; init; }
}

/// <summary>Pick-list row for adding a vendor listing (searchable product + variant).</summary>
public sealed class VendorVariantPickDto
{
    public int ProductVariantID { get; init; }
    public int ProductID { get; init; }
    public string ProductTitle { get; init; } = string.Empty;
    public string VariantTitle { get; init; } = string.Empty;
    public string Sku { get; init; } = string.Empty;
    public decimal ReferencePrice { get; init; }
    public decimal ReferencePriceUsd { get; init; }
    public bool AlreadyListed { get; init; }

    public string DisplayLabel =>
        string.IsNullOrWhiteSpace(VariantTitle)
            ? $"{ProductTitle}  ·  {Sku}"
            : $"{ProductTitle}  ·  {VariantTitle}  ·  {Sku}";
}

public sealed class VendorCreditBalanceDto
{
    public int VendorID { get; init; }
    public decimal AvailableCredit { get; init; }
    public decimal AvailableCreditUsd { get; init; }
    public decimal? CreditLimit { get; init; }
    public decimal? CreditLimitUsd { get; init; }
    public byte SettlementMode { get; init; }
    public byte VendorType { get; init; }
    public int? LinkedWebsiteID { get; init; }
    public bool CanExposeCatalog { get; init; }
}
