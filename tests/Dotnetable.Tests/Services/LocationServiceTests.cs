using Dotnetable.Application;
using Dotnetable.Domain.Entities;
using Dotnetable.Infrastructure.Data;
using Dotnetable.Infrastructure.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Dotnetable.Tests.Services;

public class LocationServiceTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly LocationService _service;

    public LocationServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        _context = new AppDbContext(options);
        _service = new LocationService(new TestDbContextFactory(options), TestExcel.Registry);
    }

    [Fact]
    public async Task CreateCountryAsync_RejectsDuplicateCountryCode()
    {
        await _service.CreateCountryAsync(new Country
        {
            CountryCode = "IR",
            Title = "Iran",
            LanguageCode = "fa",
            PhonePerfix = "98",
        });

        var act = async () => await _service.CreateCountryAsync(new Country
        {
            CountryCode = "ir",
            Title = "Islamic Republic of Iran",
            LanguageCode = "en",
            PhonePerfix = "98",
        });

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*already exists*");
    }

    [Fact]
    public async Task CreateCityAsync_AllowsSameTitleInDifferentCountries()
    {
        var ir = await _service.CreateCountryAsync(new Country
        {
            CountryCode = "IR", Title = "Iran", LanguageCode = "fa", PhonePerfix = "98",
        });
        var tr = await _service.CreateCountryAsync(new Country
        {
            CountryCode = "TR", Title = "Turkey", LanguageCode = "tr", PhonePerfix = "90",
        });

        await _service.CreateCityAsync(new City
        {
            CountryID = ir.CountryID, Title = "Springfield", LanguageCode = "en", Active = true, Longitude = 0,
        });

        var other = await _service.CreateCityAsync(new City
        {
            CountryID = tr.CountryID, Title = "Springfield", LanguageCode = "en", Active = true, Longitude = 0,
        });

        other.CityID.Should().BeGreaterThan(0);
        (await _context.Cities.CountAsync(c => c.Title == "Springfield")).Should().Be(2);
    }

    [Fact]
    public async Task CreateCityAsync_RejectsDuplicateTitleInSameCountry()
    {
        var ir = await _service.CreateCountryAsync(new Country
        {
            CountryCode = "IR", Title = "Iran", LanguageCode = "fa", PhonePerfix = "98",
        });

        await _service.CreateCityAsync(new City
        {
            CountryID = ir.CountryID, Title = "Tehran", LanguageCode = "fa", Active = true, Longitude = 0,
        });

        var act = async () => await _service.CreateCityAsync(new City
        {
            CountryID = ir.CountryID, Title = "tehran", LanguageCode = "en", Active = true, Longitude = 0,
        });

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*already exists*");
    }

    [Fact]
    public async Task CreateStateAsync_RejectsDuplicateTitleInSameCountry()
    {
        var ir = await _service.CreateCountryAsync(new Country
        {
            CountryCode = "IR", Title = "Iran", LanguageCode = "fa", PhonePerfix = "98",
        });

        await _service.CreateStateAsync(new State
        {
            CountryID = ir.CountryID, Title = "Tehran", LanguageCode = "fa", Active = true,
        });

        var act = async () => await _service.CreateStateAsync(new State
        {
            CountryID = ir.CountryID, Title = "Tehran", LanguageCode = "en", Active = true,
        });

        await act.Should().ThrowAsync<InvalidOperationException>();
    }

    [Fact]
    public async Task ImportCitiesAsync_SkipsDuplicatesAndAllowsCrossCountrySameName()
    {
        await _service.CreateCountryAsync(new Country
        {
            CountryCode = "IR", Title = "Iran", LanguageCode = "fa", PhonePerfix = "98",
        });
        await _service.CreateCountryAsync(new Country
        {
            CountryCode = "TR", Title = "Turkey", LanguageCode = "tr", PhonePerfix = "90",
        });

        string[] headers = ["CountryCode", "Title", "StateTitle", "LanguageCode", "Latitude", "Longitude", "Active"];
        object?[][] data =
        [
            ["IR", "Tehran", "", "fa", "35.6", "51.3", "true"],
            ["IR", "Tehran", "", "fa", "35.6", "51.3", "true"],
            ["TR", "Tehran", "", "tr", "41.0", "28.9", "true"],
        ];
        await using var stream = new MemoryStream(TestExcel.Registry.Write("Cities", headers, data));
        var result = await _service.ImportCitiesAsync(stream);

        result.Added.Should().Be(2);
        result.Skipped.Should().Be(1);
        (await _context.Cities.CountAsync()).Should().Be(2);
    }

    [Fact]
    public async Task ImportCountriesAsync_SkipsDuplicateCodes()
    {
        await _service.CreateCountryAsync(new Country
        {
            CountryCode = "IR", Title = "Iran", LanguageCode = "fa", PhonePerfix = "98",
        });

        string[] headers = ["CountryCode", "Title", "LanguageCode", "PhonePrefix"];
        object?[][] data =
        [
            ["IR", "Iran Again", "fa", "98"],
            ["TR", "Turkey", "tr", "90"],
        ];
        await using var stream = new MemoryStream(TestExcel.Registry.Write("Countries", headers, data));
        var result = await _service.ImportCountriesAsync(stream);

        result.Added.Should().Be(1);
        result.Skipped.Should().Be(1);
        (await _context.Countries.CountAsync()).Should().Be(2);
    }

    [Fact]
    public void GetCountryImportSample_ContainsOneDataRow()
    {
        var bytes = _service.GetCountryImportSample();
        var rows = TestExcel.Registry.Read(new MemoryStream(bytes));
        rows.Should().HaveCount(2);
        rows[0][0].Should().Be("CountryCode");
        rows[1][0].Should().Be("IR");
    }

    [Fact]
    public async Task SaveCountryTranslations_StoresEnglish_AndDropsBlank()
    {
        var country = await _service.CreateCountryAsync(new Country
        {
            CountryCode = "IR", Title = "ایران", LanguageCode = "fa", PhonePerfix = "98",
        });

        await _service.SaveCountryTranslationsAsync(country.CountryID, new Dictionary<string, string>
        {
            ["en"] = "Iran",
            ["fa"] = "نباید ذخیره شود",
            ["de"] = "  ",
        });

        var stored = await _service.GetCountryTranslationsAsync(country.CountryID);
        stored.Should().Equal(new Dictionary<string, string> { ["en"] = "Iran" });

        await _service.SaveCountryTranslationsAsync(country.CountryID, new Dictionary<string, string> { ["en"] = "" });
        (await _service.GetCountryTranslationsAsync(country.CountryID)).Should().BeEmpty();
    }

    [Fact]
    public async Task ImportCountries_SavesEnglishBesidePersian_AndUpdatesExisting()
    {
        await _service.CreateCountryAsync(new Country
        {
            CountryCode = "TR", Title = "ترکیه", LanguageCode = "fa", PhonePerfix = "90",
        });

        string[] headers = ["CountryCode", "Title", "PhonePrefix", "Title_en"];
        object?[][] data =
        [
            ["IR", "ایران", "98", "Iran"],
            ["TR", "ترکیه", "90", "Turkey"],
        ];
        await using var stream = new MemoryStream(TestExcel.Registry.Write("Countries", headers, data));
        var result = await _service.ImportCountriesAsync(stream);

        result.Added.Should().Be(1);
        result.Updated.Should().Be(1);
        result.Skipped.Should().Be(0);

        var iran = await _context.Countries.Include(c => c.CountryTranslations).SingleAsync(c => c.CountryCode == "IR");
        iran.Title.Should().Be("ایران");
        iran.LanguageCode.Should().Be("fa");
        iran.CountryTranslations.Should().ContainSingle(t => t.LanguageCode == "en" && t.Title == "Iran");

        var turkey = await _context.Countries.Include(c => c.CountryTranslations).SingleAsync(c => c.CountryCode == "TR");
        turkey.Title.Should().Be("ترکیه");
        turkey.CountryTranslations.Should().ContainSingle(t => t.Title == "Turkey");
    }

    [Fact]
    public async Task ImportCities_MatchesStateByTranslation_AndStoresEnglishTitle()
    {
        var iran = await _service.CreateCountryAsync(new Country
        {
            CountryCode = "IR", Title = "ایران", LanguageCode = "fa", PhonePerfix = "98",
        });
        var state = await _service.CreateStateAsync(new State
        {
            CountryID = iran.CountryID, Title = "تهران", LanguageCode = "fa", Active = true,
        });
        await _service.SaveStateTranslationsAsync(state.StateID, new Dictionary<string, string> { ["en"] = "Tehran" });

        string[] headers = ["CountryCode", "Title", "StateTitle", "Latitude", "Longitude", "Active", "Title_en"];
        object?[][] data = [["IR", "تهران", "Tehran", "35.6", "51.3", "true", "Tehran"]];
        await using var stream = new MemoryStream(TestExcel.Registry.Write("Cities", headers, data));
        var result = await _service.ImportCitiesAsync(stream);

        result.Added.Should().Be(1);
        var city = await _context.Cities.Include(c => c.CityTranslations).SingleAsync();
        city.StateID.Should().Be(state.StateID);
        city.Title.Should().Be("تهران");
        city.LanguageCode.Should().Be("fa");
        city.CityTranslations.Should().ContainSingle(t => t.LanguageCode == "en" && t.Title == "Tehran");
    }

    [Fact]
    public void Resolve_UsesTranslation_AndFallsBackToPersian()
    {
        var rows = new[] { ("en", "Iran") };
        LocationTitles.Resolve("fa", "ایران", rows, "en").Should().Be("Iran");
        LocationTitles.Resolve("fa", "ایران", rows, "de").Should().Be("ایران");
        LocationTitles.Resolve("fa", "ایران", rows, null).Should().Be("ایران");
    }

    public void Dispose() => _context.Dispose();
}
