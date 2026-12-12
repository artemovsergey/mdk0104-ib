---
id: "4-p11"
kind: practice
number: 17
title: "Разработка REST API"
hours: 2
prerequisites: ["4-p10"]
outcomes: ["ПК 1.2", "ОК 04"]
sources: []
file: "course/chapter-04/practice-11.md"
planned: false
---

# Практическая работа 17. Разработка REST API

**Тема:** ASP.NET Core Minimal API: маршруты, HTTP-методы, коды состояния,
контракты DTO, валидация, OpenAPI и интеграционные тесты.

**Аудитория:** ИБ-243, специальность 09.02.07 «Информационные системы и
программирование».

**Время:** 2 часа.

**Пререквизиты:** лекция «Entity Framework Core. ORM для C#» (занятие 14,
`lecture-05.md`) и практические работы 15 и 16 (`practice-09.md`,
`practice-10.md`). Основы C#, ООП, потоков и async из глав 1-3 считаются
пройденными: здесь мы их только используем.

**Инструменты:** .NET SDK 10.0, ASP.NET Core 10.0, EF Core 10.0.0
(пакеты `Microsoft.EntityFrameworkCore.Sqlite` и
`Microsoft.EntityFrameworkCore.Design`), SQLite 3.45 или новее,
`dotnet-ef` 10.0.0, xUnit 2.9.3,
`Microsoft.AspNetCore.Mvc.Testing` 10.0.0, браузер или `curl`.

**Вариант:** номер варианта равен номеру бригады. Если бригад больше
пятнадцати, берётся `((номер бригады - 1) mod 15) + 1`. Если номер бригады
неизвестен или работу выполняет один студент, вариант равен
`((номер в журнале - 1) mod 15) + 1`: номера 1-15 дают сам номер, 16 -
вариант 1, 17 - вариант 2 и так далее. Таблица вариантов - в разделе
«Варианты заданий».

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

## Цель работы

Научиться проектировать и реализовывать REST API на ASP.NET Core Minimal
API: описывать ресурсы и маршруты, выбирать HTTP-методы и коды состояния,
отделять контракт API от модели базы данных, проверять входные данные,
публиковать контракт в OpenAPI и закреплять поведение интеграционными
тестами. Работа формирует ПК 1.2 (разработка программного модуля по
техническому заданию) и ОК 04 (работа в коллективе: вариант закрепляется
за бригадой).

В результате вы:

- создадите решение с Minimal API и тестовым проектом xUnit;
- опишете сущность `Book`, контракты `BookDto`, `CreateBookRequest` и
  `UpdateBookRequest` и контекст `LibraryContext` на SQLite;
- проведёте миграцию и заполните таблицу начальными данными;
- реализуете `GET` списка и одной книги с кодом 404 для отсутствующей;
- реализуете `POST` с валидацией, кодом 201 и заголовком `Location`;
- реализуете `PUT` и `DELETE` с кодами 204 и 404;
- сгруппируете маршруты через `MapGroup` и увидите контракт в OpenAPI;
- напишете интеграционные тесты через `WebApplicationFactory` и
  SQLite в памяти.

## Что должно получиться

```text
solutions/practice-11/
├── Practice11.slnx
├── src/Practice11/
│   ├── Contracts/
│   │   ├── BookContracts.cs
│   │   └── BookValidator.cs
│   ├── Data/
│   │   └── LibraryContext.cs
│   ├── Migrations/
│   ├── Models/
│   │   └── Book.cs
│   ├── Program.cs
│   └── appsettings.json
└── tests/Practice11.Tests/
    ├── ApiFactory.cs
    └── BooksApiTests.cs
```

Эталонное решение лежит в `solutions/practice-11`, в нём 10 интеграционных
тестов. Ваша структура может отличаться именами вспомогательных файлов, но
маршруты, коды ответов и имена тестов из шага 8 должны совпадать с эталоном.

## Теоретическая часть

**REST.** REST - архитектурный стиль, в котором сервер представляет данные
набором ресурсов, а клиент работает с ними через единый интерфейс. Ресурс
имеет адрес (URL), а операция выражается HTTP-методом. В нашем API ресурс -
книга, коллекция - `/api/books`, отдельная книга - `/api/books/{id}`.
Важны два свойства: отсутствие состояния у сервера (каждый запрос несёт всё
нужное) и представление (клиент получает JSON, а не объект EF Core).

**Методы и коды.** `GET` только читает, `POST` создаёт новую книгу, `PUT`
заменяет существующую, `DELETE` удаляет. `GET`, `PUT` и `DELETE`
идемпотентны: повторный запрос оставляет сервер в том же состоянии. Успех
выражается кодом 200 с телом, 201 с заголовком `Location` при создании или
204 без тела. Ошибки: 400 - некорректные данные, 404 - ресурс не найден,
409 - конфликт (например, повторный ISBN), 500 - сбой сервера.

**Minimal API.** `WebApplication` строит конвейер обработки запросов.
`app.MapGet`, `MapPost`, `MapPut` и `MapDelete` регистрируют обработчики.
Параметры обработчика связываются автоматически: `{id:int}` приходит из
маршрута, `CreateBookRequest` - из тела JSON, `LibraryContext` - из
контейнера зависимостей. Обработчик возвращает `Results.Ok`,
`Results.Created`, `Results.NoContent`, `Results.NotFound` или
`Results.ValidationProblem`.

