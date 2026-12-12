---
id: "2-p3"
kind: practice
number: 7
title: "Создание классов и объектов"
hours: 2
prerequisites: []
outcomes: ["ПК 1.2", "ОК 04"]
sources: []
file: "course/chapter-02/practice-03.md"
planned: false
---

# Практическая работа 7. Создание классов и объектов

**Тема:** классы и объекты, поля, конструкторы, свойства, статические члены, равенство объектов.

**Аудитория:** студенты группы ИБ-243, специальность 09.02.07 «Информационные системы и программирование».

**Время:** 2 часа.

**Пререквизиты:** лекция «Объектно-ориентированное программирование» (`course/chapter-02/lecture-03.md`).

## Цель работы

Собрать консольное приложение и проект тестов, в которых класс `BackupJob` описывает задание резервного копирования: хранит состояние в полях, защищает инварианты свойствами, считает созданные объекты и корректно сравнивается с другими заданиями. Работа формирует ПК 1.2 «Разрабатывать программные модули в соответствии с техническим заданием» и ОК 04 «Эффективно взаимодействовать и работать в коллективе и команде».

В результате вы:

- объявите класс, создадите объекты и увидите разницу между полем и свойством;
- свяжете конструкторы через `this` и перегрузите конструктор;
- закроете запись в свойство через `private set` и `init`;
- добавите методы экземпляра и статические члены;
- переопределите `ToString`, `Equals` и `GetHashCode` и объясните, почему `==` сравнивает ссылки.

## Что должно получиться

Решение `Practice03.slnx` из двух проектов: консольного `src/Practice03` и тестового `tests/Practice03.Tests`. В консольном проекте два файла: `BackupJob.cs` и `Program.cs`. В тестовом один: `BackupJobTests.cs`.

```text
practice-03/
├── Practice03.slnx
├── src/Practice03/
│   ├── Practice03.csproj
│   ├── BackupJob.cs
│   └── Program.cs
└── tests/Practice03.Tests/
    ├── Practice03.Tests.csproj
    └── BackupJobTests.cs
```

К концу работы `dotnet test` показывает 18 зелёных тестов, а `dotnet run` печатает сравнение двух объектов.

## Теоретическая часть

Класс — это шаблон, а объект — его экземпляр. Поля хранят состояние объекта, а свойства управляют доступом к нему: геттер отдаёт значение, сеттер может проверить данные перед записью. Поле лучше держать `private`, чтобы инвариант класса нельзя было нарушить снаружи.

Конструктор инициализирует объект и вызывается при `new`. Если конструкторов несколько, один может передать работу другому через `: this(...)`, а ключевое слово `this` внутри метода означает текущий объект. Обращаться к сеттеру можно только так, как он разрешает: `private set` закрывает запись снаружи класса, `init` разрешает её только в конструкторе и инициализаторе объекта.

Статические члены принадлежат классу, а не объекту: они не видят `this` и живут в одном экземпляре на всю программу. `ToString`, `Equals` и `GetHashCode` наследуются от `object`; если их не переопределить, `ToString` печатает имя типа, а `Equals` сравнивает ссылки. Оператор `==` для классов по умолчанию тоже сравнивает ссылки и не меняется от переопределения `Equals`.

## Пошаговая реализация

### Шаг 1. Создайте решение и объявите класс

**Зачем.** Нужен каркас из консольного проекта и проекта тестов, а затем минимальный класс `BackupJob` с полем и конструктором: так видно, что объект создаётся вызовом `new`.

**Выполните.**

```bash
mkdir practice-03
cd practice-03
dotnet new sln -n Practice03
dotnet new console -n Practice03 -o src/Practice03
dotnet new xunit -n Practice03.Tests -o tests/Practice03.Tests
dotnet sln Practice03.slnx add src/Practice03/Practice03.csproj
dotnet sln Practice03.slnx add tests/Practice03.Tests/Practice03.Tests.csproj
dotnet add tests/Practice03.Tests/Practice03.Tests.csproj \
    reference src/Practice03/Practice03.csproj
rm tests/Practice03.Tests/UnitTest1.cs
dotnet build Practice03.slnx
```

