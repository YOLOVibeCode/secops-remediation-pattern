namespace Acme.OrderDesk.Security;

// The seams. Each is one small interface, so the old way and the new way can both stand behind it.

/// <summary>Where a credential comes from.</summary>
public interface ISecretSource { string Get(string name); }

/// <summary>Signs an outgoing request body. The scheme travels with the request so the receiver knows how to check it.</summary>
public interface IRequestSigner { string Scheme { get; } string Sign(string body); }

/// <summary>Decides whether an incoming webhook call may proceed.</summary>
public interface IWebhookGate { bool Allows(string? presentedKey); }

/// <summary>Decides whether a refund may go ahead, given the permission check that guards it.</summary>
public interface IRefundApproval { bool MayRefund(Func<bool> permissionCheck); }

/// <summary>Returns an order only to a caller who may see it.</summary>
public interface IOrderReader { Order? Get(string callerId, string orderId); }

/// <summary>Hands out a token for a password-reset link.</summary>
public interface IResetTokens { string Next(); }

/// <summary>The greeting for a customer, ready to put in a page.</summary>
public interface IGreeter { string Greeting(string customerName); }

/// <summary>Applies what a caller posted to an account.</summary>
public interface IProfileUpdates { void Apply(Account account, IReadOnlyDictionary<string, string> posted); }

/// <summary>What the caller is shown when something goes wrong.</summary>
public interface IErrorPages { string Render(Exception error); }
