---
id: "4-p10"
kind: practice
number: 16
title: "Конфигурирование базы данных"
hours: 2
prerequisites: ["4-l5"]
outcomes: ["ПК 1.2", "ОК 09"]
sources: []
file: "course/chapter-04/practice-10.md"
planned: false
---

# Практическая работа 16. Конфигурирование базы данных

**Тема:** Entity Framework Core: конфигурация приложения, настройка модели,
связи, преобразования значений, сидирование, логирование и среды.
**Аудитория:** ИБ-243, специальность 09.02.07 «Информационные системы и
программирование».
**Время:** 2 часа.
**Пререквизиты:** лекция «Entity Framework Core. ORM для C#» (занятие 14,
`lecture-05.md`) и практическая работа 15 «Подходы Code First и Database
First» (занятие 15, `practice-09.md`).
**Инструменты:** .NET SDK 10.0, EF Core 10.0.0 (пакеты `Sqlite` и `Design`),
SQLite, xUnit, `sqlite3` (CLI, 3.45 или новее), `dotnet-ef` 10.0.0.
**Вариант:** выбирается по номеру бригады:
`вариант = ((номер бригады - 1) mod 15) + 1`. Если номер бригады неизвестен
или работу выполняет один студент, вариант равен
`((номер в журнале - 1) mod 15) + 1`: номера 1-15 дают сам номер,
16 - вариант 1, 17 - вариант 2 и так далее. Таблица вариантов - в разделе «Варианты заданий».

Установка инструментов:

```bash
# dotnet-ef той же версии, что пакеты EF Core
dotnet tool install --global dotnet-ef --version 10.0.0
# если инструмент уже установлен
dotnet tool update --global dotnet-ef --version 10.0.0
```

```bash
# sqlite3 в Linux (Debian/Ubuntu)
sudo apt install sqlite3
```

```powershell
# sqlite3 в Windows
winget install SQLite.SQLite
```

На Windows без `winget` скачайте `sqlite3.exe` со страницы
<https://sqlite.org/download.html> и положите его в каталог из `PATH`.

## Цель работы

Научиться собирать конфигурацию подключения к базе данных из внешних
источников и переносить её в `DbContext` через `DbContextOptions`, а затем
описывать в `OnModelCreating` ограничения, связи, преобразования значений,
начальные данные и правила логирования. Работа формирует ПК 1.2 (разработка
программного модуля по техническому заданию) и ОК 09 (использование
цифровых инструментов и документации в профессиональной деятельности).

В результате вы:

- прочитаете строку подключения из `appsettings.json` через
  `ConfigurationBuilder`;
- передадите её в контекст через `DbContextOptions`, не используя
  `OnConfiguring`;
- опишете модель интернет-магазина и ограничения через Fluent API;
- настроите связи `HasOne`/`WithMany` и поведение при удалении;
- сохраните перечисление строкой и выделите owned types;
- заполните справочники через `HasData` и проведёте две миграции;
- включите логирование EF Core без чувствительных данных;
- разделите конфигурацию на среды разработки, тестов и «продакшена».

## Что должно получиться

К концу занятия в каталоге `solutions/practice-10` лежит решение
`Practice10.slnx` с двумя проектами:

```text
solutions/practice-10/
  Practice10.slnx
  src/Practice10/
    Practice10.csproj
    appsettings.json
    appsettings.Development.json
    appsettings.Production.json
    Configuration/AppConfiguration.cs
    Data/ShopContext.cs
    Data/ShopContextFactory.cs
    Migrations/
    Models/
    Program.cs
  tests/Practice10.Tests/
    Practice10.Tests.csproj
    ConfigurationTests.cs
    ContextTests.cs
    ConversionTests.cs
    LoggingTests.cs
    MigrationTests.cs
    ModelTests.cs
    RelationshipTests.cs
    SeedingTests.cs
    TestDatabase.cs
```

`dotnet test solutions/practice-10/Practice10.slnx` завершается успешно и
проходит 16 тестов. База данных создаётся в файле SQLite, внешний сервер не
нужен.

## Теоретическая часть

**Конфигурация как слои.** Приложение .NET собирает настройки из нескольких
источников: JSON-файлов, переменных окружения, аргументов командной строки.
Источники подключаются по порядку, и каждый следующий перекрывает значения
предыдущих. Поэтому `appsettings.json` хранит значения по умолчанию, файл
`appsettings.{Среда}.json` уточняет их для конкретной среды, а переменная
окружения может перекрыть всё это без правки файлов. Метод
`GetConnectionString("DefaultConnection")` читает ключ
`ConnectionStrings:DefaultConnection`.

**Строка подключения не должна быть константой в коде.** Её меняют при
переезде на другой сервер, при запуске тестов и при развёртывании, поэтому
она приходит из конфигурации. `DbContextOptions<ShopContext>` - объект,
который собирает провайдер, строку подключения, логирование и другие
параметры контекста. Контекст принимает его в конструкторе и передаёт в
`base(options)`. Альтернатива - переопределить `OnConfiguring` и вызвать
`UseSqlite` там. Такой код работает, но жёстко привязывает контекст к одному
провайдеру и одной строке: тесты не смогут подставить временную базу, а
среда разработки - свою. `OnConfiguring` уместен только в небольших учебных
консольных программах, где контекст создаётся в одном месте.

**Модель и Fluent API.** EF Core выводит схему из классов по соглашениям:
`Id` становится первичным ключом, `List<Order>` - навигацией. Всё, что
отличается от соглашений, описывают в `OnModelCreating`: обязательность,
максимальную длину, индексы, имена таблиц и колонок. Альтернатива -
атрибуты `[Required]`, `[MaxLength]`, `[Column]`, но они смешивают модель
предметной области с деталями хранения. Fluent API оставляет классы чистыми
и позволяет описать то, что атрибутами не выразить: owned types, составные
индексы, поведение при удалении.

**Связи.** Навигационное свойство ссылается на другую сущность, а внешний
ключ хранит её идентификатор. Цепочка
`HasOne(o => o.Customer).WithMany(c => c.Orders).HasForeignKey(o => o.CustomerId)`
задаёт связь явно, `OnDelete` - что произойдёт при
удалении родителя: `Cascade` удалит детей, `Restrict` запретит удаление,
пока они есть. Выбор делается по смыслу данных, а не по умолчанию.

**Преобразования значений и owned types.** `HasConversion<string>()`
заставляет хранить перечисление текстом, хотя в C# это `enum`. Owned type -
класс без собственной таблицы: его колонки лежат в таблице владельца, а
`OwnsOne` описывает их имена и ограничения. Так `Address` и `Money`
остаются обычными классами, но не превращаются в отдельные таблицы.

**Сидирование и миграции.** `HasData` добавляет начальные строки в модель, а
миграция превращает их в `InsertData`. Если после первой миграции изменить
модель, вторая миграция сохранит уже существующие строки: SQLite добавляет
колонку, не пересоздавая таблицу с данными.

**Логирование.** `LogTo` подключает вывод команд EF Core, `EnableDetailedErrors`
добавляет имена параметров в сообщения об ошибках. `EnableSensitiveDataLogging`
показывает сами значения параметров, и включать его на базе с реальными
адресами и почтой нельзя: журнал становится утечкой персональных данных.
По умолчанию значения скрыты за знаком `?`.

