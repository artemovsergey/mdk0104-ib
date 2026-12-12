---
id: "3-p8"
kind: practice
number: 13
title: "Использование Task и async/await"
hours: 2
prerequisites: ["3-l4"]
outcomes: ["ПК 1.3", "ОК 05"]
sources: []
file: "course/chapter-03/practice-08.md"
planned: false
---

# Практическая работа 13. Использование Task и async/await

**Тема:** асинхронное программирование в C#: `Task`, `async/await`, отмена
операций и обработка исключений.
**Аудитория:** ИБ-243, специальность 09.02.07 «Информационные системы и
программирование».
**Время:** 2 часа.
**Пререквизиты:** лекция «Основы многопоточности и асинхронности»
(занятие 10, `lecture-04.md`).
**Вариант:** номер варианта совпадает с номером бригады; таблица вариантов
находится в разделе «Варианты заданий».

## Цель работы

Научиться писать асинхронные методы, которые возвращают `Task` и
`Task<T>`, освобождают поток на время ожидания и корректно завершаются
при отмене или ошибке. Работа формирует ПК 1.3 (отладка программных
модулей специализированными средствами) и ОК 05 (устная и письменная
коммуникация на государственном языке: отчёт о прогоне и объяснение
причин зависания).

В результате вы:

- напишете `async`-метод с `await` и проверите результат тестом;
- сравните `Task.Run` и `new Thread` по признаку потока из пула;
- соберёте `Task.WhenAll` и `Task.WhenAny` и объясните порядок результатов;
- отмените операцию через `CancellationToken` до старта и после нескольких
  шагов;
- поймаете исключение из `await` и увидите `AggregateException` у
  `Task.Wait`;
- воспроизведёте потерю исключения из `async void`;
- получите взаимную блокировку на `.Result` и снимете её `ConfigureAwait(false)`;
- сведёте `Thread`, `Task` и `async/await` в один отчёт.

## Что должно получиться

Дерево решения:

```text
solutions/practice-08/
├── Practice08.slnx
├── src/Practice08/
│   ├── Practice08.csproj
│   ├── Program.cs
│   ├── ReportBuilder.cs
│   ├── PoolCompare.cs
│   ├── BatchRunner.cs
│   ├── CancellableWork.cs
│   ├── FailureLab.cs
│   ├── FireAndForget.cs
│   ├── SingleThreadContext.cs
│   ├── DeadlockLab.cs
│   └── ToolCompare.cs
└── tests/Practice08.Tests/
    ├── Practice08.Tests.csproj
    ├── ReportBuilderTests.cs
    ├── PoolCompareTests.cs
    ├── BatchRunnerTests.cs
    ├── CancellableWorkTests.cs
    ├── FailureLabTests.cs
    ├── FireAndForgetTests.cs
    ├── DeadlockLabTests.cs
    └── ToolCompareTests.cs
```

Итоговое состояние: `dotnet test solutions/practice-08/Practice08.slnx`
показывает 19 пройденных тестов, а `dotnet run --project
solutions/practice-08/src/Practice08` печатает отчёт по всем разобранным
механизмам.

## Теоретическая часть

**Task** описывает единицу работы, которая завершится позже: у неё есть
состояние (`Created`, `Running`, `RanToCompletion`, `Faulted`, `Canceled`)
и результат или исключение. **async/await** не создаёт поток: компилятор
превращает метод в машину состояний, при `await` подписывается на
завершение задачи и возвращает управление вызывающему коду. Продолжение
выполнится на потоке, который предоставит контекст синхронизации или пул.

**Пул потоков** переиспользует готовые потоки: `Task.Run` ставит работу в
очередь пула, а `new Thread` создаёт отдельный поток операционной системы.
**Task.WhenAll** ждёт все задачи и возвращает результаты в порядке
передачи, **Task.WhenAny** возвращает первую завершившуюся задачу.

**Отмена** в .NET кооперативная: `CancellationTokenSource` выставляет флаг,
а `CancellationToken` передают в методы, которые проверяют его в безопасных
точках. **Исключение** сохраняется внутри задачи: `await` выбрасывает
исходное исключение, а `Task.Wait` и `.Result` заворачивают его в
`AggregateException`. **async void** не возвращает задачу, поэтому
вызывающий код не может дождаться завершения или поймать ошибку.

Подробный разбор этих понятий и примеры с потоками - в лекции
[«Основы многопоточности и асинхронности»](lecture-04.md) (занятие 10).

## Пошаговая реализация

### Шаг 1. Напишите async-метод с Task и await

**Зачем.** Нужен проект, в котором асинхронный метод можно проверить
тестом, а не «на глаз». `ReportBuilder` собирает отчёт из строк: обрезает
пробелы, пропускает пустые строки и соединяет остальные. `await Task.Yield()`
на каждой строке имитирует точку, где метод отдаёт управление, поэтому
продолжение действительно проходит через механизм `await`, а не выполняется
целиком синхронно.

**Выполните.** В личной копии курса (каталог эталона `solutions/practice-08`
не трогайте; формат `slnx` поддерживает .NET SDK 9+, здесь 10.0):

```bash
mkdir -p solutions/practice-08
cd solutions/practice-08
dotnet new sln -n Practice08 --format slnx
dotnet new console -o src/Practice08
dotnet new xunit -o tests/Practice08.Tests
dotnet sln add src/Practice08/Practice08.csproj
dotnet sln add tests/Practice08.Tests/Practice08.Tests.csproj
dotnet add tests/Practice08.Tests reference src/Practice08
rm tests/Practice08.Tests/UnitTest1.cs
```

В PowerShell последняя команда выглядит так:
`Remove-Item tests/Practice08.Tests/UnitTest1.cs`.

