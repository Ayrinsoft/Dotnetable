using System.Net.Http.Json;
using System.Text.Json;
using Dotnetable.Application.DTOs;
using Dotnetable.Application.Interfaces;
using Dotnetable.Application.Payments;

namespace Dotnetable.Infrastructure.Payments;

/// <summary>
/// Shared plumbing for the HTTP-based gateways: settings parsing, amount conversion, and a single
/// place that turns a transport failure into a result instead of an exception.
///
/// <para>Exception handling here is not cosmetic. A gateway timing out during
/// <see cref="IPaymentGatewayProvider.VerifyAsync"/> must produce "not verified" and leave the order
/// unpaid, never an unhandled 500 that leaves the payment in a state nobody reconciles.</para>
/// </summary>
public abstract class PaymentGatewayProviderBase : IPaymentGatewayProvider
{
    private readonly IHttpClientFactory _httpClientFactory;

    protected PaymentGatewayProviderBase(IHttpClientFactory httpClientFactory) =>
        _httpClientFactory = httpClientFactory;

    public abstract string Key { get; }
    public abstract string DisplayName { get; }
    public virtual bool IsIranian => true;
    public virtual GatewayAmountUnit AmountUnit => GatewayAmountUnit.Rial;
    public virtual bool SupportsIbanShares => false;
    public virtual bool RefundsEntireCharge => false;

    public abstract bool IsConfigured(PaymentGatewayContext ctx);

