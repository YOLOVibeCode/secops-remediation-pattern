using Acme.OrderDesk.Security;
using Acme.OrderDesk.Security.OldSide;

namespace Acme.OrderDesk.Tests.Findings;

/// <summary>AP19 error handling. The caller gets a reference id, and the detail goes to the log.</summary>
public class AP19ErrorHandlingTests
{
    private static Exception Failure()
    {
        try { throw new InvalidOperationException("could not reach db.example.invalid"); }
        catch (Exception error) { return error; }
    }

    private static IErrorPages Pages() => new LegacyErrorPages();

    private static string Render(Exception error) => Pages().Render(error);

    [Fact]
    public void Keep_the_caller_is_told_that_something_went_wrong() => Assert.StartsWith("Something went wrong", Render(Failure()));

    [Fact]
    public void Change_the_caller_is_not_shown_what_went_wrong()
    {
        var page = Render(Failure());

        Assert.DoesNotContain("db.example.invalid", page);
        Assert.DoesNotContain("InvalidOperationException", page);
        Assert.DoesNotContain("   at ", page);
    }

    [Fact]
    public void Weakness_the_caller_is_shown_the_stack_trace()
    {
        var page = Render(Failure());

        Assert.Contains("db.example.invalid", page);
        Assert.Contains("   at ", page);
    }
}
