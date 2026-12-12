namespace Practice07;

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

public sealed record NamedMutexReport(bool WhileHeld, bool AfterRelease);

public static class NamedMutexDemo
{
    public static NamedMutexReport Run()
    {
        string name = $"practice07-{Guid.NewGuid():N}";
        using Mutex first = new(initiallyOwned: false, name);
        using Mutex second = new(initiallyOwned: false, name);
        bool taken = first.WaitOne(TimeSpan.Zero);
        bool whileHeld = true;
        Thread other = new(() => whileHeld = second.WaitOne(TimeSpan.Zero));
        other.Start();
        other.Join();
        if (taken)
        {
            first.ReleaseMutex();
        }

        bool afterRelease = second.WaitOne(TimeSpan.Zero);
        if (afterRelease)
        {
            second.ReleaseMutex();
        }

        return new NamedMutexReport(whileHeld, afterRelease);
    }

    public static bool RunReentrant()
    {
        using Mutex mutex = new();
        bool first = mutex.WaitOne(TimeSpan.Zero);
        bool second = mutex.WaitOne(TimeSpan.Zero);
        if (second)
        {
            mutex.ReleaseMutex();
        }

        if (first)
        {
            mutex.ReleaseMutex();
        }

        return first && second;
    }
}
