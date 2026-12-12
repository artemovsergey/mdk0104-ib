---
id: "2-p4"
kind: practice
number: 8
title: "Реализация наследования и виртуальных методов"
hours: 2
prerequisites: []
outcomes: ["ПК 1.2", "ОК 05"]
sources: []
file: "course/chapter-02/practice-04.md"
planned: false
---

# Практическая работа 8. Реализация наследования и виртуальных методов

**Тема:** наследование, `base(...)`, виртуальные и абстрактные методы, полиморфизм, `protected`, `sealed override`, переопределение `ToString`.

**Аудитория:** студенты группы ИБ-243, специальность 09.02.07 «Информационные системы и программирование».

**Время:** 2 часа.

**Пререквизиты:** лекция «Объектно-ориентированное программирование» (`course/chapter-02/lecture-03.md`) и практическая работа 7 «Создание классов и объектов».

## Цель работы

Собрать консольное приложение и проект тестов, в которых иерархия классов описывает события журнала безопасности: базовый класс хранит источник и важность события, наследники добавляют свои данные и по-разному считают риск. Работа формирует ПК 1.2 «Разрабатывать программные модули в соответствии с техническим заданием» и ОК 05 «Осуществлять устную и письменную коммуникацию на государственном языке Российской Федерации с учётом особенностей социального и культурного контекста»: имена классов, сообщения и отчёт должны читаться человеком.

В результате вы:

- объявите базовый класс с конструктором и виртуальным методом;
- унаследуете класс и передадите данные в базовый конструктор через `base(...)`;
- переопределите метод через `override` и вызовете версию предка через `base.Describe()`;
- сделаете базовый класс абстрактным и добавите абстрактный член;
- соберёте полиморфный список ссылок базового типа и увидите, чей метод вызывается;
- откроете член наследникам через `protected` и запретите дальнейшее переопределение через `sealed`;
- переопределите `ToString` и проверите, какой метод срабатывает при печати.

## Что должно получиться

Решение `Practice04.slnx` из двух проектов: консольного `src/Practice04` и тестового `tests/Practice04.Tests`. В приложении пять файлов, в тестовом проекте один.

```text
practice-04/
├── Practice04.slnx
├── src/Practice04/
│   ├── Practice04.csproj
│   ├── AuditEvent.cs
│   ├── LoginEvent.cs
│   ├── FileAccessEvent.cs
│   ├── CriticalLoginEvent.cs
│   └── Program.cs
└── tests/Practice04.Tests/
    ├── Practice04.Tests.csproj
    └── AuditEventTests.cs
```

К концу работы `dotnet test` показывает 14 зелёных тестов, а `dotnet run` печатает два одинаковых отчёта: первый через `ToString`, второй через `Describe`.

## Теоретическая часть

Наследование позволяет производному классу получить члены базового и добавить свои. Запись `class LoginEvent : AuditEvent` означает «вход в систему является событием аудита»: у входа есть всё, что есть у события, плюс имя пользователя. Конструктор наследника обязан привести базовую часть в согласованное состояние, поэтому первым делом вызывает конструктор предка: `: base(source, severity)`.

Виртуальный метод объявляется в базовом классе словом `virtual`, а наследник заменяет реализацию словом `override`. Компилятор проверяет, что у типа ссылки есть метод с такой сигнатурой, но конкретную реализацию среда выполнения выбирает по фактическому типу объекта. Поэтому `AuditEvent item = new LoginEvent(...)` вызывает `LoginEvent.Describe`. Если внутри переопределения нужна работа предка, её вызывают через `base.Describe()`.

Абстрактный класс нельзя создать напрямую: он описывает неполный тип. Абстрактный член объявляет сигнатуру без тела, и каждый конкретный наследник обязан дать реализацию. Модификатор `protected` открывает член наследникам, но закрывает внешнему коду. `sealed override` завершает цепочку: следующий наследник не сможет переопределить метод ещё раз.

`ToString` объявлен в `object` и потому доступен любому типу. `Console.WriteLine(item)` вызывает `ToString`. Если базовый класс переопределил `ToString` и внутри вызвал виртуальный `Describe`, то сработает самая производная реализация `Describe`, хотя сам `ToString` объявлен один раз.

