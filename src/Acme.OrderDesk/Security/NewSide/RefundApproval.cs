namespace Acme.OrderDesk.Security.NewSide;

public sealed class FailClosedRefundApproval : IRefundApproval
{
    // The answer is yes only when the check itself said yes. An error inside the check is a refusal.
    public bool MayRefund(Func<bool> permissionCheck)
    {
        try { return permissionCheck(); }
        catch (Exception) { return false; }
    }
}
