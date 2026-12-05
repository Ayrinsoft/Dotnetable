using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Xml.Linq;
using Dotnetable.Application.DTOs;
using Dotnetable.Application.Payments;

namespace Dotnetable.Infrastructure.Payments;

/// <summary>
/// Saman Kish SEP. Token and verify are the current REST API
/// (<c>sep.shaparak.ir/onlinepg</c> and <c>verifyTxnRandomSessionkey</c>), which replaces the old SOAP
/// verify. A test terminal uses the same host; sandbox only caps the amount.
/// </summary>
public sealed class SamanGatewayProvider : PaymentGatewayProviderBase
{
    public SamanGatewayProvider(IHttpClientFactory f) : base(f) { }

    public override string Key => "Saman";
    public override string DisplayName => "Saman (SEP)";
    public override GatewayAmountUnit AmountUnit => GatewayAmountUnit.Rial;
    public override bool SupportsIbanShares => true;
    public override bool RefundsEntireCharge => true;

    private static SamanGatewaySettings Settings(PaymentGatewayContext ctx) => Parse<SamanGatewaySettings>(ctx);

    public override bool IsConfigured(PaymentGatewayContext ctx) =>
        !string.IsNullOrWhiteSpace(Settings(ctx).TerminalId);

    protected override async Task<GatewayInitiateResult> InitiateCoreAsync(HttpClient client,
        PaymentGatewayContext ctx, GatewayPaymentRequest request, CancellationToken ct)
    {
        var settings = Settings(ctx);
        var amount = ToGatewayAmount(request.Amount, request.CurrencyCode);
        var body = new Dictionary<string, object?>
        {
            ["action"] = "token",
            ["TerminalId"] = settings.TerminalId.Trim(),
            ["Amount"] = amount,
            ["ResNum"] = request.PaymentId.ToString(),
            ["RedirectUrl"] = request.ReturnUrl,
            ["CellNumber"] = request.PayerMobile ?? "",
        };
        var shares = GatewayMoney.Split(amount, ReadShares(ctx));
        if (shares.Count > 0)
        {
            body["SettlementIBANInfo"] = shares.Select(s => new
            {
                IBAN = s.Iban,
                Amount = s.Amount,
                PurchaseID = "0",
            }).ToList();
        }

        using var response = await client.PostAsJsonAsync("https://sep.shaparak.ir/onlinepg/onlinepg", body, ct);
        var json = await ReadJsonAsync(response, ct);
        var status = json is JsonElement e ? ReadJsonPath(e, "status") : null;
        var token = json is JsonElement t ? ReadJsonPath(t, "token") : null;
        if (status != "1" || string.IsNullOrWhiteSpace(token))
            return GatewayInitiateResult.Fail($"Saman rejected the request ({Describe(response, json)}).");

        // The callback echoes ResNum, which is the payment id stored as the authority.
        return GatewayInitiateResult.Ok(
            $"https://sep.shaparak.ir/OnlinePG/SendToken?token={Uri.EscapeDataString(token)}",
            request.PaymentId.ToString());
    }