**DTO и MapGroup.** Сущность EF Core описывает таблицу, а DTO - публичный
контракт API. Отдавать сущность наружу опасно: клиент увидит служебные поля
(`AddedAt`), сможет прислать лишние свойства при перезаписи, а навигационные
свойства дадут циклы при сериализации. `MapGroup("/api/books")` собирает
маршруты одного ресурса под общим префиксом, а `WithTags("Books")` помечает
их в документации.

**OpenAPI и тесты.** `AddOpenApi` и `MapOpenApi` публикуют машиночитаемое
описание маршрутов: по нему строят клиентов и проверяют, что эндпоинт
объявлен. Интеграционный тест поднимает настоящее приложение в памяти через
`WebApplicationFactory<Program>` и обращается к нему обычным `HttpClient`.
Базу заменяют на SQLite в памяти, поэтому тест детерминирован, не зависит
от сети и не трогает рабочий файл.

## Пошаговая реализация

### Шаг 1. Создайте решение и проекты

**Зачем.** Решение объединяет приложение и тесты, а шаблоны дают готовые
настройки сборки. Сразу подключаем EF Core для SQLite, инструменты миграций
и пакет для интеграционных тестов.

**Выполните.** Из корня учебного репозитория:

```bash
mkdir -p solutions/practice-11
cd solutions/practice-11
dotnet new sln -n Practice11 --format slnx
dotnet new webapi -o src/Practice11 --no-https
dotnet new xunit -o tests/Practice11.Tests
rm tests/Practice11.Tests/UnitTest1.cs
dotnet sln add src/Practice11/Practice11.csproj
dotnet sln add tests/Practice11.Tests/Practice11.Tests.csproj
dotnet add src/Practice11 package \
    Microsoft.EntityFrameworkCore.Sqlite --version 10.0.0
dotnet add src/Practice11 package \
    Microsoft.EntityFrameworkCore.Design --version 10.0.0
dotnet add tests/Practice11.Tests reference \
    src/Practice11/Practice11.csproj
dotnet add tests/Practice11.Tests package \
    Microsoft.AspNetCore.Mvc.Testing --version 10.0.0
```

**Если вы работаете в PowerShell (Windows):**

```powershell
New-Item -ItemType Directory -Force solutions/practice-11
cd solutions/practice-11
dotnet new sln -n Practice11 --format slnx
dotnet new webapi -o src/Practice11 --no-https
dotnet new xunit -o tests/Practice11.Tests
Remove-Item tests/Practice11.Tests/UnitTest1.cs
dotnet sln add src/Practice11/Practice11.csproj
dotnet sln add tests/Practice11.Tests/Practice11.Tests.csproj
dotnet add src/Practice11 package `
    Microsoft.EntityFrameworkCore.Sqlite --version 10.0.0
dotnet add src/Practice11 package `
    Microsoft.EntityFrameworkCore.Design --version 10.0.0
dotnet add tests/Practice11.Tests reference `
    src/Practice11/Practice11.csproj
dotnet add tests/Practice11.Tests package `
    Microsoft.AspNetCore.Mvc.Testing --version 10.0.0
```

**Ожидаемый вывод.** Каждый `dotnet new` печатает созданный шаблон и
восстановление зависимостей:

```text
The template "Solution File" was created successfully.
The template "ASP.NET Core Web API" was created successfully.
The template "xUnit Test Project" was created successfully.
Restore succeeded.
```

**Проверка.** Сборка проходит:

```bash
dotnet build Practice11.slnx
```

Команда завершается с кодом 0 и печатает `Build succeeded.`. Предупреждения
`NU1902`/`NU1903` о транзитивных зависимостях EF Core 10.0.0 - известные
предупреждения аудита NuGet, они не мешают работе.

**Скриншот.** Не требуется: результат шага - успешная сборка.

**Если пошло не так.** `--format slnx` поддерживается .NET SDK 10; на более
старом SDK используйте `dotnet new sln -n Practice11` без флага. Если
`dotnet restore` не может скачать пакет, проверьте сеть и прокси. В
PowerShell перенос строки в команде - обратный апостроф, а не `\`.

### Шаг 2. Опишите модель, контракты и контекст

**Зачем.** Модель `Book` описывает таблицу, контракты - то, что видит
клиент, а `LibraryContext` связывает модель с SQLite. Разделение лучше
сделать сразу: тогда все последующие обработчики будут возвращать только
DTO.

**Выполните.** Создайте `src/Practice11/Models/Book.cs`:

```csharp
namespace Practice11.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public int Year { get; set; }
    public string? Isbn { get; set; }
    public DateTime AddedAt { get; set; }
}
```

Создайте `src/Practice11/Contracts/BookContracts.cs`:

```csharp
namespace Practice11.Contracts;

public record BookDto(
    int Id, string Title, string Author, int Year, string? Isbn);

public record CreateBookRequest(
    string Title, string Author, int Year, string? Isbn);

public record UpdateBookRequest(
    string Title, string Author, int Year, string? Isbn);
```

Создайте `src/Practice11/Data/LibraryContext.cs`:

```csharp
using Microsoft.EntityFrameworkCore;
using Practice11.Models;

namespace Practice11.Data;

