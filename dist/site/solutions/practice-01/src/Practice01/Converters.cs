using System.Globalization;

namespace Practice01;

public static class Converters
{
    public static bool TryParseInt(string? text, out int value)
    {
        return int.TryParse(
            text,
            NumberStyles.Integer,
            CultureInfo.InvariantCulture,
            out value);
    }

    public static decimal ParseMoney(string text, string cultureName)
    {
        CultureInfo culture = CultureInfo.GetCultureInfo(cultureName);
        return decimal.Parse(text, NumberStyles.Number, culture);
    }

    public static string FormatMoney(decimal amount, string cultureName)
    {
        CultureInfo culture = CultureInfo.GetCultureInfo(cultureName);
        return amount.ToString("N2", culture);
    }

    public static int AddChecked(int left, int right)
    {
        return checked(left + right);
    }

    public static decimal? Discount(decimal price, string? promoCode)
    {
        if (string.IsNullOrEmpty(promoCode))
        {
            return null;
        }

        return promoCode switch
        {
            "STUDENT" => price * 0.10m,
            "TEACHER" => price * 0.20m,
            _ => throw new ArgumentOutOfRangeException(nameof(promoCode)),
        };
    }
}
