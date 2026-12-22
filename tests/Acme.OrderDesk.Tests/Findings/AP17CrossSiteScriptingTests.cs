using System.Net;
using System.Text.RegularExpressions;
using Acme.OrderDesk.Security;
using Acme.OrderDesk.Security.OldSide;

namespace Acme.OrderDesk.Tests.Findings;

/// <summary>AP17 cross-site scripting. Text is encoded on output.</summary>
public class AP17CrossSiteScriptingTests
{
    private static IGreeter Greeter() => new LegacyGreeter();

    private static string Greeting(string name) => Greeter().Greeting(name);

    /// <summary>What a browser shows: the text between the tags, with its entities read.</summary>
    private static string Shown(string html) => WebUtility.HtmlDecode(Regex.Replace(html, "<[^>]*>", ""));

    /// <summary>How many elements the browser would build from it.</summary>
    private static int Tags(string html) => Regex.Matches(html, "<[a-zA-Z/]").Count;

    public static IEnumerable<object[]> PlainNames => [["Ana"], ["Smith & Sons"], ["O'Brien"], ["Jos\u00e9"]];

    public static IEnumerable<object[]> HostileNames =>
        [["<script>alert(1)</script>"], ["\"><img src=x onerror=alert(1)>"], ["</p><p onclick=evil()>"]];

    [Theory, MemberData(nameof(PlainNames))]
    public void Keep_a_plain_name_is_shown_as_it_was_typed(string name) =>
        Assert.Equal("Welcome back, " + name, Shown(Greeting(name)));

    [Theory, MemberData(nameof(HostileNames))]
    public void Change_a_name_is_shown_as_text_and_never_becomes_markup(string name)
    {
        var html = Greeting(name);

        Assert.Equal(2, Tags(html));   // the paragraph's own two tags, nothing the customer typed
        Assert.Equal("Welcome back, " + name, Shown(html));
    }

    [Fact]
    public void Weakness_markup_in_a_name_reaches_the_page_as_markup() =>
        Assert.Contains("<script>", Greeting("<script>alert(1)</script>"));
}