public class LibraryContext(DbContextOptions<LibraryContext> options)
    : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var book = modelBuilder.Entity<Book>();
        book.Property(b => b.Title).IsRequired().HasMaxLength(200);
        book.Property(b => b.Author).IsRequired().HasMaxLength(120);
        book.Property(b => b.Isbn).HasMaxLength(20);
    }
}
```

В `appsettings.json` добавьте строку подключения, сохранив секции
`Logging` и `AllowedHosts`:

```json
{
  "ConnectionStrings": {
    "Library": "Data Source=library.db"
  }
}
```

Замените содержимое `src/Practice11/Program.cs` на минимальную заготовку:

```csharp
using Microsoft.EntityFrameworkCore;
using Practice11.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddDbContext<LibraryContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("Library")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.Run();
```

**Ожидаемый вывод.** `dotnet build Practice11.slnx` печатает
`Build succeeded.` и не содержит ошибок компиляции.

**Проверка.** Запустите приложение и убедитесь, что оно стартовало:

```bash
dotnet run --project src/Practice11 --urls http://localhost:5000
```

В выводе должно быть `Now listening on: http://localhost:5000`.
Остановите приложение сочетанием `Ctrl+C`.

**Скриншот.** Не требуется: приложение ещё не отдаёт данных.

**Если пошло не так.** `InvalidOperationException: Unable to resolve service
for type 'LibraryContext'` означает, что забыт `AddDbContext`. Если
`GetConnectionString("Library")` вернул `null`, проверьте имя секции в
`appsettings.json` и что файл копируется в каталог сборки (для
`Microsoft.NET.Sdk.Web` это делается по умолчанию).

### Шаг 3. Заполните таблицу начальными данными и проведите миграцию

**Зачем.** Схема должна создаваться из модели миграцией, а не вручную.
`HasData` задаёт детерминированные начальные строки: на них опираются и
примеры запросов, и тесты.

**Выполните.** В `OnModelCreating` после настройки свойств добавьте
начальные данные:

```csharp
book.HasData(
    new Book
    {
        Id = 1,
        Title = "CLR via C#",
        Author = "Jeffrey Richter",
        Year = 2012,
        Isbn = "978-0735667457",
        AddedAt = new DateTime(2026, 1, 15)
    },
    new Book
    {
        Id = 2,
        Title = "Entity Framework Core in Action",
        Author = "Jon P Smith",
        Year = 2021,
        Isbn = "978-1617298363",
        AddedAt = new DateTime(2026, 1, 16)
    },
    new Book
    {
        Id = 3,
        Title = "ASP.NET Core in Action",
        Author = "Andrew Lock",
        Year = 2023,
        Isbn = "978-1633438620",
        AddedAt = new DateTime(2026, 1, 17)
    });
```

Создайте миграцию и примените её:

```bash
export DOTNET_ROOT="$HOME/.dotnet"
export PATH="$HOME/.dotnet/tools:$PATH"
dotnet ef migrations add InitialCreate --project src/Practice11
dotnet ef database update --project src/Practice11
```

Строки `export` нужны в Linux, если `dotnet-ef` установлен глобальным
инструментом и не находит SDK. В PowerShell это
`$env:DOTNET_ROOT="$HOME\.dotnet"` и добавление каталога инструментов в
`$env:PATH`.

**Ожидаемый вывод.** Создание миграции завершается так:

```text
Build started...
Build succeeded.
Done. To undo this action, use 'ef migrations remove'
```

Применение миграции заканчивается строкой `Done.`. Проверьте данные:

```bash
sqlite3 src/Practice11/library.db \
    "select Id, Title, Author, Year from Books;"
```

```text
1|CLR via C#|Jeffrey Richter|2012
2|Entity Framework Core in Action|Jon P Smith|2021
3|ASP.NET Core in Action|Andrew Lock|2023
```

**Проверка.** `sqlite3 src/Practice11/library.db "select count(*) from
Books;"` печатает `3`, а в таблице `__EFMigrationsHistory` есть строка
`InitialCreate`.

**Скриншот.** Не требуется: результат полностью виден в терминале.

**Если пошло не так.** `dotnet-ef` не найден - установите инструмент
командой из шапки. Ошибка `You must install .NET` означает, что не задан
`DOTNET_ROOT`. `no such table: Books` - миграция не применена. Если EF
сообщает о незакоммиченных изменениях модели, удалите последнюю миграцию
(`dotnet ef migrations remove`) и создайте её заново.

### Шаг 4. Реализуйте чтение: список и одна книга

**Зачем.** `GET` - самый простой способ проверить связку «маршрут -
контекст - JSON». Здесь же появляется 404: отсутствие ресурса не ошибка
сервера, а нормальный ответ.

**Выполните.** Добавьте в `Program.cs` пространства имён и обработчики
перед `app.Run()`:

```csharp
using Microsoft.EntityFrameworkCore;
using Practice11.Contracts;
using Practice11.Data;
using Practice11.Models;
```

```csharp
app.MapGet("/api/books", async (LibraryContext db) =>
    await db.Books
        .OrderBy(book => book.Id)
        .Select(book => new BookDto(
            book.Id, book.Title, book.Author, book.Year, book.Isbn))
        .ToListAsync());

app.MapGet("/api/books/{id:int}", async (int id, LibraryContext db) =>
{
    var book = await db.Books.FindAsync(id);
    return book is null
        ? Results.NotFound()
        : Results.Ok(ToDto(book));
});
```

В конец файла, после `app.Run()`, добавьте локальную функцию:

```csharp
static BookDto ToDto(Book book) =>
    new(book.Id, book.Title, book.Author, book.Year, book.Isbn);
```

**Ожидаемый вывод.** Запустите приложение:

