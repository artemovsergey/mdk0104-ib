---
id: "1-p2"
kind: practice
number: 4
title: "Управление потоком выполнения"
hours: 2
prerequisites: []
outcomes: ["ПК 1.3", "ОК 02"]
sources: []
file: "course/chapter-01/practice-02.md"
planned: false
---

# Практическая работа 2. Управление потоком выполнения

**Тема:** ветвления `if`/`else if`/`else` и тернарный оператор, оператор `switch`
и `switch`-выражение, циклы `for`, `while`, `do-while`, `foreach`, `break`,
`continue`, вложенные циклы.

**Аудитория:** студенты группы ИБ-243, специальность 09.02.07
«Информационные системы и программирование».

**Время:** 2 часа.

**Пререквизиты:** лекция 2 «Условные выражения, циклы и структуры данных».

## Цель работы

Собрать консольное приложение и проект тестов, которые разбирают журнал
событий: выбирают вердикт по баллам, определяют уровень события, ищут первую
ошибку, считают попытки и обходят сетку узлов.

Работа формирует ПК 1.3 «Выполнять отладку программных модулей с
использованием специализированных программных средств» и ОК 02 «Использовать
современные средства поиска, анализа и интерпретации информации, и
информационные технологии для выполнения задач профессиональной
деятельности».

В результате вы:

- напишете цепочку `if`/`else if`/`else` и научитесь ставить условия по
  порядку;
- сравните оператор `switch` и `switch`-выражение, увидите предупреждение
  CS8509 и поймёте, зачем нужна ветка `_`;
- пройдёте циклом `for` по индексам и поймаете ошибку на единицу;
- остановите `while` через `break` и научитесь отличать «не найдено» от
  индекса 0;
- убедитесь, что `do-while` выполняет тело хотя бы один раз;
- отфильтруете коллекцию через `foreach` и `continue`;
- соберёте вложенные циклы с `break` во внутреннем цикле.

## Что должно получиться

Решение `Practice02.slnx` из двух проектов: консольного `src/Practice02` и
тестового `tests/Practice02.Tests`. В консольном проекте два файла:
`Program.cs` и `FlowControl.cs`. В тестовом один: `FlowControlTests.cs`.

```text
practice-02/
├── Practice02.slnx
├── src/Practice02/
│   ├── Practice02.csproj
│   ├── FlowControl.cs
│   └── Program.cs
└── tests/Practice02.Tests/
    ├── Practice02.Tests.csproj
    └── FlowControlTests.cs
```

К концу работы `dotnet test` показывает 17 зелёных тестов, а `dotnet run`
печатает вердикты, уровни событий, счётчики журнала и разбор сетки узлов.

## Теоретическая часть

Цепочка `if`/`else if`/`else` выполняет первую ветку, условие которой
истинно. Поэтому строгие условия ставят выше мягких: иначе `score >= 60`
перехватит все баллы больше 60 и до проверки `score >= 90` дело не дойдёт.

Оператор `switch` сравнивает одно значение с набором вариантов, а каждая
ветка заканчивается `break`, `return` или `throw`. `switch`-выражение
возвращает значение. Если в нём нет ветки `_`, компилятор предупреждает
(CS8509), что покрыты не все значения, а неизвестное значение во время
выполнения вызовет `SwitchExpressionException`.

Цикл `for` удобен, когда число шагов известно и нужен индекс. `while`
проверяет условие до тела, `do-while` — после, поэтому тело `do-while`
выполняется хотя бы один раз. `foreach` перебирает коллекцию без индекса.
`break` завершает ближайший цикл, `continue` пропускает остаток итерации.
Во вложенных циклах `break` выходит только из внутреннего.

## Пошаговая реализация

### Шаг 1. Создайте решение и два проекта

**Зачем.** Нужен каркас: консольный проект для демонстраций и тестовый проект,
который видит его код через ссылку.

**Выполните.**

```bash
mkdir practice-02
cd practice-02
dotnet new sln -n Practice02
dotnet new console -n Practice02 -o src/Practice02
dotnet new xunit -n Practice02.Tests -o tests/Practice02.Tests
dotnet sln Practice02.slnx add src/Practice02/Practice02.csproj
dotnet sln Practice02.slnx add tests/Practice02.Tests/Practice02.Tests.csproj
dotnet add tests/Practice02.Tests/Practice02.Tests.csproj \
    reference src/Practice02/Practice02.csproj
rm tests/Practice02.Tests/UnitTest1.cs
dotnet build Practice02.slnx
```

