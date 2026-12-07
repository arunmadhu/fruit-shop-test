# Fruit Shop Pricing

A small C# (.NET 8) console app that prices fruit orders, with xUnit tests.

## Run

```bash
dotnet run --project FruitShop
dotnet test
```

Expected output:

```
Apple           3      $6.00
Banana         10      $3.00
Cherry          3     $13.50
Total                 $22.50
```

## Design decisions

- **Fruits are data, not classes.** A `Fruit` is a name plus an `IPricingStrategy`. Apple, Banana and Cherry are instances registered in `FruitCatalog`, so adding a fruit needs no new class.
- **`decimal` for money**, never `double`, to avoid binary floating-point errors.
- **Rounding policy:** each order item is rounded to 2 decimals (`MidpointRounding.AwayFromZero`) and the order total is the sum of the rounded items, so the printed items always add up to the printed total.
- **Calculation is separated from data and output.** `Order` only holds items. `OrderPricingService` (behind `IOrderPricingService`) does the calculation. `Program.cs` only prints.
- **Quantity is a plain `decimal`** (kg, item count or litres depending on the strategy). `PerItemPricing` rejects fractional counts. Trade-off: the type system cannot stop "3 litres of Apple" (see Assumptions).

## Patterns used

- **Strategy** (`IPricingStrategy`: `PerKgPricing`, `PerItemPricing`, `PerVolumePricing`). Pricing models are interchangeable, and a fruit picks one without any `if/switch` on a pricing type. New models do not modify existing code (Open/Closed).
- **Decorator** (`PercentageDiscountDecorator`). A discount wraps any strategy and itself implements `IPricingStrategy`, so discounts compose and stack without a class for every combination (e.g. "Cherry = per kg + 10% over 2kg").

## Extending

| Need | How |
|---|---|
| New fruit | Add a `Fruit` to `FruitCatalog` and to its lookup array. |
| New pricing model | Implement `IPricingStrategy` (e.g. `PerVolumePricing`) and use it in a `Fruit`. |
| New discount (seasonal, buy-2-get-1-free) | New decorator implementing `IPricingStrategy`; wrap it around any strategy. |
| Order-level discount (e.g. 5% off over $50) | Add it in `OrderPricingService.CalculateTotal`, or introduce an `IOrderDiscount` the service applies. |

## Assumptions

- A discount applies when the quantity is **strictly greater** than the threshold ("more than 2kg"; exactly 2kg is not discounted).
- Quantities are validated per strategy (non-negative; whole numbers for per-item).
- Units are not tracked by the type system. Ordering a quantity in the "wrong" unit for a fruit is the caller's responsibility. A `Unit` enum validated by each strategy would be the next step.

## Tests

xUnit with Arrange/Act/Assert. Covers each pricing strategy, the discount decorator (below, at and above the threshold, stacking, invalid input), the catalog, `Order`, and `OrderPricingService` (empty, single, mixed order totals, rounding).
