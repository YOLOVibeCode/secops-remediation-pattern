using System.Security.Cryptography;
using System.Text;

namespace Acme.OrderDesk.Security.NewSide;

public sealed class DenyByDefaultGate(ISecretSource secrets) : IWebhookGate
{
    // The answer starts as refused. Only a presented key that matches turns it into a yes.
    public bool Allows(string? presentedKey) =>
        !string.IsNullOrEmpty(presentedKey)
        && CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(presentedKey), Encoding.UTF8.GetBytes(secrets.Get("webhook-key")));
}