**Ожидаемый вывод.** Шаблоны сообщают о создании проектов, а последняя
команда печатает итог сборки:

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

Время сборки у вас будет другим.

**Проверка.** `dotnet build` завершился с кодом 0, в выводе есть
`Build succeeded.` и `0 Error(s)`.

**Скриншот.**

![Итог сборки Practice02.slnx](assets/screenshots/1-p2/step-01-build.png)

*Рисунок 1. Запуск `dotnet build Practice02.slnx`: сборка прошла без
предупреждений и ошибок.*

**Если пошло не так.** Если команда `dotnet` не найдена, установите .NET SDK 10
и перезапустите терминал. Если шаблон создал `Practice02.sln` вместо
`Practice02.slnx`, подставляйте это имя во все команды.

### Шаг 2. Выберите вердикт цепочкой if/else if/else

**Зачем.** Цепочка проверок встречается в каждой программе, которая
принимает решение. На ней видно, почему порядок условий важнее их количества.

**Выполните.** Замените содержимое `src/Practice02/Program.cs`:

```csharp
using Practice02;

Console.WriteLine("Оценки");
foreach (int score in new[] { 95, 80, 61, 12 })
{
    Console.WriteLine($"{score,3} -> {FlowControl.Verdict(score)}");
}
```

Создайте `src/Practice02/FlowControl.cs`:

```csharp
namespace Practice02;

public static class FlowControl
{
    public static string Verdict(int score)
    {
        if (score >= 90)
        {
            return "отлично";
        }
        else if (score >= 75)
        {
            return "хорошо";
        }
        else if (score >= 60)
        {
            return "удовлетворительно";
        }

        return "неудовлетворительно";
    }
}
```

Создайте `tests/Practice02.Tests/FlowControlTests.cs`:

```csharp
namespace Practice02.Tests;

public class FlowControlTests
{
    [Theory]
    [InlineData(100, "отлично")]
    [InlineData(90, "отлично")]
    [InlineData(89, "хорошо")]
    [InlineData(75, "хорошо")]
    [InlineData(74, "удовлетворительно")]
    [InlineData(60, "удовлетворительно")]
    [InlineData(59, "неудовлетворительно")]
    public void Verdict_VybiraetPervuyuPodhodyashchuyuVetku(
        int score,
        string expected)
    {
        Assert.Equal(expected, FlowControl.Verdict(score));
    }
}
```

Запустите программу и тесты:

```bash
dotnet run --project src/Practice02
dotnet test Practice02.slnx
```

**Ожидаемый вывод.**

```text
Оценки
 95 -> отлично
 80 -> хорошо
 61 -> удовлетворительно
 12 -> неудовлетворительно
```

`dotnet test` печатает `Passed: 7`, `Failed: 0`.

**Проверка.** Балл 90 попал в «отлично», а 89 — в «хорошо»: граница проверена
тестом. Число 12 не подошло ни одному условию и получило последний вердикт.

**Скриншот отсутствует:** вывод вердиктов короткий и полностью приведён
выше.

**Если пошло не так.** Если 89 получил «отлично», условие `score >= 90`
записано как `score > 89` и перепутано с соседним. Если метод не находится,
проверьте `using Practice02;` в начале `Program.cs`.

### Шаг 3. Сравните switch и switch-выражение

**Зачем.** Когда одно значение сравнивается с набором вариантов, `switch`
читается лучше цепочки `if`. `switch`-выражение делает то же самое, но
возвращает результат, а ветка `_` закрывает неизвестные значения.

**Выполните.** Допишите в класс `FlowControl` оператор `switch`:

```csharp
public static string Severity(string level)
{
    switch (level)
    {
        case "INFO":
            return "информация";
        case "WARN":
            return "предупреждение";
        case "ERROR":
            return "ошибка";
        default:
            return "неизвестный уровень";
    }
}
```

Теперь добавьте `switch`-выражение, но сначала **без** ветки `_`:

```csharp
public static string SeverityExpression(string level) =>
    level switch
    {
        "INFO" => "информация",
        "WARN" => "предупреждение",
        "ERROR" => "ошибка",
    };
```

Соберите решение:

```bash
dotnet build Practice02.slnx
```

**Ожидаемый вывод.** Сборка проходит, но появляется предупреждение:

```text
1 Warning(s)
0 Error(s)
```

Компилятор пишет `warning CS8509`: switch-выражение покрывает не все значения.

Теперь добавьте перед закрывающей скобкой ветку `_`:

```csharp
        _ => "неизвестный уровень",
```

Допишите в `Program.cs`:

```csharp
Console.WriteLine();
Console.WriteLine("Уровни события");
foreach (string level in new[] { "INFO", "WARN", "ERROR", "DEBUG" })
{
    Console.WriteLine(
        $"{level,-5}: {FlowControl.Severity(level)}, " +
        $"{FlowControl.SeverityExpression(level)}");
}
```

Добавьте в класс тестов:

```csharp
[Theory]
[InlineData("INFO", "информация")]
[InlineData("WARN", "предупреждение")]
[InlineData("ERROR", "ошибка")]
[InlineData("DEBUG", "неизвестный уровень")]
public void Severity_OperatorIVyrazhenieSovpadayut(
    string level,
    string expected)
{
    Assert.Equal(expected, FlowControl.Severity(level));
    Assert.Equal(expected, FlowControl.SeverityExpression(level));
}
```

```bash
dotnet run --project src/Practice02
dotnet test Practice02.slnx
```

**Ожидаемый вывод.**

```text
Уровни события
INFO : информация, информация
WARN : предупреждение, предупреждение
ERROR: ошибка, ошибка
DEBUG: неизвестный уровень, неизвестный уровень
```

`dotnet test` печатает `Passed: 11`, `Failed: 0`.

**Проверка.** Для `DEBUG` обе реализации вернули одинаковый текст: ветка `_`
поймала значение, которого нет среди явных вариантов.

**Скриншот.**

![Предупреждение CS8509](assets/screenshots/1-p2/step-03-cs8509.png)

*Рисунок 2. Сборка без ветки `_`: компилятор предупреждает CS8509 о неполном
switch-выражении.*

**Если пошло не так.** Если после добавления `_` предупреждение осталось,
проверьте запятую после предыдущей ветки. Если `dotnet run` упал с
`SwitchExpressionException`, значит, `_` ещё нет, а в списке есть `DEBUG`.

### Шаг 4. Пройдите массив циклом for

**Зачем.** `for` даёт индекс и позволяет обращаться к соседним элементам.
Здесь же видна цена ошибки на единицу.

**Выполните.** Добавьте в `FlowControl`:

```csharp
public static int CountLevel(IReadOnlyList<string> levels, string target)
{
    int count = 0;
    for (int i = 0; i < levels.Count; i++)
    {
        if (levels[i] == target)
        {
            count++;
        }
    }

    return count;
}
```

Допишите в `Program.cs`:

```csharp
string[] levels = { "INFO", "WARN", "ERROR", "ERROR", "INFO" };

Console.WriteLine();
Console.WriteLine(
    $"ERROR в журнале: {FlowControl.CountLevel(levels, "ERROR")}");
```

Добавьте тест:

```csharp
[Fact]
public void CountLevel_SchitaetVseSovpadeniya()
{
    string[] levels = { "INFO", "ERROR", "ERROR", "WARN" };

    Assert.Equal(2, FlowControl.CountLevel(levels, "ERROR"));
    Assert.Equal(0, FlowControl.CountLevel(levels, "FAIL"));
}
```

```bash
dotnet run --project src/Practice02
dotnet test Practice02.slnx
```

**Ожидаемый вывод.** В конце консольного вывода появится строка:

```text
ERROR в журнале: 2
```

`dotnet test` печатает `Passed: 12`, `Failed: 0`.

**Проверка.** В массиве ровно два элемента `ERROR`, и счётчик равен 2.
Для отсутствующего уровня возвращается 0.

**Скриншот отсутствует:** одна строка счётчика не показывает ничего, чего
не видно в тексте.

