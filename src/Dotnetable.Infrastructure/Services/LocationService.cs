using Dotnetable.Application;
using Dotnetable.Application.DTOs;
using Dotnetable.Application.Interfaces;
using Dotnetable.Domain.Entities;
using Dotnetable.Infrastructure.Data;
using Dotnetable.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;

namespace Dotnetable.Infrastructure.Services;

public class LocationService : ILocationService
{
    private const int CountryTitleMax = 42;
    private const int StateTitleMax = 48;
    private const int CityTitleMax = 48;

    private readonly IDbContextFactory<AppDbContext> _contextFactory;
    private readonly IExcelExporterRegistry _excel;

    public LocationService(IDbContextFactory<AppDbContext> contextFactory, IExcelExporterRegistry excel)
    {
        _contextFactory = contextFactory;
        _excel = excel;
    }

    // ── Countries ────────────────────────────────────────────────────

    public async Task<PagedResult<Country>> GetCountriesPagedAsync(GridQuery query, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        IQueryable<Country> q = _context.Countries.AsNoTracking().Include(c => c.CountryTranslations);

        if (query.GetSearch(nameof(Country.Title)) is string title)
            q = q.Where(c => c.Title.Contains(title) || c.CountryTranslations.Any(t => t.Title.Contains(title)));
        if (query.GetSearch(nameof(Country.CountryCode)) is string code)
            q = q.Where(c => c.CountryCode.Contains(code));

        var total = await q.CountAsync(ct);
        var items = await q
            .ApplyOrderBy(query.OrderBy, nameof(Country.CountryID))
            .Skip(query.Skip).Take(query.Take)
            .ToListAsync(ct);

        return new PagedResult<Country> { Items = items, TotalCount = total };
    }

    public async Task<IEnumerable<Country>> GetAllCountriesAsync(CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        return await _context.Countries.AsNoTracking()
            .Include(c => c.CountryTranslations)
            .OrderBy(c => c.Title)
            .ToListAsync(ct);
    }

    public async Task<Country?> GetCountryByIdAsync(int id, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        return await _context.Countries.FindAsync([id], ct);
    }

