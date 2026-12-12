---
id: "3-p7"
kind: practice
number: 12
title: "Синхронизация потоков (lock, Monitor, Mutex)"
hours: 2
prerequisites: ["3-l4"]
outcomes: ["ПК 1.3", "ОК 02"]
sources: []
file: "course/chapter-03/practice-07.md"
planned: false
---

# Практическая работа 12. Синхронизация потоков (lock, Monitor, Mutex)

**Тема:** защита общих данных и координация потоков в C#: `lock`, `Monitor`,
`Mutex`, `SemaphoreSlim`, `ReaderWriterLockSlim`.
**Аудитория:** ИБ-243, специальность 09.02.07 «Информационные системы и
программирование».
**Время:** 2 часа.
**Пререквизиты:** лекция «Основы многопоточности и асинхронности» (занятие 10, `lecture-04.md`).

## Цель работы

Научиться защищать общие данные от гонок и координировать потоки примитивами
синхронизации .NET. Работа формирует ПК 1.3 (отладка программных модулей
специализированными средствами) и ОК 02 (поиск, анализ и интерпретация
информации, информационные технологии в профессиональной деятельности).

В результате вы:

- воспроизведёте гонку данных и потерянное обновление детерминированно,
  без надежды на удачный запуск;
- защитите счётчик через `lock`, `Monitor` и `Mutex`;
- построите очередь производитель–потребитель на `Monitor.Wait`/`Pulse`;
- соберёте сценарий взаимной блокировки и устраните её единым порядком;
- сравните примитивы и докажете тестами, что счётчик верен после `Join`.

## Что должно получиться

Дерево решения:

```text
solutions/practice-07/
├── Practice07.slnx
├── src/Practice07/
│   ├── Practice07.csproj
│   ├── Program.cs
│   ├── RaceCounter.cs
│   ├── SafeCounter.cs
│   ├── MonitorCounter.cs
│   ├── SlotQueue.cs
│   ├── DeadlockDemo.cs
│   ├── MutexCounter.cs
│   ├── OtherPrimitives.cs
│   └── SyncCompare.cs
└── tests/Practice07.Tests/
    ├── Practice07.Tests.csproj
    ├── RaceCounterTests.cs
    ├── SafeCounterTests.cs
    ├── MonitorCounterTests.cs
    ├── SlotQueueTests.cs
    ├── DeadlockDemoTests.cs
    ├── MutexCounterTests.cs
    ├── OtherPrimitivesTests.cs
    └── SyncCompareTests.cs
```

Итоговое состояние: `dotnet test` показывает 16 пройденных тестов, а
`dotnet run --project src/Practice07` печатает отчёт, в котором все счётчики
равны ожидаемому значению.

## Теоретическая часть

**Критическая секция** - участок кода, который меняет общие данные и должен
выполняться только одним потоком за раз. **Гонка данных** возникает, когда
два потока читают и пишут одну переменную без согласования: операция
`counter++` состоит из чтения, сложения и записи, поэтому одно обновление
теряется. **Взаимное исключение** гарантирует, что в критической секции в
каждый момент находится не больше одного потока.

**Монитор** - примитив .NET, который соединяет взаимное исключение и условную
переменную. У монитора есть **владелец** - поток, вошедший через
`Monitor.Enter` или `lock`. Владелец может войти повторно (реентерабельность),
обязан вызвать `Monitor.Exit` столько же раз, а `Monitor.Wait` временно
отпускает замок и ждёт `Pulse` или `PulseAll` от другого потока.

**Mutex** - тоже замок с владельцем, но объект ядра: он бывает именованным и
работает между процессами, поэтому дороже монитора. **SemaphoreSlim** считает
разрешения и не имеет владельца: его разрешено отпускать из другого потока.
**ReaderWriterLockSlim** разрешает много читателей одновременно или одного
писателя. **Взаимная блокировка** (deadlock) - состояние, когда потоки ждут
замки друг друга по кругу; лечится единым порядком захвата.

Подробный разбор этих понятий - в лекции
[«Основы многопоточности и асинхронности»](lecture-04.md) (занятие 10).

## Пошаговая реализация

### Шаг 1. Создайте решение и воспроизведите гонку данных

**Зачем.** Нужен проект, в котором проблема видна и проверяема. Тест с
барьером делает потерю обновления детерминированной: оба потока читают
значение до того, как любой из них запишет результат.

**Выполните.** В личной копии курса (каталог эталона `solutions/practice-07` не трогайте; формат `slnx` поддерживает .NET SDK 9+, здесь 10.0):

```bash
mkdir -p solutions/practice-07
cd solutions/practice-07
dotnet new sln -n Practice07 --format slnx
dotnet new console -o src/Practice07
dotnet new xunit -o tests/Practice07.Tests
dotnet sln add src/Practice07/Practice07.csproj
dotnet sln add tests/Practice07.Tests/Practice07.Tests.csproj
dotnet add tests/Practice07.Tests reference src/Practice07
rm tests/Practice07.Tests/UnitTest1.cs
```

В PowerShell последняя команда выглядит так:
`Remove-Item tests/Practice07.Tests/UnitTest1.cs`.

Создайте `src/Practice07/RaceCounter.cs`:

