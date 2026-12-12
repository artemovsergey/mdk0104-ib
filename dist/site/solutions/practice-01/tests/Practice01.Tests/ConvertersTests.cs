namespace Practice01.Tests;

public class ConvertersTests
{
    [Theory]
    [InlineData("42", true, 42)]
    [InlineData("-7", true, -7)]
    [InlineData("4,2", false, 0)]
    [InlineData("abc", false, 0)]
    [InlineData(null, false, 0)]
    public void TryParseInt_RazbiraetTolkoCelye(
        string? text,
        bool expected,
        int expectedValue)
    {
        bool actual = Converters.TryParseInt(text, out int value);

        Assert.Equal(expected, actual);
        Assert.Equal(expectedValue, value);
    }

    [Fact]
    public void ParseMoney_RuRrRazbiraetZapyatuyu()
    {
        Assert.Equal(1234.50m, Converters.ParseMoney("1234,50", "ru-RU"));
    }

    [Fact]
    public void ParseMoney_EnUsChitaetZapyatuyuKakGruppy()
    {
        Assert.Equal(314m, Converters.ParseMoney("3,14", "en-US"));
    }

    [Fact]
    public void FormatMoney_RaznyeKultury()
    {
        string ru = Converters.FormatMoney(1234.5m, "ru-RU");
        string en = Converters.FormatMoney(1234.5m, "en-US");

        Assert.Equal("1\u00A0234,50", ru);
        Assert.Equal("1,234.50", en);
    }

    [Fact]
    public void AddChecked_BrosaetPriPerepolnenii()
    {
        Assert.Equal(3, Converters.AddChecked(1, 2));
        Assert.Throws<OverflowException>(
            () => Converters.AddChecked(int.MaxValue, 1));
    }

    [Fact]
    public void Discount_BezKodaVozvrashchaetNull()
    {
        Assert.Null(Converters.Discount(1000m, null));
        Assert.Null(Converters.Discount(1000m, ""));
    }

    [Fact]
    public void Discount_StudentPoluchaetDesyatProcentov()
    {
        Assert.Equal(100m, Converters.Discount(1000m, "STUDENT"));
        Assert.Equal(200m, Converters.Discount(1000m, "TEACHER"));
    }

    [Fact]
    public void Discount_NeizvestnyiKodBrosaetIskluchenie()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Converters.Discount(1000m, "VIP"));
    }
}