    public async Task<GatewayInitiateResult> InitiateAsync(PaymentGatewayContext ctx,
        GatewayPaymentRequest request, CancellationToken ct = default)
    {
        if (!IsConfigured(ctx))
            return GatewayInitiateResult.Fail($"{DisplayName} is missing required settings.");

        if (request.Amount <= 0)
            return GatewayInitiateResult.Fail("The amount must be greater than zero.");

        if (ctx.IsSandbox)
        {
            var sandbox = GatewayMoney.SandboxRejection(request.Amount, request.CurrencyCode);
            if (sandbox is not null) return GatewayInitiateResult.Fail(sandbox);
        }

        var shares = ReadShares(ctx);
        var shareError = GatewayMoney.SharesError(shares);
        if (shareError is not null) return GatewayInitiateResult.Fail(shareError);
        if (shares.Any(s => !string.IsNullOrWhiteSpace(s.Iban) && s.Percent > 0) && !SupportsIbanShares)
            return GatewayInitiateResult.Fail(
                $"{DisplayName} cannot send several IBANs on one payment. Remove the IBAN shares, or use ZarinPal, Saman, or Bank Mellat.");

        try
        {
            using var client = CreateClient();
            return await InitiateCoreAsync(client, ctx, request, ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException || !ct.IsCancellationRequested)
        {
            return GatewayInitiateResult.Fail($"{DisplayName} could not start the payment: {ex.Message}");
        }
    }

    public async Task<GatewayVerifyResult> VerifyAsync(PaymentGatewayContext ctx, GatewayCallback callback,
        CancellationToken ct = default)
    {
        if (!IsConfigured(ctx))
            return GatewayVerifyResult.Fail($"{DisplayName} is missing required settings.");

        try
        {
            using var client = CreateClient();
            return await VerifyCoreAsync(client, ctx, callback, ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException || !ct.IsCancellationRequested)
        {
            // Deliberately "not paid": an unreachable gateway is not evidence of payment.
            return GatewayVerifyResult.Fail($"{DisplayName} could not be reached to verify the payment: {ex.Message}");
        }
    }

    public virtual Task<GatewayRefundResult> RefundAsync(PaymentGatewayContext ctx,
        GatewayRefundRequest request, CancellationToken ct = default) =>
        Task.FromResult(GatewayRefundResult.NotSupported);

    protected abstract Task<GatewayInitiateResult> InitiateCoreAsync(HttpClient client,
        PaymentGatewayContext ctx, GatewayPaymentRequest request, CancellationToken ct);

    protected abstract Task<GatewayVerifyResult> VerifyCoreAsync(HttpClient client,
        PaymentGatewayContext ctx, GatewayCallback callback, CancellationToken ct);

    protected HttpClient CreateClient()
    {
        var client = _httpClientFactory.CreateClient();
        // Long enough for a slow PSP, short enough that a hung gateway does not tie up the request.
        client.Timeout = TimeSpan.FromSeconds(30);
        return client;
    }

    protected static T Parse<T>(PaymentGatewayContext ctx) where T : new()
    {
        if (string.IsNullOrWhiteSpace(ctx.SettingsJson)) return new T();
        try
        {
            return JsonSerializer.Deserialize<T>(ctx.SettingsJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new T();
        }
        catch (JsonException)
        {
            return new T();
        }
    }

    /// <summary>
    /// Converts a site-currency amount into the integer unit this gateway bills in. Rounds rather
    /// than truncates so a 1,999.5 total is not silently charged as 1,999.
    /// </summary>
    protected long ToGatewayAmount(decimal amount, string? currencyCode) =>
        GatewayMoney.ToGatewayAmount(AmountUnit, amount, currencyCode);

    /// <summary>Converts a gateway-reported amount back to the site's major unit, for the mismatch check.</summary>
    protected decimal FromGatewayAmount(decimal amount, string? currencyCode) =>
        GatewayMoney.FromGatewayAmount(AmountUnit, amount, currencyCode);

    protected static List<GatewayIbanShare> ReadShares(PaymentGatewayContext ctx)
    {
        try
        {
            using var doc = JsonDocument.Parse(string.IsNullOrWhiteSpace(ctx.SettingsJson) ? "{}" : ctx.SettingsJson);
            if (!doc.RootElement.TryGetProperty("ibans", out var ibans) &&
                !doc.RootElement.TryGetProperty("Ibans", out ibans))
                return [];
            return JsonSerializer.Deserialize<List<GatewayIbanShare>>(ibans.GetRawText(),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    /// <summary>
    /// A full-reverse gateway must not be asked for part of the charge: the bank would return all of it
    /// while the shop recorded only the part.
    /// </summary>
    protected static GatewayRefundResult? FullChargeOnly(GatewayRefundRequest request)
    {
        if (request.OriginalAmount is decimal original && request.Amount != original)
            return GatewayRefundResult.Fail(
                "This gateway returns the whole charge to the same card. Refund the full payment amount, or turn SRTM off and refund the difference by bank or wallet.");
        return null;
    }

    protected static bool ReadSrtm(PaymentGatewayContext ctx)
    {
        try
        {
            using var doc = JsonDocument.Parse(string.IsNullOrWhiteSpace(ctx.SettingsJson) ? "{}" : ctx.SettingsJson);
            if (doc.RootElement.TryGetProperty("srtm", out var flag) || doc.RootElement.TryGetProperty("Srtm", out flag))
                return flag.ValueKind == JsonValueKind.True || (flag.ValueKind == JsonValueKind.String && flag.GetString() == "true");
        }
        catch (JsonException)
        {
            return false;
        }
        return false;
    }

    /// <summary>Reads a dotted path such as <c>data.authority</c> out of a JSON document.</summary>
    protected static string? ReadJsonPath(JsonElement root, string? path)
    {
        if (string.IsNullOrWhiteSpace(path)) return null;

        var current = root;
        foreach (var segment in path.Split('.', StringSplitOptions.RemoveEmptyEntries))
        {
            if (current.ValueKind == JsonValueKind.Array
                && int.TryParse(segment, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var index))
            {
                if (index < 0 || index >= current.GetArrayLength()) return null;
                current = current[index];
                continue;
            }

            if (current.ValueKind != JsonValueKind.Object || !current.TryGetProperty(segment, out var next))
                return null;
            current = next;
        }

        return current.ValueKind switch
        {
            JsonValueKind.String => current.GetString(),
            JsonValueKind.Number => current.ToString(),
            JsonValueKind.True or JsonValueKind.False => current.ToString(),
            JsonValueKind.Null or JsonValueKind.Undefined => null,
            _ => current.ToString(),
        };
    }

    protected static async Task<JsonElement?> ReadJsonAsync(HttpResponseMessage response, CancellationToken ct)
    {
        try
        {
            var document = await response.Content.ReadFromJsonAsync<JsonElement>(ct);
            return document;
        }
        catch (Exception)
        {
            // Some PSPs answer an error with HTML or plain text; the caller reports the status instead.
            return null;
        }
    }

    protected static string Describe(HttpResponseMessage response, JsonElement? json) =>
        json is JsonElement element
            ? $"{(int)response.StatusCode}: {Truncate(element.ToString())}"
            : $"{(int)response.StatusCode}";

    protected static string Truncate(string? value, int max = 300) =>
        string.IsNullOrWhiteSpace(value) ? "" : (value.Length <= max ? value.Trim() : value[..max].Trim());
}
