namespace Practice07;

public sealed record SyncReport(
    int Expected,
    int InterlockedTotal,
    int LockTotal,
    int MonitorTotal,
    int MutexTotal,
    bool AllThreadsFinished);

public static class SyncCompare
{
    public static SyncReport Run(int threads, int increments)
    {
        int atomic = 0;
        Thread[] atomicWorkers = new Thread[threads];
        for (int i = 0; i < threads; i++)
        {
            atomicWorkers[i] = new Thread(() =>
            {
                for (int n = 0; n < increments; n++)
                {
                    Interlocked.Increment(ref atomic);
                }
            });
            atomicWorkers[i].Start();
        }

        foreach (Thread worker in atomicWorkers)
        {
            worker.Join();
        }

        return new SyncReport(
            threads * increments,
            atomic,
            SafeCounter.RunLocked(threads, increments),
            MonitorCounter.Run(threads, increments),
            MutexCounter.Run(threads, increments),
            atomicWorkers.All(worker => !worker.IsAlive));
    }
}
