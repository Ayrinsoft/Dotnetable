using Dotnetable.Domain.Enums;

namespace Dotnetable.Application.Financial;

/// <summary>
/// Applies already-matched price rules to one base price.
/// Higher <see cref="PriceRuleMathInput.Priority"/> runs first.
/// A rule with <see cref="PriceRuleMathInput.ApplyWithOther"/> false stops the lower rules.
/// </summary>
public static class PriceRuleMath
{
    public readonly record struct Input(
        int Id,
        byte Kind,
        decimal Amount,
        decimal Percent,
        int Priority,
        bool ApplyWithOther,
        bool UsesStock);

    public readonly record struct Result(decimal Price, bool DiscountSetsCompareAt, bool UsedStockRule);

    public static bool IsOpen(DateTime? startsOn, DateTime? endsOn, DateTime civilToday)
    {
        var day = civilToday.Date;
        if (startsOn is DateTime start && day < start.Date) return false;
        if (endsOn is DateTime end && day > end.Date) return false;
        return true;
    }

    /// <summary>Iran civil date, so a window such as 1 Esfand through 31 Farvardin follows that calendar.</summary>
    public static DateTime CivilToday()
    {
        try
        {
            var zone = TimeZoneInfo.FindSystemTimeZoneById(
                OperatingSystem.IsWindows() ? "Iran Standard Time" : "Asia/Tehran");
            return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, zone).Date;
        }
        catch (TimeZoneNotFoundException)
        {
            return DateTime.UtcNow.Date;
        }
        catch (InvalidTimeZoneException)
        {
            return DateTime.UtcNow.Date;
        }
    }

    public static Result Apply(decimal basePrice, IReadOnlyList<Input> matchedHighestFirst)
    {
        var price = basePrice;
        var discount = false;
        var usedStock = false;
        foreach (var rule in matchedHighestFirst)
        {
            var before = price;
            price = Adjust(rule.Kind, price, rule.Amount, rule.Percent);
            if (rule.Kind == (byte)PriceRuleKind.Discount && price < before)
                discount = true;
            if (rule.UsesStock)
                usedStock = true;
            if (!rule.ApplyWithOther)
                break;
        }

        return new Result(price, discount && price < basePrice, usedStock);
    }

    public static decimal Adjust(byte kind, decimal price, decimal amount, decimal percent)
    {
        var delta = amount + price * percent / 100m;
        var next = kind == (byte)PriceRuleKind.Markup ? price + delta : price - delta;
        if (next < 0) next = 0;
        return Math.Round(next, 4, MidpointRounding.AwayFromZero);
    }
}
