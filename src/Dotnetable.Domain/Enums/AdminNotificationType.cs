namespace Dotnetable.Domain.Enums;

public enum AdminNotificationType : byte
{
    ContactMessage = 1,
    FormSubmission = 2,
    ClientRegistered = 3,
    NewOrder = 4,
    BankReceipt = 5,
    PaymentReceived = 6,
    WithdrawalRequested = 7,
    SupportTicket = 8,
    /// <summary>Warehouse document submitted / ready to pick / posted.</summary>
    WarehouseDocument = 9,
    /// <summary>Payroll run awaiting action.</summary>
    PayrollPending = 10,
    /// <summary>Tax period closed or ready to file.</summary>
    TaxPeriod = 11,
    /// <summary>A staff task was assigned to this member.</summary>
    StaffTask = 12,
    /// <summary>A message an admin sent by hand from Messages → Send message.</summary>
    DirectMessage = 13,
    /// <summary>A visitor reported a bug or a content problem on the public site.</summary>
    SiteReport = 14,

    /// <summary>A test taker asked for the specialist's private write-up.</summary>
    QuizPrivateReview = 15,

    /// <summary>A website asked website 1 to add a product or a product category.</summary>
    CatalogRequest = 16,

    /// <summary>A visitor submitted a comment on a post or a page.</summary>
    ContentComment = 17,

    /// <summary>An agency-contract installment is coming due, is due today, or is overdue.</summary>
    AgencyContractPayment = 18,

    /// <summary>An agency contract, or its included support window, is near its end date.</summary>
    AgencyContractExpiring = 19,

    /// <summary>Website 1 must set or confirm the next price of an agency contract.</summary>
    AgencyContractPrice = 20,

    /// <summary>An automatic journal could not be posted. The sale itself is unchanged.</summary>
    AccountingBooks = 21,
}
