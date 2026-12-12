---
id: "1-p1"
kind: practice
number: 2
title: "Работа с типами данных и преобразованиями"
hours: 2
prerequisites: []
outcomes: ["ПК 1.2", "ОК 02"]
sources: []
file: "course/chapter-01/practice-01.md"
planned: false
---

# Практическая работа 1. Работа с типами данных и преобразованиями

**Тема:** значимые и ссылочные типы C#, явные и неявные преобразования, разбор строк, культура, переполнение, `Nullable<T>`.

**Аудитория:** студенты группы ИБ-243, специальность 09.02.07 «Информационные системы и программирование».

**Время:** 2 часа.

**Пререквизиты:** лекция 1 «Введение в платформу .NET и типы данных C#».

## Цель работы

Собрать консольное приложение и проект тестов, которые разбирают строки в типизированные значения и безопасно выполняют арифметику. Работа формирует ПК 1.2 «Разрабатывать программные модули в соответствии с техническим заданием» и ОК 02 «Использовать современные средства поиска, анализа и интерпретации информации, и информационные технологии для выполнения задач профессиональной деятельности».

В результате вы:

- увидите, чем `int` отличается от `string` по значениям по умолчанию;
- потренируете явные и неявные преобразования;
- научитесь разбирать числа с указанием культуры;
- поймаете переполнение и обработаете отсутствие значения.

## Что должно получиться

Решение `Practice01.slnx` из двух проектов: консольного `src/Practice01` и тестового `tests/Practice01.Tests`. В консольном проекте три файла: `Program.cs`, `Converters.cs`, `OrderLine.cs`. В тестовом два: `ConvertersTests.cs`, `OrderLineTests.cs`.

```text
practice-01/
├── Practice01.slnx
├── src/Practice01/
│   ├── Practice01.csproj
│   ├── Converters.cs
│   ├── OrderLine.cs
│   └── Program.cs
└── tests/Practice01.Tests/
    ├── Practice01.Tests.csproj
    ├── ConvertersTests.cs
    └── OrderLineTests.cs
```

К концу работы `dotnet test` показывает 16 зелёных тестов, а `dotnet run` печатает разбор строк, суммы в двух культурах, переполнение, скидку и строку заказа.

## Теоретическая часть

`int`, `decimal`, `char` и `bool` — значимые типы: переменная хранит само значение, а `default(int)` равен 0. `string` и массивы — ссылочные: `default(string)` равен `null`, потому что переменная хранит ссылку. Компилятор не даст сравнить `null` с `int`, но `int?` (он же `Nullable<int>`) разрешает и значение, и `null`.

Преобразования бывают неявными и явными. Расширяющие (`int` в `long`) компилятор делает сам, сужающие (`double` в `int`) требуют приведения: `(int)19.75` отбрасывает дробную часть и даёт 19. Приведение не округляет.

`Parse` бросает исключение на плохой строке, `TryParse` возвращает `bool` и безопасно отдаёт значение через `out`. Обе операции зависят от культуры: в ru-RU запятая разделяет дробную часть, а в en-US та же запятая разделяет тысячи. Поэтому культуру передают явно, если данные приходят из файла или сети.

Переполнение целых по умолчанию не проверяется: `int.MaxValue + 1` молча становится отрицательным числом. Ключевое слово `checked` превращает это в `OverflowException`.

## Пошаговая реализация

### Шаг 1. Создайте решение и два проекта

**Зачем.** Нужен каркас: консольный проект для демонстраций и тестовый проект, который видит его код через ссылку.

**Выполните.**

```bash
mkdir practice-01
cd practice-01
dotnet new sln -n Practice01
dotnet new console -n Practice01 -o src/Practice01
dotnet new xunit -n Practice01.Tests -o tests/Practice01.Tests
dotnet sln Practice01.slnx add src/Practice01/Practice01.csproj
dotnet sln Practice01.slnx add tests/Practice01.Tests/Practice01.Tests.csproj
dotnet add tests/Practice01.Tests/Practice01.Tests.csproj \
    reference src/Practice01/Practice01.csproj
rm tests/Practice01.Tests/UnitTest1.cs
dotnet build Practice01.slnx
```

