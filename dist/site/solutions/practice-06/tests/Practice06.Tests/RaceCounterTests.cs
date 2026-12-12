namespace Practice06.Tests;

public class RaceCounterTests
{
    [Fact]
    public void RunUnsafe_OdinPotok_BezPoter()
    {
        Assert.Equal(1_000, RaceCounter.RunUnsafe(1, 1_000));
    }

    [Fact]
    public void RunInterlocked_ChetyrePotoka_BezPoter()
    {
        Assert.Equal(100_000, RaceCounter.RunInterlocked(4, 25_000));
    }
}
