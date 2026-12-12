---
id: "2-p5"
kind: practice
number: 9
title: "Создание интерфейсов и абстрактных классов"
hours: 2
prerequisites: []
outcomes: ["ПК 1.3", "ОК 09"]
sources: []
file: "course/chapter-02/practice-05.md"
planned: false
---

# Практическая работа 9. Создание интерфейсов и абстрактных классов

**Тема:** интерфейсы, реализация нескольких контрактов, явная реализация,
абстрактные классы и абстрактные члены, полиморфизм через интерфейсную
ссылку, наследование интерфейсов, методы по умолчанию.

**Аудитория:** студенты группы ИБ-243, специальность 09.02.07
«Информационные системы и программирование».

**Время:** 2 часа.

**Пререквизиты:** лекция «Объектно-ориентированное программирование»
(`course/chapter-02/lecture-03.md`), практические работы 7 и 8.

## Цель работы

Собрать консольное приложение и проект тестов, в которых модуль проверки
безопасности узла описан двумя способами: интерфейсом как контрактом
поведения и абстрактным классом как неполным базовым типом. Работа формирует
ПК 1.3 «Выполнять отладку программных модулей с использованием
специализированных программных средств» и ОК 09 «Пользоваться
профессиональной документацией на государственном и иностранном языках»:
вы читаете сообщения компилятора и документацию по интерфейсам, находите
причину ошибки и проверяете поведение тестами.

В результате вы:

- объявите интерфейс и реализуете его классом;
- реализуете одним классом два интерфейса;
- сделаете явную реализацию и увидите, какой член вызывается;
- объявите абстрактный класс с абстрактным членом;
- сравните интерфейс и абстрактный класс на уровне типов;
- соберёте полиморфный список ссылок интерфейсного типа;
- унаследуете интерфейс и переопределите метод по умолчанию;
- соберёте итоговый отчёт и прогоните все тесты.

## Что должно получиться

Решение `Practice05.slnx` из двух проектов: консольного `src/Practice05` и
тестового `tests/Practice05.Tests`.

```text
practice-05/
├── Practice05.slnx
├── src/Practice05/
│   ├── Practice05.csproj
│   ├── ISecurityCheck.cs
│   ├── IReportable.cs
│   ├── IDeepScan.cs
│   ├── PortScanCheck.cs
│   ├── PasswordPolicyCheck.cs
│   ├── SecurityControl.cs
│   ├── FilePermissionCheck.cs
│   └── Program.cs
└── tests/Practice05.Tests/
    ├── Practice05.Tests.csproj
    └── SecurityCheckTests.cs
```

К концу работы `dotnet test` показывает 23 зелёных теста, а `dotnet run`
печатает результаты трёх проверок и два отчёта по ним.

## Теоретическая часть

Интерфейс описывает контракт: набор сигнатур без состояния и реализации.
Класс, который его реализует, обязуется предоставить все члены. Переменная
интерфейсного типа может ссылаться на любой объект, который этот контракт
выполняет. Один класс может реализовать несколько интерфейсов, поэтому
интерфейс удобен там, где общее поведение не связано с общим состоянием.

Абстрактный класс описывает неполный базовый тип: его нельзя создать
напрямую, но можно наследовать. Абстрактный член объявляет сигнатуру без
тела, и каждый конкретный наследник обязан дать реализацию. В отличие от
интерфейса, абстрактный класс может хранить поля, иметь конструктор и
предлагать готовые методы, которые пользуются абстрактными частями.

Если два интерфейса объявляют член с одинаковой сигнатурой, класс реализует
их явно: `string IReportable.Describe()`. Такой член доступен только через
ссылку соответствующего интерфейса, а не через ссылку класса. Наследование
интерфейсов (`IDeepScan : ISecurityCheck`) расширяет контракт, а метод по
умолчанию в интерфейсе даёт готовую реализацию, которую класс может
переопределить. Подробнее эти темы разобраны в разделах 4–6 лекции
`course/chapter-02/lecture-03.md`.

## Пошаговая реализация

### Шаг 1. Создайте решение и объявите интерфейс `ISecurityCheck`

**Зачем.** Нужен каркас из консольного проекта и проекта тестов, а затем
первый контракт: проверка безопасности умеет назвать себя, знает объект
проверки, выполняет правило и описывает его. Пока это только интерфейс, но
его уже можно реализовать классом и проверить тестом.

**Выполните.**

```bash
mkdir practice-05
cd practice-05
dotnet new sln -n Practice05
dotnet new console -n Practice05 -o src/Practice05
dotnet new xunit -n Practice05.Tests -o tests/Practice05.Tests
dotnet sln Practice05.slnx add src/Practice05/Practice05.csproj
dotnet sln Practice05.slnx add tests/Practice05.Tests/Practice05.Tests.csproj
dotnet add tests/Practice05.Tests/Practice05.Tests.csproj \
    reference src/Practice05/Practice05.csproj
rm tests/Practice05.Tests/UnitTest1.cs
dotnet build Practice05.slnx
```

Шаблоны сообщают о создании решения и проектов. Сборка заканчивается так:

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

Время сборки у вас будет другим.