    protected override async Task<GatewayVerifyResult> VerifyCoreAsync(HttpClient client,
        PaymentGatewayContext ctx, GatewayCallback callback, CancellationToken ct)
    {
        if (!string.Equals(callback.Value("State", "Status"), "OK", StringComparison.OrdinalIgnoreCase))
            return GatewayVerifyResult.Fail("The payment was cancelled at Saman.");

        var refNum = callback.Value("RefNum");
        if (string.IsNullOrWhiteSpace(refNum))
            return GatewayVerifyResult.Fail("Saman did not return a reference number.");

        using var response = await client.PostAsJsonAsync(
            "https://sep.shaparak.ir/verifyTxnRandomSessionkey/ipg/VerifyTransaction",
            new { RefNum = refNum, TerminalNumber = Settings(ctx).TerminalId.Trim() }, ct);
        var json = await ReadJsonAsync(response, ct);
        if (json is not JsonElement element)
            return GatewayVerifyResult.Fail($"Saman returned an unreadable verify response ({(int)response.StatusCode}).");

        var code = ReadJsonPath(element, "ResultCode");
        var success = ReadJsonPath(element, "Success");
        if (code != "0" && !string.Equals(success, "true", StringComparison.OrdinalIgnoreCase))
            return GatewayVerifyResult.Fail($"Saman did not confirm the payment (code {code ?? "?"}).");

        var raw = ReadJsonPath(element, "TransactionDetail.OrginalAmount")
            ?? ReadJsonPath(element, "TransactionDetail.AffectiveAmount");
        var paid = decimal.TryParse(raw, out var amount)
            ? FromGatewayAmount(amount, callback.CurrencyCode)
            : (decimal?)null;
        var wageRaw = ReadJsonPath(element, "TransactionDetail.Wage")
            ?? ReadJsonPath(element, "Wage");
        decimal? fee = decimal.TryParse(wageRaw, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out var wage) && wage > 0
            ? FromGatewayAmount(wage, callback.CurrencyCode)
            : null;
        return GatewayVerifyResult.Ok(refNum, paid, callback.Value("SecurePan"), fee);
    }

    public override async Task<GatewayRefundResult> RefundAsync(PaymentGatewayContext ctx,
        GatewayRefundRequest request, CancellationToken ct = default)
    {
        if (!ReadSrtm(ctx)) return GatewayRefundResult.NotSupported;
        if (FullChargeOnly(request) is { } partial) return partial;
        if (string.IsNullOrWhiteSpace(request.ReferenceNumber))
            return GatewayRefundResult.Fail("Saman needs the RefNum of the original payment to return it to the same card.");

        try
        {
            using var client = CreateClient();
            using var response = await client.PostAsJsonAsync(
                "https://sep.shaparak.ir/verifyTxnRandomSessionkey/ipg/ReverseTransaction",
                new { RefNum = request.ReferenceNumber, TerminalNumber = Settings(ctx).TerminalId.Trim() }, ct);
            var json = await ReadJsonAsync(response, ct);
            var code = json is JsonElement e ? ReadJsonPath(e, "ResultCode") : null;
            var success = json is JsonElement s ? ReadJsonPath(s, "Success") : null;
            if (code == "0" || string.Equals(success, "true", StringComparison.OrdinalIgnoreCase))
                return GatewayRefundResult.Ok(request.ReferenceNumber);
            return GatewayRefundResult.Fail($"Saman did not reverse the payment (code {code ?? "?"}).");
        }
        catch (Exception ex) when (ex is not OperationCanceledException || !ct.IsCancellationRequested)
        {
            return GatewayRefundResult.Fail($"Saman could not reverse the payment: {ex.Message}");
        }
    }
}

/// <summary>
/// Bank Mellat (Behpardakht). The live contract is still the SOAP service on bpm.shaparak.ir.
/// Verify is followed by settle, which Mellat requires before the money is final.
/// A test terminal uses the same host; sandbox only caps the amount.
/// </summary>
public sealed class MellatGatewayProvider : PaymentGatewayProviderBase
{
    private const string SoapUrl = "https://bpm.shaparak.ir/pgwchannel/services/pgw";
    private const string StartUrl = "https://bpm.shaparak.ir/pgwchannel/startpay.mellat";

    public MellatGatewayProvider(IHttpClientFactory f) : base(f) { }

    public override string Key => "Mellat";
    public override string DisplayName => "Bank Mellat";
    public override GatewayAmountUnit AmountUnit => GatewayAmountUnit.Rial;
    public override bool SupportsIbanShares => true;
    public override bool RefundsEntireCharge => true;

    private static MellatGatewaySettings Settings(PaymentGatewayContext ctx) => Parse<MellatGatewaySettings>(ctx);

    public override bool IsConfigured(PaymentGatewayContext ctx)
    {
        var s = Settings(ctx);
        return !string.IsNullOrWhiteSpace(s.TerminalId)
            && !string.IsNullOrWhiteSpace(s.UserName)
            && !string.IsNullOrWhiteSpace(s.Password);
    }

