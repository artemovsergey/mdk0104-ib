---
id: "4-p12"
kind: practice
number: 18
title: "Сортировка, фильтрация, поиск, пагинация"
hours: 2
prerequisites: ["4-p11"]
outcomes: ["ПК 1.3", "ОК 03"]
sources: []
file: "course/chapter-04/practice-12.md"
planned: false
---

# Практическая работа 18. Сортировка, фильтрация, поиск, пагинация

**Тема:** запрос списка в ASP.NET Core Minimal API: query-параметры,
сортировка по whitelist, фильтрация, поиск, пагинация и метаданные ответа.

**Аудитория:** ИБ-243, специальность 09.02.07 «Информационные системы и
программирование».

**Время:** 2 часа.

**Пререквизиты:** практическая работа 17 «Разработка REST API»
(`course/chapter-04/practice-11.md`): Minimal API, EF Core, SQLite, DTO и
интеграционные тесты через `WebApplicationFactory`.

**Инструменты:** .NET SDK 10.0, ASP.NET Core 10.0, EF Core 10.0.0,
SQLite 3.45 или новее, `dotnet-ef` 10.0.0, xUnit 2.9.3,
`Microsoft.AspNetCore.Mvc.Testing` 10.0.0, `curl`, `python3`.

**Вариант:** номер варианта равен номеру бригады. Если бригад больше
пятнадцати, берётся `((номер бригады - 1) mod 15) + 1`. Если номер бригады
неизвестен или работу выполняет один студент, вариант равен
`((номер в журнале - 1) mod 15) + 1`: номера 1-15 дают сам номер, 16 -
вариант 1, 17 - вариант 2 и так далее. Таблица вариантов - в разделе
«Варианты заданий».

## Цель работы

Научиться превращать «отдать весь список» в управляемый запрос. Вы прочитаете
query-параметры в отдельный контракт, проверите их до обращения к базе,
соберёте фильтры и сортировку в один `IQueryable`, отдадите страницу с
метаданными и закрепите поведение интеграционными тестами.

Работа формирует ПК 1.3 (доработка модуля по техническому заданию) и
ОК 03 (самостоятельное освоение новых возможностей: вы сверяетесь с
документацией ASP.NET Core и с эталоном).

В результате вы:

- создадите решение `Practice12` на основе практики 11;
- расширите начальные данные до десяти книг и проведёте миграцию;
- прочитаете `orderBy`, `desc`, `author`, `year`, `yearFrom`, `yearTo`,
  `q`, `page`, `pageSize` через `[AsParameters]`;
- ограничите сортировку whitelist полей и вернёте 400 на неизвестное;
- добавите фильтрацию и поиск по подстроке;
- добавите пагинацию с проверкой границ и ответ
  `items`/`total`/`page`/`pageSize`/`totalPages`;
- проверите комбинации параметров и крайние случаи;
- напишете интеграционные тесты через `WebApplicationFactory`.

## Что должно получиться

```text
solutions/practice-12/
├── Practice12.slnx
├── src/Practice12/
│   ├── Contracts/
│   │   ├── BookContracts.cs
│   │   ├── BookQuery.cs
│   │   ├── BookValidator.cs
│   │   └── PagedResult.cs
│   ├── Data/
│   │   ├── BookQueries.cs
│   │   └── LibraryContext.cs
│   ├── Migrations/
│   ├── Models/
│   │   └── Book.cs
│   ├── Program.cs
│   └── appsettings.json
└── tests/Practice12.Tests/
    ├── ApiFactory.cs
    └── BooksApiTests.cs
```

Эталонное решение лежит в `solutions/practice-12`, в нём 24 интеграционных
теста. Ваша структура может отличаться именами вспомогательных файлов, но
параметры запроса, формат ответа и имена тестов из шага 8 должны совпадать
с эталоном.

## Теоретическая часть

**Query-параметры.** В адресе `GET /api/books?orderBy=title&page=2` часть
после `?` - строка запроса: пары `имя=значение`, разделённые `&`. В отличие
от пути, она не выбирает ресурс, а уточняет его представление: те же книги,
но отсортированные и разбитые на страницы. Minimal API привязывает такие
значения к параметрам обработчика по имени. Для одного-двух значений хватает
отдельных аргументов (`string? orderBy, int? page`), для десятка удобнее
класс-контракт с атрибутом `[AsParameters]`: каждое public-свойство
привязывается к одноимённому query-параметру.

**Whitelist.** Значение из интернета нельзя превращать в произвольное
выражение сортировки. Если позволить клиенту выбирать любое поле и подставлять
его в дерево выражений, клиент сможет сортировать по служебным полям, а
неизвестное поле даст 500 или утечку структуры таблицы. Whitelist - список
разрешённых полей: всё остальное отклоняется с кодом 400.

**IQueryable и отложенное выполнение.** `Where`, `OrderBy`, `Skip` и `Take`
не выполняют запрос, а достраивают его описание. EF Core переводит всё
описание в один SQL-запрос в момент `ToListAsync`. Поэтому фильтр, сортировку
и страницу применяют к одному `IQueryable` до материализации: база отдаст
только нужные строки.

**Метаданные страницы.** Клиенту мало массива элементов: ему нужно знать,
сколько всего записей подошло под фильтр и сколько страниц получилось.
Ответ `items`/`total`/`page`/`pageSize`/`totalPages` даёт это без второго
запроса. `total` считается по выборке до `Skip`/`Take`, а `totalPages` -
как `ceil(total / pageSize)`; при пустой выборке страниц ноль.

