namespace FruitShop;

/// <summary>Strategy: calculates the price for a quantity (kg, items, litres...).</summary>
public interface IPricingStrategy
{
    decimal CalculatePrice(decimal quantity);
}
