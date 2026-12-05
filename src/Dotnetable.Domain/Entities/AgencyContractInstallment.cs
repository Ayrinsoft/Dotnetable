namespace Dotnetable.Domain.Entities;

public class AgencyContractInstallment
{
    public int AgencyContractInstallmentID { get; set; }

    public int AgencyContractID { get; set; }

    public int Sequence { get; set; }

    /// <summary>Must be strictly before the contract end date.</summary>
    public DateOnly DueDate { get; set; }

    /// <summary>Share of the contract price, before financing and before tax added on top.</summary>
    public decimal PrincipalAmount { get; set; }

    /// <summary>Financing on the principal still unpaid before this installment. Zero when the admin turned it off.</summary>
    public decimal InterestAmount { get; set; }

    /// <summary>Tax attributed to this installment. Included in <see cref="Amount"/> only when prices exclude tax.</summary>
    public decimal TaxAmount { get; set; }

    /// <summary>What the client pays on this row: principal + financing, plus tax when tax is added on top.</summary>
    public decimal Amount { get; set; }

    public decimal PaidAmount { get; set; }

    /// <summary><see cref="Enums.AgencyInstallmentStatus"/>.</summary>
    public byte Status { get; set; }

    public DateTime? PaidAt { get; set; }

    public string? Note { get; set; }

    public virtual AgencyContract AgencyContract { get; set; } = null!;
}
