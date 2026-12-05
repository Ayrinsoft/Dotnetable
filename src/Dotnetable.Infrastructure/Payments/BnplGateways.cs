using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Dotnetable.Application.DTOs;

namespace Dotnetable.Infrastructure.Payments;

/// <summary>
/// DigiPay UPG credit purchase (type 11), the BNPL product on api.mydigipay.com.
/// Sandbox uses the UAT host. Amounts are Rial.
/// </summary>
public sealed class DigiPayGatewayProvider : PaymentGatewayProviderBase
{
    public DigiPayGatewayProvider(IHttpClientFactory f) : base(f) { }

    public override string Key => "DigiPay";
    public override string DisplayName => "DigiPay";
    public override GatewayAmountUnit AmountUnit => GatewayAmountUnit.Rial;

    private static DigiPayGatewaySettings Settings(PaymentGatewayContext ctx) => Parse<DigiPayGatewaySettings>(ctx);

    public override bool IsConfigured(PaymentGatewayContext ctx)
    {
        var s = Settings(ctx);
        return !string.IsNullOrWhiteSpace(s.ClientId) && !string.IsNullOrWhiteSpace(s.ClientSecret)
            && !string.IsNullOrWhiteSpace(s.UserName) && !string.IsNullOrWhiteSpace(s.Password);
    }

    private static string Base(PaymentGatewayContext ctx) => ctx.IsSandbox
        ? "https://uat.mydigipay.com/digipay/api"
        : "https://api.mydigipay.com/digipay/api";

    protected override async Task<GatewayInitiateResult> InitiateCoreAsync(HttpClient client,
        PaymentGatewayContext ctx, GatewayPaymentRequest request, CancellationToken ct)
    {
        var token = await TokenAsync(client, ctx, ct);
        if (token is null) return GatewayInitiateResult.Fail("DigiPay refused the merchant login.");

        using var message = new HttpRequestMessage(HttpMethod.Post, $"{Base(ctx)}/tickets/business?type=11")
        {
            Content = JsonContent.Create(new
            {
                amount = ToGatewayAmount(request.Amount, request.CurrencyCode),
                cellNumber = request.PayerMobile ?? "",
                providerId = request.PaymentId.ToString(),
                callbackUrl = request.ReturnUrl,
            }),
        };
        message.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var response = await client.SendAsync(message, ct);
        var json = await ReadJsonAsync(response, ct);
        var redirect = json is JsonElement e
            ? ReadJsonPath(e, "redirectUrl") ?? ReadJsonPath(e, "data.redirectUrl")
            : null;
        if (string.IsNullOrWhiteSpace(redirect))
            return GatewayInitiateResult.Fail($"DigiPay rejected the ticket ({Describe(response, json)}).");

        return GatewayInitiateResult.Ok(redirect, request.PaymentId.ToString());
    }

    protected override async Task<GatewayVerifyResult> VerifyCoreAsync(HttpClient client,
        PaymentGatewayContext ctx, GatewayCallback callback, CancellationToken ct)
    {
        var tracking = callback.Value("trackingCode", "tracking_code");
        var providerId = callback.Value("providerId") ?? callback.Authority;
        if (string.IsNullOrWhiteSpace(tracking) || string.IsNullOrWhiteSpace(providerId))
            return GatewayVerifyResult.Fail("DigiPay did not return a tracking code.");

        var token = await TokenAsync(client, ctx, ct);
        if (token is null) return GatewayVerifyResult.Fail("DigiPay refused the merchant login.");

        using var message = new HttpRequestMessage(HttpMethod.Post, $"{Base(ctx)}/purchases/verify?type=11")
        {
            Content = JsonContent.Create(new { trackingCode = tracking, providerId }),
        };
        message.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var response = await client.SendAsync(message, ct);
        var json = await ReadJsonAsync(response, ct);
        var status = json is JsonElement e ? ReadJsonPath(e, "result.status") : null;
        if (status != "0")
            return GatewayVerifyResult.Fail($"DigiPay did not confirm the payment (status {status ?? "?"}).");

        decimal? fee = null;
        if (json is JsonElement feeElement)
        {
            var feeRaw = ReadJsonPath(feeElement, "fee") ?? ReadJsonPath(feeElement, "data.fee");
            if (decimal.TryParse(feeRaw, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out var digiFee) && digiFee > 0)
                fee = FromGatewayAmount(digiFee, callback.CurrencyCode);
        }
        return GatewayVerifyResult.Ok(
            json is JsonElement r ? ReadJsonPath(r, "rrn") ?? tracking : tracking,
            null,
            json is JsonElement c ? ReadJsonPath(c, "maskedPan") : null,
            fee);
    }