Создайте `src/Practice05/ISecurityCheck.cs`:

```csharp
namespace Practice05;

public interface ISecurityCheck
{
    string Name { get; }

    string Target { get; }

    bool Run();

    string Describe();
}
```

Создайте `src/Practice05/PortScanCheck.cs`:

```csharp
namespace Practice05;

public class PortScanCheck : ISecurityCheck
{
    private readonly int[] forbiddenPorts;

    public PortScanCheck(string target, params int[] forbiddenPorts)
    {
        Target = target;
        this.forbiddenPorts = forbiddenPorts;
    }

    public string Name => "Сканирование портов";

    public string Target { get; }

    public bool Run()
    {
        string[] parts = Target.Split(
            ',',
            StringSplitOptions.RemoveEmptyEntries
                | StringSplitOptions.TrimEntries);

        foreach (string part in parts)
        {
            if (int.TryParse(part, out int port)
                && forbiddenPorts.Contains(port))
            {
                return false;
            }
        }

        return true;
    }

    public string Describe() => $"{Name}: {Target}";
}
```

Замените `src/Practice05/Program.cs`:

```csharp
using Practice05;

PortScanCheck check = new("22,80,443", 21, 23);
Console.WriteLine($"{check.Describe()} -> {check.Run()}");
```

Создайте `tests/Practice05.Tests/SecurityCheckTests.cs`:

```csharp
namespace Practice05.Tests;

public class PortScanCheckTests
{
    [Fact]
    public void Constructor_ZapominaetImyaITsel()
    {
        PortScanCheck check = new("22,80", 21);

        Assert.Equal("Сканирование портов", check.Name);
        Assert.Equal("22,80", check.Target);
    }

    [Fact]
    public void Run_BezZapreshchennyhPortov_Prohodit()
    {
        PortScanCheck check = new("22,80,443", 21, 23);

        Assert.True(check.Run());
    }

    [Fact]
    public void Run_SZapreshchennymPortom_NeProhodit()
    {
        PortScanCheck check = new("22,23", 21, 23);

        Assert.False(check.Run());
    }
}
```

**Ожидаемый вывод.** `dotnet run --project src/Practice05` выводит:

```text
Сканирование портов: 22,80,443 -> True
```

`dotnet test Practice05.slnx` заканчивается строкой:

```text
Passed!  - Failed:     0, Passed:     3, Skipped:     0, Total:     3
```

**Проверка.** Сборка прошла с кодом 0, программа напечатала имя проверки и
результат, все три теста зелёные.

**Скриншот.** Не снимается: результат шага виден в выводе сборки и тестов.

**Если пошло не так.** Если `dotnet` не найден, установите .NET SDK 10 и
перезапустите терминал. Если шаблон создал `Practice05.sln` вместо
`Practice05.slnx`, подставляйте это имя во все команды. Если тест не видит
`PortScanCheck`, проверьте ссылку на проект приложения и пространство имён
`Practice05` в обоих файлах.

### Шаг 2. Реализуйте одним классом два интерфейса

**Зачем.** У проверки пароля два разных потребителя: модуль проверок ждёт от
неё `ISecurityCheck`, а сборщик отчётов — `IReportable`. Класс может
удовлетворить оба контракта одновременно, и это не требует наследования.

**Выполните.** Создайте `src/Practice05/IReportable.cs`:

```csharp
namespace Practice05;

public interface IReportable
{
    string Describe();
}
```

Создайте `src/Practice05/PasswordPolicyCheck.cs`:

```csharp
namespace Practice05;

public class PasswordPolicyCheck : ISecurityCheck, IReportable
{
    public PasswordPolicyCheck(string target) => Target = target;

    public string Name => "Политика паролей";

    public string Target { get; }

    public bool Run() => Target.Length >= 8 && Target.Any(char.IsDigit);

    public string Describe() => $"{Name}: минимум 8 символов и цифра";
}
```

Замените `src/Practice05/Program.cs`:

```csharp
using Practice05;

PortScanCheck port = new("22,80,443", 21, 23);
Console.WriteLine($"{port.Describe()} -> {port.Run()}");

PasswordPolicyCheck password = new("qwerty123");
Console.WriteLine($"{password.Describe()} -> {password.Run()}");

IReportable report = password;
Console.WriteLine($"это отчёт: {report.Describe().Length > 0}");
```

Допишите в `SecurityCheckTests.cs` тесты политики паролей:

```csharp
public class PasswordPolicyCheckTests
{
    [Fact]
    public void YavlyaetsyaDvumyaKontraktami()
    {
        PasswordPolicyCheck check = new("qwerty123");

        Assert.IsAssignableFrom<ISecurityCheck>(check);
        Assert.IsAssignableFrom<IReportable>(check);
    }

    [Fact]
    public void Run_KorotkiyParol_NeProhodit()
    {
        PasswordPolicyCheck check = new("qwerty");

        Assert.False(check.Run());
    }

    [Fact]
    public void Run_DlinnyySParolem_Prohodit()
    {
        PasswordPolicyCheck check = new("qwerty123");

        Assert.True(check.Run());
    }

    [Fact]
    public void Describe_ChezISecurityCheck_DaetPravilo()
    {
        ISecurityCheck check = new PasswordPolicyCheck("qwerty123");

        Assert.Contains("8 символов", check.Describe());
    }
}
```

