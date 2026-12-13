using System.Globalization;
using CatalogOrder;

namespace CatalogOrder.Tests;

public class OrderCalculatorTests
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    [Theory]
    [InlineData("1", 1)]
    [InlineData("42", 42)]
    [InlineData("1000", 1000)]
    public void TryParseQuantity_accepts_valid(string text, int expected)
    {
        bool ok = OrderCalculator.TryParseQuantity(text, out int actual);

        Assert.True(ok);
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("1001")]
    [InlineData("-3")]
    [InlineData("2.5")]
    [InlineData("много")]
    [InlineData("")]
    [InlineData(null)]
    public void TryParseQuantity_rejects_invalid(string? text)
    {
        Assert.False(OrderCalculator.TryParseQuantity(text, out _));
    }

    [Theory]
    [InlineData("0", "0")]
    [InlineData("199.90", "199.90")]
    [InlineData("1250.5", "1250.5")]
    public void TryParsePrice_accepts_valid(string text, string expected)
    {
        bool ok = OrderCalculator.TryParsePrice(text, out decimal actual);

        Assert.True(ok);
        Assert.Equal(decimal.Parse(expected, Inv), actual);
    }

    [Theory]
    [InlineData("-1")]
    [InlineData("1,5")]
    [InlineData("abc")]
    [InlineData("")]
    public void TryParsePrice_rejects_invalid(string text)
    {
        Assert.False(OrderCalculator.TryParsePrice(text, out _));
    }

    [Theory]
    [InlineData("0", "0")]
    [InlineData("12.5", "12.5")]
    [InlineData("100", "100")]
    public void ParseDiscount_returns_value(string text, string expected)
    {
        Assert.Equal(decimal.Parse(expected, Inv), OrderCalculator.ParseDiscount(text));
    }

    [Theory]
    [InlineData("-1")]
    [InlineData("100.01")]
    [InlineData("abc")]
    [InlineData("")]
    [InlineData(null)]
    public void ParseDiscount_returns_null_for_invalid(string? text)
    {
        Assert.Null(OrderCalculator.ParseDiscount(text));
    }

    [Theory]
    [InlineData(3, "199.90", "10", "539.73")]
    [InlineData(1, "10.005", "0", "10.01")]
    [InlineData(2, "100", "50", "100.00")]
    public void CalculateTotal_applies_discount_and_rounds(
        int quantity, string price, string discount, string expected)
    {
        decimal total = OrderCalculator.CalculateTotal(
            quantity,
            decimal.Parse(price, Inv),
            decimal.Parse(discount, Inv));

        Assert.Equal(decimal.Parse(expected, Inv), total);
    }

    [Theory]
    [InlineData(0, "10", "0")]
    [InlineData(1001, "10", "0")]
    [InlineData(1, "-1", "0")]
    [InlineData(1, "10", "101")]
    public void CalculateTotal_rejects_out_of_range(
        int quantity, string price, string discount)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            OrderCalculator.CalculateTotal(
                quantity,
                decimal.Parse(price, Inv),
                decimal.Parse(discount, Inv)));
    }

    [Fact]
    public void AddQuantities_sums_values()
    {
        Assert.Equal(5, OrderCalculator.AddQuantities(2, 3));
    }

    [Fact]
    public void AddQuantities_throws_on_overflow()
    {
        Assert.Throws<OverflowException>(() =>
            OrderCalculator.AddQuantities(int.MaxValue, 1));
    }

    [Theory]
    [InlineData("1234.5", "1234.50")]
    [InlineData("0", "0.00")]
    public void FormatTotal_uses_two_decimals(string value, string expected)
    {
        Assert.Equal(expected, OrderCalculator.FormatTotal(decimal.Parse(value, Inv)));
    }

    [Theory]
    [InlineData("3", "199.90", "10", "539.73")]
    [InlineData("2", "4500.00", "5", "8550.00")]
    [InlineData("12", "45.50", "0", "546.00")]
    [InlineData("7", "89.99", "15", "535.44")]
    [InlineData("1", "12999.99", "20", "10399.99")]
    [InlineData("4", "1250.50", "12.5", "4376.75")]
    [InlineData("5", "640.00", "7", "2976.00")]
    [InlineData("25", "380.40", "10", "8559.00")]
    [InlineData("9", "275.00", "0", "2475.00")]
    [InlineData("3", "99.99", "33", "200.98")]
    [InlineData("2", "3499.00", "25", "5248.50")]
    [InlineData("6", "780.25", "15", "3979.28")]
    [InlineData("10", "59.90", "5", "569.05")]
    [InlineData("1", "24999.00", "30", "17499.30")]
    [InlineData("8", "420.75", "20", "2692.80")]
    public void Variant_fixture_matches_contract(
        string quantityText, string priceText, string discountText, string expected)
    {
        Assert.True(OrderCalculator.TryParseQuantity(quantityText, out int quantity));
        Assert.True(OrderCalculator.TryParsePrice(priceText, out decimal price));

        decimal? discount = OrderCalculator.ParseDiscount(discountText);
        Assert.NotNull(discount);

        decimal total = OrderCalculator.CalculateTotal(
            quantity, price, discount.Value);

        Assert.Equal(expected, OrderCalculator.FormatTotal(total));
    }
}
