namespace Practice06;

public sealed class OneSlotQueue
{
    private readonly object sync = new();
    private readonly Queue<string> items = new();

    public void Put(string item)
    {
        lock (sync)
        {
            items.Enqueue(item);
            Monitor.PulseAll(sync);
        }
    }

    public string Take()
    {
        lock (sync)
        {
            while (items.Count == 0)
            {
                Monitor.Wait(sync);
            }

            return items.Dequeue();
        }
    }
}
