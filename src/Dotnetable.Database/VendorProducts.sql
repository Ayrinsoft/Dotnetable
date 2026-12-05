CREATE TABLE [dbo].[VendorProducts] (
    [VendorProductID]    INT             IDENTITY (1, 1) NOT NULL,
    [WebsiteID]          INT             NOT NULL,
    [VendorID]           INT             NOT NULL,
    [ProductVariantID]   INT             NOT NULL,
    [ReferencePrice]     DECIMAL (18, 4) NOT NULL,
    [OverridePriceLocal] DECIMAL (18, 4) NULL,
    [ReferencePriceUsd]  DECIMAL (18, 4) NOT NULL,
    [OverridePrice]      DECIMAL (18, 4) NULL,
    [StockQuantity]      INT             NOT NULL,
    [QuantityReserved]   INT             NOT NULL,
    [DeliveryDays]       INT             NOT NULL,
    [IsActive]           BIT             NOT NULL,
    [ItemCondition]      TINYINT         DEFAULT (CONVERT([tinyint],(1))) NOT NULL,
    [HealthGrade]        TINYINT         DEFAULT (CONVERT([tinyint],(0))) NOT NULL,
    [PurchaseCost]       DECIMAL (18, 4) CONSTRAINT [DF_VendorProducts_PurchaseCost] DEFAULT ((0)) NOT NULL,
    [MarginAmount]       DECIMAL (18, 4) CONSTRAINT [DF_VendorProducts_MarginAmount] DEFAULT ((0)) NOT NULL,
    [MarginPercent]      DECIMAL (18, 4) CONSTRAINT [DF_VendorProducts_MarginPercent] DEFAULT ((0)) NOT NULL,
    [UnruledReferencePrice] DECIMAL (18, 4) NULL,
    [PriceRuleManaged]      BIT             CONSTRAINT [DF_VendorProducts_PriceRuleManaged] DEFAULT ((0)) NOT NULL,
    [PriceRuleUsesStock]    BIT             CONSTRAINT [DF_VendorProducts_PriceRuleUsesStock] DEFAULT ((0)) NOT NULL,
    CONSTRAINT [PK_VendorProducts] PRIMARY KEY CLUSTERED ([VendorProductID] ASC),
    CONSTRAINT [FK_VendorProducts_ProductVariants] FOREIGN KEY ([ProductVariantID]) REFERENCES [dbo].[ProductVariants] ([ProductVariantID]),
    CONSTRAINT [FK_VendorProducts_Vendors] FOREIGN KEY ([VendorID]) REFERENCES [dbo].[Vendors] ([VendorID]),
    CONSTRAINT [FK_VendorProducts_Websites] FOREIGN KEY ([WebsiteID]) REFERENCES [dbo].[Websites] ([WebsiteID])
);




GO

CREATE NONCLUSTERED INDEX [IX_VendorProducts_ProductVariantID]
    ON [dbo].[VendorProducts] ([ProductVariantID] ASC);
GO

CREATE NONCLUSTERED INDEX [IX_VendorProducts_VendorID]
    ON [dbo].[VendorProducts] ([VendorID] ASC);
GO

CREATE NONCLUSTERED INDEX [IX_VendorProducts_WebsiteID]
    ON [dbo].[VendorProducts] ([WebsiteID] ASC);