    public async Task<IReadOnlyDictionary<string, string>> GetCountryTranslationsAsync(int countryId, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);
        var rows = await _context.CountryTranslations.AsNoTracking()
            .Where(t => t.CountryID == countryId)
            .Select(t => new { t.LanguageCode, t.Title })
            .ToListAsync(ct);
        return ToMap(rows.Select(t => (t.LanguageCode, t.Title)));
    }

    public Task SaveCountryTranslationsAsync(int countryId, IReadOnlyDictionary<string, string>? titles, CancellationToken ct = default) =>
        SaveTranslationsAsync(
            titles,
            CountryTitleMax,
            async context => await context.CountryTranslations.Where(t => t.CountryID == countryId).ToListAsync(ct),
            t => t.LanguageCode,
            t => t.Title,
            (t, title) => t.Title = title,
            (lang, title) => new CountryTranslation { CountryID = countryId, LanguageCode = lang, Title = title },
            removeMissing: true,
            ct);

    public async Task<bool> CountryExistsAsync(string countryCode, string title, int? excludeId = null, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        var code = (countryCode ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(code))
            return false;

        var q = _context.Countries.AsNoTracking().AsQueryable();
        if (excludeId.HasValue)
            q = q.Where(c => c.CountryID != excludeId.Value);

        // ISO country code is unique (case-insensitive). Title is accepted for API symmetry with import rows.
        _ = title;
        return await q.AnyAsync(c => c.CountryCode.ToLower() == code.ToLower(), ct);
    }

    public async Task<Country> CreateCountryAsync(Country country, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        NormalizeCountry(country);
        if (await CountryExistsAsync(country.CountryCode, country.Title, null, ct))
            throw new InvalidOperationException("A country with this code already exists.");

        _context.Countries.Add(country);
        await _context.SaveChangesAsync(ct);
        return country;
    }

    public async Task UpdateCountryAsync(Country country, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        NormalizeCountry(country);
        if (await CountryExistsAsync(country.CountryCode, country.Title, country.CountryID, ct))
            throw new InvalidOperationException("A country with this code already exists.");

        _context.Countries.Update(country);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteCountryAsync(int id, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        var entity = await _context.Countries.FindAsync([id], ct);
        if (entity is null) return;
        var translations = await _context.CountryTranslations.Where(t => t.CountryID == id).ToListAsync(ct);
        _context.CountryTranslations.RemoveRange(translations);
        _context.Countries.Remove(entity);
        await _context.SaveChangesAsync(ct);
    }

    public byte[] GetCountryImportSample() =>
        _excel.Write(
            "Countries",
            ["CountryCode", "Title", "PhonePrefix", "Title_en"],
            [new object?[] { "IR", "ایران", "98", "Iran" }]);

    public async Task<LocationImportResult> ImportCountriesAsync(Stream excel, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        var sheet = ImportSheet.Read(_excel.Read(excel), ["CountryCode", "Title", "LanguageCode", "PhonePrefix"]);
        int added = 0, updated = 0, skipped = 0;
        var errors = new List<string>();

        var countries = await _context.Countries.Include(c => c.CountryTranslations).ToListAsync(ct);
        var byCode = countries
            .GroupBy(c => c.CountryCode, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        for (int i = sheet.Start; i < sheet.Rows.Count; i++)
        {
            var row = sheet.Rows[i];
            int line = i + 1;
            if (IsEmptyRow(row)) continue;

            var code = sheet.Cell(row, "CountryCode");
            if (code.Length > 2) code = code[..2];
            var phone = sheet.Cell(row, "PhonePrefix");
            if (string.IsNullOrEmpty(phone)) phone = sheet.Cell(row, "PhonePerfix");
            if (phone.Length > 3) phone = phone[..3];

            if (string.IsNullOrWhiteSpace(code))
            {
                errors.Add($"Row {line}: CountryCode is required.");
                skipped++;
                continue;
            }

            if (!TryPrimaryTitle(sheet, row, CountryTitleMax, out var title, out var language, out var translations, out var error))
            {
                errors.Add($"Row {line}: {error}");
                skipped++;
                continue;
            }

            if (byCode.TryGetValue(code, out var existing))
            {
                if (MergeTranslations(existing.CountryTranslations, translations, t => t.LanguageCode, t => t.Title,
                        (t, value) => t.Title = value,
                        (lang, value) => new CountryTranslation { LanguageCode = lang, Title = value },
                        t => { _context.Add(t); }, t => { _context.Remove(t); }, removeMissing: false))
                    updated++;
                else
                    skipped++;
                continue;
            }

            var entity = new Country
            {
                CountryCode = code.ToUpperInvariant(),
                Title = title,
                LanguageCode = language,
                PhonePerfix = phone,
            };
            MergeTranslations(entity.CountryTranslations, translations, t => t.LanguageCode, t => t.Title,
                (t, value) => t.Title = value,
                (lang, value) => new CountryTranslation { LanguageCode = lang, Title = value },
                t => { _context.Add(t); }, t => { _context.Remove(t); }, removeMissing: false);
            _context.Countries.Add(entity);
            byCode[code] = entity;
            added++;
        }

        if (added > 0 || updated > 0)
            await _context.SaveChangesAsync(ct);

        return new LocationImportResult(added, skipped, errors, updated);
    }

    // ── States ───────────────────────────────────────────────────────

    public async Task<PagedResult<State>> GetStatesPagedAsync(int? countryId, GridQuery query, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        IQueryable<State> q = _context.States.AsNoTracking()
            .Include(s => s.Country)
            .Include(s => s.StateTranslations);

        if (countryId.HasValue)
            q = q.Where(s => s.CountryID == countryId.Value);
        if (query.GetSearch(nameof(State.Title)) is string title)
            q = q.Where(s => s.Title.Contains(title) || s.StateTranslations.Any(t => t.Title.Contains(title)));
        if (query.GetSearch(nameof(State.Active)) is string active && bool.TryParse(active, out var isActive))
            q = q.Where(s => s.Active == isActive);

        var total = await q.CountAsync(ct);
        var items = await q
            .ApplyOrderBy(query.OrderBy, nameof(State.StateID))
            .Skip(query.Skip).Take(query.Take)
            .ToListAsync(ct);

        return new PagedResult<State> { Items = items, TotalCount = total };
    }

    public async Task<IEnumerable<State>> GetStatesByCountryAsync(int countryId, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        return await _context.States.AsNoTracking()
            .Include(s => s.StateTranslations)
            .Where(s => s.CountryID == countryId && s.Active)
            .OrderBy(s => s.Title)
            .ToListAsync(ct);
    }

    public async Task<State?> GetStateByIdAsync(int id, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        return await _context.States.FindAsync([id], ct);
    }

    public async Task<IReadOnlyDictionary<string, string>> GetStateTranslationsAsync(int stateId, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);
        var rows = await _context.StateTranslations.AsNoTracking()
            .Where(t => t.StateID == stateId)
            .Select(t => new { t.LanguageCode, t.Title })
            .ToListAsync(ct);
        return ToMap(rows.Select(t => (t.LanguageCode, t.Title)));
    }

    public Task SaveStateTranslationsAsync(int stateId, IReadOnlyDictionary<string, string>? titles, CancellationToken ct = default) =>
        SaveTranslationsAsync(
            titles,
            StateTitleMax,
            async context => await context.StateTranslations.Where(t => t.StateID == stateId).ToListAsync(ct),
            t => t.LanguageCode,
            t => t.Title,
            (t, title) => t.Title = title,
            (lang, title) => new StateTranslation { StateID = stateId, LanguageCode = lang, Title = title },
            removeMissing: true,
            ct);

    public async Task<bool> StateExistsAsync(int countryId, string title, int? excludeId = null, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        var name = (title ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(name)) return false;

        var q = _context.States.AsNoTracking().Where(s => s.CountryID == countryId);
        if (excludeId.HasValue)
            q = q.Where(s => s.StateID != excludeId.Value);

        return await q.AnyAsync(s => s.Title.ToLower() == name.ToLower(), ct);
    }

    public async Task<State> CreateStateAsync(State state, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        NormalizeState(state);
        if (await StateExistsAsync(state.CountryID, state.Title, null, ct))
            throw new InvalidOperationException("A state with this title already exists in the selected country.");

        _context.States.Add(state);
        await _context.SaveChangesAsync(ct);
        return state;
    }

    public async Task UpdateStateAsync(State state, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        NormalizeState(state);
        if (await StateExistsAsync(state.CountryID, state.Title, state.StateID, ct))
            throw new InvalidOperationException("A state with this title already exists in the selected country.");

        _context.States.Update(state);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteStateAsync(int id, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        var entity = await _context.States.FindAsync([id], ct);
        if (entity is null) return;
        var translations = await _context.StateTranslations.Where(t => t.StateID == id).ToListAsync(ct);
        _context.StateTranslations.RemoveRange(translations);
        _context.States.Remove(entity);
        await _context.SaveChangesAsync(ct);
    }

    public byte[] GetStateImportSample() =>
        _excel.Write(
            "States",
            ["CountryCode", "Title", "Active", "Title_en"],
            [new object?[] { "IR", "تهران", "true", "Tehran" }]);

    public async Task<LocationImportResult> ImportStatesAsync(Stream excel, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        var sheet = ImportSheet.Read(_excel.Read(excel), ["CountryCode", "Title", "LanguageCode", "Active"]);
        int added = 0, updated = 0, skipped = 0;
        var errors = new List<string>();

        var countries = await _context.Countries.AsNoTracking().ToListAsync(ct);
        var countryByCode = countries
            .GroupBy(c => c.CountryCode, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        var states = await _context.States.Include(s => s.StateTranslations).ToListAsync(ct);

        for (int i = sheet.Start; i < sheet.Rows.Count; i++)
        {
            var row = sheet.Rows[i];
            int line = i + 1;
            if (IsEmptyRow(row)) continue;

            var countryCode = sheet.Cell(row, "CountryCode");
            if (string.IsNullOrWhiteSpace(countryCode))
            {
                errors.Add($"Row {line}: CountryCode is required.");
                skipped++;
                continue;
            }

            if (!countryByCode.TryGetValue(countryCode, out var country))
            {
                errors.Add($"Row {line}: country code '{countryCode}' not found.");
                skipped++;
                continue;
            }

            if (!TryPrimaryTitle(sheet, row, StateTitleMax, out var title, out var language, out var translations, out var error))
            {
                errors.Add($"Row {line}: {error}");
                skipped++;
                continue;
            }

            var active = ParseActive(sheet.Cell(row, "Active"));
            var existing = states.FirstOrDefault(s =>
                s.CountryID == country.CountryID
                && string.Equals(s.Title, title, StringComparison.OrdinalIgnoreCase));
            if (existing is not null)
            {
                if (MergeTranslations(existing.StateTranslations, translations, t => t.LanguageCode, t => t.Title,
                        (t, value) => t.Title = value,
                        (lang, value) => new StateTranslation { LanguageCode = lang, Title = value },
                        t => { _context.Add(t); }, t => { _context.Remove(t); }, removeMissing: false))
                    updated++;
                else
                    skipped++;
                continue;
            }

            var entity = new State
            {
                CountryID = country.CountryID,
                Title = title,
                LanguageCode = language,
                Active = active,
            };
            MergeTranslations(entity.StateTranslations, translations, t => t.LanguageCode, t => t.Title,
                (t, value) => t.Title = value,
                (lang, value) => new StateTranslation { LanguageCode = lang, Title = value },
                t => { _context.Add(t); }, t => { _context.Remove(t); }, removeMissing: false);
            _context.States.Add(entity);
            states.Add(entity);
            added++;
        }

        if (added > 0 || updated > 0)
            await _context.SaveChangesAsync(ct);

        return new LocationImportResult(added, skipped, errors, updated);
    }

    // ── Cities ───────────────────────────────────────────────────────

    public async Task<IEnumerable<City>> GetCitiesByCountryAsync(int countryId, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        return await _context.Cities.AsNoTracking()
            .Include(c => c.CityTranslations)
            .Where(c => c.CountryID == countryId && c.Active)
            .OrderBy(c => c.Title)
            .ToListAsync(ct);
    }

    public async Task<PagedResult<City>> GetCitiesPagedAsync(int? countryId, int? stateId, GridQuery query, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        IQueryable<City> q = _context.Cities.AsNoTracking()
            .Include(c => c.Country)
            .Include(c => c.State)
            .Include(c => c.CityTranslations);

        if (countryId.HasValue)
            q = q.Where(c => c.CountryID == countryId.Value);
        if (stateId.HasValue)
            q = q.Where(c => c.StateID == stateId.Value);
        if (query.GetSearch(nameof(City.Title)) is string title)
            q = q.Where(c => c.Title.Contains(title) || c.CityTranslations.Any(t => t.Title.Contains(title)));
        if (query.GetSearch(nameof(City.Active)) is string active && bool.TryParse(active, out var isActive))
            q = q.Where(c => c.Active == isActive);

        var total = await q.CountAsync(ct);
        var items = await q
            .ApplyOrderBy(query.OrderBy, nameof(City.CityID))
            .Skip(query.Skip).Take(query.Take)
            .ToListAsync(ct);

        return new PagedResult<City> { Items = items, TotalCount = total };
    }

    public async Task<City?> GetCityByIdAsync(int id, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        return await _context.Cities.FindAsync([id], ct);
    }

    public async Task<IReadOnlyDictionary<string, string>> GetCityTranslationsAsync(int cityId, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);
        var rows = await _context.CityTranslations.AsNoTracking()
            .Where(t => t.CityID == cityId)
            .Select(t => new { t.LanguageCode, t.Title })
            .ToListAsync(ct);
        return ToMap(rows.Select(t => (t.LanguageCode, t.Title)));
    }

    public Task SaveCityTranslationsAsync(int cityId, IReadOnlyDictionary<string, string>? titles, CancellationToken ct = default) =>
        SaveTranslationsAsync(
            titles,
            CityTitleMax,
            async context => await context.CityTranslations.Where(t => t.CityID == cityId).ToListAsync(ct),
            t => t.LanguageCode,
            t => t.Title,
            (t, title) => t.Title = title,
            (lang, title) => new CityTranslation { CityID = cityId, LanguageCode = lang, Title = title },
            removeMissing: true,
            ct);

    public async Task<bool> CityExistsAsync(int countryId, string title, int? excludeId = null, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        var name = (title ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(name)) return false;

        var q = _context.Cities.AsNoTracking().Where(c => c.CountryID == countryId);
        if (excludeId.HasValue)
            q = q.Where(c => c.CityID != excludeId.Value);

        // Same title is only a duplicate within the same country.
        return await q.AnyAsync(c => c.Title.ToLower() == name.ToLower(), ct);
    }

    public async Task<City> CreateCityAsync(City city, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        NormalizeCity(city);
        if (await CityExistsAsync(city.CountryID, city.Title, null, ct))
            throw new InvalidOperationException("A city with this title already exists in the selected country.");

        _context.Cities.Add(city);
        await _context.SaveChangesAsync(ct);
        return city;
    }

    public async Task UpdateCityAsync(City city, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        NormalizeCity(city);
        if (await CityExistsAsync(city.CountryID, city.Title, city.CityID, ct))
            throw new InvalidOperationException("A city with this title already exists in the selected country.");

        _context.Cities.Update(city);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteCityAsync(int id, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        var entity = await _context.Cities.FindAsync([id], ct);
        if (entity is null) return;
        var translations = await _context.CityTranslations.Where(t => t.CityID == id).ToListAsync(ct);
        _context.CityTranslations.RemoveRange(translations);
        _context.Cities.Remove(entity);
        await _context.SaveChangesAsync(ct);
    }

    public byte[] GetCityImportSample() =>
        _excel.Write(
            "Cities",
            ["CountryCode", "Title", "StateTitle", "Latitude", "Longitude", "Active", "Title_en"],
            [new object?[] { "IR", "تهران", "تهران", "35.6892", "51.3890", "true", "Tehran" }]);

    public async Task<LocationImportResult> ImportCitiesAsync(Stream excel, CancellationToken ct = default)
    {
        await using var _context = await _contextFactory.CreateDbContextAsync(ct);

        var sheet = ImportSheet.Read(
            _excel.Read(excel),
            ["CountryCode", "Title", "StateTitle", "LanguageCode", "Latitude", "Longitude", "Active"]);
        int added = 0, updated = 0, skipped = 0;
        var errors = new List<string>();

        var countries = await _context.Countries.AsNoTracking().ToListAsync(ct);
        var countryByCode = countries
            .GroupBy(c => c.CountryCode, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        var states = await _context.States.Include(s => s.StateTranslations).ToListAsync(ct);
        var cities = await _context.Cities.Include(c => c.CityTranslations).ToListAsync(ct);

        for (int i = sheet.Start; i < sheet.Rows.Count; i++)
        {
            var row = sheet.Rows[i];
            int line = i + 1;
            if (IsEmptyRow(row)) continue;

            var countryCode = sheet.Cell(row, "CountryCode");
            if (string.IsNullOrWhiteSpace(countryCode))
            {
                errors.Add($"Row {line}: CountryCode is required.");
                skipped++;
                continue;
            }

            if (!countryByCode.TryGetValue(countryCode, out var country))
            {
                errors.Add($"Row {line}: country code '{countryCode}' not found.");
                skipped++;
                continue;
            }

            if (!TryPrimaryTitle(sheet, row, CityTitleMax, out var title, out var language, out var translations, out var error))
            {
                errors.Add($"Row {line}: {error}");
                skipped++;
                continue;
            }

            int? stateId = null;
            var stateTitle = sheet.Cell(row, "StateTitle");
            if (!string.IsNullOrWhiteSpace(stateTitle))
            {
                var state = states.FirstOrDefault(s =>
                    s.CountryID == country.CountryID && StateMatches(s, stateTitle));
                if (state is null)
                {
                    errors.Add($"Row {line}: state '{stateTitle}' not found in country '{countryCode}'.");
                    skipped++;
                    continue;
                }
                stateId = state.StateID;
            }

            var latRaw = sheet.Cell(row, "Latitude");
            var lngRaw = sheet.Cell(row, "Longitude");
            double? latitude = double.TryParse(latRaw, System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out var lat) ? lat : null;
            double longitude = double.TryParse(lngRaw, System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out var lng) ? lng : 0;
            var active = ParseActive(sheet.Cell(row, "Active"));

            var existing = cities.FirstOrDefault(c =>
                c.CountryID == country.CountryID && CityMatches(c, title));
            if (existing is not null)
            {
                if (MergeTranslations(existing.CityTranslations, translations, t => t.LanguageCode, t => t.Title,
                        (t, value) => t.Title = value,
                        (lang, value) => new CityTranslation { LanguageCode = lang, Title = value },
                        t => { _context.Add(t); }, t => { _context.Remove(t); }, removeMissing: false))
                    updated++;
                else
                    skipped++;
                continue;
            }

            var entity = new City
            {
                CountryID = country.CountryID,
                StateID = stateId,
                Title = title,
                LanguageCode = language,
                Latitude = latitude,
                Longitude = longitude,
                Active = active,
            };
            MergeTranslations(entity.CityTranslations, translations, t => t.LanguageCode, t => t.Title,
                (t, value) => t.Title = value,
                (lang, value) => new CityTranslation { LanguageCode = lang, Title = value },
                t => { _context.Add(t); }, t => { _context.Remove(t); }, removeMissing: false);
            _context.Cities.Add(entity);
            cities.Add(entity);
            added++;
        }

        if (added > 0 || updated > 0)
            await _context.SaveChangesAsync(ct);

        return new LocationImportResult(added, skipped, errors, updated);
    }

    // ── Helpers ──────────────────────────────────────────────────────

    private static void NormalizeCountry(Country country)
    {
        country.CountryCode = (country.CountryCode ?? string.Empty).Trim().ToUpperInvariant();
        country.Title = (country.Title ?? string.Empty).Trim();
        country.LanguageCode = LocationTitles.NormalizeOrDefault(country.LanguageCode);
        country.PhonePerfix = (country.PhonePerfix ?? string.Empty).Trim();
    }

    private static void NormalizeState(State state)
    {
        state.Title = (state.Title ?? string.Empty).Trim();
        state.LanguageCode = LocationTitles.NormalizeOrDefault(state.LanguageCode);
    }

    private static void NormalizeCity(City city)
    {
        city.Title = (city.Title ?? string.Empty).Trim();
        city.LanguageCode = LocationTitles.NormalizeOrDefault(city.LanguageCode);
    }

    private static bool IsEmptyRow(string[] row) =>
        row.Length == 0 || row.All(string.IsNullOrWhiteSpace);

    private static bool ParseActive(string raw) =>
        string.IsNullOrWhiteSpace(raw) || !bool.TryParse(raw, out var active) || active;

    private static bool StateMatches(State state, string title) =>
        string.Equals(state.Title, title, StringComparison.OrdinalIgnoreCase)
        || state.StateTranslations.Any(t => string.Equals(t.Title, title, StringComparison.OrdinalIgnoreCase));

    private static bool CityMatches(City city, string title) =>
        string.Equals(city.Title, title, StringComparison.OrdinalIgnoreCase)
        || city.CityTranslations.Any(t => string.Equals(t.Title, title, StringComparison.OrdinalIgnoreCase));

    private static bool TryPrimaryTitle(
        ImportSheet sheet,
        string[] row,
        int maxLength,
        out string title,
        out string language,
        out Dictionary<string, string> translations,
        out string? error)
    {
        translations = sheet.TitleTranslations(row);
        var explicitFa = sheet.Cell(row, "Title_fa");
        var plain = sheet.Cell(row, "Title");
        var languageRaw = sheet.Cell(row, "LanguageCode");

        if (!string.IsNullOrWhiteSpace(explicitFa))
        {
            title = explicitFa.Trim();
            language = LocationTitles.DefaultLanguage;
        }
        else if (string.IsNullOrWhiteSpace(languageRaw) || LocationTitles.Normalize(languageRaw) == LocationTitles.DefaultLanguage)
        {
            title = plain.Trim();
            language = LocationTitles.DefaultLanguage;
        }
        else
        {
            title = plain.Trim();
            language = LocationTitles.NormalizeOrDefault(languageRaw);
        }

        translations.Remove(language);
        if (string.IsNullOrWhiteSpace(title))
        {
            error = "Title is required.";
            return false;
        }

        if (title.Length > maxLength || translations.Values.Any(t => t.Length > maxLength))
        {
            error = $"A title is longer than {maxLength} characters.";
            return false;
        }

        error = null;
        return true;
    }

    private static Dictionary<string, string> ToMap(IEnumerable<(string Language, string Title)> rows)
    {
        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var (language, title) in rows)
        {
            var code = LocationTitles.Normalize(language);
            if (code.Length == 2 && !string.IsNullOrWhiteSpace(title))
                map[code] = title.Trim();
        }

        return map;
    }

    private async Task SaveTranslationsAsync<T>(
        IReadOnlyDictionary<string, string>? titles,
        int maxLength,
        Func<AppDbContext, Task<List<T>>> load,
        Func<T, string> languageOf,
        Func<T, string> titleOf,
        Action<T, string> setTitle,
        Func<string, string, T> create,
        bool removeMissing,
        CancellationToken ct) where T : class
    {
        var desired = LocationTitles.NormalizeMap(titles, maxLength);
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        var existing = await load(context);
        MergeTranslations(existing, desired, languageOf, titleOf, setTitle, create,
            t => { context.Add(t); }, t => { context.Remove(t); }, removeMissing);
        await context.SaveChangesAsync(ct);
    }

    private static bool MergeTranslations<T>(
        ICollection<T> current,
        IReadOnlyDictionary<string, string> desired,
        Func<T, string> languageOf,
        Func<T, string> titleOf,
        Action<T, string> setTitle,
        Func<string, string, T> create,
        Action<T> add,
        Action<T> remove,
        bool removeMissing) where T : class
    {
        var changed = false;
        var incoming = new Dictionary<string, string>(desired, StringComparer.OrdinalIgnoreCase);
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var row in current.ToList())
        {
            var code = LocationTitles.Normalize(languageOf(row));
            if (code.Length != 2 || !incoming.TryGetValue(code, out var title))
            {
                if (removeMissing)
                {
                    remove(row);
                    current.Remove(row);
                    changed = true;
                }
                continue;
            }

            if (!seen.Add(code))
            {
                remove(row);
                current.Remove(row);
                changed = true;
                continue;
            }

            if (!string.Equals(titleOf(row), title, StringComparison.Ordinal))
            {
                setTitle(row, title);
                changed = true;
            }

            incoming.Remove(code);
        }

        foreach (var (code, title) in incoming)
        {
            var created = create(code, title);
            current.Add(created);
            add(created);
            changed = true;
        }

        return changed;
    }

    private sealed class ImportSheet
    {
        private ImportSheet(IReadOnlyList<string[]> rows, int start, Dictionary<string, int> map)
        {
            Rows = rows;
            Start = start;
            Map = map;
        }

        public IReadOnlyList<string[]> Rows { get; }
        public int Start { get; }
        private Dictionary<string, int> Map { get; }

        public static ImportSheet Read(IReadOnlyList<string[]> rows, string[] positionalHeaders)
        {
            var hasHeader = rows.Count > 0 && rows[0].Length > 0
                && rows[0][0].Trim().Equals("CountryCode", StringComparison.OrdinalIgnoreCase);
            var map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            if (hasHeader)
            {
                for (int i = 0; i < rows[0].Length; i++)
                {
                    var name = rows[0][i].Trim();
                    if (name.Length > 0 && !map.ContainsKey(name))
                        map[name] = i;
                }
            }
            else
            {
                for (int i = 0; i < positionalHeaders.Length; i++)
                    map[positionalHeaders[i]] = i;
            }

            return new ImportSheet(rows, hasHeader ? 1 : 0, map);
        }

        public string Cell(string[] row, string name)
        {
            if (!Map.TryGetValue(name, out var index) || index < 0 || index >= row.Length)
                return string.Empty;
            return row[index].Trim();
        }

        public Dictionary<string, string> TitleTranslations(string[] row)
        {
            var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var (name, index) in Map)
            {
                if (!name.StartsWith("Title_", StringComparison.OrdinalIgnoreCase)) continue;
                if (index < 0 || index >= row.Length) continue;
                var code = LocationTitles.Normalize(name["Title_".Length..]);
                if (code.Length != 2 || code == LocationTitles.DefaultLanguage) continue;
                var value = row[index].Trim();
                if (value.Length > 0)
                    result[code] = value;
            }

            return result;
        }
    }
}
