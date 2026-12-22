using Acme.OrderDesk.Security.NewSide;
using Acme.OrderDesk.Security.OldSide;

namespace Acme.OrderDesk.Security;

public enum Side { Legacy, Replacement }

/// <summary>One member for each control that has been through the pattern. Each has its own switch, named Swap:{member}.</summary>
public enum Control { Secrets, Signing, WebhookGate, RefundApproval, OrderAccess, ResetTokens, Greeting, ProfileUpdates, ErrorPages }

/// <summary>Which side of each seam is live. One switch per control, read from configuration.</summary>
public sealed class SwapSettings
{
    private const string Prefix = "Swap:";
    private readonly IReadOnlyDictionary<Control, Side> sides;

    private SwapSettings(IReadOnlyDictionary<Control, Side> sides) => this.sides = sides;

    public Side this[Control control] => sides[control];

    public static SwapSettings All(Side side) => new(Enum.GetValues<Control>().ToDictionary(c => c, _ => side));

    // A missing switch means the old way: nothing changes until someone says so.
    // Anything that is not understood stops the application, a name as much as a value:
    // a typo must not choose a side, and must not leave a control on the old side unnoticed.
    public static SwapSettings From(IReadOnlyDictionary<string, string> config)
    {
        var sides = Enum.GetValues<Control>().ToDictionary(c => c, _ => Side.Legacy);
        foreach (var (name, text) in config.Where(entry => entry.Key.StartsWith(Prefix, StringComparison.OrdinalIgnoreCase)))
        {
            var control = Named<Control>(name[Prefix.Length..])
                ?? throw new InvalidOperationException($"{name} does not name a control.");
            sides[control] = Named<Side>(text)
                ?? throw new InvalidOperationException($"{name} must be Legacy or Replacement, not '{text}'.");
        }
        return new(sides);
    }

    // Exact names only. A number such as "1" is not a name.
    private static T? Named<T>(string text) where T : struct, Enum =>
        Enum.GetNames<T>().Where(n => n.Equals(text, StringComparison.OrdinalIgnoreCase)).Select(Enum.Parse<T>).Cast<T?>().FirstOrDefault();
}

/// <summary>The only place that knows both sides exist. There is no fallback from one side to the other at run time.</summary>
public static class Wiring
{
    public static ISecretSource Secrets(SwapSettings swap, Func<string, string?> vault) =>
        swap[Control.Secrets] == Side.Replacement ? new VaultSecretSource(vault) : new LegacySecretSource();

    public static IRequestSigner Signer(SwapSettings swap, ISecretSource secrets) =>
        swap[Control.Signing] == Side.Replacement ? new HmacSha256Signer(secrets) : new LegacySha1Signer(secrets);

    public static IWebhookGate Gate(SwapSettings swap, ISecretSource secrets) =>
        swap[Control.WebhookGate] == Side.Replacement ? new DenyByDefaultGate(secrets) : new LegacyWebhookGate(secrets);

    public static IRefundApproval RefundApproval(SwapSettings swap) =>
        swap[Control.RefundApproval] == Side.Replacement ? new FailClosedRefundApproval() : new LegacyRefundApproval();

    public static IOrderReader OrderReader(SwapSettings swap, IReadOnlyDictionary<string, Order> orders) =>
        swap[Control.OrderAccess] == Side.Replacement ? new OwnerOnlyOrderReader(orders) : new LegacyOrderReader(orders);

    /// <summary>The seed is for the old side only. The new side has no use for one.</summary>
    public static IResetTokens ResetTokens(SwapSettings swap, Func<int> legacySeed) =>
        swap[Control.ResetTokens] == Side.Replacement ? new CryptoResetTokens() : new LegacyResetTokens(legacySeed);

    public static IGreeter Greeter(SwapSettings swap) =>
        swap[Control.Greeting] == Side.Replacement ? new EncodingGreeter() : new LegacyGreeter();

    public static IProfileUpdates ProfileUpdates(SwapSettings swap) =>
        swap[Control.ProfileUpdates] == Side.Replacement ? new NamedFieldsProfileUpdates() : new LegacyProfileUpdates();

    public static IErrorPages ErrorPages(SwapSettings swap, ILog log, Func<string>? newReference = null) =>
        swap[Control.ErrorPages] != Side.Replacement ? new LegacyErrorPages()
        : newReference is null ? new ReferenceIdErrorPages(log) : new ReferenceIdErrorPages(log, newReference);
}
