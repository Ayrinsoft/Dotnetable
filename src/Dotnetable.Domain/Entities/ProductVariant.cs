using System;
using System.Collections.Generic;

namespace Dotnetable.Domain.Entities;

public partial class ProductVariant
{
    public int ProductVariantID { get; set; }

    public int WebsiteID { get; set; }

    public int ProductID { get; set; }

    public string Sku { get; set; } = null!;

    public string Title { get; set; } = null!;

    public bool IsDefault { get; set; }

    public int? ImageFileID { get; set; }

    /// <summary>Selling price in the website's operational (default) currency. Source of truth for catalog pricing.</summary>
    public decimal ReferencePrice { get; set; }

    /// <summary>Optional compare-at / list price in the website's operational currency.</summary>
    public decimal? CompareAtPrice { get; set; }

    /// <summary>USD equivalent (stored when StorePricesInUsd, or derived for conversion bridge).</summary>
    public decimal ReferencePriceUsd { get; set; }

    public decimal? CompareAtPriceUsd { get; set; }

    public decimal? OverridePrice { get; set; }

    public decimal? Weight { get; set; }

    public string? Barcode { get; set; }

    /// <summary>Purchase cost in the website currency. Used with <see cref="MarginAmount"/> and <see cref="MarginPercent"/>.</summary>
    public decimal PurchaseCost { get; set; }

    /// <summary>Fixed profit added after the percent. 10,000 on a 1,000,000 cost.</summary>
    public decimal MarginAmount { get; set; }

    /// <summary>Profit percent of the purchase cost. 1.5 means 1.5 percent of the cost, not of cost plus the fixed amount.</summary>
    public decimal MarginPercent { get; set; }

    /// <summary>Sell price before catalog price rules. Null when no rule is currently applied.</summary>
    public decimal? UnruledReferencePrice { get; set; }

    /// <summary>Compare-at before a discount rule replaced it.</summary>
    public decimal? UnruledCompareAtPrice { get; set; }

    public decimal? UnruledCompareAtPriceUsd { get; set; }

    /// <summary>True when <see cref="ReferencePrice"/> was written by a catalog price rule.</summary>
    public bool PriceRuleManaged { get; set; }

    /// <summary>True when a stock-threshold rule took part. The minute sweep only revisits these rows.</summary>
    public bool PriceRuleUsesStock { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

    public virtual FileRecord? ImageFile { get; set; }

    public virtual ICollection<InventoryItem> InventoryItems { get; set; } = new List<InventoryItem>();

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual Product Product { get; set; } = null!;

    public virtual ICollection<ProductReview> ProductReviews { get; set; } = new List<ProductReview>();

    public virtual ICollection<ProductVariantPriceHistory> ProductVariantPriceHistories { get; set; } = new List<ProductVariantPriceHistory>();

    public virtual ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();

    public virtual ICollection<VariantAttributeValue> VariantAttributeValues { get; set; } = new List<VariantAttributeValue>();

    public virtual ICollection<VendorProduct> VendorProducts { get; set; } = new List<VendorProduct>();

    public virtual Website Website { get; set; } = null!;

    public virtual ICollection<WishlistItem> WishlistItems { get; set; } = new List<WishlistItem>();
}
