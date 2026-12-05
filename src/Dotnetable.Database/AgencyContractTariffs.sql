CREATE TABLE [dbo].[AgencyContractTariffs] (
    [AgencyContractTariffID] INT             IDENTITY (1, 1) NOT NULL,
    [Kind]                   TINYINT         NOT NULL,
    [Title]                  NVARCHAR (200)  NOT NULL,
    [SaleAmount]             DECIMAL (18, 2) NOT NULL,
    [SaleCurrencyCode]       CHAR (3)        NOT NULL,
    [CostAmount]             DECIMAL (18, 4) NOT NULL,
    [CostCurrencyCode]       CHAR (3)        NOT NULL,
    [CostInSaleCurrency]     DECIMAL (18, 2) NULL,
    [TermYears]              TINYINT         NULL,
    [IsFixed]                BIT             NOT NULL,
    [IsActive]               BIT             CONSTRAINT [DF_AgencyContractTariffs_IsActive] DEFAULT (CONVERT([bit],(1))) NOT NULL,
    [Notes]                  NVARCHAR (500)  NULL,
    CONSTRAINT [PK_AgencyContractTariffs] PRIMARY KEY CLUSTERED ([AgencyContractTariffID] ASC),
    CONSTRAINT [FK_AgencyContractTariffs_SaleCurrency] FOREIGN KEY ([SaleCurrencyCode]) REFERENCES [dbo].[Currencies] ([CurrencyCode]),
    CONSTRAINT [FK_AgencyContractTariffs_CostCurrency] FOREIGN KEY ([CostCurrencyCode]) REFERENCES [dbo].[Currencies] ([CurrencyCode])
);
GO

CREATE NONCLUSTERED INDEX [IX_AgencyContractTariffs_Kind]
    ON [dbo].[AgencyContractTariffs]([Kind] ASC, [IsActive] ASC);
GO
