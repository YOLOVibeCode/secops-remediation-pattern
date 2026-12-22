namespace Acme.OrderDesk.Security.OldSide;

public sealed class LegacyGreeter : IGreeter
{
    // AP17 cross-site scripting, as found: text from a customer is written into the page as markup.
    public string Greeting(string customerName) => "<p>Welcome back, " + customerName + "</p>";
}
