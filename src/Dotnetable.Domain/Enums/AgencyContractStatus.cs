namespace Dotnetable.Domain.Enums;

public enum AgencyContractStatus : byte
{
    Draft = 0,
    Active = 1,
    Completed = 2,
    Cancelled = 3,
    /// <summary>Replaced by a later contract. Reminders stop. The original journals stay.</summary>
    Renewed = 4,
}

public enum AgencyInstallmentStatus : byte
{
    Open = 0,
    Partial = 1,
    Paid = 2,
    Waived = 3,
}

/// <summary>Why a reminder row was stored. One row per contract, installment, kind, and calendar day.</summary>
public enum AgencyReminderKind : byte
{
    PaymentDue = 1,
    ContractExpiring = 2,
    SupportExpiring = 3,
    /// <summary>Website 1 only: the renewal price still has to be set.</summary>
    PriceUpdate = 4,
}