**Среды.** Консольное приложение читает имя среды из `DOTNET_ENVIRONMENT`;
веб-приложение использует ту же переменную через `WebApplication`. Для
разработки удобна отдельная база-файл, для тестов - временный файл или база
в памяти, для «продакшена» - отдельная строка подключения. Проверка простая:
запустите приложение с разными значениями переменной и убедитесь, что
печатается ожидаемая строка.

## Пошаговая реализация

Все команды выполняются из каталога `solutions/practice-10`, если в шаге не
сказано иное. Шаг 1 начинается в корне репозитория, потому что каталог
решения ещё нужно создать. Длинные строки вывода в примерах перенесены для
вёрстки: в терминале каждая из них выводится одной строкой.

### Шаг 1. Создайте проект и подключите конфигурацию

**Зачем.** Проект с консольным приложением и тестами - основа для всех
следующих шагов. На этом шаге появляется чтение строки подключения из JSON:
если файл не копируется в каталог сборки, приложение упадёт с
`FileNotFoundException`, поэтому настройку копирования проверяем сразу.

**Выполните.**

```bash
mkdir -p solutions/practice-10
cd solutions/practice-10
dotnet new sln -n Practice10 --format slnx
dotnet new console -o src/Practice10
dotnet new xunit -o tests/Practice10.Tests
rm tests/Practice10.Tests/UnitTest1.cs   # лишний тест из шаблона
dotnet sln add src/Practice10/Practice10.csproj
dotnet sln add tests/Practice10.Tests/Practice10.Tests.csproj
dotnet add src/Practice10 package \
    Microsoft.EntityFrameworkCore.Sqlite --version 10.0.0
dotnet add src/Practice10 package \
    Microsoft.EntityFrameworkCore.Design --version 10.0.0
dotnet add src/Practice10 package \
    Microsoft.Extensions.Configuration.Json --version 10.0.0
dotnet add src/Practice10 package \
    Microsoft.Extensions.Configuration.EnvironmentVariables --version 10.0.0
dotnet add tests/Practice10.Tests reference src/Practice10/Practice10.csproj
```

**Если вы работаете в PowerShell (Windows).** Блок выше записан для bash
(Linux, WSL или Git Bash). В PowerShell каталог создаётся
`New-Item -ItemType Directory -Force`, перенос строки обозначается обратным
апострофом `` ` ``, а не `\`, `rm` заменяется на `Remove-Item`. Тот же набор
команд:

```powershell
New-Item -ItemType Directory -Force solutions/practice-10
cd solutions/practice-10
dotnet new sln -n Practice10 --format slnx
dotnet new console -o src/Practice10
dotnet new xunit -o tests/Practice10.Tests
Remove-Item tests/Practice10.Tests/UnitTest1.cs
dotnet sln add src/Practice10/Practice10.csproj
dotnet sln add tests/Practice10.Tests/Practice10.Tests.csproj
dotnet add src/Practice10 package `
    Microsoft.EntityFrameworkCore.Sqlite --version 10.0.0
dotnet add src/Practice10 package `
    Microsoft.EntityFrameworkCore.Design --version 10.0.0
dotnet add src/Practice10 package `
    Microsoft.Extensions.Configuration.Json --version 10.0.0
dotnet add src/Practice10 package `
    Microsoft.Extensions.Configuration.EnvironmentVariables --version 10.0.0
dotnet add tests/Practice10.Tests reference src/Practice10/Practice10.csproj
```

Переменные окружения в PowerShell задаются как `$env:ИМЯ="значение"` (шаг 8),
а не `ИМЯ=значение` перед командой.

Если `dotnet restore` печатает предупреждения `NU1902`/`NU1903` об
уязвимостях транзитивных зависимостей EF Core 10.0.0 (`SQLitePCLRaw` и
`System.Security.Cryptography.Pkcs/Xml`), это ожидаемо: версии 10.0.0
закреплены намеренно для воспроизводимости, на работу практики
предупреждения не влияют.

Создайте `src/Practice10/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=shop.db"
  }
}
```

Добавьте в `src/Practice10/Practice10.csproj` копирование файлов конфигурации
в каталог сборки:

```xml
<ItemGroup>
  <None Update="appsettings*.json" CopyToOutputDirectory="PreserveNewest" />
</ItemGroup>
```

Создайте `src/Practice10/Configuration/AppConfiguration.cs`:

```csharp
using Microsoft.Extensions.Configuration;

namespace Practice10.Configuration;

public static class AppConfiguration
{
    public const string ConnectionStringName = "DefaultConnection";

    public static IConfigurationRoot Build(
        string basePath,
        string environment,
        IDictionary<string, string?>? variables = null)
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile($"appsettings.{environment}.json", optional: true);

        if (variables is null)
        {
            builder.AddEnvironmentVariables();
        }
        else
        {
            builder.AddInMemoryCollection(variables);
        }

        return builder.Build();
    }

    public static string GetConnectionString(IConfiguration configuration)
    {
        return configuration.GetConnectionString(ConnectionStringName)
            ?? throw new InvalidOperationException(
                $"Не задана строка подключения {ConnectionStringName}.");
    }
}
```

Замените `src/Practice10/Program.cs`:

```csharp
using Practice10.Configuration;

var environment = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT")
    ?? "Development";
var configuration = AppConfiguration.Build(
    AppContext.BaseDirectory,
    environment);
var connectionString = AppConfiguration.GetConnectionString(configuration);

Console.WriteLine($"Среда: {environment}");
Console.WriteLine($"Строка подключения: {connectionString}");
```

**Ожидаемый вывод.** Запуск приложения:

```text
Среда: Development
Строка подключения: Data Source=shop.db
```

**Проверка.** Перейдите в каталог проекта и запустите приложение оттуда:

```bash
cd src/Practice10
dotnet run
```

Сравните две строки с ожидаемыми. Запуск из корня решения через
`--project` тоже скомпилируется, но относительный путь `Data Source=shop.db`
разрешится от корня - приложение откроет пустую базу в корне и упадёт с
`no such table`. После проверки вернитесь в корень: `cd ../..`. Затем убедитесь, что файл попал в сборку:
`ls src/Practice10/bin/Debug/net10.0/appsettings.json`. Команда должна
показать путь к файлу.

**Скриншот.** Не требуется: результат шага полностью виден в выводе
команды.

**Если пошло не так.** Если приложение падает с `FileNotFoundException`,
проверьте блок `None Update="appsettings*.json"` в csproj и пересоберите
проект. Если строка подключения пустая, проверьте имя ключа: метод
`GetConnectionString` читает именно `ConnectionStrings:DefaultConnection`, а
не `DefaultConnection` на верхнем уровне.

### Шаг 2. Передайте строку подключения через DbContextOptions

**Зачем.** Контекст должен принимать настройки снаружи, чтобы тесты и
разные среды могли подставить свою базу. Конструктор с
`DbContextOptions<ShopContext>` - стандартный способ; `OnConfiguring`
оставьте в прошлом.

**Выполните.** Создайте `src/Practice10/Data/ShopContext.cs`:

```csharp
using Microsoft.EntityFrameworkCore;

namespace Practice10.Data;

public class ShopContext : DbContext
{
    public ShopContext(DbContextOptions<ShopContext> options)
        : base(options)
    {
    }
}
```

Добавьте в `Program.cs` после вывода строки подключения:

```csharp
var options = new DbContextOptionsBuilder<ShopContext>()
    .UseSqlite(connectionString)
    .Options;

using var context = new ShopContext(options);
Console.WriteLine(
    $"Контекст использует: {context.Database.GetConnectionString()}");