**Если пошло не так.** Если при запуске появилось
`IndexOutOfRangeException`, в условии цикла стоит `i <= levels.Count`.
Последний индекс равен `Count - 1`, поэтому правильно `i < levels.Count`.

### Шаг 5. Остановите while на первом FAIL

**Зачем.** Поиск должен прекратиться, как только элемент найден. `while` с
`break` выражает это прямо, без перебора остатка.

**Выполните.** Добавьте в `FlowControl`:

```csharp
public static int FindFirstFailed(IReadOnlyList<string> entries)
{
    int index = 0;
    int found = -1;
    while (index < entries.Count)
    {
        if (entries[index].Contains("FAIL", StringComparison.Ordinal))
        {
            found = index;
            break;
        }

        index++;
    }

    return found;
}
```

Допишите в `Program.cs`:

```csharp
string[] entries =
{
    "INFO старт",
    "WARN диск",
    "ERROR сеть",
    "FAIL вход",
    "INFO повтор",
};

Console.WriteLine(
    $"первый FAIL: индекс {FlowControl.FindFirstFailed(entries)}");
```

Добавьте тест:

```csharp
[Fact]
public void FindFirstFailed_VozvrashchaetIndeksIliMinusOdin()
{
    Assert.Equal(
        1,
        FlowControl.FindFirstFailed(new[] { "INFO", "FAIL", "FAIL" }));
    Assert.Equal(
        -1,
        FlowControl.FindFirstFailed(new[] { "INFO", "WARN" }));
    Assert.Equal(-1, FlowControl.FindFirstFailed(Array.Empty<string>()));
}
```

```bash
dotnet run --project src/Practice02
dotnet test Practice02.slnx
```

**Ожидаемый вывод.** В консоли появится строка:

```text
первый FAIL: индекс 3
```

`dotnet test` печатает `Passed: 13`, `Failed: 0`.

**Проверка.** В журнале `FAIL вход` стоит четвёртым, его индекс 3. Для
журнала без `FAIL` и для пустого журнала возвращается -1.

**Скриншот отсутствует:** результат поиска — одно число, его проверяет тест.

**Если пошло не так.** Если для отсутствующего `FAIL` вернулся 0, значит,
`found` инициализирован нулём: 0 — это допустимый индекс, поэтому «не
найдено» обозначают -1. Если цикл не завершается, проверьте `index++`.

### Шаг 6. Посчитайте попытки циклом do-while

**Зачем.** Попытка выполняется хотя бы один раз, даже если успех наступил
сразу. Это ровно случай `do-while`: условие проверяется после тела.

**Выполните.** Добавьте в `FlowControl`:

```csharp
public static int RetryCount(int maxAttempts, int successAt)
{
    int attempt = 0;
    do
    {
        attempt++;
    }
    while (attempt < successAt && attempt < maxAttempts);

    return attempt;
}
```

Допишите в `Program.cs`:

```csharp
Console.WriteLine($"попыток до успеха: {FlowControl.RetryCount(5, 3)}");
```

Добавьте тест:

```csharp
[Fact]
public void RetryCount_VypolnyaetTeloHotyaByOdinRaz()
{
    Assert.Equal(3, FlowControl.RetryCount(5, 3));
    Assert.Equal(1, FlowControl.RetryCount(5, 0));
    Assert.Equal(3, FlowControl.RetryCount(3, 10));
}
```

```bash
dotnet run --project src/Practice02
dotnet test Practice02.slnx
```

**Ожидаемый вывод.**

```text
попыток до успеха: 3
```

`dotnet test` печатает `Passed: 14`, `Failed: 0`.

**Проверка.** При `successAt = 0` всё равно вернулась 1: тело `do-while`
выполнилось до первой проверки. При `maxAttempts = 3` счётчик не превысил
предел.

**Скриншот отсутствует:** счётчик попыток проверяется тремя утверждениями
теста.

**Если пошло не так.** Если `RetryCount(5, 0)` вернул 0, вы написали `while`
вместо `do-while` и тело не выполнилось ни разу. Если забыта точка с запятой
после `while (...)`, компилятор сообщит об ошибке.

### Шаг 7. Отфильтруйте коллекцию через foreach и continue

