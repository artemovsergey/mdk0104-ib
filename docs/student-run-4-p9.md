---
object: course/chapter-04/practice-09.md
verdict: да
reviewer: methodist-agent
object_sha: sha256:dae6ee3b1b1ecdcf4387fe531937d9f6004ac6d01200205f4bf223f3f7b5437e
reviewed_at: 2026-12-12
---

Рубрика: material-practice@1

# Прогон в режиме «слепой студент»: практика 15 (4-p9)

Окружение прогона: Linux, .NET SDK 10.0.402, sqlite3 3.45.1, чистый каталог
`/tmp/opencode/student-4-p9/practice09`. Открывался только текст практики
`course/chapter-04/practice-09.md`; лекция, эталон и его тесты не открывались.
Вариант не выбирался отдельно: номер бригады не выдан, пройдена базовая
предметная область «Библиотека», совпадающая с вариантом 1.

## Итог

Все 8 шагов пройдены буквально по тексту. Финальный `dotnet test --nologo` из
корня решения: **12 из 12 тестов зелёные** (`LibraryServiceTests` 4,
`MigrationTests` 3, `ScaffoldTests` 3, `ModelTests` 2). Ожидаемые выводы
шагов 2–8 совпали с фактическими, кроме двух отклонений окружения, описанных
ниже.

## По шагам

| Шаг | Итог | Время (по меткам файлов) | Что было |
|-----|------|--------------------------|----------|
| 1. Решение и EF Core | прошёл | ~1 мин | Пакеты 10.0.0 встали, `dotnet list` показал обе ссылки. `dotnet-ef` установился версии **11.0.1**, а не 10.x, как в ожидаемом выводе. |
| 2. Модель и контекст | прошёл | ~1 мин | Вывод программы совпал: 2 сущности, `Author → Authors`, `Book → Books`, `Title: обязательное=True, максимум=200`. |
| 3. Первая миграция | прошёл, но с остановкой | ~2 мин | `dotnet ef` не запустился: apphost не нашёл .NET («.NET location: Not found»). Помогло `export DOTNET_ROOT="$HOME/.dotnet"`; после этого миграция и `database update` прошли, `__EFMigrationsHistory` содержит одну строку, `.schema Books` показывает FK и индексы. |
| 4. CRUD через DbSet | прошёл | ~2 мин | Вывод программы совпал дословно; 4 теста `LibraryServiceTests` зелёные. |
| 5. Вторая миграция | прошёл | ~1 мин | `PRAGMA table_info(Books)` показал `Isbn` последним столбцом, старая строка сохранилась с пустым ISBN; 3 теста `MigrationTests` зелёные. |
| 6. Scaffold из legacy.db | прошёл | ~1 мин | Сгенерированы `Author.cs`, `Book.cs`, `LegacyContext.cs`; связь и имена (`BookId`, `PublishedYear`) совпали с текстом. |
| 7. Сравнение моделей | прошёл | ~1 мин | После правки `TestDatabase` 5 тестов `ScaffoldTests`+`ModelTests` зелёные. |
| 8. Итог и выбор | прошёл | ~1 мин | Полный прогон 12 тестов; `README.md` с выбором подхода записан в `practice09/`. |

Суммарно по меткам файлов прогон занял около 3 минут машинного времени
(08:27:58–08:30:48). У живого студента время будет больше: основные паузы —
ожидание сборок и разбор ошибки `dotnet ef` на шаге 3.

## Находки

