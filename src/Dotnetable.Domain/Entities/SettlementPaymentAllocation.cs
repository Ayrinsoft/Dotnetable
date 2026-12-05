namespace Dotnetable.Domain.Entities;

/// <summary>How much of one accrual settlement a cash payment closed.</summary>
public class SettlementPaymentAllocation
{
    public int SettlementPaymentAllocationID { get; set; }

    public int SettlementPaymentID { get; set; }

    public int SettlementID { get; set; }

    public decimal Amount { get; set; }

    public virtual SettlementPayment SettlementPayment { get; set; } = null!;

    public virtual Settlement Settlement { get; set; } = null!;
}
