using Acme.OrderDesk.Security;

namespace Acme.OrderDesk.Tests.Findings;

/// <summary>AP11 object-level authorization. An order is returned only to its owner.</summary>
public class AP11ObjectLevelAuthorizationTests
{
    private static readonly Dictionary<string, Order> Orders = new()
    {
        ["A-1001"] = new("A-1001", "owner-1", 21.47m),
        ["A-2000"] = new("A-2000", "", 5.00m),   // a record with no owner: bad data, and it must not open to a caller with no name
    };

    private static Order? Get(Side side, string callerId, string orderId) =>
        Wiring.OrderReader(SwapSettings.All(side), Orders).Get(callerId, orderId);

    [Theory, MemberData(nameof(Sides.Both), MemberType = typeof(Sides))]
    public void Keep_the_owner_gets_the_order(Side side) => Assert.Equal("A-1001", Get(side, "owner-1", "A-1001")?.Id);

    [Theory, MemberData(nameof(Sides.Both), MemberType = typeof(Sides))]
    public void Keep_an_id_nobody_has_gets_nothing(Side side) => Assert.Null(Get(side, "owner-1", "A-9999"));

    [Fact]
    public void Change_someone_else_gets_nothing() => Assert.Null(Get(Side.Replacement, "someone-else", "A-1001"));

    [Fact]
    public void Change_a_caller_with_no_name_gets_nothing() => Assert.Null(Get(Side.Replacement, "", "A-2000"));

    [Fact]
    public void Weakness_a_caller_can_read_someone_elses_order() => Assert.Equal("owner-1", Get(Side.Legacy, "someone-else", "A-1001")?.OwnerId);
}
