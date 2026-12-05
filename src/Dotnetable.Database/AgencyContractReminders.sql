CREATE TABLE [dbo].[AgencyContractReminders] (
    [AgencyContractReminderID]     INT      IDENTITY (1, 1) NOT NULL,
    [AgencyContractID]             INT      NOT NULL,
    [AgencyContractInstallmentID]  INT      NOT NULL,
    [Kind]                         TINYINT  NOT NULL,
    [ThresholdDays]                INT      NOT NULL,
    [SentAt]                       DATETIME NOT NULL,
    CONSTRAINT [PK_AgencyContractReminders] PRIMARY KEY CLUSTERED ([AgencyContractReminderID] ASC),
    CONSTRAINT [FK_AgencyContractReminders_AgencyContracts] FOREIGN KEY ([AgencyContractID]) REFERENCES [dbo].[AgencyContracts] ([AgencyContractID]) ON DELETE CASCADE
);
GO

CREATE UNIQUE NONCLUSTERED INDEX [IX_AgencyContractReminders_Dedup]
    ON [dbo].[AgencyContractReminders]([AgencyContractID] ASC, [AgencyContractInstallmentID] ASC, [Kind] ASC, [ThresholdDays] ASC);
GO
