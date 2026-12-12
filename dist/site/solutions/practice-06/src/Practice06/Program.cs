using Practice06;

Console.WriteLine($"RunOnce: {ThreadBasics.RunOnce()}");

ThreadStates states = ThreadBasics.ObserveStates();
Console.WriteLine($"до Start: {states.Before}");
Console.WriteLine($"в ожидании: {states.Waiting}");
Console.WriteLine($"после Join: {states.After}, жив: {states.AliveAfter}");

ThreadBasics.RunBackground(out bool background,
    out ThreadPriority priority);
Console.WriteLine($"фон: {background}, приоритет: {priority}");

const int threads = 4;
const int increments = 25_000;
Console.WriteLine(
    $"без защиты: {RaceCounter.RunUnsafe(threads, increments)} "
    + $"из {threads * increments}");
Console.WriteLine(
    $"Interlocked: {RaceCounter.RunInterlocked(threads, increments)}");

Console.WriteLine($"lock: {SafeCounter.RunLocked(threads, increments)}");

OneSlotQueue queue = new();
Thread consumer = new(() =>
{
    for (int i = 0; i < 3; i++)
    {
        Console.WriteLine($"потребитель: {queue.Take()}");
    }
});
consumer.Start();
for (int i = 1; i <= 3; i++)
{
    queue.Put($"заказ {i}");
}
consumer.Join();

using Mutex mutex = new();
bool first = mutex.WaitOne(TimeSpan.Zero);
bool second = mutex.WaitOne(TimeSpan.Zero);
Console.WriteLine(
    $"Mutex: первый захват {first}, повторный {second}");
mutex.ReleaseMutex();
mutex.ReleaseMutex();

Console.WriteLine(
    $"Mutex-счётчик: {MutexCounter.Run(threads, increments)}");

Console.WriteLine(
    $"Task суммы: {string.Join(", ", TaskBatch.RunSums())}");
Console.WriteLine($"Task в пуле: {TaskBatch.RunsInPool()}");

ThreadTaskReport report = ThreadTaskCompare.Run();
Console.WriteLine(
    $"Thread: {report.ThreadTotal}, Task: {report.TaskTotal}");
Console.WriteLine(
    $"все потоки завершены: {report.AllThreadsFinished}, "
    + $"все задачи: {report.AllTasksFinished}");
