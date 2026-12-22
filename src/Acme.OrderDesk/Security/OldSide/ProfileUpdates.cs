namespace Acme.OrderDesk.Security.OldSide;

public sealed class LegacyProfileUpdates : IProfileUpdates
{
    // AP18 mass assignment, as found: every field the caller sends is copied on, including the ones it should never set.
    public void Apply(Account account, IReadOnlyDictionary<string, string> posted)
    {
        foreach (var (name, value) in posted)
        {
            var property = typeof(Account).GetProperty(name);
            property?.SetValue(account, Convert.ChangeType(value, property.PropertyType));
        }
    }
}
