using Dotnetable.Application.Contracts;
using FluentAssertions;
using Xunit;

namespace Dotnetable.Tests.Contracts;

public class AgencyContractScheduleTests
{
    [Fact]
    public void OneYearContract_AllowsElevenMonthlyInstallments()
    {
        var start = new DateOnly(2026, 1, 1);
        var end = new DateOnly(2027, 1, 1);

        AgencyContractSchedule.MaxMonthlyInstallments(start, end).Should().Be(11);

        var rows = AgencyContractSchedule.BuildMonthly(start, end, 11, 11_000_000m);
        rows.Should().HaveCount(11);
        rows[0].Due.Should().Be(new DateOnly(2026, 2, 1));
        rows[^1].Due.Should().Be(new DateOnly(2026, 12, 1));
        rows[^1].Due.Should().BeBefore(end);
        rows.Sum(r => r.Amount).Should().Be(11_000_000m);
        AgencyContractSchedule.Validate(start, end, rows, 11_000_000m).Should().BeNull();
    }

    [Fact]
    public void TwelveMonthlyInstallments_AreRejectedForAOneYearContract()
    {
        var start = new DateOnly(2026, 3, 15);
        var end = start.AddYears(1);
        var act = () => AgencyContractSchedule.BuildMonthly(start, end, 12, 1200m);
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void DueOnTheEndDate_IsRejected()
    {
        var start = new DateOnly(2026, 1, 1);
        var end = new DateOnly(2027, 1, 1);
        var error = AgencyContractSchedule.Validate(start, end, [(end, 100m)], 100m);
        error.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public void DifferentCurrencies_UseTheSaleCurrencyCost()
    {
        var (cost, rate, error) = AgencyContractSchedule.ResolveCost(12m, "USD", "IRR", 0, 5_000_000m);
        error.Should().BeNull();
        cost.Should().Be(5_000_000m);
        rate.Should().Be(Math.Round(5_000_000m / 12m, 6, MidpointRounding.AwayFromZero));
    }

    [Fact]
    public void FiveYearHosting_AllowsFiftyNineMonthlyInstallments()
    {
        var start = new DateOnly(2026, 6, 1);
        var end = start.AddYears(5);
        AgencyContractSchedule.MaxMonthlyInstallments(start, end).Should().Be(59);
    }

    [Fact]
    public void Installments_AddThreePercentOfTheRemainingPrincipal()
    {
        var start = new DateOnly(2026, 1, 1);
        var end = new DateOnly(2027, 1, 1);
        var monthly = AgencyContractSchedule.BuildMonthly(start, end, 11, 11_000_000m);
        var priced = AgencyContractSchedule.ApplyFinancing(monthly.Select(r => (r.Due, r.Amount)).ToList(), chargeInterest: true);

        priced.Should().HaveCount(11);
        priced[0].Principal.Should().Be(1_000_000m);
        priced[0].Interest.Should().Be(330_000m);
        priced[0].Amount.Should().Be(1_330_000m);
        priced[1].Interest.Should().Be(300_000m);
        priced[^1].Principal.Should().Be(1_000_000m);
        priced[^1].Interest.Should().Be(30_000m);
        priced.Sum(r => r.Principal).Should().Be(11_000_000m);
    }

    [Fact]
    public void Interest_IsZeroWhenTheAdminTurnsItOff_OrThereIsOnePayment()
    {
        var rows = new List<(DateOnly Due, decimal Principal)>
        {
            (new DateOnly(2026, 2, 1), 500m),
            (new DateOnly(2026, 3, 1), 500m),
        };
        AgencyContractSchedule.ApplyFinancing(rows, chargeInterest: false).Sum(r => r.Interest).Should().Be(0);
        AgencyContractSchedule.ApplyFinancing([(new DateOnly(2026, 2, 1), 1000m)], chargeInterest: true)
            .Single().Interest.Should().Be(0);
    }

    [Fact]
    public void Reminder_SendsEveryOtherDayAndNeverTwiceTheSameDay()
    {
        var due = new DateOnly(2026, 12, 14);
        bool Window(DateOnly today) => today <= due && due.DayNumber - today.DayNumber <= 7;

        var first = new DateOnly(2026, 12, 7);
        AgencyContractSchedule.DueForEveryOtherDay(Window(first), first, null).Should().BeTrue();
        AgencyContractSchedule.DueForEveryOtherDay(Window(first), first, first).Should().BeFalse();
        var next = first.AddDays(1);
        AgencyContractSchedule.DueForEveryOtherDay(Window(next), next, first).Should().BeFalse();
        var again = first.AddDays(2);
        AgencyContractSchedule.DueForEveryOtherDay(Window(again), again, first).Should().BeTrue();
        AgencyContractSchedule.DueForEveryOtherDay(false, due, null).Should().BeFalse();
        var after = due.AddDays(1);
        AgencyContractSchedule.DueForEveryOtherDay(after <= due, after, due.AddDays(-1)).Should().BeFalse();
    }
}
