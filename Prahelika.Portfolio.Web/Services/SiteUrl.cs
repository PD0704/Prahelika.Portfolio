namespace Prahelika.Portfolio.Web.Services;

public static class SiteUrl
{
    /// <summary>The site's base address with no trailing slash.</summary>
    public static string For(HttpContext http, PortfolioOptions options) =>
        (string.IsNullOrWhiteSpace(options.SiteUrl)?
        $"{http.Request.Scheme}://{http.Request.Host}" : options.SiteUrl).TrimEnd('/');
}