    protected override async Task<GatewayInitiateResult> InitiateCoreAsync(HttpClient client,
        PaymentGatewayContext ctx, GatewayPaymentRequest request, CancellationToken ct)
    {
        var s = Settings(ctx);
        var now = IranNow();
        var amount = ToGatewayAmount(request.Amount, request.CurrencyCode);
        var additional = MellatShares(amount, ReadShares(ctx));
        var result = await SoapAsync(client, "bpPayRequest", new Dictionary<string, string>
        {
            ["terminalId"] = s.TerminalId.Trim(),
            ["userName"] = s.UserName.Trim(),
            ["userPassword"] = s.Password,
            ["orderId"] = request.PaymentId.ToString(),
            ["amount"] = amount.ToString(),
            ["localDate"] = now.ToString("yyyyMMdd"),
            ["localTime"] = now.ToString("HHmmss"),
            ["additionalData"] = additional,
            ["callBackUrl"] = request.ReturnUrl,
            ["payerId"] = "0",
        }, ct);

        var parts = (result ?? "").Split(',');
        if (parts.Length < 2 || parts[0] != "0" || string.IsNullOrWhiteSpace(parts[1]))
            return GatewayInitiateResult.Fail($"Mellat rejected the request ({Truncate(result)}).");

        return GatewayInitiateResult.Ok(StartUrl, parts[1].Trim(), "POST",
            new Dictionary<string, string> { ["RefId"] = parts[1].Trim() });
    }

    protected override async Task<GatewayVerifyResult> VerifyCoreAsync(HttpClient client,
        PaymentGatewayContext ctx, GatewayCallback callback, CancellationToken ct)
    {
        if (callback.Value("ResCode") != "0")
            return GatewayVerifyResult.Fail("The payment was cancelled at Mellat.");

        var saleReference = callback.Value("SaleReferenceId");
        var saleOrder = callback.Value("SaleOrderId") ?? callback.Authority;
        if (string.IsNullOrWhiteSpace(saleReference) || string.IsNullOrWhiteSpace(saleOrder))
            return GatewayVerifyResult.Fail("Mellat did not return a sale reference.");

        var s = Settings(ctx);
        var fields = new Dictionary<string, string>
        {
            ["terminalId"] = s.TerminalId.Trim(),
            ["userName"] = s.UserName.Trim(),
            ["userPassword"] = s.Password,
            ["orderId"] = saleOrder,
            ["saleOrderId"] = saleOrder,
            ["saleReferenceId"] = saleReference,
        };
        var verify = await SoapAsync(client, "bpVerifyRequest", fields, ct);
        if (verify != "0")
            return GatewayVerifyResult.Fail($"Mellat did not verify the payment ({Truncate(verify)}).");

        var settle = await SoapAsync(client, "bpSettleRequest", fields, ct);
        if (settle != "0")
            return GatewayVerifyResult.Fail($"Mellat verified the payment but did not settle it ({Truncate(settle)}).");

        return GatewayVerifyResult.Ok(saleReference, null, callback.Value("CardHolderPan"));
    }

    public override async Task<GatewayRefundResult> RefundAsync(PaymentGatewayContext ctx,
        GatewayRefundRequest request, CancellationToken ct = default)
    {
        if (!ReadSrtm(ctx)) return GatewayRefundResult.NotSupported;
        if (FullChargeOnly(request) is { } partial) return partial;
        if (string.IsNullOrWhiteSpace(request.ReferenceNumber) || request.PaymentId is null)
            return GatewayRefundResult.Fail("Mellat needs the sale reference and the order id to return the payment to the same card.");

        var s = Settings(ctx);
        try
        {
            using var client = CreateClient();
            var code = await SoapAsync(client, "bpReversalRequest", new Dictionary<string, string>
            {
                ["terminalId"] = s.TerminalId.Trim(),
                ["userName"] = s.UserName.Trim(),
                ["userPassword"] = s.Password,
                ["orderId"] = (request.PaymentId ?? 0).ToString(),
                ["saleOrderId"] = (request.PaymentId ?? 0).ToString(),
                ["saleReferenceId"] = request.ReferenceNumber,
            }, ct);
            return code == "0"
                ? GatewayRefundResult.Ok(request.ReferenceNumber)
                : GatewayRefundResult.Fail($"Mellat did not reverse the payment ({Truncate(code)}).");
        }
        catch (Exception ex) when (ex is not OperationCanceledException || !ct.IsCancellationRequested)
        {
            return GatewayRefundResult.Fail($"Mellat could not reverse the payment: {ex.Message}");
        }
    }