**Зачем.** `foreach` избавляет от индекса, а `continue` пропускает элементы,
которые не нужно обрабатывать, не выходя из цикла.

**Выполните.** Добавьте в `FlowControl`:

```csharp
public static List<string> OnlyErrors(IReadOnlyList<string> entries)
{
    List<string> result = new();
    foreach (string entry in entries)
    {
        if (string.IsNullOrWhiteSpace(entry))
        {
            continue;
        }

        if (!entry.StartsWith("ERROR", StringComparison.Ordinal))
        {
            continue;
        }

        result.Add(entry);
    }

    return result;
}
```

Допишите в `Program.cs`:

```csharp
Console.WriteLine($"ERROR-записей: {FlowControl.OnlyErrors(entries).Count}");
```

Добавьте тест:

```csharp
[Fact]
public void OnlyErrors_PropyskaetPustyeIChuzhieStroki()
{
    string[] entries = { "ERROR сеть", "", "INFO старт", "ERROR диск" };

    List<string> errors = FlowControl.OnlyErrors(entries);

    Assert.Equal(new[] { "ERROR сеть", "ERROR диск" }, errors);
}
```

```bash
dotnet run --project src/Practice02
dotnet test Practice02.slnx
```

**Ожидаемый вывод.**

```text
ERROR-записей: 1
```

`dotnet test` печатает `Passed: 15`, `Failed: 0`.

**Проверка.** Пустая строка и строка `INFO старт` пропущены, а `ERROR сеть`
попала в результат. В журнале из `Program.cs` ровно одна запись начинается
с `ERROR`.

**Скриншот отсутствует:** фильтр проверяется тестом на четырёх строках.

**Если пошло не так.** Если пустая строка попала в результат, проверьте
порядок: `continue` должен стоять до `result.Add`. Если метод не компилируется,
добавьте `using System.Collections.Generic;` или оставьте `ImplicitUsings`.

### Шаг 8. Соберите вложенные циклы и прогоните все тесты

**Зачем.** Сетка узлов требует двух циклов. Здесь видно, что `break`
останавливает только внутренний цикл, а внешний продолжается.

**Выполните.** Добавьте в `FlowControl` два метода:

```csharp
public static (int Row, int Column) FindHost(string[,] grid, string target)
{
    for (int row = 0; row < grid.GetLength(0); row++)
    {
        for (int column = 0; column < grid.GetLength(1); column++)
        {
            if (grid[row, column] == target)
            {
                return (row, column);
            }
        }
    }

    return (-1, -1);
}
```

```csharp
public static int CountRowsWithErrors(string[,] grid)
{
    int rows = 0;
    for (int row = 0; row < grid.GetLength(0); row++)
    {
        bool hasError = false;
        for (int column = 0; column < grid.GetLength(1); column++)
        {
            if (grid[row, column] == "ERROR")
            {
                hasError = true;
                break;
            }
        }

        if (hasError)
        {
            rows++;
        }
    }

    return rows;
}
```

Допишите в `Program.cs`:

```csharp
string[,] grid =
{
    { "web-01", "db-01" },
    { "app-01", "ERROR" },
    { "ERROR", "cache-01" },
};

Console.WriteLine();
(int row, int column) = FlowControl.FindHost(grid, "ERROR");
Console.WriteLine($"первый ERROR: строка {row}, столбец {column}");
Console.WriteLine($"строк с ошибкой: {FlowControl.CountRowsWithErrors(grid)}");
```

Добавьте два теста:

```csharp
[Fact]
public void FindHost_VozvrashchaetStrokuIStolbets()
{
    string[,] grid = { { "web", "db" }, { "app", "ERROR" } };

    Assert.Equal((1, 1), FlowControl.FindHost(grid, "ERROR"));
    Assert.Equal((-1, -1), FlowControl.FindHost(grid, "cache"));
}
```

```csharp
[Fact]
public void CountRowsWithErrors_SchitaetStrokuOdinRaz()
{
    string[,] grid =
    {
        { "ERROR", "ERROR" },
        { "web", "db" },
        { "ERROR", "db" },
    };

    Assert.Equal(2, FlowControl.CountRowsWithErrors(grid));
}
```

```bash
dotnet run --project src/Practice02
dotnet test Practice02.slnx
```

