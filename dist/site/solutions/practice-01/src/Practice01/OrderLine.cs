using System.Globalization;

namespace Practice01;

public sealed record OrderLine(string Name, int Quantity, decimal Price)
{
    public decimal Total => Quantity * Price;

    public static OrderLine Parse(string line, string cultureName)
    {
        string[] parts = line.Split(';');
        if (parts.Length != 3)
        {
            throw new FormatException(
                "Ожидается три поля: имя;количество;цена");
        }

        CultureInfo culture = CultureInfo.GetCultureInfo(cultureName);
        string name = parts[0].Trim();
        int quantity = int.Parse(parts[1], CultureInfo.InvariantCulture);
        decimal price = decimal.Parse(
            parts[2],
            NumberStyles.Number,
            culture);
        return new OrderLine(name, quantity, price);
    }
}
