using System.Text.Json;

namespace Acme.OrderDesk.Legacy;

// Everything in this file is "as found": seven anti-patterns still waiting for their turn through the pattern.
// Every value is a made-up placeholder. Nothing here is a real key, password, card or person.

public record PaymentRequest(string OrderId, string CardNumber, string SecurityCode, decimal Amount);
public record Customer(string Name, string Email, string Phone);
public interface ILog { void Info(string message); }
public interface IOutsideSummarizer { string Summarize(string text); }

public class OrderRepository
{
    // AP02 identity: a user name and password in a connection string, where a managed identity belongs.
    public const string ConnectionString =
        "Server=db.example.invalid;Database=Orders;User Id=app_user;Password=FAKE-PASSWORD-NOT-REAL;";

    // AP08 injection: SQL built by joining text.
    public string FindByCustomerSql(string customerName) =>
        "SELECT * FROM Orders WHERE CustomerName = '" + customerName + "'";
}

public class TerminalConfig
{
    // AP04 server-held credentials: the supplier credential is handed to every terminal that asks.
    public string ForTerminal(string supplierKey) =>
        JsonSerializer.Serialize(new { supplierUrl = "https://supplier.example.invalid", supplierKey });
}

public class PaymentLogger(ILog log)
{
    // AP06 card data and AP09 logging: the whole payment request goes to the log, card fields included.
    public void Record(PaymentRequest request) => log.Info("payment request: " + JsonSerializer.Serialize(request));
}

public class FeedbackService(IOutsideSummarizer summarizer)
{
    // AP07 personal data: contact details hard-coded as a default...
    public static readonly Customer Fallback = new("Sample Customer", "someone@example.invalid", "555-0100");

    // ...and name, email and phone sent to an outside service that nobody approved for them.
    public string Summarize(Customer? customer, string feedback)
    {
        var c = customer ?? Fallback;
        return summarizer.Summarize($"{c.Name} <{c.Email}> {c.Phone}: {feedback}");
    }
}

public class RefundApproval
{
    // AP10 fail closed: an error inside the permission check is swallowed, and the refund goes ahead.
    public bool MayRefund(Func<bool> permissionCheck)
    {
        try { if (!permissionCheck()) return false; }
        catch (Exception) { /* carry on */ }
        return true;
    }
}