```

Не забудьте `using Microsoft.EntityFrameworkCore;` и
`using Practice10.Data;` в начале файла.

Создайте `tests/Practice10.Tests/TestDatabase.cs` - общий помощник для
тестов на временном файле SQLite:

```csharp
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Practice10.Data;

namespace Practice10.Tests;

public sealed class TestDatabase : IDisposable
{
    public TestDatabase()
    {
        Path = System.IO.Path.Combine(
            System.IO.Path.GetTempPath(),
            $"practice10-{Guid.NewGuid():N}.db");
    }

    public string Path { get; }

    public ShopContext CreateContext(bool ensureCreated = true)
    {
        var options = new DbContextOptionsBuilder<ShopContext>()
            .UseSqlite($"Data Source={Path}")
            .Options;
        var context = new ShopContext(options);
        if (ensureCreated)
        {
            context.Database.EnsureCreated();
        }

        return context;
    }

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        if (File.Exists(Path))
        {
            File.Delete(Path);
        }
    }
}
```

Создайте `tests/Practice10.Tests/ContextTests.cs`:

```csharp
using Microsoft.EntityFrameworkCore;
using Practice10.Data;

namespace Practice10.Tests;

public class ContextTests
{
    [Fact]
    public void Context_IsBuiltFromOptions()
    {
        var options = new DbContextOptionsBuilder<ShopContext>()
            .UseSqlite("Data Source=:memory:")
            .Options;

        using var context = new ShopContext(options);

        Assert.True(context.Database.IsSqlite());
        Assert.Equal(
            "Data Source=:memory:",
            context.Database.GetConnectionString());
    }
}
```

**Ожидаемый вывод.** Повторный запуск:

```text
Среда: Development
Строка подключения: Data Source=shop.db
Контекст использует: Data Source=shop.db
```

Команда `dotnet test --filter "FullyQualifiedName~ContextTests"`:

```text
Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1
```

**Проверка.** Запустите приложение и тест. Дополнительно убедитесь, что в
контексте нет `OnConfiguring`:
`grep -n "OnConfiguring" src/Practice10/Data/ShopContext.cs`. Команда
`grep` должна завершиться с кодом 1 и ничего не напечатать.

**Скриншот.** Не требуется: проверка выполняется двумя командами.

**Если пошло не так.** Если тест не компилируется, проверьте ссылку на
проект в тестовом csproj и пакет `Microsoft.EntityFrameworkCore.Sqlite` в
тестовом проекте. Если `GetConnectionString()` возвращает `null`, значит
`UseSqlite` не был вызван до создания контекста.

### Шаг 3. Опишите модель и ограничения в OnModelCreating

**Зачем.** Ограничения базы данных - часть контракта приложения: почта
клиента обязательна и уникальна, артикул товара уникален, номер заказа не
повторяется. Fluent API собирает эти правила в одном месте. Базовые
соглашения EF Core разобраны в лекции 14, поэтому здесь внимание на
ограничениях, а не на самой модели.

**Выполните.** Создайте классы в `src/Practice10/Models/`.

`Customer.cs`:

```csharp
namespace Practice10.Models;

public class Customer
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
```

`Product.cs`:

```csharp
namespace Practice10.Models;

public class Product
{
    public int Id { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public decimal Price { get; set; }
}
```

`OrderStatus.cs`:

```csharp
namespace Practice10.Models;

public enum OrderStatus
{
    New,
    Paid,
    Shipped,
    Cancelled
}
```

`Order.cs`:

```csharp
namespace Practice10.Models;

public class Order
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
    public OrderStatus Status { get; set; }
}
```

`OrderItem.cs`:

```csharp
namespace Practice10.Models;

public class OrderItem
{
    public int Id { get; set; }
    public int Quantity { get; set; }
}
```

Добавьте в `ShopContext` наборы `DbSet` и `OnModelCreating`:

```csharp
using Microsoft.EntityFrameworkCore;
using Practice10.Models;

namespace Practice10.Data;

public class ShopContext : DbContext
{
    public ShopContext(DbContextOptions<ShopContext> options)
        : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("Customers");
            entity.Property(customer => customer.FullName)
                .IsRequired()
                .HasMaxLength(120);
            entity.Property(customer => customer.Email)
                .IsRequired()
                .HasMaxLength(200);
            entity.HasIndex(customer => customer.Email).IsUnique();
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Products");
            entity.Property(product => product.Sku)
                .IsRequired()
                .HasMaxLength(16);
            entity.HasIndex(product => product.Sku).IsUnique();
            entity.Property(product => product.Title)
                .IsRequired()
                .HasMaxLength(160);
            entity.Property(product => product.Price)
                .HasPrecision(10, 2);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("Orders");
            entity.Property(order => order.Number)
                .IsRequired()
                .HasMaxLength(20);
            entity.HasIndex(order => order.Number).IsUnique();
            entity.Property(order => order.CreatedAt).IsRequired();
        });
    }
}
```

Создайте `tests/Practice10.Tests/ModelTests.cs`:

```csharp
using Practice10.Models;

namespace Practice10.Tests;

public class ModelTests
{
    [Fact]
    public void Customer_Email_IsRequired_AndUnique()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();
        var entity = context.Model.FindEntityType(typeof(Customer))!;
        var email = entity.FindProperty(nameof(Customer.Email))!;

        Assert.False(email.IsNullable);
        Assert.Equal(200, email.GetMaxLength());
        Assert.Contains(
            entity.GetIndexes(),
            index => index.IsUnique
                && index.Properties.Count == 1
                && index.Properties[0].Name == nameof(Customer.Email));
    }

    [Fact]
    public void Product_Sku_IsUnique()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();
        var entity = context.Model.FindEntityType(typeof(Product))!;
        var sku = entity.FindProperty(nameof(Product.Sku))!;

        Assert.False(sku.IsNullable);
        Assert.Equal(16, sku.GetMaxLength());
        Assert.Contains(
            entity.GetIndexes(),
            index => index.IsUnique
                && index.Properties[0].Name == nameof(Product.Sku));
    }

    [Fact]
    public void Order_Number_IsUnique()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();
        var entity = context.Model.FindEntityType(typeof(Order))!;

        Assert.Contains(
            entity.GetIndexes(),
            index => index.IsUnique
                && index.Properties[0].Name == nameof(Order.Number));
    }
}
```

**Ожидаемый вывод.** Команда
`dotnet test --filter "FullyQualifiedName~ModelTests"`:

```text
Passed!  - Failed:     0, Passed:     3, Skipped:     0, Total:     3
```

**Проверка.** Запустите тесты. Временная база каждого теста удаляется после
прогона, а сами тесты читают метаданные модели: зелёный прогон и есть
проверка ограничений. Для дополнительной уверенности напечатайте
`context.Database.GenerateCreateScript()` и найдите в нём
`CREATE UNIQUE INDEX` для почты.

**Скриншот.** Не нужен: ограничения модели проверяют тесты.

**Если пошло не так.** Если `FindEntityType` вернул `null`, класс отсутствует
в модели: проверьте `DbSet` и пространство имён. Если индекс не найден,
убедитесь, что `HasIndex` вызван до `IsUnique` и что тест ищет свойство по
тому же имени.

### Шаг 4. Настройте связи и поведение при удалении

**Зачем.** Внешний ключ без навигаций - просто число. Навигационные
свойства дают доступ к связанным данным через `Include`, а `OnDelete`
определяет, что произойдёт с заказом при удалении клиента или товара.

**Выполните.** Добавьте навигации в модели.

В `Customer.cs`:

```csharp
    public List<Order> Orders { get; set; } = new();
