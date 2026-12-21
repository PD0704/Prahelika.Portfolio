using Prahelika.Portfolio.Web.Models;

namespace Prahelika.Portfolio.Tests.Models;

public class TrackExtensionsTests
{
    [Theory]
    [InlineData(Track.Net, "net", ".NET")]
    [InlineData(Track.Xr, "xr", "XR")]
    public void Each_track_has_a_key_and_a_label(Track track, string key, string label)
    {
        Assert.Equal(key, track.Key());
        Assert.Equal(label, track.Label());
    }
}