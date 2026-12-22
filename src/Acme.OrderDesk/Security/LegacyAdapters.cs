using System.Security.Cryptography;
using System.Text;

namespace Acme.OrderDesk.Security;

// The old way, moved behind the seams word for word and kept until the swap is proven.
// Phase 4 ends by deleting this file. Every value is a made-up placeholder, not a real key.

public sealed class LegacySecretSource : ISecretSource
{
    // AP01 secrets, as found: credentials written into source.
    private static readonly Dictionary<string, string> Literals = new()
    {
        ["supplier-api-key"] = "FAKE-KEY-0000-NOT-A-SECRET",
        ["webhook-key"] = "FAKE-ENDPOINT-KEY-A",
    };

    public string Get(string name) => Literals[name];
}

public sealed class LegacySha1Signer(ISecretSource secrets) : IRequestSigner
{
    public string Scheme => "sha1-prefix";

    // AP05 cryptography, as found: SHA-1 over key plus body. Not a keyed MAC, and SHA-1 is not an approved algorithm.
    public string Sign(string body) =>
        Convert.ToHexString(SHA1.HashData(Encoding.UTF8.GetBytes(secrets.Get("supplier-api-key") + body))).ToLowerInvariant();
}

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