**Ожидаемый вывод.** Программа печатает:

```text
Сканирование портов: 22,80,443 -> True
Политика паролей: минимум 8 символов и цифра -> True
это отчёт: True
```

`dotnet test Practice05.slnx` показывает семь зелёных тестов:

```text
Passed!  - Failed:     0, Passed:     7, Skipped:     0, Total:     7
```

**Проверка.** `PasswordPolicyCheck` приводится и к `ISecurityCheck`, и к
`IReportable`, короткий пароль не проходит, длинный с цифрой проходит.

**Скриншот.** Не требуется: два контракта видны в проверках типов и тестах.

**Если пошло не так.** Если компилятор пишет, что класс не реализует член
`IReportable`, проверьте, что `Describe` объявлен `public` и его сигнатура
совпадает. Если `Assert.IsAssignableFrom` не компилируется, проверьте ссылку
на проект приложения в тестовом проекте.

### Шаг 3. Сделайте явную реализацию интерфейса

**Зачем.** Два интерфейса требуют `Describe` с разным смыслом: проверка
описывает своё правило, а отчёт сообщает результат последнего запуска. Явная
реализация позволяет классу иметь обе версии: публичную и доступную только
через `IReportable`.

**Выполните.** Замените `src/Practice05/PasswordPolicyCheck.cs`:

```csharp
namespace Practice05;

public class PasswordPolicyCheck : ISecurityCheck, IReportable
{
    private bool? lastResult;

    public PasswordPolicyCheck(string target) => Target = target;

    public string Name => "Политика паролей";

    public string Target { get; }

    public bool Run()
    {
        lastResult = Target.Length >= 8 && Target.Any(char.IsDigit);
        return lastResult.Value;
    }

    public string Describe() => $"{Name}: минимум 8 символов и цифра";

    string IReportable.Describe() =>
        lastResult is null
            ? $"{Name}: проверка не запускалась"
            : $"{Name}: {(lastResult.Value ? "пройдена" : "нарушение")}";
}
```

Замените `src/Practice05/Program.cs`:

```csharp
using Practice05;

PasswordPolicyCheck password = new("qwerty");
ISecurityCheck check = password;
IReportable report = password;

Console.WriteLine($"через класс: {password.Describe()}");
Console.WriteLine($"через ISecurityCheck: {check.Describe()}");
Console.WriteLine($"до запуска: {report.Describe()}");
password.Run();
Console.WriteLine($"после запуска: {report.Describe()}");
```

Допишите тесты явной реализации:

```csharp
public class ExplicitInterfaceTests
{
    [Fact]
    public void Opisanie_CherezRaznyeInterfeysy_Raznoe()
    {
        PasswordPolicyCheck check = new("qwerty123");
        check.Run();

        string fromClass = check.Describe();
        string fromReport = ((IReportable)check).Describe();

        Assert.NotEqual(fromClass, fromReport);
        Assert.Contains("пройдена", fromReport);
    }

    [Fact]
    public void Otchet_DoZapuska_GovoritChtoProverkiNeBylo()
    {
        PasswordPolicyCheck check = new("qwerty123");

        string report = ((IReportable)check).Describe();

        Assert.Contains("не запускалась", report);
    }
}
```

**Ожидаемый вывод.** Программа печатает четыре строки:

```text
через класс: Политика паролей: минимум 8 символов и цифра
через ISecurityCheck: Политика паролей: минимум 8 символов и цифра
до запуска: Политика паролей: проверка не запускалась
после запуска: Политика паролей: нарушение
```

`dotnet test Practice05.slnx` показывает девять зелёных тестов:

```text
Passed!  - Failed:     0, Passed:     9, Skipped:     0, Total:     9
```

**Проверка.** `password.Describe()` и `check.Describe()` дают описание
правила, `report.Describe()` до запуска сообщает, что проверки не было, а
после запуска короткого пароля пишет «нарушение».

**Скриншот.**

![Явная реализация интерфейса](assets/screenshots/2-p5/step-03-yavnaya-realizaciya.png)

*Рисунок 1. `dotnet run`: публичный `Describe` и явный `IReportable.Describe`
дают разные строки.*

**Если пошло не так.** Если `report.Describe()` не компилируется, проверьте,
что переменная объявлена как `IReportable`, а не как `PasswordPolicyCheck`.
Если обе строки совпадают, явная реализация записана без имени интерфейса:
`string Describe()` вместо `string IReportable.Describe()`. Если отчёт до
запуска пуст, поле `lastResult` имеет тип `bool` вместо `bool?` и по
умолчанию равно `false`.

### Шаг 4. Объявите абстрактный класс с абстрактным членом

**Зачем.** У семейства проверок есть общее состояние (имя и объект) и общий
сценарий (`Verdict`), но вес и само правило каждый вид определяет сам.
Абстрактный класс хранит общую часть, а абстрактные члены обязывают наследника
дописать недостающее.

**Выполните.** Создайте `src/Practice05/SecurityControl.cs`:

```csharp
namespace Practice05;

public abstract class SecurityControl : ISecurityCheck
{
    protected SecurityControl(string name, string target)
    {
        Name = name;
        Target = target;
    }

    public string Name { get; }

    public string Target { get; }

    public abstract int Weight { get; }

    public abstract bool Run();

    public string Describe() => $"{Name}: вес {Weight}";

    public string Verdict() => Run() ? "OK" : "ALERT";
}
```

Создайте `src/Practice05/FilePermissionCheck.cs`:

```csharp
namespace Practice05;

public class FilePermissionCheck : SecurityControl, IReportable
{
    public FilePermissionCheck(string target)
        : base("Права на файлы", target)
    {
    }

    public override int Weight => 3;

    public override bool Run()
    {
        if (Target.Length != 9)
        {
            throw new ArgumentException(
                "нужны 9 символов прав", nameof(Target));
        }

        return Target[7] != 'w';
    }

    string IReportable.Describe() =>
        $"{Name}: {(Run() ? "безопасно" : "опасно")}";
}
```

Замените `src/Practice05/Program.cs`:

```csharp
using Practice05;

FilePermissionCheck permissions = new("rwxr-xrwx");
Console.WriteLine($"{permissions.Describe()} -> {permissions.Verdict()}");

_ = new SecurityControl("Пустой", "x");
```

Сборка останавливается (строки перенесены по ширине):

```text
error CS0144: Cannot create an instance of the abstract type or
interface 'SecurityControl'
```

Удалите последнюю строку. Добавьте тесты прав на файлы:

```csharp
public class FilePermissionCheckTests
{
    [Fact]
    public void YavlyaetsyaSecurityControl()
    {
        FilePermissionCheck check = new("rwxr-xr-x");

        Assert.IsType<FilePermissionCheck>(check);
        Assert.IsAssignableFrom<SecurityControl>(check);
    }

    [Fact]
    public void Weight_RavenTreM()
    {
        FilePermissionCheck check = new("rwxr-xr-x");

        Assert.Equal(3, check.Weight);
    }

    [Fact]
    public void Run_BezZapisiDlyaOstalnyh_Prohodit()
    {
        FilePermissionCheck check = new("rwxr-xr-x");

        Assert.True(check.Run());
    }

    [Fact]
    public void Run_SZapisyuDlyaOstalnyh_NeProhodit()
    {
        FilePermissionCheck check = new("rwxr-xrwx");

        Assert.False(check.Run());
    }

    [Fact]
    public void Verdict_VyzyvaetRun()
    {
        FilePermissionCheck good = new("rwxr-xr-x");
        FilePermissionCheck bad = new("rwxr-xrwx");

        Assert.Equal("OK", good.Verdict());
        Assert.Equal("ALERT", bad.Verdict());
    }
}
```

**Ожидаемый вывод.** После удаления строки с `new SecurityControl` программа
печатает:

```text
Права на файлы: вес 3 -> ALERT
```

`dotnet test Practice05.slnx` показывает четырнадцать зелёных тестов:

```text
Passed!  - Failed:     0, Passed:    14, Skipped:     0, Total:    14
```

**Проверка.** `new SecurityControl(...)` не компилируется с `CS0144`,
`Verdict` вызывает абстрактный `Run`, права без записи для остальных
проходят, с записью — нет.

**Скриншот.** Не снимается: ошибка компилятора и вывод разобраны в тексте.

**Если пошло не так.** Если `FilePermissionCheck` не компилируется, проверьте
`override` у `Weight` и `Run` и вызов `: base(...)`. Если тест на права с
записью для остальных падает, индексы строки прав считаются с нуля:
`Target[7]` — это восьмой символ, запись в триплете «остальные». Если
`Verdict` всегда возвращает `OK`, он вызывает не `Run`, а возвращает
константу.

### Шаг 5. Сравните интерфейс и абстрактный класс

**Зачем.** Оба типа описывают неполный контракт, но по-разному: интерфейс не
имеет состояния и не ограничивает число контрактов, а класс наследуется
только один. Это проще увидеть на ошибках компилятора и проверках типов, чем
запомнить формулировку.

**Выполните.** Замените `src/Practice05/Program.cs`:

```csharp
using Practice05;

FilePermissionCheck permissions = new("rwxr-xrwx");

Console.WriteLine($"ISecurityCheck: {permissions is ISecurityCheck}");
Console.WriteLine($"IReportable: {permissions is IReportable}");
Console.WriteLine($"SecurityControl: {permissions is SecurityControl}");
Console.WriteLine($"базовый тип: {permissions.GetType().BaseType?.Name}");
```

Проверьте, что интерфейс нельзя создать. Добавьте в конец `Program.cs`:

```csharp
_ = new ISecurityCheck();
```

Компилятор отвечает (строки перенесены по ширине):

```text
error CS0144: Cannot create an instance of the abstract type or
interface 'ISecurityCheck'
```

Удалите строку. Теперь проверьте запрет на два базовых класса: добавьте в
конец `Program.cs`:

```csharp
class Mixed : SecurityControl, PasswordPolicyCheck
{
}
```

Сборка останавливается на двух базовых классах (строки перенесены по
ширине):