```

В `Product.cs`:

```csharp
    public List<OrderItem> OrderItems { get; set; } = new();
```

В `Order.cs`:

```csharp
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public List<OrderItem> Items { get; set; } = new();
```

В `OrderItem.cs`:

```csharp
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
```

Добавьте в конфигурацию `Order`:

```csharp
            entity.HasOne(order => order.Customer)
                .WithMany(customer => customer.Orders)
                .HasForeignKey(order => order.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
```

Если блока `modelBuilder.Entity<OrderItem>(entity => ...)` в `OnModelCreating`
ещё нет, создайте его рядом с остальными и добавьте в него:

```csharp
            entity.HasIndex(item => new { item.OrderId, item.ProductId })
                .IsUnique();

            entity.HasOne(item => item.Order)
                .WithMany(order => order.Items)
                .HasForeignKey(item => item.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(item => item.Product)
                .WithMany(product => product.OrderItems)
                .HasForeignKey(item => item.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
```

Создайте `tests/Practice10.Tests/RelationshipTests.cs`:

```csharp
using Microsoft.EntityFrameworkCore;
using Practice10.Models;

namespace Practice10.Tests;

public class RelationshipTests
{
    [Fact]
    public void OrderItem_CascadesFromOrder_AndRestrictsProduct()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();
        var entity = context.Model.FindEntityType(typeof(OrderItem))!;
        var orderFk = entity.GetForeignKeys()
            .Single(key =>
                key.PrincipalEntityType.ClrType == typeof(Order));
        var productFk = entity.GetForeignKeys()
            .Single(key =>
                key.PrincipalEntityType.ClrType == typeof(Product));

        Assert.Equal(DeleteBehavior.Cascade, orderFk.DeleteBehavior);
        Assert.Equal(DeleteBehavior.Restrict, productFk.DeleteBehavior);
    }

    [Fact]
    public void Order_RestrictsCustomerDeletion()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();
        var entity = context.Model.FindEntityType(typeof(Order))!;
        var customerFk = entity.GetForeignKeys()
            .Single(key =>
                key.PrincipalEntityType.ClrType == typeof(Customer));

        Assert.Equal(DeleteBehavior.Restrict, customerFk.DeleteBehavior);
    }
}
```

**Ожидаемый вывод.** Команда
`dotnet test --filter "FullyQualifiedName~RelationshipTests"`:

```text
Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2
```

**Проверка.** Запустите тесты. Поясните в отчёте, почему для `OrderItem` и
`Product` выбрано ограничение, а для `OrderItem` и `Order` - каскад:
удаление заказа удаляет его строки, а удаление товара не должно уничтожать
историю заказов.

**Скриншот.** Не снимался: связи проверяются тестами.

**Если пошло не так.** Если EF создаёт лишний внешний ключ, значит
`HasForeignKey` не указан и EF вывел его по соглашению. Если при удалении
клиента возникает `DbUpdateException`, это работает `Restrict`: сначала
удалите заказы или запретите удаление на уровне приложения.

### Шаг 5. Преобразуйте значения и выделите owned types

**Зачем.** `enum` в C# удобно читать, но в базе лучше видеть текст `Paid`,
а не число `1`: так проще отлаживать и сравнивать данные. `Address` и
`Money` - не отдельные сущности с ключами, а части клиента и строки заказа,
поэтому им подходит owned type.

**Выполните.** Создайте `src/Practice10/Models/Address.cs`:

```csharp
namespace Practice10.Models;

public class Address
{
    public string City { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
}
```

Создайте `src/Practice10/Models/Money.cs`:

```csharp
namespace Practice10.Models;

public class Money
{
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "RUB";
}
```

Добавьте в `Customer` свойство `public Address Address { get; set; } = new();`,
а в `OrderItem` - `public Money UnitPrice { get; set; } = new();`.

В конфигурацию `Customer` добавьте:

```csharp
            entity.OwnsOne(customer => customer.Address, address =>
            {
                address.Property(item => item.City)
                    .HasColumnName("City")
                    .IsRequired()
                    .HasMaxLength(80);
                address.Property(item => item.Street)
                    .HasColumnName("Street")
                    .IsRequired()
                    .HasMaxLength(160);
                address.Property(item => item.PostalCode)
                    .HasColumnName("PostalCode")
                    .IsRequired()
                    .HasMaxLength(6);
            });
```

В конфигурацию `Order` добавьте преобразование перечисления:

```csharp
            entity.Property(order => order.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();
```

В конфигурацию `OrderItem` добавьте:

```csharp
            entity.OwnsOne(item => item.UnitPrice, money =>
            {
                money.Property(value => value.Amount)
                    .HasColumnName("UnitPrice")
                    .HasPrecision(10, 2)
                    .IsRequired();
                money.Property(value => value.Currency)
                    .HasColumnName("Currency")
                    .HasMaxLength(3)
                    .IsRequired();
            });
```

Создайте `tests/Practice10.Tests/ConversionTests.cs`:

```csharp
using Microsoft.EntityFrameworkCore;
using Practice10.Models;

namespace Practice10.Tests;

public class ConversionTests
{
    [Fact]
    public void OrderStatus_IsStoredAsText()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();
        var status = context.Model.FindEntityType(typeof(Order))!
            .FindProperty(nameof(Order.Status))!;

        Assert.Equal(typeof(string), status.GetProviderClrType());
        Assert.Equal(20, status.GetMaxLength());
    }

    [Fact]
    public void UnitPrice_IsOwnedType_WithColumnNames()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();
        var navigation = context.Model.FindEntityType(typeof(OrderItem))!
            .FindNavigation(nameof(OrderItem.UnitPrice))!;
        var owned = navigation.TargetEntityType;

        Assert.Equal(
            "UnitPrice",
            owned.FindProperty(nameof(Money.Amount))!.GetColumnName());
        Assert.Equal(
            "Currency",
            owned.FindProperty(nameof(Money.Currency))!.GetColumnName());
    }

    [Fact]
    public void Address_IsOwnedType_WithColumnNames()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();
        var navigation = context.Model.FindEntityType(typeof(Customer))!
            .FindNavigation(nameof(Customer.Address))!;
        var owned = navigation.TargetEntityType;

        Assert.Equal(
            "City",
            owned.FindProperty(nameof(Address.City))!.GetColumnName());
        Assert.Equal(
            "PostalCode",
            owned.FindProperty(nameof(Address.PostalCode))!.GetColumnName());
    }
}
```

Сравните два подхода на одном свойстве. Атрибут выглядит так:

```csharp
[Column("UnitPrice")]
public decimal Amount { get; set; }
```

Fluent API делает то же самое строкой
`money.Property(value => value.Amount).HasColumnName("UnitPrice")`, но не
требует ссылки на EF Core в модели и работает вместе с `OwnsOne`.
Атрибуты удобны для простых переименований, Fluent API - для составных
правил.

**Ожидаемый вывод.** Команда
`dotnet test --filter "FullyQualifiedName~ConversionTests"`:

```text
Passed!  - Failed:     0, Passed:     3, Skipped:     0, Total:     3
```

**Проверка.** Запустите тесты. Дополнительно убедитесь, что приложение
стартует из своего каталога (`cd src/Practice10 && dotnet run`) и печатает строку
`Контекст использует: Data Source=shop.db`.

**Скриншот.** Не требуется: преобразования видны в выводе тестов.

**Если пошло не так.** Если `GetProviderClrType()` возвращает `null`,
преобразование не применилось: проверьте, что `HasConversion<string>()`
вызван на свойстве `Status`. Если owned type не найден, убедитесь, что
`OwnsOne` вызван внутри конфигурации владельца, а свойство объявлено в
классе.

### Шаг 6. Заполните таблицы через HasData и проведите миграцию с данными

**Зачем.** Миграция должна не только создать таблицы, но и наполнить
справочники, а вторая миграция - изменить схему, не потеряв строки. Это
проверяется на реальном файле базы. Механика `migrations add` и
`database update` уже была в практической работе 15; здесь важна судьба
данных между двумя миграциями.

**Выполните.** Добавьте в конец `OnModelCreating` вызов `Seed(modelBuilder)`
и метод:

```csharp
    private static void Seed(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>().HasData(
            new
            {
                Id = 1,
                FullName = "Иванов Иван",
                Email = "ivanov@example.ru"
            },
            new
            {
                Id = 2,
                FullName = "Петрова Анна",
                Email = "petrova@example.ru"
            });

        modelBuilder.Entity<Customer>()
            .OwnsOne(customer => customer.Address)
            .HasData(
                new
                {
                    CustomerId = 1,
                    City = "Ставрополь",
                    Street = "Мира, 10",
                    PostalCode = "355000"
                },
                new
                {
                    CustomerId = 2,
                    City = "Ставрополь",
                    Street = "Ленина, 25",
                    PostalCode = "355017"
                });

        modelBuilder.Entity<Product>().HasData(
            new Product
            {
                Id = 1,
                Sku = "KB-001",
                Title = "Клавиатура",
                Price = 2500m
            },
            new Product
            {
                Id = 2,
                Sku = "MS-002",
                Title = "Мышь",
                Price = 1200m
            },
            new Product
            {
                Id = 3,
                Sku = "MN-003",
                Title = "Монитор",
                Price = 14990m
            });
    }
