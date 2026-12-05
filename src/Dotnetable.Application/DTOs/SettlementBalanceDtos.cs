namespace Dotnetable.Application.DTOs;

/// <summary>One counterparty balance: what is still owed, and the last cash settlement.</summary>
public sealed class SettlementBalanceRow
{
    public byte PartyKind { get; init; }
    public int PartyId { get; init; }
    public byte TargetType { get; init; }
    public string PartyLabel { get; init; } = "";
    public string CurrencyCode { get; init; } = "";
    public decimal Obligation { get; init; }
    public decimal Paid { get; init; }
    public decimal Outstanding { get; init; }
    public int OpenDocumentCount { get; init; }
    public DateTime? LastPaidAt { get; init; }
    public decimal? LastPaidAmount { get; init; }
}

public sealed class SettlementPayRequest
{
    public int WebsiteId { get; init; }
    public byte PartyKind { get; init; }
    public int PartyId { get; init; }
    public string CurrencyCode { get; init; } = "";
    /// <summary>Null pays the whole outstanding balance in this scope.</summary>
    public decimal? Amount { get; init; }
    /// <summary>When set, only this accrual document is paid.</summary>
    public int? SettlementId { get; init; }
    public int? BankAccountId { get; init; }
    public string? PaymentRef { get; init; }
    public int? MemberId { get; init; }
}

public sealed class SettlementPayResult
{
    public bool Success { get; init; }
    public string? Error { get; init; }
    public decimal PaidAmount { get; init; }
    public decimal OutstandingAfter { get; init; }
    public int? SettlementPaymentId { get; init; }

    public static SettlementPayResult Fail(string error) => new() { Success = false, Error = error };

    public static SettlementPayResult Ok(decimal paid, decimal outstandingAfter, int paymentId) => new()
    {
        Success = true,
        PaidAmount = paid,
        OutstandingAfter = outstandingAfter,
        SettlementPaymentId = paymentId,
    };
}
