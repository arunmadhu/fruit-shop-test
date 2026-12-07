namespace FruitShop.Tests;

public class PerVolumePricingTests
{
    [Fact]
    public void CalculatePrice_PositiveVolume_ReturnsPriceTimesVolume()
    {
        // Arrange
        var sut = new PerVolumePricing(8.00m);
        // Act
        var result = sut.CalculatePrice(2.5m);
        // Assert
        Assert.Equal(20.00m, result);
    }

    [Fact]
    public void CalculatePrice_Zero_ReturnsZero()
    {
        // Arrange
        var sut = new PerVolumePricing(8.00m);
        // Act
        var result = sut.CalculatePrice(0m);
        // Assert
        Assert.Equal(0m, result);
    }

    [Fact]
    public void CalculatePrice_Negative_Throws()
    {
        // Arrange
        var sut = new PerVolumePricing(8.00m);
        // Act
        Action act = () => sut.CalculatePrice(-0.1m);
        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(act);
    }
}
