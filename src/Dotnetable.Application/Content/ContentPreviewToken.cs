using System.Security.Cryptography;
using System.Text;

namespace Dotnetable.Application.Content;

/// <summary>
/// Short-lived signed link so an editor can open a draft on the public theme.
/// The token is an HMAC of kind, website, id, and expiry. It is not a login.
/// </summary>
public static class ContentPreviewToken
{
    public const string Post = "post";
    public const string Page = "page";

    public static string Issue(string signingKey, string kind, int websiteId, int id, DateTime expiresUtc)
    {
        var payload = string.Join('|', kind, websiteId.ToString(), id.ToString(), expiresUtc.Ticks.ToString());
        var body = Base64Url(Encoding.UTF8.GetBytes(payload));
        var sig = Base64Url(Sign(signingKey, payload));
        return body + "." + sig;
    }

    public static bool TryRead(string? signingKey, string? token, out string kind, out int websiteId, out int id)
    {
        kind = "";
        websiteId = 0;
        id = 0;
        if (string.IsNullOrWhiteSpace(signingKey) || string.IsNullOrWhiteSpace(token))
            return false;

        var parts = token.Split('.');
        if (parts.Length != 2)
            return false;

        byte[] payloadBytes;
        byte[] sig;
        try
        {
            payloadBytes = FromBase64Url(parts[0]);
            sig = FromBase64Url(parts[1]);
        }
        catch (FormatException)
        {
            return false;
        }

        var payload = Encoding.UTF8.GetString(payloadBytes);
        var expected = Sign(signingKey, payload);
        if (expected.Length != sig.Length || !CryptographicOperations.FixedTimeEquals(expected, sig))
            return false;

        var fields = payload.Split('|');
        if (fields.Length != 4)
            return false;
        if (fields[0] is not (Post or Page))
            return false;
        if (!int.TryParse(fields[1], out websiteId) || websiteId <= 0)
            return false;
        if (!int.TryParse(fields[2], out id) || id <= 0)
            return false;
        if (!long.TryParse(fields[3], out var ticks))
            return false;

        var expires = new DateTime(ticks, DateTimeKind.Utc);
        if (expires < DateTime.UtcNow)
            return false;

        kind = fields[0];
        return true;
    }

    /// <summary>Public origin plus the preview query. Null when the site has no address or the key is missing.</summary>
    public static string? TryBuildUrl(string? websiteAddress, string? signingKey, string kind, int websiteId, int id, string publicPath)
    {
        if (string.IsNullOrWhiteSpace(signingKey) || id <= 0 || string.IsNullOrWhiteSpace(publicPath))
            return null;
        if (!TryOrigin(websiteAddress, out var origin))
            return null;

        var token = Issue(signingKey, kind, websiteId, id, DateTime.UtcNow.AddHours(2));
        var path = publicPath.StartsWith('/') ? publicPath : "/" + publicPath;
        return origin + path + "?preview=" + Uri.EscapeDataString(token);
    }

    public static bool TryOrigin(string? websiteAddress, out string origin)
    {
        origin = "";
        var text = websiteAddress?.Trim();
        if (string.IsNullOrEmpty(text))
            return false;
        if (!text.Contains("://", StringComparison.Ordinal))
            text = "https://" + text;
        if (!Uri.TryCreate(text, UriKind.Absolute, out var uri))
            return false;
        if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
            return false;
        origin = uri.GetLeftPart(UriPartial.Authority).TrimEnd('/');
        return origin.Length > 0;
    }

    private static byte[] Sign(string signingKey, string payload)
    {
        var key = Encoding.UTF8.GetBytes(signingKey);
        var data = Encoding.UTF8.GetBytes(payload);
        return HMACSHA256.HashData(key, data);
    }

    private static string Base64Url(byte[] bytes) =>
        Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');

    private static byte[] FromBase64Url(string text)
    {
        var padded = text.Replace('-', '+').Replace('_', '/');
        switch (padded.Length % 4)
        {
            case 2: padded += "=="; break;
            case 3: padded += "="; break;
        }
        return Convert.FromBase64String(padded);
    }
}
