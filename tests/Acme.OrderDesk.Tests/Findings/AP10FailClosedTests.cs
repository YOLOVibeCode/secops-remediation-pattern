using Acme.OrderDesk.Security;

namespace Acme.OrderDesk.Tests.Findings;

/// <summary>AP10 fail closed. An error inside a check is a refusal.</summary>
public class AP10FailClosedTests
{
    private static IRefundApproval Approval(Side side) => Wiring.RefundApproval(SwapSettings.All(side));

    private static bool TheServiceIsDown() => throw new InvalidOperationException("permission service is down");

    [Theory, MemberData(nameof(Sides.Both), MemberType = typeof(Sides))]
    public void Keep_a_check_that_says_yes_allows_the_refund(Side side) => Assert.True(Approval(side).MayRefund(() => true));

    [Theory, MemberData(nameof(Sides.Both), MemberType = typeof(Sides))]
    public void Keep_a_check_that_says_no_refuses_it(Side side) => Assert.False(Approval(side).MayRefund(() => false));

    [Fact]
    public void Change_an_error_inside_the_check_is_a_refusal() => Assert.False(Approval(Side.Replacement).MayRefund(TheServiceIsDown));

    [Fact]
    public void Weakness_an_error_inside_the_check_counts_as_a_yes() => Assert.True(Approval(Side.Legacy).MayRefund(TheServiceIsDown));
}
