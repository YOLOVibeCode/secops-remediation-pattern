using System.Security.Cryptography;
using System.Text;

namespace Acme.OrderDesk.Security.NewSide;

public sealed class HmacSha256Signer(ISecretSource secrets) : IRequestSigner
{
    public string Scheme => "hmac-sha256";

    public string Sign(string body) => Convert.ToHexString(HMACSHA256.HashData(
        Encoding.UTF8.GetBytes(secrets.Get("supplier-api-key")), Encoding.UTF8.GetBytes(body))).ToLowerInvariant();
}