**Ожидаемый вывод.** В конце консольного вывода появятся две строки:

```text
первый ERROR: строка 1, столбец 1
строк с ошибкой: 2
```

`dotnet test` печатает `Passed: 17`, `Failed: 0`.

**Проверка.** Все 17 тестов зелёные. В первой строке сетки два `ERROR`, но
счётчик строк увеличился на 1: `break` вышел из внутреннего цикла, а внешний
перешёл к следующей строке.

**Скриншот.**

![Отчёт dotnet test после шага 8](assets/screenshots/1-p2/step-08-test.png)

*Рисунок 3. Запуск `dotnet test Practice02.slnx` после шага 8: пройдены все
17 тестов.*

**Если пошло не так.** Если `CountRowsWithErrors` вернул 3 вместо 2,
`break` отсутствует и строка с двумя `ERROR` посчиталась дважды. Если
`FindHost` вернул `(-1, -1)` для существующего узла, проверьте порядок
индексов: сначала строка, потом столбец.

## Варианты заданий

Общий контракт для всех бригад: сигнатуры методов в `FlowControl` не
меняются, все 17 тестов остаются зелёными. Бригада получает свои балл,
уровень, журнал и сетку. Номер строки таблицы совпадает с номером бригады.

Данные записаны так: `балл, уровень, журнал, сетка`. Журнал — элементы через
`/`, сетка — строки через `;`, ячейки строки через `/`. Приёмочный критерий
проверяйте вызовами `Verdict(балл)`, `SeverityExpression(уровень)`,
`FindFirstFailed(журнал)` и `CountRowsWithErrors(сетка)`.

| № | Данные: балл, уровень, журнал, сетка | Приёмочный критерий | Контекст |
|---|---|---|---|
| 1 | 95, INFO, INFO/FAIL, web/db;ERROR/app | отлично, информация, FAIL = 1, строк с ошибкой 1 | Учебный журнал |
| 2 | 83, WARN, INFO/WARN, web/db;app/cache | хорошо, предупреждение, FAIL = -1, строк с ошибкой 0 | Журнал сервера |
| 3 | 74, ERROR, FAIL/ERROR, ERROR/ERROR;db/web | удовлетворительно, ошибка, FAIL = 0, строк с ошибкой 1 | Журнал базы |
| 4 | 59, DEBUG, INFO/INFO, web/db;app/cache | неудовлетворительно, неизвестный уровень, FAIL = -1, строк с ошибкой 0 | Журнал без ошибок |
| 5 | 90, ERROR, ERROR/FAIL, ERROR/db;web/ERROR | отлично, ошибка, FAIL = 1, строк с ошибкой 2 | Два узла упали |
| 6 | 89, WARN, WARN/FAIL/FAIL, db/web;app/cache | хорошо, предупреждение, FAIL = 1, строк с ошибкой 0 | Журнал предупреждений |
| 7 | 75, INFO, FAIL, ERROR/db | хорошо, информация, FAIL = 0, строк с ошибкой 1 | Один сбой |
| 8 | 60, DEBUG, INFO/WARN/ERROR, web/ERROR;db/web | удовлетворительно, неизвестный уровень, FAIL = -1, строк с ошибкой 1 | Неизвестный уровень |
| 9 | 100, ERROR, FAIL/FAIL, ERROR/ERROR;web/db | отлично, ошибка, FAIL = 0, строк с ошибкой 1 | Идеальный балл |
| 10 | 12, WARN, INFO, ERROR/db;web/ERROR | неудовлетворительно, предупреждение, FAIL = -1, строк с ошибкой 2 | Низкий балл |
| 11 | 61, INFO, WARN/ERROR/FAIL, db/web;ERROR/ERROR | удовлетворительно, информация, FAIL = 2, строк с ошибкой 1 | Сбой в конце |
| 12 | 88, DEBUG, FAIL/INFO, web/db;app/cache | хорошо, неизвестный уровень, FAIL = 0, строк с ошибкой 0 | Чистая сетка |
| 13 | 45, ERROR, INFO/FAIL/ERROR, ERROR/web;db/ERROR | неудовлетворительно, ошибка, FAIL = 1, строк с ошибкой 2 | Два сбоя |
| 14 | 76, WARN, WARN/FAIL, web/ERROR;db/web | хорошо, предупреждение, FAIL = 1, строк с ошибкой 1 | Один узел |
| 15 | 59, INFO, FAIL/FAIL/FAIL, ERROR/db;db/ERROR;ERROR/web | неудовлетворительно, информация, FAIL = 0, строк с ошибкой 3 | Три строки |

