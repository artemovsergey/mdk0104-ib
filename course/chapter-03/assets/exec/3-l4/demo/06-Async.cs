static class AsyncDemo
{
    public static async Task Run()
    {
        bool pooled = Thread.CurrentThread.IsThreadPoolThread;
        Console.WriteLine($"до await в пуле: {pooled}");
        Console.WriteLine("1: до await");
        await Task.Delay(50);
        Console.WriteLine("2: после await");
        pooled = Thread.CurrentThread.IsThreadPoolThread;
        Console.WriteLine($"после await в пуле: {pooled}");

        string[] pages = await Task.WhenAll(
            Load("А", 30),
            Load("Б", 10),
            Load("В", 20));
        Console.WriteLine($"страницы: {string.Join(" ", pages)}");

        try
        {
            await Fail();
        }
        catch (InvalidOperationException error)
        {
            Console.WriteLine($"поймали: {error.Message}");
        }
        Console.WriteLine("3: конец метода");
    }

    private static async Task<string> Load(string name, int delay)
    {
        await Task.Delay(delay);
        return $"{name}:{delay} мс";
    }

    private static async Task Fail()
    {
        await Task.Delay(10);
        throw new InvalidOperationException("загрузка не удалась");
    }
}