```bash
dotnet run --project src/Practice11 --urls http://localhost:5000
```

В другом терминале:

```bash
curl -s http://localhost:5000/api/books | python3 -m json.tool
```

```text
[
    {
        "id": 1,
        "title": "CLR via C#",
        "author": "Jeffrey Richter",
        "year": 2012,
        "isbn": "978-0735667457"
    },
    {
        "id": 2,
        "title": "Entity Framework Core in Action",
        "author": "Jon P Smith",
        "year": 2021,
        "isbn": "978-1617298363"
    },
    {
        "id": 3,
        "title": "ASP.NET Core in Action",
        "author": "Andrew Lock",
        "year": 2023,
        "isbn": "978-1633438620"
    }
]
```

```bash
curl -s http://localhost:5000/api/books/1 | python3 -m json.tool
```

```text
{
    "id": 1,
    "title": "CLR via C#",
    "author": "Jeffrey Richter",
    "year": 2012,
    "isbn": "978-0735667457"
}
```

```bash
curl -s -o /dev/null -w "%{http_code}\n" \
    http://localhost:5000/api/books/999
```

```text
404
```

**Проверка.** Список содержит три книги в порядке возрастания `id`, ответ
для существующей книги содержит только поля DTO (без `AddedAt`), а для
несуществующей приходит пустой 404.

**Скриншот.** Вывод `curl` для списка книг:

![Список книг из GET /api/books](assets/screenshots/4-p11/step04-get-books.png)

**Если пошло не так.** `Address already in use` - порт 5000 занят: укажите
другой, например `--urls http://localhost:5001`, и замените адрес в
командах. Если на `/api/books` приходит 404, сверьте маршрут и порядок
`app.Map...` до `app.Run()`. Пустой 200 вместо JSON бывает при возврате
`null` - убедитесь, что `ToListAsync` вызывается у `IQueryable`, а не у
строки.

### Шаг 5. Добавьте создание книги с валидацией

**Зачем.** `POST` создаёт ресурс, поэтому успех - 201 с заголовком
`Location`, по которому созданную книгу можно прочитать. Валидация на
границе API не даёт сохранить бессмысленные данные и возвращает 400 с
описанием полей.

**Выполните.** Создайте `src/Practice11/Contracts/BookValidator.cs`:

```csharp
namespace Practice11.Contracts;

public static class BookValidator
{
    public static Dictionary<string, string[]> Validate(
        string title, string author, int year, string? isbn)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(title))
            errors["title"] = ["Название обязательно."];
        else if (title.Length > 200)
            errors["title"] = ["Название не длиннее 200 символов."];

        if (string.IsNullOrWhiteSpace(author))
            errors["author"] = ["Автор обязателен."];
        else if (author.Length > 120)
            errors["author"] = ["Автор не длиннее 120 символов."];

        if (year is < 1000 or > 2100)
            errors["year"] = ["Год должен быть от 1000 до 2100."];

        if (isbn is { Length: > 20 })
            errors["isbn"] = ["ISBN не длиннее 20 символов."];

        return errors;
    }
}
```

Добавьте обработчик в `Program.cs` перед `app.Run()`:

```csharp
app.MapPost("/api/books", async (
    CreateBookRequest request, LibraryContext db) =>
{
    var errors = BookValidator.Validate(
        request.Title, request.Author, request.Year, request.Isbn);
    if (errors.Count > 0)
        return Results.ValidationProblem(errors);

    var book = new Book
    {
        Title = request.Title.Trim(),
        Author = request.Author.Trim(),
        Year = request.Year,
        Isbn = request.Isbn?.Trim(),
        AddedAt = DateTime.UtcNow
    };
    db.Books.Add(book);
    await db.SaveChangesAsync();
    return Results.Created(
        $"/api/books/{book.Id}", ToDto(book));
});
```

**Ожидаемый вывод.** При запущенном приложении:

```bash
curl -s -o /dev/null -w "%{http_code}\n" \
    -X POST http://localhost:5000/api/books \
    -H "Content-Type: application/json" \
    -d '{"title":"C# in Depth","author":"Jon Skeet","year":2019}'
```

```text
201
```

Созданная книга доступна по адресу из заголовка `Location`:

```bash
curl -s http://localhost:5000/api/books/4 | python3 -m json.tool
```

```text
{
    "id": 4,
    "title": "C# in Depth",
    "author": "Jon Skeet",
    "year": 2019,
    "isbn": null
}
```

Невалидный запрос:

```bash
curl -s -o /dev/null -w "%{http_code}\n" \
    -X POST http://localhost:5000/api/books \
    -H "Content-Type: application/json" \
    -d '{"title":"","author":"Jon Skeet","year":3000}'
```

```text
400
```

Тело ответа имеет тип `application/problem+json` и содержит объект
`errors` с ключами `title` и `year`.

**Проверка.** Ответ на корректный запрос - 201 и заголовок
`Location: /api/books/4`; GET по этому адресу возвращает книгу. Ответ на
некорректный запрос - 400, книга при этом не создаётся (список остаётся
той же длины).

**Скриншот.** Не требуется: коды ответов видны в терминале.

**Если пошло не так.** 415 или 400 при чтении тела означает неверный
`Content-Type` или битый JSON: кавычки в `-d` должны быть одинарными
вокруг всего JSON, а внутри - двойными. Если `Location` отсутствует,
проверьте, что возвращается `Results.Created`, а не `Results.Ok`. Если
невалидные данные сохраняются, валидатор вызван после `SaveChangesAsync`.

