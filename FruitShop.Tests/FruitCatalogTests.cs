namespace FruitShop.Tests;

public class FruitCatalogTests
{
    [Fact]
    public void Get_KnownName_ReturnsFruit()
    {
        // Arrange / Act
        var fruit = FruitCatalog.Get("Apple");
        // Assert
        Assert.Same(FruitCatalog.Apple, fruit);
    }

    [Fact]
    public void Get_DifferentCase_ReturnsFruit()
    {
        // Arrange / Act
        var fruit = FruitCatalog.Get("cherry");
        // Assert
        Assert.Same(FruitCatalog.Cherry, fruit);
    }

    [Fact]
    public void Get_UnknownName_Throws()
    {
        // Arrange / Act
        Action act = () => FruitCatalog.Get("Durian");
        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void Apple_Pricing_Is2DollarsPerKg()
    {
        // Arrange / Act
        var price = FruitCatalog.Apple.Pricing.CalculatePrice(1.5m);
        // Assert
        Assert.Equal(3.00m, price);
    }

    [Fact]
    public void Banana_Pricing_Is30CentsPerItem()
    {
        // Arrange / Act
        var price = FruitCatalog.Banana.Pricing.CalculatePrice(10m);
        // Assert
        Assert.Equal(3.00m, price);
    }

    [Theory]
    [InlineData(2, 10.00)]
    [InlineData(3, 13.50)]
    public void Cherry_Pricing_DiscountsOnlyAboveTwoKg(double kg, double expected)
    {
        // Arrange / Act
        var price = FruitCatalog.Cherry.Pricing.CalculatePrice((decimal)kg);
        // Assert
        Assert.Equal((decimal)expected, price);
    }
}
