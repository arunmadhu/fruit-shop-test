namespace FruitShop;

/// <summary>A fruit is data: a name plus the pricing strategy used to price it.</summary>
public sealed record Fruit(string Name, IPricingStrategy Pricing);