Шаблоны сообщают о создании решения и проектов. Сборка заканчивается так:

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

Время сборки у вас будет другим.

Теперь создайте `src/Practice03/BackupJob.cs`:

```csharp
namespace Practice03;

public class BackupJob
{
    public string Name;

    public BackupJob(string name)
    {
        Name = name;
    }
}
```

Замените `src/Practice03/Program.cs`:

```csharp
using Practice03;

BackupJob job = new("Копия журнала");
Console.WriteLine($"задание: {job.Name}");
```

И создайте `tests/Practice03.Tests/BackupJobTests.cs`:

```csharp
namespace Practice03.Tests;

public class BackupJobTests
{
    [Fact]
    public void Constructor_ZapominaetImya()
    {
        BackupJob job = new("Копия журнала");

        Assert.Equal("Копия журнала", job.Name);
    }
}
```

**Ожидаемый вывод.** `dotnet run --project src/Practice03` выводит:

```text
задание: Копия журнала
```

`dotnet test Practice03.slnx` заканчивается строкой:

```text
Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1
```

Длительность и имя сборки в конце строки зависят от машины.

**Проверка.** Сборка прошла с кодом 0, `dotnet run` напечатал имя задания, а `dotnet test` показывает один зелёный тест.

**Скриншот.** Не снимается: результат шага виден в выводе сборки и тестов.

**Если пошло не так.** Если `dotnet` не найден, установите .NET SDK 10 и перезапустите терминал. Если шаблон создал `Practice03.sln` вместо `Practice03.slnx`, подставляйте это имя во все команды. Если тест не видит `BackupJob`, проверьте, что в `Practice03.csproj` есть ссылка на проект приложения и что оба файла лежат в пространстве имён `Practice03`.

### Шаг 2. Добавьте поля, перегрузку конструктора и `this`

**Зачем.** У задания две характеристики, и конструктор без длительности должен подставлять значение по умолчанию. Цепочка `: this(name, 30)` не дублирует инициализацию, а `this.Name` показывает, как отличить поле от параметра с тем же именем.

**Выполните.** Замените `src/Practice03/BackupJob.cs`:

```csharp
namespace Practice03;

public class BackupJob
{
    public string Name;
    public int DurationMinutes;

    public BackupJob(string name)
        : this(name, 30)
    {
    }

    public BackupJob(string name, int durationMinutes)
    {
        this.Name = name;
        this.DurationMinutes = durationMinutes;
    }
}
```

Замените `Program.cs`:

```csharp
using Practice03;

BackupJob quick = new("Быстрая копия");
BackupJob full = new("Полная копия", 90);
Console.WriteLine($"{quick.Name}: {quick.DurationMinutes} мин");
Console.WriteLine($"{full.Name}: {full.DurationMinutes} мин");
```

Добавьте в класс `BackupJobTests` два теста:

```csharp
    [Fact]
    public void Constructor_BezDlitelnosti_StavitTridtsat()
    {
        BackupJob job = new("Копия журнала");

        Assert.Equal(30, job.DurationMinutes);
    }

    [Fact]
    public void Constructor_SDlitelnostyu_ZapominaetZnachenie()
    {
        BackupJob job = new("Копия базы", 90);

        Assert.Equal(90, job.DurationMinutes);
    }
```

**Ожидаемый вывод.** Программа выводит:

```text
Быстрая копия: 30 мин
Полная копия: 90 мин
```

`dotnet test Practice03.slnx` показывает три зелёных теста:

```text
Passed!  - Failed:     0, Passed:     3, Skipped:     0, Total:     3
```

**Проверка.** Конструктор с одним аргументом даёт 30 минут, конструктор с двумя аргументами сохраняет переданное число.

