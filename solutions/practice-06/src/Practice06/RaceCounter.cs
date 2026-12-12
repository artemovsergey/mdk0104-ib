namespace Practice06;

public static class RaceCounter
{
    public static int RunUnsafe(int threads, int increments)
    {
        int value = 0;
        Thread[] workers = StartWorkers(threads, () =>
        {
            for (int n = 0; n < increments; n++)
            {
                value++;
            }
        });
        JoinAll(workers);
        return value;
    }

    public static int RunInterlocked(int threads, int increments)
    {
        int value = 0;
        Thread[] workers = StartWorkers(threads, () =>
        {
            for (int n = 0; n < increments; n++)
            {
                Interlocked.Increment(ref value);
            }
        });
        JoinAll(workers);
        return value;
    }

    private static Thread[] StartWorkers(int threads, Action work)
    {
        Thread[] workers = new Thread[threads];
        for (int i = 0; i < threads; i++)
        {
            workers[i] = new Thread(() => work());
            workers[i].Start();
        }

        return workers;
    }

    private static void JoinAll(Thread[] workers)
    {
        foreach (Thread worker in workers)
        {
            worker.Join();
        }
    }
}
