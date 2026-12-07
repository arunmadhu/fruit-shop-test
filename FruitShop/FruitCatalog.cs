namespace FruitShop;

public static class FruitCatalog
{
    public static readonly Fruit Apple =
        new("Apple", new PerKgPricing(2.00m));

    public static readonly Fruit Banana =
        new("Banana", new PerItemPricing(0.30m));

    public static readonly Fruit Cherry =
        new("Cherry", new PercentageDiscountDecorator(
            new PerKgPricing(5.00m), threshold: 2m, percent: 10m));

    private static readonly Dictionary<string, Fruit> All =
        new[] { Apple, Banana, Cherry }
            .ToDictionary(f => f.Name, StringComparer.OrdinalIgnoreCase);

    public static Fruit Get(string name) =>
        All.TryGetValue(name, out var fruit)
            ? fruit
            : throw new ArgumentException($"Unknown fruit '{name}'.", nameof(name));
}
