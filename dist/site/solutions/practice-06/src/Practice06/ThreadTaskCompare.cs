namespace Practice06;

public sealed record ThreadTaskReport(
    int ThreadTotal,
    int TaskTotal,
    bool AllThreadsFinished,
    bool AllTasksFinished);

public static class ThreadTaskCompare
{
    private const int Workers = 4;
    private const int Increments = 25_000;

    public static ThreadTaskReport Run()
    {
        int threadTotal = 0;
        Thread[] threads = new Thread[Workers];
        for (int i = 0; i < Workers; i++)
        {
            threads[i] = new Thread(() =>
            {
                for (int n = 0; n < Increments; n++)
                {
                    Interlocked.Increment(ref threadTotal);
                }
            });
            threads[i].Start();
        }

        foreach (Thread thread in threads)
        {
            thread.Join();
        }

        int taskTotal = 0;
        Task[] tasks = new Task[Workers];
        for (int i = 0; i < Workers; i++)
        {
            tasks[i] = Task.Run(() =>
            {
                for (int n = 0; n < Increments; n++)
                {
                    Interlocked.Increment(ref taskTotal);
                }
            });
        }

        Task.WaitAll(tasks);

        return new ThreadTaskReport(
            threadTotal,
            taskTotal,
            threads.All(thread => !thread.IsAlive),
            tasks.All(task => task.IsCompleted));
    }
}
