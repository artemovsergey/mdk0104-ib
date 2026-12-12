namespace Practice08;

public sealed class SingleThreadContext : SynchronizationContext
{
    private readonly Queue<(SendOrPostCallback Callback, object? State)>
        queue = new();

    public override void Post(SendOrPostCallback callback, object? state)
    {
        lock (queue)
        {
            queue.Enqueue((callback, state));
        }
    }

    public void RunPending()
    {
        while (true)
        {
            (SendOrPostCallback Callback, object? State) item;
            lock (queue)
            {
                if (queue.Count == 0)
                {
                    return;
                }

                item = queue.Dequeue();
            }

            item.Callback(item.State);
        }
    }
}