**Ожидаемый вывод.** Шаблоны сообщают о создании проектов, а последняя команда печатает итог сборки:

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:03.24
```

Время сборки у вас будет другим.

**Проверка.** `dotnet build` завершился с кодом 0, в выводе есть `Build succeeded.` и `0 Error(s)`.

**Скриншот.**

![Итог сборки Practice01.slnx](assets/screenshots/1-p1/step-01-build.png)

*Рисунок 1. Запуск `dotnet build Practice01.slnx`: сборка прошла без предупреждений и ошибок.*

**Если пошло не так.** Если команда `dotnet` не найдена, установите .NET SDK 10 и перезапустите терминал. Если шаблон создал `Practice01.sln` вместо `Practice01.slnx`, подставляйте это имя во все команды.

### Шаг 2. Посмотрите значения по умолчанию

**Зачем.** `default` показывает, что лежит в переменной до присваивания, и сразу выявляет разницу между значимым и ссылочным типом.

**Выполните.** Замените содержимое `src/Practice01/Program.cs`:

```csharp
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");

Console.WriteLine("Значения по умолчанию");
int count = default;
decimal amount = default;
string? name = default;
Console.WriteLine($"int: {count}, decimal: {amount}");
Console.WriteLine($"string: {name ?? "null"}");
```

Затем запустите:

```bash
dotnet run --project src/Practice01
```

**Ожидаемый вывод.**

```text
Значения по умолчанию
int: 0, decimal: 0
string: null
```

**Проверка.** У `int` и `decimal` напечатан 0, у `string` напечатано `null`. Оператор `??` подставляет строку `"null"` только для вывода, сама переменная остаётся `null`.

**Скриншот.** Скриншот отсутствует: три строки вывода приведены выше.

**Если пошло не так.** Запись `var name = default;` не компилируется: компилятор не умеет выводить тип из `default`. Укажите тип явно, например `string? name = default;`.

### Шаг 3. Выполните явные и неявные преобразования

**Зачем.** Приведение не округляет, а сужение требует явного указания типа. Это видно на `double` и `char`.

**Выполните.** Допишите в конец `Program.cs`:

```csharp
Console.WriteLine();
Console.WriteLine("Явные преобразования");
double length = 19.75;
int truncated = (int)length;
char letter = 'A';
int code = letter;
Console.WriteLine($"19.75 -> {truncated}, 'A' -> {code}");
```

```bash
dotnet run --project src/Practice01
```

**Ожидаемый вывод.** Ниже шага 2 появится новый раздел:

```text
Явные преобразования
19.75 -> 19, 'A' -> 65
```

**Проверка.** Дробная часть `.75` отброшена, а не округлена до 20. Символ `'A'` неявно расширился до кода 65.

**Скриншот.** Скриншот отсутствует: новый фрагмент занимает две строки.

**Если пошло не так.** Строка `int truncated = length;` не компилируется: `double` шире `int`, нужно приведение `(int)length`.

### Шаг 4. Разберите строку в int через TryParse

**Зачем.** Пользователь вводит текст, а не число. `TryParse` возвращает `false` вместо исключения и не роняет программу.

**Выполните.** Создайте `src/Practice01/Converters.cs`:

```csharp
using System.Globalization;

namespace Practice01;

public static class Converters
{
    public static bool TryParseInt(string? text, out int value)
    {
        return int.TryParse(
            text,
            NumberStyles.Integer,
            CultureInfo.InvariantCulture,
            out value);
    }
}
```

В начало `Program.cs` добавьте `using Practice01;`, а в конец:

```csharp
Console.WriteLine();
Console.WriteLine("Разбор целых чисел");
foreach (string input in new[] { "42", "-7", "4,2", "abc" })
{
    bool ok = Converters.TryParseInt(input, out int value);
    Console.WriteLine($"{input,-6} -> {ok}, value = {value}");
}
```

Создайте `tests/Practice01.Tests/ConvertersTests.cs`:

```csharp
namespace Practice01.Tests;

