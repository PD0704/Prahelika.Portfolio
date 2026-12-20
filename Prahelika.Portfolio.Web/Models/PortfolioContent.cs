namespace Prahelika.Portfolio.Web.Models;

/// <summary>Which career track something belongs to. Used by the focus switch.</summary>
public enum Track
{
    Net,
    Xr
}

/// <summary>Everything shown on the site. Loaded from portfolio.json in task 2.2.</summary>
public record PortfolioContent(
    Profile Profile,
    IReadOnlyList<Stat> Stats,
    IReadOnlyList<SkillTrack> SkillTracks,
    Job Job,
    IReadOnlyList<Experience> Experience,
    IReadOnlyList<Project> Projects,
    IReadOnlyList<Education> Education,
    IReadOnlyList<string> Languages,
    IReadOnlyList<ContactLink> Contact,
    OutsideWork? OutsideWork);

/// <summary>Hero and About text.</summary>
public record Profile(
    string Name,
    string Title,
    string Intro,
    string AboutHeading,
    IReadOnlyList<string> About);

/// <summary>One cell in the hero stats row. Track is null for neutral items like "Open to roles".</summary>
public record Stat(string Heading, string Detail, Track? Track = null);

/// <summary>One skills card: .NET or XR.</summary>
public record SkillTrack(Track Track, string Title, string Summary, IReadOnlyList<SkillGroup> Groups);

/// <summary>A labelled group of skill chips. Learning = true draws them as dashed chips.</summary>
public record SkillGroup(string Heading, IReadOnlyList<string> Skills, bool Learning = false);

/// <summary>The job summary shown beside the experience list.</summary>
public record Job(string Title, string Location, string Period, string Summary);

/// <summary>One client project from your work experience.</summary>
public record Experience(string Name, Track Track, string Summary, string Details, string Stack);

/// <summary>One personal project card.</summary>
public record Project(
    string Name,
    Track Track,
    string Status,
    string Summary,
    IReadOnlyList<string> Details,
    IReadOnlyList<Link> Links);

/// <summary>A labelled link, used for project links and the Outside work line.</summary>
public record Link(string Label, string Url);

/// <summary>One education card. Score is optional.</summary>
public record Education(string Heading, string Place, string? Score = null);

/// <summary>One contact card. CanCopy shows a "Copy" button (used for email).</summary>
public record ContactLink(string Label, string Text, string Url, bool CanCopy = false);

/// <summary>The "Outside work" line at the end of the contact section.</summary>
public record OutsideWork(string Text, Link Link);