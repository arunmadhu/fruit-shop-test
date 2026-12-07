namespace FruitShop;

public interface IOrderPricingService
{
    decimal CalculateItemTotal(OrderItem item);
    decimal CalculateTotal(Order order);
}

/// <summary>
/// Calculates order totals. Each item is priced by its fruit's strategy and
/// rounded to 2 decimals (away from zero); the order total is the sum of the rounded items.
/// </summary>
public sealed class OrderPricingService : IOrderPricingService
{
    public decimal CalculateItemTotal(OrderItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return Math.Round(item.Fruit.Pricing.CalculatePrice(item.Quantity), 2, MidpointRounding.AwayFromZero);
    }

    public decimal CalculateTotal(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);
        return order.Items.Sum(CalculateItemTotal);
    }
}
