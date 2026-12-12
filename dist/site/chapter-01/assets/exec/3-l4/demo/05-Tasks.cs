static class TaskPoolDemo
{
    public static void Run()
    {
        Task<int> first = Task.Run(() => Sum(1, 10));
        Task<int> second = Task.Run(() => Sum(11, 20));
        Task<int> third = Task.Run(() => Sum(21, 30));
        int[] results = Task.WhenAll(first, second, third).Result;
        Console.WriteLine($"результаты: {string.Join(", ", results)}");

        Task<bool> pool = Task.Run(() => Thread.CurrentThread.IsThreadPoolThread);
        Console.WriteLine($"Task.Run в пуле: {pool.Result}");

        bool ownPool = true;
        Thread own = new(() => ownPool = Thread.CurrentThread.IsThreadPoolThread);
        own.Start();
        own.Join();
        Console.WriteLine($"new Thread в пуле: {ownPool}");

        Task created = new(() => { });
        Console.WriteLine($"new Task: {created.Status}");
        created.Start();
        created.Wait();
        Console.WriteLine($"после Wait: {created.Status}");
    }

    private static int Sum(int from, int to)
    {
        int total = 0;
        for (int n = from; n <= to; n++)
        {
            total += n;
        }
        return total;
    }
}
