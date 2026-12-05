using System.Text.Json;
using Dotnetable.Application.DTOs;
using Dotnetable.Application.Interfaces;
using Dotnetable.Application.Payments;
using Dotnetable.Domain.Entities;
using Dotnetable.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Dotnetable.Infrastructure.Payments;

public sealed class PaymentGatewayAdminService : IPaymentGatewayAdminService
{
    private static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    private readonly IDbContextFactory<AppDbContext> _contextFactory;
    private readonly IPaymentGatewayProviderRegistry _registry;

    public PaymentGatewayAdminService(IDbContextFactory<AppDbContext> contextFactory, IPaymentGatewayProviderRegistry registry)
    {
        _contextFactory = contextFactory;
        _registry = registry;
    }

    public async Task<IReadOnlyList<PaymentGatewayAdminRow>> GetForWebsiteAsync(int websiteId, CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        var rows = await context.PaymentGateways.AsNoTracking()
            .Where(g => g.WebsiteID == websiteId)
            .OrderBy(g => g.SortOrder).ThenBy(g => g.Name)
            .ToListAsync(ct);
        return rows.Select(ToRow).ToList();
    }

    public async Task<(bool Success, string? Error)> SaveAsync(PaymentGatewayAdminRow row, CancellationToken ct = default)
    {
        var provider = _registry.Find(row.Provider);
        if (provider is null) return (false, "Choose a payment gateway from the list.");
        row.Provider = provider.Key;

        var name = (row.Name ?? "").Trim();
        if (name.Length == 0) return (false, "Name is required.");
        if (name.Length > 150) return (false, "Name must be 150 characters or fewer.");

        var callback = string.IsNullOrWhiteSpace(row.CallbackUrl) ? null : row.CallbackUrl.Trim();
        if (callback is not null)
        {
            if (callback.Length > 500) return (false, "Callback URL must be 500 characters or fewer.");
            if (!callback.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
                && !callback.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
                return (false, "Callback URL must start with http:// or https://.");
        }

        row.Ibans = row.Ibans
            .Where(s => !string.IsNullOrWhiteSpace(s.Iban) && s.Percent > 0)
            .Select(s => new GatewayIbanShare { Iban = s.Iban.Trim(), Percent = s.Percent })
            .ToList();
        var shareError = GatewayMoney.SharesError(row.Ibans);
        if (shareError is not null) return (false, shareError);

        var settings = BuildSettings(row);
        if (settings.Length > 4000) return (false, "Gateway settings are too long to store.");

        var (merchant, apiKey, apiSecret) = LegacyColumns(row);

        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        PaymentGateway entity;
        if (row.PaymentGatewayID == 0)
        {
            entity = new PaymentGateway { WebsiteID = row.WebsiteID };
            context.PaymentGateways.Add(entity);
        }
        else
        {
            var existing = await context.PaymentGateways
                .FirstOrDefaultAsync(g => g.PaymentGatewayID == row.PaymentGatewayID, ct);
            if (existing is null || existing.WebsiteID != row.WebsiteID)
                return (false, "Payment gateway not found.");
            entity = existing;
        }

        entity.Name = name;
        entity.Provider = provider.Key;
        entity.IsSandbox = row.IsSandbox;
        entity.IsActive = row.IsActive;
        entity.SortOrder = row.SortOrder;
        entity.CallbackUrl = callback;
        entity.SettingsJSON = settings;
        entity.MerchantID = Clip(merchant, 200);
        entity.ApiKey = Clip(apiKey, 500);
        entity.ApiSecret = Clip(apiSecret, 500);
        await context.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> DeleteAsync(int id, CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        var entity = await context.PaymentGateways.FirstOrDefaultAsync(g => g.PaymentGatewayID == id, ct);
        if (entity is null) return (false, "Payment gateway not found.");

        var used = await context.Payments.AnyAsync(p => p.PaymentGatewayID == id, ct)
            || await context.QuizAttempts.AnyAsync(a => a.PaymentGatewayID == id, ct);
        if (used)
            return (false, "This gateway already has payments. Turn it off instead of deleting it.");

        context.PaymentGateways.Remove(entity);
        await context.SaveChangesAsync(ct);
        return (true, null);
    }

    private PaymentGatewayAdminRow ToRow(PaymentGateway entity)
    {
        var provider = _registry.Find(entity.Provider);
        var row = new PaymentGatewayAdminRow
        {
            PaymentGatewayID = entity.PaymentGatewayID,
            WebsiteID = entity.WebsiteID,
            Name = entity.Name,
            Provider = entity.Provider,
            ProviderDisplayName = provider?.DisplayName ?? entity.Provider,
            IsSandbox = entity.IsSandbox,
            IsActive = entity.IsActive,
            SortOrder = entity.SortOrder,
            CallbackUrl = entity.CallbackUrl,
            SupportsIbanShares = provider?.SupportsIbanShares ?? false,
        };
        ReadSettings(entity.SettingsJSON, row);
        if (provider is not null)
            row.IsConfigured = provider.IsConfigured(new PaymentGatewayContext
            {
                Provider = entity.Provider,
                SettingsJson = string.IsNullOrWhiteSpace(entity.SettingsJSON) ? "{}" : entity.SettingsJSON,
                MerchantId = entity.MerchantID,
                ApiKey = entity.ApiKey,
                ApiSecret = entity.ApiSecret,
                IsSandbox = entity.IsSandbox,
            });
        return row;
    }

    private static void ReadSettings(string? json, PaymentGatewayAdminRow row)
    {
        if (string.IsNullOrWhiteSpace(json)) return;
        try
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Object) return;
            row.Srtm = Flag(root, "srtm");
            row.MerchantId = Text(root, "merchantId", "merchant") ?? "";
            row.ApiKey = Text(root, "apiKey") ?? "";
            row.TerminalId = Text(root, "terminalId") ?? "";
            row.UserName = Text(root, "userName", "username") ?? "";
            row.Password = Text(root, "password") ?? "";
            row.PosnetId = Text(root, "posnetId") ?? "";
            row.EncKey = Text(root, "encKey") ?? "";
            row.ClientId = Text(root, "clientId") ?? "";
            row.ClientSecret = Text(root, "clientSecret") ?? "";
            row.Token = Text(root, "token") ?? "";
            row.SecretKey = Text(root, "secretKey") ?? "";
            row.WebhookSecret = Text(root, "webhookSecret") ?? "";
            row.InitiateUrl = Text(root, "initiateUrl") ?? "";
            row.VerifyUrl = Text(root, "verifyUrl") ?? "";
            row.RedirectUrlTemplate = Text(root, "redirectUrlTemplate") ?? "";
            row.AuthorityJsonPath = Text(root, "authorityJsonPath") ?? "";
            row.VerifySuccessContains = Text(root, "verifySuccessContains") ?? "";
            row.Ibans = ReadIbans(root);
        }
        catch (JsonException)
        {
            row.Ibans = [];
        }
    }

