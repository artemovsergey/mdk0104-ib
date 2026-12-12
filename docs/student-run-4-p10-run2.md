---
object: course/chapter-04/practice-10.md
verdict: нет
reviewer: methodist-agent
object_sha: sha256:8b6a61a0fb41acfbb9a4c550ceb7ffaa16a54e15abfcf129ee522cf7db1ca10a
reviewed_at: 2026-12-12
---

# Прогон в режиме студента: практика 4-p10 «Конфигурирование базы данных»

Каталог прогона: `/tmp/opencode/student-4-p10` (чистый). Окружение:
.NET SDK 10.0.402, EF Core 10.0.0, SQLite (`sqlite3`), xUnit, глобальный
`dotnet-ef` 11.0.1. Практика пройдена буквально по тексту; в лекцию, эталон
`solutions/practice-10` и его тесты не заглядывал.

## Итог по шагам

| Шаг | Результат | Время | Что произошло |
|-----|-----------|-------|----------------|
| 1. Проект и конфигурация | прошёл | ~1 мин | Вывод совпал дословно: `Среда: Development`, `Строка подключения: Data Source=shop.db`. `bin/Debug/net10.0/appsettings.json` на месте. |
| 2. DbContextOptions | прошёл | ~1,5 мин | Три строки вывода совпали, `ContextTests` 1/1, `grep OnConfiguring` — код 1, пусто. |
| 3. Модель и ограничения | прошёл | ~1 мин | `ModelTests` 3/3. |
| 4. Связи и OnDelete | прошёл | ~1 мин | `RelationshipTests` 2/2. |
| 5. Преобразования и owned types | прошёл | ~1 мин | `ConversionTests` 3/3; приложение из своего каталога печатает `Контекст использует: Data Source=shop.db`. |
| 6. HasData и две миграции | прошёл | ~2,5 мин | `dotnet ef` сначала упал с `.NET location: Not found` — помог документированный обход `DOTNET_ROOT="$HOME/.dotnet"` + `$HOME/.dotnet/tools` в `PATH`. Обе миграции применились, данные товаров после второй сохранились, `PRAGMA table_info(Products)` показал `Description`. `SeedingTests` 2/2, `MigrationTests` 1/1. |
| 7. Логирование | **не прошёл** | ~1,5 мин | Команда проверки `dotnet run --project src/Practice10` из корня решения падает с `Unhandled exception ... SQLite Error 1: 'no such table: Products'`. `LoggingTests` 1/1 зелёный; запуск из `src/Practice10` даёт ровно ожидаемый лог с `[Parameters=[@sku='?'` и `Найден товар: Клавиатура`. |
| 8. Среды | прошёл | ~1,5 мин | Три строки сред совпали: `shop-dev.db`, `shop-prod.db`, `override.db`. Полный прогон `dotnet test Practice10.slnx` — 16/16. |

Итого около 11 минут машинного времени (по отметкам создания файлов и
выводу команд; у человека займёт больше).

## Находки

1. **major.** `course/chapter-04/practice-10.md:1345` (проверка шага 7):
   «**Проверка.** Запустите `dotnet run --project src/Practice10` и найдите в
   выводе строку `[Parameters=[@sku='?'`».
   `dotnet run --project` не меняет рабочий каталог: относительный
   `Data Source=shop.db` разрешается от корня решения, где нет
   мигрированной базы, и приложение падает с `no such table: Products`
   (проверено фактическим запуском). Это прямо противоречит предупреждению
   шага 1 (строки 276–279) о том, что из корня через `--project` приложение
   «откроет пустую базу в корне и упадёт с `no such table`».
   Хуже того, проверка формально «проходит»: строка `[Parameters=[@sku='?'`
   есть и в логе упавшей команды, поэтому по формулировке шага крах не
   поймать. Исправление: заменить команду на
   `cd src/Practice10 && dotnet run` (как в шагах 1, 5) либо явно указать,
   что запускать нужно из каталога проекта.

2. **minor.** Каждая сборка печатает десятки предупреждений `NU1903`/`NU1902`
   об уязвимых транзитивных пакетах (`SQLitePCLRaw.lib.e_sqlite3` 2.1.11 и
   другие). Это не дефект текста практики, но студент увидит стену
   предупреждений; можно упомянуть в шаге 1, что они не влияют на работу.

## Что было непонятно

- Шаг 6: первое падение `dotnet ef` с `.NET location: Not found` выглядит
  пугающе, но примечание в тексте прямо описало причину и обход — сработало.
- Шаг 7: неясно, почему приложение падает, хотя текст шага 1 уже объяснял
  поведение относительного пути. Ожидаемый лог в тексте показывает успешный
  запрос, поэтому крах из команды проверки выглядит неожиданным.
- Остальные шаги неоднозначностей не вызвали: все ожидаемые выводы, включая
  `Price|TEXT` в `PRAGMA table_info`, совпали дословно.

## Ключевые прогоны

| Команда | Результат |
|---------|-----------|
| `dotnet test --filter "FullyQualifiedName~ModelTests"` | Passed 3/3 |
| `dotnet test --filter "FullyQualifiedName~RelationshipTests"` | Passed 2/2 |
| `dotnet test --filter "FullyQualifiedName~ConversionTests"` | Passed 3/3 |
| `dotnet ef migrations add InitialCreate && dotnet ef database update` | InitialCreate применена |
| `dotnet ef migrations add AddProductDescription && dotnet ef database update` | предупреждение о возможной потере данных, данные сохранены |
| `dotnet test --filter "FullyQualifiedName~SeedingTests"` | Passed 2/2 |
| `dotnet test --filter "FullyQualifiedName~MigrationTests"` | Passed 1/1 |
| `dotnet test --filter "FullyQualifiedName~LoggingTests"` | Passed 1/1 |
| `dotnet test Practice10.slnx` | Passed 16/16 |