```csharp
namespace Practice07;

public static class RaceCounter
{
    public static int RunUnsafe(int threads, int increments)
    {
        int value = 0;
        Thread[] workers = new Thread[threads];
        for (int i = 0; i < threads; i++)
        {
            workers[i] = new Thread(() =>
            {
                for (int n = 0; n < increments; n++)
                {
                    value++;
                }
            });
            workers[i].Start();
        }

        JoinAll(workers);
        return value;
    }

    public static int RunBarrierLostUpdate()
    {
        int value = 0;
        using Barrier barrier = new(participantCount: 2);
        void Bump()
        {
            int copy = value;
            barrier.SignalAndWait();
            value = copy + 1;
        }

        Thread first = new(Bump);
        Thread second = new(Bump);
        first.Start();
        second.Start();
        first.Join();
        second.Join();
        return value;
    }

    private static void JoinAll(Thread[] workers)
    {
        foreach (Thread worker in workers)
        {
            worker.Join();
        }
    }
}
```

Создайте `tests/Practice07.Tests/RaceCounterTests.cs`:

```csharp
namespace Practice07.Tests;

public class RaceCounterTests
{
    [Fact]
    public void RunUnsafe_OdinPotok_BezPoter()
    {
        Assert.Equal(1_000, RaceCounter.RunUnsafe(1, 1_000));
    }

    [Fact]
    public void RunBarrierLostUpdate_TerjaetObnovlenie()
    {
        Assert.Equal(1, RaceCounter.RunBarrierLostUpdate());
    }
}
```

**Ожидаемый вывод.** При создании проектов:

```text
The template "Solution File" was created successfully.
The template "Console App" was created successfully.
The template "xUnit Test Project" was created successfully.
Project `src/Practice07/Practice07.csproj` added to the solution.
Project `tests/Practice07.Tests/Practice07.Tests.csproj` added to the solution.
Reference `..\..\src\Practice07\Practice07.csproj` added to the project.
```

**Проверка.** Запустите тесты гонки:

```bash
dotnet test --nologo --filter "FullyQualifiedName~RaceCounterTests"
```

Фрагмент вывода:

```text
Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2
```

Второй тест доказывает потерю: два потока прочитали `0`, оба записали `1`,
и итог равен `1`, а не `2`.

**Скриншот.**

![Прогон RaceCounterTests: два теста прошли](assets/screenshots/3-p7/step01-race.png)

**Если пошло не так.** Ошибка `CS0246: не найден тип Practice07` означает,
что тестовый проект не видит библиотеку: проверьте
`dotnet list tests/Practice07.Tests reference` и повторите
`dotnet add tests/Practice07.Tests reference src/Practice07`. Если тест с
барьером вернул `2`, значит потоки не встретились до записи: убедитесь, что
`barrier.SignalAndWait()` стоит между чтением `copy` и записью `value`.

### Шаг 2. Защитите счётчик через lock

**Зачем.** `lock` - самый короткий способ выделить критическую секцию. Важно
блокировать отдельный приватный объект, а не `this` и не строку: `this` может
захватить чужой код, а строки интернируются и делят замок со всем процессом.

**Выполните.** Создайте `src/Practice07/SafeCounter.cs`:

```csharp
namespace Practice07;

public sealed class SafeCounter
{
    private readonly object gate = new();
    private int value;

    public int Value
    {
        get
        {
            lock (gate)
            {
                return value;
            }
        }
    }

    public void Increment()
    {
        lock (gate)
        {
            value++;
        }
    }

    public static int RunLocked(int threads, int increments)
    {
        SafeCounter counter = new();
        Thread[] workers = new Thread[threads];
        for (int i = 0; i < threads; i++)
        {
            workers[i] = new Thread(() =>
            {
                for (int n = 0; n < increments; n++)
                {
                    counter.Increment();
                }
            });
            workers[i].Start();
        }

        foreach (Thread worker in workers)
        {
            worker.Join();
        }

        return counter.Value;
    }
}
```

Добавьте тест `tests/Practice07.Tests/SafeCounterTests.cs`:

```csharp
namespace Practice07.Tests;

public class SafeCounterTests
{
    [Fact]
    public void RunLocked_ChetyrePotoka_BezPoter()
    {
        Assert.Equal(100_000, SafeCounter.RunLocked(4, 25_000));
    }
}
```

**Ожидаемый вывод.** Компилятор молчит: `lock` над отдельным объектом `gate`
(а не над `int`-полем) компилируется в `Monitor.Enter`/`Exit` с `try`/`finally`.

**Проверка.** Запустите тест:

```bash
dotnet test --nologo --filter "FullyQualifiedName~SafeCounterTests"
```

Фрагмент вывода:

```text
Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1
```

Четыре потока по 25 000 инкрементов дают ровно 100 000: ни одно обновление
не потеряно.

**Скриншот.** Отсутствует: шаг повторяет уже показанный прогон тестов, а
изменение в коде - одна критическая секция.

**Если пошло не так.** Если тест падает со значением меньше 100 000, `lock`
внутри цикла создаёт новый объект на каждой итерации или захватывает разные
объекты: вынесите `gate` в поле и проверьте, что все потоки работают с одним
экземпляром `SafeCounter`. Не блокируйте на `this` и на `typeof(SafeCounter)`:
это публичные точки входа, которые может занять чужой код.

### Шаг 3. Перепишите критическую секцию на Monitor

