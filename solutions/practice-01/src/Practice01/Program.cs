using System.Globalization;
using Practice01;

CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");

Console.WriteLine("Значения по умолчанию");
int count = default;
decimal amount = default;
string? name = default;
Console.WriteLine($"int: {count}, decimal: {amount}");
Console.WriteLine($"string: {name ?? "null"}");

Console.WriteLine();
Console.WriteLine("Явные преобразования");
double length = 19.75;
int truncated = (int)length;
char letter = 'A';
int code = letter;
Console.WriteLine($"19.75 -> {truncated}, 'A' -> {code}");

Console.WriteLine();
Console.WriteLine("Разбор целых чисел");
foreach (string input in new[] { "42", "-7", "4,2", "abc" })
{
    bool ok = Converters.TryParseInt(input, out int value);
    Console.WriteLine($"{input,-6} -> {ok}, value = {value}");
}

Console.WriteLine();
Console.WriteLine("Одна сумма в разных культурах");
Console.WriteLine(
    $"ru-RU: {Converters.ParseMoney("1234,50", "ru-RU")}");
Console.WriteLine(
    $"en-US: {Converters.ParseMoney("3,14", "en-US")}");

Console.WriteLine();
Console.WriteLine("Форматирование 1234,5");
Console.WriteLine(
    $"ru-RU: {Converters.FormatMoney(1234.5m, "ru-RU")}");
Console.WriteLine(
    $"en-US: {Converters.FormatMoney(1234.5m, "en-US")}");

Console.WriteLine();
Console.WriteLine("Переполнение int");
int max = int.MaxValue;
Console.WriteLine($"unchecked: {unchecked(max + 1)}");
try
{
    Console.WriteLine(Converters.AddChecked(max, 1));
}
catch (OverflowException error)
{
    Console.WriteLine($"checked: {error.GetType().Name}");
}

Console.WriteLine();
Console.WriteLine("Скидка");
decimal price = 1500m;
decimal? discount = Converters.Discount(price, "STUDENT");
string discountText = discount.HasValue
    ? Converters.FormatMoney(discount.Value, "ru-RU")
    : "нет";
Console.WriteLine($"скидка: {discountText}");
decimal? noCode = Converters.Discount(price, null);
Console.WriteLine($"без кода: {noCode?.ToString() ?? "нет"}");

Console.WriteLine();
OrderLine line = OrderLine.Parse("Кофе;3;129,90", "ru-RU");
Console.WriteLine(
    $"{line.Name}: {line.Quantity} x {line.Price} = {line.Total}");