    public override async Task<GatewayRefundResult> RefundAsync(PaymentGatewayContext ctx,
        GatewayRefundRequest request, CancellationToken ct = default)
    {
        if (!ReadSrtm(ctx)) return GatewayRefundResult.NotSupported;
        if (request.PaymentId is null)
            return GatewayRefundResult.Fail("DigiPay needs the original payment id to return it to the same card.");

        try
        {
            using var client = CreateClient();
            var token = await TokenAsync(client, ctx, ct);
            if (token is null) return GatewayRefundResult.Fail("DigiPay refused the merchant login.");
            using var message = new HttpRequestMessage(HttpMethod.Post, $"{Base(ctx)}/purchases/refund?type=11")
            {
                Content = JsonContent.Create(new
                {
                    providerId = request.PaymentId.ToString(),
                    amount = ToGatewayAmount(request.Amount, request.CurrencyCode),
                    trackingCode = request.ReferenceNumber,
                }),
            };
            message.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            using var response = await client.SendAsync(message, ct);
            var json = await ReadJsonAsync(response, ct);
            var status = json is JsonElement e ? ReadJsonPath(e, "result.status") : null;
            return status == "0"
                ? GatewayRefundResult.Ok(request.ReferenceNumber)
                : GatewayRefundResult.Fail($"DigiPay did not return the payment (status {status ?? "?"}).");
        }
        catch (Exception ex) when (ex is not OperationCanceledException || !ct.IsCancellationRequested)
        {
            return GatewayRefundResult.Fail($"DigiPay could not return the payment: {ex.Message}");
        }
    }

    private static async Task<string?> TokenAsync(HttpClient client, PaymentGatewayContext ctx, CancellationToken ct)
    {
        var s = Settings(ctx);
        using var message = new HttpRequestMessage(HttpMethod.Post, $"{Base(ctx)}/oauth/token")
        {
            Content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "password",
                ["username"] = s.UserName,
                ["password"] = s.Password,
            }),
        };
        var basic = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{s.ClientId}:{s.ClientSecret}"));
        message.Headers.Authorization = new AuthenticationHeaderValue("Basic", basic);
        using var response = await client.SendAsync(message, ct);
        var json = await ReadJsonAsync(response, ct);
        return json is JsonElement e ? ReadJsonPath(e, "access_token") : null;
    }
}

/// <summary>
/// Snapp Pay installments. OAuth password grant, payment token, then verify and settle.
/// Amounts are Rial. Sandbox uses the public staging gateway.
/// </summary>
public sealed class SnappPayGatewayProvider : InstallmentGatewayProvider
{
    public SnappPayGatewayProvider(IHttpClientFactory f) : base(f) { }

    public override string Key => "SnappPay";
    public override string DisplayName => "Snapp Pay";

    protected override string ProductionBase => "https://api.snapppay.ir";
    protected override string SandboxBase => "https://fms-gateway-staging.apps.public.okd4.teh-1.snappcloud.io";
    protected override InstallmentCredentials Credentials(PaymentGatewayContext ctx)
    {
        var s = Parse<SnappPayGatewaySettings>(ctx);
        return new(s.ClientId, s.ClientSecret, s.UserName, s.Password);
    }
}

/// <summary>
/// Torob Pay CPG. OAuth is a JSON username/password body with Basic auth, as in the May 2025 CPG
/// note. The payment, verify, settle and cancel paths follow the same online-merchant shape as
/// Snapp Pay on cpg.torobpay.com. No separate public sandbox host is published. Amounts are Rial.
/// </summary>
public sealed class TorobPayGatewayProvider : InstallmentGatewayProvider
{
    public TorobPayGatewayProvider(IHttpClientFactory f) : base(f) { }

