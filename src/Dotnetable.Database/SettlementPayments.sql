CREATE TABLE [dbo].[SettlementPayments] (
    [SettlementPaymentID] INT             IDENTITY (1, 1) NOT NULL,
    [WebsiteID]           INT             NOT NULL,
    [PartyKind]           TINYINT         NOT NULL,
    [PartyId]             INT             NOT NULL,
    [CurrencyCode]        CHAR (3)        NOT NULL,
    [Amount]              DECIMAL (18, 4) NOT NULL,
    [OutstandingBefore]   DECIMAL (18, 4) NOT NULL,
    [OutstandingAfter]    DECIMAL (18, 4) NOT NULL,
    [BankAccountID]       INT             NULL,
    [PaymentRefNumber]    NVARCHAR (100)  NULL,
    [Note]                NVARCHAR (500)  NULL,
    [CreatedByMemberID]   INT             NULL,
    [PaidAt]              DATETIME        NOT NULL,
    CONSTRAINT [PK_SettlementPayments] PRIMARY KEY CLUSTERED ([SettlementPaymentID] ASC),
    CONSTRAINT [FK_SettlementPayments_BankAccounts] FOREIGN KEY ([BankAccountID]) REFERENCES [dbo].[BankAccounts] ([BankAccountID]),
    CONSTRAINT [FK_SettlementPayments_Currencies] FOREIGN KEY ([CurrencyCode]) REFERENCES [dbo].[Currencies] ([CurrencyCode]),
    CONSTRAINT [FK_SettlementPayments_Members] FOREIGN KEY ([CreatedByMemberID]) REFERENCES [dbo].[Members] ([MemberID]),
    CONSTRAINT [FK_SettlementPayments_Websites] FOREIGN KEY ([WebsiteID]) REFERENCES [dbo].[Websites] ([WebsiteID])
);




GO

CREATE NONCLUSTERED INDEX [IX_SettlementPayments_WebsiteID]
    ON [dbo].[SettlementPayments] ([WebsiteID] ASC);
GO

CREATE NONCLUSTERED INDEX [IX_SettlementPayments_Party]
    ON [dbo].[SettlementPayments] ([WebsiteID] ASC, [PartyKind] ASC, [PartyId] ASC);
GO

CREATE NONCLUSTERED INDEX [IX_SettlementPayments_BankAccountID]
    ON [dbo].[SettlementPayments] ([BankAccountID] ASC);
GO

CREATE NONCLUSTERED INDEX [IX_SettlementPayments_CreatedByMemberID]
    ON [dbo].[SettlementPayments] ([CreatedByMemberID] ASC);
GO

CREATE NONCLUSTERED INDEX [IX_SettlementPayments_CurrencyCode]
    ON [dbo].[SettlementPayments] ([CurrencyCode] ASC);
