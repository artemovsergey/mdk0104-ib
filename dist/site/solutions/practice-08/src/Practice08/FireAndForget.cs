namespace Practice08;

public sealed class CapturingContext : SynchronizationContext
{
    public Exception? Error { get; private set; }

    public override void Post(SendOrPostCallback callback, object? state)
    {
        try
        {
            callback(state);
        }
        catch (Exception error)
        {
            Error = error;
        }
    }
}

public static class FireAndForget
{
    public static void StartBroken()
    {
        LogAsync();
    }

    public static async void LogAsync()
    {
        await Task.Yield();
        throw new InvalidOperationException("ошибка в async void");
    }

    public static async Task LogSafeAsync()
    {
        await Task.Yield();
        throw new InvalidOperationException("ошибка в async Task");
    }

    public static async Task<string> RunGuardedAsync()
    {
        try
        {
            await LogSafeAsync();
            return "не упало";
        }
        catch (InvalidOperationException error)
        {
            return error.Message;
        }
    }
}
