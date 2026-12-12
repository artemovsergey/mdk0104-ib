namespace Practice07;

public static class RaceCounter
{
    public static int RunUnsafe(int threads, int increments)
    {
        int value = 0;
        Thread[] workers = new Thread[threads];
        for (int i = 0; i < threads; i++)
        {
            workers[i] = new Thread(() =>
            {
                for (int n = 0; n < increments; n++)
                {
                    value++;
                }
            });
            workers[i].Start();
        }

        JoinAll(workers);
        return value;
    }

    public static int RunBarrierLostUpdate()
    {
        int value = 0;
        using Barrier barrier = new(participantCount: 2);
        void Bump()
        {
            int copy = value;
            barrier.SignalAndWait();
            value = copy + 1;
        }

        Thread first = new(Bump);
        Thread second = new(Bump);
        first.Start();
        second.Start();
        first.Join();
        second.Join();
        return value;
    }

    private static void JoinAll(Thread[] workers)
    {
        foreach (Thread worker in workers)
        {
            worker.Join();
        }
    }
}
