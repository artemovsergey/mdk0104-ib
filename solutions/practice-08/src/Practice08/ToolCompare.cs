namespace Practice08;

public sealed record ToolReport(
    int ThreadValue,
    int TaskRunValue,
    int AsyncValue,
    int OrderedTotal,
    bool Canceled,
    string FailureType);

public static class ToolCompare
{
    public static async Task<ToolReport> RunAsync()
    {
        int threadValue = 0;
        Thread thread = new(() => threadValue = 1);
        thread.Start();
        thread.Join();

        int taskRunValue = await Task.Run(() => 2);
        int asyncValue = await AddAsync(1, 2);
        int[] ordered = await Task.WhenAll(
            FromValue(3), FromValue(1), FromValue(2));

        using CancellationTokenSource cts = new();
        cts.Cancel();
        bool canceled = false;
        try
        {
            await CancellableWork.CountAsync(10, cts.Token);
        }
        catch (OperationCanceledException)
        {
            canceled = true;
        }

        string failureType;
        try
        {
            await FailureLab.FailAsync();
            failureType = "нет";
        }
        catch (InvalidOperationException)
        {
            failureType = nameof(InvalidOperationException);
        }

        return new ToolReport(
            threadValue,
            taskRunValue,
            asyncValue,
            ordered.Sum(),
            canceled,
            failureType);
    }

    private static async Task<int> AddAsync(int left, int right)
    {
        await Task.Yield();
        return left + right;
    }

    private static async Task<int> FromValue(int value)
    {
        await Task.Yield();
        return value;
    }
}
