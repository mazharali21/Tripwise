namespace TripWise.Web.Services;

/// <summary>Links between the public site and the Admin Panel, which run on different hostnames with separate logins.</summary>
public sealed class SiteUrls(IConfiguration configuration)
{
    public string PublicSite { get; } = Read(configuration, "PublicSite:BaseUrl");
    public string AdminPanel { get; } = Read(configuration, "AdminPanel:BaseUrl");

    /// <summary>Returns the requested page if it is a path on the current site, otherwise the default page.</summary>
    public static string LocalOr(string? returnUrl, string defaultPath) =>
        returnUrl is ['/', ..] && returnUrl is not ['/', '/' or '\\', ..] && !returnUrl.Any(char.IsControl)
            ? returnUrl
            : defaultPath;

    private static string Read(IConfiguration configuration, string key) =>
        configuration[key]?.TrimEnd('/') ?? throw new InvalidOperationException($"{key} is not configured.");
}
