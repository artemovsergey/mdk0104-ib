namespace Practice07;

public sealed record DeadlockReport(bool FirstGotSecond, bool SecondGotFirst);

public static class DeadlockDemo
{
    public static DeadlockReport RunOppositeOrder()
    {
        object left = new();
        object right = new();
        using Barrier both = new(participantCount: 2);
        bool firstGotSecond = false;
        bool secondGotFirst = false;
        Thread first = new(() =>
        {
            lock (left)
            {
                both.SignalAndWait();
                firstGotSecond = Monitor.TryEnter(right, TimeSpan.Zero);
                both.SignalAndWait();
                if (firstGotSecond)
                {
                    Monitor.Exit(right);
                }
            }
        });
        Thread second = new(() =>
        {
            lock (right)
            {
                both.SignalAndWait();
                secondGotFirst = Monitor.TryEnter(left, TimeSpan.Zero);
                both.SignalAndWait();
                if (secondGotFirst)
                {
                    Monitor.Exit(left);
                }
            }
        });
        first.Start();
        second.Start();
        first.Join();
        second.Join();
        return new DeadlockReport(firstGotSecond, secondGotFirst);
    }

    public static int RunOrdered(int threads, int increments)
    {
        object firstGate = new();
        object secondGate = new();
        int total = 0;
        Thread[] workers = new Thread[threads];
        for (int i = 0; i < threads; i++)
        {
            workers[i] = new Thread(() =>
            {
                for (int n = 0; n < increments; n++)
                {
                    lock (firstGate)
                    {
                        lock (secondGate)
                        {
                            total++;
                        }
                    }
                }
            });
            workers[i].Start();
        }

        foreach (Thread worker in workers)
        {
            worker.Join();
        }

        return total;
    }
}
