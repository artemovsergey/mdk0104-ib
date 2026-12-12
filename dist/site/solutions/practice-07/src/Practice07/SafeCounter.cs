namespace Practice07;

public sealed class SafeCounter
{
    private readonly object gate = new();
    private int value;

    public int Value
    {
        get
        {
            lock (gate)
            {
                return value;
            }
        }
    }

    public void Increment()
    {
        lock (gate)
        {
            value++;
        }
    }

    public static int RunLocked(int threads, int increments)
    {
        SafeCounter counter = new();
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
}
