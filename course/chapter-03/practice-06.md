---
id: "3-p6"
kind: practice
number: 11
title: "Создание и управление потоками"
hours: 2
prerequisites: ["3-l4"]
outcomes: ["ПК 1.3", "ОК 07"]
sources: []
file: "course/chapter-03/practice-06.md"
planned: false
---

# Практическая работа 11. Создание и управление потоками

**Тема:** потоки и их жизненный цикл, состояния потока, фоновые потоки,
гонки данных, синхронизация через `Interlocked`, `lock`, `Monitor` и `Mutex`,
пул потоков и задачи `Task`.

**Аудитория:** студенты группы ИБ-243, специальность 09.02.07
«Информационные системы и программирование».

**Время:** 2 часа.

**Пререквизиты:** лекция «Процессы и потоки»
(`course/chapter-03/lecture-04.md`).

## Цель работы

Собрать консольное приложение и проект тестов, в которых вы создаёте потоки
вручную, наблюдаете их состояния, воспроизводите гонку данных и устраняете её
разными средствами синхронизации, а затем переносите работу в пул потоков.
Работа формирует ПК 1.3 «Выполнять отладку программных модулей с
использованием специализированных программных средств» и ОК 07
«Содействовать сохранению окружающей среды, ресурсосбережению, применять
знания об изменении климата, принципы бережливого производства, эффективно
действовать в чрезвычайных ситуациях»: вы проверяете поведение потоков
тестами, находите причину потерянных обновлений и не оставляете работающих
потоков после завершения программы.

В результате вы:

- создадите поток через `Thread` и дождётесь его через `Join`;
- прочитаете состояние потока через `ThreadState` и `IsAlive`;
- настроите фоновый поток и его приоритет;
- воспроизведёте гонку и устраните её через `Interlocked`;
- защитите общий ресурс через `lock` и `Monitor`;
- синхронизируете потоки через `Mutex`;
- выполните работу в пуле потоков через `Task`;
- сравните `Thread` и `Task` и проверите завершение всех работ.

## Что должно получиться

Решение `Practice06.slnx` из двух проектов: консольного `src/Practice06` и
тестового `tests/Practice06.Tests`.

```text
practice-06/
├── Practice06.slnx
├── src/Practice06/
│   ├── Practice06.csproj
│   ├── ThreadBasics.cs
│   ├── RaceCounter.cs
│   ├── SafeCounter.cs
│   ├── OneSlotQueue.cs
│   ├── MutexCounter.cs
│   ├── TaskBatch.cs
│   ├── ThreadTaskCompare.cs
│   └── Program.cs
└── tests/Practice06.Tests/
    ├── Practice06.Tests.csproj
    ├── ThreadBasicsTests.cs
    ├── RaceCounterTests.cs
    ├── SafeCounterTests.cs
    ├── MutexCounterTests.cs
    ├── TaskBatchTests.cs
    └── ThreadTaskCompareTests.cs
```

К концу занятия команда `dotnet test` в каталоге `solutions/practice-06`
показывает 17 пройденных тестов, а `dotnet run --project src/Practice06`
печатает отчёт по всем механизмам.

## Теоретическая часть

**Процесс и поток.** Процесс владеет памятью и ресурсами, а поток — это
единица выполнения внутри процесса. У потока свой стек и счётчик команд, но
куча и статические поля общие. Поэтому два потока видят одну переменную и
могут менять её одновременно.

**Жизненный цикл.** После `new Thread(...)` поток находится в состоянии
`Unstarted`. Вызов `Start()` запускает его, `Join()` ждёт завершения. Свойство
`ThreadState` возвращает набор флагов, а не одно значение, поэтому его
сравнивают через побитовую маску: `(state & ThreadState.WaitSleepJoin) != 0`.
Свойство `IsAlive` отвечает на простой вопрос, выполняется ли поток ещё.

**Фоновые потоки.** Поток с `IsBackground = true` не удерживает процесс от
завершения. Передний поток удерживает: программа не закончится, пока он
работает. Свойства `IsBackground` и `Priority` можно менять и у запущенного
потока; `ThreadStateException` возникает, если трогать их у уже завершённого
потока.

**Гонка данных.** Операция `value++` состоит из чтения, сложения и записи, и
между этими действиями другой поток может вклиниться. Два потока прочитают
одно и то же старое значение и запишут одинаковый результат, поэтому часть
обновлений потеряется. `Interlocked.Increment` выполняет всю операцию
атомарно, а `lock` и `Mutex` запрещают одновременный вход в критическую
секцию.

**Ожидание и уведомление.** `Monitor.Wait` освобождает блокировку и усыпляет
поток до `Monitor.Pulse` или `PulseAll`. Условие ожидания всегда проверяют в
цикле `while`: после пробуждения условие могло снова стать ложным.