    private static string MellatShares(long total, IReadOnlyList<GatewayIbanShare> shares)
    {
        var split = GatewayMoney.Split(total, shares);
        if (split.Count == 0) return "";
        return string.Join("", split.Select(s => $"{s.Iban},{s.Amount},0;"));
    }

    private static async Task<string?> SoapAsync(HttpClient client, string method,
        IReadOnlyDictionary<string, string> fields, CancellationToken ct)
    {
        var inner = string.Concat(fields.Select(kv => $"<{kv.Key}>{Xml(kv.Value)}</{kv.Key}>"));
        var envelope =
            $"""
            <soapenv:Envelope xmlns:soapenv="http://schemas.xmlsoap.org/soap/envelope/" xmlns:int="http://interfaces.core.sw.bps.com/">
              <soapenv:Body><int:{method}>{inner}</int:{method}></soapenv:Body>
            </soapenv:Envelope>
            """;
        using var message = new HttpRequestMessage(HttpMethod.Post, SoapUrl)
        {
            Content = new StringContent(envelope, Encoding.UTF8, "text/xml"),
        };
        message.Headers.TryAddWithoutValidation("SOAPAction", method);
        using var response = await client.SendAsync(message, ct);
        var text = await response.Content.ReadAsStringAsync(ct);
        var marker = method + "Result";
        var start = text.IndexOf(marker, StringComparison.Ordinal);
        if (start < 0) return text;
        start = text.IndexOf('>', start);
        var end = text.IndexOf('<', start + 1);
        return start < 0 || end < 0 ? text : text[(start + 1)..end].Trim();
    }

    private static string Xml(string value) => System.Security.SecurityElement.Escape(value) ?? "";

    private static DateTime IranNow()
    {
        foreach (var id in new[] { "Iran Standard Time", "Asia/Tehran" })
        {
            try
            {
                return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById(id));
            }
            catch (TimeZoneNotFoundException) { }
            catch (InvalidTimeZoneException) { }
        }
        return DateTime.UtcNow.AddHours(3.5);
    }
}

/// <summary>
/// Yapi Kredi Posnet 3D. Sandbox uses the setmpos host; production uses posnet.yapikredi.com.tr.
/// The bank still asks for the card on the first XML call, so the start request carries it and it is not stored.
/// </summary>
public sealed class YapiKrediGatewayProvider : PaymentGatewayProviderBase
{
    public YapiKrediGatewayProvider(IHttpClientFactory f) : base(f) { }

    public override string Key => "YapiKredi";
    public override string DisplayName => "Yapi Kredi";
    public override bool IsIranian => false;
    public override GatewayAmountUnit AmountUnit => GatewayAmountUnit.Minor;

    private static YapiKrediGatewaySettings Settings(PaymentGatewayContext ctx) => Parse<YapiKrediGatewaySettings>(ctx);

    public override bool IsConfigured(PaymentGatewayContext ctx)
    {
        var s = Settings(ctx);
        return !string.IsNullOrWhiteSpace(s.MerchantId)
            && !string.IsNullOrWhiteSpace(s.TerminalId)
            && !string.IsNullOrWhiteSpace(s.PosnetId)
            && !string.IsNullOrWhiteSpace(s.EncKey);
    }

