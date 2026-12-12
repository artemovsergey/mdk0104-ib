namespace Practice01.Tests;

public class OrderLineTests
{
    [Fact]
    public void Parse_RazbiraetStrokuZakaza()
    {
        OrderLine line = OrderLine.Parse("Кофе;3;129,90", "ru-RU");

        Assert.Equal("Кофе", line.Name);
        Assert.Equal(3, line.Quantity);
        Assert.Equal(129.90m, line.Price);
        Assert.Equal(389.70m, line.Total);
    }

    [Fact]
    public void Parse_RecordSravnivaetsyaPoZnacheniyu()
    {
        OrderLine expected = new("Кофе", 3, 129.90m);
        OrderLine actual = OrderLine.Parse("Кофе;3;129,90", "ru-RU");

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Parse_BrosaetPriDvuhPolyah()
    {
        Assert.Throws<FormatException>(
            () => OrderLine.Parse("Кофе;3", "ru-RU"));
    }

    [Fact]
    public void Parse_BrosaetPriNechislovomKolichestve()
    {
        Assert.Throws<FormatException>(
            () => OrderLine.Parse("Кофе;три;129,90", "ru-RU"));
    }
}
