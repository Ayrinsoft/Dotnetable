CREATE TABLE [dbo].[SettlementPaymentAllocations] (
    [SettlementPaymentAllocationID] INT             IDENTITY (1, 1) NOT NULL,
    [SettlementPaymentID]           INT             NOT NULL,
    [SettlementID]                  INT             NOT NULL,
    [Amount]                        DECIMAL (18, 4) NOT NULL,
    CONSTRAINT [PK_SettlementPaymentAllocations] PRIMARY KEY CLUSTERED ([SettlementPaymentAllocationID] ASC),
    CONSTRAINT [FK_SettlementPaymentAllocations_SettlementPayments] FOREIGN KEY ([SettlementPaymentID]) REFERENCES [dbo].[SettlementPayments] ([SettlementPaymentID]),
    CONSTRAINT [FK_SettlementPaymentAllocations_Settlements] FOREIGN KEY ([SettlementID]) REFERENCES [dbo].[Settlements] ([SettlementID])
);




GO

CREATE NONCLUSTERED INDEX [IX_SettlementPaymentAllocations_SettlementPaymentID]
    ON [dbo].[SettlementPaymentAllocations] ([SettlementPaymentID] ASC);
GO

CREATE NONCLUSTERED INDEX [IX_SettlementPaymentAllocations_SettlementID]
    ON [dbo].[SettlementPaymentAllocations] ([SettlementID] ASC);
