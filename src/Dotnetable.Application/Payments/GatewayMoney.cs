using Dotnetable.Application.DTOs;

namespace Dotnetable.Application.Payments;

/// <summary>
/// Converts a shop amount into the integer a gateway bills, and rejects a sandbox payment that is
/// too large to be a test. Iranian shops store Rial (<c>IRR</c>). A Toman price (<c>IRT</c>) is the
/// only case that is multiplied by ten on the way to a Rial gateway.
/// </summary>
public static class GatewayMoney
{
    public static bool IsToman(string? currencyCode)
    {
        var code = (currencyCode ?? "").Trim();
        return code.Equals("IRT", StringComparison.OrdinalIgnoreCase)
            || code.Equals("TOMAN", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Blank currency is rial, matching the sandbox ceiling.</summary>
    public static bool IsIranRial(string? currencyCode)
    {
        var code = (currencyCode ?? "").Trim();
        return code.Length == 0 || code.Equals("IRR", StringComparison.OrdinalIgnoreCase);
    }

    public static long ToGatewayAmount(GatewayAmountUnit unit, decimal amount, string? currencyCode) => unit switch
    {
        GatewayAmountUnit.Rial when IsToman(currencyCode) => Round(amount * 10m),
        GatewayAmountUnit.Rial => Round(amount),
        GatewayAmountUnit.Minor => Round(amount * 100m),
        // PayPing bills in toman. Shop prices are rial, so a major-unit gateway receives IRR / 10.
        GatewayAmountUnit.Major when IsIranRial(currencyCode) => Round(amount / 10m),
        _ => Round(amount),
    };

    public static decimal FromGatewayAmount(GatewayAmountUnit unit, decimal amount, string? currencyCode) => unit switch
    {
        GatewayAmountUnit.Rial when IsToman(currencyCode) => amount / 10m,
        GatewayAmountUnit.Minor => amount / 100m,
        GatewayAmountUnit.Major when IsIranRial(currencyCode) => amount * 10m,
        _ => amount,
    };

    /// <summary>
    /// Sandbox ceiling in the shop's own currency. At or above the ceiling the payment is refused
    /// before any gateway is called. Production has no ceiling.
    /// </summary>
    public static string? SandboxRejection(decimal amount, string? currencyCode)
    {
        var code = string.IsNullOrWhiteSpace(currencyCode) ? "IRR" : currencyCode.Trim().ToUpperInvariant();
        var ceiling = code switch
        {
            "IRR" => 50_000m,
            "IRT" or "TOMAN" => 5_000m,
            "TRY" => 10m,
            "USD" or "EUR" or "GBP" or "CHF" or "AED" => 1m,
            _ => 1m,
        };
        if (amount < ceiling) return null;
        return $"Sandbox mode refuses {amount} {code}. A test payment must be under {ceiling} {code}.";
    }

    /// <summary>Splits a gateway amount by percent. The last share absorbs the rounding remainder.</summary>
    public static IReadOnlyList<(string Iban, long Amount)> Split(
        long total, IReadOnlyList<GatewayIbanShare> shares)
    {
        var usable = shares
            .Where(s => !string.IsNullOrWhiteSpace(s.Iban) && s.Percent > 0)
            .ToList();
        if (usable.Count == 0 || total <= 0) return [];

        var result = new List<(string Iban, long Amount)>(usable.Count);
        long assigned = 0;
        for (var i = 0; i < usable.Count; i++)
        {
            var share = i == usable.Count - 1
                ? total - assigned
                : (long)Math.Round(total * usable[i].Percent / 100m, MidpointRounding.AwayFromZero);
            assigned += share;
            result.Add((usable[i].Iban.Trim(), share));
        }
        return result;
    }

    public static string? SharesError(IReadOnlyList<GatewayIbanShare> shares)
    {
        var usable = shares.Where(s => !string.IsNullOrWhiteSpace(s.Iban) && s.Percent > 0).ToList();
        if (usable.Count == 0) return null;
        var sum = usable.Sum(s => s.Percent);
        return Math.Abs(sum - 100m) <= 0.01m
            ? null
            : "IBAN shares must add up to 100 percent.";
    }

    private static long Round(decimal amount) => (long)Math.Round(amount, MidpointRounding.AwayFromZero);
}
