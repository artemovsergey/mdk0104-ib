namespace Practice08;

public static class FailureLab
{
    public static async Task<string> FailAsync()
    {
        await Task.Yield();
        throw new InvalidOperationException("сбой загрузки");
    }

    public static async Task<string> CatchWithAwaitAsync()
    {
        try
        {
            await FailAsync();
            return "не упало";
        }
        catch (InvalidOperationException error)
        {
            return error.Message;
        }
    }

    public static string CatchWithWait()
    {
        Task<string> task = FailAsync();
        try
        {
            task.Wait();
            return "не упало";
        }
        catch (AggregateException error)
        {
            Exception inner = error.InnerExceptions[0];
            return $"{inner.GetType().Name}: {inner.Message}";
        }
    }
}
