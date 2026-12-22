namespace Acme.OrderDesk.Security.OldSide;

public sealed class LegacyOrderReader(IReadOnlyDictionary<string, Order> orders) : IOrderReader
{
    // AP11 object-level authorization, as found: any signed-in caller can read any order by guessing its id.
    public Order? Get(string callerId, string orderId) => orders.GetValueOrDefault(orderId);
}
