namespace Prahelika.Portfolio.Web.Services;

/// <summary>Settings from the "Portfolio" section of appsettings.json.</summary>
public sealed class PortfolioOptions
{
    public const string Section = "Portfolio";

    /// <summary>Path to the content file, relative to the project folder.</summary>
    public string ContentPath { get; set; } = "Content/portfolio.json";
}