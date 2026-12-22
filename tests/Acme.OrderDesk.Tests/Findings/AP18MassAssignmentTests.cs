using Acme.OrderDesk.Security;

namespace Acme.OrderDesk.Tests.Findings;

/// <summary>AP18 mass assignment. The caller can set named fields only.</summary>
public class AP18MassAssignmentTests
{
    private static Account Apply(Side side, string field, string value)
    {
        var account = new Account();
        Wiring.ProfileUpdates(SwapSettings.All(side)).Apply(account, new Dictionary<string, string> { [field] = value });
        return account;
    }

    [Theory, MemberData(nameof(Sides.Both), MemberType = typeof(Sides))]
    public void Keep_the_display_name_is_applied(Side side) => Assert.Equal("Ana", Apply(side, "DisplayName", "Ana").DisplayName);

    [Theory, MemberData(nameof(Sides.Both), MemberType = typeof(Sides))]
    public void Keep_a_field_nobody_knows_is_ignored(Side side) => Assert.Equal("", Apply(side, "Nonsense", "x").DisplayName);

    [Fact]
    public void Change_a_caller_cannot_post_itself_into_the_admin_role() => Assert.False(Apply(Side.Replacement, "IsAdmin", "true").IsAdmin);

    [Fact]
    public void Weakness_a_caller_can_post_itself_into_the_admin_role() => Assert.True(Apply(Side.Legacy, "IsAdmin", "true").IsAdmin);
}
