using Dotnetable.Application.DTOs;
using Dotnetable.Application.Interfaces;
using Dotnetable.Application.Payments;
using Dotnetable.Application.Security;
using Dotnetable.Infrastructure.Payments;
using FluentAssertions;
using Xunit;

namespace Dotnetable.Tests.Services;

/// <summary>
/// The two places where a small mistake is expensive: what a gateway is actually asked to charge,
/// and what a customer is allowed to upload.
/// </summary>
public class PaymentGatewayAndUploadTests
{
    private static readonly IHttpClientFactory HttpClients = new StubHttpClientFactory();

    // ── Amount denomination ─────────────────────────────────────────

    [Fact]
    public void IranianAggregators_DeclareTheUnitTheyActuallyBillIn()
    {
        // The shop stores Rial. These aggregators bill in Rial and are sent the stored number as-is.
        // PayPing bills in the major unit. Multiplying every Iranian gateway by ten would charge
        // ten times too much.
        new ZarinpalGatewayProvider(HttpClients).AmountUnit.Should().Be(GatewayAmountUnit.Rial);
        new ZibalGatewayProvider(HttpClients).AmountUnit.Should().Be(GatewayAmountUnit.Rial);
        new IdPayGatewayProvider(HttpClients).AmountUnit.Should().Be(GatewayAmountUnit.Rial);
        new NextPayGatewayProvider(HttpClients).AmountUnit.Should().Be(GatewayAmountUnit.Rial);
        new PayIrGatewayProvider(HttpClients).AmountUnit.Should().Be(GatewayAmountUnit.Rial);

        new PayPingGatewayProvider(HttpClients).AmountUnit.Should().Be(GatewayAmountUnit.Major);
    }

    [Fact]
    public void InternationalGateways_DeclareTheirOwnUnits()
    {
        new StripeGatewayProvider(HttpClients).AmountUnit.Should().Be(GatewayAmountUnit.Minor);
        new PayPalGatewayProvider(HttpClients).AmountUnit.Should().Be(GatewayAmountUnit.Major);
        new YapiKrediGatewayProvider(HttpClients).AmountUnit.Should().Be(GatewayAmountUnit.Minor);
    }

    [Fact]
    public void IrrIsSentAsStored_AndTomanIsMultipliedByTen()
    {
        GatewayMoney.ToGatewayAmount(GatewayAmountUnit.Rial, 49_999m, "IRR").Should().Be(49_999);
        GatewayMoney.ToGatewayAmount(GatewayAmountUnit.Rial, 4_999m, "IRT").Should().Be(49_990);
        GatewayMoney.ToGatewayAmount(GatewayAmountUnit.Major, 50_000m, "IRR").Should().Be(5_000);
        GatewayMoney.FromGatewayAmount(GatewayAmountUnit.Major, 5_000m, "IRR").Should().Be(50_000m);
        GatewayMoney.FromGatewayAmount(GatewayAmountUnit.Rial, 49_990m, "IRT").Should().Be(4_999m);
    }

    [Fact]
    public void SandboxCeiling_RejectsAHighTestAmount()
    {
        GatewayMoney.SandboxRejection(49_999m, "IRR").Should().BeNull();
        GatewayMoney.SandboxRejection(50_000m, "IRR").Should().NotBeNull();
        GatewayMoney.SandboxRejection(4_999m, "IRT").Should().BeNull();
        GatewayMoney.SandboxRejection(5_000m, "TOMAN").Should().NotBeNull();
        GatewayMoney.SandboxRejection(9.99m, "TRY").Should().BeNull();
        GatewayMoney.SandboxRejection(10m, "TRY").Should().NotBeNull();
        GatewayMoney.SandboxRejection(0.99m, "USD").Should().BeNull();
        GatewayMoney.SandboxRejection(1m, "EUR").Should().NotBeNull();
        GatewayMoney.SandboxRejection(1_000_000m, null).Should().NotBeNull();
    }

    [Fact]
    public void IbanSplit_LastShareAbsorbsTheRemainder_AndMustTotalOneHundred()
    {
        var shares = new List<GatewayIbanShare>
        {
            new() { Iban = "IR1", Percent = 33.33m },
            new() { Iban = "IR2", Percent = 66.67m },
        };
        GatewayMoney.SharesError(shares).Should().BeNull();
        var split = GatewayMoney.Split(100, shares);
        split.Should().HaveCount(2);
        split.Sum(s => s.Amount).Should().Be(100);
        split[^1].Iban.Should().Be("IR2");

        GatewayMoney.SharesError([new GatewayIbanShare { Iban = "IR1", Percent = 40 }])
            .Should().NotBeNull();
        GatewayMoney.SharesError([]).Should().BeNull();
    }

    [Fact]
    public async Task Sandbox_RefusesALargeRialAmountBeforeTheBankIsCalled()
    {
        var ctx = new PaymentGatewayContext
        {
            IsSandbox = true,
            SettingsJson = """{"merchantId":"abc"}""",
        };
        var result = await new ZarinpalGatewayProvider(HttpClients).InitiateAsync(
            ctx, new GatewayPaymentRequest(1, 50_000m, "IRR", "1", "https://shop.test/cb"));

        result.Success.Should().BeFalse();
        result.Error.Should().Contain("Sandbox");
    }

    [Fact]
    public async Task AGatewayThatCannotSplit_RefusesIbanShares()
    {
        var ctx = new PaymentGatewayContext
        {
            IsSandbox = true,
            SettingsJson = """{"merchant":"x","ibans":[{"iban":"IR1","percent":100}]}""",
        };
        var result = await new ZibalGatewayProvider(HttpClients).InitiateAsync(
            ctx, new GatewayPaymentRequest(1, 1_000m, "IRR", "1", "https://shop.test/cb"));

        result.Success.Should().BeFalse();
        result.Error.Should().Contain("IBAN");
    }