**Коды ответов.** Некорректное значение параметра (например,
`pageSize=100`) - это 400 с `ProblemDetails`. Страница за пределами
диапазона - не ошибка: коллекция существует, просто запрошенная страница
пуста, поэтому приходит 200 с пустым `items` и сохранённым `total`.

## Пошаговая реализация

### Шаг 1. Подготовьте решение Practice12 на основе Practice11

**Зачем.** Новая практика развивает готовый API из практики 11: модель,
контекст, CRUD-обработчики и тестовая фабрика уже написаны. Копия под новым
именем сохраняет их, а переименование проектов и пространств имён даёт
самостоятельное решение, которое можно сдавать отдельно.

**Выполните.** Возьмите своё решение практики 11. Если его нет под рукой,
в репозитории курса есть эталон `solutions/practice-11`. Из корня
репозитория (bash, Linux или Git Bash):

```bash
cp -r solutions/practice-11 solutions/practice-12
rm -rf solutions/practice-12/src/Practice11/bin \
    solutions/practice-12/src/Practice11/obj \
    solutions/practice-12/tests/Practice11.Tests/bin \
    solutions/practice-12/tests/Practice11.Tests/obj
rm -f solutions/practice-12/src/Practice11/library.db
mv solutions/practice-12/src/Practice11 \
    solutions/practice-12/src/Practice12
mv solutions/practice-12/tests/Practice11.Tests \
    solutions/practice-12/tests/Practice12.Tests
mv solutions/practice-12/src/Practice12/Practice11.csproj \
    solutions/practice-12/src/Practice12/Practice12.csproj
mv solutions/practice-12/tests/Practice12.Tests/Practice11.Tests.csproj \
    solutions/practice-12/tests/Practice12.Tests/Practice12.Tests.csproj
mv solutions/practice-12/Practice11.slnx \
    solutions/practice-12/Practice12.slnx
mv solutions/practice-12/src/Practice12/Practice11.http \
    solutions/practice-12/src/Practice12/Practice12.http
grep -rl Practice11 solutions/practice-12 \
    | while read -r file; do
        sed -i 's/Practice11/Practice12/g' "$file"
      done
dotnet build solutions/practice-12/Practice12.slnx
```

Те же действия в PowerShell (Windows):

```powershell
Copy-Item -Recurse solutions/practice-11 solutions/practice-12
Remove-Item -Recurse -Force `
    solutions/practice-12/src/Practice11/bin, `
    solutions/practice-12/src/Practice11/obj, `
    solutions/practice-12/tests/Practice11.Tests/bin, `
    solutions/practice-12/tests/Practice11.Tests/obj
Remove-Item -Force solutions/practice-12/src/Practice11/library.db
Rename-Item solutions/practice-12/src/Practice11 Practice12
Rename-Item solutions/practice-12/tests/Practice11.Tests Practice12.Tests
Rename-Item solutions/practice-12/src/Practice12/Practice11.csproj `
    Practice12.csproj
Rename-Item `
    solutions/practice-12/tests/Practice12.Tests/Practice11.Tests.csproj `
    Practice12.Tests.csproj
Rename-Item solutions/practice-12/Practice11.slnx Practice12.slnx
Get-ChildItem solutions/practice-12 -Recurse -File |
    Where-Object {
        $_.Extension -in '.cs', '.csproj', '.slnx', '.json', '.http'
    } |
    ForEach-Object {
        (Get-Content $_.FullName) -replace 'Practice11', 'Practice12' |
            Set-Content $_.FullName
    }
dotnet build solutions/practice-12/Practice12.slnx
```

**Ожидаемый вывод.**

```text
Build succeeded.
    0 Error(s)
```

Предупреждения `NU1902`/`NU1903` о транзитивных зависимостях EF Core -
известные предупреждения аудита NuGet, они не мешают работе.

**Проверка.** В каталоге `solutions/practice-12` нет файлов и каталогов с
именем `Practice11`, а сборка завершается с кодом 0:

```bash
grep -r Practice11 solutions/practice-12 --include='*.cs' \
    --include='*.csproj' --include='*.slnx' | wc -l
```

Команда печатает `0`.

**Скриншот.** Не требуется: результат шага - успешная сборка.

**Если пошло не так.** Если `grep` находит совпадения, значит часть файлов
не попала под переименование: проверьте расширения из списка. Ошибка
`Project ... was not found` при сборке означает, что путь в `Practice12.slnx`
не совпал с новым именем каталога. В PowerShell `Set-Content` может
переписать файл в кодировке UTF-8 с BOM - для C# и JSON это допустимо.

### Шаг 2. Расширьте начальные данные и примените миграцию

**Зачем.** На трёх книгах не видно ни страниц, ни порядка сортировки. Десять
книг разных авторов и годов дают осмысленные страницы по три записи и
проверяемые фильтры. Миграция переносит новую модель в базу как в практике
11.

**Выполните.** В `src/Practice12/Data/LibraryContext.cs` у книги с `Id = 3`
замените закрывающую строку `});` на `},` и добавьте семь книг, а последнюю
закройте `});`:

```csharp
            new Book
            {
                Id = 4, Title = "C# in Depth", Author = "Jon Skeet",
                Year = 2019, Isbn = "978-1617294532",
                AddedAt = new DateTime(2026, 1, 18)
            },
            new Book
            {
                Id = 5, Title = "Pro .NET Memory Management",
                Author = "Konrad Kokosa", Year = 2018,
                Isbn = "978-1484240267", AddedAt = new DateTime(2026, 1, 19)
            },
            new Book
            {
                Id = 6,
                Title =
                    "Dependency Injection Principles, Practices, and Patterns",
                Author = "Mark Seemann", Year = 2019,
                Isbn = "978-1617294730", AddedAt = new DateTime(2026, 1, 20)
            },
            new Book
            {
                Id = 7, Title = "The C# Programming Language",
                Author = "Anders Hejlsberg", Year = 2010,
                Isbn = "978-0321741765", AddedAt = new DateTime(2026, 1, 21)
            },
            new Book
            {
                Id = 8, Title = "SQL Server Query Performance Tuning",
                Author = "Grant Fritchey", Year = 2014,
                Isbn = "978-1430248637", AddedAt = new DateTime(2026, 1, 22)
            },
            new Book
            {
                Id = 9, Title = "Designing Data-Intensive Applications",
                Author = "Martin Kleppmann", Year = 2017,
                Isbn = "978-1449373320", AddedAt = new DateTime(2026, 1, 23)
            },
            new Book
            {
                Id = 10, Title = "Refactoring", Author = "Martin Fowler",
                Year = 2018, Isbn = "978-0134757599",
                AddedAt = new DateTime(2026, 1, 24)
            });