```

Создайте `src/Practice10/Data/ShopContextFactory.cs` - фабрику для команд
`dotnet ef`, которая читает те же настройки:

> Если `dotnet ef` не запускается с ошибкой `.NET location: Not found`
> (SDK установлен в домашний каталог), задайте
> `export DOTNET_ROOT="$HOME/.dotnet"` и добавьте `$HOME/.dotnet/tools`
> в `PATH`. В PowerShell это `$env:DOTNET_ROOT="$HOME\.dotnet"` и
> `$env:PATH += ";$HOME\.dotnet\tools"`.

```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Practice10.Configuration;

namespace Practice10.Data;

public class ShopContextFactory : IDesignTimeDbContextFactory<ShopContext>
{
    public ShopContext CreateDbContext(string[] args)
    {
        var environment =
            Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT")
            ?? "Development";
        var configuration = AppConfiguration.Build(
            AppContext.BaseDirectory,
            environment);
        var connectionString =
            AppConfiguration.GetConnectionString(configuration);
        var options = new DbContextOptionsBuilder<ShopContext>()
            .UseSqlite(connectionString)
            .Options;

        return new ShopContext(options);
    }
}
```

Перейдите в проект и создайте первую миграцию:

```bash
cd src/Practice10
# если dotnet-ef ещё не установлен
dotnet tool install --global dotnet-ef --version 10.0.0
# если установлен - обновите до версии пакетов
dotnet tool update --global dotnet-ef --version 10.0.0
dotnet ef migrations add InitialCreate
dotnet ef database update
sqlite3 shop.db ".tables"
sqlite3 shop.db "SELECT Id, Sku, Title FROM Products ORDER BY Id;"
```

Вернитесь в каталог `solutions/practice-10`. Добавьте в `Product` свойство
`public string? Description { get; set; }`, а в его конфигурацию:

```csharp
            entity.Property(product => product.Description)
                .HasMaxLength(400);
```

Создайте вторую миграцию и примените её:

```bash
cd src/Practice10
dotnet ef migrations add AddProductDescription
dotnet ef database update
sqlite3 shop.db "SELECT Id, Sku, Title, Description FROM Products ORDER BY Id;"
sqlite3 shop.db "PRAGMA table_info(Products);"
```

**Ожидаемый вывод.** Последняя строка `migrations add`:

```text
Done. To undo this action, use 'ef migrations remove'
```

Фрагмент `database update` для первой миграции:

```text
Applying migration '20261212055834_InitialCreate'.
Done.
```

Фрагмент `database update` для второй миграции:

```text
Applying migration '20261212055910_AddProductDescription'.
Done.
```

При создании второй миграции EF Core может предупредить: «An operation was
scaffolded that may result in the loss of data». Для SQLite это обычное
предупреждение при перестройке таблицы: проверьте файл миграции и
убедитесь, что данные сохранились после `database update`.

У вас будут другие цифры в начале имени миграции: они зависят от даты и
времени создания.

Список таблиц и данные после первой миграции. В выводе `.tables` важны
имена таблиц, а не выравнивание колонок: оно зависит от ширины терминала и
версии `sqlite3`, поэтому у вас пробелы могут стоять иначе.

```text
Customers              Orders                 __EFMigrationsHistory
OrderItems             Products               __EFMigrationsLock
```

```text
1|KB-001|Клавиатура
2|MS-002|Мышь
3|MN-003|Монитор
```

![Таблицы и начальные данные в shop.db](assets/screenshots/4-p10/step06-sqlite.png)

**Проверка.** После второй миграции строки товаров остались на месте, а
колонка `Description` появилась:

```text
1|KB-001|Клавиатура|
2|MS-002|Мышь|
3|MN-003|Монитор|
```

```text
0|Id|INTEGER|1||1
1|Sku|TEXT|1||0
2|Title|TEXT|1||0
3|Price|TEXT|1||0
4|Description|TEXT|0||0
```

Создайте `tests/Practice10.Tests/SeedingTests.cs`:

```csharp
using Microsoft.EntityFrameworkCore;
using Practice10.Models;

namespace Practice10.Tests;

public class SeedingTests
{
    [Fact]
    public void SeededCatalog_IsCreated()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();

        Assert.Equal(2, context.Customers.Count());
        Assert.Equal(3, context.Products.Count());

        var customer = context.Customers
            .Single(item => item.Email == "ivanov@example.ru");
        Assert.Equal("Ставрополь", customer.Address.City);
    }

    [Fact]
    public void SeededOrder_KeepsEnumAndOwnedValues()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext();
        var order = new Order
        {
            Number = "ORD-001",
            CreatedAt = new DateTimeOffset(
                2026, 9, 1, 10, 0, 0, TimeSpan.Zero),
            Status = OrderStatus.Paid,
            CustomerId = 1,
            Items =
            {
                new OrderItem
                {
                    ProductId = 1,
                    Quantity = 2,
                    UnitPrice = new Money
                    {
                        Amount = 2500m,
                        Currency = "RUB"
                    }
                }
            }
        };
        context.Orders.Add(order);
        context.SaveChanges();
        context.ChangeTracker.Clear();

        var saved = context.Orders
            .Include(item => item.Items)
            .Single(item => item.Number == "ORD-001");

        Assert.Equal(OrderStatus.Paid, saved.Status);
        Assert.Equal(2500m, saved.Items[0].UnitPrice.Amount);
        Assert.Equal("RUB", saved.Items[0].UnitPrice.Currency);
    }
}
```

Создайте `tests/Practice10.Tests/MigrationTests.cs`:

```csharp
using Microsoft.EntityFrameworkCore;
using Practice10.Models;

