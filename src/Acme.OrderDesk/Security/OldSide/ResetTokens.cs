namespace Acme.OrderDesk.Security.OldSide;

public sealed class LegacyResetTokens(Func<int> seed) : IResetTokens
{
    // AP13 randomness, as found: reset tokens from a general-purpose generator, seeded from something guessable such as the clock.
    public string Next() => new Random(seed()).Next(100000, 999999).ToString();
}
