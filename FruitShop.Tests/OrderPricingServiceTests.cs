namespace FruitShop.Tests;

public class OrderPricingServiceTests
{
    private readonly OrderPricingService _sut = new();

    [Fact]
    public void CalculateTotal_EmptyOrder_ReturnsZero()
    {
        // Arrange
        var order = new Order();
        // Act
        var total = _sut.CalculateTotal(order);
        // Assert
        Assert.Equal(0m, total);
    }

    [Fact]
    public void CalculateTotal_SingleItem_ReturnsItemTotal()
    {
        // Arrange
        var order = new Order().Add(FruitCatalog.Apple, 3m);
        // Act
        var total = _sut.CalculateTotal(order);
        // Assert
        Assert.Equal(6.00m, total);
    }

    [Fact]
    public void CalculateTotal_MixedFruits_SumsAllItems()
    {
        // Arrange: 6.00 + 3.00 + 13.50
        var order = new Order()
            .Add(FruitCatalog.Apple, 3m)
            .Add(FruitCatalog.Banana, 10m)
            .Add(FruitCatalog.Cherry, 3m);
        // Act
        var total = _sut.CalculateTotal(order);
        // Assert
        Assert.Equal(22.50m, total);
    }

    [Fact]
    public void CalculateTotal_NullOrder_Throws()
    {
        // Arrange / Act
        Action act = () => _sut.CalculateTotal(null!);
        // Assert
        Assert.Throws<ArgumentNullException>(act);
    }

    [Fact]
    public void CalculateItemTotal_RoundsToTwoDecimals()
    {
        // Arrange: 0.3333 kg * $2 = 0.6666 -> 0.67
        var item = new OrderItem(FruitCatalog.Apple, 0.3333m);
        // Act
        var total = _sut.CalculateItemTotal(item);
        // Assert
        Assert.Equal(0.67m, total);
    }

    [Fact]
    public void CalculateItemTotal_MidpointRoundsAwayFromZero()
    {
        // Arrange: 0.0025 kg * $2 = 0.005 -> 0.01
        var item = new OrderItem(FruitCatalog.Apple, 0.0025m);
        // Act
        var total = _sut.CalculateItemTotal(item);
        // Assert
        Assert.Equal(0.01m, total);
    }

    [Fact]
    public void CalculateTotal_RoundsPerItemBeforeSumming()
    {
        // Arrange: each item 0.6666 -> 0.67; two items => 1.34 (not 1.33)
        var order = new Order()
            .Add(FruitCatalog.Apple, 0.3333m)
            .Add(FruitCatalog.Apple, 0.3333m);
        // Act
        var total = _sut.CalculateTotal(order);
        // Assert
        Assert.Equal(1.34m, total);
    }

    [Fact]
    public void CalculateItemTotal_InvalidQuantity_Throws()
    {
        // Arrange: fractional bananas
        var item = new OrderItem(FruitCatalog.Banana, 2.5m);
        // Act
        Action act = () => _sut.CalculateItemTotal(item);
        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(act);
    }
}
