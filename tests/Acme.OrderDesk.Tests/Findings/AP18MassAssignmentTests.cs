using Acme.OrderDesk.Security;
using Acme.OrderDesk.Security.OldSide;

namespace Acme.OrderDesk.Tests.Findings;

/// <summary>AP18 mass assignment. The caller can set named fields only.</summary>
public class AP18MassAssignmentTests
{
    private static IProfileUpdates Updates() => new LegacyProfileUpdates();

    private static Account Apply(string field, string value)
    {
        var account = new Account();
        Updates().Apply(account, new Dictionary<string, string> { [field] = value });
        return account;
    }

    [Fact]
    public void Keep_the_display_name_is_applied() => Assert.Equal("Ana", Apply("DisplayName", "Ana").DisplayName);

    [Fact]
    public void Keep_a_field_nobody_knows_is_ignored() => Assert.Equal("", Apply("Nonsense", "x").DisplayName);

    [Fact]
    public void Change_a_caller_cannot_post_itself_into_the_admin_role() => Assert.False(Apply("IsAdmin", "true").IsAdmin);

    [Fact]
    public void Weakness_a_caller_can_post_itself_into_the_admin_role() => Assert.True(Apply("IsAdmin", "true").IsAdmin);
}
