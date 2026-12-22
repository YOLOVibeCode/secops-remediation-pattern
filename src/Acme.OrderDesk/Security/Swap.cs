using Acme.OrderDesk.Security.NewSide;
using Acme.OrderDesk.Security.OldSide;

namespace Acme.OrderDesk.Security;

public enum Side { Legacy, Replacement }

/// <summary>Which side of each seam is live. One switch per control, read from configuration.</summary>
public sealed record SwapSettings(Side Secrets, Side Signing, Side WebhookGate)
{
    public static SwapSettings From(IReadOnlyDictionary<string, string> config) => new(
        Read(config, "Swap:Secrets"), Read(config, "Swap:Signing"), Read(config, "Swap:WebhookGate"));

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
        swap.Secrets == Side.Replacement ? new VaultSecretSource(vault) : new LegacySecretSource();

    public static IRequestSigner Signer(SwapSettings swap, ISecretSource secrets) =>
        swap.Signing == Side.Replacement ? new HmacSha256Signer(secrets) : new LegacySha1Signer(secrets);

    public static IWebhookGate Gate(SwapSettings swap, ISecretSource secrets) =>
        swap.WebhookGate == Side.Replacement ? new DenyByDefaultGate(secrets) : new LegacyWebhookGate(secrets);
}
