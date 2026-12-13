using System.Globalization;

namespace CatalogOrder;

/// <summary>
/// Стартовый код практики: методы объявлены, реализация не написана.
/// Скопируйте файл поверх src/CatalogOrder/OrderCalculator.cs, чтобы увидеть
/// красные тесты до выполнения шагов.
/// </summary>
public static class OrderCalculator
{
    public const int MaxQuantity = 1000;

    public static bool TryParseQuantity(string? text, out int quantity)
    {
        // TODO: разобрать целое число и проверить диапазон 1..1000.
        quantity = 0;
        return false;
    }

    public static bool TryParsePrice(string? text, out decimal price)
    {
        // TODO: разобрать неотрицательное число с точкой.
        price = 0m;
        return false;
    }

    public static decimal? ParseDiscount(string? text)
    {
        // TODO: вернуть число 0..100 или null при ошибке.
        return null;
    }

    public static decimal CalculateTotal(
        int quantity, decimal unitPrice, decimal discountPercent)
    {
        // TODO: посчитать сумму со скидкой и округлить до копеек.
        return 0m;
    }

    public static int AddQuantities(int first, int second)
    {
        // TODO: сложить с проверкой переполнения.
        return 0;
    }

    public static string FormatTotal(decimal total)
    {
        // TODO: вернуть сумму с двумя знаками после точки.
        return string.Empty;
    }
}
