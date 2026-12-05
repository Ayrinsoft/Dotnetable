namespace Dotnetable.Domain.Entities;

/// <summary>
/// A price website 1 can reuse. When <see cref="IsFixed"/> is set, a contract of this kind
/// takes the price automatically and the admin is not nagged to type it again.
/// </summary>
public class AgencyContractTariff
{
    public int AgencyContractTariffID { get; set; }

    /// <summary><see cref="Enums.AgencyContractKind"/>.</summary>
    public byte Kind { get; set; }

    public string Title { get; set; } = null!;

    public decimal SaleAmount { get; set; }

    public string SaleCurrencyCode { get; set; } = null!;

    public decimal CostAmount { get; set; }

    public string CostCurrencyCode { get; set; } = null!;

    /// <summary>Supplier cost in the sale currency when the currencies differ.</summary>
    public decimal? CostInSaleCurrency { get; set; }

    /// <summary>1 or 5 when the price is for that hosting term. Null matches any term.</summary>
    public byte? TermYears { get; set; }

    public bool IsFixed { get; set; }

    public bool IsActive { get; set; } = true;

    public string? Notes { get; set; }

    public virtual Currency SaleCurrencyCodeNavigation { get; set; } = null!;

    public virtual Currency CostCurrencyCodeNavigation { get; set; } = null!;
}
