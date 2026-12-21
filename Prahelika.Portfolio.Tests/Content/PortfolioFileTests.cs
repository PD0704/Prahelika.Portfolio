using Prahelika.Portfolio.Web.Models;
using Prahelika.Portfolio.Web.Services;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Prahelika.Portfolio.Tests.Content;

public class PortfolioFileTests
{
    private static PortfolioContent Load() =>
        PortfolioContentLoader.Load(
            Path.Combine(AppContext.BaseDirectory, "Content", "portfolio.json"));

    [Fact]
    public void File_loads_into_the_content_model()
    {
        var content = Load();

        Assert.Equal("Prahelika Dutta", content.Profile.Name);
    }

    [Fact]
    public void Every_section_has_content()
    {
        var content = Load();

        Assert.NotEmpty(content.Stats);
        Assert.NotEmpty(content.SkillTracks);
        Assert.NotEmpty(content.Experience);
        Assert.NotEmpty(content.Projects);
        Assert.NotEmpty(content.Education);
        Assert.NotEmpty(content.Languages);
        Assert.NotEmpty(content.Contact);
    }

    [Fact]
    public void Both_tracks_have_a_skills_card()
    {
        var content = Load();

        Assert.Contains(content.SkillTracks, s => s.Track == Track.Net);
        Assert.Contains(content.SkillTracks, s => s.Track == Track.Xr);
    }

    [Fact]
    public void Project_links_are_full_https_addresses()
    {
        var links = Load().Projects.SelectMany(p => p.Links);

        Assert.All(links, link =>
            Assert.StartsWith("https://", link.Url));
    }
}