```

Создайте миграцию и примените её из `solutions/practice-12`:

```bash
dotnet ef migrations add MoreBooks --project src/Practice12
dotnet ef database update --project src/Practice12
```

В Linux, если `dotnet ef` не находит SDK, сначала выполните
`export DOTNET_ROOT="$HOME/.dotnet"` и добавьте `$HOME/.dotnet/tools` в `PATH`.

**Ожидаемый вывод.**

```text
Build started...
Build succeeded.
Done. To undo this action, use 'ef migrations remove'
```

Применение миграции заканчивается строкой `Done.`.

**Проверка.** В базе десять книг:

```bash
sqlite3 src/Practice12/library.db "select count(*) from Books;"
```

```text
10
```

**Скриншот.** Не требуется: число книг видно в терминале.

**Если пошло не так.** Ошибка `UNIQUE constraint failed: Books.Id` означает,
что в базе остались книги, созданные на практике 11: удалите
`src/Practice12/library.db` и выполните `dotnet ef database update` заново.
`no such table: Books` - миграция не применена. `PendingModelChangesWarning`
в тестах означает, что модель изменена после последней миграции: создайте
новую миграцию.

### Шаг 3. Ограничьте сортировку whitelist полей

**Зачем.** Параметры `orderBy` и `desc` задают порядок, но принимать от
клиента любую строку опасно: неизвестное поле должно давать понятный 400, а
не исключение в глубине EF Core. Здесь же появляется контракт `BookQuery`,
который читает query-параметры за вас.

**Выполните.** Создайте `src/Practice12/Contracts/BookQuery.cs`:

```csharp
namespace Practice12.Contracts;

public class BookQuery
{
    private static readonly string[] SortFields =
        ["id", "title", "author", "year"];

    public string? OrderBy { get; set; }
    public bool? Desc { get; set; }

    public bool Descending => Desc ?? false;

    public string SortField => string.IsNullOrWhiteSpace(OrderBy)
        ? "id"
        : OrderBy.Trim().ToLowerInvariant();

    public Dictionary<string, string[]> Validate()
    {
        var errors = new Dictionary<string, string[]>();
        if (!SortFields.Contains(SortField))
            errors["orderBy"] =
                [$"Допустимые поля: {string.Join(", ", SortFields)}."];
        return errors;
    }
}
```

Типы `bool?` и `int?` здесь не случайны: `[AsParameters]` требует передать
в строке запроса каждое необязательное непримитивное значение без значения
по умолчанию, а nullable-свойство без параметра просто остаётся `null`.

Создайте `src/Practice12/Data/BookQueries.cs` с сортировкой:

```csharp
using Practice12.Models;

namespace Practice12.Data;

public static class BookQueries
{
    public static IQueryable<Book> ApplySort(
        this IQueryable<Book> query, string field, bool desc) =>
        (field, desc) switch
        {
            ("title", false) => query.OrderBy(b => b.Title).ThenBy(b => b.Id),
            ("title", true) => query.OrderByDescending(b => b.Title)
                .ThenBy(b => b.Id),
            ("author", false) => query.OrderBy(b => b.Author)
                .ThenBy(b => b.Title),
            ("author", true) => query.OrderByDescending(b => b.Author)
                .ThenBy(b => b.Title),
            ("year", false) => query.OrderBy(b => b.Year).ThenBy(b => b.Id),
            ("year", true) => query.OrderByDescending(b => b.Year)
                .ThenBy(b => b.Id),
            ("id", true) => query.OrderByDescending(b => b.Id),
            _ => query.OrderBy(b => b.Id),
        };
}
```

Замените обработчик списка в `Program.cs`:

```csharp
books.MapGet("/", async ([AsParameters] BookQuery filter,
    LibraryContext db) =>
{
    var errors = filter.Validate();
    if (errors.Count > 0)
        return Results.ValidationProblem(errors);

    var result = await db.Books
        .ApplySort(filter.SortField, filter.Descending)
        .ToListAsync();
    return Results.Ok(result.Select(ToDto).ToList());
});
```

**Ожидаемый вывод.** Запустите приложение и запросите сортировку:

```bash
dotnet run --project src/Practice12 --urls http://localhost:5000
```

```bash
curl -s "http://localhost:5000/api/books?orderBy=title" \
    | python3 -m json.tool | grep '"title"'