**Задачи и пул.** `Task.Run` ставит работу в очередь пула потоков
(`ThreadPool`), который переиспользует уже созданные потоки. `Task.WaitAll`
ждёт завершения всех задач. Пул экономнее ручного создания потоков, поэтому
для коротких операций предпочитают `Task`, а `Thread` оставляют для
долгоживущих или особых сценариев.

## Пошаговая реализация

### Шаг 1. Создайте решение и запустите первый поток

**Зачем.** Поток выполняет работу параллельно с основным кодом, но результат
виден только после синхронизации. Если не вызвать `Join`, основной поток
может прочитать значение раньше, чем рабочий поток его запишет.

**Выполните.** Создайте каталог `solutions/practice-06`, войдите в него и
выполните команды. Ниже два варианта — для bash (Linux, macOS, WSL) и для
PowerShell (Windows); команды проверены на .NET SDK 10.0.

```bash
dotnet new sln -n Practice06 --format slnx
dotnet new console -n Practice06 -o src/Practice06
dotnet new xunit -n Practice06.Tests -o tests/Practice06.Tests
dotnet sln Practice06.slnx add src/Practice06/Practice06.csproj
dotnet sln Practice06.slnx add tests/Practice06.Tests/Practice06.Tests.csproj
dotnet add tests/Practice06.Tests/Practice06.Tests.csproj \
  reference src/Practice06/Practice06.csproj
rm tests/Practice06.Tests/UnitTest1.cs
```

В PowerShell те же команды записываются так:

```powershell
dotnet new sln -n Practice06 --format slnx
dotnet new console -n Practice06 -o src/Practice06
dotnet new xunit -n Practice06.Tests -o tests/Practice06.Tests
dotnet sln Practice06.slnx add src/Practice06/Practice06.csproj
dotnet sln Practice06.slnx add tests/Practice06.Tests/Practice06.Tests.csproj
dotnet add tests/Practice06.Tests/Practice06.Tests.csproj `
  reference src/Practice06/Practice06.csproj
Remove-Item tests/Practice06.Tests/UnitTest1.cs
```

Создайте в `src/Practice06` файл `ThreadBasics.cs`:

```csharp
namespace Practice06;

public static class ThreadBasics
{
    public static int RunOnce()
    {
        int value = 0;
        Thread worker = new(() => value = 42);
        worker.Start();
        worker.Join();
        return value;
    }
}
```

Создайте в `tests/Practice06.Tests` файл `ThreadBasicsTests.cs`:

```csharp
namespace Practice06.Tests;

public class ThreadBasicsTests
{
    [Fact]
    public void RunOnce_VozvrashchaetZnacheniePosleJoin()
    {
        Assert.Equal(42, ThreadBasics.RunOnce());
    }
}
```

Замените `Program.cs`:

```csharp
using Practice06;

Console.WriteLine($"RunOnce: {ThreadBasics.RunOnce()}");
```

Запустите тесты и программу:

```bash
dotnet test --nologo
dotnet run --project src/Practice06
```

**Ожидаемый вывод.** Тесты:

```text
Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1
```

Программа:

```text
RunOnce: 42
```

**Проверка.** Число 42 появилось в выводе программы, а тест
`RunOnce_VozvrashchaetZnacheniePosleJoin` прошёл. Уберите `worker.Join()` и
запустите программу ещё раз: значение часто останется нулём, потому что
основной поток прочитал переменную до записи.

**Скриншот.** Прогон первого теста:

![Первый тест проходит](assets/screenshots/3-p6/step01-test.png)

**Если пошло не так.** Ошибка `CS0246` означает, что тестовый проект не
видит `Practice06`: проверьте ссылку командой
`dotnet list tests/Practice06.Tests reference`. На SDK старше 10.0 опция
`--format slnx` может быть недоступна, и `dotnet new sln` создаст
`Practice06.sln`: тогда подставьте это имя файла в команды `dotnet sln`.

### Шаг 2. Наблюдайте состояния потока через ThreadState и IsAlive

**Зачем.** Состояние потока помогает понять, работает он, ждёт или уже
завершился. Это первое, что проверяют при зависании программы.

**Выполните.** Добавьте в `ThreadBasics.cs` запись и метод:

```csharp
public sealed record ThreadStates(
    ThreadState Before,
    ThreadState Waiting,
    ThreadState After,
    bool AliveAfter);

