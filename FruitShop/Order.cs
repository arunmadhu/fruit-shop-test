namespace FruitShop;

public sealed record OrderItem(Fruit Fruit, decimal Quantity);

/// <summary>Plain data holder. Pricing is done by <see cref="IOrderPricingService"/>.</summary>
public sealed class Order
{
    private readonly List<OrderItem> _items = [];

    public IReadOnlyList<OrderItem> Items => _items;

    public Order Add(Fruit fruit, decimal quantity)
    {
        ArgumentNullException.ThrowIfNull(fruit);
        _items.Add(new OrderItem(fruit, quantity));
        return this;
    }
}