Создайте `src/Practice08/ReportBuilder.cs`:

```csharp
namespace Practice08;

public static class ReportBuilder
{
    public static async Task<string> BuildAsync(IEnumerable<string> lines)
    {
        List<string> kept = new();
        foreach (string line in lines)
        {
            await Task.Yield();
            string trimmed = line.Trim();
            if (trimmed.Length > 0)
            {
                kept.Add(trimmed);
            }
        }

        await Task.Yield();
        return string.Join("; ", kept);
    }

    public static async Task<int> CountAsync(IEnumerable<string> lines)
    {
        string report = await BuildAsync(lines);
        return report.Length;
    }
}
```

Создайте `tests/Practice08.Tests/ReportBuilderTests.cs`:

```csharp
namespace Practice08.Tests;

public class ReportBuilderTests
{
    [Fact]
    public async Task BuildAsync_ObresaetProbely_IPropyskaetPustye()
    {
        string report =
            await ReportBuilder.BuildAsync([" первая ", "", "вторая"]);

        Assert.Equal("первая; вторая", report);
    }

    [Fact]
    public async Task CountAsync_PustojVhod_Nol()
    {
        Assert.Equal(0, await ReportBuilder.CountAsync([]));
    }
}
```

**Ожидаемый вывод.** При создании проектов:

```text
The template "Solution File" was created successfully.
The template "Console App" was created successfully.
The template "xUnit Test Project" was created successfully.
Project `src/Practice08/Practice08.csproj` added to the solution.
Project `tests/Practice08.Tests/Practice08.Tests.csproj` added to the solution.
```

Строки восстановления пакетов (`Restoring ...`, `Restore succeeded`) могут
появляться между этими сообщениями: их состав зависит от кэша NuGet.

**Проверка.** Запустите тесты первого шага:

```bash
dotnet test --nologo --filter "FullyQualifiedName~ReportBuilderTests"
```

Фрагмент вывода:

```text
Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2
```

Второй тест возвращает 0, потому что пустой список даёт пустую строку
отчёта. Обратите внимание: тестовый метод объявлен `async Task`, а не
`async void`, иначе xUnit не дождался бы его завершения.

**Скриншот.**

![Прогон ReportBuilderTests: два теста прошли](assets/screenshots/3-p8/step01-async.png)

**Если пошло не так.** Ошибка `CS0246: не найден тип ReportBuilder`
означает, что тестовый проект не видит библиотеку: проверьте
`dotnet list tests/Practice08.Tests reference` и повторите
`dotnet add tests/Practice08.Tests reference src/Practice08`. Если тест
падает с `Assert.Equal() Failure`, распечатайте входной список: возможно,
в нём есть строка из одних пробелов, которую `Trim` превращает в пустую,
и её нужно пропустить до добавления в `kept`.

### Шаг 2. Сравните Task.Run с new Thread

**Зачем.** `Task.Run` и `new Thread` выглядят похоже: оба выполняют код
параллельно. Разница в том, кто создаёт поток. Пул переиспользует готовые
потоки, а `new Thread` каждый раз создаёт новый поток операционной системы
с собственным стеком. Тест с `IsThreadPoolThread` показывает это различие
фактом, а не словами.

**Выполните.** Создайте `src/Practice08/PoolCompare.cs`:

```csharp
using System.Runtime.CompilerServices;

namespace Practice08;

public sealed record PoolReport(bool TaskRunInPool, bool NewThreadInPool);

public static class PoolCompare
{
    public static async Task<PoolReport> RunAsync()
    {
        bool taskRunInPool = await Task.Run(
            () => Thread.CurrentThread.IsThreadPoolThread);

        bool newThreadInPool = true;
        Thread own = new(
            () => newThreadInPool = Thread.CurrentThread.IsThreadPoolThread);
        own.Start();
        own.Join();

        return new PoolReport(taskRunInPool, newThreadInPool);
    }

    public static async Task<int> CaptureBeforeAwaitAsync(StrongBox<int> seen)
    {
        seen.Value = Environment.CurrentManagedThreadId;
        await Task.Yield();
        return Environment.CurrentManagedThreadId;
    }
}
```

Создайте `tests/Practice08.Tests/PoolCompareTests.cs`:

```csharp
using System.Runtime.CompilerServices;

namespace Practice08.Tests;

public class PoolCompareTests
{
    [Fact]
    public async Task RunAsync_TaskRunVPule_NewThreadNet()
    {
        PoolReport report = await PoolCompare.RunAsync();

        Assert.True(report.TaskRunInPool);
        Assert.False(report.NewThreadInPool);
    }

    [Fact]
    public async Task CaptureBeforeAwaitAsync_DoPervogoAwait_TotZhePotok()
    {
        int caller = Environment.CurrentManagedThreadId;
        StrongBox<int> seen = new();

        Task<int> task = PoolCompare.CaptureBeforeAwaitAsync(seen);

        Assert.Equal(caller, seen.Value);
        await task;
    }
}
```

**Ожидаемый вывод.** Компиляция без ошибок, прогон:

```text
Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2
```

**Проверка.** Выполните
`dotnet test --nologo --filter "FullyQualifiedName~PoolCompareTests"`.
Первый тест доказывает: код `Task.Run` выполняется на потоке пула, а код
`new Thread` - нет. Второй тест доказывает: до первого `await` асинхронный
метод выполняется синхронно на потоке вызывающего, поэтому
`CaptureBeforeAwaitAsync` успевает записать тот же `ManagedThreadId`, что
был у теста. После `await Task.Yield()` продолжение может получить другой
поток пула, и возвращённый идентификатор уже не обязан совпадать.

