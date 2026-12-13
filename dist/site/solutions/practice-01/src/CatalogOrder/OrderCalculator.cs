using System.Globalization;

namespace CatalogOrder;

/// <summary>
/// Расчёт заказа: разбор строк, денежная арифметика и защита от переполнения.
/// </summary>
public static class OrderCalculator
{
    public const int MaxQuantity = 1000;

    public static bool TryParseQuantity(string? text, out int quantity)
    {
        bool parsed = int.TryParse(
            text,
            NumberStyles.AllowLeadingSign,
            CultureInfo.InvariantCulture,
            out quantity);

        return parsed && quantity is >= 1 and <= MaxQuantity;
    }

    public static bool TryParsePrice(string? text, out decimal price)
    {
        bool parsed = decimal.TryParse(
            text,
            NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture,
            out price);

        return parsed && price >= 0m;
    }

    public static decimal? ParseDiscount(string? text)
    {
        bool parsed = decimal.TryParse(
            text,
            NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture,
            out decimal discount);

        if (!parsed || discount < 0m || discount > 100m)
        {
            return null;
        }

        return discount;
    }

    public static decimal CalculateTotal(
        int quantity, decimal unitPrice, decimal discountPercent)
    {
        if (quantity is < 1 or > MaxQuantity)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity));
        }

        if (unitPrice < 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(unitPrice));
        }

        if (discountPercent is < 0m or > 100m)
        {
            throw new ArgumentOutOfRangeException(nameof(discountPercent));
        }

        decimal gross = quantity * unitPrice;
        decimal total = gross * (100m - discountPercent) / 100m;

        return Math.Round(total, 2, MidpointRounding.AwayFromZero);
    }

    public static int AddQuantities(int first, int second)
    {
        return checked(first + second);
    }

    public static string FormatTotal(decimal total)
    {
        return total.ToString("0.00", CultureInfo.InvariantCulture);
    }
}
