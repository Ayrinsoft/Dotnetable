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
}
