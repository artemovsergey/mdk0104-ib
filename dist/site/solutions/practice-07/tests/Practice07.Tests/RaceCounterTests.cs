namespace Practice07.Tests;

public class RaceCounterTests
{
    [Fact]
    public void RunUnsafe_OdinPotok_BezPoter()
    {
        Assert.Equal(1_000, RaceCounter.RunUnsafe(1, 1_000));
    }

    [Fact]
    public void RunBarrierLostUpdate_TerjaetObnovlenie()
    {
        Assert.Equal(1, RaceCounter.RunBarrierLostUpdate());
    }
}
