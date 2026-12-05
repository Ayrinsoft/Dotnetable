namespace Dotnetable.Domain.Entities;

public class AgencyContractInstallment
{
    public int AgencyContractInstallmentID { get; set; }

    public int AgencyContractID { get; set; }

    public int Sequence { get; set; }

    /// <summary>Must be strictly before the contract end date.</summary>
    public DateOnly DueDate { get; set; }

    public decimal Amount { get; set; }

    public decimal PaidAmount { get; set; }

    /// <summary><see cref="Enums.AgencyInstallmentStatus"/>.</summary>
    public byte Status { get; set; }

    public DateTime? PaidAt { get; set; }

    public string? Note { get; set; }

    public virtual AgencyContract AgencyContract { get; set; } = null!;
}
