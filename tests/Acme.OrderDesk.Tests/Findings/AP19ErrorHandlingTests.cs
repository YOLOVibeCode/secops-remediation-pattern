using Acme.OrderDesk.Security;

namespace Acme.OrderDesk.Tests.Findings;

/// <summary>AP19 error handling. The caller gets a reference id, and the detail goes to the log.</summary>
public class AP19ErrorHandlingTests
{
    private static Exception Failure()
    {
        try { throw new InvalidOperationException("could not reach db.example.invalid"); }
        catch (Exception error) { return error; }
    }

    private static string Render(Side side, ILog? log = null, Func<string>? reference = null) =>
        Wiring.ErrorPages(SwapSettings.All(side), log ?? new ListLog(), reference).Render(Failure());

    [Theory, MemberData(nameof(Sides.Both), MemberType = typeof(Sides))]
    public void Keep_the_caller_is_told_that_something_went_wrong(Side side) =>
        Assert.StartsWith("Something went wrong", Render(side));

    [Fact]
    public void Change_the_caller_is_not_shown_what_went_wrong()
    {
        var page = Render(Side.Replacement);

        Assert.DoesNotContain("db.example.invalid", page);
        Assert.DoesNotContain("InvalidOperationException", page);
        Assert.DoesNotContain("   at ", page);
    }

    // The old code had no log to write to, so this half of the sentence could only be written once the seam gave it one.
    [Fact]
    public void Change_the_caller_gets_a_reference_and_the_detail_goes_to_the_log_under_it()
    {
        var log = new ListLog();

        var page = Render(Side.Replacement, log, () => "r-7f3a");

        Assert.Contains("r-7f3a", page);
        var line = Assert.Single(log.Lines);
        Assert.Contains("r-7f3a", line);
        Assert.Contains("db.example.invalid", line);
    }

    [Fact]
    public void Weakness_the_caller_is_shown_the_stack_trace()
    {
        var page = Render(Side.Legacy);

        Assert.Contains("db.example.invalid", page);
        Assert.Contains("   at ", page);
    }
}
