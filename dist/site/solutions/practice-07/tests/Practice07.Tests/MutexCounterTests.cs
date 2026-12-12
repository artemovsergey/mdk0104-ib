namespace Practice07.Tests;

public class MutexCounterTests
{
    [Fact]
    public void Run_ChetyrePotoka_BezPoter()
    {
        Assert.Equal(100_000, MutexCounter.Run(4, 25_000));
    }

    [Fact]
    public void Run_ImennojMutex_IskljuchaetDrugojPotok()
    {
        NamedMutexReport report = NamedMutexDemo.Run();

        Assert.False(report.WhileHeld);
        Assert.True(report.AfterRelease);
    }

    [Fact]
    public void RunReentrant_OdinPotok_ZahvatyvaetDvazhdy()
    {
        Assert.True(NamedMutexDemo.RunReentrant());
    }
}
