using System.Runtime.CompilerServices;

namespace Practice08;

public sealed record PoolReport(bool TaskRunInPool, bool NewThreadInPool);

public static class PoolCompare
{
    public static async Task<PoolReport> RunAsync()
    {
        bool taskRunInPool = await Task.Run(
            () => Thread.CurrentThread.IsThreadPoolThread);

        bool newThreadInPool = true;
        Thread own = new(
            () => newThreadInPool = Thread.CurrentThread.IsThreadPoolThread);
        own.Start();
        own.Join();

        return new PoolReport(taskRunInPool, newThreadInPool);
    }

    public static async Task<int> CaptureBeforeAwaitAsync(StrongBox<int> seen)
    {
        seen.Value = Environment.CurrentManagedThreadId;
        await Task.Yield();
        return Environment.CurrentManagedThreadId;
    }
}
