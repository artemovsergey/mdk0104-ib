namespace Practice07;

public sealed record TryEnterReport(bool WhileHeld, bool AfterRelease);

public sealed class MonitorCounter
{
    private readonly object gate = new();
    private int value;

    public int Value
    {
        get
        {
            Monitor.Enter(gate);
            try
            {
                return value;
            }
            finally
            {
                Monitor.Exit(gate);
            }
        }
    }

    public void Increment()
    {
        Monitor.Enter(gate);
        try
        {
            value++;
        }
        finally
        {
            Monitor.Exit(gate);
        }
    }

    public static int Run(int threads, int increments)
    {
        MonitorCounter counter = new();
        Thread[] workers = new Thread[threads];
        for (int i = 0; i < threads; i++)
        {
            workers[i] = new Thread(() =>
            {
                for (int n = 0; n < increments; n++)
                {
                    counter.Increment();
                }
            });
            workers[i].Start();
        }

        foreach (Thread worker in workers)
        {
            worker.Join();
        }

        return counter.Value;
    }

    public static TryEnterReport RunTryEnter()
    {
        object gate = new();
        using ManualResetEventSlim locked = new(false);
        using ManualResetEventSlim release = new(false);
        Thread holder = new(() =>
        {
            lock (gate)
            {
                locked.Set();
                release.Wait();
            }
        });
        holder.Start();
        locked.Wait();
        bool whileHeld = Monitor.TryEnter(gate, TimeSpan.Zero);
        if (whileHeld)
        {
            Monitor.Exit(gate);
        }

        release.Set();
        holder.Join();
        bool afterRelease = Monitor.TryEnter(gate, TimeSpan.Zero);
        if (afterRelease)
        {
            Monitor.Exit(gate);
        }

        return new TryEnterReport(whileHeld, afterRelease);
    }
}