    protected override async Task<GatewayInitiateResult> InitiateCoreAsync(HttpClient client,
        PaymentGatewayContext ctx, GatewayPaymentRequest request, CancellationToken ct)
    {
        if (request.Card is null || string.IsNullOrWhiteSpace(request.Card.Number))
            return GatewayInitiateResult.Fail("Yapi Kredi needs the card number, expiry and CVV on the payment request. They are not stored.");

        var currency = PosnetCurrency(request.CurrencyCode);
        if (currency is null)
            return GatewayInitiateResult.Fail($"Yapi Kredi does not take {request.CurrencyCode}. Use TRY, USD, EUR or GBP.");

        var s = Settings(ctx);
        var amount = ToGatewayAmount(request.Amount, request.CurrencyCode).ToString();
        var xid = request.PaymentId.ToString().PadLeft(20, '0');
        var xml =
            $"""
            <?xml version="1.0" encoding="ISO-8859-9"?>
            <posnetRequest>
              <mid>{Xml(s.MerchantId)}</mid><tid>{Xml(s.TerminalId)}</tid>
              <oosRequestData>
                <posnetid>{Xml(s.PosnetId)}</posnetid><XID>{xid}</XID>
                <amount>{amount}</amount><currencyCode>{currency}</currencyCode>
                <installment>00</installment><tranType>Sale</tranType>
                <cardHolderName>{Xml(request.Card.Holder ?? "")}</cardHolderName>
                <ccno>{Xml(request.Card.Number)}</ccno>
                <expDate>{Xml(request.Card.ExpireYear)}{Xml(request.Card.ExpireMonth)}</expDate>
                <cvc>{Xml(request.Card.Cvv)}</cvc>
              </oosRequestData>
            </posnetRequest>
            """;

        var document = await PostXmlAsync(client, ServiceUrl(ctx), xml, ct);
        if (document is null || Text(document, "approved") != "1")
            return GatewayInitiateResult.Fail($"Yapi Kredi rejected the request ({Text(document, "respText") ?? "no response"}).");

        return GatewayInitiateResult.Ok(BankUrl(ctx), xid, "POST", new Dictionary<string, string>
        {
            ["posnetData"] = Text(document, "data1") ?? "",
            ["posnetData2"] = Text(document, "data2") ?? "",
            ["digest"] = Text(document, "sign") ?? "",
            ["mid"] = s.MerchantId.Trim(),
            ["posnetID"] = s.PosnetId.Trim(),
            ["merchantReturnURL"] = request.ReturnUrl,
            ["lang"] = "en",
            ["openANewWindow"] = "0",
        });
    }

    protected override async Task<GatewayVerifyResult> VerifyCoreAsync(HttpClient client,
        PaymentGatewayContext ctx, GatewayCallback callback, CancellationToken ct)
    {
        var bank = callback.Value("BankPacket");
        var merchant = callback.Value("MerchantPacket");
        var sign = callback.Value("Sign");
        if (string.IsNullOrWhiteSpace(bank) || string.IsNullOrWhiteSpace(merchant) || string.IsNullOrWhiteSpace(sign))
            return GatewayVerifyResult.Fail("Yapi Kredi did not return the 3D packets.");

        var s = Settings(ctx);
        var currency = PosnetCurrency(callback.CurrencyCode) ?? "TL";
        var first = Hash($"{s.EncKey};{s.TerminalId}");
        var mac = Hash($"{callback.Value("Xid")};{callback.Value("Amount")};{currency};{callback.Value("MerchantId")};{first}");
        var resolve =
            $"""
            <?xml version="1.0" encoding="ISO-8859-9"?>
            <posnetRequest><mid>{Xml(s.MerchantId)}</mid><tid>{Xml(s.TerminalId)}</tid>
            <oosResolveMerchantData><bankData>{Xml(bank)}</bankData><merchantData>{Xml(merchant)}</merchantData><sign>{Xml(sign)}</sign><mac>{mac}</mac></oosResolveMerchantData>
            </posnetRequest>
            """;
        var resolved = await PostXmlAsync(client, ServiceUrl(ctx), resolve, ct);
        var approved = Text(resolved, "approved");
        if (resolved is null || approved is not ("1" or "2") || Text(resolved, "txStatus") != "Y")
            return GatewayVerifyResult.Fail($"Yapi Kredi did not authenticate the payment ({Text(resolved, "respText") ?? "?"}).");

        var tran =
            $"""
            <?xml version="1.0" encoding="ISO-8859-9"?>
            <posnetRequest><mid>{Xml(s.MerchantId)}</mid><tid>{Xml(s.TerminalId)}</tid>
            <oosTranData><bankData>{Xml(bank)}</bankData><wpAmount>0</wpAmount><mac>{mac}</mac></oosTranData>
            </posnetRequest>
            """;
        var done = await PostXmlAsync(client, ServiceUrl(ctx), tran, ct);
        if (Text(done, "approved") != "1")
            return GatewayVerifyResult.Fail($"Yapi Kredi did not take the payment ({Text(done, "respText") ?? "?"}).");

        return GatewayVerifyResult.Ok(Text(done, "hostlogkey"));
    }