**Скриншот.** Снимок шага не снимался: обе проверки видны в выводе
`dotnet test`, а сводный прогон есть в шаге 8.

**Если пошло не так.** Если `TaskRunInPool` оказался `False`, проверьте,
что работа передаётся именно в `Task.Run`, а не вызывается напрямую:
прямой вызов лямбды выполнится на текущем потоке. Если `seen.Value` не
совпадает с `caller`, значит, вы записали идентификатор после `await`:
до первого `await` метод ещё не переключался на другой поток.

### Шаг 3. Соберите Task.WhenAll и Task.WhenAny

**Зачем.** Когда задач несколько, нужны два разных вопроса: «дождись всех»
и «кто закончил первым». `WhenAll` возвращает массив результатов в порядке
передачи задач, даже если завершились они в другом порядке. `WhenAny`
возвращает первую завершившуюся задачу, но не её значение: значение нужно
достать вторым `await`.

**Выполните.** Создайте `src/Practice08/BatchRunner.cs`:

```csharp
namespace Practice08;

public sealed record BatchReport(int Winner, int[] All);

public static class BatchRunner
{
    public static async Task<int[]> WhenAllOrderedAsync(
        params Task<int>[] tasks)
    {
        return await Task.WhenAll(tasks);
    }

    public static async Task<T> FirstCompletedAsync<T>(params Task<T>[] tasks)
    {
        Task<T> first = await Task.WhenAny(tasks);
        return await first;
    }

    public static async Task<BatchReport> RunControlledAsync()
    {
        TaskCompletionSource<int> first = new();
        TaskCompletionSource<int> second = new();
        TaskCompletionSource<int> third = new();

        Task<Task<int>> any = Task.WhenAny(first.Task, second.Task, third.Task);
        second.SetResult(20);
        Task<int> winner = await any;
        first.SetResult(10);
        third.SetResult(30);
        int[] all = await Task.WhenAll(first.Task, second.Task, third.Task);
        return new BatchReport(await winner, all);
    }
}
```

Создайте `tests/Practice08.Tests/BatchRunnerTests.cs`:

```csharp
namespace Practice08.Tests;

public class BatchRunnerTests
{
    [Fact]
    public async Task WhenAllOrderedAsync_PorjadokVhoda_NeMenjaetsja()
    {
        TaskCompletionSource<int> slow = new();
        TaskCompletionSource<int> fast = new();

        Task<int[]> all = BatchRunner.WhenAllOrderedAsync(slow.Task, fast.Task);
        fast.SetResult(2);
        slow.SetResult(1);

        Assert.Equal(new[] { 1, 2 }, await all);
    }

    [Fact]
    public async Task FirstCompletedAsync_VozvrashhaetZavershennujuPervoj()
    {
        TaskCompletionSource<string> slow = new();
        TaskCompletionSource<string> fast = new();

        Task<string> winner =
            BatchRunner.FirstCompletedAsync(slow.Task, fast.Task);
        fast.SetResult("быстрый");

        Assert.Equal("быстрый", await winner);
        slow.SetResult("медленный");
    }

    [Fact]
    public async Task RunControlledAsync_VyigryvaetVtoraja_VseVPorjadke()
    {
        BatchReport report = await BatchRunner.RunControlledAsync();

        Assert.Equal(20, report.Winner);
        Assert.Equal(new[] { 10, 20, 30 }, report.All);
    }
}
```

**Ожидаемый вывод.**

```text
Passed!  - Failed:     0, Passed:     3, Skipped:     0, Total:     3
```

**Проверка.** Выполните
`dotnet test --nologo --filter "FullyQualifiedName~BatchRunnerTests"`.
В первом тесте `slow` завершается последним, но массив всё равно равен
`[1, 2]`: порядок `WhenAll` задаёт порядок аргументов, а не порядок
завершения. В третьем тесте `second` завершается раньше остальных, поэтому
`WhenAny` возвращает именно её задачу с результатом 20.

**Скриншот.** Отдельного снимка нет: три проверки печатает сам
`dotnet test`; итог всего решения показан в шаге 8.

**Если пошло не так.** Если компилятор пишет, что `Task<int>` нельзя
преобразовать в `int`, вы забыли второй `await`: `WhenAny` возвращает
`Task<Task<T>>`, то есть задачу, результатом которой служит другая задача.
Если тест завис, значит, один из `TaskCompletionSource` так и не получил
результат: незавершённая задача держит `WhenAll` и `WhenAny` вечно.

### Шаг 4. Отмените операцию через CancellationToken

**Зачем.** Длительную операцию нужно уметь остановить: пользователь закрыл
окно, истёк таймаут, сервер выключается. Отмена в .NET кооперативная:
поток не убивают извне, а просят проверить флаг и выйти сам. Это оставляет
данные в согласованном состоянии и освобождает блокировки.

**Выполните.** Создайте `src/Practice08/CancellableWork.cs`:

```csharp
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
```

Создайте `tests/Practice08.Tests/CancellableWorkTests.cs`:

```csharp
namespace Practice08.Tests;

public class CancellableWorkTests
{
    [Fact]
    public async Task CountAsync_BezOtmeny_VseShagi()
    {
        Assert.Equal(
            5,
            await CancellableWork.CountAsync(5, CancellationToken.None));
    }

    [Fact]
    public async Task CountAsync_OtmenaDoStarta_BrosaetIskluchenieSTokenom()
    {
        using CancellationTokenSource cts = new();
        cts.Cancel();

        OperationCanceledException error =
            await Assert.ThrowsAnyAsync<OperationCanceledException>(
                () => CancellableWork.CountAsync(10, cts.Token));

        Assert.Equal(cts.Token, error.CancellationToken);
    }

    [Fact]
    public async Task CountAsync_OtmenaPosleTrehShagov_Ostanavlivaetsja()
    {
        using CancellationTokenSource cts = new();
        int last = 0;

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => CancellableWork.CountAsync(
                100,
                cts.Token,
                done =>
                {
                    last = done;
                    if (done == 3)
                    {
                        cts.Cancel();
                    }
                }));

        Assert.Equal(3, last);
    }

    [Fact]
    public async Task WaitForCancelAsync_Otmena_VozvrashhaetMinusOdin()
    {
        using CancellationTokenSource cts = new();
        Task<int> wait = CancellableWork.WaitForCancelAsync(cts.Token);
        cts.Cancel();

        Assert.Equal(-1, await wait);
    }
}
```

**Ожидаемый вывод.**

```text
Passed!  - Failed:     0, Passed:     4, Skipped:     0, Total:     4
```

**Проверка.** Выполните
`dotnet test --nologo --filter "FullyQualifiedName~CancellableWorkTests"`.
Третий тест показывает кооперативность: отмена запрошена из `onStep` после
третьего шага, и цикл завершается на проверке токена перед четвёртым.
`Task.Delay(Timeout.Infinite, token)` в `WaitForCancelAsync` не ждёт
бесконечно: отмена прерывает ожидание сразу.

**Скриншот.** Для этого шага снимок не делался: четыре проверки видны в
выводе `dotnet test`; сводный итог - в шаге 8.

**Если пошло не так.** Если тест с отменой до старта падает, проверьте,
что `cts.Cancel()` вызван до передачи токена в метод. Если `catch` ловит
чужое исключение, добавьте фильтр `when (error.CancellationToken == token)`:
так таймаут от `Task.Delay` не перепутается с отменой пользователя. Если
метод не реагирует на отмену, значит, `ThrowIfCancellationRequested` нет
внутри цикла: одного флага недостаточно, его нужно проверять.

### Шаг 5. Разберите исключения в async

**Зачем.** Ошибка внутри задачи не исчезает: она сохраняется в `Task` и
возвращается тому, кто ждёт результата. Способ ожидания меняет форму
исключения. `await` выбрасывает исходное исключение, а `Task.Wait` и
`.Result` заворачивают его в `AggregateException`. Это различие важно при
отладке: `catch (InvalidOperationException)` не поймает то, что пришло из
`Wait`.

**Выполните.** Создайте `src/Practice08/FailureLab.cs`:

```csharp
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
```

Создайте `tests/Practice08.Tests/FailureLabTests.cs`:

```csharp
namespace Practice08.Tests;

public class FailureLabTests
{
    [Fact]
    public async Task FailAsync_Await_BrosaetIskhodnoe()
    {
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => FailureLab.FailAsync());
    }

    [Fact]
    public async Task CatchWithAwaitAsync_LovitIskhodnoe()
    {
        Assert.Equal("сбой загрузки", await FailureLab.CatchWithAwaitAsync());
    }

    [Fact]
    public void CatchWithWait_PoluchaetAggregateException()
    {
        Assert.Equal(
            "InvalidOperationException: сбой загрузки",
            FailureLab.CatchWithWait());
    }
}
```

**Ожидаемый вывод.**

```text
Passed!  - Failed:     0, Passed:     3, Skipped:     0, Total:     3
```

**Проверка.** Выполните
`dotnet test --nologo --filter "FullyQualifiedName~FailureLabTests"`.
Первый тест подтверждает тип: из `await` приходит именно
`InvalidOperationException`. Третий тест подтверждает обёртку: `Wait`
даёт `AggregateException`, внутри которой лежит исходное исключение с
сохранённым сообщением.

**Скриншот.** Снимка нет: три проверки подтверждает `dotnet test`;
общий прогон запечатлён в шаге 8.

**Если пошло не так.** Если `catch (InvalidOperationException)` не срабатывает
рядом с `task.Wait()`, добавьте `catch (AggregateException)` и разберите
`InnerExceptions`. Если задача упала, но исключение не наблюдается, вы ни
разу не дождались её: необработанная ошибка задачи проявится позже и в
другом месте.

### Шаг 6. Убедитесь, чем опасен async void

**Зачем.** `async void` выглядит как обычный асинхронный метод, но не
возвращает задачу. Вызывающий не может ни дождаться его, ни поймать его
исключение: ошибка уходит в контекст синхронизации или в пул потоков и
там теряется, а в худшем случае завершает процесс. Допустимое применение
`async void` - только обработчик события, где задача никому не нужна.

**Выполните.** Создайте `src/Practice08/FireAndForget.cs`:

```csharp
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
```

Создайте `tests/Practice08.Tests/FireAndForgetTests.cs`:

```csharp
namespace Practice08.Tests;

public class FireAndForgetTests
{
    [Fact]
    public void StartBroken_AsyncVoid_IskluchenieNeVidnoVyzyvajushhemu()
    {
        CapturingContext context = new();
        SynchronizationContext? old = SynchronizationContext.Current;
        SynchronizationContext.SetSynchronizationContext(context);
        try
        {
            FireAndForget.StartBroken();

            InvalidOperationException error =
                Assert.IsType<InvalidOperationException>(context.Error);
            Assert.Equal("ошибка в async void", error.Message);
        }
        finally
        {
            SynchronizationContext.SetSynchronizationContext(old);
        }
    }

    [Fact]
    public async Task RunGuardedAsync_AsyncTask_LovitOshibku()
    {
        Assert.Equal(
            "ошибка в async Task",
            await FireAndForget.RunGuardedAsync());
    }
}
```

**Ожидаемый вывод.**

```text
Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2
```

