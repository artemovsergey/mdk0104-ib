namespace Practice08.Tests;

public class DeadlockLabTests
{
    [Fact]
    public void RunBlocked_DoProkachkiKonteksta_Stoit()
    {
        DeadlockReport report = DeadlockLab.RunBlocked();

        Assert.False(report.FinishedBeforePump);
        Assert.True(report.WorkerFinished);
        Assert.Equal(40, report.Result);
    }

    [Fact]
    public void RunNoContext_ConfigureAwaitFalse_NeStoit()
    {
        DeadlockReport report = DeadlockLab.RunNoContext();

        Assert.True(report.WorkerFinished);
        Assert.Equal(40, report.Result);
    }
}
