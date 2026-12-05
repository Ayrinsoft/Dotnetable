namespace Dotnetable.Application.DTOs;

public sealed class PriceRuleListItemDto
{
    public int PriceRuleID { get; set; }
    public int WebsiteID { get; set; }
    public string Name { get; set; } = "";
    public byte Kind { get; set; }
    public decimal Amount { get; set; }
    public decimal Percent { get; set; }
    public int Priority { get; set; }
    public bool ApplyWithOther { get; set; }
    public bool IsActive { get; set; }
    public DateTime? StartsOn { get; set; }
    public DateTime? EndsOn { get; set; }
    public int? StockBelow { get; set; }
    public int? ProductID { get; set; }
    public string? CategoryName { get; set; }
    public string? BrandName { get; set; }
    public string? SupplierName { get; set; }
    public string? VendorName { get; set; }
}

public sealed class PriceRuleEditDto
{
    public int PriceRuleID { get; set; }
    public int WebsiteID { get; set; }
    public string Name { get; set; } = "";
    public byte Kind { get; set; } = 1;
    public decimal Amount { get; set; }
    public decimal Percent { get; set; }
    public int Priority { get; set; }
    public bool ApplyWithOther { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? StartsOn { get; set; }
    public DateTime? EndsOn { get; set; }
    public int? ProductCategoryID { get; set; }
    public int? BrandID { get; set; }
    public int? SupplierID { get; set; }
    public int? VendorID { get; set; }
    public int? ProductID { get; set; }
    public int? StockBelow { get; set; }
}

public sealed class PriceRuleSaveResult
{
    public bool Success { get; set; }
    public string? Error { get; set; }
    public int PriceRuleID { get; set; }
    public int PricesUpdated { get; set; }
}

public sealed class PriceRuleLookups
{
    public List<PriceRuleLookupItem> Categories { get; set; } = new();
    public List<PriceRuleLookupItem> Brands { get; set; } = new();
    public List<PriceRuleLookupItem> Suppliers { get; set; } = new();
    public List<PriceRuleLookupItem> Vendors { get; set; } = new();
}

public sealed class PriceRuleLookupItem
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}