### Шаг 6. Реализуйте изменение и удаление

**Зачем.** `PUT` заменяет книгу целиком, `DELETE` удаляет её. Для
существующего ресурса успех - 204 без тела, для отсутствующего - 404.
`PUT` идемпотентен: повтор с теми же данными даёт тот же результат.

**Выполните.** Добавьте в `Program.cs` перед `app.Run()`:

```csharp
app.MapPut("/api/books/{id:int}", async (
    int id, UpdateBookRequest request, LibraryContext db) =>
{
    var book = await db.Books.FindAsync(id);
    if (book is null)
        return Results.NotFound();

    var errors = BookValidator.Validate(
        request.Title, request.Author, request.Year, request.Isbn);
    if (errors.Count > 0)
        return Results.ValidationProblem(errors);

    book.Title = request.Title.Trim();
    book.Author = request.Author.Trim();
    book.Year = request.Year;
    book.Isbn = request.Isbn?.Trim();
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.MapDelete("/api/books/{id:int}", async (int id, LibraryContext db) =>
{
    var book = await db.Books.FindAsync(id);
    if (book is null)
        return Results.NotFound();

    db.Books.Remove(book);
    await db.SaveChangesAsync();
    return Results.NoContent();
});
```

**Ожидаемый вывод.** Для книги 4, созданной на шаге 5:

```bash
curl -s -o /dev/null -w "%{http_code}\n" \
    -X PUT http://localhost:5000/api/books/4 \
    -H "Content-Type: application/json" \
    -d '{"title":"C# in Depth, 4th ed.","author":"Jon Skeet","year":2019}'
```

```text
204
```

```bash
curl -s http://localhost:5000/api/books/4 | python3 -m json.tool
```

```text
{
    "id": 4,
    "title": "C# in Depth, 4th ed.",
    "author": "Jon Skeet",
    "year": 2019,
    "isbn": null
}
```

```bash
curl -s -o /dev/null -w "%{http_code}\n" \
    -X PUT http://localhost:5000/api/books/999 \
    -H "Content-Type: application/json" \
    -d '{"title":"Книга","author":"Автор","year":2020}'
```

```text
404
```

```bash
curl -s -o /dev/null -w "%{http_code}\n" \
    -X DELETE http://localhost:5000/api/books/4
curl -s -o /dev/null -w "%{http_code}\n" \
    -X DELETE http://localhost:5000/api/books/4
```

```text
204
404
```

**Проверка.** После `PUT` GET возвращает новые значения, после `DELETE` -
404. Повторный `DELETE` даёт 404, но состояние сервера уже не меняется:
именно это и означает идемпотентность.

**Скриншот.** Не требуется: статусы и тела ответов видны в терминале.

**Если пошло не так.** Если `PUT` создаёт книгу с новым `id`, значит
использован `db.Books.Add` вместо изменения найденной сущности. Если
изменения не сохраняются, забыт `SaveChangesAsync`. Код 405 означает, что
маршрут зарегистрирован другим методом (`MapPost` вместо `MapPut`).

### Шаг 7. Сгруппируйте маршруты и проверьте OpenAPI

**Зачем.** У всех маршрутов общий префикс `/api/books`. `MapGroup` убирает
дублирование, а `WithTags` группирует операции в документации. OpenAPI
показывает, какие методы и пути реально опубликованы.

**Выполните.** Перед первым `MapGet` добавьте:

```csharp
var books = app.MapGroup("/api/books").WithTags("Books");
```

Замените у всех пяти обработчиков регистрацию и путь:

- `app.MapGet("/api/books",` на `books.MapGet("/",`;
- `app.MapGet("/api/books/{id:int}",` на `books.MapGet("/{id:int}",`;
- `app.MapPost("/api/books",` на `books.MapPost("/",`;
- `app.MapPut("/api/books/{id:int}",` на `books.MapPut("/{id:int}",`;
- `app.MapDelete("/api/books/{id:int}",` на
  `books.MapDelete("/{id:int}",`.

Тела обработчиков не меняются. Проверьте сборку:

```bash
dotnet build Practice11.slnx
```

**Ожидаемый вывод.** При запущенном приложении:

```bash
curl -s http://localhost:5000/openapi/v1.json \
    | python3 -m json.tool | grep '"/api'
```

```text
        "/api/books": {
        "/api/books/{id}": {
```

В браузере страница <http://localhost:5000/openapi/v1.json> показывает тот
же документ целиком.

**Проверка.** Оба пути присутствуют, а операции внутри них - `get` для
списка и `get`, `put`, `delete` для `/{id}` и `post` для коллекции.
Повторите `curl` из шагов 4-6: адреса и коды ответов не изменились.

**Скриншот.** Пути, опубликованные в OpenAPI:

![Пути API из /openapi/v1.json](assets/screenshots/4-p11/step07-openapi.png)

**Если пошло не так.** 404 на `/openapi/v1.json` означает, что среда не
Development: `MapOpenApi` вызывается только внутри проверки
`app.Environment.IsDevelopment()`. Двойной слэш в адресе (`/api/books//`)
получается, если префикс группы и путь обработчика оба начинаются или
заканчиваются слэшем - в группе префикс без слэша на конце, в обработчике
путь начинается со слэша.

### Шаг 8. Напишите интеграционные тесты