## Пошаговая реализация

### Шаг 1. Создайте решение и базовый класс с конструктором

**Зачем.** Нужен каркас из консольного проекта и проекта тестов, а затем минимальный класс `AuditEvent`: он хранит источник и важность события, а `Describe` собирает их в читаемую строку. Пока класс конкретный, его можно создать напрямую и проверить конструктор.

**Выполните.**

```bash
mkdir practice-04
cd practice-04
dotnet new sln -n Practice04
dotnet new console -n Practice04 -o src/Practice04
dotnet new xunit -n Practice04.Tests -o tests/Practice04.Tests
dotnet sln Practice04.slnx add src/Practice04/Practice04.csproj
dotnet sln Practice04.slnx add tests/Practice04.Tests/Practice04.Tests.csproj
dotnet add tests/Practice04.Tests/Practice04.Tests.csproj \
    reference src/Practice04/Practice04.csproj
rm tests/Practice04.Tests/UnitTest1.cs
dotnet build Practice04.slnx
```

Шаблоны сообщают о создании решения и проектов. Сборка заканчивается так:

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

Время сборки у вас будет другим.

Создайте `src/Practice04/AuditEvent.cs`:

```csharp
namespace Practice04;

public class AuditEvent
{
    public AuditEvent(string source, int severity)
    {
        Source = source;
        Severity = severity;
    }

    public string Source { get; }

    public int Severity { get; }

    public virtual string Describe() => $"{Source}: важность {Severity}";
}
```

Замените `src/Practice04/Program.cs`:

```csharp
using Practice04;

AuditEvent item = new("server-01", 5);
Console.WriteLine(item.Describe());
```

Создайте `tests/Practice04.Tests/AuditEventTests.cs`:

```csharp
namespace Practice04.Tests;

public class AuditEventTests
{
    [Fact]
    public void Constructor_ZapominaetIstochnikIVazhnost()
    {
        AuditEvent item = new("server-01", 5);

        Assert.Equal("server-01", item.Source);
        Assert.Equal(5, item.Severity);
    }

    [Fact]
    public void Describe_SoderzhitIstochnikIVazhnost()
    {
        AuditEvent item = new("server-01", 5);

        Assert.Contains("server-01", item.Describe());
        Assert.Contains("5", item.Describe());
    }
}
```

**Ожидаемый вывод.** `dotnet run --project src/Practice04` выводит:

```text
server-01: важность 5
```

`dotnet test Practice04.slnx` заканчивается строкой:

```text
Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2
```

**Проверка.** Сборка прошла с кодом 0, программа напечатала источник и важность, оба теста зелёные.

**Скриншот.** Не снимается: результат шага виден в выводе сборки и тестов.

**Если пошло не так.** Если `dotnet` не найден, установите .NET SDK 10 и перезапустите терминал. Если шаблон создал `Practice04.sln` вместо `Practice04.slnx`, подставляйте это имя во все команды. Если тест не видит `AuditEvent`, проверьте ссылку на проект приложения и пространство имён `Practice04` в обоих файлах.

### Шаг 2. Унаследуйте класс и вызовите `base(...)`

**Зачем.** `LoginEvent` добавляет имя пользователя, но источник и важность по-прежнему хранит базовый класс. Вызов `: base(source, severity)` передаёт эти данные наверх, а наследник занимается только своим полем.

**Выполните.** Создайте `src/Practice04/LoginEvent.cs`:

```csharp
namespace Practice04;

public class LoginEvent : AuditEvent
{
    public LoginEvent(string source, int severity, string user)
        : base(source, severity)
    {
        User = user;
    }

    public string User { get; }
}
```

Замените `src/Practice04/Program.cs`:

```csharp
using Practice04;

LoginEvent item = new("auth-02", 6, "petrova");
Console.WriteLine(item.Describe());
```

Добавьте в `tests/Practice04.Tests/AuditEventTests.cs` класс для проверки наследника:

```csharp
public class LoginEventTests
{
    [Fact]
    public void Constructor_CherezBaseZapolnyaetBazovyePolya()
    {
        LoginEvent item = new("auth-02", 6, "petrova");

        Assert.Equal("auth-02", item.Source);
        Assert.Equal(6, item.Severity);
    }

    [Fact]
    public void Constructor_ZapominaetPolzovatelya()
    {
        LoginEvent item = new("auth-02", 6, "petrova");

        Assert.Equal("petrova", item.User);
    }
}
```