**Проверка.** Выполните
`dotnet test --nologo --filter "FullyQualifiedName~FireAndForgetTests"`.
В первом тесте исключение из `async void` попало не в вызывающий код, а в
`CapturingContext.Post`, откуда его достали через `context.Error`. Второй
тест показывает правильный вариант: `async Task` возвращает задачу, и
`await` в `RunGuardedAsync` ловит ошибку обычным `catch`.

**Скриншот.** Не снимался: две проверки видны в выводе `dotnet test`;
итоговый прогон решения - в шаге 8.

**Если пошло не так.** Если тест падает с необработанным исключением,
значит, пользовательский контекст не установлен или не перехватывает
`Post`: без него исключение из `async void` уйдёт в пул потоков. Если
`context.Error` равен `null`, вы, вероятно, вызвали `LogSafeAsync` и не
дождались задачи, вместо `StartBroken`.

### Шаг 7. Воспроизведите блокировку на .Result и снимите её ConfigureAwait

**Зачем.** `.Result` и `.Wait` блокируют поток до завершения задачи. Если
продолжение задачи должно выполниться на том же потоке (так работает
контекст синхронизации в UI), поток ждёт сам себя: это и есть взаимная
блокировка. `ConfigureAwait(false)` сообщает, что продолжение не обязано
возвращаться в исходный контекст, и блокировка исчезает. В консольной
программе контекста нет, поэтому для демонстрации в тесте создан
однопоточный `SingleThreadContext`.

**Выполните.** Создайте `src/Practice08/SingleThreadContext.cs`:

```csharp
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
```

Создайте `src/Practice08/DeadlockLab.cs`:

```csharp
namespace Practice08;

public sealed record DeadlockReport(
    bool FinishedBeforePump,
    bool WorkerFinished,
    int Result);

public static class DeadlockLab
{
    public static async Task<int> MultiplyAsync(Task<int> source)
    {
        int value = await source;
        return value * 10;
    }

    public static async Task<int> MultiplyNoContextAsync(Task<int> source)
    {
        int value = await source.ConfigureAwait(false);
        return value * 10;
    }

    public static DeadlockReport RunBlocked()
    {
        SingleThreadContext context = new();
        TaskCompletionSource<int> source = new();
        using ManualResetEventSlim ready = new(false);
        using ManualResetEventSlim gate = new(false);
        int result = 0;
        Thread worker = new(() =>
        {
            SynchronizationContext.SetSynchronizationContext(context);
            Task<int> task = MultiplyAsync(source.Task);
            ready.Set();
            gate.Wait();
            result = task.Result;
        });
        worker.Start();
        ready.Wait();
        source.SetResult(4);
        gate.Set();
        bool finishedBeforePump = worker.Join(TimeSpan.Zero);
        context.RunPending();
        bool finishedAfterPump = worker.Join(TimeSpan.FromSeconds(5));
        return new DeadlockReport(
            finishedBeforePump, finishedAfterPump, result);
    }

    public static DeadlockReport RunNoContext()
    {
        SingleThreadContext context = new();
        TaskCompletionSource<int> source = new();
        using ManualResetEventSlim ready = new(false);
        int result = 0;
        Thread worker = new(() =>
        {
            SynchronizationContext.SetSynchronizationContext(context);
            Task<int> task = MultiplyNoContextAsync(source.Task);
            ready.Set();
            result = task.Result;
        });
        worker.Start();
        ready.Wait();
        source.SetResult(4);
        bool finishedWithoutPump = worker.Join(TimeSpan.FromSeconds(5));
        return new DeadlockReport(false, finishedWithoutPump, result);
    }
}
```

Создайте `tests/Practice08.Tests/DeadlockLabTests.cs`:

```csharp
namespace Practice08.Tests;

public class DeadlockLabTests
{
    [Fact]
    public void RunBlocked_DoProkachkiKonteksta_Stoit()
    {
        DeadlockReport report = DeadlockLab.RunBlocked();

        Assert.False(report.FinishedBeforePump);
        Assert.True(report.WorkerFinished);
        Assert.Equal(40, report.Result);
    }

    [Fact]
    public void RunNoContext_ConfigureAwaitFalse_NeStoit()
    {
        DeadlockReport report = DeadlockLab.RunNoContext();

        Assert.True(report.WorkerFinished);
        Assert.Equal(40, report.Result);
    }
}
```

**Ожидаемый вывод.**

```text
Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2
```

**Проверка.** Выполните
`dotnet test --nologo --filter "FullyQualifiedName~DeadlockLabTests"`.
`RunBlocked` сначала возвращает `FinishedBeforePump = False`: поток worker
стоит на `.Result`, а продолжение `MultiplyAsync` лежит в очереди контекста,
которую никто не разбирает. После `RunPending()` продолжение выполняется,
`Join` возвращает `true`, результат равен 40. `RunNoContext` обходится без
прокачки: `ConfigureAwait(false)` отпустил продолжение в пул, и worker
завершается сам.

**Скриншот.**

![DeadlockLabTests: до прокачки контекста поток стоит, после - завершается](assets/screenshots/3-p8/step07-deadlock.png)

**Если пошло не так.** Если в `RunBlocked` поле `WorkerFinished` равно
`false`, значит, `RunPending` не вызван или продолжение поставлено в другой
контекст.
Если тест висит бесконечно, замените `.Result` на ожидание с таймаутом в
отладочной копии и проверьте, какой поток держит задачу. В реальном UI
лечение то же: не блокировать поток контекста, а использовать `await`.

### Шаг 8. Сравните Thread, Task и async в одном отчёте

