namespace FruitShop;

/// <summary>
/// Decorator: wraps any strategy and applies a percentage discount when the
/// quantity is strictly greater than the threshold.
/// </summary>
public sealed class PercentageDiscountDecorator : IPricingStrategy
{
    private readonly IPricingStrategy _inner;
    private readonly decimal _threshold;
    private readonly decimal _percent;

    public PercentageDiscountDecorator(IPricingStrategy inner, decimal threshold, decimal percent)
    {
        ArgumentNullException.ThrowIfNull(inner);
        if (percent is < 0 or > 100)
            throw new ArgumentOutOfRangeException(nameof(percent), "Percent must be between 0 and 100.");
        _inner = inner;
        _threshold = threshold;
        _percent = percent;
    }

    public decimal CalculatePrice(decimal quantity)
    {
        var price = _inner.CalculatePrice(quantity);
        return quantity > _threshold ? price * (1 - _percent / 100m) : price;
    }
}