// Внутри класса ThreadBasics:
public static ThreadStates ObserveStates()
{
    using ManualResetEventSlim gate = new(false);
    Thread worker = new(() => gate.Wait());
    ThreadState before = worker.ThreadState;
    worker.Start();
    while ((worker.ThreadState & ThreadState.WaitSleepJoin) == 0)
    {
        Thread.Sleep(1);
    }

    ThreadState waiting = worker.ThreadState;
    gate.Set();
    worker.Join();
    return new ThreadStates(
        before,
        waiting,
        worker.ThreadState,
        worker.IsAlive);
}
```

Добавьте три теста в `ThreadBasicsTests.cs`:

```csharp
[Fact]
public void ObserveStates_DoStart_Unstarted()
{
    ThreadStates states = ThreadBasics.ObserveStates();

    Assert.True((states.Before & ThreadState.Unstarted) != 0);
}

[Fact]
public void ObserveStates_VOzhidanii_WaitSleepJoin()
{
    ThreadStates states = ThreadBasics.ObserveStates();

    Assert.True((states.Waiting & ThreadState.WaitSleepJoin) != 0);
}

[Fact]
public void ObserveStates_PosleJoin_StoppedINeZhivoy()
{
    ThreadStates states = ThreadBasics.ObserveStates();

    Assert.Equal(ThreadState.Stopped, states.After);
    Assert.False(states.AliveAfter);
}
```

Добавьте в конец `Program.cs`:

```csharp
ThreadStates states = ThreadBasics.ObserveStates();
Console.WriteLine($"до Start: {states.Before}");
Console.WriteLine($"в ожидании: {states.Waiting}");
Console.WriteLine($"после Join: {states.After}, жив: {states.AliveAfter}");
```

Снова запустите `dotnet test --nologo` и `dotnet run --project src/Practice06`.

**Ожидаемый вывод.** Тесты:

```text
Passed!  - Failed:     0, Passed:     4, Skipped:     0, Total:     4
```

Программа добавляет строки:

```text
до Start: Unstarted
в ожидании: WaitSleepJoin
после Join: Stopped, жив: False
```

**Проверка.** До `Start()` маска содержит `Unstarted`, во время ожидания на
`gate` — `WaitSleepJoin`, после `Join()` поток `Stopped` и `IsAlive` равен
`false`. Обратите внимание: `Waiting` может содержать и другие флаги, поэтому
тест проверяет маску, а не равенство строк.

**Скриншот отсутствует:** результат шага целиком виден в текстовом выводе
тестов и программы.

**Если пошло не так.** Сравнение `states.Waiting == ThreadState.WaitSleepJoin`
может не сработать: `ThreadState` — это набор флагов. Используйте побитовое
`&`. Если цикл ожидания не завершается, проверьте, что `gate` создан с
начальным значением `false` и что поток действительно вызывает `gate.Wait()`.

### Шаг 3. Настройте фоновый поток и приоритет

**Зачем.** Фоновый поток не мешает процессу завершиться, а приоритет
подсказывает планировщику порядок выдачи процессорного времени. Эти свойства
нужно уметь проверять, а не предполагать.

**Выполните.** Добавьте метод в `ThreadBasics.cs`:

```csharp
public static void RunBackground(
    out bool isBackground,
    out ThreadPriority priority)
{
    bool background = false;
    ThreadPriority threadPriority = ThreadPriority.Normal;
    Thread worker = new(() =>
    {
        background = Thread.CurrentThread.IsBackground;
        threadPriority = Thread.CurrentThread.Priority;
    });
    worker.IsBackground = true;
    worker.Priority = ThreadPriority.BelowNormal;
    worker.Start();
    worker.Join();
    isBackground = background;
    priority = threadPriority;
}
```

Добавьте два теста:

```csharp
[Fact]
public void RunBackground_ThreadFonovyy()
{
    ThreadBasics.RunBackground(out bool isBackground, out _);

    Assert.True(isBackground);
}

[Fact]
public void RunBackground_PrioritetNizheNormalnogo()
{
    ThreadBasics.RunBackground(out _, out ThreadPriority priority);

    Assert.Equal(ThreadPriority.BelowNormal, priority);
}
```

Добавьте в `Program.cs`:

```csharp
ThreadBasics.RunBackground(out bool background,
    out ThreadPriority priority);
Console.WriteLine($"фон: {background}, приоритет: {priority}");
```

Запустите тесты и программу.

**Ожидаемый вывод.** Тесты:

```text
Passed!  - Failed:     0, Passed:     6, Skipped:     0, Total:     6
```

Программа:

```text
фон: True, приоритет: BelowNormal
```

**Проверка.** Оба значения получены из самого рабочего потока, а не заданы в
тесте константами. Попробуйте установить `worker.IsBackground = true` уже после
`worker.Join()` и убедитесь, что программа падает с `ThreadStateException`.

**Скриншот отсутствует:** свойства потока проверяются тестами, отдельный
снимок не добавляет информации.

**Если пошло не так.** Приоритет — только подсказка: операционная система
может его не учитывать. Тест проверяет значение свойства, а не скорость
выполнения. На некоторых системах `BelowNormal` может отображаться иначе,
тогда сравните с `ThreadPriority.Normal` и объясните различие.

### Шаг 4. Воспроизведите гонку и устраните её через Interlocked

**Зачем.** Общий счётчик без защиты теряет обновления. Это самая частая
ошибка в многопоточном коде, и её нужно уметь увидеть своими глазами.

**Выполните.** Создайте `RaceCounter.cs`:

```csharp
namespace Practice06;