```

```text
    "title": "ASP.NET Core in Action",
    "title": "C# in Depth",
    "title": "CLR via C#",
    "title": "Dependency Injection Principles, Practices, and Patterns",
    "title": "Designing Data-Intensive Applications",
    "title": "Entity Framework Core in Action",
    "title": "Pro .NET Memory Management",
    "title": "Refactoring",
    "title": "SQL Server Query Performance Tuning",
    "title": "The C# Programming Language",
```

Неизвестное поле отклоняется:

```bash
curl -s -o /dev/null -w "%{http_code}\n" \
    "http://localhost:5000/api/books?orderBy=price"
```

```text
400
```

**Проверка.** Порядок названий совпадает с алфавитным, `?desc=true`
переворачивает его, а `?orderBy=price` возвращает 400 и тело
`application/problem+json` с ключом `orderBy`.

**Скриншот.** Не требуется: порядок названий виден в терминале.

**Если пошло не так.** Если запрос без параметров падает с
`BadHttpRequestException: Required parameter ... was not provided`,
значит свойство не nullable: замените `bool Desc` и `int Page` на
`bool?` и `int?`. Если `orderBy=Title` не сортирует, проверьте
`ToLowerInvariant` в `SortField`. Если 400 приходит на правильное поле,
сверьте написание с массивом `SortFields`.

### Шаг 4. Добавьте фильтрацию по полям

**Зачем.** Клиент хочет выбрать книги конкретного автора или за годы.
Фильтры складываются с сортировкой в один `IQueryable`, поэтому в базу уйдёт
один запрос с `WHERE` и `ORDER BY`, а не выборка всей таблицы в память.

**Выполните.** Добавьте в `BookQuery` свойства и в метод `Validate` перед `return errors;`
проверку диапазона:

```csharp
    public string? Author { get; set; }
    public int? Year { get; set; }
    public int? YearFrom { get; set; }
    public int? YearTo { get; set; }
```

```csharp
        if (YearFrom is int from && YearTo is int to && from > to)
            errors["yearTo"] = ["Год окончания не меньше года начала."];
```

В начале `BookQueries.cs` добавьте `using Practice12.Contracts;` - тип
`BookQuery` объявлен в пространстве имён `Practice12.Contracts`:

```csharp
using Practice12.Contracts;
```

Затем добавьте в класс `BookQueries` метод фильтрации перед `ApplySort`:

```csharp
    public static IQueryable<Book> ApplyFilters(
        this IQueryable<Book> query, BookQuery filter)
    {
        if (!string.IsNullOrWhiteSpace(filter.Author))
        {
            var author = filter.Author.Trim().ToLower();
            query = query.Where(book => book.Author.ToLower() == author);
        }
        if (filter.Year is int year)
            query = query.Where(book => book.Year == year);
        if (filter.YearFrom is int from)
            query = query.Where(book => book.Year >= from);
        if (filter.YearTo is int to)
            query = query.Where(book => book.Year <= to);
        return query;
    }
```

В обработчике добавьте вызов между `db.Books` и `ApplySort`:

```csharp
    var result = await db.Books
        .ApplyFilters(filter)
        .ApplySort(filter.SortField, filter.Descending)
        .ToListAsync();
```

**Ожидаемый вывод.** Автор ищется без учёта регистра:

```bash
curl -s "http://localhost:5000/api/books?author=jon%20skeet" \
    | python3 -m json.tool
```

```json
[
    {
        "id": 4,
        "title": "C# in Depth",
        "author": "Jon Skeet",
        "year": 2019,
        "isbn": "978-1617294532"
    }
]
```

Диапазон лет отдаёт пять книг:

```bash
curl -s "http://localhost:5000/api/books?yearFrom=2017&yearTo=2019" \
    | grep -o '"id"' | wc -l
```

```text
5
```

Перевёрнутый диапазон отклоняется:

```bash
curl -s -o /dev/null -w "%{http_code}\n" \
    "http://localhost:5000/api/books?yearFrom=2020&yearTo=2010"
```

```text
400
```

**Проверка.** `author=Jon%20Skeet` возвращает ровно одну книгу, число книг
в диапазоне 2017-2019 равно пяти, а `yearFrom` больше `yearTo` даёт 400 с
ключом `yearTo`.

**Скриншот.** Не требуется: ответы проверяются командами.

**Если пошло не так.** Если фильтр по автору ничего не находит, проверьте,
что сравниваете `Trim().ToLower()` с обеих сторон. Если `?year=2019`
возвращает пусто, возможно, вы сравниваете год как строку. Если диапазон
не применяется, убедитесь, что `ApplyFilters` вызван до `ApplySort` и до
материализации.

### Шаг 5. Добавьте поиск по подстроке

**Зачем.** Фильтры ищут точное значение, а поиск `q` отвечает на запрос
«где встречается это слово»: он проверяет название и автора одновременно.
Это тот же `WHERE`, но с `LIKE`, поэтому его место - рядом с остальными
фильтрами.

**Выполните.** Добавьте в `BookQuery` свойство `Q`:

```csharp
    public string? Q { get; set; }
```

В `BookQueries.cs` добавьте `using Microsoft.EntityFrameworkCore;` и перед
`return query;` в `ApplyFilters` - блок поиска:

```csharp
        if (!string.IsNullOrWhiteSpace(filter.Q))
        {
            var pattern = $"%{filter.Q.Trim()}%";
            query = query.Where(book =>
                EF.Functions.Like(book.Title, pattern)
                || EF.Functions.Like(book.Author, pattern));
        }
```

**Ожидаемый вывод.** Поиск по названию:

```bash
curl -s "http://localhost:5000/api/books?q=core" \
    | python3 -m json.tool