**Ожидаемый вывод.** Программа вызывает унаследованный `Describe`:

```text
auth-02: важность 6
```

`dotnet test Practice04.slnx` показывает четыре зелёных теста:

```text
Passed!  - Failed:     0, Passed:     4, Skipped:     0, Total:     4
```

**Проверка.** `Source` и `Severity` заполнены через базовый конструктор, `User` хранит имя, всего четыре теста.

**Скриншот.** Не требуется: вывод и число тестов приведены выше.

**Если пошло не так.** Если компилятор пишет `CS7036` про отсутствующий аргумент, проверьте, что конструктор наследника вызывает `: base(source, severity)`. Если `Source` пуст, аргументы переданы не в том порядке. Если `LoginEvent` не видит `AuditEvent`, оба файла должны иметь одно пространство имён `Practice04`.

### Шаг 3. Переопределите `Describe` и вызовите `base.Describe()`

**Зачем.** Унаследованный метод ничего не знает о пользователе. Переопределение добавляет его к строке, а `base.Describe()` берёт готовую базовую часть, не повторяя формат источника и важности.

**Выполните.** Замените `src/Practice04/LoginEvent.cs`:

```csharp
namespace Practice04;

public class LoginEvent : AuditEvent
{
    public LoginEvent(string source, int severity, string user)
        : base(source, severity)
    {
        User = user;
    }

    public string User { get; }

    public override string Describe()
        => $"{base.Describe()}, вход {User}";
}
```

`Program.cs` не меняется: он уже вызывает `item.Describe()`.

Добавьте в класс `LoginEventTests`:

```csharp
    [Fact]
    public void Describe_DobavlyaetPolzovatelyaKBazovoiStroko()
    {
        LoginEvent item = new("auth-02", 6, "petrova");

        string text = item.Describe();

        Assert.StartsWith("auth-02: важность 6", text);
        Assert.Contains("petrova", text);
    }
```

**Ожидаемый вывод.** Программа печатает:

```text
auth-02: важность 6, вход petrova
```

`dotnet test Practice04.slnx` показывает пять зелёных тестов:

```text
Passed!  - Failed:     0, Passed:     5, Skipped:     0, Total:     5
```

**Проверка.** Строка начинается с базовой части и содержит имя пользователя, тест на `StartsWith` подтверждает, что `base.Describe()` действительно вызван.

**Скриншот.** Не снимается: результат шага виден в выводе программы и тестов.

**Если пошло не так.** Если строка не содержит пользователя, метод объявлен без `override` или в нём нет `User`. Если базовая часть исчезла, вызов `base.Describe()` потерялся. Если компилятор пишет `CS0114`, в базовом классе нет `virtual` либо в наследнике стоит `new`.

### Шаг 4. Сделайте класс абстрактным и добавьте абстрактный член

**Зачем.** Событие без конкретного вида не имеет смысла, а риск каждый вид считает по-своему. Абстрактный класс запрещает пустой объект, а абстрактный `RiskScore` заставляет каждого наследника дать формулу.

**Выполните.** Замените `src/Practice04/AuditEvent.cs`:

```csharp
namespace Practice04;

public abstract class AuditEvent
{
    public AuditEvent(string source, int severity)
    {
        Source = source;
        Severity = severity;
    }

    public string Source { get; }

    public int Severity { get; }

    public virtual string Describe() => $"{Source}: важность {Severity}";

    public abstract int RiskScore();
}
```

В `src/Practice04/LoginEvent.cs` добавьте после `Describe`:

```csharp
    public override int RiskScore() => Severity * 2;
```

Замените `src/Practice04/Program.cs`:

```csharp
using Practice04;

LoginEvent item = new("auth-02", 6, "petrova");
Console.WriteLine($"{item.Describe()}, риск {item.RiskScore()}");
```

В `AuditEventTests.cs` замените в двух тестах первого класса строку `AuditEvent item = new("server-01", 5);` на:

```csharp
        LoginEvent item = new("server-01", 5, "ivanov");
```

и добавьте в `LoginEventTests`:

```csharp
    [Fact]
    public void RiskScore_UdvaivaetVazhnost()
    {
        LoginEvent item = new("auth-02", 6, "petrova");

        Assert.Equal(12, item.RiskScore());
    }
```

Теперь проверьте запрет на создание абстрактного объекта. Добавьте в конец `Program.cs` строку:

```csharp
_ = new AuditEvent("server-01", 5);
```

и соберите проект: `dotnet build src/Practice04/Practice04.csproj`. Сообщение компилятора (перенесено по ширине):

```text
error CS0144: Cannot create an instance of the abstract type or
interface 'AuditEvent'
```

Удалите эту строку.

**Ожидаемый вывод.** После удаления программа печатает:

```text
auth-02: важность 6, вход petrova, риск 12
```

`dotnet test Practice04.slnx` показывает шесть зелёных тестов:

```text
Passed!  - Failed:     0, Passed:     6, Skipped:     0, Total:     6
```

**Проверка.** `new AuditEvent(...)` не компилируется с `CS0144`, у входа риск равен 12, все тесты зелёные.

**Скриншот.**

![Ошибка CS0144 при создании абстрактного класса](assets/screenshots/2-p4/step-04-cs0144.png)

*Рисунок 1. Сборка после попытки создать `AuditEvent`: компилятор выдаёт `CS0144`.*

**Если пошло не так.** Если тесты первого класса не компилируются, в них остался `new AuditEvent(...)`: абстрактный тип нельзя создавать. Если `LoginEvent` не компилируется, `RiskScore` объявлен без `override`. Если ошибка `CS0144` не появляется, класс не помечен `abstract`.

### Шаг 5. Соберите полиморфный список

**Зачем.** Отчёт должен обрабатывать разные виды событий одинаково. Список `List<AuditEvent>` хранит ссылки базового типа, а вызовы `Describe` и `RiskScore` попадают в реализацию фактического объекта, без `if` по типам.

**Выполните.** Создайте `src/Practice04/FileAccessEvent.cs`:

```csharp
namespace Practice04;

public class FileAccessEvent : AuditEvent
{
    public FileAccessEvent(string source, int severity, string path)
        : base(source, severity)
    {
        Path = path;
    }

    public string Path { get; }

    public override string Describe()
        => $"{base.Describe()}, файл {Path}";

    public override int RiskScore() => Severity + 3;
}
```

Замените `src/Practice04/Program.cs`:

```csharp
using Practice04;

List<AuditEvent> events =
[
    new LoginEvent("server-01", 4, "ivanov"),
    new FileAccessEvent("files-02", 7, "/etc/passwd"),
];

foreach (AuditEvent item in events)
{
    Console.WriteLine($"{item.RiskScore()}: {item.Describe()}");
}
```

Добавьте в тот же файл тестов класс для доступа к файлам:

```csharp
public class FileAccessEventTests
{
    [Fact]
    public void RiskScore_DobavlyaetTri()
    {
        FileAccessEvent item = new("files-02", 7, "/etc/passwd");

        Assert.Equal(10, item.RiskScore());
    }

    [Fact]
    public void Describe_CherezBazovuyuSsylkuVybiraetSvoiMetod()
    {
        AuditEvent item = new FileAccessEvent("files-02", 7, "/etc/passwd");

        Assert.Contains("файл /etc/passwd", item.Describe());
        Assert.IsType<FileAccessEvent>(item);
    }
}
```

**Ожидаемый вывод.** Программа печатает две строки:

```text
8: server-01: важность 4, вход ivanov
10: files-02: важность 7, файл /etc/passwd
```

`dotnet test Practice04.slnx` показывает восемь зелёных тестов:

```text
Passed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8
```

**Проверка.** В списке лежат объекты разных типов, но цикл работает с `AuditEvent`, и каждая строка получает свой `Describe` и свой `RiskScore`.

**Скриншот.**

![Полиморфный вывод списка событий](assets/screenshots/2-p4/step-05-polimorfizm.png)

*Рисунок 2. Полиморфный список: вызов через ссылку `AuditEvent` попадает в метод фактического типа.*

