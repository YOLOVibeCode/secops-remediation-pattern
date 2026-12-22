namespace Acme.OrderDesk.Security.NewSide;

public sealed class NamedFieldsProfileUpdates : IProfileUpdates
{
    // The caller can set the fields written here and no others. To allow another field, write it here and test it.
    public void Apply(Account account, IReadOnlyDictionary<string, string> posted)
    {
        if (posted.TryGetValue(nameof(Account.DisplayName), out var displayName)) account.DisplayName = displayName;
    }
}
