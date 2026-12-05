using Dotnetable.Domain.Enums;

namespace Dotnetable.Domain.Entities;

/// <summary>
/// A contract website 1 (the agency) sells to a client website: build, care, hosting, domain, and so on.
/// Money is recognized on website 1's books. Client sites see the bill, not the agency's cost or profit.
/// </summary>
public class AgencyContract
{
    public int AgencyContractID { get; set; }

    /// <summary>The client site this contract is for. Never website 1.</summary>
    public int ClientWebsiteID { get; set; }

    public string ContractNumber { get; set; } = null!;

    /// <summary><see cref="AgencyContractKind"/>.</summary>
    public byte Kind { get; set; }

    public string Title { get; set; } = null!;

    /// <summary><see cref="AgencyContractStatus"/>.</summary>
    public byte Status { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    /// <summary>What the client is charged, in <see cref="SaleCurrencyCode"/>.</summary>
    public decimal SaleAmount { get; set; }

    public string SaleCurrencyCode { get; set; } = null!;

    /// <summary>What the agency paid its supplier, in <see cref="CostCurrencyCode"/> (for example 12 USD).</summary>
    public decimal CostAmount { get; set; }

    public string CostCurrencyCode { get; set; } = null!;

    /// <summary>Sale-currency units for one unit of <see cref="CostCurrencyCode"/>. 1 when the currencies match.</summary>
    public decimal FxRateToSale { get; set; }

    /// <summary>Supplier cost expressed in the sale currency. Profit = sale − this.</summary>
    public decimal CostInSaleCurrency { get; set; }

    /// <summary>Website-build contracts can include a support window.</summary>
    public bool IncludeSupport { get; set; }

    public DateOnly? SupportEndDate { get; set; }

    /// <summary>Hosting (and similar) term in whole years when the admin picked 1 or 5. Null when custom.</summary>
    public byte? TermYears { get; set; }

    public string? DomainName { get; set; }

    public string? ExternalReference { get; set; }

    public string? Notes { get; set; }

    /// <summary>Days before an installment due date for the first reminder. Default 7.</summary>
    public int PaymentNoticeDays { get; set; } = 7;

    /// <summary>Days before the contract end for the first expiry reminder. Default 30.</summary>
    public int RenewalNoticeDays { get; set; } = 30;

    public bool ReportToTax { get; set; } = true;

    /// <summary>Ledger event that recognized income and cost on website 1. Null until activation.</summary>
    public Guid? RecognitionEventGroupId { get; set; }

    /// <summary>Ledger event that settled the supplier cost (cash out). Null until the cost is marked paid.</summary>
    public Guid? CostPaymentEventGroupId { get; set; }

    public DateTime? CostSettledAt { get; set; }

    public int? CreatedByMemberID { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public DateTime? CancelledAt { get; set; }

    public string? CancelReason { get; set; }

    public virtual Website ClientWebsite { get; set; } = null!;

    public virtual Currency SaleCurrencyCodeNavigation { get; set; } = null!;

    public virtual Currency CostCurrencyCodeNavigation { get; set; } = null!;

    public virtual Member? CreatedByMember { get; set; }

    public virtual ICollection<AgencyContractInstallment> Installments { get; set; } = new List<AgencyContractInstallment>();

    public virtual ICollection<AgencyContractReminder> Reminders { get; set; } = new List<AgencyContractReminder>();
}