**Если пошло не так.** Если обе строки одинаковые, в цикле вызывается конкретный тип вместо `AuditEvent` или метод не виртуальный. Если `List<AuditEvent>` не принимает `FileAccessEvent`, проверьте наследование. Если риск файла равен 7, `RiskScore` вернул важность без `+ 3`.

### Шаг 6. Откройте `protected`-член и закрепите `sealed override`

**Зачем.** Наследникам нужен уровень важности, но внешнему коду это вычисление недоступно: его закрывает `protected`. Критический вход расширяет обычный вход, но его описание и риск уже окончательны, поэтому переопределения помечены `sealed`: дальнейшее наследование не должно менять их молча.

**Выполните.** В `src/Practice04/AuditEvent.cs` добавьте после свойства `Severity`:

```csharp
    protected string Level => Severity >= 8 ? "высокая" : "обычная";
```

В `LoginEvent.Describe` и `FileAccessEvent.Describe` добавьте уровень в конец строки:

```csharp
    public override string Describe()
        => $"{base.Describe()}, вход {User} ({Level})";
```

```csharp
    public override string Describe()
        => $"{base.Describe()}, файл {Path} ({Level})";
```

Создайте `src/Practice04/CriticalLoginEvent.cs`:

```csharp
namespace Practice04;

public class CriticalLoginEvent : LoginEvent
{
    public CriticalLoginEvent(string source, int severity, string user)
        : base(source, severity, user)
    {
    }

    public sealed override string Describe()
        => $"[КРИТИЧНО] {base.Describe()}";

    public sealed override int RiskScore() => base.RiskScore() + 10;
}
```

Замените `src/Practice04/Program.cs`:

```csharp
using Practice04;

List<AuditEvent> events =
[
    new LoginEvent("server-01", 4, "ivanov"),
    new FileAccessEvent("files-02", 7, "/etc/passwd"),
    new CriticalLoginEvent("server-01", 9, "admin"),
];

foreach (AuditEvent item in events)
{
    Console.WriteLine($"{item.RiskScore()}: {item.Describe()}");
}
```

Добавьте в класс `FileAccessEventTests`:

```csharp
    [Fact]
    public void Describe_DostupaetsyaKProtectedUrovnyu()
    {
        FileAccessEvent item = new("files-02", 9, "/etc/shadow");

        Assert.Contains("(высокая)", item.Describe());
    }
```

и добавьте новый класс:

```csharp
public class CriticalLoginEventTests
{
    [Fact]
    public void Describe_NachinaetSMarkeraIKonchaetUrovnem()
    {
        CriticalLoginEvent item = new("server-01", 9, "admin");

        string text = item.Describe();

        Assert.StartsWith("[КРИТИЧНО]", text);
        Assert.Contains("admin", text);
        Assert.EndsWith("(высокая)", text);
    }

    [Fact]
    public void RiskScore_DobavlyaetDesyat()
    {
        CriticalLoginEvent item = new("server-01", 9, "admin");

        Assert.Equal(28, item.RiskScore());
    }
}
```

Проверьте, что `Level` закрыт снаружи. Добавьте в конец `Program.cs` строку:

```csharp
_ = events[0].Level;
```

Сборка останавливается (сообщение перенесено по ширине):

```text
error CS0122: 'AuditEvent.Level' is inaccessible due to its
protection level
```

Удалите строку. Теперь проверьте запрет на переопределение. Добавьте в конец `CriticalLoginEvent.cs`:

```csharp
public class SuperCritical : CriticalLoginEvent
{
    public SuperCritical() : base("s", 9, "admin") { }

    public override string Describe() => "";
}
```

Сборка сообщает (перенесено по ширине):

```text
error CS0239: 'SuperCritical.Describe()': cannot override inherited
member 'CriticalLoginEvent.Describe()' because it is sealed
```

Удалите класс `SuperCritical`.

**Ожидаемый вывод.** Программа печатает три строки:

```text
8: server-01: важность 4, вход ivanov (обычная)
10: files-02: важность 7, файл /etc/passwd (обычная)
28: [КРИТИЧНО] server-01: важность 9, вход admin (высокая)
```

`dotnet test Practice04.slnx` показывает одиннадцать зелёных тестов:

```text
Passed!  - Failed:     0, Passed:    11, Skipped:     0, Total:    11
```

**Проверка.** `events[0].Level` не компилируется с `CS0122`, повторное переопределение даёт `CS0239`, критический вход получает 28 баллов риска.

**Скриншот.** Не снимается: обе ошибки компилятора разобраны в тексте.

**Если пошло не так.** Если `Level` доступен из `Program`, модификатор остался `public` или `internal`. Если `CS0239` не появляется, в `CriticalLoginEvent` нет `sealed`. Если `(высокая)` не печатается, `Level` вычисляется по другому порогу или не добавлен в строку.

### Шаг 7. Переопределите `ToString` и проверьте, какой метод вызывается

**Зачем.** `Console.WriteLine(item)` вызывает `ToString`, унаследованный от `object`. Если базовый класс переопределит `ToString` и внутри вызовет виртуальный `Describe`, печать начнёт работать для всех наследников сразу, а сработает самая производная реализация.

**Выполните.** В `src/Practice04/AuditEvent.cs` добавьте после `RiskScore`:

```csharp
    public override string ToString() => Describe();
```

Замените `src/Practice04/Program.cs`:

```csharp
using Practice04;

AuditEvent item = new CriticalLoginEvent("server-01", 9, "admin");

Console.WriteLine($"Describe: {item.Describe()}");
Console.WriteLine($"ToString: {item}");
Console.WriteLine($"object: {((object)item).ToString()}");
```

Добавьте в `AuditEventTests.cs` класс для проверки печати:

```csharp
public class ToStringTests
{
    [Fact]
    public void ToString_SovpadaetSDescribe()
    {
        AuditEvent item = new LoginEvent("server-01", 4, "ivanov");

        Assert.Equal(item.Describe(), item.ToString());
    }

    [Fact]
    public void ToString_CherezObjectVyzyvaetSamyiProizvodnyiMetod()
    {
        AuditEvent item = new CriticalLoginEvent("server-01", 9, "admin");

        Assert.StartsWith("[КРИТИЧНО]", ((object)item).ToString());
    }
}
```

**Ожидаемый вывод.** Все три строки совпадают:

```text
Describe: [КРИТИЧНО] server-01: важность 9, вход admin (высокая)
ToString: [КРИТИЧНО] server-01: важность 9, вход admin (высокая)
object: [КРИТИЧНО] server-01: важность 9, вход admin (высокая)
```

`dotnet test Practice04.slnx` показывает тринадцать зелёных тестов:

```text
Passed!  - Failed:     0, Passed:    13, Skipped:     0, Total:    13
```

**Проверка.** `ToString` объявлен один раз в базовом классе, но возвращает результат `CriticalLoginEvent.Describe`, потому что вызов виртуальный.

**Скриншот.** Не снимается: совпадение трёх строк и есть проверка.

**Если пошло не так.** Если `Console.WriteLine(item)` печатает `Practice04.CriticalLoginEvent`, `ToString` не переопределён: нужен `override`. Если маркера `[КРИТИЧНО]` нет, `ToString` вызывает не `Describe`, а что-то другое. Если `((object)item).ToString()` даёт короткую строку, в базовом классе вызван не виртуальный метод.

### Шаг 8. Соберите итоговый отчёт и прогоните все тесты

**Зачем.** Отчёт объединяет всё: печать через `ToString`, сортировку по риску и повторный вывод через `Describe`. Сортировка работает с `List<AuditEvent>` и сравнивает `RiskScore`, поэтому порядок не зависит от типов элементов.

**Выполните.** Замените `src/Practice04/Program.cs`:

```csharp
using Practice04;

List<AuditEvent> events =
[
    new LoginEvent("server-01", 4, "ivanov"),
    new FileAccessEvent("files-02", 7, "/etc/passwd"),
    new CriticalLoginEvent("server-01", 9, "admin"),
];

foreach (AuditEvent item in events)
{
    Console.WriteLine($"{item.RiskScore(),3} | {item}");
}

Console.WriteLine();

events.Sort((left, right) =>
    left.RiskScore().CompareTo(right.RiskScore()));

foreach (AuditEvent item in events)
{
    Console.WriteLine($"{item.RiskScore(),3} | {item.Describe()}");
}
```

