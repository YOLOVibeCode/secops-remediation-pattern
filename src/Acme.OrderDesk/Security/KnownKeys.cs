using System.Security.Cryptography;
using System.Text;

namespace Acme.OrderDesk.Security;

/// <summary>
/// SHA-256 fingerprints of every value that was ever written into source. A value on this list is known
/// outside the vault, so the new side refuses it wherever it comes from. The values themselves are not kept here.
/// </summary>
public static class KnownKeys
{
    private static readonly HashSet<string> Fingerprints =
    [
        "65763ab3ac74e9ee4d8b22a094fb4b7891b092da5e3133aa6ad7e5a6a41d4fb2",   // supplier value, as found in source
        "9f06bb6c49cb2b6aacb08b4b1b136956edc37ce7f6a862270420e541d0824f26",   // webhook value, as found in source
    ];

    public static bool IsExposed(string value) =>
        Fingerprints.Contains(Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value))).ToLowerInvariant());
}
