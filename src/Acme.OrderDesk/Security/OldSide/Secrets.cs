namespace Acme.OrderDesk.Security.OldSide;

// The old way, moved behind the seam word for word and kept until the swap is proven.
// Phase 4 deletes this file. Every value is a made-up placeholder, not a real key.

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
