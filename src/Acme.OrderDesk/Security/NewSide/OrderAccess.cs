namespace Acme.OrderDesk.Security.NewSide;

public sealed class OwnerOnlyOrderReader(IReadOnlyDictionary<string, Order> orders) : IOrderReader
{
    // An order goes to its owner. Someone else, and a caller with no name, get the answer an unknown id gets.
    public Order? Get(string callerId, string orderId) =>
        !string.IsNullOrEmpty(callerId) && orders.TryGetValue(orderId, out var order) && order.OwnerId == callerId ? order : null;
}
