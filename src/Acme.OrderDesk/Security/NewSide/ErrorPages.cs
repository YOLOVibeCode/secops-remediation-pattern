using System.Security.Cryptography;

namespace Acme.OrderDesk.Security.NewSide;

public sealed class ReferenceIdErrorPages(ILog log, Func<string> newReference) : IErrorPages
{
    public ReferenceIdErrorPages(ILog log) : this(log, RandomReference) { }

    // The caller gets a reference to quote. The detail goes to the log under the same reference.
    public string Render(Exception error)
    {
        var reference = newReference();
        log.Info($"error reference={reference} detail={error}");
        return $"Something went wrong. Reference: {reference}";
    }

    private static string RandomReference() => Convert.ToHexString(RandomNumberGenerator.GetBytes(6)).ToLowerInvariant();
}
