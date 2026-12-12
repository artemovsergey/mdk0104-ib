static class CancellationDemo
{
    public static async Task Run()
    {
        using CancellationTokenSource cts = new();
        using CancellationTokenSource timeout = new();
        using CancellationTokenSource linked =
            CancellationTokenSource.CreateLinkedTokenSource(cts.Token, timeout.Token);
        Console.WriteLine($"до отмены: {linked.IsCancellationRequested}");
        timeout.Cancel();
        Console.WriteLine($"после timeout: {linked.IsCancellationRequested}");
        cts.Cancel();
        Console.WriteLine($"после cts: {linked.IsCancellationRequested}");

        using CancellationTokenSource work = new();
        Task task = Work(work.Token);
        work.Cancel();
        try
        {
            await task;
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine($"работа отменена: {work.IsCancellationRequested}");
        }

        try
        {
            await Task.Delay(Timeout.Infinite, work.Token);
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Task.Delay отменён токеном");
        }
    }

    private static async Task Work(CancellationToken token)
    {
        while (true)
        {
            token.ThrowIfCancellationRequested();
            await Task.Delay(20, token);
        }
    }
}