**Зачем.** `lock` умеет только ждать замок бесконечно. `Monitor` даёт то же
самое плюс `TryEnter` с таймаутом: поток может попробовать войти и, если замок
занят, заняться другой работой вместо ожидания.

**Выполните.** Создайте `src/Practice07/MonitorCounter.cs`:

```csharp
namespace Practice07;

public sealed record TryEnterReport(bool WhileHeld, bool AfterRelease);

public sealed class MonitorCounter
{
    private readonly object gate = new();
    private int value;

    public int Value
    {
        get
        {
            Monitor.Enter(gate);
            try
            {
                return value;
            }
            finally
            {
                Monitor.Exit(gate);
            }
        }
    }

    public void Increment()
    {
        Monitor.Enter(gate);
        try
        {
            value++;
        }
        finally
        {
            Monitor.Exit(gate);
        }
    }

    public static int Run(int threads, int increments)
    {
        MonitorCounter counter = new();
        Thread[] workers = new Thread[threads];
        for (int i = 0; i < threads; i++)
        {
            workers[i] = new Thread(() =>
            {
                for (int n = 0; n < increments; n++)
                {
                    counter.Increment();
                }
            });
            workers[i].Start();
        }

        foreach (Thread worker in workers)
        {
            worker.Join();
        }

        return counter.Value;
    }

    public static TryEnterReport RunTryEnter()
    {
        object gate = new();
        using ManualResetEventSlim locked = new(false);
        using ManualResetEventSlim release = new(false);
        Thread holder = new(() =>
        {
            lock (gate)
            {
                locked.Set();
                release.Wait();
            }
        });
        holder.Start();
        locked.Wait();
        bool whileHeld = Monitor.TryEnter(gate, TimeSpan.Zero);
        if (whileHeld)
        {
            Monitor.Exit(gate);
        }

        release.Set();
        holder.Join();
        bool afterRelease = Monitor.TryEnter(gate, TimeSpan.Zero);
        if (afterRelease)
        {
            Monitor.Exit(gate);
        }

        return new TryEnterReport(whileHeld, afterRelease);
    }
}
```

Добавьте тест `tests/Practice07.Tests/MonitorCounterTests.cs`:

```csharp
namespace Practice07.Tests;

public class MonitorCounterTests
{
    [Fact]
    public void Run_ChetyrePotoka_BezPoter()
    {
        Assert.Equal(100_000, MonitorCounter.Run(4, 25_000));
    }

    [Fact]
    public void RunTryEnter_Zanyat_False_PosleOsvobozhdenija_True()
    {
        TryEnterReport report = MonitorCounter.RunTryEnter();

        Assert.False(report.WhileHeld);
        Assert.True(report.AfterRelease);
    }
}
```

**Ожидаемый вывод.** `TryEnter` не ждёт: пока другой поток держит замок, он
сразу возвращает `false`; после освобождения возвращает `true`.

**Проверка.**

```bash
dotnet test --nologo --filter "FullyQualifiedName~MonitorCounterTests"
```

Фрагмент вывода:

```text
Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2
```

**Скриншот.** Отсутствует: шаг проверяется теми же тестами, что и шаг 2.

**Если пошло не так.** Если `TryEnter` вернул `true`, хотя замок занят,
вспомните о реентерабельности: `Monitor` узнаёт владельца, и тот же поток
войдёт повторно. Проверка должна выполняться из другого потока. Если тест
завис, значит, `Monitor.Exit` потерян: он обязан стоять в `finally`, иначе
исключение оставит замок захваченным навсегда.

### Шаг 4. Постройте очередь производитель–потребитель на Wait и Pulse

**Зачем.** Взаимного исключения мало, когда поток должен дождаться условия:
пустая очередь, полная очередь. `Monitor.Wait` отпускает замок и просыпается
по `Pulse` или `PulseAll`, а `while` перепроверяет условие после каждого
пробуждения.

**Выполните.** Создайте `src/Practice07/SlotQueue.cs`:

```csharp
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
```

Добавьте тест `tests/Practice07.Tests/SlotQueueTests.cs`:

```csharp
namespace Practice07.Tests;

public class SlotQueueTests
{
    [Fact]
    public void Run_DvaProizvoditelja_VseElementyPolucheny()
    {
        int[] taken = SlotQueue<int>.Run(
            producers: 2,
            perProducer: 50,
            capacity: 2);

        Assert.Equal(100, taken.Length);
        Assert.Equal(
            Enumerable.Range(0, 100),
            taken.OrderBy(item => item));
    }

    [Fact]
    public void Put_NaPolnojOcheredi_Zhdet()
    {
        SlotQueue<string> queue = new(capacity: 1);
        queue.Put("первый");
        Thread producer = new(() => queue.Put("второй"));
        producer.Start();
        while ((producer.ThreadState & ThreadState.WaitSleepJoin) == 0)
        {
            Thread.Sleep(1);
        }

        Assert.Equal("первый", queue.Take());
        Assert.True(producer.Join(TimeSpan.FromSeconds(5)));
        Assert.Equal("второй", queue.Take());
    }
}
```

**Ожидаемый вывод.** Второй тест проходит только потому, что `Put` на полной
очереди действительно ждёт: поток-производитель входит в состояние
`WaitSleepJoin`, пока потребитель не освободит место.

**Проверка.**

```bash
dotnet test --nologo --filter "FullyQualifiedName~SlotQueueTests"
```

