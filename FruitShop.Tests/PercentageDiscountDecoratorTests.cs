namespace FruitShop.Tests;

public class PercentageDiscountDecoratorTests
{
    [Theory]
    [InlineData(1, 5.00)]   // below threshold
    [InlineData(2, 10.00)]  // exactly at threshold: "more than 2kg" => no discount
    [InlineData(3, 13.50)]  // above threshold: 15.00 - 10%
    public void CalculatePrice_AroundThreshold_AppliesDiscountOnlyAbove(double kg, double expected)
    {
        // Arrange
        var sut = new PercentageDiscountDecorator(new PerKgPricing(5.00m), 2m, 10m);
        // Act
        var result = sut.CalculatePrice((decimal)kg);
        // Assert
        Assert.Equal((decimal)expected, result);
    }

    [Fact]
    public void CalculatePrice_InnerThrows_PropagatesException()
    {
        // Arrange
        var sut = new PercentageDiscountDecorator(new PerKgPricing(5.00m), 2m, 10m);
        // Act
        Action act = () => sut.CalculatePrice(-1m);
        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(act);
    }

    [Fact]
    public void CalculatePrice_StackedDecorators_AppliesBothDiscounts()
    {
        // Arrange: 100 base, 10% off, then a further 50% off
        var inner = new PercentageDiscountDecorator(new PerItemPricing(10m), 5m, 10m);
        var sut = new PercentageDiscountDecorator(inner, 5m, 50m);
        // Act
        var result = sut.CalculatePrice(10m);
        // Assert: 100 * 0.9 * 0.5
        Assert.Equal(45.00m, result);
    }

    [Fact]
    public void CalculatePrice_WrapsPerVolumePricing_Works()
    {
        // Arrange
        var sut = new PercentageDiscountDecorator(new PerVolumePricing(8m), 5m, 10m);
        // Act
        var result = sut.CalculatePrice(10m);
        // Assert
        Assert.Equal(72.00m, result);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void Constructor_InvalidPercent_Throws(double percent)
    {
        // Arrange
        var inner = new PerKgPricing(1m);
        // Act
        Action act = () => _ = new PercentageDiscountDecorator(inner, 2m, (decimal)percent);
        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(act);
    }

    [Fact]
    public void Constructor_NullInner_Throws()
    {
        // Arrange / Act
        Action act = () => _ = new PercentageDiscountDecorator(null!, 2m, 10m);
        // Assert
        Assert.Throws<ArgumentNullException>(act);
    }
}
