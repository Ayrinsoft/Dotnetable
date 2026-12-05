CREATE TABLE [dbo].[AgencyContractInstallments] (
    [AgencyContractInstallmentID] INT             IDENTITY (1, 1) NOT NULL,
    [AgencyContractID]            INT             NOT NULL,
    [Sequence]                    INT             NOT NULL,
    [DueDate]                     DATE            NOT NULL,
    [Amount]                      DECIMAL (18, 2) NOT NULL,
    [PaidAmount]                  DECIMAL (18, 2) NOT NULL,
    [Status]                      TINYINT         NOT NULL,
    [PaidAt]                      DATETIME        NULL,
    [Note]                        NVARCHAR (500)  NULL,
    CONSTRAINT [PK_AgencyContractInstallments] PRIMARY KEY CLUSTERED ([AgencyContractInstallmentID] ASC),
    CONSTRAINT [FK_AgencyContractInstallments_AgencyContracts] FOREIGN KEY ([AgencyContractID]) REFERENCES [dbo].[AgencyContracts] ([AgencyContractID]) ON DELETE CASCADE
);
GO

CREATE UNIQUE NONCLUSTERED INDEX [IX_AgencyContractInstallments_AgencyContractID_Sequence]
    ON [dbo].[AgencyContractInstallments]([AgencyContractID] ASC, [Sequence] ASC);
GO

CREATE NONCLUSTERED INDEX [IX_AgencyContractInstallments_DueDate]
    ON [dbo].[AgencyContractInstallments]([DueDate] ASC);
GO