    private static List<GatewayIbanShare> ReadIbans(JsonElement root)
    {
        if (!root.TryGetProperty("ibans", out var ibans) && !root.TryGetProperty("Ibans", out ibans))
            return [];
        return JsonSerializer.Deserialize<List<GatewayIbanShare>>(ibans.GetRawText(),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? [];
    }

    private static string BuildSettings(PaymentGatewayAdminRow row)
    {
        var ibans = row.Ibans.Select(s => new { iban = s.Iban, percent = s.Percent }).ToList();
        object payload = row.Provider switch
        {
            "Zarinpal" => new { merchantId = row.MerchantId.Trim(), srtm = row.Srtm, ibans },
            "Zibal" => new { merchant = row.MerchantId.Trim(), srtm = row.Srtm, ibans },
            "IdPay" or "NextPay" or "PayIr" => new { apiKey = row.ApiKey.Trim(), srtm = row.Srtm, ibans },
            "PayPing" => new { token = row.Token.Trim(), srtm = row.Srtm, ibans },
            "Stripe" => new { secretKey = row.SecretKey.Trim(), webhookSecret = BlankToNull(row.WebhookSecret), srtm = row.Srtm, ibans },
            "PayPal" => new { clientId = row.ClientId.Trim(), clientSecret = row.ClientSecret.Trim(), srtm = row.Srtm, ibans },
            "Saman" => new { terminalId = row.TerminalId.Trim(), srtm = row.Srtm, ibans },
            "Mellat" => new { terminalId = row.TerminalId.Trim(), userName = row.UserName.Trim(), password = row.Password, srtm = row.Srtm, ibans },
            "YapiKredi" => new { merchantId = row.MerchantId.Trim(), terminalId = row.TerminalId.Trim(), posnetId = row.PosnetId.Trim(), encKey = row.EncKey.Trim(), srtm = row.Srtm, ibans },
            "DigiPay" or "SnappPay" or "TorobPay" => new
            {
                clientId = row.ClientId.Trim(),
                clientSecret = row.ClientSecret.Trim(),
                userName = row.UserName.Trim(),
                password = row.Password,
                srtm = row.Srtm,
                ibans,
            },
            "GenericRedirect" => new
            {
                initiateUrl = row.InitiateUrl.Trim(),
                initiateMethod = "POST",
                initiateContentType = "application/json",
                authorityJsonPath = row.AuthorityJsonPath.Trim(),
                redirectUrlTemplate = row.RedirectUrlTemplate.Trim(),
                verifyUrl = row.VerifyUrl.Trim(),
                verifyMethod = "POST",
                verifyContentType = "application/json",
                verifySuccessContains = row.VerifySuccessContains.Trim(),
                amountUnit = (int)GatewayAmountUnit.Rial,
                srtm = row.Srtm,
                ibans,
            },
            _ => new { srtm = row.Srtm, ibans },
        };
        return JsonSerializer.Serialize(payload, Json);
    }

    private static (string? Merchant, string? ApiKey, string? ApiSecret) LegacyColumns(PaymentGatewayAdminRow row) =>
        row.Provider switch
        {
            "Zarinpal" or "Zibal" => (row.MerchantId, null, null),
            "IdPay" or "NextPay" or "PayIr" => (null, row.ApiKey, null),
            "PayPing" => (null, row.Token, null),
            "Stripe" => (null, null, row.SecretKey),
            "PayPal" => (row.ClientId, null, row.ClientSecret),
            "Saman" or "Mellat" => (row.TerminalId, row.UserName, row.Password),
            "YapiKredi" => (row.MerchantId, row.TerminalId, row.EncKey),
            "DigiPay" or "SnappPay" or "TorobPay" => (row.ClientId, row.UserName, row.ClientSecret),
            _ => (null, null, null),
        };

    private static string? Clip(string? value, int max)
    {
        var text = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        return text is null ? null : (text.Length <= max ? text : text[..max]);
    }

    private static string? BlankToNull(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static bool Flag(JsonElement root, string name)
    {
        if (!Try(root, name, out var value)) return false;
        return value.ValueKind == JsonValueKind.True
            || (value.ValueKind == JsonValueKind.String && string.Equals(value.GetString(), "true", StringComparison.OrdinalIgnoreCase));
    }

    private static string? Text(JsonElement root, params string[] names)
    {
        foreach (var name in names)
        {
            if (Try(root, name, out var value) && value.ValueKind == JsonValueKind.String)
                return value.GetString();
        }
        return null;
    }

    private static bool Try(JsonElement root, string name, out JsonElement value)
    {
        foreach (var property in root.EnumerateObject())
        {
            if (string.Equals(property.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                value = property.Value;
                return true;
            }
        }
        value = default;
        return false;
    }
}