**Скриншот.** Не требуется: вывод программы и число тестов приведены выше.

**Если пошло не так.** Если компилятор пишет `CS7036` про отсутствующий аргумент, проверьте, что первый конструктор вызывает `: this(name, 30)`. Если тест на 30 минут падает, значит цепочка конструкторов не сработала и поле осталось равно 0. Запись `this.Name = Name` присваивает параметр самому себе и даёт предупреждение `CS1717`: слева от `=` должен стоять `this.Name`.

### Шаг 3. Закройте поля свойствами и проверьте инвариант

**Зачем.** Публичное поле можно испортить снаружи: записать отрицательную длительность или пустое имя. Свойство с `private set` оставляет запись внутри класса, а проверка в сеттере не даёт создать задание с отрицательной длительностью.

**Выполните.** Замените `src/Practice03/BackupJob.cs`:

```csharp
namespace Practice03;

public class BackupJob
{
    private int durationMinutes;

    public BackupJob(string name)
        : this(name, 30)
    {
    }

    public BackupJob(string name, int durationMinutes)
    {
        Name = name;
        DurationMinutes = durationMinutes;
    }

    public string Name { get; }

    public int DurationMinutes
    {
        get => durationMinutes;
        private set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value));
            }

            durationMinutes = value;
        }
    }
}
```

Замените `Program.cs`:

```csharp
using Practice03;

BackupJob job = new("Копия базы", 90);
Console.WriteLine($"{job.Name}: {job.DurationMinutes} мин");

try
{
    _ = new BackupJob("Ошибка", -1);
}
catch (ArgumentOutOfRangeException error)
{
    Console.WriteLine($"исключение: {error.GetType().Name}");
}
```

Теперь проверьте, что запись снаружи запрещена. Добавьте в конец `Program.cs` две строки:

```csharp
BackupJob late = new("Поздняя");
late.DurationMinutes = 10;
```

и соберите проект: `dotnet build src/Practice03/Practice03.csproj`. Сообщение компилятора (перенесено по ширине):

```text
error CS0272: The property or indexer 'BackupJob.DurationMinutes'
cannot be used in this context because the set accessor is inaccessible
```

Удалите эти две строки: дальше они не нужны.

Добавьте в `BackupJobTests.cs` новый класс:

```csharp
public class BackupJobValidationTests
{
    [Fact]
    public void Constructor_OtritsatelnayaDlitelnostBrosaetIsklyuchenie()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new BackupJob("Ошибка", -1));
    }
}
```

**Ожидаемый вывод.** Запуск программы даёт:

```text
Копия базы: 90 мин
исключение: ArgumentOutOfRangeException
```

После удаления двух строк запустите `dotnet test Practice03.slnx`:

```text
Passed!  - Failed:     0, Passed:     4, Skipped:     0, Total:     4
```

**Проверка.** Присвоение `late.DurationMinutes = 10` не компилируется с `CS0272`, конструктор с `-1` бросает `ArgumentOutOfRangeException`, все четыре теста зелёные.

**Скриншот.**

![Запрет записи в private set](assets/screenshots/2-p3/step-03-privatnyi-setter.png)

*Рисунок 1. Сборка после попытки присвоить `DurationMinutes` извне: компилятор выдаёт `CS0272`.*

**Если пошло не так.** Если присвоение компилируется, сеттер остался публичным: должно быть `private set`. Если `ArgumentOutOfRangeException` не бросается, проверка `value < 0` стоит не в том сеттере или не выполняется вовсе. Если тест не находит тип исключения, добавьте `using System;` в начало файла теста.

### Шаг 4. Добавьте методы экземпляра

**Зачем.** Данные без поведения — просто структура. Метод `Extend` меняет состояние через проверку, а свойство `IsLong` вычисляет признак из текущей длительности, а не хранит его отдельно.

**Выполните.** Добавьте в класс `BackupJob` после свойства `DurationMinutes`:

```csharp
    public bool IsLong => DurationMinutes >= 60;

    public void Extend(int minutes)
    {
        if (minutes <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(minutes));
        }

        DurationMinutes += minutes;
    }
```

Замените `Program.cs`:

```csharp
using Practice03;

BackupJob job = new("Копия базы", 50);
Console.WriteLine($"долгое до продления: {job.IsLong}");
job.Extend(20);
Console.WriteLine($"долгое после: {job.IsLong}, минут: {job.DurationMinutes}");

try
{
    job.Extend(0);
}
catch (ArgumentOutOfRangeException error)
{
    Console.WriteLine($"исключение: {error.GetType().Name}");
}
```

Добавьте в `BackupJobTests.cs`:

```csharp
public class BackupJobMethodsTests
{
    [Fact]
    public void Extend_UvelichivaetDlitelnost()
    {
        BackupJob job = new("Копия", 20);

        job.Extend(25);

        Assert.Equal(45, job.DurationMinutes);
    }

    [Fact]
    public void Extend_NulevoeIliOtritsatelnoeZnachenieBrosaetIsklyuchenie()
    {
        BackupJob job = new("Копия", 20);

        Assert.Throws<ArgumentOutOfRangeException>(() => job.Extend(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => job.Extend(-5));
        Assert.Equal(20, job.DurationMinutes);
    }

    [Theory]
    [InlineData(59, false)]
    [InlineData(60, true)]
    [InlineData(61, true)]
    public void IsLong_TrueNagranitseShestidesyat(int minutes, bool expected)
    {
        BackupJob job = new("Копия", minutes);

        Assert.Equal(expected, job.IsLong);
    }
}
```

**Ожидаемый вывод.** В консоли появляется:

```text
долгое до продления: False
долгое после: True, минут: 70
исключение: ArgumentOutOfRangeException
```

`dotnet test Practice03.slnx` показывает девять тестов: три случая теории считаются отдельно.

```text
Passed!  - Failed:     0, Passed:     9, Skipped:     0, Total:     9
```

**Проверка.** После `Extend(20)` длительность равна 70, `IsLong` стал `True`, а `Extend(0)` бросает исключение и не меняет длительность.

**Скриншот.** Без снимка: проверка шага — вывод программы и девять тестов.

**Если пошло не так.** Если `IsLong` всегда `false`, свойство хранит отдельное поле вместо вычисления по `DurationMinutes`. Если `Extend` не бросает исключение, проверка `minutes <= 0` потерялась. Если теория падает на 60, сравнение написано как `>` вместо `>=`.

### Шаг 5. Добавьте статические члены

**Зачем.** Счётчик созданных заданий относится к классу целиком, а не к одному объекту, поэтому он статический. Фабрика `CreateQuick` показывает, что статический метод может вернуть новый объект, не имея своего `this`.

**Выполните.** В начало класса `BackupJob` добавьте статическое поле:

```csharp
    private static int created;
```

В конструктор с двумя аргументами добавьте `created++;` после присваивания длительности:

```csharp
        Name = name;
        DurationMinutes = durationMinutes;
        created++;
```

Добавьте в класс:

```csharp
    public static int Created => created;

    public static BackupJob CreateQuick(string name) => new(name, 5);
```

Замените `Program.cs`:

```csharp
using Practice03;

_ = new BackupJob("Первая");
_ = new BackupJob("Вторая", 90);
Console.WriteLine($"создано заданий: {BackupJob.Created}");

BackupJob quick = BackupJob.CreateQuick("Срочная копия");
Console.WriteLine($"{quick.Name}: {quick.DurationMinutes} мин");
Console.WriteLine($"долгое: {quick.IsLong}");
```

Добавьте в `BackupJobTests.cs`:

```csharp
public class BackupJobStaticTests
{
    [Fact]
    public void Created_UvelichivaetsyaNaKazhdyiObekt()
    {
        int before = BackupJob.Created;

        _ = new BackupJob("Первая");
        _ = new BackupJob("Вторая", 10);

        Assert.Equal(before + 2, BackupJob.Created);
    }

    [Fact]
    public void CreateQuick_VozvrashchaetKorotkoeZadanie()
    {
        BackupJob job = BackupJob.CreateQuick("Срочная");

        Assert.Equal("Срочная", job.Name);
        Assert.Equal(5, job.DurationMinutes);
        Assert.False(job.IsLong);
    }
}
```

**Ожидаемый вывод.** `dotnet run` печатает:

```text
создано заданий: 2
Срочная копия: 5 мин
долгое: False
```

`dotnet test Practice03.slnx` показывает одиннадцать зелёных тестов:

```text
Passed!  - Failed:     0, Passed:    11, Skipped:     0, Total:    11
```

**Проверка.** Счётчик вырос на два после двух `new`, а `CreateQuick` вернул задание на 5 минут, которое не считается долгим.

**Скриншот.** Без снимка: счётчик и фабрика видны в выводе команд.

**Если пошло не так.** Если `Created` всегда 0, поле объявлено без `static` или инкремент стоит только в одном конструкторе: оба конструктора в итоге проходят через второй, поэтому `created++` достаточно поставить там. Если обращение `BackupJob.Created` не компилируется, свойство тоже должно быть `static`.

### Шаг 6. Добавьте `init`-свойство и инициализатор объекта

**Зачем.** Цель копирования известна на момент создания и не должна меняться потом: для этого подходит `init`, который работает в конструкторе и в инициализаторе объекта, но не в обычном присваивании.

**Выполните.** В конструктор `BackupJob(string, int)` добавьте строку:

```csharp
        Target = "local";
```

и добавьте свойство после `Name`:

```csharp
    public string Target { get; init; }
```

Замените `Program.cs`:

```csharp
using Practice03;

List<BackupJob> jobs =
[
    new("Копия базы", 90),
    new("Копия журнала") { Target = "сеть" },
];

foreach (BackupJob job in jobs)
{
    Console.WriteLine($"{job.Name}: цель {job.Target}");
}
```

Проверьте запрет на позднюю запись: добавьте в конец `Program.cs`:

```csharp
BackupJob late = new("Поздняя");
late.Target = "диск";
```

и запустите сборку: `dotnet build src/Practice03/Practice03.csproj`. Сборка останавливается с текстом (перенесён по ширине):

```text
error CS8852: Init-only property or indexer 'BackupJob.Target' can
only be assigned in an object initializer, or on 'this' or 'base' in
an instance constructor or an 'init' accessor
```

Удалите эти две строки.

Добавьте в `BackupJobTests.cs`:

```csharp
public class BackupJobInitializerTests
{
    [Fact]
    public void Initializer_ZadaetTselPosleKonstruktora()
    {
        BackupJob job = new("Копия") { Target = "сеть" };

        Assert.Equal("сеть", job.Target);
    }
}
```

**Ожидаемый вывод.** Результат запуска:

```text
Копия базы: цель local
Копия журнала: цель сеть
```

Уберите строки и проверьте тесты заново:

```text
Passed!  - Failed:     0, Passed:    12, Skipped:     0, Total:    12
```

**Проверка.** Запись `late.Target = "диск"` не компилируется с `CS8852`, инициализатор меняет цель первого объекта на `сеть`, у второго объекта цель остаётся `local`.

**Скриншот.** Без снимка: цель объектов и ошибка `CS8852` разобраны в тексте.

**Если пошло не так.** Если `CS8852` не появляется, свойство объявлено как `set`, а не `init`. Если `Target` равен `null`, в конструкторе забыли `Target = "local";`. Если инициализатор не компилируется, проверьте фигурные скобки: `new("Копия") { Target = "сеть" }`.

### Шаг 7. Переопределите `ToString`

**Зачем.** По умолчанию `Console.WriteLine(job)` печатает имя типа, и по нему ничего не понять. Свой `ToString` делает объект читаемым в выводе, журнале и отладочной консоли.