```text
error CS1721: Class 'Mixed' cannot have multiple base classes:
'SecurityControl' and 'PasswordPolicyCheck'
```

Компилятор также напоминает про нереализованный абстрактный член `CS0534`.
Удалите класс `Mixed`. Допишите проверки формы типов:

```csharp
public class TypeShapeTests
{
    [Fact]
    public void InterfeysIAbstractnyyKlass_RaznyeFormyTipa()
    {
        Assert.True(typeof(ISecurityCheck).IsInterface);
        Assert.True(typeof(SecurityControl).IsAbstract);
        Assert.False(typeof(SecurityControl).IsInterface);
        Assert.False(typeof(ISecurityCheck).IsClass);
    }

    [Fact]
    public void NasleduetOdnomuKlassuINeskolkimInterfeysam()
    {
        Type type = typeof(FilePermissionCheck);

        Assert.Equal(typeof(SecurityControl), type.BaseType);
        Assert.Contains(typeof(ISecurityCheck), type.GetInterfaces());
        Assert.Contains(typeof(IReportable), type.GetInterfaces());
    }
}
```

**Ожидаемый вывод.** Программа печатает:

```text
ISecurityCheck: True
IReportable: True
SecurityControl: True
базовый тип: SecurityControl
```

`dotnet test Practice05.slnx` показывает шестнадцать зелёных тестов:

```text
Passed!  - Failed:     0, Passed:    16, Skipped:     0, Total:    16
```

**Проверка.** `new ISecurityCheck()` даёт `CS0144`, два базовых класса дают
`CS1721`, а `FilePermissionCheck` одновременно является `SecurityControl`,
`ISecurityCheck` и `IReportable`.

**Скриншот.** Не снимается: обе ошибки компилятора приведены в тексте.

**Если пошло не так.** Если `CS0144` не появляется, `ISecurityCheck` объявлен
классом, а не интерфейсом. Если `CS1721` не появляется, один из типов после
двоеточия на самом деле интерфейс. Если `GetInterfaces()` не содержит
`ISecurityCheck`, проверьте, что `SecurityControl` объявлен как
`: ISecurityCheck`.

### Шаг 6. Соберите полиморфный список ссылок интерфейсного типа

**Зачем.** Модуль проверок не должен знать конкретные классы: ему достаточно
контракта. Список `List<ISecurityCheck>` хранит разные объекты, а вызовы
`Describe` и `Run` попадают в реализацию фактического типа без `if` по
типам.

**Выполните.** Замените `src/Practice05/Program.cs`:

```csharp
using Practice05;

List<ISecurityCheck> checks =
[
    new PortScanCheck("22,80,443", 21, 23),
    new PasswordPolicyCheck("qwerty"),
    new FilePermissionCheck("rwxr-xrwx"),
];

foreach (ISecurityCheck check in checks)
{
    Console.WriteLine($"{check.Describe()} -> {check.Run()}");
}
```

Добавьте тесты полиморфизма:

```csharp
public class PolymorphismTests
{
    [Fact]
    public void SpisokISecurityCheck_VyzyvaetRunKazhdogo()
    {
        List<ISecurityCheck> checks =
        [
            new PortScanCheck("22,80,443", 21, 23),
            new PasswordPolicyCheck("qwerty"),
            new FilePermissionCheck("rwxr-xrwx"),
        ];

        bool[] results = checks.Select(check => check.Run()).ToArray();

        Assert.Equal(new[] { true, false, false }, results);
    }

    [Fact]
    public void SpisokISecurityCheck_OpisaniyaRaznyhTipov()
    {
        List<ISecurityCheck> checks =
        [
            new PortScanCheck("22", 21),
            new PasswordPolicyCheck("qwerty123"),
            new FilePermissionCheck("rwxr-xr-x"),
        ];

        string[] texts = checks.Select(check => check.Describe()).ToArray();

        Assert.Equal(3, texts.Distinct().Count());
    }
}
```

**Ожидаемый вывод.** Программа печатает три строки:

```text
Сканирование портов: 22,80,443 -> True
Политика паролей: минимум 8 символов и цифра -> False
Права на файлы: вес 3 -> False
```

`dotnet test Practice05.slnx` показывает восемнадцать зелёных тестов:

```text
Passed!  - Failed:     0, Passed:    18, Skipped:     0, Total:    18
```

**Проверка.** В списке лежат объекты трёх разных классов, но цикл работает с
`ISecurityCheck`, и каждая строка получает свою реализацию.

**Скриншот.** Не требуется: полиморфизм виден по трём разным строкам вывода.

**Если пошло не так.** Если список не принимает один из классов, проверьте,
что этот класс действительно реализует `ISecurityCheck` или наследует
класс, который его реализует. Если обе строки одинаковые, в цикле
используется конкретный тип или метод вызван у одного объекта. Если тест
`Distinct` падает, два описания случайно совпали: сверьте формат `Describe`
у классов.

### Шаг 7. Унаследуйте интерфейс и проверьте метод по умолчанию

