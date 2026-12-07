namespace FruitShop;

/// <summary>Example of extending the system: price per litre.</summary>
public sealed class PerVolumePricing(decimal pricePerLitre) : IPricingStrategy
{
    public decimal CalculatePrice(decimal litres)
    {
        if (litres < 0) throw new ArgumentOutOfRangeException(nameof(litres), "Volume cannot be negative.");
        return litres * pricePerLitre;
    }
}
