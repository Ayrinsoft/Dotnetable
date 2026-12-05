namespace Dotnetable.Application.Financial;

/// <summary>
/// Selling price from purchase cost: cost + fixed amount + percent of the cost.
/// 1,000,000 + 10,000 + 1.5% = 1,025,000. The percent is of the cost, then the fixed amount is added.
/// When both the fixed amount and the percent are zero, the typed price is left as the operator entered it.
/// </summary>
public static class SellMargin
{
    public static bool IsConfigured(decimal fixedAmount, decimal percent) =>
        fixedAmount != 0 || percent != 0;

    public static decimal Price(decimal cost, decimal fixedAmount, decimal percent)
    {
        var price = cost * (1m + percent / 100m) + fixedAmount;
        if (price < 0) price = 0;
        return Math.Round(price, 4, MidpointRounding.AwayFromZero);
    }
}
