namespace Dotnetable.Application.Financial;

/// <summary>
/// Local warehouse cost and its USD mirror. <paramref name="usdToLocal"/> is local units per 1 USD
/// (<c>CurrencyRate.USDToCurrency</c>). A missing rate stores no dollars, so a rial figure is never kept as USD.
/// </summary>
public static class StockCost
{
    public static decimal Round(decimal value) =>
        Math.Round(value, 4, MidpointRounding.AwayFromZero);

    public static decimal ToUsd(decimal local, decimal usdToLocal)
    {
        if (local == 0 || usdToLocal <= 0) return 0;
        return Round(local / usdToLocal);
    }

    /// <summary>
    /// Older stock lines copied the local amount into the USD column. When one USD buys more than one local unit
    /// (rial and the like) that copy is not dollars. A USD site has rate 1, so equal columns are genuine dollars.
    /// </summary>
    public static decimal TrustedUsd(decimal local, decimal storedUsd, decimal usdToLocal)
    {
        if (local > 0 && storedUsd > 0 && storedUsd == local && usdToLocal > 1.0001m)
            return ToUsd(local, usdToLocal);
        if (storedUsd > 0) return Round(storedUsd);
        return ToUsd(local, usdToLocal);
    }

    /// <summary>Prefer the local average. Fall back to USD × rate only when no local average was stored.</summary>
    public static (decimal Local, decimal Usd) FromInventory(decimal avgCost, decimal avgCostUsd, decimal usdToLocal)
    {
        if (avgCost > 0)
            return (avgCost, TrustedUsd(avgCost, avgCostUsd, usdToLocal));
        if (avgCostUsd > 0 && usdToLocal > 0)
            return (Round(avgCostUsd * usdToLocal), Round(avgCostUsd));
        return (0, 0);
    }
}