public class ConvertersTests
{
    [Theory]
    [InlineData("42", true, 42)]
    [InlineData("-7", true, -7)]
    [InlineData("4,2", false, 0)]
    [InlineData("abc", false, 0)]
    [InlineData(null, false, 0)]
    public void TryParseInt_RazbiraetTolkoCelye(
        string? text,
        bool expected,
        int expectedValue)
    {
        bool actual = Converters.TryParseInt(text, out int value);

        Assert.Equal(expected, actual);
        Assert.Equal(expectedValue, value);
    }
}
```

Запустите программу и тесты:

```bash
dotnet run --project src/Practice01
dotnet test Practice01.slnx
```

**Ожидаемый вывод.** В консоли появится новый раздел:

```text
Разбор целых чисел
42     -> True, value = 42
-7     -> True, value = -7
4,2    -> False, value = 0
abc    -> False, value = 0
```

`dotnet test` завершается с кодом 0 и печатает `Passed: 5`, `Failed: 0`.

**Проверка.** Из пяти наборов данных зелёными стали все пять: строка `4,2` не разобралась, потому что `NumberStyles.Integer` не разрешает дробную часть.

**Скриншот.**

![Отчёт dotnet test после шага 4](assets/screenshots/1-p1/step-04-test.png)

*Рисунок 2. Запуск `dotnet test Practice01.slnx` после шага 4: пять тестов пройдены, ни один не упал.*

**Если пошло не так.** Если компилятор пишет, что имя `Converters` не найдено, проверьте `using Practice01;` в начале `Program.cs`. Если `dotnet test` не видит тестов, убедитесь, что файл лежит в проекте `tests/Practice01.Tests`.

### Шаг 5. Разберите сумму с учётом культуры

**Зачем.** Одна и та же запись `3,14` означает разные числа в разных культурах. Явная культура убирает зависимость от настроек машины.

**Выполните.** Добавьте в класс `Converters` два метода:

```csharp
public static decimal ParseMoney(string text, string cultureName)
{
    CultureInfo culture = CultureInfo.GetCultureInfo(cultureName);
    return decimal.Parse(text, NumberStyles.Number, culture);
}

public static string FormatMoney(decimal amount, string cultureName)
{
    CultureInfo culture = CultureInfo.GetCultureInfo(cultureName);
    return amount.ToString("N2", culture);
}
```

Допишите в `Program.cs`:

```csharp
Console.WriteLine();
Console.WriteLine("Одна сумма в разных культурах");
Console.WriteLine(
    $"ru-RU: {Converters.ParseMoney("1234,50", "ru-RU")}");
Console.WriteLine(
    $"en-US: {Converters.ParseMoney("3,14", "en-US")}");

Console.WriteLine();
Console.WriteLine("Форматирование 1234,5");
Console.WriteLine(
    $"ru-RU: {Converters.FormatMoney(1234.5m, "ru-RU")}");
Console.WriteLine(
    $"en-US: {Converters.FormatMoney(1234.5m, "en-US")}");
```

Добавьте в класс `ConvertersTests` три теста:

```csharp
[Fact]
public void ParseMoney_RuRrRazbiraetZapyatuyu()
{
    Assert.Equal(
        1234.50m,
        Converters.ParseMoney("1234,50", "ru-RU"));
}

[Fact]
public void ParseMoney_EnUsChitaetZapyatuyuKakGruppy()
{
    Assert.Equal(314m, Converters.ParseMoney("3,14", "en-US"));
}

[Fact]
public void FormatMoney_RaznyeKultury()
{
    string ru = Converters.FormatMoney(1234.5m, "ru-RU");
    string en = Converters.FormatMoney(1234.5m, "en-US");

    Assert.Equal("1\u00A0234,50", ru);
    Assert.Equal("1,234.50", en);
}
```

```bash
dotnet run --project src/Practice01
dotnet test Practice01.slnx
```

**Ожидаемый вывод.**

```text
Одна сумма в разных культурах
ru-RU: 1234,50
en-US: 314

