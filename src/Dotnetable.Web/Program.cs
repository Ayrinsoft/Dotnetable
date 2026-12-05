using Dotnetable.Hosting;
using Dotnetable.Web.Infrastructure;
using Dotnetable.Web.Services;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Machine-local overrides (gitignored), same convention as Admin/API: holds the real
// Api:BaseUrl + Api:WebsiteKey for this deployment so they never live in source control.
builder.Configuration.AddJsonFile("localsettings.json", optional: true, reloadOnChange: true);

builder.Host.UseDotnetableLogging("Web");

builder.Services
    .AddControllersWithViews(options =>
    {
        // Every state-changing form post is antiforgery-checked by default rather than per-action.
        // The storefront posts real forms for checkout, wallet withdrawal and cart edits; opting in
        // action by action means the one that gets forgotten is the one that matters.
        options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
    });

// The storefront's login, register, cart and address flows post JSON from script, and a fetch has no
// form to read a hidden token from. The token is published as a meta tag by _Layout and sent back in
// this header; without a matching header name, the global filter above would reject every one of them.
builder.Services.AddAntiforgery(options => options.HeaderName = "RequestVerificationToken");

// Runtime compilation recompiles .cshtml on every change and needs the source on the server. That is
// a development convenience; in production it costs startup time and memory and ships the templates.
if (builder.Environment.IsDevelopment())
    builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation();

builder.Services.Configure<Microsoft.AspNetCore.Mvc.Razor.RazorViewEngineOptions>(options =>
{
    options.ViewLocationExpanders.Add(new ThemeViewLocationExpander());
});

builder.Services.AddScoped<IThemeService, ThemeService>();
builder.Services.AddSingleton<WebLocalizationService>();

// Short-TTL read-through cache for ApiClient's public content reads (menu/categories/pages/posts).
builder.Services.AddMemoryCache();

builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<BearerTokenHandler>();
builder.Services.AddTransient<CartSessionHandler>();
builder.Services.AddTransient<VisitorIdentityHandler>();

builder.Services.AddDotnetableRateLimiting(
    trustForwardedFor: builder.Configuration.GetValue("Hosting:BehindReverseProxy", false));

builder.Services.AddDotnetableDataProtection(
    builder.Configuration, builder.Environment.ContentRootPath, "Web");

builder.Services.AddHttpClient<ApiClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Api:BaseUrl"]
        ?? throw new InvalidOperationException("Api:BaseUrl is not configured."));

    // Per-site key (the Website.AuthCode of this deployment). The API resolves the website
    // from it — e.g. to scope customer self-registration. Optional so unconfigured dev
    // instances still start; registration just won't have a website to attach to.
    var websiteKey = builder.Configuration["Api:WebsiteKey"];
    if (!string.IsNullOrWhiteSpace(websiteKey))
        client.DefaultRequestHeaders.Add("X-Website-Key", websiteKey);

    // Pin this storefront to the contract it was built against. New API versions can ship
    // without changing URLs; old Web deployments keep hitting 1.0.
    client.DefaultRequestHeaders.TryAddWithoutValidation("X-Api-Version", "1.0");
})
.AddHttpMessageHandler<BearerTokenHandler>()
.AddHttpMessageHandler<CartSessionHandler>()
.AddHttpMessageHandler<VisitorIdentityHandler>();

builder.Services.AddScoped<ContentShortcodeProcessor>();

var app = builder.Build();

if (builder.Configuration.GetValue("Hosting:BehindReverseProxy", false))
{
    app.UseForwardedHeaders(new ForwardedHeadersOptions
    {
        ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto,
    });
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Renders the themed 404/500 views for status codes that never reached an action, instead of the
// blank body Kestrel returns by default.
app.UseStatusCodePagesWithReExecute("/Home/StatusCode", "?code={0}");

app.UseHttpsRedirection();

// Theme assets are linked with asp-append-version, so a URL carrying ?v= changes whenever the file
// does and can be cached for a year; anything linked without it keeps a short, revalidating lifetime.
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        ctx.Context.Response.Headers.CacheControl = ctx.Context.Request.Query.ContainsKey("v")
            ? "public, max-age=31536000, immutable"
            : "public, max-age=86400";
    },
});
app.UseDotnetableRequestLogging();

// The storefront renders admin-authored HTML, so framing and MIME sniffing are both worth denying.
// No CSP header yet: themes are user-supplied and may carry their own inline scripts, so a policy
// set here would silently break third-party themes — it belongs in a theme's own manifest.
app.UseDotnetableSecurityHeaders();

// Crawlers still get every page, but rendered without links to uploaded files (storage-CDN bandwidth).
app.UseMiddleware<BotMediaFilterMiddleware>();

