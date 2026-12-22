namespace Acme.OrderDesk;

// Data the application passes around, and the ports it uses to reach the outside.
// Seams are written in terms of these, so they live above both the application and the security code.

public record PaymentRequest(string OrderId, string CardNumber, string SecurityCode, decimal Amount);
public record Customer(string Name, string Email, string Phone);
public record Order(string Id, string OwnerId, decimal Total);

public class Account
{
    public string DisplayName { get; set; } = "";
    public bool IsAdmin { get; set; }
}

public interface ILog { void Info(string message); }
public interface IOutsideSummarizer { string Summarize(string text); }
