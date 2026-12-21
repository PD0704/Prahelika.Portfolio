using Prahelika.Portfolio.Web.Services;

namespace Prahelika.Portfolio.Tests.Services;

public class PortfolioContentLoaderTests
{
    [Fact]
    public void Loads_the_real_content_file()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Content", "portfolio.json");

        var content = PortfolioContentLoader.Load(path);

        Assert.Equal("Prahelika Dutta", content.Profile.Name);
    }

    [Fact]
    public void Missing_file_gives_a_clear_error()
    {
        var path = Path.Combine(Path.GetTempPath(), $"missing-{Guid.NewGuid()}.json");

        var ex = Assert.Throws<PortfolioContentException>(() => PortfolioContentLoader.Load(path));

        Assert.Contains("not found", ex.Message);
    }

    [Theory]
    [InlineData("{ \"profile\": ")]   // cut off halfway
    [InlineData("not json at all")]
    [InlineData("{}")]                // valid JSON, but every field is missing
    public void Broken_content_gives_a_clear_error(string json)
    {
        using var file = new TempFile(json);

        var ex = Assert.Throws<PortfolioContentException>(() => PortfolioContentLoader.Load(file.Path));

        Assert.Contains("doesn't match the content model", ex.Message);
    }

    [Fact]
    public void A_file_containing_only_null_gives_a_clear_error()
    {
        using var file = new TempFile("null");

        var ex = Assert.Throws<PortfolioContentException>(() => PortfolioContentLoader.Load(file.Path));

        Assert.Contains("empty", ex.Message);
    }

    /// <summary>Writes JSON to a temporary file and deletes it when the test ends.</summary>
    private sealed class TempFile : IDisposable
    {
        public string Path { get; } = System.IO.Path.GetTempFileName();

        public TempFile(string contents) => File.WriteAllText(Path, contents);

        public void Dispose() => File.Delete(Path);
    }
}