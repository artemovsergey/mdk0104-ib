static class RaceDemo
{
    private static readonly object gate = new();
    private static int lost;
    private static int atomic;
    private static int locked;

    public static void Run()
    {
        lost = 0;
        using (Barrier barrier = new(2))
        {
            Thread first = new(() => BumpLost(barrier));
            Thread second = new(() => BumpLost(barrier));
            first.Start();
            second.Start();
            first.Join();
            second.Join();
        }
        Console.WriteLine($"без защиты: lost = {lost}, ожидали 2");

        atomic = 0;
        Thread a1 = new(() => Interlocked.Increment(ref atomic));
        Thread a2 = new(() => Interlocked.Increment(ref atomic));
        a1.Start();
        a2.Start();
        a1.Join();
        a2.Join();
        Console.WriteLine($"Interlocked: atomic = {atomic}");

        locked = 0;
        Thread l1 = new(() => { lock (gate) { locked++; } });
        Thread l2 = new(() => { lock (gate) { locked++; } });
        l1.Start();
        l2.Start();
        l1.Join();
        l2.Join();
        Console.WriteLine($"lock: locked = {locked}");
    }

    private static void BumpLost(Barrier barrier)
    {
        int copy = lost;
        barrier.SignalAndWait();
        lost = copy + 1;
    }
}
