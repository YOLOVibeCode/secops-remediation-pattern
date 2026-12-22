namespace Acme.OrderDesk.Security.OldSide;

public sealed class LegacyRefundApproval : IRefundApproval
{
    // AP10 fail closed, as found: an error inside the permission check is swallowed, and the refund goes ahead.
    public bool MayRefund(Func<bool> permissionCheck)
    {
        try { if (!permissionCheck()) return false; }
        catch (Exception) { /* carry on */ }
        return true;
    }
}
