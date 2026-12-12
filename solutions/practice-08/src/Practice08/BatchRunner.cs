namespace Practice08;

public sealed record BatchReport(int Winner, int[] All);

public static class BatchRunner
{
    public static async Task<int[]> WhenAllOrderedAsync(
        params Task<int>[] tasks)
    {
        return await Task.WhenAll(tasks);
    }

    public static async Task<T> FirstCompletedAsync<T>(params Task<T>[] tasks)
    {
        Task<T> first = await Task.WhenAny(tasks);
        return await first;
    }

    public static async Task<BatchReport> RunControlledAsync()
    {
        TaskCompletionSource<int> first = new();
        TaskCompletionSource<int> second = new();
        TaskCompletionSource<int> third = new();

        Task<Task<int>> any = Task.WhenAny(first.Task, second.Task, third.Task);
        second.SetResult(20);
        Task<int> winner = await any;
        first.SetResult(10);
        third.SetResult(30);
        int[] all = await Task.WhenAll(first.Task, second.Task, third.Task);
        return new BatchReport(await winner, all);
    }
}
