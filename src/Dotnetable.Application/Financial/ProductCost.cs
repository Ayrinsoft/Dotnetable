namespace Dotnetable.Application.Financial;

/// <summary>Local product cost. A stored unit cost wins. Otherwise the USD cost is converted with the line's own price.</summary>
public static class ProductCost
{
    public static decimal Local(decimal unitCost, decimal unitCostUsd, decimal unitPrice, decimal unitPriceUsd, decimal catalogUnitPrice)
    {
        if (unitCost > 0) return unitCost;
        if (unitCostUsd <= 0) return 0;
        if (unitPriceUsd > 0 && unitPrice > 0)
            return unitCostUsd * (unitPrice / unitPriceUsd);
        if (catalogUnitPrice > 0 && unitPriceUsd > 0)
            return unitCostUsd * (catalogUnitPrice / Math.Max(unitPriceUsd, 0.0001m));
        return unitCostUsd;
    }
}
