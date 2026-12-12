static class ThreadStatesDemo
{
    public static void Run()
    {
        using ManualResetEventSlim gate = new(false);
        Thread worker = new(() =>
        {
            gate.Wait();
        });
        worker.IsBackground = true;
        Console.WriteLine($"до Start: {worker.ThreadState}");
        worker.Start();
        while ((worker.ThreadState & ThreadState.WaitSleepJoin) == 0)
        {
            Thread.Sleep(1);
        }
        Console.WriteLine($"в ожидании: {worker.ThreadState}");
        gate.Set();
        worker.Join();
        Console.WriteLine($"после Join: {worker.ThreadState}");
    }
}