    [Fact]
    public async Task ZarinPal_RefusesAPartialSameCardRefundBeforeCallingTheBank()
    {
        var ctx = new PaymentGatewayContext
        {
            SettingsJson = """{"merchantId":"abc","srtm":true}""",
        };
        var result = await new ZarinpalGatewayProvider(HttpClients).RefundAsync(
            ctx, new GatewayRefundRequest("A1", null, 10m, "IRR", null, 1, 100m));

        result.Success.Should().BeFalse();
        result.Supported.Should().BeTrue();
        result.Error.Should().Contain("whole charge");
    }

    [Fact]
    public void EveryProviderKey_IsUniqueSoTheRegistryCanResolveIt()
    {
        var providers = AllProviders();

        providers.Select(p => p.Key).Should().OnlyHaveUniqueItems();

        var registry = new PaymentGatewayProviderRegistry(providers);
        registry.Find("zarinpal").Should().BeOfType<ZarinpalGatewayProvider>("lookup is case-insensitive");
        registry.Find("NotAGateway").Should().BeNull();
        registry.Find(null).Should().BeNull();
    }

    [Fact]
    public void AGatewayWithNoCredentials_IsNeverConsideredConfigured()
    {
        var empty = new PaymentGatewayContext { Provider = "Zarinpal", SettingsJson = "{}" };

        // GetAvailableAsync filters on this, so an unconfigured gateway is never offered at checkout —
        // picking one would send the customer to a dead end mid-purchase.
        foreach (var provider in AllProviders().Where(p => p.Key != "PayIr"))
            provider.IsConfigured(empty).Should().BeFalse($"{provider.Key} has no credentials");
    }

    [Fact]
    public void MalformedSettingsJson_DoesNotThrow()
    {
        var broken = new PaymentGatewayContext { Provider = "Zarinpal", SettingsJson = "{ not json" };

        // A corrupt settings row must degrade to "not configured", not take the checkout page down.
        new ZarinpalGatewayProvider(HttpClients).IsConfigured(broken).Should().BeFalse();
    }

    // ── Content sanitisation ────────────────────────────────────────

    [Theory]
    [InlineData("<p>Safe <b>text</b></p>")]
    [InlineData("<a href=\"https://example.com\">link</a>")]
    [InlineData("<img src=\"https://example.com/a.png\" alt=\"a\" />")]
    public void Sanitizer_KeepsOrdinaryProductMarkup(string html) =>
        ContentSanitizer.Sanitize(html).Should().NotBeNullOrWhiteSpace();

    [Theory]
    [InlineData("<script>steal()</script>")]
    [InlineData("<img src=x onerror=\"steal()\">")]
    [InlineData("<a href=\"javascript:steal()\">click</a>")]
    [InlineData("<iframe src=\"https://evil.test/login\"></iframe>")]
    public void Sanitizer_RemovesAnythingExecutable(string html)
    {
        var sanitized = ContentSanitizer.Sanitize(html) ?? "";

        sanitized.Should().NotContain("steal");
        sanitized.Should().NotContain("javascript:");
        sanitized.Should().NotContain("evil.test");
    }

    [Fact]
    public void Sanitizer_KeepsAVideoEmbedFromAKnownHost()
    {
        var sanitized = ContentSanitizer.Sanitize(
            "<iframe src=\"https://www.youtube.com/embed/abc123\"></iframe>") ?? "";

        // Shops paste these constantly; dropping them would be a visible regression.
        sanitized.Should().Contain("youtube.com/embed/abc123");
    }

    [Fact]
    public void Sanitizer_PassesNullAndBlankThrough()
    {
        ContentSanitizer.Sanitize(null).Should().BeNull();
        ContentSanitizer.Sanitize("   ").Should().Be("   ");
    }

    // ── Page-size ceiling ───────────────────────────────────────────

    [Fact]
    public void GridQuery_ClampsAnOversizedPageSize()
    {
        // ?pageSize=10000000 on a public endpoint is otherwise an unauthenticated request to
        // materialise an entire table.
        new GridQuery { PageSize = 10_000_000 }.Take.Should().Be(GridQuery.MaxPageSize);
        new GridQuery { PageSize = 0 }.Take.Should().Be(10);
        new GridQuery { PageSize = 25 }.Take.Should().Be(25);

        GridQuery.ClampPageSize(10_000_000).Should().Be(GridQuery.MaxPageSize);
        GridQuery.ClampPageSize(-1, fallback: 8).Should().Be(8);
        GridQuery.ClampPageSize(12).Should().Be(12);
    }

    private static List<IPaymentGatewayProvider> AllProviders() =>
    [
        new ZarinpalGatewayProvider(HttpClients),
        new ZibalGatewayProvider(HttpClients),
        new IdPayGatewayProvider(HttpClients),
        new NextPayGatewayProvider(HttpClients),
        new PayIrGatewayProvider(HttpClients),
        new PayPingGatewayProvider(HttpClients),
        new StripeGatewayProvider(HttpClients),
        new PayPalGatewayProvider(HttpClients),
        new SamanGatewayProvider(HttpClients),
        new MellatGatewayProvider(HttpClients),
        new YapiKrediGatewayProvider(HttpClients),
        new DigiPayGatewayProvider(HttpClients),
        new SnappPayGatewayProvider(HttpClients),
        new TorobPayGatewayProvider(HttpClients),
        new GenericRedirectGatewayProvider(HttpClients),
    ];

    /// <summary>These tests never make a request; the providers only need something to construct.</summary>
    private sealed class StubHttpClientFactory : IHttpClientFactory
    {
        public HttpClient CreateClient(string name) => new();
    }
}
