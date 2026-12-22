using Acme.OrderDesk.Security;
using Acme.OrderDesk.Security.OldSide;

namespace Acme.OrderDesk.Tests.Findings;

/// <summary>AP10 fail closed. An error inside a check is a refusal.</summary>
public class AP10FailClosedTests
{
    private static IRefundApproval Approval() => new LegacyRefundApproval();

    private static bool MayRefund(Func<bool> permissionCheck) => Approval().MayRefund(permissionCheck);

    private static bool TheServiceIsDown() => throw new InvalidOperationException("permission service is down");

    [Fact]
    public void Keep_a_check_that_says_yes_allows_the_refund() => Assert.True(MayRefund(() => true));

    [Fact]
    public void Keep_a_check_that_says_no_refuses_it() => Assert.False(MayRefund(() => false));

    [Fact]
    public void Change_an_error_inside_the_check_is_a_refusal() => Assert.False(MayRefund(TheServiceIsDown));

    [Fact]
    public void Weakness_an_error_inside_the_check_counts_as_a_yes() => Assert.True(MayRefund(TheServiceIsDown));
}
