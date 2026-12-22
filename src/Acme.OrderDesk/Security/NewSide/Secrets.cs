namespace Acme.OrderDesk.Security.NewSide;

/// <summary>
/// Reads a secret through the function it is given. In production that function is the vault client,
/// signed in with a managed identity. A secret that cannot be read stops the call: there is no fallback value.
/// </summary>
public sealed class VaultSecretSource(Func<string, string?> read) : ISecretSource
{
    public string Get(string name)
    {
        var value = read(name);
        if (string.IsNullOrEmpty(value))
            throw new InvalidOperationException($"'{name}' could not be read from the vault. Refusing to continue.");
        if (KnownKeys.IsExposed(value))   // moved, not replaced: the value is still known outside the vault
            throw new InvalidOperationException($"'{name}' holds a value that was once in source. Replace it. Refusing to continue.");
        return value;
    }
}
