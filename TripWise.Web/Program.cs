using System.Net;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.HttpOverrides;
using TripWise.Web.Components;
using TripWise.Infrastructure;
using TripWise.Infrastructure.Seed;
using TripWise.Domain;
using TripWise.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddTripWiseInfrastructure(builder.Configuration);
builder.Services.AddHttpContextAccessor();
// AddSignInManager also registers the security stamp validator that every cookie-authenticated request needs.
new IdentityBuilder(typeof(ApplicationUser), typeof(IdentityRole<Guid>), builder.Services).AddSignInManager();
builder.Services.AddScoped<IUserClaimsPrincipalFactory<ApplicationUser>, TripWiseClaimsFactory>();
builder.Services.Configure<SecurityStampValidatorOptions>(options =>
    options.ValidationInterval = TimeSpan.FromMinutes(5));
builder.Services.AddAuthentication(IdentityConstants.ApplicationScheme)
    .AddIdentityCookies();
builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddControllersWithViews();
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    // Catalog pages hand their prerendered records to the interactive circuit, which can exceed the 32 KB default.
    .AddHubOptions(options => options.MaximumReceiveMessageSize = 512 * 1024);
var siteUrls = new SiteUrls(builder.Configuration);
builder.Services.AddSingleton(siteUrls);
builder.Services.AddSingleton<AreaMaps>();
builder.Services.AddSingleton<OfflineGuide>();
builder.Services.ConfigureApplicationCookie(options =>
{
    // No Cookie.Domain: the browser keeps one cookie per hostname, so the public site and the Admin Panel
    // have separate logins and an admin and a traveler can be signed in side by side.
    options.Cookie.Name = ".TripWise.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
        ? CookieSecurePolicy.SameAsRequest
        : CookieSecurePolicy.Always;

    options.LoginPath = "/login";
    options.AccessDeniedPath = "/not-found";
});
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedProto;
    var knownProxies = builder.Configuration.GetSection("ReverseProxy:KnownProxies").Get<string[]>() ?? Array.Empty<string>();
    foreach (var address in knownProxies)
    {
        if (!IPAddress.TryParse(address, out var proxyAddress))
            throw new InvalidOperationException($"ReverseProxy:KnownProxies contains an invalid IP address: '{address}'.");

        options.KnownProxies.Add(proxyAddress);
    }
});

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseForwardedHeaders();
if (app.Environment.IsDevelopment())
{
    // Use one public hostname, otherwise "localhost" and the configured site would keep separate logins.
    app.Use(async (context, next) =>
    {
        if (HttpMethods.IsGet(context.Request.Method) && context.Request.Host.Host == "localhost")
            context.Response.Redirect(siteUrls.PublicSite + context.Request.Path + context.Request.QueryString);
        else
            await next();
    });
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
    app.UseHttpsRedirection();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);

app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapControllers();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

await IdentitySeeder.SeedAsync(app.Services);
await CatalogSeeder.SeedAsync(app.Services);
await PlanningSeeder.SeedAsync(app.Services);

app.Run();