**Выполните.** Добавьте в класс `BackupJob`:

```csharp
    public override string ToString() =>
        $"{Name}: {DurationMinutes} мин, цель {Target}";
```

Замените `Program.cs`:

```csharp
using Practice03;

BackupJob job = new("Копия базы", 90) { Target = "сеть" };
Console.WriteLine(job);
Console.WriteLine($"строка: {job}");
```

Добавьте в `BackupJobTests.cs`:

```csharp
public class BackupJobToStringTests
{
    [Fact]
    public void ToString_PokazyvaetImyaDlitelnostITsel()
    {
        BackupJob job = new("Копия базы", 90) { Target = "сеть" };

        Assert.Equal("Копия базы: 90 мин, цель сеть", job.ToString());
    }
}
```

**Ожидаемый вывод.** Программа печатает:

```text
Копия базы: 90 мин, цель сеть
строка: Копия базы: 90 мин, цель сеть
```

`dotnet test Practice03.slnx` показывает тринадцать зелёных тестов:

```text
Passed!  - Failed:     0, Passed:    13, Skipped:     0, Total:    13
```

**Проверка.** Обе строки совпадают и содержат имя, длительность и цель.

**Скриншот.** Без снимка: формат строки закреплён тестом.

**Если пошло не так.** Если печатается `Practice03.BackupJob`, метод не переопределён: нужен `override`. Если формат не совпадает с тестом, сверьте пробелы и запятую в интерполяции строки.

### Шаг 8. Сравните объекты через `Equals`, `GetHashCode` и `==`

**Зачем.** Два задания с одинаковыми данными должны считаться равными в коллекциях и проверках, даже если это разные объекты в памяти. Для этого переопределяют `Equals` и `GetHashCode`, но оператор `==` остаётся сравнением ссылок, пока его не переопределили отдельно.

**Выполните.** Измените объявление класса:

```csharp
public class BackupJob : IEquatable<BackupJob>
```

и добавьте в конец класса:

```csharp
    public bool Equals(BackupJob? other)
    {
        if (other is null)
        {
            return false;
        }

        return Name == other.Name
            && DurationMinutes == other.DurationMinutes
            && Target == other.Target;
    }

    public override bool Equals(object? obj) => Equals(obj as BackupJob);

    public override int GetHashCode() =>
        HashCode.Combine(Name, DurationMinutes, Target);
```

Замените `Program.cs`:

```csharp
using Practice03;

BackupJob first = new("Ночная копия", 120);
BackupJob second = new("Ночная копия", 120);
BackupJob third = new("Ночная копия", 90);

Console.WriteLine($"Equals(first, second): {first.Equals(second)}");
Console.WriteLine($"Equals(first, third): {first.Equals(third)}");
Console.WriteLine($"first == second: {first == second}");
Console.WriteLine($"ReferenceEquals: {ReferenceEquals(first, second)}");
bool sameHash = first.GetHashCode() == second.GetHashCode();
Console.WriteLine($"хеши равны: {sameHash}");
```

Добавьте в `BackupJobTests.cs`:

```csharp
public class BackupJobEqualityTests
{
    [Fact]
    public void Equals_SravnivaetZnacheniyaPoljei()
    {
        BackupJob left = new("Копия", 30) { Target = "сеть" };
        BackupJob right = new("Копия", 30) { Target = "сеть" };
        BackupJob other = new("Копия", 31) { Target = "сеть" };

        Assert.True(left.Equals(right));
        Assert.False(left.Equals(other));
        Assert.False(left.Equals(null));
    }

    [Fact]
    public void Equals_RazlichnayaTselDaetFalse()
    {
        BackupJob local = new("Копия", 30) { Target = "local" };
        BackupJob network = new("Копия", 30) { Target = "сеть" };

        Assert.NotEqual(local, network);
    }

    [Fact]
    public void Equals_ObjectRabotaetCherezTip()
    {
        BackupJob left = new("Копия", 30);
        object right = new BackupJob("Копия", 30);

        Assert.True(left.Equals(right));
    }

    [Fact]
    public void GetHashCode_SovpadaetDlyaRavnyhObektov()
    {
        BackupJob left = new("Копия", 30) { Target = "сеть" };
        BackupJob right = new("Копия", 30) { Target = "сеть" };

        Assert.Equal(left.GetHashCode(), right.GetHashCode());
    }

    [Fact]
    public void Operator_RavnoSravnivaetSsylki()
    {
        BackupJob left = new("Копия", 30);
        BackupJob right = new("Копия", 30);

        Assert.False(left == right);
        Assert.True(ReferenceEquals(left, left));
    }
}
```

