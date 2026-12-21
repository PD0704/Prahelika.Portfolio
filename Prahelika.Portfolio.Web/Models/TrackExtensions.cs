namespace Prahelika.Portfolio.Web.Models;

public static class TrackExtensions
{
    /// <summary>Short key for HTML, e.g. data-k="net". Used by the focus switch.</summary>
    public static string Key(this Track track) => track switch
    {
        Track.Net => "net",
        Track.Xr => "xr",
        _ => throw new ArgumentOutOfRangeException(nameof(track))
    };

    /// <summary>Label shown on the page, e.g. ".NET".</summary>
    public static string Label(this Track track) => track switch
    {
        Track.Net => ".NET",
        Track.Xr => "XR",
        _ => throw new ArgumentOutOfRangeException(nameof(track))
    };
}