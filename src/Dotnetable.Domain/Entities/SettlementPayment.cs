namespace Dotnetable.Domain.Entities;

/// <summary>One cash settlement with a counterparty. May cover several open accrual documents.</summary>
public class SettlementPayment
{
    public int SettlementPaymentID { get; set; }

    public int WebsiteID { get; set; }

    /// <summary>1 vendor, 2 website, 3 supplier, 4 this settlement only.</summary>
    public byte PartyKind { get; set; }

    public int PartyId { get; set; }

    public string CurrencyCode { get; set; } = null!;

    public decimal Amount { get; set; }

    public decimal OutstandingBefore { get; set; }

    public decimal OutstandingAfter { get; set; }

    public int? BankAccountID { get; set; }

    public string? PaymentRefNumber { get; set; }

    public string? Note { get; set; }

    public int? CreatedByMemberID { get; set; }

    public DateTime PaidAt { get; set; }

    public virtual ICollection<SettlementPaymentAllocation> Allocations { get; set; } = new List<SettlementPaymentAllocation>();

    public virtual BankAccount? BankAccount { get; set; }

    public virtual Member? CreatedByMember { get; set; }

    public virtual Currency Currency { get; set; } = null!;

    public virtual Website Website { get; set; } = null!;
}