**Зачем.** Отдельные механизмы понятны, но выбор делают на сравнении.
Итоговый отчёт собирает все инструменты вместе: `Thread` для собственного
потока, `Task.Run` для работы в пуле, `async/await` для ожидания без
блокировки, `WhenAll` для набора задач, `CancellationToken` для остановки
и `await` для исключений.

**Выполните.** Создайте `src/Practice08/ToolCompare.cs`:

```csharp
namespace Practice08;

public sealed record ToolReport(
    int ThreadValue,
    int TaskRunValue,
    int AsyncValue,
    int OrderedTotal,
    bool Canceled,
    string FailureType);

public static class ToolCompare
{
    public static async Task<ToolReport> RunAsync()
    {
        int threadValue = 0;
        Thread thread = new(() => threadValue = 1);
        thread.Start();
        thread.Join();

        int taskRunValue = await Task.Run(() => 2);
        int asyncValue = await AddAsync(1, 2);
        int[] ordered = await Task.WhenAll(
            FromValue(3), FromValue(1), FromValue(2));

        using CancellationTokenSource cts = new();
        cts.Cancel();
        bool canceled = false;
        try
        {
            await CancellableWork.CountAsync(10, cts.Token);
        }
        catch (OperationCanceledException)
        {
            canceled = true;
        }

        string failureType;
        try
        {
            await FailureLab.FailAsync();
            failureType = "нет";
        }
        catch (InvalidOperationException)
        {
            failureType = nameof(InvalidOperationException);
        }

        return new ToolReport(
            threadValue,
            taskRunValue,
            asyncValue,
            ordered.Sum(),
            canceled,
            failureType);
    }

    private static async Task<int> AddAsync(int left, int right)
    {
        await Task.Yield();
        return left + right;
    }

    private static async Task<int> FromValue(int value)
    {
        await Task.Yield();
        return value;
    }
}
```

Замените `src/Practice08/Program.cs`:

```csharp
using Practice08;

Console.WriteLine("== async и await ==");
string report = await ReportBuilder.BuildAsync([" первая ", "", "вторая"]);
Console.WriteLine($"отчёт: {report}");

Console.WriteLine("== Task.Run и Thread ==");
PoolReport pool = await PoolCompare.RunAsync();
Console.WriteLine($"Task.Run в пуле: {pool.TaskRunInPool}");
Console.WriteLine($"новый Thread в пуле: {pool.NewThreadInPool}");

Console.WriteLine("== WhenAll и WhenAny ==");
BatchReport batch = await BatchRunner.RunControlledAsync();
Console.WriteLine($"WhenAny вернул: {batch.Winner}");
Console.WriteLine($"WhenAll собрал: {string.Join(", ", batch.All)}");

Console.WriteLine("== Отмена ==");
using CancellationTokenSource cts = new();
cts.Cancel();
try
{
    await CancellableWork.CountAsync(1000, cts.Token);
}
catch (OperationCanceledException)
{
    Console.WriteLine("работа отменена");
}

Console.WriteLine("== Исключения ==");
Console.WriteLine($"await: {await FailureLab.CatchWithAwaitAsync()}");
Console.WriteLine($"Wait: {FailureLab.CatchWithWait()}");

Console.WriteLine("== async void ==");
CapturingContext context = new();
SynchronizationContext.SetSynchronizationContext(context);
FireAndForget.StartBroken();
SynchronizationContext.SetSynchronizationContext(null);
Console.WriteLine($"async void потерял: {context.Error?.Message}");

Console.WriteLine("== .Result и ConfigureAwait ==");
DeadlockReport blocked = DeadlockLab.RunBlocked();
Console.WriteLine(
    $"до прокачки контекста завершился: {blocked.FinishedBeforePump}");
Console.WriteLine(
    $"после прокачки: {blocked.WorkerFinished}, итог {blocked.Result}");
DeadlockReport noContext = DeadlockLab.RunNoContext();
Console.WriteLine(
    $"ConfigureAwait(false): {noContext.WorkerFinished}, " +
    $"итог {noContext.Result}");

Console.WriteLine("== Итог ==");
ToolReport tools = await ToolCompare.RunAsync();
Console.WriteLine(
    $"Thread: {tools.ThreadValue}, Task.Run: {tools.TaskRunValue}, " +
    $"async: {tools.AsyncValue}");
Console.WriteLine(
    $"WhenAll сумма: {tools.OrderedTotal}, отмена: {tools.Canceled}, " +
    $"сбой: {tools.FailureType}");
```

Создайте `tests/Practice08.Tests/ToolCompareTests.cs`:

```csharp
namespace Practice08.Tests;

public class ToolCompareTests
{
    [Fact]
    public async Task RunAsync_ItogovajaSvodka_Sohoditsja()
    {
        ToolReport report = await ToolCompare.RunAsync();

        Assert.Equal(1, report.ThreadValue);
        Assert.Equal(2, report.TaskRunValue);
        Assert.Equal(3, report.AsyncValue);
        Assert.Equal(6, report.OrderedTotal);
        Assert.True(report.Canceled);
        Assert.Equal("InvalidOperationException", report.FailureType);
    }
}
```

**Ожидаемый вывод.** Полный прогон `dotnet test`:

```text
Passed!  - Failed:     0, Passed:    19, Skipped:     0, Total:    19
```

Прогон `dotnet run --project solutions/practice-08/src/Practice08`:

```text
== async и await ==
отчёт: первая; вторая
== Task.Run и Thread ==
Task.Run в пуле: True
новый Thread в пуле: False
== WhenAll и WhenAny ==
WhenAny вернул: 20
WhenAll собрал: 10, 20, 30
== Отмена ==
работа отменена
== Исключения ==
await: сбой загрузки
Wait: InvalidOperationException: сбой загрузки
== async void ==
async void потерял: ошибка в async void
== .Result и ConfigureAwait ==
до прокачки контекста завершился: False
после прокачки: True, итог 40
ConfigureAwait(false): True, итог 40
== Итог ==
Thread: 1, Task.Run: 2, async: 3
WhenAll сумма: 6, отмена: True, сбой: InvalidOperationException
```