    public override async Task<GatewayRefundResult> RefundAsync(PaymentGatewayContext ctx,
        GatewayRefundRequest request, CancellationToken ct = default)
    {
        if (!ReadSrtm(ctx)) return GatewayRefundResult.NotSupported;
        if (string.IsNullOrWhiteSpace(request.ReferenceNumber))
            return GatewayRefundResult.Fail("Yapi Kredi needs the host log key to return the payment to the same card.");

        var s = Settings(ctx);
        var currency = PosnetCurrency(request.CurrencyCode) ?? "TL";
        var amount = ToGatewayAmount(request.Amount, request.CurrencyCode).ToString();
        var xml =
            $"""
            <?xml version="1.0" encoding="ISO-8859-9"?>
            <posnetRequest><mid>{Xml(s.MerchantId)}</mid><tid>{Xml(s.TerminalId)}</tid><tranDateRequired>1</tranDateRequired>
            <return><amount>{amount}</amount><currencyCode>{currency}</currencyCode><hostLogKey>{Xml(request.ReferenceNumber)}</hostLogKey></return>
            </posnetRequest>
            """;
        try
        {
            using var client = CreateClient();
            var document = await PostXmlAsync(client, ServiceUrl(ctx), xml, ct);
            return Text(document, "approved") == "1"
                ? GatewayRefundResult.Ok(request.ReferenceNumber)
                : GatewayRefundResult.Fail($"Yapi Kredi did not return the payment ({Text(document, "respText") ?? "?"}).");
        }
        catch (Exception ex) when (ex is not OperationCanceledException || !ct.IsCancellationRequested)
        {
            return GatewayRefundResult.Fail($"Yapi Kredi could not return the payment: {ex.Message}");
        }
    }

    private static string ServiceUrl(PaymentGatewayContext ctx) => ctx.IsSandbox
        ? "https://setmpos.ykb.com/PosnetWebService/XML"
        : "https://posnet.yapikredi.com.tr/PosnetWebService/XML";

    private static string BankUrl(PaymentGatewayContext ctx) => ctx.IsSandbox
        ? "https://setmpos.ykb.com/3DSWebService/YKBPaymentService"
        : "https://posnet.yapikredi.com.tr/3DSWebService/YKBPaymentService";

    private static string? PosnetCurrency(string? code) => (code ?? "").Trim().ToUpperInvariant() switch
    {
        "TRY" or "TL" => "TL",
        "USD" => "US",
        "EUR" => "EU",
        "GBP" => "GB",
        _ => null,
    };

    private static async Task<XDocument?> PostXmlAsync(HttpClient client, string url, string xml, CancellationToken ct)
    {
        using var content = new FormUrlEncodedContent(new Dictionary<string, string> { ["xmldata"] = xml });
        using var response = await client.PostAsync(url, content, ct);
        var text = await response.Content.ReadAsStringAsync(ct);
        try { return XDocument.Parse(text); }
        catch (System.Xml.XmlException) { return null; }
    }

    private static string? Text(XDocument? document, string name) =>
        document?.Descendants().FirstOrDefault(e => e.Name.LocalName == name)?.Value;

    private static string Hash(string value) =>
        Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(value)));

    private static string Xml(string? value) => System.Security.SecurityElement.Escape(value ?? "") ?? "";
}
