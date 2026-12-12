static class ProcessAndThreadDemo
{
    private static int shared;

    public static void Run()
    {
        shared = 0;
        Thread worker = new(() =>
        {
            shared = 42;
            Console.WriteLine("поток: записал 42 в общую память");
        });
        worker.Start();
        worker.Join();
        Console.WriteLine($"main: видит shared = {shared}");
    }
}