**Ожидаемый вывод.** `dotnet run --project src/Practice03` показывает:

```text
Equals(first, second): True
Equals(first, third): False
first == second: False
ReferenceEquals: False
хеши равны: True
```

`dotnet test Practice03.slnx` показывает восемнадцать зелёных тестов:

```text
Passed!  - Failed:     0, Passed:    18, Skipped:     0, Total:    18
```

**Проверка.** `Equals` сравнивает значения полей, `==` для двух разных объектов даёт `False`, а у равных объектов совпадают хеши.

**Скриншот.**

![Итоговый прогон тестов](assets/screenshots/2-p3/step-08-testy.png)

*Рисунок 2. `dotnet test Practice03.slnx`: восемнадцать тестов зелёные.*

![Сравнение двух объектов](assets/screenshots/2-p3/step-08-sravnenie.png)

*Рисунок 3. `dotnet run`: `Equals` даёт `True`, а `==` и `ReferenceEquals` дают `False`.*

**Если пошло не так.** Если `Equals(object)` не работает, забыт `override` или в `obj as BackupJob` опечатка в имени типа. Если тест хешей падает, `GetHashCode` использует не те поля, что `Equals`. Если `first == second` неожиданно даёт `True`, оператор `==` где-то переопределён, хотя в этой работе его не переопределяют.

## Варианты заданий

Общий контракт для всех бригад: сигнатуры `BackupJob`, `Extend`, `CreateQuick`, `Equals` и `ToString` не меняются, все 18 тестов остаются зелёными. Бригада получает свои имя, длительность, цель и продление. Номер строки таблицы совпадает с номером бригады.

Данные записаны так: `имя; длительность; цель; продление`. Создайте `job` с этими данными, вызовите `job.Extend(продление)`, если продление больше нуля, и создайте `twin` с тем же именем и целью, но с исходной длительностью из таблицы (той, что была до `Extend`), без продления. Приёмочный критерий записан четырьмя значениями: итоговая длительность, `IsLong`, `Equals(job, twin)`, `job == twin`. Если `Equals` даёт `true`, проверьте ещё равенство `GetHashCode()`.

| № | Данные: имя; длительность; цель; продление | Приёмочный критерий: итог, IsLong, Equals, == | Контекст |
|---|---|---|---|
| 1 | Ночная копия базы; 90; local; 30 | 120, да, нет, нет | Сервер базы данных |
| 2 | Копия журнала; 10; сеть; 50 | 60, да, нет, нет | Журнал приложений |
| 3 | Архив за месяц; 45; local; 0 | 45, нет, да, нет | Долгое хранение |
| 4 | Копия веб-сервера; 120; сеть; 5 | 125, да, нет, нет | Веб-узел |
| 5 | Снимок конфигурации; 5; local; 10 | 15, нет, нет, нет | Сетевой роутер |
| 6 | Копия почты; 30; сеть; 30 | 60, да, нет, нет | Почтовый сервер |
| 7 | Резерв каталога; 59; local; 1 | 60, да, нет, нет | Файловый сервер |
| 8 | Копия БД; 60; local; 0 | 60, да, да, нет | Критичная база |
| 9 | Архив логов; 25; сеть; 35 | 60, да, нет, нет | Сервер логов |
| 10 | Копия образа; 200; local; 0 | 200, да, да, нет | Витрина образов |
| 11 | Снимок ВМ; 15; сеть; 45 | 60, да, нет, нет | Гипервизор |
| 12 | Копия файлов; 75; local; 0 | 75, да, да, нет | Домашний NAS |
| 13 | Архив отчётов; 0; local; 0 | 0, нет, да, нет | Бухгалтерия |
| 14 | Копия профиля; 20; сеть; 40 | 60, да, нет, нет | Рабочая станция |
| 15 | Полный бэкап; 180; local; 120 | 300, да, нет, нет | Хранилище дата-центра |

