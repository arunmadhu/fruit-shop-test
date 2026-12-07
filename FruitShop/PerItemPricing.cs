namespace FruitShop;

public sealed class PerItemPricing(decimal pricePerItem) : IPricingStrategy
{
    public decimal CalculatePrice(decimal items)
    {
        if (items < 0 || items != decimal.Truncate(items))
            throw new ArgumentOutOfRangeException(nameof(items), "Item count must be a non-negative whole number.");
        return items * pricePerItem;
    }
}
