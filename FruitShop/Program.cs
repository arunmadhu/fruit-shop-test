using System.Globalization;
using FruitShop;

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

IOrderPricingService pricing = new OrderPricingService();

var order = new Order()
    .Add(FruitCatalog.Apple, 3m)
    .Add(FruitCatalog.Banana, 10m)
    .Add(FruitCatalog.Cherry, 3m);

foreach (var item in order.Items)
    Console.WriteLine($"{item.Fruit.Name,-10} {item.Quantity,6} {"$" + pricing.CalculateItemTotal(item).ToString("F2"),10}");

Console.WriteLine($"{"Total",-10} {"",6} {"$" + pricing.CalculateTotal(order).ToString("F2"),10}");
