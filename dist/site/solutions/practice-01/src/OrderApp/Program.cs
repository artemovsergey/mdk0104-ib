using CatalogOrder;

if (args.Length != 3)
{
    Console.WriteLine("ERR args");
    return 3;
}

if (!OrderCalculator.TryParseQuantity(args[0], out int quantity))
{
    Console.WriteLine("ERR quantity");
    return 2;
}

if (!OrderCalculator.TryParsePrice(args[1], out decimal price))
{
    Console.WriteLine("ERR price");
    return 2;
}

decimal? discount = OrderCalculator.ParseDiscount(args[2]);
if (discount is null)
{
    Console.WriteLine("ERR discount");
    return 2;
}

decimal total = OrderCalculator.CalculateTotal(quantity, price, discount.Value);
Console.WriteLine($"OK {OrderCalculator.FormatTotal(total)}");
return 0;
