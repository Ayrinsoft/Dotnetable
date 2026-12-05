using Dotnetable.Application.Content;
using Dotnetable.Domain.Entities;
using Dotnetable.Domain.Enums;
using Dotnetable.Infrastructure.Data;
using Dotnetable.Infrastructure.Services;
using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Dotnetable.Tests.Services;

public class StorefrontContentTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly DbContextOptions<AppDbContext> _options;
    private readonly PostService _posts;

    public StorefrontContentTests()
    {
        _connection = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = ":memory:",
            Mode = SqliteOpenMode.Memory,
            ForeignKeys = true,
        }.ToString());
        _connection.Open();
        _options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options;
        using (var created = new AppDbContext(_options))
            created.Database.EnsureCreated();
        _posts = new PostService(new TestDbContextFactory(_options));
    }

    [Fact]
    public void MenuUrl_UsesThePublicSlug_AndKeepsAnExplicitUrl()
    {
        MenuUrls.Resolve(new MenuLinkTarget((byte)MenuItemType.Page, null, "about-us", null, null, null, null, null, null, null, null))
            .Should().Be("/page/about-us");
        MenuUrls.Resolve(new MenuLinkTarget((byte)MenuItemType.Post, null, null, "cafe", null, null, null, null, null, null, null))
            .Should().Be("/Blog/Post/cafe");
        MenuUrls.Resolve(new MenuLinkTarget((byte)MenuItemType.Category, null, null, null, "news", null, null, null, null, null, null))
            .Should().Be("/Blog/Category/news");
        MenuUrls.Resolve(new MenuLinkTarget((byte)MenuItemType.Product, null, null, null, null, "mug", null, null, null, null, null))
            .Should().Be("/Shop/Product/mug");
        MenuUrls.Resolve(new MenuLinkTarget((byte)MenuItemType.ProductCategory, null, null, null, null, null, "cups", null, null, null, null))
            .Should().Be("/Shop/Category/cups");
        MenuUrls.Resolve(new MenuLinkTarget((byte)MenuItemType.Brand, null, null, null, null, null, null, "acme", null, null, null))
            .Should().Be("/Shop/Brand/acme");
        MenuUrls.Resolve(new MenuLinkTarget((byte)MenuItemType.Vendor, null, null, null, null, null, null, null, "north", null, null))
            .Should().Be("/Shop/Vendor/north");
        MenuUrls.Resolve(new MenuLinkTarget((byte)MenuItemType.Quiz, null, null, null, null, null, null, null, null, 4, null))
            .Should().Be("/quiz/4");
        MenuUrls.Resolve(new MenuLinkTarget((byte)MenuItemType.Page, "/custom", "about-us", null, null, null, null, null, null, null, null))
            .Should().Be("/custom");
        MenuUrls.Resolve(new MenuLinkTarget((byte)MenuItemType.Brand, null, null, null, null, null, null, null, null, null, null))
            .Should().Be("#");
    }

    [Fact]
    public void MenuUrl_PrefersTheLanguageSlug()
    {
        MenuUrls.PickSlug("about", new (string, string?)[] { ("fa", "darbare"), ("en", "about-en") }, "fa")
            .Should().Be("darbare");
        MenuUrls.PickSlug("about", new (string, string?)[] { ("fa", " ") }, "fa")
            .Should().Be("about");
    }

    [Fact]
    public void PreviewToken_RoundTrips_AndRejectsExpiry()
    {
        var token = ContentPreviewToken.Issue("signing-key", ContentPreviewToken.Post, 11, 42, DateTime.UtcNow.AddMinutes(5));
        ContentPreviewToken.TryRead("signing-key", token, out var kind, out var websiteId, out var id).Should().BeTrue();
        kind.Should().Be(ContentPreviewToken.Post);
        websiteId.Should().Be(11);
        id.Should().Be(42);

        var expired = ContentPreviewToken.Issue("signing-key", ContentPreviewToken.Page, 11, 7, DateTime.UtcNow.AddMinutes(-1));
        ContentPreviewToken.TryRead("signing-key", expired, out _, out _, out _).Should().BeFalse();
        ContentPreviewToken.TryRead("other-key", token, out _, out _, out _).Should().BeFalse();
    }

    [Fact]
    public async Task PublishDue_FlipsADueSchedule_AndLeavesAFutureOne()
    {
        int dueId;
        int futureId;
        using (var seed = new AppDbContext(_options))
        {
            seed.Currencies.Add(new Currency { CurrencyCode = "USD", Name = "US Dollar", Symbol = "$", DecimalDigits = 2, IsActive = true });
            seed.Websites.Add(new Website
            {
                TradeName = "Site", BrandName = "Site", WebsiteAddress = "https://site.test",
                AuthCode = Guid.NewGuid(), Active = true, Manager = "Mgr", Mobile = "1",
                Email = "mgr@site.test", RegisterDate = DateOnly.FromDateTime(DateTime.UtcNow),
                DefaultLanguageCode = "en", DefaultCurrencyCode = "USD",
            });
            await seed.SaveChangesAsync();
            var websiteId = seed.Websites.Single().WebsiteID;
            seed.PostTypes.Add(new PostType { WebsiteID = websiteId, Name = "News", Slug = "news", CommentsEnabled = true });
            await seed.SaveChangesAsync();
            var typeId = seed.PostTypes.Single().PostTypeID;
            seed.Posts.Add(new Post
            {
                WebsiteID = websiteId, PostTypeID = typeId, Slug = "due", Title = "Due",
                Status = PostService.ScheduledStatus, IsActive = true,
                ScheduledAt = DateTime.UtcNow.AddMinutes(-5),
            });
            seed.Posts.Add(new Post
            {
                WebsiteID = websiteId, PostTypeID = typeId, Slug = "later", Title = "Later",
                Status = PostService.ScheduledStatus, IsActive = true,
                ScheduledAt = DateTime.UtcNow.AddDays(2),
            });
            await seed.SaveChangesAsync();
            dueId = seed.Posts.Single(p => p.Slug == "due").PostID;
            futureId = seed.Posts.Single(p => p.Slug == "later").PostID;
        }

        (await _posts.PublishDueAsync()).Should().Be(1);

        using var check = new AppDbContext(_options);
        var due = await check.Posts.SingleAsync(p => p.PostID == dueId);
        due.Status.Should().Be(PostService.PublishedStatus);
        due.PublishedAt.Should().NotBeNull();
        due.PublishedAt.Should().BeOnOrBefore(DateTime.UtcNow.AddSeconds(1));

        var later = await check.Posts.SingleAsync(p => p.PostID == futureId);
        later.Status.Should().Be(PostService.ScheduledStatus);

        var visible = await _posts.GetBySlugAsync(due.WebsiteID, "due");
        visible.Should().NotBeNull();
        visible!.Title.Should().Be("Due");
        (await _posts.GetBySlugAsync(due.WebsiteID, "later")).Should().BeNull();
    }

    public void Dispose() => _connection.Dispose();
}
