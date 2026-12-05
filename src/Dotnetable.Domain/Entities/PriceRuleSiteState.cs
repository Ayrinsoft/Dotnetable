namespace Dotnetable.Domain.Entities;

/// <summary>Last civil date a website's price rules were written onto stored prices.</summary>
public class PriceRuleSiteState
{
    public int WebsiteID { get; set; }

    public DateTime AppliedOn { get; set; }
}
