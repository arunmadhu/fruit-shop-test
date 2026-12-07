namespace FruitShop.Tests;

public class PerItemPricingTests
{
    [Fact]
    public void CalculatePrice_WholeItems_ReturnsPriceTimesCount()
    {
        // Arrange
        var sut = new PerItemPricing(0.30m);
        // Act
        var result = sut.CalculatePrice(10m);
        // Assert
        Assert.Equal(3.00m, result);
    }

    [Fact]
    public void CalculatePrice_Zero_ReturnsZero()
    {
        // Arrange
        var sut = new PerItemPricing(0.30m);
        // Act
        var result = sut.CalculatePrice(0m);
        // Assert
        Assert.Equal(0m, result);
    }

    [Theory]
    [InlineData(2.5)]
    [InlineData(-1)]
    public void CalculatePrice_FractionalOrNegative_Throws(double items)
    {
        // Arrange
        var sut = new PerItemPricing(0.30m);
        // Act
        Action act = () => sut.CalculatePrice((decimal)items);
        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(act);
    }
}
