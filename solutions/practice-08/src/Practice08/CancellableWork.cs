namespace Practice08;

public static class CancellableWork
{
    public static async Task<int> CountAsync(
        int limit, CancellationToken token, Action<int>? onStep = null)
    {
        int done = 0;
        for (int i = 0; i < limit; i++)
        {
            token.ThrowIfCancellationRequested();
            await Task.Yield();
            done++;
            onStep?.Invoke(done);
        }

        return done;
    }

    public static async Task<int> WaitForCancelAsync(CancellationToken token)
    {
        try
        {
            await Task.Delay(Timeout.Infinite, token);
        }
        catch (OperationCanceledException error)
            when (error.CancellationToken == token)
        {
            return -1;
        }

        return 0;
    }
}