namespace Practice10.Tests;

public class MigrationTests
{
    [Fact]
    public void Migrations_Apply_AndKeepSeedData()
    {
        using var database = new TestDatabase();
        using var context = database.CreateContext(ensureCreated: false);

        context.Database.Migrate();

        Assert.Equal(2, context.Customers.Count());
        Assert.Equal(3, context.Products.Count());

        var product = context.Products.Single(item => item.Sku == "KB-001");
        Assert.Equal("Клавиатура", product.Title);
        Assert.Null(product.Description);
    }
}
```

Запустите тесты:

```bash
dotnet test --filter "FullyQualifiedName~SeedingTests"
dotnet test --filter "FullyQualifiedName~MigrationTests"
```

Ожидаемые строки:

```text
Passed!  - Failed:     0, Passed:     2, Skipped:     0, Total:     2
Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1
```

**Скриншот.** Снимок экрана терминала с таблицами и строками из `shop.db`
приведён выше на рисунке «Таблицы и начальные данные в shop.db».

**Если пошло не так.** Ошибка `Unable to create a DbContext` означает, что
не найдена фабрика `ShopContextFactory`. Ошибка `no such table: Products`
означает, что команды `dotnet ef` и `sqlite3` работают с разными файлами:
выполняйте их из одного каталога `src/Practice10`. Сообщение
`PendingModelChangesWarning` означает, что модель изменилась, а миграция не
создана: выполните `dotnet ef migrations add <Имя>`.

### Шаг 7. Включите логирование EF Core и подробные ошибки

**Зачем.** Без логов непонятно, какой SQL отправлен в базу и с какими
параметрами. `LogTo` показывает команды, `EnableDetailedErrors` уточняет
ошибки, а значения параметров по умолчанию скрыты - это правильный режим
для учебной базы и обязательный для рабочей.

**Выполните.** Замените блок с `options` из шага 2 и допишите запрос.
Добавьте в `Program.cs` строку `using Microsoft.Extensions.Logging;`.

```csharp
var options = new DbContextOptionsBuilder<ShopContext>()
    .UseSqlite(connectionString)
    .LogTo(Console.WriteLine, LogLevel.Information)
    .EnableDetailedErrors()
    .Options;
```

```csharp
using var context = new ShopContext(options);
Console.WriteLine(
    $"Контекст использует: {context.Database.GetConnectionString()}");

var sku = "KB-001";
var product = context.Products.FirstOrDefault(item => item.Sku == sku);
Console.WriteLine($"Найден товар: {product?.Title ?? "нет"}");
```

`EnableSensitiveDataLogging()` намеренно не вызывается. Создайте
`tests/Practice10.Tests/LoggingTests.cs`:

```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Practice10.Data;

namespace Practice10.Tests;

public class LoggingTests
{
    [Fact]
    public void Query_IsLogged_WithoutSensitiveValues()
    {
        using var database = new TestDatabase();
        using (var setup = database.CreateContext())
        {
        }

        using var writer = new StringWriter();
        var options = new DbContextOptionsBuilder<ShopContext>()
            .UseSqlite($"Data Source={database.Path}")
            .LogTo(writer.WriteLine, LogLevel.Information)
            .EnableDetailedErrors()
            .Options;
        using var context = new ShopContext(options);
        var sku = "KB-001";

        _ = context.Products.FirstOrDefault(item => item.Sku == sku);

        var log = writer.ToString();
        Assert.Contains("Executed DbCommand", log);
        Assert.Contains("@sku='?'", log);
        Assert.DoesNotContain("KB-001", log);
    }
}
```

**Ожидаемый вывод.** Вывод после подключения логирования:

```text
Среда: Development
Строка подключения: Data Source=shop.db
Контекст использует: Data Source=shop.db
```

Фрагмент лога запроса:

```text
Executed DbCommand (9ms) [Parameters=[@sku='?' (Size = 6)],
CommandType='Text', CommandTimeout='30']
SELECT "p"."Id", "p"."Description", "p"."Price", "p"."Sku",
       "p"."Title"
FROM "Products" AS "p"
WHERE "p"."Sku" = @sku
LIMIT 1
Найден товар: Клавиатура
```

Обратите внимание: вместо значения `KB-001` в параметре стоит `?`. Если
включить `EnableSensitiveDataLogging`, там появится сам артикул, а на
реальных данных - почта и адрес клиента.

![Лог EF Core с замаскированным параметром](assets/screenshots/4-p10/step07-logging.png)

**Проверка.** Запустите из каталога проекта:
`cd src/Practice10 && dotnet run && cd ../..` (из корня решения относительный
`Data Source=shop.db` смотрит в пустую базу - см. шаг 1), найдите в выводе
строку `[Parameters=[@sku='?'`. Затем выполните
`dotnet test --filter "FullyQualifiedName~LoggingTests"`. Ожидаемая строка:

```text
Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1
```

**Скриншот.** Снимок экрана терминала с логом приведён выше.

**Если пошло не так.** Если логов нет, проверьте, что `LogTo` вызван в
`DbContextOptionsBuilder` и уровень не выше `Information`. Если в параметре
видно само значение, где-то вызван `EnableSensitiveDataLogging` - уберите
его. Если параметр не появился, значит в запрос попала константа: EF Core
может подставить литерал; сохраните значение в переменную `sku`.

### Шаг 8. Разделите конфигурацию по средам

**Зачем.** Разработка, тесты и «продакшен» не должны смотреть в один файл
базы. Слои конфигурации позволяют менять строку подключения без правки кода и без пересборки.

**Выполните.** Создайте `src/Practice10/appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=shop-dev.db"
  }
}
```

Создайте `src/Practice10/appsettings.Production.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=shop-prod.db"
  }
}
```

Добавьте в `Program.cs` сразу после вывода строки подключения:

```csharp
if (args.Contains("--print-config"))
{
    return;
}
```

Создайте `tests/Practice10.Tests/ConfigurationTests.cs`:

```csharp
using Practice10.Configuration;

namespace Practice10.Tests;

public class ConfigurationTests : IDisposable
{
    private readonly string _directory = Path.Combine(
        Path.GetTempPath(),
        $"practice10-config-{Guid.NewGuid():N}");

    public ConfigurationTests()
    {
        Directory.CreateDirectory(_directory);
    }

    [Fact]
    public void EnvironmentFile_OverridesBaseSettings()
    {
        WriteConnectionString("appsettings.json", "Data Source=shop.db");
        WriteConnectionString(
            "appsettings.Development.json",
            "Data Source=shop-dev.db");

        var configuration = AppConfiguration.Build(
            _directory,
            "Development",
            new Dictionary<string, string?>());

        Assert.Equal(
            "Data Source=shop-dev.db",
            AppConfiguration.GetConnectionString(configuration));
    }

    [Fact]
    public void EnvironmentVariable_OverridesJson()
    {
        WriteConnectionString("appsettings.json", "Data Source=shop.db");
        var variables = new Dictionary<string, string?>
        {
            ["ConnectionStrings:DefaultConnection"] = "Data Source=override.db"
        };

        var configuration = AppConfiguration.Build(
            _directory,
            "Production",
            variables);

        Assert.Equal(
            "Data Source=override.db",
            AppConfiguration.GetConnectionString(configuration));
    }

