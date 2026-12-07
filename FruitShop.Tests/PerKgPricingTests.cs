namespace FruitShop.Tests;

public class PerKgPricingTests
{
    [Fact]
    public void CalculatePrice_PositiveWeight_ReturnsPriceTimesWeight()
    {
        // Arrange
        var sut = new PerKgPricing(2.00m);
        // Act
        var result = sut.CalculatePrice(2.5m);
        // Assert
        Assert.Equal(5.00m, result);
    }

    [Fact]
    public void CalculatePrice_Zero_ReturnsZero()
    {
        // Arrange
        var sut = new PerKgPricing(2.00m);
        // Act
        var result = sut.CalculatePrice(0m);
        // Assert
        Assert.Equal(0m, result);
    }

    [Fact]
    public void CalculatePrice_Negative_Throws()
    {
        // Arrange
        var sut = new PerKgPricing(2.00m);
        // Act
        Action act = () => sut.CalculatePrice(-1m);
        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(act);
    }
}
