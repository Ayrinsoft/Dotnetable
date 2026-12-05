CREATE TABLE [dbo].[AgencyContracts] (
    [AgencyContractID]          INT             IDENTITY (1, 1) NOT NULL,
    [ClientWebsiteID]           INT             NOT NULL,
    [ContractNumber]            NVARCHAR (32)   NOT NULL,
    [Kind]                      TINYINT         NOT NULL,
    [Title]                     NVARCHAR (200)  NOT NULL,
    [Status]                    TINYINT         NOT NULL,
    [StartDate]                 DATE            NOT NULL,
    [EndDate]                   DATE            NOT NULL,
    [SaleAmount]                DECIMAL (18, 2) NOT NULL,
    [SaleCurrencyCode]          CHAR (3)        NOT NULL,
    [CostAmount]                DECIMAL (18, 4) NOT NULL,
    [CostCurrencyCode]          CHAR (3)        NOT NULL,
    [FxRateToSale]              DECIMAL (18, 6) NOT NULL,
    [CostInSaleCurrency]        DECIMAL (18, 2) NOT NULL,
    [IncludeSupport]            BIT             NOT NULL,
    [SupportEndDate]            DATE            NULL,
    [TermYears]                 TINYINT         NULL,
    [DomainName]                NVARCHAR (253)  NULL,
    [ExternalReference]         NVARCHAR (100)  NULL,
    [Notes]                     NVARCHAR (2000) NULL,
    [PaymentNoticeDays]         INT             CONSTRAINT [DF_AgencyContracts_PaymentNoticeDays] DEFAULT ((7)) NOT NULL,
    [RenewalNoticeDays]         INT             CONSTRAINT [DF_AgencyContracts_RenewalNoticeDays] DEFAULT ((30)) NOT NULL,
    [ReportToTax]               BIT             CONSTRAINT [DF_AgencyContracts_ReportToTax] DEFAULT (CONVERT([bit],(1))) NOT NULL,
    [ChargeInstallmentInterest] BIT             CONSTRAINT [DF_AgencyContracts_ChargeInstallmentInterest] DEFAULT (CONVERT([bit],(1))) NOT NULL,
    [InterestRate]              DECIMAL (9, 6)  CONSTRAINT [DF_AgencyContracts_InterestRate] DEFAULT ((0.03)) NOT NULL,
    [FinancingAmount]           DECIMAL (18, 2) CONSTRAINT [DF_AgencyContracts_FinancingAmount] DEFAULT ((0)) NOT NULL,
    [TaxAmount]                 DECIMAL (18, 2) CONSTRAINT [DF_AgencyContracts_TaxAmount] DEFAULT ((0)) NOT NULL,
    [PricesIncludeTax]          BIT             CONSTRAINT [DF_AgencyContracts_PricesIncludeTax] DEFAULT (CONVERT([bit],(0))) NOT NULL,
    [RenewalSaleAmount]         DECIMAL (18, 2) NULL,
    [RenewalSaleCurrencyCode]   CHAR (3)        NULL,
    [RenewalCostAmount]         DECIMAL (18, 4) NULL,
    [RenewalCostCurrencyCode]   CHAR (3)        NULL,
    [RenewalCostInSaleCurrency] DECIMAL (18, 2) NULL,
    [RenewalPriceSetAt]         DATETIME        NULL,
    [RenewedFromContractID]     INT             NULL,
    [RecognitionEventGroupId]   UNIQUEIDENTIFIER NULL,
    [CostPaymentEventGroupId]   UNIQUEIDENTIFIER NULL,
    [CostSettledAt]             DATETIME        NULL,
    [CreatedByMemberID]         INT             NULL,
    [CreatedAt]                 DATETIME        NOT NULL,
    [UpdatedAt]                 DATETIME        NOT NULL,
    [CancelledAt]               DATETIME        NULL,
    [CancelReason]              NVARCHAR (500)  NULL,
    CONSTRAINT [PK_AgencyContracts] PRIMARY KEY CLUSTERED ([AgencyContractID] ASC),
    CONSTRAINT [FK_AgencyContracts_Websites] FOREIGN KEY ([ClientWebsiteID]) REFERENCES [dbo].[Websites] ([WebsiteID]),
    CONSTRAINT [FK_AgencyContracts_SaleCurrency] FOREIGN KEY ([SaleCurrencyCode]) REFERENCES [dbo].[Currencies] ([CurrencyCode]),
    CONSTRAINT [FK_AgencyContracts_CostCurrency] FOREIGN KEY ([CostCurrencyCode]) REFERENCES [dbo].[Currencies] ([CurrencyCode]),
    CONSTRAINT [FK_AgencyContracts_Members] FOREIGN KEY ([CreatedByMemberID]) REFERENCES [dbo].[Members] ([MemberID]),
    CONSTRAINT [FK_AgencyContracts_RenewedFrom] FOREIGN KEY ([RenewedFromContractID]) REFERENCES [dbo].[AgencyContracts] ([AgencyContractID])
);
GO

CREATE UNIQUE NONCLUSTERED INDEX [IX_AgencyContracts_ContractNumber]
    ON [dbo].[AgencyContracts]([ContractNumber] ASC);
GO

CREATE NONCLUSTERED INDEX [IX_AgencyContracts_ClientWebsiteID]
    ON [dbo].[AgencyContracts]([ClientWebsiteID] ASC);
GO

CREATE NONCLUSTERED INDEX [IX_AgencyContracts_Status_EndDate]
    ON [dbo].[AgencyContracts]([Status] ASC, [EndDate] ASC);
GO