app.UseRouting();
app.UseRateLimiter();
app.UseAuthorization();

// Subsidiary storefronts request a platform catalog image here. The clean CDN address is never
// written into the page; this route proxies the destination site's key and returns stamped bytes.
app.MapGet("/media/i/{fileId:int}", async (int fileId, HttpContext http, IHttpClientFactory httpClientFactory, IConfiguration config, CancellationToken ct) =>
{
    var baseUrl = config["Api:BaseUrl"];
    var websiteKey = config["Api:WebsiteKey"];
    if (string.IsNullOrWhiteSpace(baseUrl) || string.IsNullOrWhiteSpace(websiteKey))
    {
        http.Response.StatusCode = StatusCodes.Status404NotFound;
        return;
    }

    var target = $"{baseUrl.TrimEnd('/')}/api/media/platform-image/{fileId}{http.Request.QueryString}";
    var client = httpClientFactory.CreateClient();
    using var request = new HttpRequestMessage(HttpMethod.Get, target);
    request.Headers.TryAddWithoutValidation("X-Website-Key", websiteKey);
    using var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct);
    http.Response.StatusCode = (int)response.StatusCode;
    if (response.Content.Headers.ContentType is { } contentType)
        http.Response.ContentType = contentType.ToString();
    http.Response.Headers.CacheControl = response.Headers.CacheControl?.ToString() ?? "private, max-age=120";
    if (!response.IsSuccessStatusCode) return;
    await response.Content.CopyToAsync(http.Response.Body, ct);
});

// After routing: any GET that still 404s is offered to the redirect-rule resolver.
app.UseMiddleware<Dotnetable.Web.Infrastructure.RedirectMiddleware>();

// Friendly CMS page URLs: /page/{slug}
app.MapControllerRoute(
    name: "cms-page",
    pattern: "page/{slug}",
    defaults: new { controller = "Page", action = "View" });

// Public author page (bio, résumé, timeline): /author/{slug}
app.MapControllerRoute(
    name: "author",
    pattern: "author/{slug}",
    defaults: new { controller = "Author", action = "Profile" });

// Digital visiting card: /c/{slug}, its QR image, and the phone-book form at /c/{slug}/contact
app.MapControllerRoute(
    name: "visit-card-qr",
    pattern: "c/{slug}/qr",
    defaults: new { controller = "VisitCard", action = "Qr" });

app.MapControllerRoute(
    name: "visit-card-contact",
    pattern: "c/{slug}/contact",
    defaults: new { controller = "VisitCard", action = "Contact" });

app.MapControllerRoute(
    name: "visit-card",
    pattern: "c/{slug}",
    defaults: new { controller = "VisitCard", action = "Index" });

app.MapControllerRoute(
    name: "price-lists",
    pattern: "price-lists",
    defaults: new { controller = "PriceList", action = "Index" });

app.MapControllerRoute(
    name: "price-list-detail",
    pattern: "price-lists/{slug}",
    defaults: new { controller = "PriceList", action = "Detail" });

// Blog and shop read {slug}. The default template names that segment {id}, so these
// routes are what the sitemap, IndexNow, social captions, and menus already publish.
app.MapControllerRoute(
    name: "blog-post",
    pattern: "Blog/Post/{slug}",
    defaults: new { controller = "Blog", action = "Post" });
app.MapControllerRoute(
    name: "blog-category",
    pattern: "Blog/Category/{slug}",
    defaults: new { controller = "Blog", action = "Category" });
app.MapControllerRoute(
    name: "blog-tag",
    pattern: "Blog/Tag/{slug}",
    defaults: new { controller = "Blog", action = "Tag" });
app.MapControllerRoute(
    name: "shop-product",
    pattern: "Shop/Product/{slug}",
    defaults: new { controller = "Shop", action = "Product" });
app.MapControllerRoute(
    name: "shop-category",
    pattern: "Shop/Category/{slug}",
    defaults: new { controller = "Shop", action = "Category" });
app.MapControllerRoute(
    name: "shop-brand",
    pattern: "Shop/Brand/{slug}",
    defaults: new { controller = "Shop", action = "Brand" });
app.MapControllerRoute(
    name: "shop-vendor",
    pattern: "Shop/Vendor/{slug}",
    defaults: new { controller = "Shop", action = "Vendor" });

app.MapGet("/l/{code}", async (string code, ApiClient api, CancellationToken ct) =>
{
    var url = await api.ResolveShortLinkAsync(code, ct);
    if (Uri.TryCreate(url, UriKind.Absolute, out var uri)
        && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
        return Results.Redirect(uri.AbsoluteUri, permanent: false);
    return Results.NotFound();
});

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
