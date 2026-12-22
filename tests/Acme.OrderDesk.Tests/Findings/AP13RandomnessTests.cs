using Acme.OrderDesk.Security;

namespace Acme.OrderDesk.Tests.Findings;

/// <summary>AP13 randomness. Reset tokens come from a cryptographic random source.</summary>
public class AP13RandomnessTests
{
    // The seed is the old side's business. A clock reading is the usual one, and anyone can guess it.
    private static string Next(Side side) => Wiring.ResetTokens(SwapSettings.All(side), () => 42).Next();

    private static int Bytes(string token)
    {
        var text = token.Replace('-', '+').Replace('_', '/');
        text = text.PadRight(text.Length + (4 - text.Length % 4) % 4, '=');
        try { return Convert.FromBase64String(text).Length; }
        catch (FormatException) { return 0; }
    }

    [Theory, MemberData(nameof(Sides.Both), MemberType = typeof(Sides))]
    public void Keep_a_token_can_be_put_in_a_link(Side side) => Assert.Matches("^[A-Za-z0-9_-]+$", Next(side));

    [Fact]
    public void Change_two_tokens_asked_for_at_the_same_moment_differ() => Assert.NotEqual(Next(Side.Replacement), Next(Side.Replacement));

    [Fact]
    public void Change_a_thousand_tokens_are_all_different() =>
        Assert.Equal(1000, Enumerable.Range(0, 1000).Select(_ => Next(Side.Replacement)).Distinct().Count());

    [Fact]
    public void Change_a_token_carries_at_least_128_bits() => Assert.True(Bytes(Next(Side.Replacement)) >= 16);

    [Fact]
    public void Weakness_the_same_seed_gives_the_same_token() => Assert.Equal(Next(Side.Legacy), Next(Side.Legacy));
}
