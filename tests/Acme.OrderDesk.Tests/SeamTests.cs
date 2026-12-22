using System.Security.Cryptography;
using System.Text;
using Acme.OrderDesk.Legacy;
using Acme.OrderDesk.Security;
using Acme.OrderDesk.Security.OldSide;

namespace Acme.OrderDesk.Tests;

/// <summary>
/// Keep tests hold on both sides of every seam: they are what must not break.
/// Change tests state the security property: red on the old side, green on the new one.
/// </summary>
public class SeamTests
{
    private const string Body = "{\"order\":\"A-1001\"}";

    // Stands in for the vault. Made-up values.
    private static readonly Func<string, string?> Vault = name => name switch
    {
        "supplier-api-key" => "vault-held-supplier-value",
        "webhook-key" => "vault-held-webhook-value",
        _ => null,
    };

    private static SwapSettings All(Side side) => new(side, side, side);
    private static ISecretSource Secrets(Side side) => Wiring.Secrets(All(side), Vault);
    private static WebhookEndpoint Endpoint(Side side) => new(Wiring.Gate(All(side), Secrets(side)));

    // ------------------------------------------------------------------ Keep
    [Theory, InlineData(Side.Legacy), InlineData(Side.Replacement)]
    public void Keep_the_receiver_accepts_what_the_signer_produces(Side side)
    {
        var secrets = Secrets(side);
        var (scheme, signature) = new SupplierClient(Wiring.Signer(All(side), secrets)).SignOrder(Body);

        Assert.True(Receiver.Accepts(scheme, Body, signature, secrets.Get("supplier-api-key")));
        Assert.False(Receiver.Accepts(scheme, Body + " ", signature, secrets.Get("supplier-api-key")), "a changed body must not verify");
    }

    [Theory, InlineData(Side.Legacy), InlineData(Side.Replacement)]
    public void Keep_a_call_with_the_right_key_is_processed(Side side)
    {
        var endpoint = Endpoint(side);

        Assert.Equal(200, endpoint.Handle(Secrets(side).Get("webhook-key"), "order shipped"));
        Assert.Equal(["order shipped"], endpoint.Processed);
    }

    [Theory, InlineData(Side.Legacy), InlineData(Side.Replacement)]
    public void Keep_a_call_with_a_wrong_key_is_refused(Side side)
    {
        var endpoint = Endpoint(side);

        Assert.Equal(401, endpoint.Handle("not-the-key", "order shipped"));
        Assert.Empty(endpoint.Processed);
    }

    [Fact]
    public void Keep_the_old_signer_still_produces_the_old_signature()
    {
        var signer = new LegacySha1Signer(new LegacySecretSource());

        Assert.Equal("693e4c5b965623c7c795a9f9c1562e537f6c31df", signer.Sign(Body));   // captured from the code as found
    }

    [Fact]
    public void Keep_with_no_switch_set_everything_runs_the_old_way()
    {
        Assert.Equal(All(Side.Legacy), SwapSettings.From(new Dictionary<string, string>()));
    }

    // ------------------------------------------------------------------ Change
    [Fact]
    public void Change_a_call_with_no_key_is_refused()
    {
        var endpoint = Endpoint(Side.Replacement);

        Assert.Equal(401, endpoint.Handle(null, "order shipped"));
        Assert.Equal(401, endpoint.Handle("", "order shipped"));
        Assert.Empty(endpoint.Processed);
    }

    [Fact]
    public void Change_the_signature_is_a_keyed_sha256_mac()
    {
        var signer = Wiring.Signer(All(Side.Replacement), Secrets(Side.Replacement));
        var expected = Convert.ToHexString(HMACSHA256.HashData(
            Encoding.UTF8.GetBytes("vault-held-supplier-value"), Encoding.UTF8.GetBytes(Body))).ToLowerInvariant();

        Assert.Equal("hmac-sha256", signer.Scheme);
        Assert.Equal(expected, signer.Sign(Body));
    }

    [Fact]
    public void Change_secrets_come_from_the_vault_and_a_missing_one_stops_the_call()
    {
        var secrets = Secrets(Side.Replacement);

        Assert.Equal("vault-held-supplier-value", secrets.Get("supplier-api-key"));
        Assert.Throws<InvalidOperationException>(() => secrets.Get("not-in-the-vault"));
    }

    [Fact]
    public void Change_a_key_that_was_ever_in_source_is_refused_even_from_the_vault()
    {
        var copied = new LegacySecretSource().Get("supplier-api-key");   // someone moved the old value instead of replacing it
        var secrets = Wiring.Secrets(All(Side.Replacement), _ => copied);

        Assert.Throws<InvalidOperationException>(() => secrets.Get("supplier-api-key"));
    }

    [Fact]
    public void Change_a_switch_value_that_is_not_understood_stops_the_application()
    {
        var config = new Dictionary<string, string> { ["Swap:Signing"] = "Replacment" };   // a typo

        Assert.Throws<InvalidOperationException>(() => SwapSettings.From(config));
    }

    // ------------------------------------------------------------------ The weakness, pinned so that its removal is visible
    [Fact]
    public void Weakness_the_old_gate_admits_a_call_with_no_key()
    {
        var endpoint = Endpoint(Side.Legacy);

        Assert.Equal(200, endpoint.Handle(null, "order shipped"));
    }
}

/// <summary>The other end of the wire: checks a signature the way the supplier would, for either scheme.</summary>
internal static class Receiver
{
    public static bool Accepts(string scheme, string body, string signature, string sharedValue) => scheme switch
    {
        "sha1-prefix" => signature == Hex(SHA1.HashData(Encoding.UTF8.GetBytes(sharedValue + body))),
        "hmac-sha256" => signature == Hex(HMACSHA256.HashData(Encoding.UTF8.GetBytes(sharedValue), Encoding.UTF8.GetBytes(body))),
        _ => false,
    };

    private static string Hex(byte[] bytes) => Convert.ToHexString(bytes).ToLowerInvariant();
}
