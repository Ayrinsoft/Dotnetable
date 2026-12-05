CREATE TABLE [dbo].[ProductVariants] (
    [ProductVariantID]  INT             IDENTITY (1, 1) NOT NULL,
    [WebsiteID]         INT             NOT NULL,
    [ProductID]         INT             NOT NULL,
    [Sku]               NVARCHAR (100)  NOT NULL,
    [Title]             NVARCHAR (200)  NOT NULL,
    [IsDefault]         BIT             NOT NULL,
    [ImageFileID]       INT             NULL,
    [ReferencePrice]    DECIMAL (18, 4) NOT NULL,
    [CompareAtPrice]    DECIMAL (18, 4) NULL,
    [ReferencePriceUsd] DECIMAL (18, 4) NOT NULL,
    [CompareAtPriceUsd] DECIMAL (18, 4) NULL,
    [OverridePrice]     DECIMAL (18, 4) NULL,
    [Weight]            DECIMAL (10, 3) NULL,
    [Barcode]           NVARCHAR (100)  NULL,
    [PurchaseCost]      DECIMAL (18, 4) CONSTRAINT [DF_ProductVariants_PurchaseCost] DEFAULT ((0)) NOT NULL,
    [MarginAmount]      DECIMAL (18, 4) CONSTRAINT [DF_ProductVariants_MarginAmount] DEFAULT ((0)) NOT NULL,
    [MarginPercent]     DECIMAL (18, 4) CONSTRAINT [DF_ProductVariants_MarginPercent] DEFAULT ((0)) NOT NULL,
    [UnruledReferencePrice]     DECIMAL (18, 4) NULL,
    [UnruledCompareAtPrice]     DECIMAL (18, 4) NULL,
    [UnruledCompareAtPriceUsd]  DECIMAL (18, 4) NULL,
    [PriceRuleManaged]          BIT             CONSTRAINT [DF_ProductVariants_PriceRuleManaged] DEFAULT ((0)) NOT NULL,
    [PriceRuleUsesStock]        BIT             CONSTRAINT [DF_ProductVariants_PriceRuleUsesStock] DEFAULT ((0)) NOT NULL,
    [IsActive]          BIT             NOT NULL,
    [CreatedAt]         DATETIME        NOT NULL,
    CONSTRAINT [PK_ProductVariants] PRIMARY KEY CLUSTERED ([ProductVariantID] ASC),
    CONSTRAINT [FK_ProductVariants_FileRecords] FOREIGN KEY ([ImageFileID]) REFERENCES [dbo].[FileRecords] ([FileRecordID]),
    CONSTRAINT [FK_ProductVariants_Products] FOREIGN KEY ([ProductID]) REFERENCES [dbo].[Products] ([ProductID]),
    CONSTRAINT [FK_ProductVariants_Websites] FOREIGN KEY ([WebsiteID]) REFERENCES [dbo].[Websites] ([WebsiteID])
);




GO

CREATE NONCLUSTERED INDEX [IX_ProductVariants_ImageFileID]
    ON [dbo].[ProductVariants] ([ImageFileID] ASC);
GO

CREATE NONCLUSTERED INDEX [IX_ProductVariants_ProductID]
    ON [dbo].[ProductVariants] ([ProductID] ASC);
GO

CREATE NONCLUSTERED INDEX [IX_ProductVariants_WebsiteID]
    ON [dbo].[ProductVariants] ([WebsiteID] ASC);
