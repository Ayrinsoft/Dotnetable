using System;
using System.Collections.Generic;

namespace Dotnetable.Domain.Entities;

public partial class VendorProduct
{
    public int VendorProductID { get; set; }

    public int WebsiteID { get; set; }

    public int VendorID { get; set; }

    public int ProductVariantID { get; set; }

    /// <summary>Listing reference price in the host website's operational currency.</summary>
    public decimal ReferencePrice { get; set; }

    /// <summary>Optional listing override in the host website's operational currency.</summary>
    public decimal? OverridePriceLocal { get; set; }

    /// <summary>USD equivalent of the reference price (dual storage / conversion bridge).</summary>
    public decimal ReferencePriceUsd { get; set; }

    /// <summary>Optional USD override for marketplace listings (when StorePricesInUsd or legacy rows).</summary>
    public decimal? OverridePrice { get; set; }

    /// <summary>
    /// On-hand units this vendor can sell. Available = StockQuantity - QuantityReserved.
    /// Use <c>-1</c> for unlimited stock (digital products only).
    /// </summary>
    public int StockQuantity { get; set; }

    /// <summary>Units held for unpaid orders (checkout reserve). Released on cancel; cleared on payment fulfill.</summary>
    public int QuantityReserved { get; set; }

    public int DeliveryDays { get; set; }

    public bool IsActive { get; set; }

    /// <summary><see cref="Enums.StockItemCondition"/> — New for normal catalog; OpenBox/Display/Used for pre-owned channel.</summary>
    public byte ItemCondition { get; set; }

    /// <summary><see cref="Enums.StockHealthGrade"/> — required for non-new listings (0 only for New).</summary>
    public byte HealthGrade { get; set; }

    /// <summary>Purchase cost in the host website currency. The customer price uses this when a margin is set.</summary>
    public decimal PurchaseCost { get; set; }

    /// <summary>Fixed profit added on top of the percent of <see cref="PurchaseCost"/>.</summary>
    public decimal MarginAmount { get; set; }

    /// <summary>Percent of <see cref="PurchaseCost"/>. 1.5 on 1,000,000 plus a fixed 10,000 sells at 1,025,000.</summary>
    public decimal MarginPercent { get; set; }

    /// <summary>Listing price before catalog price rules. Null when no rule is currently applied.</summary>
    public decimal? UnruledReferencePrice { get; set; }

    /// <summary>True when <see cref="ReferencePrice"/> was written by a catalog price rule.</summary>
    public bool PriceRuleManaged { get; set; }

    /// <summary>True when a stock-threshold rule took part. The minute sweep only revisits these rows.</summary>
    public bool PriceRuleUsesStock { get; set; }

    public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual ProductVariant ProductVariant { get; set; } = null!;

    public virtual Vendor Vendor { get; set; } = null!;

    public virtual Website Website { get; set; } = null!;
}