Форматирование 1234,5
ru-RU: 1 234,50
en-US: 1,234.50
```

Пробел между `1` и `234` в строке ru-RU неразрывный (U+00A0). В тесте он записан как `\u00A0`, поэтому сравнение строк точное. `dotnet test` печатает `Passed: 8`, `Failed: 0`.

**Проверка.** Запись `3,14` в культуре en-US дала 314: там запятая разделяет тысячи. В ru-RU та же запись дала бы 3,14.

**Скриншот.** Скриншот отсутствует: важнее сверить числа в тексте, чем шрифт на картинке.

**Если пошло не так.** Если `1234,50` не разбирается, проверьте, что передали `NumberStyles.Number` и культуру ru-RU. Если форматирование вернуло `1234.50` с точкой, вы вывели `decimal` напрямую, а не через `FormatMoney`.

### Шаг 6. Проверьте переполнение

**Зачем.** По умолчанию целочисленная арифметика молча заворачивается. `checked` превращает ошибку в исключение, которое можно поймать.

**Выполните.** Добавьте в `Converters`:

```csharp
public static int AddChecked(int left, int right)
{
    return checked(left + right);
}
```

Допишите в `Program.cs`:

```csharp
Console.WriteLine();
Console.WriteLine("Переполнение int");
int max = int.MaxValue;
Console.WriteLine($"unchecked: {unchecked(max + 1)}");
try
{
    Console.WriteLine(Converters.AddChecked(max, 1));
}
catch (OverflowException error)
{
    Console.WriteLine($"checked: {error.GetType().Name}");
}
```

Добавьте тест:

```csharp
[Fact]
public void AddChecked_BrosaetPriPerepolnenii()
{
    Assert.Equal(3, Converters.AddChecked(1, 2));
    Assert.Throws<OverflowException>(
        () => Converters.AddChecked(int.MaxValue, 1));
}
```

```bash
dotnet run --project src/Practice01
dotnet test Practice01.slnx
```

**Ожидаемый вывод.**

```text
Переполнение int
unchecked: -2147483648
checked: OverflowException
```

`dotnet test` печатает `Passed: 9`, `Failed: 0`.

**Проверка.** Без проверки сумма стала отрицательной, с `checked` появилось имя исключения. Тест подтверждает оба сценария.

**Скриншот.** Скриншот отсутствует: исключение видно в текстовом выводе.

**Если пошло не так.** Если `checked` не бросил исключение, вы, вероятно, написали `left + right` без `checked`. Ключевое слово действует только на выражение внутри скобок.

### Шаг 7. Обработайте отсутствие значения

**Зачем.** Скидки может не быть. `decimal?` честно описывает это в типе, а `switch` выбирает правило по коду.

**Выполните.** Добавьте в `Converters`:

```csharp
public static decimal? Discount(decimal price, string? promoCode)
{
    if (string.IsNullOrEmpty(promoCode))
    {
        return null;
    }

    return promoCode switch
    {
        "STUDENT" => price * 0.10m,
        "TEACHER" => price * 0.20m,
        _ => throw new ArgumentOutOfRangeException(nameof(promoCode)),
    };
}
```

Допишите в `Program.cs`:

```csharp
Console.WriteLine();
Console.WriteLine("Скидка");
decimal price = 1500m;
decimal? discount = Converters.Discount(price, "STUDENT");
string discountText = discount.HasValue
    ? Converters.FormatMoney(discount.Value, "ru-RU")
    : "нет";
Console.WriteLine($"скидка: {discountText}");
decimal? noCode = Converters.Discount(price, null);
Console.WriteLine($"без кода: {noCode?.ToString() ?? "нет"}");
```

Добавьте три теста:

```csharp
[Fact]
public void Discount_BezKodaVozvrashchaetNull()
{
    Assert.Null(Converters.Discount(1000m, null));
    Assert.Null(Converters.Discount(1000m, ""));
}

[Fact]
public void Discount_StudentPoluchaetDesyatProcentov()
{
    Assert.Equal(100m, Converters.Discount(1000m, "STUDENT"));
    Assert.Equal(200m, Converters.Discount(1000m, "TEACHER"));
}

[Fact]
public void Discount_NeizvestnyiKodBrosaetIskluchenie()
{
    Assert.Throws<ArgumentOutOfRangeException>(
        () => Converters.Discount(1000m, "VIP"));
}
```

```bash
dotnet run --project src/Practice01
dotnet test Practice01.slnx
```

**Ожидаемый вывод.**

```text
Скидка
скидка: 150,00
без кода: нет
```

`dotnet test` печатает `Passed: 12`, `Failed: 0`.

**Проверка.** Для `STUDENT` скидка равна 10 процентам от 1500, для `null` вернулось отсутствие значения, для `VIP` тест ждёт исключение.

**Скриншот.** Скриншот отсутствует: вывод скидки короткий.

**Если пошло не так.** Если программа падает на `discount.Value`, значит, `discount` равен `null`. Проверяйте `HasValue` или используйте `?.` и `??`.

### Шаг 8. Соберите строку заказа и прогоните тесты

**Зачем.** Отдельные преобразования складываются в разбор реальной строки: имя, количество и цена приходят из текста, а итог считается через `decimal`.

**Выполните.** Создайте `src/Practice01/OrderLine.cs`:

```csharp
using System.Globalization;

