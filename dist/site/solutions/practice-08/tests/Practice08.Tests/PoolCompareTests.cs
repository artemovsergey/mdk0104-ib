using System.Runtime.CompilerServices;

namespace Practice08.Tests;

public class PoolCompareTests
{
    [Fact]
    public async Task RunAsync_TaskRunVPule_NewThreadNet()
    {
        PoolReport report = await PoolCompare.RunAsync();

        Assert.True(report.TaskRunInPool);
        Assert.False(report.NewThreadInPool);
    }

    [Fact]
    public async Task CaptureBeforeAwaitAsync_DoPervogoAwait_TotZhePotok()
    {
        int caller = Environment.CurrentManagedThreadId;
        StrongBox<int> seen = new();

        Task<int> task = PoolCompare.CaptureBeforeAwaitAsync(seen);

        Assert.Equal(caller, seen.Value);
        await task;
    }
}