**Зачем.** Тесты через `WebApplicationFactory` проверяют весь конвейер:
маршрутизацию, валидацию, EF Core и коды ответов. SQLite в памяти делает их
детерминированными: каждый тест получает чистую базу с начальными данными и
не требует запущенного сервера.

**Выполните.** В конце `Program.cs` добавьте строку, по которой фабрика
находит точку входа приложения:

```csharp
public partial class Program { }
```

Создайте `tests/Practice11.Tests/ApiFactory.cs`:

```csharp
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Practice11.Data;

namespace Practice11.Tests;

public class ApiFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection;

    public ApiFactory()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<LibraryContext>>();
            services.RemoveAll<LibraryContext>();
            services.RemoveAll<
                IDbContextOptionsConfiguration<LibraryContext>>();
            services.AddDbContext<LibraryContext>(options =>
                options.UseSqlite(_connection));
        });
    }

    public HttpClient CreateSeededClient()
    {
        var client = CreateClient();
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider
            .GetRequiredService<LibraryContext>();
        db.Database.EnsureDeleted();
        db.Database.EnsureCreated();
        return client;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
            _connection.Dispose();
    }
}
```

Создайте `tests/Practice11.Tests/BooksApiTests.cs`:

```csharp
using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using Practice11.Contracts;

namespace Practice11.Tests;

public class BooksApiTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public BooksApiTests(ApiFactory factory) => _factory = factory;

    [Fact]
    public async Task GetBooks_ReturnsSeededBooks()
    {
        var client = _factory.CreateSeededClient();

        var books = await client.GetFromJsonAsync<List<BookDto>>(
            "/api/books");

        Assert.NotNull(books);
        Assert.Equal(3, books.Count);
        Assert.Equal("CLR via C#", books[0].Title);
    }

    [Fact]
    public async Task GetBook_ExistingId_ReturnsBook()
    {
        var client = _factory.CreateSeededClient();

        var book = await client.GetFromJsonAsync<BookDto>(
            "/api/books/1");

        Assert.NotNull(book);
        Assert.Equal("CLR via C#", book.Title);
        Assert.Equal("Jeffrey Richter", book.Author);
    }

    [Fact]
    public async Task GetBook_MissingId_Returns404()
    {
        var client = _factory.CreateSeededClient();

        var response = await client.GetAsync("/api/books/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreateBook_Valid_Returns201AndLocation()
    {
        var client = _factory.CreateSeededClient();
        var request = new CreateBookRequest(
            "The C# Programming Language",
            "Anders Hejlsberg", 2010, "978-0321741765");

        var response = await client.PostAsJsonAsync(
            "/api/books", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(
            "/api/books/4", response.Headers.Location!.ToString());
        var created = await response.Content
            .ReadFromJsonAsync<BookDto>();
        Assert.NotNull(created);
        Assert.Equal(4, created.Id);

        var followUp = await client.GetAsync(
            response.Headers.Location);
        Assert.Equal(HttpStatusCode.OK, followUp.StatusCode);
    }

    [Fact]
    public async Task CreateBook_EmptyTitle_Returns400()
    {
        var client = _factory.CreateSeededClient();
        var request = new CreateBookRequest(
            "  ", "Anders Hejlsberg", 2010, null);

        var response = await client.PostAsJsonAsync(
            "/api/books", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content
            .ReadFromJsonAsync<JsonObject>();
        var errors = problem!["errors"]!.AsObject();
        Assert.True(errors.ContainsKey("title"));
    }

    [Fact]
    public async Task CreateBook_YearOutOfRange_Returns400()
    {
        var client = _factory.CreateSeededClient();
        var request = new CreateBookRequest(
            "Книга", "Автор", 3000, null);

        var response = await client.PostAsJsonAsync(
            "/api/books", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content
            .ReadFromJsonAsync<JsonObject>();
        var errors = problem!["errors"]!.AsObject();
        Assert.True(errors.ContainsKey("year"));
    }

    [Fact]
    public async Task UpdateBook_Existing_Returns204AndSaves()
    {
        var client = _factory.CreateSeededClient();
        var request = new UpdateBookRequest(
            "CLR via C# (4th edition)", "Jeffrey Richter", 2012,
            "978-0735667457");

        var response = await client.PutAsJsonAsync(
            "/api/books/1", request);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var book = await client.GetFromJsonAsync<BookDto>(
            "/api/books/1");
        Assert.Equal("CLR via C# (4th edition)", book!.Title);
    }

    [Fact]
    public async Task UpdateBook_MissingId_Returns404()
    {
        var client = _factory.CreateSeededClient();
        var request = new UpdateBookRequest(
            "Книга", "Автор", 2020, null);

        var response = await client.PutAsJsonAsync(
            "/api/books/999", request);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task DeleteBook_Existing_Returns204AndRemoves()
    {
        var client = _factory.CreateSeededClient();

        var response = await client.DeleteAsync("/api/books/1");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var check = await client.GetAsync("/api/books/1");
        Assert.Equal(HttpStatusCode.NotFound, check.StatusCode);
    }

    [Fact]
    public async Task DeleteBook_MissingId_Returns404()
    {
        var client = _factory.CreateSeededClient();

        var response = await client.DeleteAsync("/api/books/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
```

**Ожидаемый вывод.**

```bash
cd ../..
dotnet test solutions/practice-11/Practice11.slnx --nologo
```

```text
Passed!  - Failed:     0, Passed:    10, Skipped:     0, Total:    10
```

