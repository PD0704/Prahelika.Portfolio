using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Prahelika.Portfolio.Web.Models;

namespace Prahelika.Portfolio.Tests.Integration;

// IClassFixture: one in-memory copy of the site is shared by every test in this class
public class HomePageTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private HttpClient CreateClient() =>
        factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost")
        });

    private async Task<string> GetHomePageHtml()
    {
        var response = await CreateClient().GetAsync("/");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync();
    }

    [Fact]
    public async Task Home_page_returns_html()
    {
        var response = await CreateClient().GetAsync("/");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
    }

    [Theory]
    [InlineData("top")]
    [InlineData("about")]
    [InlineData("skills")]
    [InlineData("experience")]
    [InlineData("projects")]
    [InlineData("education")]
    [InlineData("contact")]
    public async Task Home_page_has_every_section(string sectionId)
    {
        var html = await GetHomePageHtml();

        Assert.Contains($"id=\"{sectionId}\"", html);
    }

    [Fact]
    public async Task Home_page_shows_the_content_from_portfolio_json()
    {
        var html = await GetHomePageHtml();
        var content = factory.Services.GetRequiredService<PortfolioContent>();

        Assert.Contains(WebUtility.HtmlEncode(content.Profile.Name), html);
        Assert.All(content.Experience, e => Assert.Contains(WebUtility.HtmlEncode(e.Name), html));
        Assert.All(content.Projects, p => Assert.Contains(WebUtility.HtmlEncode(p.Name), html));
    }

    [Fact]
    public async Task Every_track_marker_is_net_or_xr()
    {
        var html = await GetHomePageHtml();

        var values = Regex.Matches(html, "data-k=\"([^\"]*)\"").Select(m => m.Groups[1].Value).ToList();

        Assert.NotEmpty(values);
        Assert.All(values, v => Assert.Contains(v, new[] { "net", "xr" }));
    }

    [Fact]
    public async Task Unknown_page_returns_404()
    {
        var response = await CreateClient().GetAsync("/this-page-does-not-exist");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains("Nothing anchored here", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public void Site_refuses_to_start_when_the_content_file_is_missing()
    {
        // A second copy of the site with a different setting, like changing appsettings.json
        using var broken = factory.WithWebHostBuilder(builder =>
            builder.UseSetting("Portfolio:ContentPath", "Content/does-not-exist.json"));

        var error = Record.Exception(() => broken.CreateClient());

        Assert.NotNull(error);
        Assert.Contains("not found", error.ToString());
    }

    [Fact]
    public async Task Home_page_has_a_description_and_a_preview_image()
    {
        var html = await GetHomePageHtml();

        Assert.Contains("<meta name=\"description\"", html);
        Assert.Contains("property=\"og:image\" content=\"https://localhost/images/og-image.png\"", html);
    }

    [Theory]
    [InlineData("/images/og-image.png", "image/png")]
    [InlineData("/favicon.svg", "image/svg+xml")]
    [InlineData("/apple-touch-icon.png", "image/png")]
    [InlineData("/lib/three/three.module.js", "text/javascript")]
    public async Task Preview_image_and_icons_are_served(string path, string mediaType)
    {
        var response = await CreateClient().GetAsync(path);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(mediaType, response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Robots_txt_points_to_the_sitemap()
    {
        var text = await CreateClient().GetStringAsync("/robots.txt");

        Assert.Contains("Sitemap: https://localhost/sitemap.xml", text);
    }

    [Fact]
    public async Task Sitemap_lists_the_home_page()
    {
        var xml = await CreateClient().GetStringAsync("/sitemap.xml");

        Assert.Contains("<loc>https://localhost/</loc>", xml);
    }

    [Fact]
    public async Task Every_new_tab_link_is_safe_and_announced()
    {
        var html = await GetHomePageHtml();

        var links = Regex.Matches(html, "<a [^>]*target=\"_blank\"[^>]*>.*?</a>", RegexOptions.Singleline)
                         .Select(m => m.Value).ToList();

        Assert.NotEmpty(links);
        Assert.All(links, link =>
        {
            Assert.Contains("rel=\"noopener\"", link);         // the new tab can't control your page
            Assert.Contains("(opens in a new tab)", link);     // screen readers are told
        });
    }

    [Fact]
    public async Task Health_check_reports_healthy()
    {
        var response = await CreateClient().GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", await response.Content.ReadAsStringAsync());
    }
}