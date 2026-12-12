---
object: course/chapter-04/practice-11.md
verdict: да
reviewer: methodist-agent
object_sha: sha256:592dfa3ef51119bfa1436e65e96c6635aff77ded1332d18bcf15923757999792
reviewed_at: 2026-12-12
---

# Прогон практики 17 (4-p11) в режиме «слепой студент»

Практика пройдена буквально по тексту от шага 1 до шага 8 в чистом каталоге
`/tmp/opencode/student-4-p11`. Лекция, эталон и его тесты не открывались.
Все обязательные проверки шагов сошлись; итоговый прогон тестов зелёный.
Найдены две неточности текста, обе не блокируют работу.

## Итог по шагам

| Шаг | Что проверялось | Результат | Время |
|-----|-----------------|-----------|-------|
| 1 | Решение, проекты, пакеты, сборка | прошёл | ~11 мин (в основном restore NuGet) |
| 2 | Модель, DTO, контекст, запуск | прошёл | ~1,5 мин |
| 3 | HasData, миграция, данные в SQLite | прошёл | ~15 с |
| 4 | GET списка и одной книги, 404 | прошёл | ~25 с |
| 5 | POST 201 + Location, валидация 400 | прошёл | ~12 с |
| 6 | PUT и DELETE, 204/404 | прошёл | ~1 мин |
| 7 | MapGroup, OpenAPI | прошёл (с оговоркой) | ~12 с |
| 8 | Интеграционные тесты | прошёл | ~20 с |

## Подробно

### Шаг 1. Решение и проекты

Команды выполнены из `solutions/practice-11` внутри чистого каталога.
`dotnet new sln --format slnx` на SDK 10.0.402 сработал. `dotnet new webapi`
и `dotnet new xunit` создали проекты, `dotnet sln add` подхватил оба.
Пакеты EF Core Sqlite/Design 10.0.0 и `Microsoft.AspNetCore.Mvc.Testing`
10.0.0 встали из NuGet.

- Сборка: `Build succeeded`, 0 ошибок, 8 предупреждений.
- Предупреждения `NU1902`/`NU1903` действительно есть и действительно не
  мешают — текст практики (строки 213–215) их корректно описывает.
- Замечание: первый restore занял около трёх минут из-за сети; это не
  дефект текста.

### Шаг 2. Модель, контракты, контекст

Файлы `Book.cs`, `BookContracts.cs`, `LibraryContext.cs` созданы по тексту,
строка подключения добавлена в `appsettings.json` с сохранением `Logging`
и `AllowedHosts`, `Program.cs` заменён заготовкой.
`dotnet build` — `Build succeeded`. Запуск
`dotnet run --project src/Practice11 --urls http://localhost:5000` напечатал
`Now listening on: http://localhost:5000`.

### Шаг 3. Начальные данные и миграция

`HasData` добавлен в `OnModelCreating`, `dotnet ef migrations add
InitialCreate` и `dotnet ef database update` прошли (`Done.`).
`sqlite3 ... "select Id, Title, Author, Year from Books;"` выдал ровно три
ожидаемые строки, `count(*)` = 3, в `__EFMigrationsHistory` есть
`InitialCreate` (с временной меткой создания).

### Шаг 4. Чтение

Обработчики `GET /api/books` и `GET /api/books/{id:int}` добавлены,
локальная функция `ToDto` — после `app.Run()`. Результаты `curl` совпали с
текстом: список из трёх книг в порядке `id` и только поля DTO, книга 1
отдаётся, `/api/books/999` — пустой 404.

### Шаг 5. POST и валидация

`BookValidator` и обработчик `MapPost` добавлены. Проверено:

- корректный POST — `201`, заголовок `Location: /api/books/4`
  (при повторном POST — `/api/books/5`, это нормально);
- GET по `Location` возвращает созданную книгу с `"isbn": null`;
- невалидный POST (`title` пустой, `year` 3000) — `400`,
  `Content-Type: application/problem+json`, в теле `errors` с ключами
  `title` и `year`;
- после невалидного запроса длина списка не изменилась.

### Шаг 6. PUT и DELETE

`MapPut` и `MapDelete` добавлены. Проверено: PUT книги 4 — `204`, GET
показывает новые значения; PUT `/api/books/999` — `404`; DELETE книги 4
дважды — `204`, затем `404`; GET после удаления — `404`.

### Шаг 7. MapGroup и OpenAPI

Группа `var books = app.MapGroup("/api/books").WithTags("Books");` добавлена,
все пять регистраций переведены на `books.Map...("/"...)`.
`dotnet build` успешен. `/openapi/v1.json` содержит оба пути:

```text
"/api/books": {
"/api/books/{id}": {
```

Замечание по запуску: OpenAPI публикуется только в среде Development
(это описано в разделе «Если пошло не так»). При запуске собранной DLL
напрямую без профиля `dotnet run` пришлось явно задать
`ASPNETCORE_ENVIRONMENT=Development`; с `dotnet run` из текста этого не
требуется.

### Шаг 8. Интеграционные тесты

`public partial class Program { }` добавлен, `ApiFactory.cs` и
`BooksApiTests.cs` созданы по тексту. Прогон из корня:

```text
Passed!  - Failed: 0, Passed: 10, Skipped: 0, Total: 10
```

Фильтр `FullyQualifiedName~CreateBook` — `Passed: 3`. Код возврата 0.

## Находки

| Severity | Место | Проблема | Предложение |
|----------|-------|----------|-------------|
| minor | `practice-11.md:432-440` (шаг 4) | Текст велит добавить четыре `using`, но `Microsoft.EntityFrameworkCore` и `Practice11.Data` уже добавлены в `Program.cs` на шаге 2 (строки 299-300). Буквальная вставка всех четырёх даёт предупреждение CS0105 о повторной директиве. | Сказать «добавьте недостающие `using Practice11.Contracts;` и `using Practice11.Models;`» или перечислить только их. |
| minor | `practice-11.md:812` (шаг 7) | «Повторите curl из шагов 4-6: адреса и коды ответов не изменились» — после шага 6 книга 4 удалена, поэтому повторные `PUT` и `DELETE` по `/api/books/4` дают 404, а не 204 из ожидаемого вывода шага 6. | Уточнить «кроме удалённой на шаге 6 книги» или предложить пересоздать базу перед повтором. |

## Что было непонятно

- Шаг 7: не сказано, что `/openapi/v1.json` доступен только в среде
  Development; это объяснено лишь в разделе «Если пошло не так». Для
  студента, запускающего приложение не через `dotnet run`, это ловушка.
- Шаг 8: `cd ../..` предполагает, что студент остался в
  `solutions/practice-11`. Если он запускал приложение из
  `src/Practice11`, путь приведёт не туда. Не блокирует, но стоит
  оговорить «из корня репозитория».

## Окружение прогона

- .NET SDK 10.0.402, ASP.NET Core 10.0.13, EF Core 10.0.0
- dotnet-ef 10.0.0, SQLite 3.x, curl, python3
- Linux (Ubuntu 24.04), каталог `/tmp/opencode/student-4-p11`

**Можно ли отдавать студентам:** да; найденные неточности стоит поправить
при следующей ревизии текста.
