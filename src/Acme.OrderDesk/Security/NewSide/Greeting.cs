using System.Text.Encodings.Web;

namespace Acme.OrderDesk.Security.NewSide;

public sealed class EncodingGreeter : IGreeter
{
    // The name goes through the HTML encoder, so it can only ever be text.
    public string Greeting(string customerName) => $"<p>Welcome back, {HtmlEncoder.Default.Encode(customerName)}</p>";
}
