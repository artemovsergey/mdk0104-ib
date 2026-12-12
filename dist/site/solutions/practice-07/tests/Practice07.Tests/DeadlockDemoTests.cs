namespace Practice07.Tests;

public class DeadlockDemoTests
{
    [Fact]
    public void RunOppositeOrder_ObaZahvataVtorogoNePoluchili()
    {
        DeadlockReport report = DeadlockDemo.RunOppositeOrder();

        Assert.False(report.FirstGotSecond);
        Assert.False(report.SecondGotFirst);
    }

    [Fact]
    public void RunOrdered_EdinyjPorjadok_BezPoter()
    {
        Assert.Equal(100_000, DeadlockDemo.RunOrdered(4, 25_000));
    }
}
