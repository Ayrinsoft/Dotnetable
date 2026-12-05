namespace Dotnetable.Application.Contracts;

/// <summary>
/// Installment dates for an agency contract.
/// A one-year contract billed monthly allows at most 11 installments: the first is one month
/// after the start and the last is strictly before the end, so the client has paid before the term ends.
/// </summary>
public static class AgencyContractSchedule
{
    public const int DefaultPaymentNoticeDays = 7;
    public const int DefaultRenewalNoticeDays = 30;

    /// <summary>Financing added to each installment: this rate times the principal still unpaid before that installment.</summary>
    public const decimal DefaultInterestRate = 0.03m;

    public readonly record struct PricedInstallment(DateOnly Due, decimal Principal, decimal Interest)
    {
        public decimal Amount => Principal + Interest;
    }

    public static int MaxMonthlyInstallments(DateOnly start, DateOnly end)
    {
        if (end <= start) return 0;
        var count = 0;
        while (start.AddMonths(count + 1) < end)
            count++;
        return count;
    }

    public static IReadOnlyList<(DateOnly Due, decimal Amount)> BuildMonthly(
        DateOnly start, DateOnly end, int count, decimal total)
    {
        if (count < 1)
            throw new ArgumentOutOfRangeException(nameof(count), "At least one installment is required.");
        var max = MaxMonthlyInstallments(start, end);
        if (count > max)
            throw new InvalidOperationException(
                $"A contract from {start:yyyy-MM-dd} to {end:yyyy-MM-dd} allows at most {max} monthly installments so the last payment is before the end date.");

        var rows = new List<(DateOnly Due, decimal Amount)>(count);
        var each = Math.Round(total / count, 2, MidpointRounding.AwayFromZero);
        decimal allocated = 0;
        for (var i = 1; i <= count; i++)
        {
            var amount = i == count ? Math.Round(total - allocated, 2, MidpointRounding.AwayFromZero) : each;
            allocated += amount;
            rows.Add((start.AddMonths(i), amount));
        }
        return rows;
    }

    /// <summary>Null when the schedule is valid.</summary>
    public static string? Validate(
        DateOnly start, DateOnly end, IReadOnlyList<(DateOnly Due, decimal Amount)> rows, decimal saleAmount)
    {
        if (end <= start)
            return "Contract end must be after the start.";
        if (saleAmount < 0)
            return "The amount charged cannot be negative.";
        if (rows.Count == 0)
            return "Add at least one installment.";
        if (rows.Any(r => r.Amount <= 0))
            return "Each installment must be greater than zero.";
        if (rows.Any(r => r.Due < start))
            return "An installment cannot be due before the contract starts.";
        if (rows.Any(r => r.Due >= end))
            return "The last installment must be strictly before the contract end. A one-year contract can have at most 11 monthly payments.";
        var sum = rows.Sum(r => r.Amount);
        if (Math.Abs(sum - saleAmount) > 0.009m)
            return "Installments must add up to the amount charged.";
        return null;
    }

    /// <summary>
    /// Supplier cost in the sale currency. Same currency copies the cost.
    /// Different currencies use <paramref name="explicitCostInSale"/> when provided, otherwise cost × rate.
    /// </summary>
    public static (decimal CostInSale, decimal Rate, string? Error) ResolveCost(
        decimal costAmount, string costCurrency, string saleCurrency, decimal fxRateToSale, decimal? explicitCostInSale)
    {
        if (costAmount < 0)
            return (0, 0, "Cost cannot be negative.");
        if (string.Equals(costCurrency, saleCurrency, StringComparison.OrdinalIgnoreCase))
            return (Math.Round(costAmount, 2, MidpointRounding.AwayFromZero), 1m, null);

        if (explicitCostInSale is decimal given)
        {
            if (given < 0)
                return (0, 0, "Cost in the sale currency cannot be negative.");
            var rate = costAmount == 0 ? 0 : Math.Round(given / costAmount, 6, MidpointRounding.AwayFromZero);
            return (Math.Round(given, 2, MidpointRounding.AwayFromZero), rate, null);
        }

        if (fxRateToSale <= 0)
            return (0, 0, "Enter the cost in the sale currency (or an exchange rate) when the cost currency differs.");
        var converted = Math.Round(costAmount * fxRateToSale, 2, MidpointRounding.AwayFromZero);
        return (converted, fxRateToSale, null);
    }

    /// <summary>
    /// Adds financing on top of the principal. A single payment, or the switch off, stays at the principal.
    /// Each later installment is the principal slice plus <paramref name="rate"/> of the principal still unpaid before it.
    /// </summary>
    public static IReadOnlyList<PricedInstallment> ApplyFinancing(
        IReadOnlyList<(DateOnly Due, decimal Principal)> rows, bool chargeInterest, decimal rate = DefaultInterestRate)
    {
        var ordered = rows.OrderBy(r => r.Due).ToList();
        var charge = chargeInterest && ordered.Count > 1 && rate > 0;
        decimal outstanding = ordered.Sum(r => r.Principal);
        var priced = new List<PricedInstallment>(ordered.Count);
        foreach (var row in ordered)
        {
            var principal = RoundMoney(row.Principal);
            var interest = charge ? RoundMoney(outstanding * rate) : 0m;
            priced.Add(new PricedInstallment(row.Due, principal, interest));
            outstanding = RoundMoney(outstanding - principal);
        }
        return priced;
    }

    /// <summary>
    /// True on the first day inside the window, then every other day, and never twice on the same date.
    /// The window is decided by the caller (through the due date, or until a price is set).
    /// </summary>
    public static bool DueForEveryOtherDay(bool inWindow, DateOnly today, DateOnly? lastSentOn)
    {
        if (!inWindow) return false;
        if (lastSentOn is null) return true;
        if (lastSentOn.Value == today) return false;
        return today.DayNumber - lastSentOn.Value.DayNumber >= 2;
    }

    /// <summary>Splits <paramref name="total"/> across <paramref name="weights"/>. The last share absorbs the rounding remainder.</summary>
    public static IReadOnlyList<decimal> Allocate(decimal total, IReadOnlyList<decimal> weights)
    {
        if (weights.Count == 0) return Array.Empty<decimal>();
        var sum = weights.Sum();
        if (total == 0 || sum == 0) return weights.Select(_ => 0m).ToList();
        var shares = new List<decimal>(weights.Count);
        decimal allocated = 0;
        for (var i = 0; i < weights.Count; i++)
        {
            if (i == weights.Count - 1)
                shares.Add(RoundMoney(total - allocated));
            else
            {
                var part = RoundMoney(total * weights[i] / sum);
                allocated += part;
                shares.Add(part);
            }
        }
        return shares;
    }

    public static decimal RoundMoney(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
