namespace Practice07.Tests;

public class MonitorCounterTests
{
    [Fact]
    public void Run_ChetyrePotoka_BezPoter()
    {
        Assert.Equal(100_000, MonitorCounter.Run(4, 25_000));
    }

    [Fact]
    public void RunTryEnter_Zanyat_False_PosleOsvobozhdenija_True()
    {
        TryEnterReport report = MonitorCounter.RunTryEnter();

        Assert.False(report.WhileHeld);
        Assert.True(report.AfterRelease);
    }
}
