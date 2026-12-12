namespace Practice07.Tests;

public class SafeCounterTests
{
    [Fact]
    public void RunLocked_ChetyrePotoka_BezPoter()
    {
        Assert.Equal(100_000, SafeCounter.RunLocked(4, 25_000));
    }
}
