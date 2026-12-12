namespace Practice06;

public static class TaskBatch
{
    public static int Sum(int from, int to)
        => Enumerable.Range(from, to - from + 1).Sum();

    public static int[] RunSums()
    {
        Task<int> first = Task.Run(() => Sum(1, 10));
        Task<int> second = Task.Run(() => Sum(11, 20));
        Task<int> third = Task.Run(() => Sum(21, 30));
        Task.WaitAll(first, second, third);
        return [first.Result, second.Result, third.Result];
    }

    public static bool RunsInPool()
    {
        Task<bool> task = Task.Run(
            () => Thread.CurrentThread.IsThreadPoolThread);
        task.Wait();
        return task.Result;
    }
}
