namespace Practice07;

public sealed class SlotQueue<T>
{
    private readonly object sync = new();
    private readonly Queue<T> items = new();
    private readonly int capacity;

    public SlotQueue(int capacity)
    {
        this.capacity = capacity;
    }

    public int Count
    {
        get
        {
            lock (sync)
            {
                return items.Count;
            }
        }
    }

    public void Put(T item)
    {
        lock (sync)
        {
            while (items.Count == capacity)
            {
                Monitor.Wait(sync);
            }

            items.Enqueue(item);
            Monitor.PulseAll(sync);
        }
    }

    public T Take()
    {
        lock (sync)
        {
            while (items.Count == 0)
            {
                Monitor.Wait(sync);
            }

            T item = items.Dequeue();
            Monitor.PulseAll(sync);
            return item;
        }
    }

    public static int[] Run(int producers, int perProducer, int capacity)
    {
        SlotQueue<int> queue = new(capacity);
        int total = producers * perProducer;
        int[] taken = new int[total];
        Thread consumer = new(() =>
        {
            for (int i = 0; i < total; i++)
            {
                taken[i] = queue.Take();
            }
        });
        consumer.Start();
        Thread[] workers = new Thread[producers];
        for (int p = 0; p < producers; p++)
        {
            int id = p;
            workers[p] = new Thread(() =>
            {
                for (int n = 0; n < perProducer; n++)
                {
                    queue.Put(id * perProducer + n);
                }
            });
            workers[p].Start();
        }

        foreach (Thread worker in workers)
        {
            worker.Join();
        }

        consumer.Join();
        return taken;
    }
}
