CREATE TABLE [dbo].[PriceRules] (
    [PriceRuleID]       INT             IDENTITY (1, 1) NOT NULL,
    [WebsiteID]         INT             NOT NULL,
    [Name]              NVARCHAR (200)  NOT NULL,
    [Kind]              TINYINT         NOT NULL,
    [Amount]            DECIMAL (18, 4) NOT NULL,
    [Percent]           DECIMAL (18, 4) NOT NULL,
    [Priority]          INT             NOT NULL,
    [ApplyWithOther]    BIT             NOT NULL,
    [IsActive]          BIT             NOT NULL,
    [StartsOn]          DATETIME        NULL,
    [EndsOn]            DATETIME        NULL,
    [ProductCategoryID] INT             NULL,
    [BrandID]           INT             NULL,
    [SupplierID]        INT             NULL,
    [VendorID]          INT             NULL,
    [ProductID]         INT             NULL,
    [StockBelow]        INT             NULL,
    [CreatedAt]         DATETIME        NOT NULL,
    [UpdatedAt]         DATETIME        NOT NULL,
    CONSTRAINT [PK_PriceRules] PRIMARY KEY CLUSTERED ([PriceRuleID] ASC),
    CONSTRAINT [FK_PriceRules_Websites] FOREIGN KEY ([WebsiteID]) REFERENCES [dbo].[Websites] ([WebsiteID]),
    CONSTRAINT [FK_PriceRules_ProductCategories] FOREIGN KEY ([ProductCategoryID]) REFERENCES [dbo].[ProductCategories] ([ProductCategoryID]),
    CONSTRAINT [FK_PriceRules_Brands] FOREIGN KEY ([BrandID]) REFERENCES [dbo].[Brands] ([BrandID]),
    CONSTRAINT [FK_PriceRules_Suppliers] FOREIGN KEY ([SupplierID]) REFERENCES [dbo].[Suppliers] ([SupplierID]),
    CONSTRAINT [FK_PriceRules_Vendors] FOREIGN KEY ([VendorID]) REFERENCES [dbo].[Vendors] ([VendorID]),
    CONSTRAINT [FK_PriceRules_Products] FOREIGN KEY ([ProductID]) REFERENCES [dbo].[Products] ([ProductID])
);




GO

CREATE NONCLUSTERED INDEX [IX_PriceRules_WebsiteID]
    ON [dbo].[PriceRules] ([WebsiteID] ASC);
GO

CREATE NONCLUSTERED INDEX [IX_PriceRules_ProductCategoryID]
    ON [dbo].[PriceRules] ([ProductCategoryID] ASC);
GO

CREATE NONCLUSTERED INDEX [IX_PriceRules_BrandID]
    ON [dbo].[PriceRules] ([BrandID] ASC);
GO

CREATE NONCLUSTERED INDEX [IX_PriceRules_SupplierID]
    ON [dbo].[PriceRules] ([SupplierID] ASC);
GO

CREATE NONCLUSTERED INDEX [IX_PriceRules_VendorID]
    ON [dbo].[PriceRules] ([VendorID] ASC);
GO

CREATE NONCLUSTERED INDEX [IX_PriceRules_ProductID]
    ON [dbo].[PriceRules] ([ProductID] ASC);
GO