public static class RaceCounter
{
    public static int RunUnsafe(int threads, int increments)
    {
        int value = 0;
        Thread[] workers = StartWorkers(threads, () =>
        {
            for (int n = 0; n < increments; n++)
            {
                value++;
            }
        });
        JoinAll(workers);
        return value;
    }

    public static int RunInterlocked(int threads, int increments)
    {
        int value = 0;
        Thread[] workers = StartWorkers(threads, () =>
        {
            for (int n = 0; n < increments; n++)
            {
                Interlocked.Increment(ref value);
            }
        });
        JoinAll(workers);
        return value;
    }

    private static Thread[] StartWorkers(int threads, Action work)
    {
        Thread[] workers = new Thread[threads];
        for (int i = 0; i < threads; i++)
        {
            workers[i] = new Thread(() => work());
            workers[i].Start();
        }

        return workers;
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

Создайте `RaceCounterTests.cs`:

```csharp
namespace Practice06.Tests;

public class RaceCounterTests
{
    [Fact]
    public void RunUnsafe_OdinPotok_BezPoter()
    {
        Assert.Equal(1_000, RaceCounter.RunUnsafe(1, 1_000));
    }

    [Fact]
    public void RunInterlocked_ChetyrePotoka_BezPoter()
    {
        Assert.Equal(100_000, RaceCounter.RunInterlocked(4, 25_000));
    }
}
```

Добавьте в `Program.cs`:

```csharp
const int threads = 4;
const int increments = 25_000;
Console.WriteLine(
    $"без защиты: {RaceCounter.RunUnsafe(threads, increments)} "
    + $"из {threads * increments}");
Console.WriteLine(
    $"Interlocked: {RaceCounter.RunInterlocked(threads, increments)}");
```

Запустите тесты и программу.

**Ожидаемый вывод.** Тесты:

```text
Passed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8
```

Программа (одно из фактических значений):

```text
без защиты: 73441 из 100000
Interlocked: 100000
```

Число после «без защиты» меняется от запуска к запуску: однажды оно может
оказаться равным 100000, но гарантии нет. `Interlocked` всегда даёт 100000.

**Проверка.** Запустите программу несколько раз. Небезопасный счётчик почти
всегда меньше ожидаемого, а `Interlocked` — ровно 100000. Тест на гонку
намеренно не проверяет `RunUnsafe` многопоточно: результат недетерминирован,
поэтому тест с одним потоком фиксирует базовую корректность, а исправление
проверяется на `RunInterlocked`.

**Скриншот отсутствует:** число потерянных обновлений нестабильно, и снимок
одного прогона вводил бы в заблуждение.

**Если пошло не так.** Если небезопасный счётчик всегда равен 100000,
увеличьте число потоков или инкрементов. Не пытайтесь «исправить» гонку
задержкой `Thread.Sleep` внутри цикла: она лишь меняет вероятность, но не
устраняет проблему.

### Шаг 5. Защитите счётчик через lock и организуйте ожидание через Monitor

**Зачем.** `lock` запрещает двум потокам одновременно входить в критическую
секцию, а `Monitor.Wait` и `PulseAll` позволяют потоку ждать изменения
условия без бесконечного опроса.

**Выполните.** Создайте `SafeCounter.cs`:

```csharp
namespace Practice06;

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

Создайте `OneSlotQueue.cs`:

```csharp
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
```

Создайте `SafeCounterTests.cs`:

```csharp
namespace Practice06.Tests;

public class SafeCounterTests
{
    [Fact]
    public void RunLocked_ChetyrePotoka_BezPoter()
    {
        Assert.Equal(100_000, SafeCounter.RunLocked(4, 25_000));
    }

    [Fact]
    public void Take_ZhdetPokaNePolozhat()
    {
        OneSlotQueue queue = new();
        string taken = string.Empty;
        Thread consumer = new(() => taken = queue.Take());
        consumer.Start();
        while ((consumer.ThreadState & ThreadState.WaitSleepJoin) == 0)
        {
            Thread.Sleep(1);
        }

        queue.Put("заказ");

        Assert.True(consumer.Join(TimeSpan.FromSeconds(5)));
        Assert.Equal("заказ", taken);
    }

    [Fact]
    public void Take_VozvrashchaetVPoradkeOcheredi()
    {
        OneSlotQueue queue = new();
        List<string> taken = [];
        Thread consumer = new(() =>
        {
            for (int i = 0; i < 3; i++)
            {
                taken.Add(queue.Take());
            }
        });
        consumer.Start();
        for (int i = 1; i <= 3; i++)
        {
            queue.Put($"заказ {i}");
        }

        Assert.True(consumer.Join(TimeSpan.FromSeconds(5)));
        Assert.Equal(
            new[] { "заказ 1", "заказ 2", "заказ 3" },
            taken);
    }
}
```

Добавьте в `Program.cs`:

```csharp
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
```

Запустите тесты и программу.

**Ожидаемый вывод.** Тесты:

```text
Passed!  - Failed:     0, Passed:    11, Skipped:     0, Total:    11
```

Программа добавляет строки:

```text
lock: 100000
потребитель: заказ 1
потребитель: заказ 2
потребитель: заказ 3
```

**Проверка.** Счётчик под `lock` не теряет обновлений, а потребитель
получает заказы строго в порядке постановки. Тест `Take_ZhdetPokaNePolozhat`
сначала доказывает, что потребитель действительно уснул на `Monitor.Wait`,
и только потом кладёт элемент.

**Скриншот.** Прогон тестов очереди и счётчика:

![Тесты lock и Monitor](assets/screenshots/3-p6/step05-lock.png)

**Если пошло не так.** Если заменить `while` на `if`, программа может
упасть при пробуждении без элемента: `Monitor.Wait` не гарантирует, что
условие всё ещё истинно. Не блокируйте на `this`, строке или типе: такой
объект может быть заблокирован снаружи, и вы получите взаимную блокировку.

### Шаг 6. Синхронизируйте потоки через Mutex

**Зачем.** `Mutex` умеет то же, что `lock`, но может работать между
процессами и поддерживает реентерабельность: один поток может захватить его
несколько раз и столько же раз освободить.

**Выполните.** Создайте `MutexCounter.cs`:

```csharp
namespace Practice06;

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

    public bool TryIncrementReentrant()
    {
        mutex.WaitOne();
        try
        {
            if (!mutex.WaitOne(TimeSpan.Zero))
            {
                return false;
            }

            try
            {
                value++;
                return true;
            }
            finally
            {
                mutex.ReleaseMutex();
            }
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
```

Создайте `MutexCounterTests.cs`:

```csharp
namespace Practice06.Tests;

public class MutexCounterTests
{
    [Fact]
    public void Mutex_ReentrantDlyaOdnogoPotoka()
    {
        using MutexCounter counter = new();

        bool reentered = counter.TryIncrementReentrant();

        Assert.True(reentered);
        Assert.Equal(1, counter.Value);
    }

    [Fact]
    public void Run_ChetyrePotoka_BezPoter()
    {
        Assert.Equal(100_000, MutexCounter.Run(4, 25_000));
    }
}
```

Добавьте в `Program.cs`:

```csharp
using Mutex mutex = new();
bool first = mutex.WaitOne(TimeSpan.Zero);
bool second = mutex.WaitOne(TimeSpan.Zero);
Console.WriteLine(
    $"Mutex: первый захват {first}, повторный {second}");
mutex.ReleaseMutex();
mutex.ReleaseMutex();

Console.WriteLine(
    $"Mutex-счётчик: {MutexCounter.Run(threads, increments)}");
```

Запустите тесты и программу.

**Ожидаемый вывод.** Тесты:

```text
Passed!  - Failed:     0, Passed:    13, Skipped:     0, Total:    13
```

Программа:

```text
Mutex: первый захват True, повторный True
Mutex-счётчик: 100000
```

**Проверка.** Второй `WaitOne` в том же потоке возвращает `true` из-за
реентерабельности, а счётчик под `Mutex` даёт ровно 100000. Тест
`Mutex_ReentrantDlyaOdnogoPotoka` вызывает `TryIncrementReentrant`:
счётчик повторно захватывает мьютекс и возвращает `true`, только если
захват удался, а значение счётчика после этого равно 1. Лишний
`ReleaseMutex` или `ReleaseMutex` из чужого потока дают
`ApplicationException`. Отсутствие второго `ReleaseMutex` после повторного
захвата исключения при `Dispose` не даёт, но мьютекс остаётся захваченным.

**Скриншот отсутствует:** реентерабельность и итог счётчика проверяются
тестами, изображение не нужно.

**Если пошло не так.** `ApplicationException` при `ReleaseMutex` означает,
что текущий поток не владеет мьютексом. Всегда освобождайте его в `finally`.
Помните, что `Mutex` медленнее `lock`: для синхронизации внутри одного
процесса достаточно `lock`.

### Шаг 7. Перенесите работу в пул потоков через Task

**Зачем.** Создание потока стоит дорого, а пул переиспользует готовые потоки.
`Task.Run` ставит работу в очередь, а `Task.WaitAll` ждёт завершения всех
задач.

**Выполните.** Создайте `TaskBatch.cs`:

```csharp
namespace Practice06;

public static class TaskBatch
{
    public static int Sum(int from, int to)
        => Enumerable.Range(from, to - from + 1).Sum();

    public static int[] RunSums()
    {
        Task<int> first = Task.Run(() => Sum(1, 10));
        Task<int> second = Task.Run(() => Sum(11, 20));
        Task<int> third = Task.Run(() => Sum(21, 30));
        Task.WaitAll(first, second, third);
        return [first.Result, second.Result, third.Result];
    }

    public static bool RunsInPool()
    {
        Task<bool> task = Task.Run(
            () => Thread.CurrentThread.IsThreadPoolThread);
        task.Wait();
        return task.Result;
    }
}
```

Создайте `TaskBatchTests.cs`:

```csharp
namespace Practice06.Tests;

public class TaskBatchTests
{
    [Fact]
    public void RunSums_VozvrashchaetSummyVPoryadke()
    {
        Assert.Equal(
            new[] { 55, 155, 255 },
            TaskBatch.RunSums());
    }

    [Fact]
    public void RunsInPool_VypolnyaetsyaNaPotokePula()
    {
        Assert.True(TaskBatch.RunsInPool());
    }
}
```

Добавьте в `Program.cs`:

```csharp
Console.WriteLine(
    $"Task суммы: {string.Join(", ", TaskBatch.RunSums())}");
Console.WriteLine($"Task в пуле: {TaskBatch.RunsInPool()}");
```

Запустите тесты и программу.

**Ожидаемый вывод.** Тесты:

```text
Passed!  - Failed:     0, Passed:    15, Skipped:     0, Total:    15
```

Программа:

```text
Task суммы: 55, 155, 255
Task в пуле: True
```

**Проверка.** Каждая задача считает свою сумму, а `WaitAll` гарантирует,
что все результаты готовы до чтения `Result`. Флаг `IsThreadPoolThread`
подтверждает, что задача выполнялась в пуле, а не в новом отдельном потоке.

**Скриншот отсутствует:** факт работы в пуле виден в булевом выводе, снимок
ничего не докажет.

**Если пошло не так.** Если прочитать `Result` до `WaitAll`, текущий поток
просто заблокируется на первой задаче — программа не упадёт, но потеряет
параллельность. Если задача бросила исключение, `Task.WaitAll` упакует его в
`AggregateException`: смотрите `InnerExceptions`, чтобы найти исходную
ошибку.

### Шаг 8. Сравните Thread и Task и проверьте завершение всех работ

**Зачем.** Нужно уметь доказать, что после ожидания не осталось ни живых
потоков, ни незавершённых задач. Иначе итоговые числа могут быть неполными,
а процесс — зависнуть.

**Выполните.** Создайте `ThreadTaskCompare.cs`:

```csharp
namespace Practice06;

public sealed record ThreadTaskReport(
    int ThreadTotal,
    int TaskTotal,
    bool AllThreadsFinished,
    bool AllTasksFinished);

public static class ThreadTaskCompare
{
    private const int Workers = 4;
    private const int Increments = 25_000;

    public static ThreadTaskReport Run()
    {
        int threadTotal = 0;
        Thread[] threads = new Thread[Workers];
        for (int i = 0; i < Workers; i++)
        {
            threads[i] = new Thread(() =>
            {
                for (int n = 0; n < Increments; n++)
                {
                    Interlocked.Increment(ref threadTotal);
                }
            });
            threads[i].Start();
        }

        foreach (Thread thread in threads)
        {
            thread.Join();
        }

        int taskTotal = 0;
        Task[] tasks = new Task[Workers];
        for (int i = 0; i < Workers; i++)
        {
            tasks[i] = Task.Run(() =>
            {
                for (int n = 0; n < Increments; n++)
                {
                    Interlocked.Increment(ref taskTotal);
                }
            });
        }

        Task.WaitAll(tasks);

        return new ThreadTaskReport(
            threadTotal,
            taskTotal,
            threads.All(thread => !thread.IsAlive),
            tasks.All(task => task.IsCompleted));
    }
}
```

Создайте `ThreadTaskCompareTests.cs`:

```csharp
namespace Practice06.Tests;

public class ThreadTaskCompareTests
{
    [Fact]
    public void Run_ItogiSovpadayut()
    {
        ThreadTaskReport report = ThreadTaskCompare.Run();

        Assert.Equal(100_000, report.ThreadTotal);
        Assert.Equal(100_000, report.TaskTotal);
    }

    [Fact]
    public void Run_VsePotokiIZadachiZaversheny()
    {
        ThreadTaskReport report = ThreadTaskCompare.Run();

        Assert.True(report.AllThreadsFinished);
        Assert.True(report.AllTasksFinished);
    }
}
```

Добавьте в `Program.cs`:

```csharp
ThreadTaskReport report = ThreadTaskCompare.Run();
Console.WriteLine(
    $"Thread: {report.ThreadTotal}, Task: {report.TaskTotal}");
Console.WriteLine(
    $"все потоки завершены: {report.AllThreadsFinished}, "
    + $"все задачи: {report.AllTasksFinished}");
```

Запустите тесты и программу.

**Ожидаемый вывод.** Тесты:

```text
Passed!  - Failed:     0, Passed:    17, Skipped:     0, Total:    17
```

Программа добавляет строки:

```text
Thread: 100000, Task: 100000
все потоки завершены: True, все задачи: True
```

**Проверка.** Оба итога равны 100000, потому что 4 исполнителя сделали по
25000 атомарных инкрементов. Флаги завершения доказаны через `IsAlive` для
потоков и `IsCompleted` для задач, а не через доверие к `Join` и `WaitAll` в
одиночку. Полный прогон:

![Итоговый прогон всех тестов](assets/screenshots/3-p6/step08-final.png)

**Скриншот.** Итоговый прогон `dotnet test` в каталоге решения.

**Если пошло не так.** Если итог меньше 100000, проверьте, что каждый поток и
каждая задача получают свой экземпляр счётчика через `Interlocked` и что
`Join` или `WaitAll` вызываются до чтения итогов. Не используйте `IsAlive`
сразу после `Start` как признак завершения: поток ещё может быть жив.

## Варианты заданий

Общий контракт один: в `ThreadTaskCompare` замените константы `Workers` и
`Increments`, а в `TaskBatch.RunSums` — диапазоны трёх задач. Счётчики под
`Interlocked`, `lock` и `Mutex` должны дать одинаковый итог, равный
произведению числа потоков на число инкрементов. Суммы задач зависят от
диапазонов. Эталон соответствует варианту 1.

| № | Данные | Приёмочный критерий | Контекст |
|---|--------|---------------------|----------|
| 1 | 4 потока × 25 000; Task: 1–10, 11–20, 21–30 | Interlocked, lock, Mutex: 100 000; Task: 55, 155, 255 | Учебный пример |
| 2 | 2 потока × 30 000; Task: 1–100, 101–200, 201–300 | Interlocked, lock, Mutex: 60 000; Task: 5050, 15050, 25050 | Журнал заявок |
| 3 | 3 потока × 20 000; Task: 5–15, 16–26, 27–37 | Interlocked, lock, Mutex: 60 000; Task: 110, 231, 352 | Счётчик обращений |
| 4 | 4 потока × 10 000; Task: 1–50, 51–100, 101–150 | Interlocked, lock, Mutex: 40 000; Task: 1275, 3775, 6275 | Аудит входов |
| 5 | 5 потоков × 20 000; Task: 10–20, 21–31, 32–42 | Interlocked, lock, Mutex: 100 000; Task: 165, 286, 407 | Очередь событий |
| 6 | 8 потоков × 12 500; Task: 100–200, 201–300, 301–400 | Interlocked, lock, Mutex: 100 000; Task: 15150, 25050, 35050 | Сканер портов |
| 7 | 2 потока × 50 000; Task: 2–4, 5–7, 8–10 | Interlocked, lock, Mutex: 100 000; Task: 9, 18, 27 | Проверка паролей |
| 8 | 3 потока × 15 000; Task: 1–9, 10–18, 19–27 | Interlocked, lock, Mutex: 45 000; Task: 45, 126, 207 | Журнал ошибок |
| 9 | 6 потоков × 10 000; Task: 11–20, 21–30, 31–40 | Interlocked, lock, Mutex: 60 000; Task: 155, 255, 355 | Мониторинг узла |
| 10 | 4 потока × 20 000; Task: 100–110, 111–120, 121–130 | Interlocked, lock, Mutex: 80 000; Task: 1155, 1155, 1255 | Сбор метрик |
| 11 | 5 потоков × 10 000; Task: 1–20, 21–40, 41–60 | Interlocked, lock, Mutex: 50 000; Task: 210, 610, 1010 | Резервное копирование |
| 12 | 2 потока × 40 000; Task: 31–40, 41–50, 51–60 | Interlocked, lock, Mutex: 80 000; Task: 355, 455, 555 | Проверка целостности |
| 13 | 10 потоков × 10 000; Task: 1–5, 6–10, 11–15 | Interlocked, lock, Mutex: 100 000; Task: 15, 40, 65 | Нагрузочный тест |
| 14 | 3 потока × 30 000; Task: 70–80, 81–90, 91–100 | Interlocked, lock, Mutex: 90 000; Task: 825, 855, 955 | Обработка пакетов |
| 15 | 7 потоков × 10 000; Task: 1000–1010, 1011–1020, 1021–1030 | Interlocked, lock, Mutex: 70 000; Task: 11055, 10155, 10255 | Инвентаризация |

Для варианта 10 суммы второй и третьей задач совпадают: 111 + 120 и 121 + 130
дают по 1155. Это не ошибка, а повод проверить, что вы не перепутали
диапазоны местами.

## Критерии оценки

| Критерий | Баллы |
|----------|-------|
| Сборка решения без ошибок и предупреждений | 10 |
| Все 17 тестов проходят | 20 |
| Поток создан через Thread, запущен Start и завершён Join | 8 |
| ThreadState сравнивается через маску, IsAlive проверен после Join | 8 |
| IsBackground и Priority настроены до Start | 7 |
| Гонка воспроизведена, Interlocked устраняет потери | 10 |
| lock защищает счётчик, Monitor.Wait вызван в while | 10 |
| Mutex освобождён в finally, реентерабельность показана | 10 |
| Task.Run и Task.WaitAll работают в пуле потоков | 7 |
| Thread и Task сравнены, завершение всех работ проверено | 5 |
| Вариант бригады выполнен и оформлен | 5 |
| **Итого** | **100** |

## Контрольные вопросы

1. Что делает `Start()` и зачем нужен `Join()`?
2. Почему `ThreadState` сравнивают через маску, а не строкой?
3. Чем фоновый поток отличается от переднего?
4. Почему `counter++` теряет обновления при работе нескольких потоков?
5. Чем `Interlocked` отличается от `lock`?
6. Зачем `Monitor.Wait` вызывают в цикле `while`?
7. Чем `Task.Run` отличается от `new Thread`?

## Ответы на контрольные вопросы

1. `Start()` переводит поток из состояния `Unstarted` в выполнение.
   `Join()` блокирует вызывающий поток до завершения этого потока, поэтому
   после него результат работы гарантированно виден.
2. `ThreadState` — это набор флагов (`Unstarted`, `Running`,
   `WaitSleepJoin`, `Stopped` и другие). Поток может одновременно иметь
   несколько флагов, поэтому проверяют `(state & ThreadState.WaitSleepJoin)
   != 0`, а не равенство одному значению.
3. Фоновый поток не удерживает процесс от завершения: когда все передние
   потоки закончились, программа выйдет и прервёт фоновые. Передний поток
   процесс обязан дождаться.
4. `counter++` состоит из чтения, сложения и записи. Два потока могут
   прочитать одно старое значение, оба прибавить единицу и записать один и
   тот же результат: одно обновление потеряется.
5. `Interlocked` выполняет одну атомарную операцию над переменной без
   блокировки. `lock` защищает целую критическую секцию, может охватывать
   несколько операций и работает с любым объектом-замком.
6. `Monitor.Wait` может проснуться не только от нужного условия: среда
   выполнения не гарантирует, что после пробуждения условие всё ещё
   истинно. Цикл `while` заставляет проверить его заново и при необходимости
   уснуть опять.
7. `new Thread` создаёт отдельный поток операционной системы.
   `Task.Run` ставит работу в очередь пула потоков, который переиспользует
   уже созданные потоки и умеет возвращать результат через `Result`.

## Требования к репозиторию

- Решение лежит в `solutions/practice-06` и собирается командой
  `dotnet build`.
- Тестовый проект ссылается на консольный, все 17 тестов проходят.
- Скриншоты лежат в `course/chapter-03/assets/screenshots/3-p6`.
- Каталоги `bin` и `obj` не коммитятся.
- Вариант бригады указан в отчёте, итоговые числа совпадают с таблицей.

## Материалы

- Лекция «Процессы и потоки» (`course/chapter-03/lecture-04.md`).
- Документация `Thread`:
  https://learn.microsoft.com/dotnet/api/system.threading.thread
- Документация `ThreadState`:
  https://learn.microsoft.com/dotnet/api/system.threading.threadstate
- Документация `Interlocked`:
  https://learn.microsoft.com/dotnet/api/system.threading.interlocked
- Документация `Monitor`:
  https://learn.microsoft.com/dotnet/api/system.threading.monitor
- Документация `Mutex`:
  https://learn.microsoft.com/dotnet/api/system.threading.mutex
- Документация `Task`:
  https://learn.microsoft.com/dotnet/api/system.threading.tasks.task
- Основы управляемых потоков:
  https://learn.microsoft.com/dotnet/standard/threading/managed-threading-basics