## Критерии оценки

| Критерий | Баллы |
|---|---|
| Сборка решения без ошибок и предупреждений | 10 |
| Все 17 тестов зелёные | 20 |
| `Verdict` верно выбирает ветку на границах 90, 75 и 60 | 10 |
| `Severity` и `SeverityExpression` совпадают, `_` покрывает неизвестный уровень | 10 |
| `CountLevel` обходит массив через `for` без выхода за границы | 10 |
| `FindFirstFailed` останавливается на первом FAIL через `break` и возвращает -1, если FAIL нет | 10 |
| `RetryCount` на `do-while` выполняет тело хотя бы один раз и учитывает предел попыток | 10 |
| `OnlyErrors` пропускает пустые и чужие строки через `continue` | 5 |
| `FindHost` и `CountRowsWithErrors` корректно работают с вложенными циклами | 10 |
| Контрольные вопросы отвечены, отчёт сдан | 5 |

## Контрольные вопросы

1. Почему в цепочке `if`/`else if` условие `score >= 60` ставят после
   `score >= 90`?
2. Что произойдёт со `switch`-выражением без ветки `_` при неизвестном
   значении?
3. Чем `while` отличается от `do-while` и когда тело цикла не выполнится
   ни разу?
4. Почему `for (int i = 0; i <= levels.Count; i++)` падает на последнем шаге?
5. Как `break` ведёт себя во вложенном цикле и как выйти из обоих циклов?
6. Чем `continue` отличается от `break` в цикле `foreach`?
7. Почему `FindFirstFailed` возвращает -1, а не 0, когда FAIL не найден?

**Ответы.**

1. Цепочка выполняет первую истинную ветку. Если `score >= 60` поставить
   раньше, то балл 95 получит «удовлетворительно» и до проверки `score >= 90`
   дело не дойдёт. Условия ставят от строгого к мягкому.
2. Компилятор предупредит (CS8509), что покрыты не все значения. Если
   значение не совпало ни с одной веткой, во время выполнения будет брошено
   `SwitchExpressionException`. Ветка `_` закрывает остаток и убирает и
   предупреждение, и исключение.
3. `while` проверяет условие до тела, поэтому при ложном условии тело не
   выполнится ни разу. `do-while` проверяет условие после тела, поэтому тело
   выполнится хотя бы один раз.
4. У массива из `Count` элементов индексы идут от 0 до `Count - 1`. На шаге
   `i == Count` условие `i <= Count` ещё истинно, и обращение `levels[i]`
   выходит за границы, давая `IndexOutOfRangeException`.
5. `break` завершает только внутренний цикл. Внешний переходит к следующей
   итерации. Чтобы выйти из обоих, заводят флаг, проверяют его во внешнем
   условии или возвращают результат из метода.
6. `continue` пропускает остаток текущей итерации и переходит к следующему
   элементу коллекции. `break` завершает цикл полностью, остальные элементы
   не перебираются.
7. 0 — допустимый индекс, поэтому ноль означал бы «FAIL найден в начале».
   Для «не найдено» нужен отдельный маркер, и -1 не пересекается с реальными
   индексами.

## Требования к репозиторию

- Решение лежит в папке `practice-02` и содержит `Practice02.slnx`, проект
  приложения и проект тестов.
- Коммитятся только исходники (`*.cs`, `*.csproj`, `*.slnx`). Папки `bin/` и
  `obj/` не коммитятся.
- `dotnet test Practice02.slnx` проходит без ошибок.
- В коде нет закомментированных блоков и заглушек.

## Материалы

- Лекция 2 «Условные выражения, циклы и структуры данных»:
  `course/chapter-01/lecture-02.md`.
- Эталонное решение: `solutions/practice-02/`.
- Документация .NET: https://learn.microsoft.com/dotnet/.