| Severity | Место | Проблема | Что сделать | Чем подтверждено |
|----------|-------|----------|-------------|------------------|
| minor | `practice-09.md:148-149` (шаг 1) | Ожидаемый вывод: `Tool 'dotnet-ef' (version 10.x) was successfully installed`. Фактически `dotnet tool install --global dotnet-ef` ставит последнюю версию: получено `Tool 'dotnet-ef' was successfully updated from version '10.0.12' to version '11.0.1'`. Инструменты 11.0.1 с EF Core 10.0.0 отработали, но версия в тексте не закреплена. | Либо закрепить версию (`dotnet tool install --global dotnet-ef --version 10.*`), либо убрать версию из ожидаемого вывода и предупредить о возможном рассинхроне инструментов и рантайма. | Прогон шага 1: вывод `dotnet tool install`. |
| minor | `practice-09.md:178-181` (шаг 1, «Если пошло не так») | При SDK в домашнем каталоге (`~/.dotnet`) команда `dotnet ef` падает ещё до поиска контекста: apphost не находит рантайм, а раздел «Если пошло не так» говорит только про `PATH` и установку инструмента. | Добавить в раздел ошибку `.NET location: Not found` и обход `export DOTNET_ROOT="$HOME/.dotnet"` (или `DOTNET_ROOT` для Windows-установки в профиль). | Прогон шага 3: первый вызов `dotnet ef migrations add` завершился ошибкой apphost; после `DOTNET_ROOT` команда прошла. |
| minor | `practice-09.md:332-333, 737-745, 886-900` | `sqlite3` используется в шагах 3, 5 и 6 как само собой разумеющийся, но нигде не сказано, что его нужно установить. На учебных машинах Windows его может не быть. | Указать в пререквизитах или в шаге 3: установить SQLite CLI (или заменить проверки на `dotnet`/SQL-запрос через EF Core). | Прогон: `sqlite3` 3.45.1 на месте; без него шаги 3, 5, 6 не проверить по тексту. |
| minor | `practice-09.md:147` (шаг 1) | Ожидаемый вывод `Reference '..\..\src\Practice09\Practice09.csproj' added to the project.` написан для Windows; на Linux путь выглядит иначе (`../../src/...`). | Оговорить, что строка зависит от ОС, или привести оба варианта. | Прогон шага 1: на Linux `dotnet add reference` вывел путь с прямыми слэшами. |

## Где было непонятно

- Шаг 1: почему в тексте `dotnet-ef` версии 10.x, а устанавливается 11.x и чем это
  грозит проекту на EF Core 10.0.0. Фактически всё заработало, но студенту это
  неочевидно.
- Шаг 3: ошибка `dotnet ef` про ненайденный .NET выглядит как поломка установки;
  в тексте практики нет ни этого сообщения, ни способа обойти его.
- Шаг 6: предупреждение «More than one DbContext was found» упомянуто заранее, но
  после scaffold оно действительно появится на любой следующей команде
  `dotnet ef` без `--context`; сам scaffold на шаге 6 отработал без него.

## Прогоны

| Команда | Код | Итог |
|---------|-----|------|
| `dotnet run --project src/Practice09` (шаг 2) | 0 | 2 сущности, `Title` обязательный, максимум 200 |
| `dotnet ef migrations add InitialCreate` + `dotnet ef database update` (шаг 3) | 0 | миграция применена, таблицы `Authors`, `Books`, `__EFMigrationsHistory` |
| `dotnet test --filter "FullyQualifiedName~LibraryServiceTests"` (шаг 4) | 0 | 4/4 passed |
| `dotnet ef migrations add AddIsbn` + `dotnet ef database update` (шаг 5) | 0 | столбец `Isbn` добавлен, старая строка сохранена |
| `dotnet test --filter "FullyQualifiedName~MigrationTests"` (шаг 5) | 0 | 3/3 passed |
| `dotnet ef dbcontext scaffold ...` (шаг 6) | 0 | 3 файла в `Scaffolded/` |
| `dotnet test --filter "FullyQualifiedName~ScaffoldTests\|FullyQualifiedName~ModelTests"` (шаг 7) | 0 | 5/5 passed |
| `dotnet test --nologo` (шаг 8) | 0 | 12/12 passed |

**Можно ли отдавать преподавателю:** да (отклонения окружения не блокируют
практику; если практику будут проходить на Windows без `sqlite3` и без
`DOTNET_ROOT`, шаги 3, 5, 6 могут встать).
