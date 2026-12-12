namespace Practice02.Tests;

public class FlowControlTests
{
    [Theory]
    [InlineData(100, "отлично")]
    [InlineData(90, "отлично")]
    [InlineData(89, "хорошо")]
    [InlineData(75, "хорошо")]
    [InlineData(74, "удовлетворительно")]
    [InlineData(60, "удовлетворительно")]
    [InlineData(59, "неудовлетворительно")]
    public void Verdict_VybiraetPervuyuPodhodyashchuyuVetku(
        int score,
        string expected)
    {
        Assert.Equal(expected, FlowControl.Verdict(score));
    }

    [Theory]
    [InlineData("INFO", "информация")]
    [InlineData("WARN", "предупреждение")]
    [InlineData("ERROR", "ошибка")]
    [InlineData("DEBUG", "неизвестный уровень")]
    public void Severity_OperatorIVyrazhenieSovpadayut(
        string level,
        string expected)
    {
        Assert.Equal(expected, FlowControl.Severity(level));
        Assert.Equal(expected, FlowControl.SeverityExpression(level));
    }

    [Fact]
    public void CountLevel_SchitaetVseSovpadeniya()
    {
        string[] levels = { "INFO", "ERROR", "ERROR", "WARN" };

        Assert.Equal(2, FlowControl.CountLevel(levels, "ERROR"));
        Assert.Equal(0, FlowControl.CountLevel(levels, "FAIL"));
    }

    [Fact]
    public void FindFirstFailed_VozvrashchaetIndeksIliMinusOdin()
    {
        Assert.Equal(
            1,
            FlowControl.FindFirstFailed(new[] { "INFO", "FAIL", "FAIL" }));
        Assert.Equal(
            -1,
            FlowControl.FindFirstFailed(new[] { "INFO", "WARN" }));
        Assert.Equal(-1, FlowControl.FindFirstFailed(Array.Empty<string>()));
    }

    [Fact]
    public void RetryCount_VypolnyaetTeloHotyaByOdinRaz()
    {
        Assert.Equal(3, FlowControl.RetryCount(5, 3));
        Assert.Equal(1, FlowControl.RetryCount(5, 0));
        Assert.Equal(3, FlowControl.RetryCount(3, 10));
    }

    [Fact]
    public void OnlyErrors_PropyskaetPustyeIChuzhieStroki()
    {
        string[] entries = { "ERROR сеть", "", "INFO старт", "ERROR диск" };

        List<string> errors = FlowControl.OnlyErrors(entries);

        Assert.Equal(new[] { "ERROR сеть", "ERROR диск" }, errors);
    }

    [Fact]
    public void FindHost_VozvrashchaetStrokuIStolbets()
    {
        string[,] grid = { { "web", "db" }, { "app", "ERROR" } };

        Assert.Equal((1, 1), FlowControl.FindHost(grid, "ERROR"));
        Assert.Equal((-1, -1), FlowControl.FindHost(grid, "cache"));
    }

    [Fact]
    public void CountRowsWithErrors_SchitaetStrokuOdinRaz()
    {
        string[,] grid =
        {
            { "ERROR", "ERROR" },
            { "web", "db" },
            { "ERROR", "db" },
        };

        Assert.Equal(2, FlowControl.CountRowsWithErrors(grid));
    }
}