## Критерии оценки

| Критерий | Баллы |
|---|---|
| Сборка решения без ошибок и предупреждений | 10 |
| Все 18 тестов зелёные | 20 |
| Класс объявлен, конструкторы связаны через `this` | 10 |
| `DurationMinutes` защищено `private set` и проверкой | 10 |
| `Extend` и `IsLong` работают, неположительное продление бросает исключение | 10 |
| `Created` и `CreateQuick` корректно считают и создают объекты | 10 |
| `Target` с `init`, инициализатор объекта и `ToString` работают | 10 |
| `Equals` и `GetHashCode` согласованы, разница с `==` объяснена | 10 |
| Вариант бригады выполнен и проверен по критерию | 5 |
| Контрольные вопросы отвечены, отчёт сдан | 5 |

## Контрольные вопросы

1. Чем поле отличается от свойства и зачем поле делают `private`?
2. Что делает `: this(name, 30)` и где ещё используется `this`?
3. Почему `private set` запрещает запись снаружи, но разрешает её внутри класса?
4. Чем `init` отличается от `private set` и когда выбирают каждый?
5. Зачем `Created` объявлено статическим и что будет, если убрать `static`?
6. Что напечатает `Console.WriteLine(job)` без переопределения `ToString`?
7. Почему `first == second` даёт `False`, хотя `first.Equals(second)` даёт `True`?

**Ответы.**

1. Поле хранит значение напрямую, свойство — это пара методов доступа. Приватное поле нельзя изменить снаружи, поэтому проверки в сеттере нельзя обойти.
2. Первый конструктор передаёт аргументы второму, и инициализация не дублируется. `this` также означает текущий объект, например в `this.Name = name`.
3. `private set` доступен только коду внутри класса. Внешний код видит геттер, но не сеттер, и компилятор выдаёт `CS0272`.
4. `init` разрешает запись в конструкторе и инициализаторе объекта, а `private set` — в любом методе класса. `init` выбирают для неизменяемых после создания данных, `private set` — для полей, которые класс меняет сам.
5. Счётчик принадлежит классу и общий для всех объектов. Без `static` у каждого объекта был бы свой счётчик, и `BackupJob.Created` не компилировалось бы.
6. Имя типа: `Practice03.BackupJob`. Метод `object.ToString` возвращает полное имя типа.
7. `Equals` переопределён и сравнивает поля, а `==` для классов по умолчанию сравнивает ссылки. Два одинаковых по данным объекта лежат в разных местах памяти. Чтобы `==` тоже сравнивал значения, оператор переопределяют отдельно вместе с `Equals` и `GetHashCode`.

## Требования к репозиторию

- Решение лежит в папке `practice-03` и содержит `Practice03.slnx`, проект приложения и проект тестов.
- Коммитятся только исходники (`*.cs`, `*.csproj`, `*.slnx`). Папки `bin/` и `obj/` не коммитятся.
- `dotnet test Practice03.slnx` проходит без ошибок.
- В коде нет закомментированных блоков и заглушек.

## Материалы

- Лекция «Объектно-ориентированное программирование»: `course/chapter-02/lecture-03.md`.
- Эталонное решение: `solutions/practice-03/`.
- Документация .NET: https://learn.microsoft.com/dotnet/.