    [Fact]
    public void MissingConnectionString_Throws()
    {
        File.WriteAllText(
            Path.Combine(_directory, "appsettings.json"),
            """{ "Logging": { "LogLevel": "Information" } }""");

        var configuration = AppConfiguration.Build(
            _directory,
            "Production",
            new Dictionary<string, string?>());

        Assert.Throws<InvalidOperationException>(
            () => AppConfiguration.GetConnectionString(configuration));
    }

    public void Dispose()
    {
        Directory.Delete(_directory, recursive: true);
    }

    private void WriteConnectionString(string fileName, string value)
    {
        var json = "{ \"ConnectionStrings\": { \"DefaultConnection\": \""
            + value + "\" } }";
        File.WriteAllText(Path.Combine(_directory, fileName), json);
    }
}
```

Проверьте переключение сред:

```bash
dotnet run --project src/Practice10 -- --print-config
DOTNET_ENVIRONMENT=Production dotnet run \
    --project src/Practice10 -- --print-config
ConnectionStrings__DefaultConnection="Data Source=override.db" \
DOTNET_ENVIRONMENT=Production dotnet run \
    --project src/Practice10 -- --print-config
```

В PowerShell те же три команды:

```powershell
dotnet run --project src/Practice10 -- --print-config
$env:DOTNET_ENVIRONMENT="Production"
dotnet run --project src/Practice10 -- --print-config
$env:ConnectionStrings__DefaultConnection="Data Source=override.db"
dotnet run --project src/Practice10 -- --print-config
```

Переменные PowerShell действуют до конца сеанса. Чтобы вернуться к
`Development`, выполните `Remove-Item Env:DOTNET_ENVIRONMENT` и
`Remove-Item Env:ConnectionStrings__DefaultConnection`.

**Ожидаемый вывод.** Первая команда:

```text
Среда: Development
Строка подключения: Data Source=shop-dev.db
```

Вторая команда:

```text
Среда: Production
Строка подключения: Data Source=shop-prod.db
```

Третья команда:

```text
Среда: Production
Строка подключения: Data Source=override.db
```

**Проверка.** Все три строки совпали с ожидаемыми. Затем запустите весь
набор:

```bash
dotnet test Practice10.slnx
```

Ожидаемая строка:

```text
Passed!  - Failed:     0, Passed:    16, Skipped:     0, Total:    16
```

![Итоговый прогон тестов решения](assets/screenshots/4-p10/step08-tests.png)

**Скриншот.** Снимок экрана с итоговым прогоном тестов приведён выше.

**Если пошло не так.** Если все три команды печатают одну строку,
проверьте имена файлов: `appsettings.Development.json` чувствителен к
регистру. Если переменная окружения не срабатывает, используйте двойное
подчёркивание в имени: `ConnectionStrings__DefaultConnection`. Если тесты
конфигурации падают, проверьте, что временный каталог удаляется в
`Dispose`, а файлы пишутся до вызова `Build`.

## Варианты заданий

Вариант выбирается по номеру бригады:
`вариант = ((номер бригады - 1) mod 15) + 1`. Если номер бригады неизвестен
или работу выполняет один студент, возьмите
`((номер в журнале - 1) mod 15) + 1`: номера 1-15 дают сам номер,
16 - вариант 1, 17 - вариант 2 и так далее.

Каждый вариант меняет одно свойство эталонного решения; критерий приёмки -
команда, которая подтверждает изменение. Общая часть (шаги 1-8, строка
подключения) выполняется по тексту. Тесты эталона остаются основой, но если
вариант переименовал или изменил члены модели, обновите их по таблице
«Что обновить в тестах»: тогда покрасневший тест сообщит о вашей правке,
а не об ошибке конфигурации. Варианты, меняющие модель, требуют миграции
варианта (`dotnet ef migrations add VariantN`, затем
`dotnet ef database update`): без неё `MigrationTests` упадёт с
`PendingModelChangesWarning`.

Объём работ у вариантов разный: у 15 меняется одна строка `LogTo`, у 13 -
новая сущность, связь и `Include`. Оценка идёт по критерию приёмки варианта
и общим критериям, а не по числу шагов.

| Вариант | Что изменить | Критерий приёмки |
| --- | --- | --- |
| 1 | Переименуйте `Customer` в `Client`, а таблицу - в `Clients` | `sqlite3 shop.db ".tables"` показывает `Clients`; `dotnet test --filter "FullyQualifiedName~ModelTests"` зелёный после правки тестов |
| 2 | Добавьте `Product.Category` как `enum` и сохраните строкой | В `PRAGMA table_info(Products)` тип колонки `Category` - `TEXT`; в отчёте - SQL с текстовым значением |
| 3 | Храните `Order.Status` целым числом вместо строки | В `PRAGMA table_info(Orders)` тип `INTEGER`; `dotnet test --filter "FullyQualifiedName~ConversionTests"` зелёный после правки теста |
| 4 | Добавьте owned type `Phone` с `CountryCode` и `Number` | `PRAGMA table_info(Customers)` содержит `Phone_CountryCode` и `Phone_Number` |
| 5 | Сделайте `Product.Sku` длиной 8 и добавьте check constraint | Вставка артикула длиннее 8 символов завершается ошибкой SQLite; `dotnet test --filter "FullyQualifiedName~ModelTests"` зелёный после правки теста |
| 6 | Замените уникальный индекс `OrderItem` на `(OrderId, ProductId, Quantity)` | `sqlite3 shop.db "PRAGMA index_list(OrderItems);"` показывает уникальный индекс из трёх колонок; `dotnet test --filter "FullyQualifiedName~RelationshipTests"` зелёный |
| 7 | Добавьте owned type `ShippingAddress` к `Order` с именами колонок через `HasColumnName` | `PRAGMA table_info(Orders)` содержит `ShipCity`, `ShipStreet` |
| 8 | Преобразуйте `CreatedAt` в Unix-секунды через `HasConversion` с лямбдами | В `PRAGMA table_info(Orders)` тип `INTEGER`; дата после чтения совпадает |
| 9 | Добавьте `IsDeleted` и глобальный фильтр `HasQueryFilter` | Удалённый товар не виден в `context.Products`, но остаётся в таблице |
| 10 | Добавьте теневые `CreatedAt` и `UpdatedAt` с `HasDefaultValueSql` | `PRAGMA table_info(Products)` содержит обе колонки с default `CURRENT_TIMESTAMP` |
| 11 | Замените owned type `Money` на `ValueConverter` свойства `UnitPrice` к строке `"RUB 2500.00"`; тип свойства остаётся `Money` | В базе колонка `UnitPrice` типа `TEXT`, колонки `Currency` нет; `dotnet test --filter "FullyQualifiedName~ConversionTests"` зелёный после правки теста |
| 12 | Сделайте `Order.Number` генерируемым на стороне базы через `HasDefaultValueSql` | Вставка заказа без номера получает номер из базы |
| 13 | Добавьте сущность `Supplier` и связь `Product` к `Supplier` | `PRAGMA foreign_key_list(Products)` содержит `Suppliers`; `Include` возвращает поставщика |
| 14 | Вынесите строку подключения в `appsettings.Production.json` с абсолютным путём | Из `src/Practice10` команда `DOTNET_ENVIRONMENT=Production dotnet run -- --print-config` печатает этот путь |
| 15 | Понизьте уровень в `LogTo` до `Warning` в `Program.cs` | В выводе `dotnet run` нет строки `Executed DbCommand`; `dotnet test --filter "FullyQualifiedName~LoggingTests"` зелёный (тест настраивает свой `LogTo`) |

### Что обновить в тестах

Пути указаны от `solutions/practice-10/tests/Practice10.Tests`. Варианты
2, 4, 6-10 и 12-15 тестов не ломают: они добавляют свойства, сущности или
настройки, которых тесты не касаются.

| Вариант | Место | Было | Стало |
| --- | --- | --- | --- |
| 1 | `ModelTests.cs:12` | `typeof(Customer)` | `typeof(Client)` |
| 1 | `ModelTests.cs:13,21` | `nameof(Customer.Email)` | `nameof(Client.Email)` |
| 1 | `ConversionTests.cs:42` | `typeof(Customer)` | `typeof(Client)` |
| 1 | `ConversionTests.cs:43` | `nameof(Customer.Address)` | `nameof(Client.Address)` |
| 1 | `SeedingTests.cs:14,17` | `context.Customers` | `context.Clients`, если переименовали `DbSet` |
| 1 | `SeedingTests.cs:32` | `CustomerId = 1` | `ClientId = 1`, если переименовали внешний ключ |
| 1 | `MigrationTests.cs:16` | `context.Customers` | `context.Clients` |
| 1 | `RelationshipTests.cs:30` | `typeof(Customer)` | `typeof(Client)` |
| 3 | `ConversionTests.cs:16` | `Assert.Equal(typeof(string), status.GetProviderClrType());` | `Assert.Null(status.GetProviderClrType());` |
| 3 | `ConversionTests.cs:17` | `Assert.Equal(20, status.GetMaxLength());` | строку удалить |
| 5 | `ModelTests.cs:33` | `Assert.Equal(16, sku.GetMaxLength());` | `Assert.Equal(8, sku.GetMaxLength());` |
| 11 | `ConversionTests.cs:25-27` | `FindNavigation(nameof(OrderItem.UnitPrice))` и `navigation.TargetEntityType` | `FindProperty(nameof(OrderItem.UnitPrice))`; дальше работайте с самим `property` |
| 11 | `ConversionTests.cs:29-34` | проверки колонок `Amount` и `Currency` у owned type | `Assert.Equal("UnitPrice", property.GetColumnName());` и `Assert.Equal(typeof(string), property.GetProviderClrType());` |
| 11 | `SeedingTests.cs:52-53` | `UnitPrice.Amount` и `UnitPrice.Currency` | не меняются, пока свойство типа `Money`; если сделали `string UnitPrice` - `Assert.Equal("RUB 2500.00", saved.Items[0].UnitPrice);` |

Примечание к варианту 13: если внешний ключ на `Supplier` обязательный,
добавьте поставщика в `HasData` или сделайте связь необязательной, иначе
миграция не сможет заполнить `SupplierId` у трёх начальных товаров.

## Критерии оценки

| Критерий | Баллы |
| --- | --- |
| Проект собирается, `dotnet test` проходит | 20 |
| Строка подключения читается из `appsettings.json` и переопределяется окружением | 10 |
| Контекст принимает `DbContextOptions`, `OnConfiguring` отсутствует | 10 |
| Модель: обязательные поля, максимальные длины, уникальные индексы | 15 |
| Связи и `OnDelete` настроены осознанно, навигации работают | 15 |
| Преобразование `OrderStatus` и owned types `Address`, `Money` | 10 |
| `HasData`, две миграции, данные после второй миграции сохранены | 10 |
| Логирование без чувствительных данных, `EnableDetailedErrors` | 5 |
| Отчёт по варианту и ответы на контрольные вопросы | 5 |
| **Итого** | **100** |

## Контрольные вопросы

1. **Почему строку подключения хранят в конфигурации, а не в константе
   кода?**
   **Ответ.** Один и тот же код работает в разработке, тестах и на сервере,
   а значение меняется без пересборки. Константа требует правки исходника
   при каждом переезде и мешает тестам подставить временную базу.

2. **Чем `DbContextOptions` отличается от переопределения
   `OnConfiguring`?**
   **Ответ.** `DbContextOptions` приходит снаружи и описывает провайдер,
   строку подключения и логирование для конкретного экземпляра.
   `OnConfiguring` выполняется внутри класса и жёстко задаёт настройки,
   поэтому его нельзя переопределить в тесте или другой среде.

3. **Зачем в Fluent API указывают `IsRequired` и `HasMaxLength`, если EF
   Core и так создаёт колонки?**
   **Ответ.** По умолчанию строка необязательна и почти без ограничения
   длины, а `string` в C# может быть `null`. Явные правила дают `NOT NULL`,
   разумный размер, проверяемый на уровне базы, и одинаковую схему у всех
   разработчиков.

4. **Что произойдёт при удалении товара, у которого есть строки заказов,
   если для связи выбрано `DeleteBehavior.Restrict`?**
   **Ответ.** SQLite не удалит товар, пока на него ссылаются строки
   заказов; EF Core выбросит исключение при `SaveChanges`. История заказов
   сохраняется, а товар помечают неактивным вместо удаления.

5. **Почему `HasConversion<string>()` для перечисления удобнее числового
   хранения?**
   **Ответ.** В базе и в SQL видно осмысленное `Paid` вместо `1`, данные
   читаются без знания порядка констант `enum`, а добавление новой
   константы не сдвигает значения. Минус - чуть больший размер колонки.

6. **Чем owned type отличается от обычной сущности?**
   **Ответ.** У owned type нет собственного ключа и таблицы: его колонки
   лежат в таблице владельца, он загружается и удаляется вместе с ней.
   Обычная сущность имеет ключ, `DbSet` и самостоятельный жизненный цикл.

7. **Почему в этом занятии не включают `EnableSensitiveDataLogging`, и
   что изменится, если его включить?**
   **Ответ.** Он печатает значения параметров: почту, адреса, суммы. В
   учебной базе это безобидно, но привычка переносится на рабочую, где
   журнал становится источником утечки. Без него параметры видны как `?`,
   а имена параметров сохраняются, чего хватает для отладки.

## Требования к репозиторию

- Решение лежит в `solutions/practice-10`, проекты - в `src/Practice10` и
  `tests/Practice10.Tests`.
- Файлы базы `shop.db`, `shop-dev.db`, `shop-prod.db` и каталоги `bin`,
  `obj` не коммитятся.
- Тесты детерминированные: каждый использует свой временный файл SQLite и
  удаляет его после себя, внешний сервер не нужен.
- Строка подключения не содержит паролей; в учебной работе достаточно
  файла SQLite.
- Отчёт по варианту содержит команду проверки и её вывод.

## Материалы

- Лекция «Entity Framework Core. ORM для C#»: `course/chapter-04/lecture-05.md`.
- Практическая работа 15: `course/chapter-04/practice-09.md`.
- Эталон: `solutions/practice-10`.
- Документация EF Core: <https://learn.microsoft.com/ef/core/>.
- Настройка модели: <https://learn.microsoft.com/ef/core/modeling/>.
- Миграции: <https://learn.microsoft.com/ef/core/managing-schemas/migrations/>.
- Логирование EF Core: <https://learn.microsoft.com/ef/core/logging-events-diagnostics/>.
- Конфигурация .NET: <https://learn.microsoft.com/dotnet/core/extensions/configuration/>.