Добавьте в конец `AuditEventTests.cs` класс для отчёта:

```csharp
public class ReportTests
{
    [Fact]
    public void Sort_UporyadochivaetPoRiskScore()
    {
        List<AuditEvent> events =
        [
            new CriticalLoginEvent("server-01", 9, "admin"),
            new FileAccessEvent("files-02", 7, "/etc/passwd"),
            new LoginEvent("server-01", 4, "ivanov"),
        ];

        events.Sort((left, right) =>
            left.RiskScore().CompareTo(right.RiskScore()));

        int[] risks = events.Select(item => item.RiskScore()).ToArray();

        Assert.Equal(new[] { 8, 10, 28 }, risks);
    }
}
```

**Ожидаемый вывод.** `dotnet run --project src/Practice04` печатает:

```text
  8 | server-01: важность 4, вход ivanov (обычная)
 10 | files-02: важность 7, файл /etc/passwd (обычная)
 28 | [КРИТИЧНО] server-01: важность 9, вход admin (высокая)

  8 | server-01: важность 4, вход ivanov (обычная)
 10 | files-02: важность 7, файл /etc/passwd (обычная)
 28 | [КРИТИЧНО] server-01: важность 9, вход admin (высокая)
```

`dotnet test Practice04.slnx` показывает четырнадцать зелёных тестов:

```text
Passed!  - Failed:     0, Passed:    14, Skipped:     0, Total:    14
```

**Проверка.** Оба отчёта совпадают, риски идут по возрастанию, все 14 тестов зелёные.

**Скриншот.**

![Итоговый прогон четырнадцати тестов](assets/screenshots/2-p4/step-08-testy.png)

*Рисунок 3. `dotnet test Practice04.slnx`: четырнадцать тестов зелёные.*

**Если пошло не так.** Если первый отчёт печатает имя типа, `ToString` не переопределён. Если сортировка не меняет порядок, компаратор сравнивает не `RiskScore`. Если тест сортировки падает на длине массива, в список добавлено другое число событий.

## Варианты заданий

Общий контракт для всех бригад: классы `AuditEvent`, `LoginEvent`, `FileAccessEvent`, `CriticalLoginEvent` и их сигнатуры не меняются, все 14 тестов остаются зелёными. Бригада получает три значения важности и свой контекст.

Создайте в `Program.cs` три события с важностями из таблицы: `LoginEvent` с первой, `FileAccessEvent` со второй, `CriticalLoginEvent` с третьей. Риск считается так: у входа `2 × важность`, у доступа к файлу `важность + 3`, у критического входа `2 × важность + 10`. Приёмочный критерий записан тремя рисками по возрастанию и их суммой: вставьте свои значения, запустите `dotnet run` и сверьте числа.

| № | Данные: важность входа / файла / критического входа | Приёмочный критерий: риски, сумма | Контекст |
|---|---|---|---|
| 1 | 4 / 7 / 9 | 8, 10, 28; сумма 46 | Сервер базы данных |
| 2 | 6 / 5 / 8 | 8, 12, 26; сумма 46 | Журнал приложений |
| 3 | 3 / 9 / 7 | 6, 12, 24; сумма 42 | Долгое хранение |
| 4 | 5 / 4 / 9 | 7, 10, 28; сумма 45 | Веб-узел |
| 5 | 2 / 8 / 6 | 4, 11, 22; сумма 37 | Сетевой роутер |
| 6 | 7 / 6 / 8 | 9, 14, 26; сумма 49 | Почтовый сервер |
| 7 | 4 / 10 / 7 | 8, 13, 24; сумма 45 | Файловый сервер |
| 8 | 6 / 3 / 9 | 6, 12, 28; сумма 46 | Критичная база |
| 9 | 5 / 8 / 6 | 10, 11, 22; сумма 43 | Сервер логов |
| 10 | 3 / 6 / 8 | 6, 9, 26; сумма 41 | Витрина образов |
| 11 | 7 / 9 / 5 | 12, 14, 20; сумма 46 | Гипервизор |
| 12 | 2 / 7 / 9 | 4, 10, 28; сумма 42 | Домашний NAS |
| 13 | 5 / 5 / 7 | 8, 10, 24; сумма 42 | Бухгалтерия |
| 14 | 6 / 8 / 6 | 11, 12, 22; сумма 45 | Рабочая станция |
| 15 | 8 / 10 / 9 | 13, 16, 28; сумма 57 | Хранилище дата-центра |