    public override string Key => "TorobPay";
    public override string DisplayName => "Torob Pay";
    protected override bool TokenUsesJsonBody => true;

    protected override string ProductionBase => "https://cpg.torobpay.com";
    protected override string SandboxBase => "https://cpg.torobpay.com";
    protected override InstallmentCredentials Credentials(PaymentGatewayContext ctx)
    {
        var s = Parse<TorobPayGatewaySettings>(ctx);
        return new(s.ClientId, s.ClientSecret, s.UserName, s.Password);
    }
}

/// <summary>Shared by the Iranian installment gateways that speak the online-merchant token API.</summary>
public abstract class InstallmentGatewayProvider : PaymentGatewayProviderBase
{
    protected InstallmentGatewayProvider(IHttpClientFactory f) : base(f) { }

    public override GatewayAmountUnit AmountUnit => GatewayAmountUnit.Rial;
    protected abstract string ProductionBase { get; }
    protected abstract string SandboxBase { get; }
    protected abstract InstallmentCredentials Credentials(PaymentGatewayContext ctx);

    /// <summary>Torob's published OAuth body is JSON. Snapp Pay's is form fields.</summary>
    protected virtual bool TokenUsesJsonBody => false;

    protected readonly record struct InstallmentCredentials(string ClientId, string ClientSecret, string UserName, string Password);

    public override bool IsConfigured(PaymentGatewayContext ctx)
    {
        var c = Credentials(ctx);
        return !string.IsNullOrWhiteSpace(c.ClientId) && !string.IsNullOrWhiteSpace(c.ClientSecret)
            && !string.IsNullOrWhiteSpace(c.UserName) && !string.IsNullOrWhiteSpace(c.Password);
    }

    private string Base(PaymentGatewayContext ctx) => ctx.IsSandbox ? SandboxBase : ProductionBase;

    protected override async Task<GatewayInitiateResult> InitiateCoreAsync(HttpClient client,
        PaymentGatewayContext ctx, GatewayPaymentRequest request, CancellationToken ct)
    {
        var token = await TokenAsync(client, ctx, ct);
        if (token is null) return GatewayInitiateResult.Fail($"{DisplayName} refused the merchant login.");

        var amount = ToGatewayAmount(request.Amount, request.CurrencyCode);
        using var message = new HttpRequestMessage(HttpMethod.Post, $"{Base(ctx)}/api/online/payment/v1/token")
        {
            Content = JsonContent.Create(new
            {
                amount,
                discountAmount = 0,
                externalSourceAmount = 0,
                mobile = request.PayerMobile ?? "",
                returnURL = request.ReturnUrl,
                transactionId = request.PaymentId.ToString(),
                cartList = new[]
                {
                    new
                    {
                        cartId = request.PaymentId,
                        totalAmount = amount,
                        cartItems = new[]
                        {
                            new
                            {
                                id = 1,
                                name = request.Description ?? $"Order {request.OrderNumber}",
                                count = 1,
                                amount,
                                category = "general",
                            },
                        },
                    },
                },
            }),
        };
        message.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var response = await client.SendAsync(message, ct);
        var json = await ReadJsonAsync(response, ct);
        var page = json is JsonElement e ? ReadJsonPath(e, "response.paymentPageUrl") : null;
        var paymentToken = json is JsonElement t ? ReadJsonPath(t, "response.paymentToken") : null;
        var ok = json is JsonElement s && string.Equals(ReadJsonPath(s, "successful"), "true", StringComparison.OrdinalIgnoreCase);
        if (!ok || string.IsNullOrWhiteSpace(page) || string.IsNullOrWhiteSpace(paymentToken))
            return GatewayInitiateResult.Fail($"{DisplayName} rejected the payment ({Describe(response, json)}).");

        return GatewayInitiateResult.Ok(page, paymentToken);
    }