**Проверка.** Вернитесь из каталога решения в корень курса и выполните:

```bash
cd ../..
dotnet test solutions/practice-08/Practice08.slnx --nologo
dotnet run --project solutions/practice-08/src/Practice08
```

Первая команда должна показать 19 пройденных тестов, вторая - отчёт выше. Итог
`ToolCompareTests` подтверждает, что все инструменты дали ожидаемые числа:
`Thread` вернул 1, `Task.Run` - 2, асинхронный метод - 3, `WhenAll` собрал
сумму 6, отмена сработала, исключение из `await` пришло исходным типом.

**Скриншот.**

![Полный прогон решения: 19 тестов прошли](assets/screenshots/3-p8/step08-final.png)

**Если пошло не так.** Если `dotnet run` не собирается, проверьте, что
`Program.cs` содержит top-level `await` и проект консольный. Если тестов
меньше 19, значит, часть файлов не попала в тестовый проект: выполните
`dotnet test` с обычной подробностью и посмотрите, какие классы найдены.
Если `WhenAll сумма` отличается от 6, проверьте порядок аргументов
`FromValue`: сумма не зависит от порядка, а сам массив `ordered` зависит.

## Варианты заданий

Номер варианта совпадает с номером бригады. Контракт общий: меняются числа
и предметная область, структура решения остаётся прежней. В каждом
варианте:

- в `BatchRunner.RunControlledAsync` замените значения 10, 20, 30 на
  свои A, B и C;
- в тесте `CountAsync_OtmenaPosleTrehShagov_Ostanavlivaetsja` отменяйте
  работу после N шагов и ожидайте N;
- в `ReportBuilder.BuildAsync` замените разделитель `"; "` на указанный
  в варианте;
- в `ToolCompare.RunAsync` проверьте, что сумма упорядоченных значений
  равна A + B + C;
- после выбора варианта обновите константы в `src/` и ожидаемые значения
  в соответствующих тестах (`BatchRunnerTests`, `ReportBuilderTests`,
  `ToolCompareTests`, при необходимости другие), чтобы `dotnet test`
  оставался зелёным.

Эталон проверен на базовых значениях из шагов практики. Данные варианта
отличаются от них: например, в варианте 1 сумма `ToolCompare` равна 60,
а эталон и его тест дают 6. После выбора варианта обновите и код, и тесты
(см. пункт выше).

| № | Данные | Приёмочный критерий | Контекст |
|---|--------|---------------------|----------|
| 1 | A=10, B=20, C=30; N=3; разделитель `; ` | WhenAny = 20; WhenAll = 10, 20, 30; отмена на 3; сумма 60 | Учебный эталон |
| 2 | A=5, B=15, C=25; N=5; разделитель ` \| ` | WhenAny = 15; WhenAll = 5, 15, 25; отмена на 5; сумма 45 | Банковские переводы |
| 3 | A=1, B=2, C=3; N=2; разделитель `, ` | WhenAny = 2; WhenAll = 1, 2, 3; отмена на 2; сумма 6 | Очередь заявок |
| 4 | A=100, B=200, C=300; N=10; разделитель `; ` | WhenAny = 200; WhenAll = 100, 200, 300; отмена на 10; сумма 600 | Склад товаров |
| 5 | A=7, B=8, C=9; N=4; разделитель ` / ` | WhenAny = 8; WhenAll = 7, 8, 9; отмена на 4; сумма 24 | Датчики температуры |
| 6 | A=12, B=24, C=36; N=6; разделитель `; ` | WhenAny = 24; WhenAll = 12, 24, 36; отмена на 6; сумма 72 | Билетная касса |
| 7 | A=3, B=6, C=9; N=7; разделитель ` \| ` | WhenAny = 6; WhenAll = 3, 6, 9; отмена на 7; сумма 18 | Логи сервера |
| 8 | A=40, B=50, C=60; N=8; разделитель `, ` | WhenAny = 50; WhenAll = 40, 50, 60; отмена на 8; сумма 150 | Платёжный шлюз |
| 9 | A=11, B=22, C=33; N=9; разделитель `; ` | WhenAny = 22; WhenAll = 11, 22, 33; отмена на 9; сумма 66 | Опрос устройств |
| 10 | A=2, B=4, C=8; N=1; разделитель ` / ` | WhenAny = 4; WhenAll = 2, 4, 8; отмена на 1; сумма 14 | Конвейер отгрузки |
| 11 | A=15, B=25, C=35; N=12; разделитель `; ` | WhenAny = 25; WhenAll = 15, 25, 35; отмена на 12; сумма 75 | Мониторинг сети |
| 12 | A=6, B=12, C=18; N=15; разделитель ` \| ` | WhenAny = 12; WhenAll = 6, 12, 18; отмена на 15; сумма 36 | Обработка платежей |
| 13 | A=9, B=18, C=27; N=20; разделитель `, ` | WhenAny = 18; WhenAll = 9, 18, 27; отмена на 20; сумма 54 | Кластер серверов |
| 14 | A=50, B=100, C=150; N=25; разделитель `; ` | WhenAny = 100; WhenAll = 50, 100, 150; отмена на 25; сумма 300 | Резервное копирование |
| 15 | A=4, B=5, C=6; N=30; разделитель ` / ` | WhenAny = 5; WhenAll = 4, 5, 6; отмена на 30; сумма 15 | Сбор метрик |