**Зачем.** Глубокой проверке нужен признак глубины, но обычной проверке он
не нужен. Наследование интерфейсов позволяет описать дополнительный контракт
`IDeepScan : ISecurityCheck`, а метод по умолчанию даёт готовый `Summary`
тем классам, которым он подходит. Класс может и переопределить его через
явную реализацию.

**Выполните.** Создайте `src/Practice05/IDeepScan.cs`:

```csharp
namespace Practice05;

public interface IDeepScan : ISecurityCheck
{
    int Depth { get; }

    string Summary() => $"{Name}: глубина {Depth}";
}
```

В `src/Practice05/PortScanCheck.cs` измените объявление класса:

```csharp
public class PortScanCheck : ISecurityCheck, IDeepScan
```

и добавьте после `Target`:

```csharp
    public int Depth => 2;
```

В `src/Practice05/PasswordPolicyCheck.cs` измените объявление класса:

```csharp
public class PasswordPolicyCheck : ISecurityCheck, IReportable, IDeepScan
```

добавьте после `Target`:

```csharp
    public int Depth => 1;
```

и добавьте явную реализацию после `IReportable.Describe`:

```csharp
    string IDeepScan.Summary() => $"{Name}: глубина {Depth}, свой отчёт";
```

Замените `src/Practice05/Program.cs`:

```csharp
using Practice05;

List<ISecurityCheck> checks =
[
    new PortScanCheck("22", 21),
    new PasswordPolicyCheck("qwerty123"),
];

foreach (ISecurityCheck check in checks)
{
    if (check is IDeepScan deep)
    {
        Console.WriteLine(deep.Summary());
    }
}
```

Проверьте, что метод по умолчанию не виден через ссылку класса. Добавьте в
конец `Program.cs`:

```csharp
PortScanCheck port = new("22", 21);
port.Summary();
```

На это сборка отвечает (строки перенесены по ширине):

```text
error CS1061: 'PortScanCheck' does not contain a definition for
'Summary' and no accessible extension method 'Summary' accepting a
first argument of type 'PortScanCheck' could be found (are you missing
a using directive or an assembly reference?)
```

Удалите две добавленные строки. Допишите тесты глубокой проверки:

```csharp
public class DeepScanTests
{
    [Fact]
    public void IDeepScan_YavlyaetsyaISecurityCheck()
    {
        IDeepScan deep = new PortScanCheck("22", 21);

        Assert.IsAssignableFrom<ISecurityCheck>(deep);
    }

    [Fact]
    public void PortScanCheck_Summary_BerezMetodPoUmolchaniyu()
    {
        IDeepScan deep = new PortScanCheck("22", 21);

        Assert.Equal("Сканирование портов: глубина 2", deep.Summary());
    }

    [Fact]
    public void PasswordPolicyCheck_Summary_PerezopredelenYavno()
    {
        IDeepScan deep = new PasswordPolicyCheck("qwerty123");

        Assert.Equal("Политика паролей: глубина 1, свой отчёт",
            deep.Summary());
    }
}
```

**Ожидаемый вывод.** Программа печатает:

```text
Сканирование портов: глубина 2
Политика паролей: глубина 1, свой отчёт
```

`dotnet test Practice05.slnx` показывает двадцать один зелёный тест:

```text
Passed!  - Failed:     0, Passed:    21, Skipped:     0, Total:    21
```

**Проверка.** `IDeepScan` подставляется туда, где ждут `ISecurityCheck`;
`PortScanCheck` получает метод по умолчанию, `PasswordPolicyCheck` — свою
явную версию; `port.Summary()` через ссылку класса не компилируется.

**Скриншот.**

![Метод интерфейса по умолчанию](assets/screenshots/2-p5/step-07-metod-po-umolchaniyu.png)

*Рисунок 2. `deep.Summary()`: у сканирования портов работает метод по
умолчанию, у политики паролей — явная реализация.*

**Если пошло не так.** Если `IDeepScan` не компилируется, проверьте, что он
объявлен как `interface` и наследует `ISecurityCheck`. Если `port.Summary()`
всё-таки компилируется, метод объявлен в самом классе, а не в интерфейсе. Если
`PasswordPolicyCheck.Summary` возвращает строку по умолчанию, явная
реализация записана без префикса `IDeepScan.`.

### Шаг 8. Соберите итоговый отчёт и прогоните все тесты

**Зачем.** Отчёт объединяет всё: список контрактов, проверки через `Run`,
отчёты только для `IReportable` и сводки только для `IDeepScan`. Приведение
через `is` показывает, как один объект участвует в разных контрактах.

**Выполните.** Замените `src/Practice05/Program.cs`:

```csharp
using Practice05;

List<ISecurityCheck> checks =
[
    new PortScanCheck("22,80,443", 21, 23),
    new PasswordPolicyCheck("qwerty123"),
    new FilePermissionCheck("rwxr-xrwx"),
];

foreach (ISecurityCheck check in checks)
{
    Console.WriteLine($"{check.Describe()} -> {check.Run()}");
}

Console.WriteLine();

foreach (ISecurityCheck check in checks)
{
    if (check is IReportable reportable)
    {
        Console.WriteLine(reportable.Describe());
    }

    if (check is IDeepScan deep)
    {
        Console.WriteLine(deep.Summary());
    }
}
```

