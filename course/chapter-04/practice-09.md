---
id: "4-p9"
kind: practice
number: 15
title: "Подходы Code First и Database First"
hours: 2
prerequisites: ["4-l5"]
outcomes: ["ПК 1.2", "ОК 02"]
sources: []
file: "course/chapter-04/practice-09.md"
planned: false
---

# Практическая работа 15. Подходы Code First и Database First

**Тема:** Entity Framework Core: модель из кода, миграции, CRUD и
scaffold из готовой базы.
**Аудитория:** ИБ-243, специальность 09.02.07 «Информационные системы и
программирование».
**Время:** 2 часа.
**Пререквизиты:** лекция «Entity Framework Core. ORM для C#» (занятие 14,
`lecture-05.md`).
**Вариант:** номер варианта совпадает с номером бригады; таблица вариантов
находится в разделе «Варианты заданий».

## Цель работы

Научиться вести схему базы данных в двух направлениях: от C#-модели к базе
(Code First) и от готовой базы к C#-модели (Database First). Работа
формирует ПК 1.2 (разработка программного модуля по техническому заданию)
и ОК 02 (поиск и анализ информации: вы читаете сгенерированный код и
сравниваете его с ручной моделью).

В результате вы:

- создадите проект с EF Core и локальной базой SQLite;
- опишете модель `Author` и `Book` и контекст `LibraryContext`;
- создадите первую миграцию и примените её к файлу базы;
- выполните добавление, чтение, правку и удаление через `DbSet`;
- измените модель, добавите вторую миграцию и убедитесь, что данные
  сохранились;
- сгенерируете модель из готовой базы командой `dotnet ef dbcontext
  scaffold`;
- сравните сгенерированный код с ручной моделью и объясните разницу;
- решите, какой подход выбрать для нового проекта и для проекта с уже
  работающей базой.

## Что должно получиться

Дерево решения в вашей копии курса:

```text
practice09/
├── Practice09.slnx
├── src/Practice09/
│   ├── Practice09.csproj
│   ├── Program.cs
│   ├── Data/
│   │   ├── LibraryContext.cs
│   │   └── LibraryContextFactory.cs
│   ├── Migrations/
│   ├── Models/
│   │   ├── Author.cs
│   │   └── Book.cs
│   ├── Scaffolded/
│   │   ├── Author.cs
│   │   ├── Book.cs
│   │   └── LegacyContext.cs
│   └── Services/
│       └── LibraryService.cs
└── tests/Practice09.Tests/
    ├── Practice09.Tests.csproj
    ├── TestDatabase.cs
    ├── LibraryServiceTests.cs
    ├── MigrationTests.cs
    ├── ModelTests.cs
    └── ScaffoldTests.cs
```

Итоговое состояние: `dotnet test Practice09.slnx` показывает 12
пройденных тестов, в базе `library.db` лежат таблицы `Authors` и `Books`
с историей миграций, а в папке `Scaffolded` работают классы, сгенерированные
из чужой базы `legacy.db`.

## Теоретическая часть

**Code First** — подход, в котором источник правды это C#-классы. Вы
описываете модель и `DbContext`, EF Core строит по ним схему, а история
изменений хранится в миграциях. **Миграция** (migration) — это сгенерированный
класс с методами `Up` и `Down` и снимком модели: `Up` создаёт таблицы и
столбцы, `Down` откатывает изменения. Служебная таблица
`__EFMigrationsHistory` помнит, какие миграции уже применены, поэтому
команда `dotnet ef database update` применяет только новые.

**Database First** — обратное направление: база уже существует, и классы
генерируются из её схемы командой `dotnet ef dbcontext scaffold`. EF Core
читает таблицы, ключи и внешние ключи и создаёт контекст и сущности.
Сгенерированный код можно дополнить, но при повторном scaffold ручные
правки в тех же файлах пропадут.