Фрагмент вывода:

```text
Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2
```

**Скриншот.** Отсутствует: шаг проверяется двумя тестами очереди.

**Если пошло не так.** Если тест зависает, ищите три ошибки: `Wait` вызван без
`lock` вокруг (исключение `SynchronizationLockException`), `Pulse` стоит до
изменения очереди или после выхода из `lock` (сигнал теряется), а `Wait`
обёрнут в `if` вместо `while` (проснувшийся поток не перепроверит условие).
Прервать зависший прогон можно по `Ctrl+C`.

### Шаг 5. Воспроизведите взаимную блокировку и уберите её порядком захвата

**Зачем.** Deadlock возникает, когда первый поток держит замок A и ждёт B, а
второй держит B и ждёт A. В демонстрации вместо блокирующего `lock` стоит
`Monitor.TryEnter`: с блокирующим захватом учебный тест повис бы навсегда.

**Выполните.** Создайте `src/Practice07/DeadlockDemo.cs`:

```csharp
namespace Practice07;

public sealed record DeadlockReport(bool FirstGotSecond, bool SecondGotFirst);

public static class DeadlockDemo
{
    public static DeadlockReport RunOppositeOrder()
    {
        object left = new();
        object right = new();
        using Barrier both = new(participantCount: 2);
        bool firstGotSecond = false;
        bool secondGotFirst = false;
        Thread first = new(() =>
        {
            lock (left)
            {
                both.SignalAndWait();
                firstGotSecond = Monitor.TryEnter(right, TimeSpan.Zero);
                both.SignalAndWait();
                if (firstGotSecond)
                {
                    Monitor.Exit(right);
                }
            }
        });
        Thread second = new(() =>
        {
            lock (right)
            {
                both.SignalAndWait();
                secondGotFirst = Monitor.TryEnter(left, TimeSpan.Zero);
                both.SignalAndWait();
                if (secondGotFirst)
                {
                    Monitor.Exit(left);
                }
            }
        });
        first.Start();
        second.Start();
        first.Join();
        second.Join();
        return new DeadlockReport(firstGotSecond, secondGotFirst);
    }

    public static int RunOrdered(int threads, int increments)
    {
        object firstGate = new();
        object secondGate = new();
        int total = 0;
        Thread[] workers = new Thread[threads];
        for (int i = 0; i < threads; i++)
        {
            workers[i] = new Thread(() =>
            {
                for (int n = 0; n < increments; n++)
                {
                    lock (firstGate)
                    {
                        lock (secondGate)
                        {
                            total++;
                        }
                    }
                }
            });
            workers[i].Start();
        }

        foreach (Thread worker in workers)
        {
            worker.Join();
        }

        return total;
    }
}
```

Добавьте тест `tests/Practice07.Tests/DeadlockDemoTests.cs`:

```csharp
namespace Practice07.Tests;

public class DeadlockDemoTests
{
    [Fact]
    public void RunOppositeOrder_ObaZahvataVtorogoNePoluchili()
    {
        DeadlockReport report = DeadlockDemo.RunOppositeOrder();

        Assert.False(report.FirstGotSecond);
        Assert.False(report.SecondGotFirst);
    }

    [Fact]
    public void RunOrdered_EdinyjPorjadok_BezPoter()
    {
        Assert.Equal(100_000, DeadlockDemo.RunOrdered(4, 25_000));
    }
}
```

**Ожидаемый вывод.** В противоположном порядке оба потока получили первый
замок и ни один не получил второй. В едином порядке все 100 000 инкрементов
выполнены без потерь.

**Проверка.**

```bash
dotnet test --nologo --filter "FullyQualifiedName~DeadlockDemoTests"
```

Фрагмент вывода:

```text
Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2
```

**Скриншот.**

![Прогон DeadlockDemoTests: оба потока не получили второй замок](assets/screenshots/3-p7/step05-deadlock.png)

**Если пошло не так.** Если один из флагов оказался `true`, один поток успел
отпустить первый замок до попытки второго. Проверьте, что оба потока удерживают
первый замок и что второй `SignalAndWait` на месте: именно он удерживает оба
замка до конца попытки.
Если тест завис, в коде остался блокирующий `lock` вместо `TryEnter`:
остановите прогон и замените захват.

### Шаг 6. Замените lock на Mutex

**Зачем.** `Mutex` - объект ядра с владельцем и именем, поэтому он работает
между процессами, но дороже монитора. Именованный `Mutex` видят другие
процессы, а `lock` ограничен своим процессом.

**Выполните.** Создайте `src/Practice07/MutexCounter.cs`:

```csharp
namespace Practice07;

public sealed class MutexCounter : IDisposable
{
    private readonly Mutex mutex = new();
    private int value;

    public int Value => value;

    public void Increment()
    {
        mutex.WaitOne();
        try
        {
            value++;
        }
        finally
        {
            mutex.ReleaseMutex();
        }
    }

    public static int Run(int threads, int increments)
    {
        using MutexCounter counter = new();
        Thread[] workers = new Thread[threads];
        for (int i = 0; i < threads; i++)
        {
            workers[i] = new Thread(() =>
            {
                for (int n = 0; n < increments; n++)
                {
                    counter.Increment();
                }
            });
            workers[i].Start();
        }

        foreach (Thread worker in workers)
        {
            worker.Join();
        }

        return counter.Value;
    }

    public void Dispose() => mutex.Dispose();
}

public sealed record NamedMutexReport(bool WhileHeld, bool AfterRelease);

public static class NamedMutexDemo
{
    public static NamedMutexReport Run()
    {
        string name = $"practice07-{Guid.NewGuid():N}";
        using Mutex first = new(initiallyOwned: false, name);
        using Mutex second = new(initiallyOwned: false, name);
        bool taken = first.WaitOne(TimeSpan.Zero);
        bool whileHeld = true;
        Thread other = new(() => whileHeld = second.WaitOne(TimeSpan.Zero));
        other.Start();
        other.Join();
        if (taken)
        {
            first.ReleaseMutex();
        }

        bool afterRelease = second.WaitOne(TimeSpan.Zero);
        if (afterRelease)
        {
            second.ReleaseMutex();
        }

        return new NamedMutexReport(whileHeld, afterRelease);
    }

    public static bool RunReentrant()
    {
        using Mutex mutex = new();
        bool first = mutex.WaitOne(TimeSpan.Zero);
        bool second = mutex.WaitOne(TimeSpan.Zero);
        if (second)
        {
            mutex.ReleaseMutex();
        }

        if (first)
        {
            mutex.ReleaseMutex();
        }

        return first && second;
    }
}
```

Добавьте тест `tests/Practice07.Tests/MutexCounterTests.cs`:

```csharp
namespace Practice07.Tests;

public class MutexCounterTests
{
    [Fact]
    public void Run_ChetyrePotoka_BezPoter()
    {
        Assert.Equal(100_000, MutexCounter.Run(4, 25_000));
    }

    [Fact]
    public void Run_ImennojMutex_IskljuchaetDrugojPotok()
    {
        NamedMutexReport report = NamedMutexDemo.Run();

        Assert.False(report.WhileHeld);
        Assert.True(report.AfterRelease);
    }

    [Fact]
    public void RunReentrant_OdinPotok_ZahvatyvaetDvazhdy()
    {
        Assert.True(NamedMutexDemo.RunReentrant());
    }
}
```

**Ожидаемый вывод.** Два экземпляра `Mutex` с одним именем - это один объект
ядра: пока первый держит замок, второй из другого потока получает `false`.
После освобождения второй получает `true`. Повторный `WaitOne` из того же
потока тоже проходит: `Mutex`, как и монитор, реентерабелен.

**Проверка.**

```bash
dotnet test --nologo --filter "FullyQualifiedName~MutexCounterTests"
```

Фрагмент вывода:

```text
Passed!  - Failed:     0, Passed:     3, Skipped:     0, Total:     3
```

**Скриншот.** Отсутствует: шаг проверяется тремя тестами `Mutex`.

**Если пошло не так.** Если тест именованного `Mutex` падает, возможно, имя
занято зависшим процессом: я использую `Guid`, поэтому имя каждый раз новое.
При `AbandonedMutexException` прежний владелец завершился, не отпустив замок:
текущий поток получает замок и должен обработать исключение. Помните, что
`ReleaseMutex` обязан вызывать тот же поток, который захватил замок: в отличие
от `SemaphoreSlim`, `Mutex` привязан к потоку.

### Шаг 7. Добавьте SemaphoreSlim и ReaderWriterLockSlim

**Зачем.** Замок на одного владельца не всегда подходит: иногда нужно пустить
двух исполнителей одновременно или разрешить параллельное чтение. Семафор
считает разрешения, а `ReaderWriterLockSlim` разделяет читателей и писателя.

**Выполните.** Создайте `src/Practice07/OtherPrimitives.cs`:

```csharp
namespace Practice07;

public sealed record SemaphoreReport(int MaxParallel, int Total);

public static class SemaphoreDemo
{
    public static bool LimitHolds()
    {
        using SemaphoreSlim semaphore = new(2, 2);
        bool first = semaphore.Wait(TimeSpan.Zero);
        bool second = semaphore.Wait(TimeSpan.Zero);
        bool third = semaphore.Wait(TimeSpan.Zero);
        semaphore.Release();
        bool afterRelease = semaphore.Wait(TimeSpan.Zero);
        semaphore.Release();
        semaphore.Release();
        return first && second && !third && afterRelease;
    }

    public static SemaphoreReport Run(int limit, int workers)
    {
        using SemaphoreSlim semaphore = new(limit, limit);
        int current = 0;
        int max = 0;
        int total = 0;
        Thread[] threads = new Thread[workers];
        for (int i = 0; i < workers; i++)
        {
            threads[i] = new Thread(() =>
            {
                semaphore.Wait();
                try
                {
                    int now = Interlocked.Increment(ref current);
                    UpdateMax(ref max, now);
                    Thread.Sleep(1);
                    Interlocked.Increment(ref total);
                }
                finally
                {
                    Interlocked.Decrement(ref current);
                    semaphore.Release();
                }
            });
            threads[i].Start();
        }

        foreach (Thread thread in threads)
        {
            thread.Join();
        }

        return new SemaphoreReport(max, total);
    }

    private static void UpdateMax(ref int max, int value)
    {
        int seen = Volatile.Read(ref max);
        while (value > seen)
        {
            int previous = Interlocked.CompareExchange(ref max, value, seen);
            if (previous == seen)
            {
                return;
            }

            seen = previous;
        }
    }
}

public sealed record ReaderWriterReport(
    bool ReadersTogether,
    bool WriterBlocked,
    bool WriterAfterRelease);

public static class ReaderWriterDemo
{
    public static ReaderWriterReport Run()
    {
        using ReaderWriterLockSlim rw = new();
        using ManualResetEventSlim firstRead = new(false);
        using ManualResetEventSlim secondRead = new(false);
        using ManualResetEventSlim release = new(false);
        Thread reader1 = new(() =>
        {
            rw.EnterReadLock();
            try
            {
                firstRead.Set();
                release.Wait();
            }
            finally
            {
                rw.ExitReadLock();
            }
        });
        Thread reader2 = new(() =>
        {
            rw.EnterReadLock();
            try
            {
                secondRead.Set();
                release.Wait();
            }
            finally
            {
                rw.ExitReadLock();
            }
        });
        reader1.Start();
        firstRead.Wait();
        reader2.Start();
        bool readersTogether = secondRead.Wait(TimeSpan.FromSeconds(5));
        bool writerBlocked = !rw.TryEnterWriteLock(TimeSpan.Zero);
        release.Set();
        reader1.Join();
        reader2.Join();
        bool writerAfterRelease = rw.TryEnterWriteLock(TimeSpan.Zero);
        if (writerAfterRelease)
        {
            rw.ExitWriteLock();
        }

        return new ReaderWriterReport(
            readersTogether,
            writerBlocked,
            writerAfterRelease);
    }
}
```

