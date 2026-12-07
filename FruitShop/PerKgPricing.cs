namespace FruitShop;

public sealed class PerKgPricing(decimal pricePerKg) : IPricingStrategy
{
    public decimal CalculatePrice(decimal kg)
    {
        if (kg < 0) throw new ArgumentOutOfRangeException(nameof(kg), "Weight cannot be negative.");
        return kg * pricePerKg;
    }
}
