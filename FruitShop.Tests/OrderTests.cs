namespace FruitShop.Tests;

public class OrderTests
{
    [Fact]
    public void Add_ReturnsSameOrderAndStoresItem()
    {
        // Arrange
        var order = new Order();
        // Act
        var returned = order.Add(FruitCatalog.Apple, 2m);
        // Assert
        Assert.Same(order, returned);
        var item = Assert.Single(order.Items);
        Assert.Equal(2m, item.Quantity);
        Assert.Same(FruitCatalog.Apple, item.Fruit);
    }

    [Fact]
    public void Add_NullFruit_Throws()
    {
        // Arrange
        var order = new Order();
        // Act
        Action act = () => order.Add(null!, 1m);
        // Assert
        Assert.Throws<ArgumentNullException>(act);
    }
}