Добавьте тест `tests/Practice07.Tests/OtherPrimitivesTests.cs`:

```csharp
namespace Practice07.Tests;

public class OtherPrimitivesTests
{
    [Fact]
    public void LimitHolds_DvaZahvata_RazreshenyTretijNet()
    {
        Assert.True(SemaphoreDemo.LimitHolds());
    }

    [Fact]
    public void Run_VosemRabot_LimitNeNarushen()
    {
        SemaphoreReport report = SemaphoreDemo.Run(limit: 2, workers: 8);

        Assert.Equal(8, report.Total);
        Assert.InRange(report.MaxParallel, 1, 2);
    }

    [Fact]
    public void ReaderWriter_DvaChitateljaVmeste_PisatelZhdet()
    {
        ReaderWriterReport report = ReaderWriterDemo.Run();

        Assert.True(report.ReadersTogether);
        Assert.True(report.WriterBlocked);
        Assert.True(report.WriterAfterRelease);
    }
}
```

**Ожидаемый вывод.** Два разрешения семафора выдаются, третье ожидание сразу
возвращает `false`. Два читателя держат блокировку одновременно, писатель в
это время не входит, а после освобождения читателей входит.

**Проверка.**

```bash
dotnet test --nologo --filter "FullyQualifiedName~OtherPrimitivesTests"
```

Фрагмент вывода:

```text
Passed!  - Failed:     0, Passed:     3, Skipped:     0, Total:     3
```

Точное значение `MaxParallel` зависит от планировщика, поэтому тест проверяет
верхнюю границу: одновременно внутри не больше двух исполнителей.

**Скриншот.** Отсутствует: шаг проверяется тремя тестами примитивов.

**Если пошло не так.** `SemaphoreFullException` означает лишний `Release`:
каждый `Wait` обязан иметь ровно один парный `Release` в `finally`.
`LockRecursionException` в `ReaderWriterLockSlim` возникает, если поток
повторно берёт блокировку того же режима или берёт читательскую внутри
писательской: не вкладывайте блокировки друг в друга без нужды.

### Шаг 8. Соберите итоговое сравнение и проверьте счётчик после Join

**Зачем.** Последний шаг доказывает главное: разные примитивы дают один и тот
же итог, и каждый из них завершает свои потоки до возврата значения. Счётчик,
прочитанный после `Join`, надёжен; счётчик без синхронизации - нет.

**Выполните.** Создайте `src/Practice07/SyncCompare.cs`:

```csharp
namespace Practice07;

public sealed record SyncReport(
    int Expected,
    int InterlockedTotal,
    int LockTotal,
    int MonitorTotal,
    int MutexTotal,
    bool AllThreadsFinished);

public static class SyncCompare
{
    public static SyncReport Run(int threads, int increments)
    {
        int atomic = 0;
        Thread[] atomicWorkers = new Thread[threads];
        for (int i = 0; i < threads; i++)
        {
            atomicWorkers[i] = new Thread(() =>
            {
                for (int n = 0; n < increments; n++)
                {
                    Interlocked.Increment(ref atomic);
                }
            });
            atomicWorkers[i].Start();
        }

        foreach (Thread worker in atomicWorkers)
        {
            worker.Join();
        }

        return new SyncReport(
            threads * increments,
            atomic,
            SafeCounter.RunLocked(threads, increments),
            MonitorCounter.Run(threads, increments),
            MutexCounter.Run(threads, increments),
            atomicWorkers.All(worker => !worker.IsAlive));
    }
}
```

Добавьте тест `tests/Practice07.Tests/SyncCompareTests.cs`:

```csharp
namespace Practice07.Tests;

public class SyncCompareTests
{
    [Fact]
    public void Run_VsePrimitivy_DajutOdinakovyjItog()
    {
        SyncReport report = SyncCompare.Run(4, 25_000);

        Assert.Equal(100_000, report.Expected);
        Assert.Equal(report.Expected, report.InterlockedTotal);
        Assert.Equal(report.Expected, report.LockTotal);
        Assert.Equal(report.Expected, report.MonitorTotal);
        Assert.Equal(report.Expected, report.MutexTotal);
        Assert.True(report.AllThreadsFinished);
    }
}
```

