namespace Practice08;

public sealed record DeadlockReport(
    bool FinishedBeforePump,
    bool WorkerFinished,
    int Result);

public static class DeadlockLab
{
    public static async Task<int> MultiplyAsync(Task<int> source)
    {
        int value = await source;
        return value * 10;
    }

    public static async Task<int> MultiplyNoContextAsync(Task<int> source)
    {
        int value = await source.ConfigureAwait(false);
        return value * 10;
    }

    public static DeadlockReport RunBlocked()
    {
        SingleThreadContext context = new();
        TaskCompletionSource<int> source = new();
        using ManualResetEventSlim ready = new(false);
        using ManualResetEventSlim gate = new(false);
        int result = 0;
        Thread worker = new(() =>
        {
            SynchronizationContext.SetSynchronizationContext(context);
            Task<int> task = MultiplyAsync(source.Task);
            ready.Set();
            gate.Wait();
            result = task.Result;
        });
        worker.Start();
        ready.Wait();
        source.SetResult(4);
        gate.Set();
        bool finishedBeforePump = worker.Join(TimeSpan.Zero);
        context.RunPending();
        bool finishedAfterPump = worker.Join(TimeSpan.FromSeconds(5));
        return new DeadlockReport(
            finishedBeforePump, finishedAfterPump, result);
    }

    public static DeadlockReport RunNoContext()
    {
        SingleThreadContext context = new();
        TaskCompletionSource<int> source = new();
        using ManualResetEventSlim ready = new(false);
        int result = 0;
        Thread worker = new(() =>
        {
            SynchronizationContext.SetSynchronizationContext(context);
            Task<int> task = MultiplyNoContextAsync(source.Task);
            ready.Set();
            result = task.Result;
        });
        worker.Start();
        ready.Wait();
        source.SetResult(4);
        bool finishedWithoutPump = worker.Join(TimeSpan.FromSeconds(5));
        return new DeadlockReport(false, finishedWithoutPump, result);
    }
}
