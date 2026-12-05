CREATE TABLE [dbo].[PriceRuleSiteStates] (
    [WebsiteID] INT      NOT NULL,
    [AppliedOn] DATETIME NOT NULL,
    CONSTRAINT [PK_PriceRuleSiteStates] PRIMARY KEY CLUSTERED ([WebsiteID] ASC),
    CONSTRAINT [FK_PriceRuleSiteStates_Websites] FOREIGN KEY ([WebsiteID]) REFERENCES [dbo].[Websites] ([WebsiteID])
);