Замените содержимое `src/Practice07/Program.cs` целиком:

```csharp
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
```

**Ожидаемый вывод.** Запуск программы из каталога решения:

```bash
dotnet run --project src/Practice07
```

```text
== Гонка данных ==
без защиты: 77976 из 100000
потеря через барьер: 1 из 2
== lock ==
lock: 100000
== Monitor ==
Monitor: 100000
TryEnter пока занят: False, после освобождения: True
== Monitor.Wait и Pulse ==
очередь отдала: 10 элементов, сумма 45
== Взаимная блокировка ==
первый получил второй замок: False
второй получил первый замок: False
единый порядок: 100000
== Mutex ==
именованный Mutex пока занят: False, после освобождения: True
Mutex реентерабелен: True
Mutex-счётчик: 100000
== Другие примитивы ==
SemaphoreSlim лимит соблюдён: True
SemaphoreSlim: лимит соблюдён True, всего 6
ReaderWriterLockSlim: читатели вместе True
писатель ждал: True, после читателей: True
== Сравнение ==
ожидали: 100000
Interlocked: 100000
lock: 100000
Monitor: 100000
Mutex: 100000
все потоки завершены: True
```

Число в строке «без защиты» каждый раз новое и может даже совпасть с 100000:
именно поэтому гонку нельзя проверять таким запуском, а тест использует
барьер. Строка «единый порядок» и все итоги сравнения детерминированы.

**Проверка.** Запустите весь набор тестов:

```bash
dotnet test --nologo
```

Фрагмент вывода:

```text
Passed!  - Failed:     0, Passed:    16, Skipped:     0, Total:    16
```

Шестнадцать тестов зелёные, и каждый счётчик в отчёте равен 100000.

**Скриншот.**

![Полный прогон dotnet test: 16 тестов, Failed 0](assets/screenshots/3-p7/step08-final.png)

**Если пошло не так.** Если итоги сравнения расходятся, значит, один из
примитивов защищает не все инкременты: проверьте, что `value++` целиком лежит
внутри критической секции, а `Join` стоит до чтения итога. Если программа
зависает, посмотрите на последнюю напечатанную строку: она указывает, какой
примитив не отпустил замок.

## Варианты заданий

Номер варианта совпадает с номером бригады. Контракт общий: методы принимают
параметры из колонки «Данные», меняются только числа и контекст. Эталон
проверен на варианте 1.

| № | Данные | Приёмочный критерий | Контекст |
|---|--------|---------------------|----------|
| 1 | Потоки: 4, инкременты: 25 000; очередь: 2×50, ёмкость 2 | Все счётчики: 100 000; очередь: 100 элементов | Учебный эталон |
| 2 | Потоки: 2, инкременты: 10 000; очередь: 1×20, ёмкость 1 | Все счётчики: 20 000; очередь: 20 элементов | Банковские переводы |
| 3 | Потоки: 3, инкременты: 5 000; очередь: 3×10, ёмкость 2 | Все счётчики: 15 000; очередь: 30 элементов | Очередь заявок |
| 4 | Потоки: 5, инкременты: 2 000; очередь: 2×15, ёмкость 3 | Все счётчики: 10 000; очередь: 30 элементов | Склад товаров |
| 5 | Потоки: 8, инкременты: 1 000; очередь: 4×5, ёмкость 1 | Все счётчики: 8 000; очередь: 20 элементов | Датчики температуры |
| 6 | Потоки: 6, инкременты: 4 000; очередь: 2×25, ёмкость 4 | Все счётчики: 24 000; очередь: 50 элементов | Билетная касса |
| 7 | Потоки: 4, инкременты: 7 500; очередь: 1×40, ёмкость 2 | Все счётчики: 30 000; очередь: 40 элементов | Логи сервера |
| 8 | Потоки: 2, инкременты: 50 000; очередь: 3×20, ёмкость 2 | Все счётчики: 100 000; очередь: 60 элементов | Платёжный шлюз |
| 9 | Потоки: 10, инкременты: 500; очередь: 5×4, ёмкость 1 | Все счётчики: 5 000; очередь: 20 элементов | Опрос устройств |
| 10 | Потоки: 3, инкременты: 12 000; очередь: 2×30, ёмкость 5 | Все счётчики: 36 000; очередь: 60 элементов | Конвейер отгрузки |
| 11 | Потоки: 7, инкременты: 3 000; очередь: 1×25, ёмкость 3 | Все счётчики: 21 000; очередь: 25 элементов | Мониторинг сети |
| 12 | Потоки: 4, инкременты: 15 000; очередь: 4×10, ёмкость 2 | Все счётчики: 60 000; очередь: 40 элементов | Обработка платежей |
| 13 | Потоки: 12, инкременты: 1 000; очередь: 3×8, ёмкость 4 | Все счётчики: 12 000; очередь: 24 элемента | Кластер серверов |
| 14 | Потоки: 2, инкременты: 30 000; очередь: 2×12, ёмкость 6 | Все счётчики: 60 000; очередь: 24 элемента | Резервное копирование |
| 15 | Потоки: 9, инкременты: 2 000; очередь: 5×6, ёмкость 2 | Все счётчики: 18 000; очередь: 30 элементов | Сбор метрик |

