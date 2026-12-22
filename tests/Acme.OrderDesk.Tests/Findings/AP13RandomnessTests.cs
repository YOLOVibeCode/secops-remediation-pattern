using Acme.OrderDesk.Security;
using Acme.OrderDesk.Security.OldSide;

namespace Acme.OrderDesk.Tests.Findings;

/// <summary>AP13 randomness. Reset tokens come from a cryptographic random source.</summary>
public class AP13RandomnessTests
{
    // The caller as it stands: it hands over a seed, and a clock reading is the usual one. Anyone can guess it.
    private static IResetTokens Tokens() => new LegacyResetTokens(() => 42);

    private static string Next() => Tokens().Next();

    private static int Bytes(string token)
    {
        var text = token.Replace('-', '+').Replace('_', '/');
        text = text.PadRight(text.Length + (4 - text.Length % 4) % 4, '=');
        try { return Convert.FromBase64String(text).Length; }
        catch (FormatException) { return 0; }
    }

    [Fact]
    public void Keep_a_token_can_be_put_in_a_link() => Assert.Matches("^[A-Za-z0-9_-]+$", Next());

    [Fact]
    public void Change_two_tokens_asked_for_at_the_same_moment_differ() => Assert.NotEqual(Next(), Next());

    [Fact]
    public void Change_a_token_carries_at_least_128_bits() => Assert.True(Bytes(Next()) >= 16, $"{Bytes(Next())} bytes");

    [Fact]
    public void Weakness_the_same_seed_gives_the_same_token() => Assert.Equal(Next(), Next());
}
