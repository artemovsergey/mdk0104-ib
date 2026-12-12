namespace Practice07;

public sealed record SemaphoreReport(int MaxParallel, int Total);

public static class SemaphoreDemo
{
    public static bool LimitHolds()
    {
        using SemaphoreSlim semaphore = new(2, 2);
        bool first = semaphore.Wait(TimeSpan.Zero);
        bool second = semaphore.Wait(TimeSpan.Zero);
        bool third = semaphore.Wait(TimeSpan.Zero);
        semaphore.Release();
        bool afterRelease = semaphore.Wait(TimeSpan.Zero);
        semaphore.Release();
        semaphore.Release();
        return first && second && !third && afterRelease;
    }

    public static SemaphoreReport Run(int limit, int workers)
    {
        using SemaphoreSlim semaphore = new(limit, limit);
        int current = 0;
        int max = 0;
        int total = 0;
        Thread[] threads = new Thread[workers];
        for (int i = 0; i < workers; i++)
        {
            threads[i] = new Thread(() =>
            {
                semaphore.Wait();
                try
                {
                    int now = Interlocked.Increment(ref current);
                    UpdateMax(ref max, now);
                    Thread.Sleep(1);
                    Interlocked.Increment(ref total);
                }
                finally
                {
                    Interlocked.Decrement(ref current);
                    semaphore.Release();
                }
            });
            threads[i].Start();
        }

        foreach (Thread thread in threads)
        {
            thread.Join();
        }

        return new SemaphoreReport(max, total);
    }

    private static void UpdateMax(ref int max, int value)
    {
        int seen = Volatile.Read(ref max);
        while (value > seen)
        {
            int previous = Interlocked.CompareExchange(ref max, value, seen);
            if (previous == seen)
            {
                return;
            }

            seen = previous;
        }
    }
}

public sealed record ReaderWriterReport(
    bool ReadersTogether,
    bool WriterBlocked,
    bool WriterAfterRelease);

public static class ReaderWriterDemo
{
    public static ReaderWriterReport Run()
    {
        using ReaderWriterLockSlim rw = new();
        using ManualResetEventSlim firstRead = new(false);
        using ManualResetEventSlim secondRead = new(false);
        using ManualResetEventSlim release = new(false);
        Thread reader1 = new(() =>
        {
            rw.EnterReadLock();
            try
            {
                firstRead.Set();
                release.Wait();
            }
            finally
            {
                rw.ExitReadLock();
            }
        });
        Thread reader2 = new(() =>
        {
            rw.EnterReadLock();
            try
            {
                secondRead.Set();
                release.Wait();
            }
            finally
            {
                rw.ExitReadLock();
            }
        });
        reader1.Start();
        firstRead.Wait();
        reader2.Start();
        bool readersTogether = secondRead.Wait(TimeSpan.FromSeconds(5));
        bool writerBlocked = !rw.TryEnterWriteLock(TimeSpan.Zero);
        release.Set();
        reader1.Join();
        reader2.Join();
        bool writerAfterRelease = rw.TryEnterWriteLock(TimeSpan.Zero);
        if (writerAfterRelease)
        {
            rw.ExitWriteLock();
        }

        return new ReaderWriterReport(
            readersTogether,
            writerBlocked,
            writerAfterRelease);
    }
}
