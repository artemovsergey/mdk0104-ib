namespace Practice06;

public sealed class MutexCounter : IDisposable
{
    private readonly Mutex mutex = new();
    private int value;

    public int Value => value;

    public void Increment()
    {
        mutex.WaitOne();
        try
        {
            value++;
        }
        finally
        {
            mutex.ReleaseMutex();
        }
    }

    public bool TryIncrementReentrant()
    {
        mutex.WaitOne();
        try
        {
            if (!mutex.WaitOne(TimeSpan.Zero))
            {
                return false;
            }

            try
            {
                value++;
                return true;
            }
            finally
            {
                mutex.ReleaseMutex();
            }
        }
        finally
        {
            mutex.ReleaseMutex();
        }
    }

    public static int Run(int threads, int increments)
    {
        using MutexCounter counter = new();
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

    public void Dispose() => mutex.Dispose();
}
