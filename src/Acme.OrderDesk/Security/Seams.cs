namespace Acme.OrderDesk.Security;

// The seams. Each is one small interface, so the old way and the new way can both stand behind it.

/// <summary>Where a credential comes from.</summary>
public interface ISecretSource { string Get(string name); }

/// <summary>Signs an outgoing request body. The scheme travels with the request so the receiver knows how to check it.</summary>
public interface IRequestSigner { string Scheme { get; } string Sign(string body); }

/// <summary>Decides whether an incoming webhook call may proceed.</summary>
public interface IWebhookGate { bool Allows(string? presentedKey); }