Допишите итоговые тесты отчёта:

```csharp
public class FinalReportTests
{
    [Fact]
    public void Otchet_SobiraetTolkoIReportable()
    {
        List<ISecurityCheck> checks =
        [
            new PortScanCheck("22", 21),
            new PasswordPolicyCheck("qwerty123"),
            new FilePermissionCheck("rwxr-xr-x"),
        ];

        List<string> reports = checks
            .OfType<IReportable>()
            .Select(reportable => reportable.Describe())
            .ToList();

        Assert.Equal(2, reports.Count);
        Assert.Contains("Права на файлы: безопасно", reports);
    }

    [Fact]
    public void Summary_ChezIDeepScan_RaznyyDlyaPortaIParolya()
    {
        List<ISecurityCheck> checks =
        [
            new PortScanCheck("22", 21),
            new PasswordPolicyCheck("qwerty123"),
        ];

        string[] summaries = checks
            .OfType<IDeepScan>()
            .Select(deep => deep.Summary())
            .ToArray();

        Assert.Equal(
            new[]
            {
                "Сканирование портов: глубина 2",
                "Политика паролей: глубина 1, свой отчёт",
            },
            summaries);
    }
}
```

**Ожидаемый вывод.** `dotnet run --project src/Practice05` печатает:

```text
Сканирование портов: 22,80,443 -> True
Политика паролей: минимум 8 символов и цифра -> True
Права на файлы: вес 3 -> False

Сканирование портов: глубина 2
Политика паролей: пройдена
Политика паролей: глубина 1, свой отчёт
Права на файлы: опасно
```

`dotnet test Practice05.slnx` показывает двадцать три зелёных теста:

```text
Passed!  - Failed:     0, Passed:    23, Skipped:     0, Total:    23
```

**Проверка.** Все 23 теста зелёные, `dotnet run` печатает результаты проверок
и отчёты, а количество отчётов и сводок совпадает с числом объектов, которые
реализуют соответствующие интерфейсы.

**Скриншот.**

![Итоговый прогон тестов](assets/screenshots/2-p5/step-08-testy.png)

*Рисунок 3. `dotnet test Practice05.slnx`: двадцать три теста зелёные.*

**Если пошло не так.** Если первый цикл печатает одинаковые описания,
`Describe` не переопределён в наследниках. Если отчётов больше двух,
`IReportable` реализован ещё одним классом. Если `deep.Summary()` для
политики паролей возвращает строку по умолчанию, явная реализация потерялась
при последней правке файла.

## Варианты заданий

Общий контракт для всех бригад: интерфейсы `ISecurityCheck`, `IReportable`,
`IDeepScan`, классы `PortScanCheck`, `PasswordPolicyCheck`,
`SecurityControl`, `FilePermissionCheck` и их сигнатуры не меняются, все
23 теста остаются зелёными. Бригада получает три значения и свой контекст.

Создайте в `Program.cs` три проверки с данными из таблицы:

```csharp
PortScanCheck port = new("<порты>", 21, 23);
PasswordPolicyCheck password = new("<пароль>");
FilePermissionCheck files = new("<права>");
```

Запустите все три, напечатайте `port.Run()`, `password.Run()`,
`files.Run()`, затем `((IReportable)password).Describe()` и
`((IReportable)files).Describe()`. Приёмочный критерий записан пятью
значениями через точку с запятой: результаты трёх проверок, отчёт пароля и
отчёт прав. Сверьте напечатанное с таблицей. Номер строки совпадает с
номером бригады.

| № | Данные: порты / пароль / права | Приёмочный критерий: порт, пароль, файлы; отчёт пароля; отчёт прав | Контекст |
|---|---|---|---|
| 1 | 22,80,443 / qwerty123 / rwxr-xr-x | True, True, True; пройдена; безопасно | Сервер базы данных |
| 2 | 21,80,443 / qwerty123 / rwxr-xr-x | False, True, True; пройдена; безопасно | Журнал приложений |
| 3 | 22,80,443 / qwerty / rwxr-xr-x | True, False, True; нарушение; безопасно | Долгое хранение |
| 4 | 22,80,443 / qwerty123 / rwxr-xrwx | True, True, False; пройдена; опасно | Веб-узел |
| 5 | 23,443 / Passw0rd / rwxr-xr-x | False, True, True; пройдена; безопасно | Сетевой роутер |
| 6 | 22 / short / rwxr-xrwx | True, False, False; нарушение; опасно | Почтовый сервер |
| 7 | 22,3389 / 12345678 / rw-r--r-- | True, True, True; пройдена; безопасно | Файловый сервер |
| 8 | 22,80 / abcdefgh / rwxrwxrwx | True, False, False; нарушение; опасно | Критичная база |
| 9 | 21 / A1b2c3d4 / r-xr-xr-x | False, True, True; пройдена; безопасно | Сервер логов |
| 10 | 23,22 / qwerty12 / rw-rw-rw- | False, True, False; пройдена; опасно | Витрина образов |
| 11 | 80,443 / 87654321 / rwxr-xr-x | True, True, True; пройдена; безопасно | Гипервизор |
| 12 | 22,23 / Qwerty123 / rwxr-xr-x | False, True, True; пройдена; безопасно | Домашний NAS |
| 13 | 443 / noDigits / rwxr-xr-x | True, False, True; нарушение; безопасно | Бухгалтерия |
| 14 | 22,80,443 / longpassword1 / r--r--r-- | True, True, True; пройдена; безопасно | Рабочая станция |
| 15 | 21,23 / qwerty123 / rwxr-xrwx | False, True, False; пройдена; опасно | Хранилище дата-центра |

