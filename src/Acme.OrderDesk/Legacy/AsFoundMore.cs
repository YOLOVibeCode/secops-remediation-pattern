using System.Net.Security;
using System.Security.Cryptography;
using System.Text;

namespace Acme.OrderDesk.Legacy;

// Ten more anti-patterns, as found, waiting for their turn through the pattern. Made-up values throughout.

public class PasswordStore
{
    // AP12 password storage: a fast hash with no salt. The same password always gives the same value.
    public string Hash(string password) => Convert.ToHexString(MD5.HashData(Encoding.UTF8.GetBytes(password)));
}

public static class SupplierTransport
{
    // AP14 transport: every certificate is accepted, so anyone on the path can stand in for the supplier.
    public static bool AcceptCertificate(SslPolicyErrors errors) => true;

    public static HttpClientHandler Handler() =>
        new() { ServerCertificateCustomValidationCallback = (_, _, _, errors) => AcceptCertificate(errors) };
}

public class InvoiceFiles(string folder)
{
    // AP15 path traversal: the file name comes straight from the request.
    public string PathFor(string fileName) => Path.GetFullPath(Path.Combine(folder, fileName));
}

public class LinkPreview
{
    // AP16 server-side request forgery: the server fetches whatever address it is handed, internal ones included.
    public Uri Target(string url) => new(url);
}

public class GeocodingClient
{
    // AP21 known keys: the key from the vendor's quick-start guide, never replaced, and the same in every environment.
    // Anyone who has read the guide has it. (A made-up value, shaped like no real provider's key.)
    public const string ApiKey = "QUICKSTART-DEMO-KEY-0000";

    public string KeyFor(string environment) => ApiKey;
}

public class MessageReader
{
    // AP20 deserialization: the payload names the type to create, and the server creates it.
    public object? Read(string typeName) => Activator.CreateInstance(Type.GetType(typeName, throwOnError: true)!);
}
