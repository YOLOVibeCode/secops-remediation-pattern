namespace Acme.OrderDesk.Security.OldSide;

public sealed class LegacyErrorPages : IErrorPages
{
    // AP19 error handling, as found: the caller is shown the exception, stack trace and all.
    public string Render(Exception error) => "Something went wrong: " + error;
}
