namespace Practice06;

public sealed record ThreadStates(
    ThreadState Before,
    ThreadState Waiting,
    ThreadState After,
    bool AliveAfter);

public static class ThreadBasics
{
    public static int RunOnce()
    {
        int value = 0;
        Thread worker = new(() => value = 42);
        worker.Start();
        worker.Join();
        return value;
    }

    public static ThreadStates ObserveStates()
    {
        using ManualResetEventSlim gate = new(false);
        Thread worker = new(() => gate.Wait());
        ThreadState before = worker.ThreadState;
        worker.Start();
        while ((worker.ThreadState & ThreadState.WaitSleepJoin) == 0)
        {
            Thread.Sleep(1);
        }

        ThreadState waiting = worker.ThreadState;
        gate.Set();
        worker.Join();
        return new ThreadStates(
            before,
            waiting,
            worker.ThreadState,
            worker.IsAlive);
    }

    public static void RunBackground(
        out bool isBackground,
        out ThreadPriority priority)
    {
        bool background = false;
        ThreadPriority threadPriority = ThreadPriority.Normal;
        Thread worker = new(() =>
        {
            background = Thread.CurrentThread.IsBackground;
            threadPriority = Thread.CurrentThread.Priority;
        });
        worker.IsBackground = true;
        worker.Priority = ThreadPriority.BelowNormal;
        worker.Start();
        worker.Join();
        isBackground = background;
        priority = threadPriority;
    }
}