**Проверка.** Команда завершается с кодом 0. Отдельная группа:

```bash
dotnet test solutions/practice-11/Practice11.slnx \
    --filter "FullyQualifiedName~CreateBook"
```

проходит 3 теста. Если запустить тесты при остановленном приложении, они
всё равно проходят: сервер поднимается внутри теста.

**Скриншот.** Итоговый прогон тестов:

![Прогон 10 интеграционных тестов](assets/screenshots/4-p11/step08-tests.png)

**Если пошло не так.** `Program` не найден - добавлен ли
`public partial class Program { }`. 404 во всех тестах означает, что
`WebApplicationFactory` стартует приложение, но маршруты не совпадают:
проверьте префикс группы. `SqliteException: no such table` - база в памяти
создана после первого запроса или соединение закрылось: `_connection`
должно жить всё время жизни фабрики, а `EnsureCreated` вызывается до
запросов. `PendingModelChangesWarning` - модель изменилась после миграции:
добавьте новую миграцию. Если тесты мешают друг другу, убедитесь, что
каждый вызывает `CreateSeededClient` с `EnsureDeleted` и
`EnsureCreated`.

## Варианты заданий

Вариант выбирается по номеру бригады:
`вариант = ((номер бригады - 1) mod 15) + 1`. Если номер бригады неизвестен
или работу выполняет один студент, возьмите
`((номер в журнале - 1) mod 15) + 1`: номера 1-15 дают сам номер,
16 - вариант 1, 17 - вариант 2 и так далее.

Каждый вариант меняет одно свойство эталонного API. Общая часть (шаги 1-8)
выполняется по тексту; критерий приёмки - конкретная команда или имя теста.
Команды `curl` выполняются при запущенном приложении на
`http://localhost:5000` и свежей базе с тремя книгами.

| Вариант | Что изменить | Критерий приёмки |
| --- | --- | --- |
| 1 | Добавьте необязательное поле `Genre` (до 50 символов) в модель, DTO и валидатор | `curl -s http://localhost:5000/api/books/1` содержит `"genre": null`; POST с непустым жанром сохраняет его |
| 2 | Добавьте необязательное `PageCount` с проверкой диапазона 1-2000 | Тест `CreateBook_PageCountOutOfRange_Returns400` зелёный, базовые тесты не сломаны |
| 3 | Добавьте фильтр `GET /api/books?author=` без учёта регистра | `curl -s "http://localhost:5000/api/books?author=jon"` возвращает одну книгу |
| 4 | Добавьте `GET /api/books/count` с числом книг | `curl -s http://localhost:5000/api/books/count` печатает `3` |
| 5 | Добавьте поиск `?q=` по названию и автору | `curl -s "http://localhost:5000/api/books?q=CLR"` возвращает одну книгу |
| 6 | Сортируйте список по названию вместо `Id` | `dotnet test --filter "GetBooks_ReturnsSeededBooks"` зелёный после правки ожидания: первая книга - `ASP.NET Core in Action` |
| 7 | Сделайте удаление мягким: `IsDeleted` и глобальный фильтр `HasQueryFilter` | После DELETE `sqlite3 src/Practice11/library.db "select IsDeleted from Books where Id=1;"` печатает `1`, а GET `/api/books/1` - 404 |
| 8 | Добавьте `PATCH /api/books/{id}/isbn` с телом `{"isbn":"..."}` | `curl -s -o /dev/null -w "%{http_code}" -X PATCH http://localhost:5000/api/books/1/isbn -H "Content-Type: application/json" -d '{"isbn":"123"}'` печатает `204` |
| 9 | Добавьте пагинацию `?page=&pageSize=` | `curl -s "http://localhost:5000/api/books?page=2&pageSize=2"` возвращает одну книгу; тест списка обновлён под страницу |
| 10 | Возвращайте 409 при POST с существующим ISBN | Второй POST с тем же ISBN печатает `409`, а в таблице остаётся одна такая книга |
| 11 | Запретите год больше текущего | Тест `CreateBook_FutureYear_Returns400` зелёный |
| 12 | Добавьте заголовок `X-Total-Count` к ответу списка | `curl -s -D - -o /dev/null http://localhost:5000/api/books` содержит `X-Total-Count: 3` |
| 13 | Добавьте `GET /health` с ответом `{"status":"Healthy"}` | `curl -s http://localhost:5000/health` печатает `{"status":"Healthy"}` |
| 14 | Добавьте фильтр по диапазону лет `?yearFrom=&yearTo=` | `curl -s "http://localhost:5000/api/books?yearFrom=2020"` возвращает две книги |
| 15 | Сделайте так, чтобы DELETE возвращал удалённую книгу с кодом 200 | `dotnet test --filter "DeleteBook_Existing_Returns204AndRemoves"` зелёный после переименования и правки теста на 200 |

Примечания:

- Варианты 1-5, 8, 10-14 добавляют поведение и не ломают базовые тесты.
- Варианты 6, 9 и 15 меняют ответ, на который опирается базовый тест:
  обновите его ожидание, иначе `dotnet test` покраснеет.
- Варианты 1, 2, 7, 9 и 14 меняют модель или запрос: после правки создайте
  миграцию `dotnet ef migrations add VariantN --project src/Practice11` и
  примените её.
- Критерий приёмки с `curl` предполагает, что приложение запущено, а база
  содержит начальные данные. Если вы уже создавали и удаляли книги,
  пересоздайте базу: удалите `library.db` и выполните
  `dotnet ef database update --project src/Practice11`.