## Критерии оценки

| Критерий | Баллы |
|---|---|
| Сборка решения без ошибок и предупреждений | 10 |
| Все 23 теста зелёные | 20 |
| Интерфейс `ISecurityCheck` объявлен и реализован классом `PortScanCheck` | 10 |
| Один класс реализует два интерфейса (`PasswordPolicyCheck`) | 10 |
| Явная реализация `IReportable.Describe` отличается от публичной | 10 |
| Абстрактный класс `SecurityControl` с абстрактным членом и `Verdict` | 10 |
| Различие интерфейса и абстрактного класса объяснено и проверено типами | 5 |
| Полиморфный список `List<ISecurityCheck>` выводит разные реализации | 10 |
| Наследование интерфейсов и метод по умолчанию `IDeepScan.Summary` проверены | 10 |
| Вариант бригады выполнен и проверен по критерию | 5 |

## Контрольные вопросы

1. Чем интерфейс отличается от абстрактного класса?
2. Почему класс может реализовать несколько интерфейсов, но унаследовать
   только один класс?
3. Зачем нужна явная реализация интерфейса и как вызвать такой член?
4. Что обязывает сделать абстрактный член и почему абстрактный класс нельзя
   создать?
5. Почему вызов через ссылку `ISecurityCheck` попадает в метод фактического
   типа?
6. Что такое метод по умолчанию в интерфейсе и почему он не виден через
   ссылку класса?
7. Как наследование интерфейсов помогает строить контракты?

**Ответы.**

1. Интерфейс описывает только контракт: сигнатуры, без полей и
   конструктора. Абстрактный класс может хранить состояние, иметь
   конструктор и готовые методы, но наследуется только один. Интерфейс
   выбирают для поведения, которое разделяют несвязанные классы,
   абстрактный класс — для общей основы семейства.
2. C# запрещает множественное наследование классов, потому что два базовых
   класса могли бы принести конфликтующие поля и реализации. Интерфейсы не
   хранят состояния, поэтому конфликт ограничен сигнатурами, и класс может
   выполнять сколько угодно контрактов.
3. Явная реализация нужна, когда один член должен по-разному работать через
   разные интерфейсы или когда реализация не должна быть видна через ссылку
   класса. Вызов идёт через приведение:
   `((IReportable)check).Describe()`.
4. Абстрактный член задаёт сигнатуру без тела, и каждый конкретный наследник
   обязан её реализовать, иначе он сам останется абстрактным. Абстрактный
   класс нельзя создать, потому что в нём может не хватать реализации, а
   объект с дырой в таблице методов недопустим: компилятор выдаёт `CS0144`.
5. Ссылка интерфейсного типа хранит объект, который реализует контракт.
   Среда выполнения смотрит на фактический тип объекта и выбирает его метод,
   поэтому список `List<ISecurityCheck>` работает с разными классами
   одинаково.
6. Метод по умолчанию объявлен в интерфейсе с готовым телом: класс получает
   его, если не хочет писать свою версию. Через ссылку класса он не виден,
   потому что класс не объявляет его в своей таблице методов; вызвать его
   можно только через ссылку интерфейса. Класс может переопределить метод
   явной реализацией.
7. Наследование интерфейсов расширяет контракт: `IDeepScan` требует всё, что
   требует `ISecurityCheck`, и добавляет `Depth` и `Summary`. Любой объект
   `IDeepScan` можно передать туда, где ждут `ISecurityCheck`, и наоборот
   сделать нельзя. Так контракты собираются из мелких частей без наследования
   классов.

## Требования к репозиторию

- Решение лежит в папке `practice-05` и содержит `Practice05.slnx`, проект
  приложения и проект тестов.
- Коммитятся только исходники (`*.cs`, `*.csproj`, `*.slnx`). Папки `bin/` и
  `obj/` не коммитятся.
- `dotnet test Practice05.slnx` проходит без ошибок.
- В коде нет закомментированных блоков и заглушек.

## Материалы

- Лекция «Объектно-ориентированное программирование»:
  `course/chapter-02/lecture-03.md`.
- Эталонное решение: `solutions/practice-05/`.
- Интерфейсы в C#: https://learn.microsoft.com/ru-ru/dotnet/csharp/fundamentals/types/interfaces
- Абстрактные классы и члены: https://learn.microsoft.com/ru-ru/dotnet/csharp/language-reference/keywords/abstract
- Явная реализация интерфейса: https://learn.microsoft.com/ru-ru/dotnet/csharp/programming-guide/interfaces/explicit-interface-implementation
- Методы по умолчанию в интерфейсах: https://learn.microsoft.com/ru-ru/dotnet/csharp/advanced-topics/interface-implementation/default-interface-methods-versions