Оба подхода используют один и тот же `DbContext`: разница только в том,
что считать источником правды на старте. Подробный разбор модели, `DbSet`,
отслеживания изменений и связей есть в лекции
[«Entity Framework Core. ORM для C#»](lecture-05.md).

## Пошаговая реализация

### Шаг 1. Создайте решение и подключите EF Core

**Зачем.** Нужен рабочий каркас из двух проектов: консольного приложения с
моделью и тестового проекта, который проверяет поведение базы. Пакет
`Microsoft.EntityFrameworkCore.Sqlite` даёт провайдер базы, а
`Microsoft.EntityFrameworkCore.Design` нужен команде `dotnet ef`, которая
создаёт миграции и генерирует код из базы.

**Выполните.** В своей копии курса создайте отдельный каталог практики и
выполните команды:

```bash
mkdir -p practice09
cd practice09
dotnet new sln -n Practice09 --format slnx
dotnet new console -o src/Practice09
dotnet new xunit -o tests/Practice09.Tests
dotnet sln add src/Practice09/Practice09.csproj
dotnet sln add tests/Practice09.Tests/Practice09.Tests.csproj
dotnet add src/Practice09 package Microsoft.EntityFrameworkCore.Sqlite \
  --version 10.0.0
dotnet add src/Practice09 package Microsoft.EntityFrameworkCore.Design \
  --version 10.0.0
dotnet tool install --global dotnet-ef
dotnet add tests/Practice09.Tests reference src/Practice09
rm tests/Practice09.Tests/UnitTest1.cs
```

В PowerShell последняя команда выглядит так:
`Remove-Item tests/Practice09.Tests/UnitTest1.cs`.

**Ожидаемый вывод.** Ключевые строки:

```text
The template "Solution File" was created successfully.
The template "Console App" was created successfully.
The template "xUnit Test Project" was created successfully.
Project `src/Practice09/Practice09.csproj` added to the solution.
Project `tests/Practice09.Tests/Practice09.Tests.csproj` added to the solution.
Reference `..\..\src\Practice09\Practice09.csproj` added to the project.
You can invoke the tool using the following command: dotnet-ef
Tool 'dotnet-ef' (version 10.x) was successfully installed.
```

Строки `info : PackageReference ...` и `Restored ...` зависят от кэша
NuGet и здесь опущены. Если `dotnet restore` пишет предупреждения
`NU1902`/`NU1903` об уязвимостях транзитивных зависимостей EF Core 10.0.0 -
это ожидаемо: версии закреплены намеренно для воспроизводимости.

**Проверка.** Убедитесь, что пакеты видит именно основной проект:

```bash
dotnet list src/Practice09 package
```

```text
Project 'Practice09' has the following package references
   [net10.0]:
   Top-level Package                           Requested   Resolved
   > Microsoft.EntityFrameworkCore.Design      10.0.0      10.0.0
   > Microsoft.EntityFrameworkCore.Sqlite      10.0.0      10.0.0
```

**Скриншот.** Не снимался: результат этого шага это список пакетов,
который вы видите в консоли; итоговый прогон тестов показан в шаге 8.

**Если пошло не так.** Ошибка `NU1301` или `Unable to load the service
index` означает, что нет доступа к nuget.org: проверьте сеть и прокси.
Если `dotnet ef` позже пишет, что не найден `Microsoft.EntityFrameworkCore.
Design`, значит, пакет добавлен не в тот проект: команда должна выполняться
для `src/Practice09`, а не для тестового. Если оболочка не находит команду
`dotnet ef`, проверьте, что `dotnet tool install --global dotnet-ef` выполнен,
а каталог инструментов (`$HOME/.dotnet/tools` на Linux,
`%USERPROFILE%\.dotnet\tools` на Windows) есть в `PATH`.

### Шаг 2. Опишите модель и контекст

**Зачем.** Code First начинается с классов. Две сущности со связью «один ко
многим» дадут две таблицы, внешний ключ и навигационные свойства. Контекст
`LibraryContext` объявляет `DbSet` и уточняет модель через Fluent API:
ограничение длины `Title` понадобится для индекса.

**Выполните.** Создайте `src/Practice09/Models/Author.cs`:

```csharp
namespace Practice09.Models;

public class Author
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public List<Book> Books { get; set; } = new();
}
```

Создайте `src/Practice09/Models/Book.cs`:

```csharp
namespace Practice09.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public int Year { get; set; }
    public int AuthorId { get; set; }
    public Author Author { get; set; } = null!;
}
```

Создайте `src/Practice09/Data/LibraryContext.cs`:

```csharp
using Microsoft.EntityFrameworkCore;
using Practice09.Models;

namespace Practice09.Data;

public class LibraryContext : DbContext
{
    public LibraryContext(DbContextOptions<LibraryContext> options)
        : base(options)
    {
    }

    public DbSet<Book> Books => Set<Book>();
    public DbSet<Author> Authors => Set<Author>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Book>()
            .Property(book => book.Title)
            .HasMaxLength(200)
            .IsRequired();
        model.Entity<Book>()
            .HasIndex(book => book.Title);
    }
}
```

Замените `src/Practice09/Program.cs` проверкой модели:

```csharp
using Microsoft.EntityFrameworkCore;
using Practice09.Data;
using Practice09.Models;

DbContextOptions<LibraryContext> options =
    new DbContextOptionsBuilder<LibraryContext>()
        .UseSqlite("Data Source=library.db")
        .Options;
using LibraryContext context = new(options);

Console.WriteLine(
    $"сущностей в модели: {context.Model.GetEntityTypes().Count()}");
foreach (var entity in context.Model.GetEntityTypes())
{
    Console.WriteLine($"{entity.ClrType.Name} → {entity.GetTableName()}");
}

var title = context.Model
    .FindEntityType(typeof(Book))!
    .FindProperty(nameof(Book.Title))!;
Console.WriteLine(
    $"Title: обязательное={!title.IsNullable}, " +
    $"максимум={title.GetMaxLength()}");
```

**Ожидаемый вывод.**

```text
сущностей в модели: 2
Author → Authors
Book → Books
Title: обязательное=True, максимум=200
```

**Проверка.** Запустите `dotnet run --project src/Practice09`. Модель знает
ровно две сущности, имена таблиц взяты из свойств `DbSet`, а `Title`
получил ограничение 200 из `OnModelCreating`, а не из атрибутов.

**Скриншот.** Не снимался: четыре строки вывода полностью приведены выше;
визуальный итог практики показан в шаге 8.

**Если пошло не так.** Ошибка `CS0246: не найден тип Book` означает, что
проект не видит пространство имён `Practice09.Models`: проверьте
`namespace` в файлах и то, что они лежат внутри `src/Practice09`. Если
`GetMaxLength()` вернул `null`, вызов `HasMaxLength(200)` потерялся или
находится в другом контексте.

### Шаг 3. Создайте первую миграцию и базу

**Зачем.** `dotnet ef` не запускает `Program.cs`: он создаёт контекст на
этапе проектирования. Фабрика `IDesignTimeDbContextFactory` объясняет
команде, к какой базе подключаться, а миграция фиксирует текущую модель
как `CREATE TABLE`.

**Выполните.** Создайте
`src/Practice09/Data/LibraryContextFactory.cs`:

```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Practice09.Data;

public sealed class LibraryContextFactory
    : IDesignTimeDbContextFactory<LibraryContext>
{
    public LibraryContext CreateDbContext(string[] args)
    {
        DbContextOptionsBuilder<LibraryContext> builder = new();
        builder.UseSqlite("Data Source=library.db");
        return new LibraryContext(builder.Options);
    }
}
```

Перейдите в каталог проекта и создайте миграцию, затем примените её:

```bash
cd src/Practice09
dotnet ef migrations add InitialCreate
dotnet ef database update
sqlite3 library.db ".tables"
sqlite3 library.db "SELECT * FROM __EFMigrationsHistory;"
```

**Ожидаемый вывод.** Фрагмент вывода `migrations add`:

```text
Build started...
Build succeeded.
Done. To undo this action, use 'ef migrations remove'
```

Фрагмент вывода `database update`:

```text
Build started...
Build succeeded.
Applying migration '20261212045942_InitialCreate'.
Done.
```

```text
Authors                __EFMigrationsHistory
Books                  __EFMigrationsLock
```

```text
20261212045942_InitialCreate|10.0.0
```

Метка времени в имени миграции зависит от момента запуска: у вас она будет
другой. Строка `Acquiring an exclusive lock ...` перед применением тоже
может появляться: EF Core берёт блокировку, чтобы две миграции не
применились одновременно.

**Проверка.** `sqlite3 library.db ".schema Books"` показывает столбцы
`Id`, `Title`, `Year`, `AuthorId`, внешний ключ и индекс по `Title`.
Таблица `__EFMigrationsHistory` содержит одну строку: миграция применена.

**Скриншот.**

![Таблицы library.db и история применённых миграций](assets/screenshots/4-p9/step03-migrations.png)

На снимке видно: в базе есть `Authors`, `Books` и `__EFMigrationsHistory`,
а в истории лежит одна запись `InitialCreate`.

**Если пошло не так.** Сообщение `Unable to create a 'DbContext' of type
'LibraryContext'` означает, что фабрики нет или она возвращает контекст
без настроенного провайдера. Ошибка `no such table: Books` при запросе
значит, что `database update` не выполнился: миграция создана, но к базе
не применена.

### Шаг 4. Выполните CRUD через DbSet

**Зачем.** `DbSet` и `SaveChanges` дают четыре операции без единой строки
SQL: добавление, чтение, правку и удаление. Сервис `LibraryService`
прячет работу с контекстом за понятными методами, а тесты проверяют каждую
операцию на отдельной базе в памяти.

**Выполните.** Вернитесь в корень решения и создайте
`src/Practice09/Services/LibraryService.cs`:

```bash
cd ../..
```

```csharp
using Microsoft.EntityFrameworkCore;
using Practice09.Data;
using Practice09.Models;

namespace Practice09.Services;

public sealed class LibraryService
{
    private readonly LibraryContext context;

    public LibraryService(LibraryContext context)
    {
        this.context = context;
    }

    public Author AddAuthor(string name)
    {
        Author author = new() { Name = name };
        context.Authors.Add(author);
        context.SaveChanges();
        return author;
    }

    public Book AddBook(int authorId, string title, int year)
    {
        Book book = new()
        {
            AuthorId = authorId,
            Title = title,
            Year = year,
        };
        context.Books.Add(book);
        context.SaveChanges();
        return book;
    }

    public List<Book> GetBooksByAuthor(int authorId)
    {
        return context.Books
            .Where(book => book.AuthorId == authorId)
            .OrderBy(book => book.Year)
            .ToList();
    }

    public bool UpdateBookTitle(int bookId, string title)
    {
        Book? book = context.Books.Find(bookId);
        if (book is null)
        {
            return false;
        }

        book.Title = title;
        context.SaveChanges();
        return true;
    }

    public bool DeleteBook(int bookId)
    {
        Book? book = context.Books.Find(bookId);
        if (book is null)
        {
            return false;
        }

        context.Books.Remove(book);
        context.SaveChanges();
        return true;
    }

    public List<string> GetCatalog()
    {
        return context.Books
            .Include(book => book.Author)
            .OrderBy(book => book.Year)
            .Select(book => $"{book.Year}: {book.Title} — {book.Author.Name}")
            .ToList();
    }
}
```

Замените `Program.cs` демонстрацией: она каждый раз начинает с чистой базы
`crud.db`.

```csharp
using Microsoft.EntityFrameworkCore;
using Practice09.Data;
using Practice09.Models;
using Practice09.Services;

const string path = "crud.db";
if (File.Exists(path))
{
    File.Delete(path);
}

DbContextOptions<LibraryContext> options =
    new DbContextOptionsBuilder<LibraryContext>()
        .UseSqlite($"Data Source={path}")
        .Options;
using LibraryContext context = new(options);
context.Database.Migrate();

LibraryService service = new(context);
Author author = service.AddAuthor("Толстой");
service.AddBook(author.Id, "Война и мир", 1869);
service.AddBook(author.Id, "Анна Каренина", 1878);
Console.WriteLine("после добавления:");
foreach (string line in service.GetCatalog())
{
    Console.WriteLine($"  {line}");
}

Book book = context.Books.OrderBy(item => item.Id).First();
service.UpdateBookTitle(book.Id, "Война и мир (изд. 2)");
Book last = context.Books.OrderBy(item => item.Id).Last();
service.DeleteBook(last.Id);
Console.WriteLine("после правки и удаления:");
foreach (string line in service.GetCatalog())
{
    Console.WriteLine($"  {line}");
}
```

Создайте `tests/Practice09.Tests/TestDatabase.cs`:

```csharp
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Practice09.Data;

namespace Practice09.Tests;

/// <summary>
/// Одна база SQLite в памяти на тест: соединение открыто, пока жив объект,
/// поэтому схема и данные не исчезают между командами.
/// </summary>
public sealed class TestDatabase : IDisposable
{
    public SqliteConnection Connection { get; }

    public TestDatabase()
    {
        Connection = new SqliteConnection("Data Source=:memory:");
        Connection.Open();
    }

    public LibraryContext CreateContext()
    {
        DbContextOptions<LibraryContext> options =
            new DbContextOptionsBuilder<LibraryContext>()
                .UseSqlite(Connection)
                .Options;
        return new LibraryContext(options);
    }

    public void Execute(string sql)
    {
        using SqliteCommand command = Connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }

    public List<string> ColumnNames(string table)
    {
        using SqliteCommand command = Connection.CreateCommand();
        command.CommandText = $"PRAGMA table_info(\"{table}\");";
        using SqliteDataReader reader = command.ExecuteReader();
        List<string> names = new();
        while (reader.Read())
        {
            names.Add(reader.GetString(1));
        }

        return names;
    }

    public void Dispose()
    {
        Connection.Dispose();
    }
}
```

Создайте `tests/Practice09.Tests/LibraryServiceTests.cs`:

```csharp
using Microsoft.EntityFrameworkCore;
using Practice09.Data;
using Practice09.Models;
using Practice09.Services;

namespace Practice09.Tests;

public class LibraryServiceTests
{
    private static LibraryContext CreateMigrated(TestDatabase db)
    {
        LibraryContext context = db.CreateContext();
        context.Database.Migrate();
        return context;
    }

    [Fact]
    public void AddAuthorWithBooks_SavesAllRows()
    {
        using TestDatabase db = new();
        using LibraryContext context = CreateMigrated(db);
        LibraryService service = new(context);

        Author author = service.AddAuthor("Толстой");
        service.AddBook(author.Id, "Война и мир", 1869);
        service.AddBook(author.Id, "Анна Каренина", 1878);

        Assert.Equal(1, context.Authors.Count());
        Assert.Equal(2, context.Books.Count());
    }

    [Fact]
    public void GetBooksByAuthor_ReturnsOnlyItsBooks()
    {
        using TestDatabase db = new();
        using LibraryContext context = CreateMigrated(db);
        LibraryService service = new(context);

        Author tolstoy = service.AddAuthor("Толстой");
        Author pushkin = service.AddAuthor("Пушкин");
        service.AddBook(tolstoy.Id, "Война и мир", 1869);
        service.AddBook(tolstoy.Id, "Анна Каренина", 1878);
        service.AddBook(pushkin.Id, "Евгений Онегин", 1833);

        List<Book> books = service.GetBooksByAuthor(tolstoy.Id);

        Assert.Equal(
            new[] { "Война и мир", "Анна Каренина" },
            books.Select(book => book.Title).ToArray());
    }

    [Fact]
    public void UpdateBookTitle_ChangesStoredValue()
    {
        using TestDatabase db = new();
        using LibraryContext context = CreateMigrated(db);
        LibraryService service = new(context);
        Author author = service.AddAuthor("Толстой");
        Book book = service.AddBook(author.Id, "Война и мир", 1869);

        bool updated = service.UpdateBookTitle(book.Id, "Война и мир (т. 1)");

        Assert.True(updated);
        Assert.Equal(
            "Война и мир (т. 1)",
            context.Books.Single(item => item.Id == book.Id).Title);
    }

    [Fact]
    public void DeleteBook_RemovesRow()
    {
        using TestDatabase db = new();
        using LibraryContext context = CreateMigrated(db);
        LibraryService service = new(context);
        Author author = service.AddAuthor("Толстой");
        Book book = service.AddBook(author.Id, "Война и мир", 1869);

        bool deleted = service.DeleteBook(book.Id);

        Assert.True(deleted);
        Assert.Empty(context.Books);
        Assert.Single(context.Authors);
    }
}
```

**Ожидаемый вывод.** Прогон программы:

```text
после добавления:
  1869: Война и мир — Толстой
  1878: Анна Каренина — Толстой
после правки и удаления:
  1869: Война и мир (изд. 2) — Толстой
```

**Проверка.** Запустите тесты шага:

```bash
dotnet test --nologo --filter "FullyQualifiedName~LibraryServiceTests"
```

```text
Passed!  - Failed:     0, Passed:     4, Skipped:     0, Total:     4
```

**Скриншот.** Не снимался: четыре теста подтверждает вывод
`dotnet test`; полный прогон решения показан в шаге 8.

**Если пошло не так.** Ошибка `SQLite Error 1: 'no such table: Books'`
означает, что тест обращается к базе до `Database.Migrate()` или
соединение закрылось раньше времени: `:memory:` живёт, пока открыт
`SqliteConnection`. Если `UpdateBookTitle` вернул `false`, проверьте, что
книга сохранена до вызова: `Find` ищет по первичному ключу.

### Шаг 5. Измените модель и создайте вторую миграцию

**Зачем.** Модель развивается, и схема должна догонять её без потери
данных. Вторая миграция покажет, как EF Core сравнивает модель со
снимком и создаёт только разницу: один новый столбец.

**Выполните.** Добавьте в `Book` необязательное свойство:

```csharp
public string? Isbn { get; set; }
```

Обновите `AddBook` в сервисе, чтобы ISBN можно было передать:

```csharp
public Book AddBook(
    int authorId, string title, int year, string? isbn = null)
{
    Book book = new()
    {
        AuthorId = authorId,
        Title = title,
        Year = year,
        Isbn = isbn,
    };
    context.Books.Add(book);
    context.SaveChanges();
    return book;
}
```

Теперь вставьте в `library.db` строку старой схемой, создайте миграцию и
примените её:

```bash
cd src/Practice09
sqlite3 library.db <<'SQL'
INSERT INTO Authors (Name) VALUES ('Толстой');
INSERT INTO Books (Title, Year, AuthorId)
VALUES ('Война и мир', 1869, (SELECT Id FROM Authors WHERE Name = 'Толстой'));
SQL
dotnet ef migrations add AddIsbn
dotnet ef database update
sqlite3 library.db "PRAGMA table_info(Books);"
sqlite3 library.db "SELECT Title, Isbn FROM Books;"
```

**Ожидаемый вывод.** Фрагмент `migrations add`:

```text
Build started...
Build succeeded.
Done. To undo this action, use 'ef migrations remove'
```

Фрагмент `database update`:

```text
Build started...
Build succeeded.
Applying migration '20261212045954_AddIsbn'.
Done.
```

```text
0|Id|INTEGER|1||1
1|Title|TEXT|1||0
2|Year|INTEGER|1||0
3|AuthorId|INTEGER|1||0
4|Isbn|TEXT|0||0
```

```text
Война и мир|
```

Последняя строка важна: у старой записи `Isbn` пустой, но сама книга и её
название сохранились. `ALTER TABLE ADD COLUMN` не пересоздаёт таблицу.

**Проверка.** Добавьте `tests/Practice09.Tests/MigrationTests.cs` и
запустите только их:

```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Practice09.Data;
using Practice09.Models;

namespace Practice09.Tests;

public class MigrationTests
{
    [Fact]
    public void Migrate_AppliesBothMigrations()
    {
        using TestDatabase db = new();
        using LibraryContext context = db.CreateContext();

        context.Database.Migrate();

        List<string> applied = context.Database
            .GetAppliedMigrations()
            .ToList();
        Assert.Equal(2, applied.Count);
        Assert.Contains(applied, id => id.EndsWith("_InitialCreate"));
        Assert.Contains(applied, id => id.EndsWith("_AddIsbn"));
    }

    [Fact]
    public void Migrate_AddsIsbnColumn()
    {
        using TestDatabase db = new();
        using LibraryContext context = db.CreateContext();

        context.Database.Migrate();

        List<string> columns = db.ColumnNames("Books");
        Assert.Contains("Id", columns);
        Assert.Contains("Title", columns);
        Assert.Contains("Year", columns);
        Assert.Contains("Isbn", columns);
    }

    [Fact]
    public void AddIsbn_KeepsExistingRows()
    {
        using TestDatabase db = new();
        using LibraryContext context = db.CreateContext();
        string first = context.Database.GetMigrations().First();
        context.GetService<IMigrator>().Migrate(first);
        db.Execute(
            "INSERT INTO Authors (Name) VALUES ('Толстой');");
        db.Execute(
            "INSERT INTO Books (Title, Year, AuthorId) " +
            "VALUES ('Война и мир', 1869, 1);");

        context.Database.Migrate();

        using LibraryContext after = db.CreateContext();
        Book book = Assert.Single(after.Books);
        Assert.Equal("Война и мир", book.Title);
        Assert.Null(book.Isbn);
    }
}
```

```bash
cd ../..
dotnet test --nologo --filter "FullyQualifiedName~MigrationTests"
```

```text
Passed!  - Failed:     0, Passed:     3, Skipped:     0, Total:     3
```

Третий тест применяет только первую миграцию, вставляет строку старым
набором столбцов, затем применяет вторую и проверяет, что запись жива.

**Скриншот.**

![Столбец Isbn добавлен, старая строка сохранилась](assets/screenshots/4-p9/step05-isbn.png)

На снимке видно: `PRAGMA table_info(Books)` содержит `Isbn` последним
столбцом, а запрос `SELECT Title, Isbn` возвращает книгу с пустым ISBN.

**Если пошло не так.** Если `migrations add AddIsbn` создал пустую
миграцию, значит, EF Core не увидел изменение модели: проверьте, что
свойство добавлено в класс `Book`, а не в другой класс. Ошибка
`no such column: Isbn` при запросе означает, что миграция создана, но не
применена: выполните `dotnet ef database update`. Команда `dotnet ef`
должна запускаться из `src/Practice09`, иначе она создаст `library.db`
в другом каталоге.

### Шаг 6. Сгенерируйте модель из готовой базы

**Зачем.** Частая рабочая ситуация: база уже живёт на сервере, а приложение
только пишется. Вместо ручного переписывания схемы вы просите EF Core
сгенерировать контекст и сущности из базы, а потом работаете с ними как с
обычными классами.

**Выполните.** Создайте «чужую» базу `legacy.db` с другой схемой:

```bash
cd src/Practice09
sqlite3 legacy.db <<'SQL'
CREATE TABLE Authors (
    AuthorId INTEGER PRIMARY KEY AUTOINCREMENT,
    FullName TEXT NOT NULL
);
CREATE TABLE Books (
    BookId INTEGER PRIMARY KEY AUTOINCREMENT,
    AuthorId INTEGER NOT NULL REFERENCES Authors (AuthorId),
    Title TEXT NOT NULL,
    PublishedYear INTEGER NOT NULL
);
INSERT INTO Authors (FullName) VALUES ('Толстой');
INSERT INTO Books (AuthorId, Title, PublishedYear)
VALUES (1, 'Война и мир', 1869), (1, 'Анна Каренина', 1878);
SQL
```

Сгенерируйте контекст:

```bash
dotnet ef dbcontext scaffold "Data Source=legacy.db" \
  Microsoft.EntityFrameworkCore.Sqlite \
  --output-dir Scaffolded --context LegacyContext --no-onconfiguring
```

**Ожидаемый вывод.** Команда печатает только сборку, файлы появляются
молча:

```text
Build started...
Build succeeded.
```

```text
Author.cs
Book.cs
LegacyContext.cs
```

**Проверка.** Откройте `src/Practice09/Scaffolded/LegacyContext.cs`. В нём
две сущности `DbSet`, а связь описана в `OnModelCreating`:

```csharp
modelBuilder.Entity<Book>(entity =>
{
    entity.HasOne(d => d.Author).WithMany(p => p.Books)
        .HasForeignKey(d => d.AuthorId)
        .OnDelete(DeleteBehavior.ClientSetNull);
});
```

```csharp
public partial class Book
{
    public int BookId { get; set; }
    public int AuthorId { get; set; }
    public string Title { get; set; } = null!;
    public int PublishedYear { get; set; }
    public virtual Author Author { get; set; } = null!;
}
```

**Скриншот.** Не снимался: результат шага это файлы, а не вывод консоли;
их сравнение показано в шаге 7.

**Если пошло не так.** Сообщение `More than one DbContext was found`
появится на следующих командах `dotnet ef`: после scaffold в проекте два
контекста, и нужно указывать `--context LibraryContext` или
`--context LegacyContext`. Если scaffold сгенерировал пустой контекст,
проверьте строку подключения: файл `legacy.db` должен существовать в том
каталоге, откуда вы запускаете команду.

### Шаг 7. Сравните сгенерированный код с ручной моделью

**Зачем.** Два контекста описывают почти одни и те же данные, но называют
их по-разному. Сравнение показывает главное: Code First идёт от имён
разработчика, Database First идёт от имён базы, и это различие остаётся в
коде навсегда, пока вы его не переименуете.

**Выполните.** Вернитесь в корень решения:

```bash
cd ../..
```

Дополните `TestDatabase`: добавьте `using
Practice09.Scaffolded;` и метод:

```csharp
public LegacyContext CreateLegacyContext()
{
    DbContextOptions<LegacyContext> options =
        new DbContextOptionsBuilder<LegacyContext>()
            .UseSqlite(Connection)
            .Options;
    return new LegacyContext(options);
}
```

Создайте `tests/Practice09.Tests/ScaffoldTests.cs`:

```csharp
using Microsoft.EntityFrameworkCore;
using Practice09.Data;
using Practice09.Scaffolded;
using LegacyBook = Practice09.Scaffolded.Book;

namespace Practice09.Tests;

public class ScaffoldTests
{
    private static void CreateLegacySchema(TestDatabase db)
    {
        db.Execute(
            """
            CREATE TABLE Authors (
                AuthorId INTEGER PRIMARY KEY AUTOINCREMENT,
                FullName TEXT NOT NULL
            );
            CREATE TABLE Books (
                BookId INTEGER PRIMARY KEY AUTOINCREMENT,
                AuthorId INTEGER NOT NULL REFERENCES Authors (AuthorId),
                Title TEXT NOT NULL,
                PublishedYear INTEGER NOT NULL
            );
            INSERT INTO Authors (FullName) VALUES ('Толстой');
            INSERT INTO Books (AuthorId, Title, PublishedYear)
            VALUES (1, 'Война и мир', 1869);
            """);
    }

    [Fact]
    public void LegacyContext_ReadsScaffoldedTables()
    {
        using TestDatabase db = new();
        CreateLegacySchema(db);
        using LegacyContext context = db.CreateLegacyContext();

        Assert.Equal("Толстой", Assert.Single(context.Authors).FullName);
        Assert.Equal(1869, Assert.Single(context.Books).PublishedYear);
    }

    [Fact]
    public void LegacyContext_LoadsNavigationProperty()
    {
        using TestDatabase db = new();
        CreateLegacySchema(db);
        using LegacyContext context = db.CreateLegacyContext();

        LegacyBook book = context.Books
            .Include(item => item.Author)
            .Single();

        Assert.Equal("Толстой", book.Author.FullName);
    }

    [Fact]
    public void Models_UseDifferentNamesForSameData()
    {
        using TestDatabase db = new();
        using LibraryContext manual = db.CreateContext();
        using LegacyContext scaffolded = db.CreateLegacyContext();

        string[] manualNames = manual.Model
            .FindEntityType(typeof(Practice09.Models.Book))!
            .GetProperties()
            .Select(property => property.Name)
            .ToArray();
        string[] scaffoldedNames = scaffolded.Model
            .FindEntityType(typeof(LegacyBook))!
            .GetProperties()
            .Select(property => property.Name)
            .ToArray();

        Assert.Contains("Id", manualNames);
        Assert.Contains("Year", manualNames);
        Assert.Contains("BookId", scaffoldedNames);
        Assert.Contains("PublishedYear", scaffoldedNames);
        Assert.DoesNotContain("PublishedYear", manualNames);
    }
}
```

Создайте `tests/Practice09.Tests/ModelTests.cs`:

```csharp
using Microsoft.EntityFrameworkCore;
using Practice09.Data;
using Practice09.Models;

namespace Practice09.Tests;

public class ModelTests
{
    [Fact]
    public void Model_TitleIsRequiredAndLimited()
    {
        using TestDatabase db = new();
        using LibraryContext context = db.CreateContext();

        var title = context.Model
            .FindEntityType(typeof(Book))!
            .FindProperty(nameof(Book.Title))!;

        Assert.True(title.IsNullable is false);
        Assert.Equal(200, title.GetMaxLength());
    }

    [Fact]
    public void Model_HasIndexOnTitle()
    {
        using TestDatabase db = new();
        using LibraryContext context = db.CreateContext();

        var indexes = context.Model
            .FindEntityType(typeof(Book))!
            .GetIndexes()
            .Select(index => index.Properties.Single().Name)
            .ToArray();

        Assert.Contains(nameof(Book.Title), indexes);
        Assert.Contains(nameof(Book.AuthorId), indexes);
    }
}
```

**Ожидаемый вывод.** Прогон новых тестов:

```bash
dotnet test --nologo \
  --filter "FullyQualifiedName~ScaffoldTests|FullyQualifiedName~ModelTests"
```

```text
Passed!  - Failed:     0, Passed:     5, Skipped:     0, Total:     5
```

**Проверка.** Пять тестов покрывают три обещания: scaffold-контекст
читает таблицы, подгружает навигационное свойство через `Include`, а
метаданные двух моделей действительно расходятся по именам. Если тест
`Models_UseDifferentNamesForSameData` проходит, значит, вы работаете
именно с двумя разными описаниями одной предметной области.

Сравните модели по таблице:

| Что | Ручная модель | Scaffold |
|-----|---------------|----------|
| Ключ книги | `Id` | `BookId` |
| Ключ автора | `Id` | `AuthorId` |
| Имя автора | `Name` | `FullName` |
| Год | `Year` | `PublishedYear` |
| Классы | обычные | `partial`, коллекции `virtual` |
| Настройка связи | соглашения | `OnModelCreating` из базы |
| Ограничение длины | `HasMaxLength(200)` | нет, в SQLite его неоткуда взять |
| Источник правды | C#-классы | схема базы |

**Скриншот.**

![Тесты ScaffoldTests: сгенерированный контекст читает legacy-базу](assets/screenshots/4-p9/step07-scaffold.png)

На снимке видно: три теста прошли, значит, scaffold-контекст читает
таблицы, подгружает навигационное свойство и действительно отличается от
ручной модели по именам.

**Если пошло не так.** Ошибка `CS0104: Book is an ambiguous reference`
означает, что в файле видны два класса `Book`: используйте псевдоним
`using LegacyBook = Practice09.Scaffolded.Book;`. Если
`LegacyContext_ReadsScaffoldedTables` падает с `no such table`, значит,
`CreateLegacySchema` создал таблицы в другом соединении: контекст должен
получать то же `Connection`, что и тестовая база.

### Шаг 8. Итог: выберите подход

**Зачем.** Инструменты освоены, осталось решение. На работе выбор диктует
не вкус, а исходная точка: есть ли уже база и кто её владелец.

**Выполните.** Из корня решения прогоните все тесты:

```bash
dotnet test --nologo
```

Сравните подходы:

| Вопрос | Code First | Database First |
|--------|------------|----------------|
| Что есть в начале | C#-модель | готовая база |
| Кто меняет схему | миграции из кода | база, затем повторный scaffold |
| История изменений | `Migrations/` и `__EFMigrationsHistory` | внешние средства базы |
| Ручные правки модели | основные | теряются при повторной генерации |
| Когда выбирать | новый проект | интеграция с существующей базой |
| Риск | разойтись с реальной базой | разойтись со своей моделью |

Запишите выбор в `practice09/README.md`: для каждого из двух случаев,
нового проекта и проекта с работающей базой, укажите подход и одно
предложение причины.

**Ожидаемый вывод.**

```text
Passed!  - Failed:     0, Passed:    12, Skipped:     0, Total:    12
```

**Проверка.** Четыре набора тестов вместе дают 12 зелёных тестов:
`LibraryServiceTests` (4), `MigrationTests` (3), `ScaffoldTests` (3),
`ModelTests` (2). В `src/Practice09/Migrations` две миграции, в
`src/Practice09/Scaffolded` три сгенерированных файла.

**Скриншот.**

![Полный прогон: 12 тестов прошли](assets/screenshots/4-p9/step08-final.png)

**Если пошло не так.** Если тестов меньше 12, часть файлов не попала в
тестовый проект: проверьте `dotnet test --list-tests` и имена классов.
Если `dotnet test` из корня не находит решение, убедитесь, что вы в
каталоге `practice09` и что файл называется `Practice09.slnx`.

## Варианты заданий

Номер варианта совпадает с номером бригады. Контракт общий: структура
решения и шаги те же, меняются предметная область, имена сущностей,
данные и добавляемое поле. В каждом варианте:

- замените `Author` и `Book` на указанные сущности, сохранив связь «один
  ко многим»;
- наполните базу данными варианта и обновите ожидаемые значения в тестах;
- вторую миграцию назовите по добавляемому полю;
- для Database First создайте `legacy.db` с таблицами варианта и
  сгенерируйте контекст командой scaffold;
- приёмочный критерий проверяется командой `dotnet test` и запросом из
  варианта.

| № | Данные | Приёмочный критерий | Контекст |
|---|--------|---------------------|----------|
| 1 | Автор `Толстой`, книги `Война и мир` 1869 и `Анна Каренина` 1878; поле `Isbn` | 2 книги, каталог по году, `Isbn` пустой у старых строк | Библиотека |
| 2 | Категория `Инструменты`, товары `Дрель` 3200 и `Шуруповёрт` 5400; поле `Sku` | 2 товара, сумма цен 8600 | Склад |
| 3 | Клиент `Иванов`, заказы `Ноутбук` 45000 и `Мышь` 1500; поле `TrackNumber` | 2 заказа, максимальная сумма 45000 | Интернет-магазин |
| 4 | Группа `ИБ-243`, студенты `Анна` 4.5 и `Борис` 3.8; поле `Email` | 2 студента, средний балл 4.15 | Деканат |
| 5 | Маршрут `Москва`, рейсы `СПб` 650 и `Казань` 820; поле `Gate` | 2 рейса, сумма длительности 1470 | Аэропорт |
| 6 | Команда `Спартак`, игроки `Вратарь` 1 и `Нападающий` 9; поле `Goals` | 2 игрока, сумма голов 10 | Спортклуб |
| 7 | Склад `Центральный`, детали `Болт` 12 и `Гайка` 30; поле `Article` | 2 детали, общее количество 42 | Завод |
| 8 | Врач `Петрова`, приёмы `Осмотр` 30 и `Консультация` 45; поле `Cabinet` | 2 приёма, сумма минут 75 | Поликлиника |
| 9 | Курс `C#`, уроки `Основы` 2 и `EF Core` 3; поле `VideoUrl` | 2 урока, сумма часов 5 | Онлайн-школа |
| 10 | Ресторан `Восток`, блюда `Суп` 320 и `Плов` 480; поле `Calories` | 2 блюда, сумма цен 800 | Кафе |
| 11 | Гараж `Север`, автомобили `Лада` 2015 и `КамАЗ` 2020; поле `Vin` | 2 автомобиля, самый новый 2020 | Автопарк |
| 12 | Отель `Южный`, номера `Стандарт` 2500 и `Люкс` 5600; поле `Floor` | 2 номера, сумма цен 8100 | Гостиница |
| 13 | Банк `Сбер`, счета `Зарплатный` 120000 и `Накопительный` 80000; поле `Iban` | 2 счёта, общий баланс 200000 | Банк |
| 14 | Театр `Драма`, спектакли `Гамлет` 160 и `Вишнёвый сад` 140; поле `AgeLimit` | 2 спектакля, сумма минут 300 | Театр |
| 15 | Лаборатория `Химия`, опыты `Опыт A` 5 и `Опыт B` 7; поле `Reagent` | 2 опыта, сумма проб 12 | Наука |

Например, для варианта 5: сущности `Route` и `Flight`, добавляемое поле
`Gate`, в `legacy.db` столбцы `RouteId` и `FlightId`, ожидаемая сумма
длительности 1470. Эталон проверен на предметной области варианта 1
(библиотека): после выбора варианта обновите константы в коде и ожидаемые
значения в тестах.

## Критерии оценки

| Критерий | Баллы |
|----------|-------|
| Решение создано, EF Core и SQLite подключены, тестовый проект ссылается на основной | 10 |
| Шаг 2: модель, `LibraryContext`, 2 сущности и ограничение `Title` | 10 |
| Шаг 3: миграция `InitialCreate` применена, в базе таблицы и история | 12 |
| Шаг 4: CRUD через `DbSet`, 4 теста `LibraryServiceTests` зелёные | 13 |
| Шаг 5: миграция `AddIsbn`, столбец добавлен, старая строка сохранилась | 15 |
| Шаг 6: `legacy.db` создана, scaffold выдал контекст и две сущности | 15 |
| Шаг 7: сравнение моделей, 5 тестов `ScaffoldTests` и `ModelTests` зелёные | 10 |
| Шаг 8: полный прогон 12 тестов, выбор подхода обоснован в README | 5 |
| Вариант выполнен по своим данным, приёмочный критерий соблюдён | 5 |
| Отчёт и скриншоты приложены, даны ответы на контрольные вопросы | 5 |

Максимум за работу — 100 баллов.

## Контрольные вопросы

1. Чем Code First отличается от Database First и что в каждом подходе
   является источником правды?
2. Зачем нужна таблица `__EFMigrationsHistory` и что произойдёт, если
   применить миграцию к базе без неё?
3. Почему `dotnet ef` не запускает `Program.cs` и зачем нужен
   `IDesignTimeDbContextFactory`?
4. Чем миграция отличается от `EnsureCreated` и когда используют каждый
   вариант?
5. Что именно генерирует `dotnet ef dbcontext scaffold` и почему его
   классы помечены `partial`?
6. Почему после scaffold команды `dotnet ef` требуют `--context`?
7. Как выбрать подход для нового проекта и для проекта с уже работающей
   базой?

## Ответы на контрольные вопросы

1. В Code First источник правды это C#-классы: схема строится из модели
   миграциями. В Database First источник правды это база: классы
   генерируются из неё командой scaffold.
2. Таблица хранит имена применённых миграций. EF Core сравнивает их с
   набором миграций в сборке и применяет только новые. Если истории нет,
   `database update` попытается применить все миграции заново и упадёт на
   уже существующих таблицах.
3. Команда создаёт контекст для проектирования, не выполняя точку входа
   приложения. Фабрика `IDesignTimeDbContextFactory` сообщает строку
   подключения и провайдер, иначе EF Core не знает, к какой базе
   подключаться.
4. `EnsureCreated` создаёт схему один раз и не ведёт истории; миграции
   хранят историю и умеют обновлять существующую базу. `EnsureCreated`
   подходит для тестов и учебных примеров, миграции для сопровождения.
5. Scaffold генерирует `DbContext`, классы сущностей и настройку модели
   из таблиц, ключей и внешних ключей базы. Классы помечены `partial`,
   чтобы вы могли дописать свои методы в отдельном файле, не теряя
   сгенерированный код при повторном запуске.
6. В проекте два класса, наследующих `DbContext`: `LibraryContext` и
   `LegacyContext`. EF Core не может выбрать один за вас и просит указать
   контекст явно.
7. Для нового проекта берите Code First: модель под вашим контролем, а
   миграции фиксируют каждое изменение. Для проекта с работающей базой
   начинайте с Database First: scaffold сэкономит дни ручного
   переписывания схемы.

## Требования к репозиторию

- Каталог `practice09` с файлом `Practice09.slnx` и проектами
  `src/Practice09` и `tests/Practice09.Tests`.
- Две миграции в `src/Practice09/Migrations` и сгенерированные файлы в
  `src/Practice09/Scaffolded`.
- `dotnet test Practice09.slnx` из каталога `practice09` завершается
  успешно, 12 тестов зелёные.
- Скриншоты прогонов приложены к отчёту.
- В `README.md` указаны номер варианта, выбранный подход для двух
  ситуаций и фактический прогон с вашими данными.

## Материалы

- [Лекция «Entity Framework Core. ORM для C#» (занятие 14)](lecture-05.md)
- [Эталон решения `solutions/practice-09`](../../solutions/practice-09)
- [Миграции в EF Core](https://learn.microsoft.com/ru-ru/ef/core/managing-schemas/migrations/)
- [Обратная разработка модели из базы](https://learn.microsoft.com/ru-ru/ef/core/managing-schemas/scaffolding/)
- [Настройка DbContext](https://learn.microsoft.com/ru-ru/ef/core/dbcontext-configuration/)
- [Провайдер SQLite](https://learn.microsoft.com/ru-ru/ef/core/providers/sqlite/)