## Критерии оценки

| Критерий | Баллы |
| --- | --- |
| Проект собирается, миграция применена, база создаётся с начальными данными | 10 |
| `GET` списка и одной книги, 404 для отсутствующей | 15 |
| `POST`: 201 с `Location`, валидация с 400 | 15 |
| `PUT`: 204 для существующей, 404 для отсутствующей | 10 |
| `DELETE`: 204 для существующей, 404 для отсутствующей | 10 |
| `MapGroup` и DTO: сущность EF Core не отдаётся наружу | 10 |
| OpenAPI доступен и содержит все маршруты | 5 |
| Интеграционные тесты через `WebApplicationFactory`, база в памяти | 15 |
| Все 10 тестов зелёные | 5 |
| Отчёт по варианту и ответы на контрольные вопросы | 5 |
| **Итого** | **100** |

## Контрольные вопросы

1. **Чем REST отличается от подхода «одна функция на каждую операцию»
   (RPC)?**
   **Ответ.** В REST клиент работает с ресурсами по устойчивым адресам, а
   действие выражается стандартным HTTP-методом; сервер не хранит
   состояние диалога. В RPC адрес описывает функцию (`/getBook`,
   `/deleteBook`), и каждая операция придумывает свой контракт. REST проще
   кешировать, документировать и расширять.

2. **Что означают «безопасный» и «идемпотентный» метод?**
   **Ответ.** Безопасный метод не меняет состояние (`GET`). Идемпотентный
   метод при повторе оставляет сервер в том же состоянии (`PUT`,
   `DELETE`), хотя код ответа может отличаться: первый `DELETE` вернёт 204,
   второй - 404. `POST` не идемпотентен: два одинаковых запроса создадут
   две книги.

3. **Зачем `POST` возвращает 201 и заголовок `Location`?**
   **Ответ.** 201 сообщает, что ресурс создан, а `Location` даёт его адрес.
   Клиент не должен угадывать `id`: он читает созданную книгу по ссылке из
   ответа. Это особенно важно, когда `id` генерирует база.

4. **Почему второй `DELETE` возвращает 404, если метод идемпотентен?**
   **Ответ.** Идемпотентность относится к состоянию сервера, а не к коду
   ответа. После первого удаления книги нет, и второй запрос честно
   сообщает 404; состояние при этом не меняется. Некоторые API отвечают
   204 на оба запроса - это тоже допустимо, если так описано в контракте.

5. **Зачем нужны DTO, если EF Core уже умеет сериализовать сущность?**
   **Ответ.** Сущность отражает таблицу и включает служебные поля
   (`AddedAt`), навигационные свойства и ограничения хранения. DTO задаёт
   публичный контракт: только нужные поля, отдельные типы для создания и
   обновления. Это защищает от over-posting (клиент не запишет `Id` или
   чужое поле) и от циклов сериализации.

6. **Что делает `MapGroup` и зачем ему `WithTags`?**
   **Ответ.** `MapGroup("/api/books")` создаёт группу маршрутов с общим
   префиксом: внутри неё пути пишутся относительно (`/`, `/{id:int}`).
   `WithTags("Books")` добавляет метку операции в OpenAPI, чтобы методы
   одного ресурса были собраны в одном разделе документации. На поведение
   HTTP это не влияет.

7. **Почему интеграционные тесты используют `WebApplicationFactory` и
   SQLite в памяти, а не работающий сервер и файл базы?**
   **Ответ.** Фабрика поднимает приложение в процессе теста по настоящему
   конвейеру ASP.NET Core, но без сети и порта: тест обращается к
   `HttpClient` напрямую к тестовому серверу. SQLite в памяти создаётся за
   миллисекунды, изолирована для теста и не оставляет файлов. Тест не
   зависит от того, запущен ли `dotnet run`, и не портит рабочую базу.

## Требования к репозиторию

- Решение лежит в `solutions/practice-11`, проекты - в `src/Practice11` и
  `tests/Practice11.Tests`.
- Файлы `library.db`, `library.db-shm`, `library.db-wal` и каталоги `bin`,
  `obj` не коммитятся.
- Тесты детерминированные: используют SQLite в памяти, не ходят в сеть и
  не требуют запущенного приложения.
- Строка подключения хранится в `appsettings.json`, а не в константе
  `Program.cs`.
- Отчёт по варианту содержит номер варианта, команду проверки и её вывод.
- Строки кода не длиннее 80 символов, как и в остальных материалах курса.

## Материалы

- `course/chapter-04/lecture-05.md` - лекция «Entity Framework Core. ORM
  для C#»: контекст, миграции, LINQ и отслеживание изменений.
- `course/chapter-04/practice-09.md` - практика «Подходы Code First и
  Database First».
- `course/chapter-04/practice-10.md` - практика «Конфигурирование базы
  данных»: Fluent API, сидирование и среды.
- <https://learn.microsoft.com/aspnet/core/fundamentals/minimal-apis> -
  Minimal API в ASP.NET Core.
- <https://learn.microsoft.com/ef/core/> - документация EF Core.
- <https://learn.microsoft.com/aspnet/core/test/integration-tests> -
  интеграционные тесты с `WebApplicationFactory`.
- <https://learn.microsoft.com/aspnet/core/fundamentals/openapi/aspnetcore-openapi> -
  OpenAPI в ASP.NET Core.
