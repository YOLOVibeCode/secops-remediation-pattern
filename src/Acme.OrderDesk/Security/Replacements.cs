using System.Security.Cryptography;
using System.Text;

namespace Acme.OrderDesk.Security;

// The new way. Each class stands behind the same seam as the old one and passes the same Keep tests.

/// <summary>
/// Reads a secret through the function it is given. In production that function is the vault client,
/// signed in with a managed identity. A secret that cannot be read stops the call: there is no fallback value.
/// </summary>
public sealed class VaultSecretSource(Func<string, string?> read) : ISecretSource
{
    public string Get(string name)
    {
        var value = read(name);
        if (string.IsNullOrEmpty(value))
            throw new InvalidOperationException($"'{name}' could not be read from the vault. Refusing to continue.");
        if (KnownKeys.IsExposed(value))   // moved, not replaced: the value is still known outside the vault
            throw new InvalidOperationException($"'{name}' holds a value that was once in source. Replace it. Refusing to continue.");
        return value;
    }
}

public sealed class HmacSha256Signer(ISecretSource secrets) : IRequestSigner
{
    public string Scheme => "hmac-sha256";

    public string Sign(string body) => Convert.ToHexString(HMACSHA256.HashData(
        Encoding.UTF8.GetBytes(secrets.Get("supplier-api-key")), Encoding.UTF8.GetBytes(body))).ToLowerInvariant();
}

public sealed class DenyByDefaultGate(ISecretSource secrets) : IWebhookGate
{
    // The answer starts as refused. Only a presented key that matches turns it into a yes.
    public bool Allows(string? presentedKey) =>
        !string.IsNullOrEmpty(presentedKey)
        && CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(presentedKey), Encoding.UTF8.GetBytes(secrets.Get("webhook-key")));
}
