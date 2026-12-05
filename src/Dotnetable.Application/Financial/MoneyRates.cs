namespace Dotnetable.Application.Financial;

/// <summary>
/// Converts a journal amount into the website default currency.
/// A currency rate stores local units per one USD. A missing rate returns null
/// so the caller can drop the whole journal instead of inventing a rate.
/// </summary>
public static class MoneyRates
{
    public static decimal? ToDefault(string? fromCurrency, string toCurrency, IReadOnlyDictionary<string, decimal> usdToCurrency)
    {
        var to = string.IsNullOrWhiteSpace(toCurrency) ? "USD" : toCurrency.Trim().ToUpperInvariant();
        var from = string.IsNullOrWhiteSpace(fromCurrency) ? to : fromCurrency.Trim().ToUpperInvariant();
        if (from == to) return 1m;
        var fromRate = PerUsd(from, usdToCurrency);
        var toRate = PerUsd(to, usdToCurrency);
        if (fromRate is null || toRate is null || fromRate <= 0) return null;
        return toRate.Value / fromRate.Value;
    }

    private static decimal? PerUsd(string code, IReadOnlyDictionary<string, decimal> usdToCurrency)
    {
        if (code == "USD") return 1m;
        return usdToCurrency.TryGetValue(code, out var rate) && rate > 0 ? rate : null;
    }
}
