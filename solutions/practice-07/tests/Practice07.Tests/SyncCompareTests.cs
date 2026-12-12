namespace Practice07.Tests;

public class SyncCompareTests
{
    [Fact]
    public void Run_VsePrimitivy_DajutOdinakovyjItog()
    {
        SyncReport report = SyncCompare.Run(4, 25_000);

        Assert.Equal(100_000, report.Expected);
        Assert.Equal(report.Expected, report.InterlockedTotal);
        Assert.Equal(report.Expected, report.LockTotal);
        Assert.Equal(report.Expected, report.MonitorTotal);
        Assert.Equal(report.Expected, report.MutexTotal);
        Assert.True(report.AllThreadsFinished);
    }
}
