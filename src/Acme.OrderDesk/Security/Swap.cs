using Acme.OrderDesk.Security.NewSide;
using Acme.OrderDesk.Security.OldSide;

namespace Acme.OrderDesk.Security;

public enum Side { Legacy, Replacement }

/// <summary>One member for each control that has been through the pattern. Each has its own switch, named Swap:{member}.</summary>
public enum Control { Secrets, Signing, WebhookGate }

/// <summary>Which side of each seam is live. One switch per control, read from configuration.</summary>
public sealed class SwapSettings
{
    private const string Prefix = "Swap:";
    private readonly IReadOnlyDictionary<Control, Side> sides;

    private SwapSettings(IReadOnlyDictionary<Control, Side> sides) => this.sides = sides;

    public Side this[Control control] => sides[control];

    public static SwapSettings All(Side side) => new(Enum.GetValues<Control>().ToDictionary(c => c, _ => side));

    public static SwapSettings From(IReadOnlyDictionary<string, string> config) =>
        new(Enum.GetValues<Control>().ToDictionary(c => c, c => Read(config, Prefix + c)));

    // A missing switch means the old way: nothing changes until someone says so.
    // A value that is not understood stops the application: a typo must not choose a side.
    private static Side Read(IReadOnlyDictionary<string, string> config, string name) =>
        !config.TryGetValue(name, out var text) ? Side.Legacy
        : Enum.TryParse<Side>(text, ignoreCase: true, out var side) && Enum.IsDefined(side) ? side
        : throw new InvalidOperationException($"{name} must be Legacy or Replacement, not '{text}'.");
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
}
