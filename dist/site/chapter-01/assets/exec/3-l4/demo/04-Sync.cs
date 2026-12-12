static class SyncDemo
{
    private static readonly object gate = new();
    private static int counter;

    public static void Run()
    {
        counter = 0;
        Thread[] workers = new Thread[4];
        for (int i = 0; i < workers.Length; i++)
        {
            workers[i] = new Thread(() =>
            {
                for (int n = 0; n < 25_000; n++)
                {
                    lock (gate)
                    {
                        counter++;
                    }
                }
            });
            workers[i].Start();
        }
        foreach (Thread worker in workers)
        {
            worker.Join();
        }
        Console.WriteLine($"lock: counter = {counter}");

        Queue<string> queue = new();
        object sync = new();
        Thread consumer = new(() => Consume(queue, sync));
        consumer.Start();
        lock (sync)
        {
            queue.Enqueue("заказ 1");
            queue.Enqueue("заказ 2");
            queue.Enqueue("стоп");
            Monitor.PulseAll(sync);
        }
        consumer.Join();

        using Mutex mutex = new();
        bool first = mutex.WaitOne(TimeSpan.Zero);
        bool second = mutex.WaitOne(TimeSpan.Zero);
        Console.WriteLine($"Mutex: первый захват {first}, повторный {second}");
        mutex.ReleaseMutex();
        mutex.ReleaseMutex();
    }

    private static void Consume(Queue<string> queue, object sync)
    {
        while (true)
        {
            string item;
            lock (sync)
            {
                while (queue.Count == 0)
                {
                    Monitor.Wait(sync);
                }
                item = queue.Dequeue();
            }
            if (item == "стоп")
            {
                Console.WriteLine("потребитель: остановлен");
                return;
            }
            Console.WriteLine($"потребитель: {item}");
        }
    }
}