```

```json
[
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

Поиск по автору:

```bash
curl -s "http://localhost:5000/api/books?q=Martin" \
    | grep -o '"author":"[^"]*"'
```

```text
"author":"Martin Kleppmann"
"author":"Martin Fowler"
```

**Проверка.** `q=core` находит две книги по названию, `q=Martin` - две по
автору, а `q=zzz` возвращает `[]`.

**Скриншот.** Не требуется: результаты видны в терминале.

**Если пошло не так.** Если поиск падает с `InvalidOperationException`
о трансляции `Like`, проверьте `using Microsoft.EntityFrameworkCore;` и
что сравнение идёт через `EF.Functions.Like`, а не `string.Contains` в
памяти. Если `q` игнорируется, блок добавлен после `return query;` -
верните его до возврата.

### Шаг 6. Добавьте пагинацию и метаданные ответа

**Зачем.** Отдавать весь список нельзя: с ростом таблицы ответ растёт
безгранично. Страница ограничивает размер ответа, а метаданные сообщают
клиенту, сколько всего записей и страниц, чтобы он мог нарисовать
навигацию. `total` считается до `Skip`/`Take`, иначе он покажет размер
страницы, а не выборки.

**Выполните.** Добавьте в `BookQuery` константы, свойства и в `Validate` перед
`return errors;` проверки страницы:

```csharp
    public const int MaxPageSize = 50;
    public const int DefaultPageSize = 10;

    public int? Page { get; set; }
    public int? PageSize { get; set; }

    public int PageNumber => Page ?? 1;
    public int Size => PageSize ?? DefaultPageSize;
```

```csharp
        if (PageNumber < 1)
            errors["page"] = ["Номер страницы начинается с 1."];
        if (Size is < 1 or > MaxPageSize)
            errors["pageSize"] =
                [$"Размер страницы от 1 до {MaxPageSize}."];
```

Создайте `src/Practice12/Contracts/PagedResult.cs`:

```csharp
namespace Practice12.Contracts;

public record PagedResult<T>(
    IReadOnlyList<T> Items,
    int Total,
    int Page,
    int PageSize,
    int TotalPages)
{
    public static PagedResult<T> Create(
        IReadOnlyList<T> items, int total, int page, int pageSize) =>
        new(items, total, page, pageSize,
            total == 0 ? 0 : (total + pageSize - 1) / pageSize);
}
```

Приведите обработчик к окончательному виду:

```csharp
books.MapGet("/", async ([AsParameters] BookQuery filter,
    LibraryContext db) =>
{
    var errors = filter.Validate();
    if (errors.Count > 0)
        return Results.ValidationProblem(errors);

    var filtered = db.Books.ApplyFilters(filter);
    var total = await filtered.CountAsync();
    var page = await filtered
        .ApplySort(filter.SortField, filter.Descending)
        .Skip((filter.PageNumber - 1) * filter.Size)
        .Take(filter.Size)
        .ToListAsync();

    return Results.Ok(PagedResult<BookDto>.Create(
        page.Select(ToDto).ToList(),
        total, filter.PageNumber, filter.Size));
});
```

**Ожидаемый вывод.** Вторая страница по три книги:

```bash
curl -s "http://localhost:5000/api/books?page=2&pageSize=3" \
    | python3 -m json.tool
```

```json
{
    "items": [
        {
            "id": 4,
            "title": "C# in Depth",
            "author": "Jon Skeet",
            "year": 2019,
            "isbn": "978-1617294532"
        },
        {
            "id": 5,
            "title": "Pro .NET Memory Management",
            "author": "Konrad Kokosa",
            "year": 2018,
            "isbn": "978-1484240267"
        },
        {
            "id": 6,
            "title": "Dependency Injection Principles, Practices, and Patterns",
            "author": "Mark Seemann",
            "year": 2019,
            "isbn": "978-1617294730"
        }
    ],
    "total": 10,
    "page": 2,
    "pageSize": 3,
    "totalPages": 4
}
```

**Проверка.** В ответе три элемента с `id` 4-6, `total` равен 10,
`totalPages` - 4. Запрос `?pageSize=100` возвращает 400 с ключом
`pageSize`, `?page=0` - 400 с ключом `page`.

**Скриншот.** Сортировка по названию с размером страницы 3:

![Первые три книги после сортировки по названию](assets/screenshots/4-p12/step06-sort.png)

Вторая страница списка с метаданными:

![Вторая страница по три книги с метаданными](assets/screenshots/4-p12/step06-page.png)

**Если пошло не так.** Если `total` равен числу элементов на странице,
`CountAsync` вызван после `Skip`/`Take` - считайте до пагинации. Если
`?pageSize=3` игнорируется, проверьте, что `Size` читает `PageSize`, а не
константу. Если `[AsParameters]` снова требует параметр, убедитесь, что
`Page` и `PageSize` nullable.

### Шаг 7. Проверьте комбинации параметров и крайние случаи

**Зачем.** По отдельности параметры работают, но клиент присылает их вместе.
Надо убедиться, что фильтр сужает `total`, сортировка применяется до
страницы, а страница за пределами диапазона не превращается в ошибку.

**Выполните.** Выполните при запущенном приложении серию запросов.

**Ожидаемый вывод.** Для каждого запроса ниже приведён фактический ответ;
сравните его с текстом.

Комбинация всех параметров:

```bash
base="http://localhost:5000/api/books"
curl -s "$base?q=core&orderBy=year&desc=true&page=1&pageSize=1" \
    | python3 -m json.tool
```

```json
{
    "items": [
        {
            "id": 3,
            "title": "ASP.NET Core in Action",
            "author": "Andrew Lock",
            "year": 2023,
            "isbn": "978-1633438620"
        }
    ],
    "total": 2,
    "page": 1,
    "pageSize": 1,
    "totalPages": 2
}
```

Страница за пределами:

```bash
curl -s "http://localhost:5000/api/books?page=99" \
    | python3 -m json.tool
```

```json
{
    "items": [],
    "total": 10,
    "page": 99,
    "pageSize": 10,
    "totalPages": 1
}
```

Пустая выборка:

```bash
curl -s "http://localhost:5000/api/books?author=Nobody" \
    | python3 -m json.tool
```

```json
{
    "items": [],
    "total": 0,
    "page": 1,
    "pageSize": 10,
    "totalPages": 0
}
```

Некорректные значения:

```bash
curl -s -o /dev/null -w "%{http_code}\n" \
    "http://localhost:5000/api/books?pageSize=100"
curl -s -o /dev/null -w "%{http_code}\n" \
    "http://localhost:5000/api/books?page=abc"
```

```text
400
400
```

**Проверка.** В комбинированном запросе `total` равен 2, а не 10: фильтр
применён до подсчёта. На `page=99` приходит 200 с пустым `items` и прежним
`total`. На `author=Nobody` - `totalPages` 0. Оба некорректных значения
дают 400; `page=abc` отклоняет привязка параметров ещё до `Validate`.

**Скриншот.** Не требуется: все ответы - короткий JSON в терминале.

**Если пошло не так.** Если `page=abc` возвращает 500, значит привязка
выполняется вручную через `int.Parse`. Если `total` в комбинированном
запросе равен 10, `CountAsync` вызван до `ApplyFilters`. Если
`page=99` возвращает 404, обработчик проверяет страницу и возвращает
`NotFound` - это противоречит контракту: коллекция существует, страница
просто пуста.

### Шаг 8. Напишите интеграционные тесты

**Зачем.** Тесты фиксируют контракт: параметры, порядок, метаданные и коды
ошибок. Через `WebApplicationFactory` они проходят весь конвейер, а SQLite
в памяти делает их детерминированными: без сети и запущенного сервера.

**Выполните.** В `tests/Practice12.Tests/BooksApiTests.cs` замените старый
тест списка (он ожидал массив из трёх книг) на проверку страницы по
умолчанию и добавьте helper:

```csharp
    private static async Task<PagedResult<BookDto>> GetPage(
        HttpClient client, string url)
    {
        var page = await client.GetFromJsonAsync<PagedResult<BookDto>>(url);
        Assert.NotNull(page);
        return page;
    }

    [Fact]
    public async Task GetBooks_Default_ReturnsFirstPageById()
    {
        var client = _factory.CreateSeededClient();

        var page = await GetPage(client, "/api/books");

        Assert.Equal(10, page.Total);
        Assert.Equal(1, page.Page);
        Assert.Equal(10, page.PageSize);
        Assert.Equal(1, page.TotalPages);
        Assert.Equal(10, page.Items.Count);
        Assert.Equal(1, page.Items[0].Id);
        Assert.Equal(10, page.Items[^1].Id);
    }
```

В тесте создания книги ожидаемый адрес теперь `/api/books/11`, а не
`/api/books/4`: начальных книг стало десять.

Добавьте остальные тесты запроса. Три примера показывают три типичных
проверки - порядок, фильтр и ошибку:

```csharp
    [Fact]
    public async Task GetBooks_OrderByTitle_SortsAscending()
    {
        var client = _factory.CreateSeededClient();

        var page = await GetPage(client, "/api/books?orderBy=title");

        Assert.Equal("ASP.NET Core in Action", page.Items[0].Title);
        Assert.Equal(
            page.Items.Select(book => book.Title).Order(),
            page.Items.Select(book => book.Title));
    }

    [Fact]
    public async Task GetBooks_FilterByAuthor_IgnoresCase()
    {
        var client = _factory.CreateSeededClient();

        var page = await GetPage(
            client, "/api/books?author=jon%20skeet");

        Assert.Equal(1, page.Total);
        Assert.Equal("C# in Depth", page.Items[0].Title);
    }

    [Fact]
    public async Task GetBooks_UnknownOrderBy_Returns400()
    {
        var client = _factory.CreateSeededClient();

        var response = await client.GetAsync("/api/books?orderBy=price");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content
            .ReadFromJsonAsync<JsonObject>();
        Assert.True(problem!["errors"]!.AsObject().ContainsKey("orderBy"));
    }
```

Остальные тесты пишутся по тому же образцу; имя и проверяемое поведение
обязательны:

| Тест | Что проверяет |
| --- | --- |
| `GetBooks_OrderByYearDesc_UsesThenById` | 2023 первая, у книг 2019 года сначала `id` 4, потом 6 |
| `GetBooks_FilterByYearRange_ReturnsInRange` | `yearFrom=2017&yearTo=2019`: 5 книг, все годы в диапазоне |
| `GetBooks_SearchByTitle_ReturnsMatches` | `q=core`: 2 книги, в названии есть `Core` |
| `GetBooks_SearchByAuthor_ReturnsMatches` | `q=Martin`: 2 книги, автор начинается с `Martin` |
| `GetBooks_SecondPage_ReturnsNextSlice` | `page=2&pageSize=3`: `id` 4-6, `totalPages` 4 |
| `GetBooks_PageBeyondTotal_ReturnsEmptyItems` | `page=99`: пустые `items`, `total` 10, `totalPages` 1 |
| `GetBooks_CombinedParameters_AppliesAll` | `q=core&orderBy=year&desc=true&page=1&pageSize=1`: одна книга 2023 |
| `GetBooks_EmptyResult_ReturnsZeroTotalPages` | `author=Nobody`: `total` 0, `totalPages` 0 |
| `GetBooks_InvalidPageSize_Returns400` | `pageSize=100`: 400, ключ `pageSize` |
| `GetBooks_PageZero_Returns400` | `page=0`: 400 |
| `GetBooks_YearFromAfterYearTo_Returns400` | `yearFrom=2020&yearTo=2010`: 400, ключ `yearTo` |

**Ожидаемый вывод.**

```bash
dotnet test solutions/practice-12/Practice12.slnx --nologo
```

```text
Passed!  - Failed:     0, Passed:    24, Skipped:     0, Total:    24
```

**Проверка.** Команда завершается с кодом 0: 15 тестов запроса и 9 тестов
CRUD из практики 11. Отдельная группа:

```bash
dotnet test solutions/practice-12/Practice12.slnx \
    --filter "FullyQualifiedName~GetBooks"
```

проходит 15 тестов.

**Скриншот.** Итоговый прогон тестов:

![Прогон 24 интеграционных тестов](assets/screenshots/4-p12/step08-tests.png)

**Если пошло не так.** Если тест списка падает при десериализации,
проверьте, что `PagedResult` и `BookDto` находятся в одном пространстве
имён `Practice12.Contracts` и что тестовый проект ссылается на
`Practice12`. Если `CreateBook_Valid_Returns201AndLocation` ожидает
`/api/books/4`, обновите ожидание до `/api/books/11`. Если тесты мешают
друг другу, убедитесь, что каждый вызывает `CreateSeededClient` с
`EnsureDeleted` и `EnsureCreated`.

## Варианты заданий

Вариант выбирается по номеру бригады:
`вариант = ((номер бригады - 1) mod 15) + 1`. Если номер бригады неизвестен
или работу выполняет один студент, возьмите
`((номер в журнале - 1) mod 15) + 1`: номера 1-15 дают сам номер,
16 - вариант 1, 17 - вариант 2 и так далее.

Каждый вариант развивает один аспект запроса. Общая часть (шаги 1-8)
выполняется по тексту; критерий приёмки - конкретная команда или имя
теста. Команды `curl` выполняются при запущенном приложении на
`http://localhost:5000` и свежей базе с десятью книгами.

| Вариант | Что изменить | Критерий приёмки |
| --- | --- | --- |
| 1 | Добавьте фильтр по префиксу ISBN `?isbn=978-161` | Тест `GetBooks_FilterByIsbnPrefix_ReturnsThree` зелёный: подходят книги с `id` 2, 4 и 6 |
| 2 | Добавьте сортировку `orderBy=isbn`, пустой ISBN - в конце | Тест `GetBooks_OrderByIsbn_NullIsLast` зелёный |
| 3 | Добавьте сортировку `orderBy=addedAt` | Тест `GetBooks_OrderByAddedAt_ReturnsOldestFirst` зелёный: первая книга - `CLR via C#` |
| 4 | Ограничьте поиск `q` только названием | Тест `GetBooks_SearchByAuthor_ReturnsEmpty` зелёный при `q=Martin`, а `q=core` по-прежнему даёт 2 книги |
| 5 | Уменьшите максимальный `pageSize` до 20 | Тест `GetBooks_PageSizeAbove20_Returns400` зелёный, `pageSize=20` работает |
| 6 | Добавьте заголовок `X-Total-Count` к ответу списка | `curl -s -D - -o /dev/null "http://localhost:5000/api/books?author=Jon%20Skeet"` содержит `X-Total-Count: 1` |
| 7 | Добавьте `?all=true` - вернуть все записи без пагинации | `curl -s "http://localhost:5000/api/books?all=true" \| grep -o '"id"' \| wc -l` печатает `10` |
| 8 | Сделайте вторичную сортировку по убыванию `id` | Тест `GetBooks_OrderByYearDesc_SecondaryIdDesc` зелёный: у книг 2019 года сначала `id` 6, потом 4 |
| 9 | Добавьте в метаданные `hasNext` и `hasPrevious` | Тест `GetBooks_SecondPage_HasPreviousAndNext` зелёный: на странице 2 из 4 оба поля `true` |
| 10 | Нормализуйте `orderBy`: пробелы и регистр не важны | `curl -s "http://localhost:5000/api/books?orderBy=%20TITLE%20"` возвращает 200 и книги по названию |
| 11 | Добавьте фильтр по списку лет `?years=2018,2019` | Тест `GetBooks_FilterByYears_ReturnsFour` зелёный |
| 12 | Пустой `q` не должен фильтровать | Тест `GetBooks_BlankSearch_ReturnsAll` зелёный: `?q=` даёт `total` 10 |
| 13 | Учтите фильтры в `total` при поиске по автору | Тест `GetBooks_FilteredTotal_CountsFilteredRows` зелёный: `author=Martin` даёт `total` 2 |
| 14 | На странице за пределами сохраняйте `totalPages` выборки | Тест `GetBooks_PageBeyondTotal_KeepsTotalPages` зелёный: `page=99&pageSize=3` даёт `totalPages` 4 |
| 15 | Ограничьте длину `q` 50 символами | Тест `GetBooks_TooLongSearch_Returns400` зелёный: `q` из 51 символа даёт 400 |

Примечания:

- Варианты 1-5, 9, 11-14 добавляют поведение и не ломают базовые тесты.
- Варианты 6-8 и 10 меняют ответ, на который опирается базовый тест:
  обновите его ожидание, иначе `dotnet test` покраснеет.
- Если вариант меняет модель ответа (`PagedResult`), правьте и `PagedResult`,
  и helper `GetPage` в тестах.
- Критерий с `curl` предполагает запущенное приложение и базу с десятью
  книгами. Если вы создавали и удаляли книги, пересоздайте базу: удалите
  `library.db` и выполните `dotnet ef database update --project src/Practice12`.

## Критерии оценки

| Критерий | Баллы |
| --- | --- |
| Решение `Practice12` собирается, проекты и пространства имён переименованы | 5 |
| Начальные данные: 10 книг, миграция применена | 10 |
| Query-параметры прочитаны через `BookQuery` и `[AsParameters]` | 5 |
| Сортировка по whitelist, `ThenBy`, неизвестное поле - 400 | 15 |
| Фильтрация по `author`, `year`, `yearFrom`, `yearTo`, проверка диапазона | 15 |
| Поиск `q` по названию и автору | 10 |
| Пагинация `page`/`pageSize` с проверкой границ | 10 |
| Метаданные `items`, `total`, `page`, `pageSize`, `totalPages` | 10 |
| Крайние случаи: пустой результат, страница за пределами | 5 |
| Интеграционные тесты на всё, 24 теста зелёные | 10 |
| Отчёт по варианту и ответы на контрольные вопросы | 5 |
| **Итого** | **100** |

## Контрольные вопросы

1. **Зачем проверять `orderBy` по whitelist, а не подставлять строку клиента
   в `OrderBy`?**
   **Ответ.** Имя поля из запроса - недоверенный ввод. Подстановка строки в
   дерево выражений позволяет сортировать по служебным полям, а
   неизвестное поле приводит к исключению и коду 500 вместо понятного 400.
   Whitelist оставляет клиенту только разрешённые варианты и делает
   поведение предсказуемым.

2. **Почему `CountAsync` вызывается до `Skip` и `Take`?**
   **Ответ.** `total` - это размер всей выборки после фильтров, а не размер
   страницы. Если посчитать после `Skip`/`Take`, в `total` попадёт число
   элементов на странице, и `totalPages` будет неверным.

3. **Что вернуть, если `page` больше числа страниц?**
   **Ответ.** 200 с пустым `items`, исходными `total` и `totalPages`.
   Коллекция существует, страница просто пуста. 404 означал бы, что
   ресурса нет, и клиент не смог бы отличить неверную страницу от
   удалённого ресурса.

4. **Зачем `[AsParameters]`, если можно перечислить параметры в
   обработчике?**
   **Ответ.** `[AsParameters]` собирает query-параметры в один класс:
   обработчик не разрастается на десять аргументов, а контракт, валидация и
   значения по умолчанию живут в одном месте. Свойства привязываются по
   имени к параметрам строки запроса.

5. **Почему `pageSize` ограничен сверху?**
   **Ответ.** Размер страницы задаёт клиент, и без предела `pageSize=100000`
   вернёт почти всю таблицу: это трата памяти, времени и канала. Ограничение
   превращает запрос в предсказуемую нагрузку и защищает сервер от
   случайного и злонамеренного исчерпания ресурсов.

6. **Почему фильтры и сортировку применяют к `IQueryable` до
   `ToListAsync`?**
   **Ответ.** `IQueryable` хранит описание запроса, и EF Core переводит его
   в один SQL-запрос. Если материализовать список раньше, `WHERE` и
   `ORDER BY` выполнятся в памяти C#: из базы приедут все строки, а
   фильтрация перестанет использовать индексы.

7. **Почему каждый тест создаёт свежую базу через `EnsureDeleted` и
   `EnsureCreated`?**
   **Ответ.** Тесты делят одну фабрику и одно соединение SQLite в памяти.
   Без пересоздания изменения одного теста (созданная или удалённая книга)
   влияли бы на ожидания другого, и результат зависел бы от порядка
   запуска. Свежая база с начальными данными делает каждый тест
   независимым и воспроизводимым.

## Требования к репозиторию

- Решение лежит в `solutions/practice-12`, проекты - в `src/Practice12` и
  `tests/Practice12.Tests`.
- Файлы `library.db`, `library.db-shm`, `library.db-wal` и каталоги `bin`,
  `obj` не коммитятся.
- Тесты детерминированные: используют SQLite в памяти, не ходят в сеть и
  не требуют запущенного приложения.
- Имена query-параметров и поля ответа заданы контрактами `BookQuery` и
  `PagedResult`, а не рассыпаны строками по обработчику.
- Отчёт по варианту содержит номер варианта, команду проверки и её вывод.
- Строки кода не длиннее 80 символов, как и в остальных материалах курса.

## Материалы

- `course/chapter-04/practice-11.md` - практика «Разработка REST API»:
  Minimal API, EF Core, DTO и интеграционные тесты.
- `course/chapter-04/lecture-05.md` - лекция «Entity Framework Core. ORM
  для C#»: `DbContext`, LINQ-запросы и их трансляция в SQL.
- <https://learn.microsoft.com/aspnet/core/fundamentals/minimal-apis> -
  Minimal API, включая привязку параметров и `[AsParameters]`.
- <https://learn.microsoft.com/ef/core/querying/> - запросы EF Core:
  фильтрация, сортировка, пагинация.
- <https://learn.microsoft.com/aspnet/core/test/integration-tests> -
  интеграционные тесты с `WebApplicationFactory`.
- <https://learn.microsoft.com/aspnet/core/fundamentals/openapi/aspnetcore-openapi> -
  OpenAPI в ASP.NET Core.