«Очередь: 2×50» означает 2 производителя по 50 элементов. В варианте
измените константы `threads`, `increments` и параметры `SlotQueue.Run`,
добейтесь зелёных тестов с новыми числами и приложите скриншот прогона.

## Критерии оценки

| Критерий | Баллы |
|----------|-------|
| Решение создано, проекты src и tests связаны, `dotnet test` запускается | 10 |
| Шаг 1: потеря обновления воспроизведена детерминированно через барьер | 10 |
| Шаг 2: `lock` на выделенном объекте, счётчик верен после `Join` | 10 |
| Шаг 3: `Monitor.Enter`/`Exit` в `try`/`finally` и проверка `TryEnter` | 10 |
| Шаг 4: очередь на `Wait`/`Pulse`, цикл `while`, нет потерь и зависаний | 15 |
| Шаг 5: сценарий взаимной блокировки и устранение единым порядком | 10 |
| Шаг 6: `Mutex`, именованный `Mutex`, реентерабельность | 10 |
| Шаг 7: `SemaphoreSlim` и `ReaderWriterLockSlim` | 10 |
| Шаг 8: итоговое сравнение, все примитивы дают ожидаемое значение | 10 |
| Вариант выполнен по своим данным, приёмочный критерий соблюдён | 5 |
| **Итого** | **100** |

## Контрольные вопросы

1. Чем `lock` отличается от явного `Monitor.Enter` и `Monitor.Exit`?
2. Почему `Monitor.Wait` вызывают в цикле `while`, а не в `if`?
3. Почему для `lock` выделяют отдельный приватный объект, а не блокируют `this` или строку?
4. Чем `Mutex` отличается от `lock` и когда нужен именованный `Mutex`?
5. Что такое взаимная блокировка и как её избежать?
6. Зачем нужен `SemaphoreSlim`, если есть `lock`, и чем он отличается от `Mutex`?
7. Почему после `Join` итоговый счётчик надёжен, а без синхронизации нет?

## Ответы на контрольные вопросы

1. `lock` - это синтаксический сахар: компилятор разворачивает его в
   `Monitor.Enter` с `try`/`finally` и `Monitor.Exit`. Явный `Monitor` нужен,
   когда требуется `TryEnter` с таймаутом, `Wait`/`Pulse` или `IsEntered`.
2. После `Pulse` поток может проснуться, но условие уже изменил другой поток:
   `while` перепроверяет условие после каждого пробуждения, `if` - нет.
   Ложных пробуждений и конкуренции за ресурс достаточно, чтобы `if` привёл
   к чтению из пустой очереди или записи в полную.
3. `this` доступен снаружи, и чужой код может захватить его как замок;
   строки интернируются, поэтому два разных объекта делят один замок;
   `typeof(...)` - общий замок всего типа. Отдельное приватное поле никто,
   кроме класса, не захватит.
4. `Mutex` - объект ядра с владельцем и именем: он работает между процессами
   и дороже монитора. `lock` действует только в своём процессе и быстрее.
   Именованный `Mutex` берут, когда синхронизируются несколько процессов,
   например два экземпляра программы не должны писать в один файл.
5. Взаимная блокировка - циклическое ожидание: поток A держит замок 1 и ждёт
   замок 2, поток B держит замок 2 и ждёт замок 1. Избегают её единым
   порядком захвата всех замков, таймаутами `TryEnter` и отказом от
   вложенных блокировок там, где можно.
6. `SemaphoreSlim` ограничивает число одновременных исполнителей и не имеет
   владельца: разрешение можно отпустить из другого потока. `Mutex` пускает
   ровно одного и требует освобождения тем же потоком. Семафор нужен для
   пула подключений, ограничения параллелизма или очереди.
7. `Join` ждёт завершения потока и устанавливает отношение
   «произошло-до»: все записи потока видны после его завершения. Без
   синхронизации `value++` неатомарен, два потока могут прочитать одно
   значение и оба записать одно и то же, потеряв обновление.

## Требования к репозиторию

- Каталог `solutions/practice-07` с файлом `Practice07.slnx` и проектами
  `src/Practice07` и `tests/Practice07.Tests`.
- `dotnet test solutions/practice-07` из корня курса завершается успешно.
- Три скриншота в `course/chapter-03/assets/screenshots/3-p7/`.
- В README решения или в отдельном файле указаны номер варианта и
  фактический прогон с вашими числами.

## Материалы

- [Лекция «Основы многопоточности и асинхронности» (занятие 10)](lecture-04.md)
- [`lock` statement](https://learn.microsoft.com/dotnet/csharp/language-reference/statements/lock)
- [`Monitor`](https://learn.microsoft.com/dotnet/api/system.threading.monitor)
- [`Mutex`](https://learn.microsoft.com/dotnet/api/system.threading.mutex)
- [`SemaphoreSlim`](https://learn.microsoft.com/dotnet/api/system.threading.semaphoreslim)
- [`ReaderWriterLockSlim`](https://learn.microsoft.com/dotnet/api/system.threading.readerwriterlockslim)
- [Managed threading best practices](https://learn.microsoft.com/dotnet/standard/threading/managed-threading-best-practices)