    protected override async Task<GatewayVerifyResult> VerifyCoreAsync(HttpClient client,
        PaymentGatewayContext ctx, GatewayCallback callback, CancellationToken ct)
    {
        var paymentToken = callback.Value("paymentToken") ?? callback.Authority;
        if (string.IsNullOrWhiteSpace(paymentToken))
            return GatewayVerifyResult.Fail($"{DisplayName} did not return a payment token.");
        if (string.Equals(callback.Value("state", "status"), "FAILED", StringComparison.OrdinalIgnoreCase))
            return GatewayVerifyResult.Fail($"The payment was cancelled at {DisplayName}.");

        var token = await TokenAsync(client, ctx, ct);
        if (token is null) return GatewayVerifyResult.Fail($"{DisplayName} refused the merchant login.");

        if (!await PostOkAsync(client, ctx, token, "/api/online/payment/v1/verify", new { paymentToken }, ct))
            return GatewayVerifyResult.Fail($"{DisplayName} did not verify the payment.");
        if (!await PostOkAsync(client, ctx, token, "/api/online/payment/v1/settle", new { paymentToken }, ct))
            return GatewayVerifyResult.Fail($"{DisplayName} verified the payment but did not settle it.");

        return GatewayVerifyResult.Ok(callback.Value("transactionId") ?? paymentToken);
    }

    public override async Task<GatewayRefundResult> RefundAsync(PaymentGatewayContext ctx,
        GatewayRefundRequest request, CancellationToken ct = default)
    {
        if (!ReadSrtm(ctx)) return GatewayRefundResult.NotSupported;
        if (string.IsNullOrWhiteSpace(request.Authority))
            return GatewayRefundResult.Fail($"{DisplayName} needs the payment token to return the charge to the same card.");

        try
        {
            using var client = CreateClient();
            var token = await TokenAsync(client, ctx, ct);
            if (token is null) return GatewayRefundResult.Fail($"{DisplayName} refused the merchant login.");
            var body = new
            {
                paymentToken = request.Authority,
                amount = ToGatewayAmount(request.Amount, request.CurrencyCode),
            };
            var ok = await PostOkAsync(client, ctx, token, "/api/online/payment/v1/cancel", body, ct);
            return ok
                ? GatewayRefundResult.Ok(request.Authority)
                : GatewayRefundResult.Fail($"{DisplayName} did not return the payment to the card.");
        }
        catch (Exception ex) when (ex is not OperationCanceledException || !ct.IsCancellationRequested)
        {
            return GatewayRefundResult.Fail($"{DisplayName} could not return the payment: {ex.Message}");
        }
    }

    private async Task<string?> TokenAsync(HttpClient client, PaymentGatewayContext ctx, CancellationToken ct)
    {
        var c = Credentials(ctx);
        using var message = new HttpRequestMessage(HttpMethod.Post, $"{Base(ctx)}/api/online/v1/oauth/token")
        {
            Content = TokenUsesJsonBody
                ? JsonContent.Create(new { username = c.UserName, password = c.Password })
                : new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["grant_type"] = "password",
                    ["scope"] = "online-merchant",
                    ["username"] = c.UserName,
                    ["password"] = c.Password,
                }),
        };
        var basic = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{c.ClientId}:{c.ClientSecret}"));
        message.Headers.Authorization = new AuthenticationHeaderValue("Basic", basic);
        using var response = await client.SendAsync(message, ct);
        var json = await ReadJsonAsync(response, ct);
        return json is JsonElement e ? ReadJsonPath(e, "access_token") : null;
    }

    private async Task<bool> PostOkAsync(HttpClient client, PaymentGatewayContext ctx, string token,
        string path, object body, CancellationToken ct)
    {
        using var message = new HttpRequestMessage(HttpMethod.Post, $"{Base(ctx)}{path}")
        {
            Content = JsonContent.Create(body),
        };
        message.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var response = await client.SendAsync(message, ct);
        var json = await ReadJsonAsync(response, ct);
        return json is JsonElement e
            && string.Equals(ReadJsonPath(e, "successful"), "true", StringComparison.OrdinalIgnoreCase);
    }
}
