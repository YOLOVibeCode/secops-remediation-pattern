using System.Net.Security;
using System.Security.Cryptography;
using System.Text;

namespace Acme.OrderDesk.Legacy;

// Ten more anti-patterns, as found, waiting for their turn through the pattern. Made-up values throughout.

public record Order(string Id, string OwnerId, decimal Total);

public class OrderLookup(IReadOnlyDictionary<string, Order> orders)
{
    // AP11 object-level authorization: any signed-in caller can read any order by guessing its id.
    public Order? Get(string callerId, string orderId) => orders.GetValueOrDefault(orderId);
}

public class PasswordStore
{
    // AP12 password storage: a fast hash with no salt. The same password always gives the same value.
    public string Hash(string password) => Convert.ToHexString(MD5.HashData(Encoding.UTF8.GetBytes(password)));
}

public class ResetTokens
{
    // AP13 randomness: reset tokens from a general-purpose generator, seeded from something guessable such as the clock.
    public string Next(int seed) => new Random(seed).Next(100000, 999999).ToString();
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

public class OrderPage
{
    // AP17 cross-site scripting: text from a customer is written into the page as markup.
    public string Greeting(string customerName) => "<p>Welcome back, " + customerName + "</p>";
}

public class Account
{
    public string DisplayName { get; set; } = "";
    public bool IsAdmin { get; set; }
}

public class ProfileUpdate
{
    // AP18 mass assignment: every field the caller sends is copied on, including the ones it should never set.
    public void Apply(Account account, IReadOnlyDictionary<string, string> posted)
    {
        foreach (var (name, value) in posted)
        {
            var property = typeof(Account).GetProperty(name);
            property?.SetValue(account, Convert.ChangeType(value, property.PropertyType));
        }
    }
}

public class ErrorPage
{
    // AP19 error handling: the caller is shown the exception, stack trace and all.
    public string Render(Exception error) => "Something went wrong: " + error;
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