Для проверки варианта приложите скриншот прогона `dotnet test` с вашими
числами и коротко объясните, почему `WhenAll` сохраняет порядок аргументов,
а `WhenAny` возвращает не тот результат, который завершился первым по
номеру, а тот, который завершился первым по времени.

## Критерии оценки

| Критерий | Баллы |
|----------|-------|
| Решение создано, проекты src и tests связаны, `dotnet test` запускается | 10 |
| Шаг 1: async-метод с `Task` и `await`, тесты `ReportBuilderTests` зелёные | 10 |
| Шаг 2: `Task.Run` и `new Thread` сравнены, тесты `PoolCompareTests` зелёные | 10 |
| Шаг 3: `WhenAll` и `WhenAny`, порядок результатов сохранён | 10 |
| Шаг 4: `CancellationToken`, отмена до старта и после шагов | 15 |
| Шаг 5: `await` ловит исходное исключение, `Wait` даёт `AggregateException` | 10 |
| Шаг 6: `async void` и `async Task` сравнены, потеря исключения наблюдена | 10 |
| Шаг 7: `.Result` блокирует, `ConfigureAwait(false)` снимает зависимость | 15 |
| Шаг 8: итоговое сравнение, полный прогон 19 тестов, отчёт программы | 5 |
| Вариант выполнен по своим данным, приёмочный критерий соблюдён | 5 |
| **Итого** | **100** |

## Контрольные вопросы

1. Что возвращает асинхронный метод и что означает тип `Task<T>`?
2. Создаёт ли `await` новый поток и что происходит с потоком на время
   ожидания?
3. Чем `Task.Run` отличается от `new Thread` и когда нужен каждый?
4. Чем `Task.WhenAll` отличается от `Task.WhenAny` и что возвращает
   каждый?
5. Как работает отмена через `CancellationToken` и почему её называют
   кооперативной?
6. Чем исключение из `await` отличается от исключения из `Task.Wait`?
7. Почему `async void` опасен и почему `.Result` в асинхронном коде может
   привести к взаимной блокировке?

## Ответы на контрольные вопросы

1. Асинхронный метод возвращает `Task` или `Task<T>`: объект, который
   представляет незавершённую работу. `Task<T>` дополнительно хранит
   результат типа `T`; у `Task` результата нет. `await` ждёт задачу и
   возвращает её результат, а исключение из задачи выбрасывает заново.
2. Нет. `async/await` не создаёт поток: при `await` метод возвращает
   управление вызывающему, а поток освобождается для другой работы.
   Продолжение выполнится на потоке, который предоставит контекст
   синхронизации или пул потоков.
3. `Task.Run` ставит работу в пул переиспользуемых потоков, а
   `new Thread` создаёт отдельный поток операционной системы со своим
   стеком. Пул дешевле для коротких операций, собственный поток нужен для
   долгой работы, особого приоритета или `IsBackground`-настройки.
4. `Task.WhenAll` ждёт завершения всех задач и возвращает массив
   результатов в порядке аргументов. `Task.WhenAny` ждёт первую
   завершившуюся задачу и возвращает её саму как `Task<Task<T>>`, поэтому
   результат достают вторым `await`.
5. `CancellationTokenSource` выставляет флаг, а `CancellationToken`
   передают в операцию. Операция сама проверяет
   `ThrowIfCancellationRequested` или передаёт токен в ожидание вроде
   `Task.Delay`. Отмена кооперативная, потому что поток не убивают извне:
   он завершается в безопасной точке, освобождая ресурсы.
6. `await` выбрасывает исходное исключение с сохранённым стеком, поэтому
   его ловит `catch (InvalidOperationException)`. `Task.Wait` и `.Result`
   заворачивают ошибку в `AggregateException`, и исходное исключение
   достают из `InnerExceptions`.
7. `async void` не возвращает задачу: вызывающий не может дождаться
   завершения или поймать исключение, и ошибка уходит в контекст или пул.
   `.Result` блокирует поток; если продолжение задачи должно выполниться
   на том же потоке контекста, поток ждёт сам себя. Лечение - `await`
   вместо блокировки и `ConfigureAwait(false)` там, где контекст не нужен.

## Требования к репозиторию

- Каталог `solutions/practice-08` с файлом `Practice08.slnx` и проектами
  `src/Practice08` и `tests/Practice08.Tests`.
- `dotnet test solutions/practice-08/Practice08.slnx` из корня курса
  завершается успешно.
- Три скриншота в `course/chapter-03/assets/screenshots/3-p8/`.
- В README решения или отдельном файле указаны номер варианта и фактический
  прогон с вашими числами.

## Материалы

- [Лекция «Основы многопоточности и асинхронности» (занятие 10)](lecture-04.md)
- [Эталон решения `solutions/practice-08`](../../solutions/practice-08)
- [Асинхронное программирование](https://learn.microsoft.com/ru-ru/dotnet/csharp/asynchronous-programming/)
- [Класс Task](https://learn.microsoft.com/ru-ru/dotnet/api/system.threading.tasks.task)
- [Task.WhenAll](https://learn.microsoft.com/ru-ru/dotnet/api/system.threading.tasks.task.whenall)
- [Task.WhenAny](https://learn.microsoft.com/ru-ru/dotnet/api/system.threading.tasks.task.whenany)
- [CancellationToken](https://learn.microsoft.com/ru-ru/dotnet/api/system.threading.cancellationtoken)
- [ConfigureAwait](https://learn.microsoft.com/ru-ru/dotnet/api/system.threading.tasks.task.configureawait)
- [Сценарии асинхронного программирования](https://learn.microsoft.com/ru-ru/dotnet/csharp/asynchronous-programming/async-scenarios)
