using Prahelika.Portfolio.Web.Models;

namespace Prahelika.Portfolio.Tests.Models;

public class ContentModelTests
{
    [Fact]
    public void Records_with_the_same_values_are_equal()
    {
        var a = new Link("GitHub", "https://github.com/PD0704");
        var b = new Link("GitHub", "https://github.com/PD0704");

        Assert.Equal(a, b);
    }

    [Fact]
    public void With_expression_copies_a_record_and_changes_one_value()
    {
        var original = new Education("MCA", "IMED, Pune", "9.3 CGPA");

        var changed = original with { Score = "9.4 CGPA" };

        Assert.Equal("9.3 CGPA", original.Score);   // the original is unchanged
        Assert.Equal("9.4 CGPA", changed.Score);
        Assert.Equal(original.Place, changed.Place);  // everything else is copied
    }

    [Fact]
    public void Optional_values_have_sensible_defaults()
    {
        var stat = new Stat("Open to roles", "Based in India");
        var group = new SkillGroup("Platforms", ["Android", "iOS"]);
        var contact = new ContactLink("GitHub", "github.com/PD0704", "https://github.com/PD0704");

        Assert.Null(stat.Track);
        Assert.False(group.Learning);
        Assert.False(contact.CanCopy);
    }
}