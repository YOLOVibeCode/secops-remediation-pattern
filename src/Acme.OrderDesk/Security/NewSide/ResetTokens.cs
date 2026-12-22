using System.Buffers.Text;
using System.Security.Cryptography;

namespace Acme.OrderDesk.Security.NewSide;

public sealed class CryptoResetTokens : IResetTokens
{
    // 256 bits from the operating system's random source, written so that it can sit in a link.
    public string Next() => Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(32));
}
