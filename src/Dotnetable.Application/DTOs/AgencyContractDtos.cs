namespace Dotnetable.Application.DTOs;

public sealed class AgencyContractListItem
{
    public int AgencyContractID { get; init; }
    public string ContractNumber { get; init; } = "";
    public int ClientWebsiteID { get; init; }
    public string ClientWebsiteName { get; init; } = "";
    public string ClientWebsiteAddress { get; init; } = "";
    public byte Kind { get; init; }
    public string Title { get; init; } = "";
    public byte Status { get; init; }
    public DateOnly StartDate { get; init; }
    public DateOnly EndDate { get; init; }
    public DateOnly? SupportEndDate { get; init; }
    public decimal SaleAmount { get; init; }
    public string SaleCurrencyCode { get; init; } = "";
    public decimal PaidAmount { get; init; }
    public decimal RemainingAmount { get; init; }
    public decimal WaivedAmount { get; init; }
    public DateOnly? NextDueDate { get; init; }
    public bool ShowEconomics { get; init; }
    public decimal? CostAmount { get; init; }
    public string? CostCurrencyCode { get; init; }
    public decimal? CostInSaleCurrency { get; init; }
    public decimal? ProfitAmount { get; init; }
    public decimal? FinancingAmount { get; init; }
}

public sealed class AgencyContractInstallmentDto
{
    public int AgencyContractInstallmentID { get; init; }
    public int Sequence { get; init; }
    public DateOnly DueDate { get; init; }
    public decimal Amount { get; init; }
    public decimal? PrincipalAmount { get; init; }
    public decimal? InterestAmount { get; init; }
    public decimal? TaxAmount { get; init; }
    public decimal PaidAmount { get; init; }
    public decimal RemainingAmount { get; init; }
    public byte Status { get; init; }
    public DateTime? PaidAt { get; init; }
    public string? Note { get; init; }
}

public sealed class AgencyContractDetail
{
    public int AgencyContractID { get; init; }
    public string ContractNumber { get; init; } = "";
    public int ClientWebsiteID { get; init; }
    public string ClientWebsiteName { get; init; } = "";
    public string ClientWebsiteAddress { get; init; } = "";
    public byte Kind { get; init; }
    public string Title { get; init; } = "";
    public byte Status { get; init; }
    public DateOnly StartDate { get; init; }
    public DateOnly EndDate { get; init; }
    public decimal SaleAmount { get; init; }
    public string SaleCurrencyCode { get; init; } = "";
    public bool ShowEconomics { get; init; }
    public decimal? CostAmount { get; init; }
    public string? CostCurrencyCode { get; init; }
    public decimal? FxRateToSale { get; init; }
    public decimal? CostInSaleCurrency { get; init; }
    public decimal? ProfitAmount { get; init; }
    public bool IncludeSupport { get; init; }
    public DateOnly? SupportEndDate { get; init; }
    public byte? TermYears { get; init; }
    public string? DomainName { get; init; }
    public string? ExternalReference { get; init; }
    public string? Notes { get; init; }
    public int PaymentNoticeDays { get; init; }
    public int RenewalNoticeDays { get; init; }
    public bool ReportToTax { get; init; }
    public bool ChargeInstallmentInterest { get; init; }
    public decimal? FinancingAmount { get; init; }
    public decimal? TaxAmount { get; init; }
    public bool PricesIncludeTax { get; init; }
    public decimal? RenewalSaleAmount { get; init; }
    public string? RenewalSaleCurrencyCode { get; init; }
    public decimal? RenewalCostAmount { get; init; }
    public string? RenewalCostCurrencyCode { get; init; }
    public decimal? RenewalCostInSaleCurrency { get; init; }
    public bool RenewalPriceSet { get; init; }
    public string? TaxInvoiceNumber { get; init; }
    public bool CostSettled { get; init; }
    public DateTime? CostSettledAt { get; init; }
    public decimal PaidAmount { get; init; }
    public decimal RemainingAmount { get; init; }
    public decimal WaivedAmount { get; init; }
    public bool Editable { get; init; }
    public IReadOnlyList<AgencyContractInstallmentDto> Installments { get; init; } = Array.Empty<AgencyContractInstallmentDto>();
}

public sealed class AgencyInstallmentInput
{
    public DateOnly DueDate { get; set; }
    public decimal Amount { get; set; }
    public string? Note { get; set; }
}

public sealed class AgencyContractSaveRequest
{
    public int AgencyContractID { get; set; }
    public int ClientWebsiteID { get; set; }
    public byte Kind { get; set; }
    public string Title { get; set; } = "";
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public decimal SaleAmount { get; set; }
    public string SaleCurrencyCode { get; set; } = "";
    public decimal CostAmount { get; set; }
    public string CostCurrencyCode { get; set; } = "";
    public decimal FxRateToSale { get; set; }
    /// <summary>Used when the cost currency differs from the sale currency. Ignored when they match.</summary>
    public decimal? CostInSaleCurrency { get; set; }
    public bool IncludeSupport { get; set; }
    public DateOnly? SupportEndDate { get; set; }
    public byte? TermYears { get; set; }
    public string? DomainName { get; set; }
    public string? ExternalReference { get; set; }
    public string? Notes { get; set; }
    public int PaymentNoticeDays { get; set; } = 7;
    public int RenewalNoticeDays { get; set; } = 30;
    public bool ReportToTax { get; set; } = true;
    public bool ChargeInstallmentInterest { get; set; } = true;
    public bool SettleCostOnActivate { get; set; }
    public List<AgencyInstallmentInput> Installments { get; set; } = new();
}

public sealed class AgencyRenewalPriceRequest
{
    public int AgencyContractID { get; set; }
    public decimal SaleAmount { get; set; }
    public string SaleCurrencyCode { get; set; } = "";
    public decimal CostAmount { get; set; }
    public string CostCurrencyCode { get; set; } = "";
    public decimal? CostInSaleCurrency { get; set; }
    public decimal FxRateToSale { get; set; }
}

public sealed class AgencyContractTariffDto
{
    public int AgencyContractTariffID { get; set; }
    public byte Kind { get; set; }
    public string Title { get; set; } = "";
    public decimal SaleAmount { get; set; }
    public string SaleCurrencyCode { get; set; } = "";
    public decimal CostAmount { get; set; }
    public string CostCurrencyCode { get; set; } = "";
    public decimal? CostInSaleCurrency { get; set; }
    public byte? TermYears { get; set; }
    public bool IsFixed { get; set; }
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }
}

public sealed class AgencyContractFilter
{
    public int? ClientWebsiteID { get; set; }
    public byte? Kind { get; set; }
    public byte? Status { get; set; }
    /// <summary>ending, due, overdue, expired.</summary>
    public string? Attention { get; set; }
    public string? Search { get; set; }
}
