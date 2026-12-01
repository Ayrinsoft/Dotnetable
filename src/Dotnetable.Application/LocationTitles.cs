namespace Dotnetable.Application;

/// <summary>
/// Country, state, and city names: the row title is Persian, and every other language
/// lives in the translation table.
/// </summary>
public static class LocationTitles
{
    public const string DefaultLanguage = "fa";

    public static string Normalize(string? code)
    {
        var c = (code ?? string.Empty).Trim().ToLowerInvariant();
        if (c.Length >= 2 && IsLetter(c[0]) && IsLetter(c[1]))
            return c[..2];
        return string.Empty;
    }

    public static string NormalizeOrDefault(string? code)
    {
        var n = Normalize(code);
        return n.Length == 2 ? n : DefaultLanguage;
    }

    /// <summary>
    /// Other-language titles only. Blank values and the Persian default are dropped.
    /// Throws when a title is longer than <paramref name="maxLength"/>.
    /// </summary>
    public static Dictionary<string, string> NormalizeMap(IReadOnlyDictionary<string, string>? titles, int maxLength)
    {
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (titles is null) return result;

        foreach (var (rawCode, rawTitle) in titles)
        {
            var code = Normalize(rawCode);
            if (code.Length != 2 || code == DefaultLanguage) continue;

            var title = (rawTitle ?? string.Empty).Trim();
            if (title.Length == 0) continue;
            if (title.Length > maxLength)
                throw new InvalidOperationException($"A translated title is longer than {maxLength} characters.");

            result[code] = title;
        }

        return result;
    }

    public static string Resolve(
        string? primaryLanguage,
        string? primaryTitle,
        IEnumerable<(string Language, string Title)> translations,
        string? requested)
    {
        var lang = Normalize(requested);
        var primaryLang = NormalizeOrDefault(primaryLanguage);
        if (lang.Length != 2 || lang == primaryLang)
            return (primaryTitle ?? string.Empty).Trim();

        var match = Find(translations, lang);
        return string.IsNullOrWhiteSpace(match) ? (primaryTitle ?? string.Empty).Trim() : match;
    }

    public static string? Find(IEnumerable<(string Language, string Title)> translations, string language)
    {
        var lang = Normalize(language);
        if (lang.Length != 2) return null;

        foreach (var (code, title) in translations)
        {
            if (Normalize(code) == lang && !string.IsNullOrWhiteSpace(title))
                return title.Trim();
        }

        return null;
    }

    public static string Describe(string? primary, IEnumerable<string?> extras)
    {
        var codes = new List<string>();
        var primaryCode = NormalizeOrDefault(primary);
        codes.Add(primaryCode);
        foreach (var extra in extras)
        {
            var code = Normalize(extra);
            if (code.Length == 2 && !codes.Contains(code, StringComparer.OrdinalIgnoreCase))
                codes.Add(code);
        }

        return string.Join(", ", codes);
    }

    /// <summary>
    /// Puts a non-Persian primary title into <paramref name="translations"/> and, when a Persian
    /// translation already exists, moves that Persian text into the primary title.
    /// </summary>
    public static void PromotePersian(ref string title, ref string languageCode, IDictionary<string, string> translations)
    {
        var lang = Normalize(languageCode);
        if (lang.Length != 2 || lang == DefaultLanguage)
        {
            languageCode = DefaultLanguage;
            translations.Remove(DefaultLanguage);
            return;
        }

        if (!translations.ContainsKey(lang) && !string.IsNullOrWhiteSpace(title))
            translations[lang] = title.Trim();

        if (translations.TryGetValue(DefaultLanguage, out var persian) && !string.IsNullOrWhiteSpace(persian))
        {
            title = persian.Trim();
            translations.Remove(DefaultLanguage);
        }
        else
        {
            title = string.Empty;
        }

        languageCode = DefaultLanguage;
    }

    private static bool IsLetter(char c) => c is >= 'a' and <= 'z';
}