namespace Practice01;

public sealed record OrderLine(string Name, int Quantity, decimal Price)
{
    public decimal Total => Quantity * Price;

    public static OrderLine Parse(string line, string cultureName)
    {
        string[] parts = line.Split(';');
        if (parts.Length != 3)
        {
            throw new FormatException(
                "Ожидается три поля: имя;количество;цена");
        }

        CultureInfo culture = CultureInfo.GetCultureInfo(cultureName);
        string name = parts[0].Trim();
        int quantity = int.Parse(parts[1], CultureInfo.InvariantCulture);
        decimal price = decimal.Parse(
            parts[2],
            NumberStyles.Number,
            culture);
        return new OrderLine(name, quantity, price);
    }
}
```

Допишите в `Program.cs`:

```csharp
Console.WriteLine();
OrderLine line = OrderLine.Parse("Кофе;3;129,90", "ru-RU");
Console.WriteLine(
    $"{line.Name}: {line.Quantity} x {line.Price} = {line.Total}");
```

Создайте `tests/Practice01.Tests/OrderLineTests.cs`:

```csharp
namespace Practice01.Tests;

public class OrderLineTests
{
    [Fact]
    public void Parse_RazbiraetStrokuZakaza()
    {
        OrderLine line = OrderLine.Parse("Кофе;3;129,90", "ru-RU");

        Assert.Equal("Кофе", line.Name);
        Assert.Equal(3, line.Quantity);
        Assert.Equal(129.90m, line.Price);
        Assert.Equal(389.70m, line.Total);
    }

