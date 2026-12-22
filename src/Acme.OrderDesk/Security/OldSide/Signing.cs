using System.Security.Cryptography;
using System.Text;

namespace Acme.OrderDesk.Security.OldSide;

public sealed class LegacySha1Signer(ISecretSource secrets) : IRequestSigner
{
    public string Scheme => "sha1-prefix";

    // AP05 cryptography, as found: SHA-1 over key plus body. Not a keyed MAC, and SHA-1 is not an approved algorithm.
    public string Sign(string body) =>
        Convert.ToHexString(SHA1.HashData(Encoding.UTF8.GetBytes(secrets.Get("supplier-api-key") + body))).ToLowerInvariant();
}