## Критерии оценки

| Критерий | Баллы |
|---|---|
| Сборка решения без ошибок и предупреждений | 10 |
| Все 14 тестов зелёные | 20 |
| Базовый класс `AuditEvent` с конструктором и виртуальным `Describe` | 10 |
| `LoginEvent` вызывает `base(...)` и переопределяет `Describe` с `base.Describe()` | 10 |
| `AuditEvent` абстрактный, `RiskScore` абстрактный и реализован наследниками | 10 |
| Полиморфный список `List<AuditEvent>` выводит разные реализации через базовую ссылку | 10 |
| `protected`-член закрыт снаружи, `sealed override` запрещает дальнейшее переопределение | 10 |
| `ToString` вызывает `Describe`, проверено, какой метод срабатывает | 10 |
| Вариант бригады выполнен и проверен по критерию | 5 |
| Контрольные вопросы отвечены, отчёт сдан | 5 |

## Контрольные вопросы

1. Что делает `: base(source, severity)` и почему производный класс без него не компилируется?
2. Чем виртуальный метод отличается от обычного и что среда выполнения решает при вызове?
3. Зачем в переопределении вызывать `base.Describe()`?
4. Почему нельзя создать объект абстрактного класса и что обязывает сделать абстрактный метод?
5. Что даёт `protected` и чем он отличается от `private` и `public`?
6. Зачем нужен `sealed override` и какую ошибку получит наследник, который попробует переопределить метод ещё раз?
7. Почему `Console.WriteLine(item)` печатает результат самого производного `Describe`, хотя `ToString` объявлен в базовом классе?

**Ответы.**

1. Вызов передаёт аргументы конструктору базового класса, и тот инициализирует свои поля до начала работы наследника. Без вызова компилятор ищет конструктор базового класса без параметров; если его нет, выдаёт `CS7036`.
2. Обычный метод выбирается по типу ссылки, виртуальный — по фактическому типу объекта. При вызове среда выполняет поиск реализации в таблице виртуальных методов.
3. `base.Describe()` выполняет версию предка и возвращает готовую базовую часть строки. Наследник дописывает свои данные, не копируя формат.
4. Абстрактный класс описывает неполный тип, и компилятор запрещает `new` через `CS0144`. Абстрактный метод обязывает каждый конкретный наследник дать реализацию, иначе наследник тоже должен быть абстрактным.
5. `protected` открывает член самому классу, его наследникам и коду внутри них. `private` закрывает от наследников, `public` открывает всем.
6. `sealed override` завершает цепочку переопределений, чтобы поведение нельзя было изменить неосознанно. Попытка переопределить метод ещё раз даёт `CS0239`.
7. `ToString` переопределён в `AuditEvent` и вызывает `Describe`. `Describe` виртуальный, поэтому вызов из `ToString` попадает в самую производную реализацию, даже если `ToString` один на всю иерархию.

## Требования к репозиторию

- Решение лежит в папке `practice-04` и содержит `Practice04.slnx`, проект приложения и проект тестов.
- Коммитятся только исходники (`*.cs`, `*.csproj`, `*.slnx`). Папки `bin/` и `obj/` не коммитятся.
- `dotnet test Practice04.slnx` проходит без ошибок.
- В коде нет закомментированных блоков и заглушек.

## Материалы

- Лекция «Объектно-ориентированное программирование»: `course/chapter-02/lecture-03.md`.
- Эталонное решение: `solutions/practice-04/`.
- Наследование в C#: https://learn.microsoft.com/ru-ru/dotnet/csharp/fundamentals/object-oriented/inheritance
- Виртуальные методы и переопределение: https://learn.microsoft.com/ru-ru/dotnet/csharp/language-reference/keywords/override
- Абстрактные классы и члены: https://learn.microsoft.com/ru-ru/dotnet/csharp/language-reference/keywords/abstract
