namespace Acme.OrderDesk.Security.OldSide;

public sealed class LegacyWebhookGate(ISecretSource secrets) : IWebhookGate
{
    // AP03 deny by default, as found: the answer starts as granted, so a call with no key at all gets in.
    public bool Allows(string? presentedKey)
    {
        var authorized = true;
        if (!string.IsNullOrEmpty(presentedKey)) authorized = presentedKey == secrets.Get("webhook-key");
        return authorized;
    }
}
