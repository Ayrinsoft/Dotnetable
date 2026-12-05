using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Dotnetable.Application.DTOs;
using Dotnetable.Application.Financial;
using Dotnetable.Application.Interfaces;
using Dotnetable.Domain.Enums;
using Dotnetable.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Dotnetable.Infrastructure.Services;

public class MoadianService : IMoadianService
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;
    private readonly IHttpClientFactory _http;

    public MoadianService(IDbContextFactory<AppDbContext> contextFactory, IHttpClientFactory http)
    {
        _contextFactory = contextFactory;
        _http = http;
    }

    public async Task<MoadianConnectionDto> GetConnectionAsync(int websiteId, CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        var site = await context.Websites.AsNoTracking()
            .Where(w => w.WebsiteID == websiteId)
            .Select(w => new { w.MoadianFiscalId, w.MoadianApiBase, w.MoadianToken })
            .FirstOrDefaultAsync(ct);
        return new MoadianConnectionDto
        {
            FiscalId = site?.MoadianFiscalId,
            ApiBase = site?.MoadianApiBase,
            HasToken = !string.IsNullOrWhiteSpace(site?.MoadianToken),
        };
    }

    public async Task SaveConnectionAsync(int websiteId, string? fiscalId, string? apiBase, string? token, CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        var site = await context.Websites.FirstOrDefaultAsync(w => w.WebsiteID == websiteId, ct);
        if (site is null) return;
        site.MoadianFiscalId = Clip(fiscalId, 22);
        site.MoadianApiBase = Clip(apiBase, 300);
        if (!string.IsNullOrWhiteSpace(token))
            site.MoadianToken = token.Trim();
        await context.SaveChangesAsync(ct);
    }

    public async Task<(string? Json, string? Error)> ExportAsync(int vatInvoiceId, CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        var invoice = await LoadAsync(context, vatInvoiceId, ct);
        if (invoice is null) return (null, "Invoice not found.");
        if (invoice.Direction != (byte)VatInvoiceDirection.Issued)
            return (null, "Only an issued invoice is sent to Moadian.");

        var fiscalId = invoice.Website.MoadianFiscalId;
        var json = BuildJson(invoice, fiscalId);
        if (invoice.MoadianStatus != MoadianStatuses.Submitted && invoice.MoadianStatus != MoadianStatuses.Accepted)
        {
            invoice.MoadianStatus = MoadianStatuses.Exported;
            invoice.MoadianSentAt = DateTime.UtcNow;
            invoice.MoadianLastError = null;
            await context.SaveChangesAsync(ct);
        }
        return (json, null);
    }

    public async Task<(bool Ok, string? Error)> SubmitAsync(int vatInvoiceId, CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        var invoice = await LoadAsync(context, vatInvoiceId, ct);
        if (invoice is null) return (false, "Invoice not found.");
        if (invoice.Direction != (byte)VatInvoiceDirection.Issued)
            return (false, "Only an issued invoice is sent to Moadian.");
        var baseUrl = invoice.Website.MoadianApiBase?.Trim().TrimEnd('/');
        var token = invoice.Website.MoadianToken;
        if (string.IsNullOrWhiteSpace(baseUrl) || string.IsNullOrWhiteSpace(token))
            return (false, "Set the Moadian address and token on this invoice before sending.");

        var json = BuildJson(invoice, invoice.Website.MoadianFiscalId);
        try
        {
            var client = _http.CreateClient();
            using var request = new HttpRequestMessage(HttpMethod.Post, baseUrl + "/invoices");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");
            using var response = await client.SendAsync(request, ct);
            var body = await response.Content.ReadAsStringAsync(ct);
            if (!response.IsSuccessStatusCode)
            {
                invoice.MoadianLastError = Clip(body, 500) ?? $"HTTP {(int)response.StatusCode}";
                await context.SaveChangesAsync(ct);
                return (false, "Moadian rejected the send. The invoice was not marked accepted.");
            }
            var reference = ReadString(body, "reference") ?? ReadString(body, "uid");
            if (string.IsNullOrWhiteSpace(reference))
            {
                invoice.MoadianLastError = "The provider response had no reference.";
                await context.SaveChangesAsync(ct);
                return (false, invoice.MoadianLastError);
            }
            invoice.MoadianStatus = MoadianStatuses.Submitted;
            invoice.MoadianReference = Clip(reference, 100);
            invoice.MoadianSentAt = DateTime.UtcNow;
            invoice.MoadianLastError = null;
            await context.SaveChangesAsync(ct);
            return (true, null);
        }
        catch (Exception ex)
        {
            invoice.MoadianLastError = Clip(ex.Message, 500);
            await context.SaveChangesAsync(ct);
            return (false, "Moadian could not be reached.");
        }
    }

    public async Task<(bool Ok, string? Error)> InquiryAsync(int vatInvoiceId, CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        var invoice = await LoadAsync(context, vatInvoiceId, ct);
        if (invoice is null) return (false, "Invoice not found.");
        if (string.IsNullOrWhiteSpace(invoice.MoadianReference))
            return (false, "Send the invoice before asking for a result.");
        var baseUrl = invoice.Website.MoadianApiBase?.Trim().TrimEnd('/');
        var token = invoice.Website.MoadianToken;
        if (string.IsNullOrWhiteSpace(baseUrl) || string.IsNullOrWhiteSpace(token))
            return (false, "Set the Moadian address and token on this invoice before asking for a result.");

        try
        {
            var client = _http.CreateClient();
            using var request = new HttpRequestMessage(HttpMethod.Get, baseUrl + "/invoices/" + Uri.EscapeDataString(invoice.MoadianReference));
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            using var response = await client.SendAsync(request, ct);
            var body = await response.Content.ReadAsStringAsync(ct);
            if (!response.IsSuccessStatusCode)
            {
                invoice.MoadianLastError = Clip(body, 500) ?? $"HTTP {(int)response.StatusCode}";
                await context.SaveChangesAsync(ct);
                return (false, "Moadian did not answer the inquiry.");
            }
            var status = (ReadString(body, "status") ?? ReadString(body, "state") ?? "").Trim();
            if (status.Contains("accept", StringComparison.OrdinalIgnoreCase))
                invoice.MoadianStatus = MoadianStatuses.Accepted;
            else if (status.Contains("reject", StringComparison.OrdinalIgnoreCase))
                invoice.MoadianStatus = MoadianStatuses.Rejected;
            else
            {
                invoice.MoadianLastError = Clip(string.IsNullOrWhiteSpace(status) ? "No status in the provider response." : status, 500);
                await context.SaveChangesAsync(ct);
                return (false, "The provider has not accepted or rejected the invoice yet.");
            }
            invoice.MoadianLastError = invoice.MoadianStatus == MoadianStatuses.Rejected ? Clip(status, 500) : null;
            await context.SaveChangesAsync(ct);
            return (true, null);
        }
        catch (Exception ex)
        {
            invoice.MoadianLastError = Clip(ex.Message, 500);
            await context.SaveChangesAsync(ct);
            return (false, "Moadian could not be reached.");
        }
    }

    private static async Task<Domain.Entities.VatInvoice?> LoadAsync(AppDbContext context, int id, CancellationToken ct) =>
        await context.VatInvoices
            .Include(v => v.Lines)
            .Include(v => v.Website)
            .FirstOrDefaultAsync(v => v.VatInvoiceID == id, ct);

    private static string BuildJson(Domain.Entities.VatInvoice invoice, string? fiscalId)
    {
        var body = invoice.Lines.OrderBy(l => l.VatInvoiceLineID).Select(l =>
        {
            var qty = l.Quantity <= 0 ? 1 : l.Quantity;
            var prdis = l.UnitPrice * qty;
            var vra = l.NetAmount > 0 ? Math.Round(l.TaxAmount / l.NetAmount * 100m, 2, MidpointRounding.AwayFromZero) : 0;
            return new Dictionary<string, object?>
            {
                ["sstid"] = "",
                ["sstt"] = l.Description,
                ["am"] = qty,
                ["fee"] = l.UnitPrice,
                ["prdis"] = prdis,
                ["dis"] = l.DiscountAmount,
                ["adis"] = l.NetAmount,
                ["vra"] = vra,
                ["vam"] = l.TaxAmount,
                ["tsstam"] = l.PayableAmount,
            };
        }).ToList();

        var digits = new string((invoice.InvoiceNumber ?? "").Where(char.IsDigit).ToArray());
        if (digits.Length > 10) digits = digits[^10..];
        var header = new Dictionary<string, object?>
        {
            ["taxid"] = fiscalId ?? "",
            ["indatim"] = new DateTimeOffset(DateTime.SpecifyKind(invoice.InvoiceDate, DateTimeKind.Utc)).ToUnixTimeMilliseconds(),
            ["inty"] = 1,
            ["inno"] = digits,
            ["inp"] = 1,
            ["ins"] = 1,
            ["tins"] = invoice.OurEconomicCode ?? invoice.OurNationalId ?? "",
            ["tob"] = string.IsNullOrWhiteSpace(invoice.OtherEconomicCode) ? 2 : 1,
            ["bid"] = invoice.OtherNationalId ?? "",
            ["tinb"] = invoice.OtherEconomicCode ?? "",
            ["tprdis"] = body.Sum(b => b["prdis"] is decimal d ? d : 0),
            ["tdis"] = invoice.DiscountTotal,
            ["tadis"] = invoice.NetTotal,
            ["tvam"] = invoice.TaxTotal,
            ["tbill"] = invoice.PayableTotal,
        };
        return JsonSerializer.Serialize(new { header, body });
    }

    private static string? ReadString(string json, string name)
    {
        try
        {
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String)
                return value.GetString();
        }
        catch (JsonException)
        {
            return null;
        }
        return null;
    }

    private static string? Clip(string? value, int max)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        var trimmed = value.Trim();
        return trimmed.Length <= max ? trimmed : trimmed[..max];
    }
}
