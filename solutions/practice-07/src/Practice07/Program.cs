using Practice07;

const int threads = 4;
const int increments = 25_000;

Console.WriteLine("== Гонка данных ==");
Console.WriteLine(
    $"без защиты: {RaceCounter.RunUnsafe(threads, increments)} "
    + $"из {threads * increments}");
Console.WriteLine(
    $"потеря через барьер: {RaceCounter.RunBarrierLostUpdate()} из 2");

Console.WriteLine("== lock ==");
Console.WriteLine($"lock: {SafeCounter.RunLocked(threads, increments)}");

Console.WriteLine("== Monitor ==");
Console.WriteLine($"Monitor: {MonitorCounter.Run(threads, increments)}");
TryEnterReport tryEnter = MonitorCounter.RunTryEnter();
Console.WriteLine(
    $"TryEnter пока занят: {tryEnter.WhileHeld}, "
    + $"после освобождения: {tryEnter.AfterRelease}");

Console.WriteLine("== Monitor.Wait и Pulse ==");
int[] taken = SlotQueue<int>.Run(producers: 2, perProducer: 5, capacity: 2);
Console.WriteLine(
    $"очередь отдала: {taken.Length} элементов, сумма {taken.Sum()}");

Console.WriteLine("== Взаимная блокировка ==");
DeadlockReport deadlock = DeadlockDemo.RunOppositeOrder();
Console.WriteLine(
    $"первый получил второй замок: {deadlock.FirstGotSecond}");
Console.WriteLine(
    $"второй получил первый замок: {deadlock.SecondGotFirst}");
Console.WriteLine(
    $"единый порядок: {DeadlockDemo.RunOrdered(threads, increments)}");

Console.WriteLine("== Mutex ==");
NamedMutexReport named = NamedMutexDemo.Run();
Console.WriteLine(
    $"именованный Mutex пока занят: {named.WhileHeld}, "
    + $"после освобождения: {named.AfterRelease}");
Console.WriteLine($"Mutex реентерабелен: {NamedMutexDemo.RunReentrant()}");
Console.WriteLine($"Mutex-счётчик: {MutexCounter.Run(threads, increments)}");

Console.WriteLine("== Другие примитивы ==");
Console.WriteLine(
    $"SemaphoreSlim лимит соблюдён: {SemaphoreDemo.LimitHolds()}");
SemaphoreReport semaphore = SemaphoreDemo.Run(limit: 2, workers: 6);
Console.WriteLine(
    $"SemaphoreSlim: лимит соблюдён {semaphore.MaxParallel <= 2}, "
    + $"всего {semaphore.Total}");
ReaderWriterReport rw = ReaderWriterDemo.Run();
Console.WriteLine(
    $"ReaderWriterLockSlim: читатели вместе {rw.ReadersTogether}");
Console.WriteLine(
    $"писатель ждал: {rw.WriterBlocked}, "
    + $"после читателей: {rw.WriterAfterRelease}");

Console.WriteLine("== Сравнение ==");
SyncReport report = SyncCompare.Run(threads, increments);
Console.WriteLine($"ожидали: {report.Expected}");
Console.WriteLine($"Interlocked: {report.InterlockedTotal}");
Console.WriteLine($"lock: {report.LockTotal}");
Console.WriteLine($"Monitor: {report.MonitorTotal}");
Console.WriteLine($"Mutex: {report.MutexTotal}");
Console.WriteLine($"все потоки завершены: {report.AllThreadsFinished}");
