namespace Practice06.Tests;

public class MutexCounterTests
{
    [Fact]
    public void Mutex_ReentrantDlyaOdnogoPotoka()
    {
        using MutexCounter counter = new();

        bool reentered = counter.TryIncrementReentrant();

        Assert.True(reentered);
        Assert.Equal(1, counter.Value);
    }

    [Fact]
    public void Run_ChetyrePotoka_BezPoter()
    {
        Assert.Equal(100_000, MutexCounter.Run(4, 25_000));
    }
}