    [Fact]
    public void Parse_RecordSravnivaetsyaPoZnacheniyu()
    {
        OrderLine expected = new("Кофе", 3, 129.90m);
        OrderLine actual = OrderLine.Parse("Кофе;3;129,90", "ru-RU");

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Parse_BrosaetPriDvuhPolyah()
    {
        Assert.Throws<FormatException>(
            () => OrderLine.Parse("Кофе;3", "ru-RU"));
    }

    [Fact]
    public void Parse_BrosaetPriNechislovomKolichestve()
    {
        Assert.Throws<FormatException>(
            () => OrderLine.Parse("Кофе;три;129,90", "ru-RU"));
    }
}
```

```bash
dotnet run --project src/Practice01
dotnet test Practice01.slnx
```

**Ожидаемый вывод.** В конце консольного вывода появится строка:

```text
Кофе: 3 x 129,90 = 389,70
```

`dotnet test` печатает `Passed: 16`, `Failed: 0`.

**Проверка.** Все 16 тестов зелёные. Строка `Кофе;3` без цены и строка с количеством `три` дают `FormatException`, а не тихо превращаются в ноль.

**Скриншот.**

![Отчёт dotnet test после шага 8](assets/screenshots/1-p1/step-08-test.png)

*Рисунок 3. Запуск `dotnet test Practice01.slnx` после шага 8: пройдены все 16 тестов.*

**Если пошло не так.** Если цена разобралась как 12990, вы передали инвариантную культуру вместо ru-RU: запятая стала разделителем тысяч. Если `Total` не совпадает с ожиданием, проверьте, что умножаете `Quantity` на `Price`, а не складываете.

## Варианты заданий

Общий контракт для всех бригад: сигнатуры методов в `Converters` и `OrderLine.Parse` не меняются, все 16 тестов остаются зелёными. Бригада получает свою культуру, строку заказа, промокод и контекст. Номер строки таблицы совпадает с номером бригады.

Приёмочный критерий проверяйте так: разберите свою строку через `OrderLine.Parse`, посчитайте `Total` и вызовите `Discount(Total, промокод)`.

| № | Входные данные: культура, строка, промокод | Приёмочный критерий | Контекст |
|---|---|---|---|
| 1 | `ru-RU`, `Кофе;3;129,90`, `STUDENT` | `3 × 129.90 = 389.70`; скидка `38.97` | Кофейня самообслуживания |
| 2 | `ru-RU`, `Чай;2;89,50`, `TEACHER` | `2 × 89.50 = 179.00`; скидка `35.80` | Чайная лавка |
| 3 | `ru-RU`, `Книга;1;1250,00`, без кода | `1 × 1250.00 = 1250.00`; скидка `null` | Книжный магазин |
| 4 | `en-US`, `Кофе;3;129.90`, `TEACHER` | `3 × 129.90 = 389.70`; скидка `77.94` | Кофейня у вокзала |
| 5 | `en-US`, `Печенье;10;35.25`, `STUDENT` | `10 × 35.25 = 352.50`; скидка `35.25` | Пекарня |
| 6 | `de-DE`, `Сок;4;99,90`, `STUDENT` | `4 × 99.90 = 399.60`; скидка `39.96` | Соковый бар |
| 7 | `de-DE`, `Шоколад;2;149,90`, `TEACHER` | `2 × 149.90 = 299.80`; скидка `59.96` | Кондитерская |
| 8 | `ru-RU`, `Хлеб;1;45,00`, `VIP` | исключение `ArgumentOutOfRangeException` | Хлебный киоск |
| 9 | `en-US`, `Молоко;2;79.90`, без кода | `2 × 79.90 = 159.80`; скидка `null` | Молочная ферма |
| 10 | `ru-RU`, `Сыр;1;899,00`, `STUDENT` | `1 × 899.00 = 899.00`; скидка `89.90` | Сыроварня |
| 11 | `de-DE`, `Яблоко;6;15,50`, без кода | `6 × 15.50 = 93.00`; скидка `null` | Фруктовый ларёк |
| 12 | `ru-RU`, `Ручка;12;24,90`, `TEACHER` | `12 × 24.90 = 298.80`; скидка `59.76` | Канцелярский магазин |
| 13 | `en-US`, `Тетрадь;5;39.90`, `VIP` | для VIP исключение `ArgumentOutOfRangeException` | Школьный склад |
| 14 | `de-DE`, `Кофе;2;129,90`, `STUDENT` | `2 × 129.90 = 259.80`; скидка `25.98` | Кофейный автомат |
| 15 | `en-US`, `Чай;7;89.50`, `TEACHER` | `7 × 89.50 = 626.50`; скидка `125.30` | Чайный клуб |

## Критерии оценки

| Критерий | Баллы |
|---|---|
| Сборка решения без ошибок и предупреждений | 10 |
| Все тесты зелёные | 25 |
| `TryParseInt` разбирает только целые и не падает на `null` | 5 |
| `ParseMoney` и `FormatMoney` учитывают культуру | 10 |
| Переполнение обрабатывается через `checked` | 10 |
| `Discount` возвращает `null` для пустого кода | 10 |
| `OrderLine.Parse` разбирает строку и считает `Total` | 10 |
| Контрольные вопросы отвечены, отчёт сдан | 10 |
| Код соответствует варианту бригады | 10 |

## Контрольные вопросы

1. Чем `default(int)` отличается от `default(string)` и почему?
2. Почему `(int)19.75` даёт 19, а не 20?
3. В чём разница между `Parse` и `TryParse` и когда выбирают каждый?
4. Почему `decimal.Parse("3,14", CultureInfo.InvariantCulture)` даёт 314?
5. Что произойдёт при `int.MaxValue + 1` и чем это отличается от `checked`?
6. Зачем нужен `Nullable<decimal>` и что делает оператор `??`?
7. Почему `OrderLine` объявлен как `record`, а не как обычный класс?

## Требования к репозиторию

- Решение лежит в папке `practice-01` и содержит `Practice01.slnx`, проект приложения и проект тестов.
- Коммитятся только исходники (`*.cs`, `*.csproj`, `*.slnx`). Папки `bin/` и `obj/` не коммитятся.
- `dotnet test Practice01.slnx` проходит без ошибок.
- В коде нет закомментированных блоков и заглушек.

## Материалы

- Лекция 1 «Введение в платформу .NET и типы данных C#»: `course/chapter-01/lecture-01.md`.
- Эталонное решение: `solutions/practice-01/`.
- Документация .NET: https://learn.microsoft.com/dotnet/.
