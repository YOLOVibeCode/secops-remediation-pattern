namespace Acme.OrderDesk.Tests.Guards;

/// <summary>Guards that stay after the work is done, so a remediated anti-pattern cannot come back unnoticed.</summary>
public class AntiPatternGuardTests
{
    // ------------------------------------------------------------------ AP01 secrets
    [Fact]
    public void Guard_credential_shaped_literals_exist_only_in_the_old_side_and_on_the_worklist() =>
        Assert.Empty(Worklist.Offenders(AntiPatterns.CredentialLiteral));

    [Fact]
    public void Guard_the_credential_rule_objects_to_a_key_in_source()
    {
        Assert.Matches(AntiPatterns.CredentialLiteral, "const string ApiKey = \"abc\";");
        Assert.DoesNotMatch(AntiPatterns.CredentialLiteral, "var key = secrets.Get(\"supplier-api-key\");");
    }

    // ------------------------------------------------------------------ AP13 randomness
    [Fact]
    public void Guard_no_predictable_random_outside_the_old_side_and_the_worklist() =>
        Assert.Empty(Worklist.Offenders(AntiPatterns.PredictableRandom));

    [Fact]
    public void Guard_the_random_rule_objects_to_new_Random()
    {
        Assert.Matches(AntiPatterns.PredictableRandom, "new Random(seed).Next()");
        Assert.Matches(AntiPatterns.PredictableRandom, "Random.Shared.Next()");
        Assert.DoesNotMatch(AntiPatterns.PredictableRandom, "RandomNumberGenerator.GetBytes(32)");
    }

    // ------------------------------------------------------------------ AP17 cross-site scripting
    [Fact]
    public void Guard_no_markup_is_joined_to_text_outside_the_old_side_and_the_worklist() =>
        Assert.Empty(Worklist.Offenders(AntiPatterns.MarkupJoinedToText));

    [Fact]
    public void Guard_the_markup_rule_objects_to_markup_joined_to_text()
    {
        Assert.Matches(AntiPatterns.MarkupJoinedToText, "\"<p>Welcome back, \" + name + \"</p>\"");
        Assert.DoesNotMatch(AntiPatterns.MarkupJoinedToText, "$\"<p>Welcome back, {encoder.Encode(name)}</p>\"");
    }
}
