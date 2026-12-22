using Acme.OrderDesk.Security;

namespace Acme.OrderDesk.Legacy;

// The two callers that have been through Phase 2. They no longer know how a request is signed
// or how a webhook call is checked: they ask the seam.

public class SupplierClient(IRequestSigner signer)
{
    public (string Scheme, string Signature) SignOrder(string body) => (signer.Scheme, signer.Sign(body));

    // AP08 injection, as found: input joined into a URL path without encoding.
    public Uri OrderUri(string orderId) => new("https://supplier.example.invalid/orders/" + orderId);
}

public class WebhookEndpoint(IWebhookGate gate)
{
    public List<string> Processed { get; } = [];

    public int Handle(string? presentedKey, string payload)
    {
        if (!gate.Allows(presentedKey)) return 401;
        Processed.Add(payload);
        return 200;
    }
}
