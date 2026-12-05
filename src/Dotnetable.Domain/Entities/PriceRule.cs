namespace Dotnetable.Domain.Entities;

/// <summary>
/// A saved catalog price rule for one website. Display and search read the stored sell price.
/// This row is applied in a batch when it is saved, when its date window changes, or when stock
/// crosses <see cref="StockBelow"/>. It is not evaluated while a shopper searches.
/// </summary>
public class PriceRule
{
    public int PriceRuleID { get; set; }

    public int WebsiteID { get; set; }

    public string Name { get; set; } = null!;

    /// <summary><see cref="Enums.PriceRuleKind"/>.</summary>
    public byte Kind { get; set; }

    /// <summary>Fixed amount in the website currency, added or removed according to <see cref="Kind"/>.</summary>
    public decimal Amount { get; set; }

    /// <summary>Percent of the running price, added or removed according to <see cref="Kind"/>.</summary>
    public decimal Percent { get; set; }

    /// <summary>Higher number is applied first.</summary>
    public int Priority { get; set; }

    /// <summary>When false, rules with a lower priority are not applied after this one.</summary>
    public bool ApplyWithOther { get; set; }

    public bool IsActive { get; set; }

    /// <summary>Inclusive civil date (Iran). Null means no start.</summary>
    public DateTime? StartsOn { get; set; }

    /// <summary>Inclusive civil date (Iran). Null means no end.</summary>
    public DateTime? EndsOn { get; set; }

    public int? ProductCategoryID { get; set; }

    public int? BrandID { get; set; }

    public int? SupplierID { get; set; }

    public int? VendorID { get; set; }

    public int? ProductID { get; set; }

    /// <summary>When set, the rule matches only while sellable stock is strictly below this number.</summary>
    public int? StockBelow { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
