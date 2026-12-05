namespace Dotnetable.Domain.Entities;

/// <summary>Stops the daily job from emailing the same payment or expiry warning twice.</summary>
public class AgencyContractReminder
{
    public int AgencyContractReminderID { get; set; }

    public int AgencyContractID { get; set; }

    /// <summary>0 when the reminder is for the contract itself (end date or support), not one installment.</summary>
    public int AgencyContractInstallmentID { get; set; }

    /// <summary><see cref="Enums.AgencyReminderKind"/>.</summary>
    public byte Kind { get; set; }

    /// <summary>7 = one week before, 0 = on the day, 30 = renewal window, -1 = once overdue.</summary>
    public int ThresholdDays { get; set; }

    public DateTime SentAt { get; set; }

    public virtual AgencyContract AgencyContract { get; set; } = null!;
}
