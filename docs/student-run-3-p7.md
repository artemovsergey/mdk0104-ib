---
object: course/chapter-03/practice-07.md
verdict: да
reviewer: methodist-agent
object_sha: sha256:15c4c795c46f362bf22a52d9f53743aecaac491c4b8b72344bb5168f0705a5de
reviewed_at: 2026-12-12
---

Рубрика: material-practice@1

# Прогон практики 3-p7 «Синхронизация потоков (lock, Monitor, Mutex)» в режиме слепого студента

**Окружение:** Linux, .NET SDK 10.0.402 (`net10.0`), чистый каталог
`/tmp/opencode/student-3-p7`. Текст практики читался буквально; лекция,
`solutions/practice-07/` и его тесты не открывались.

**Итог:** все 8 шагов пройдены, `dotnet test` — 16 из 16 тестов зелёные,
`dotnet run --project src/Practice07` напечатал отчёт, совпадающий с ожидаемым
(кроме недетерминированного числа в строке «без защиты», что текст практики
прямо объясняет).

## По шагам

Суммарное время команд по шагам (замер `date` вокруг прогона): шаг 1 — 22 с
(создание решения и первый restore дольше остальных), шаги 2–7 — по 4 с,
полный набор тестов и запуск программы (шаг 8) — по 4 с. Итого около 55 с
машинного времени; остальное время ушло на чтение текста и набор файлов.

| Шаг | Статус | Время команд | Что проверено |
|-----|--------|--------------|---------------|
| 1. Решение и гонка данных | прошёл | 22 с | `dotnet new sln --format slnx`, console + xunit, ссылки, `RaceCounterTests`: `Passed: 2` |
| 2. `lock` | прошёл | 4 с | `SafeCounterTests`: `Passed: 1` |
| 3. `Monitor` | прошёл | 4 с | `MonitorCounterTests`: `Passed: 2` |
| 4. Очередь на `Wait`/`Pulse` | прошёл | 4 с | `SlotQueueTests`: `Passed: 2`, зависаний нет |
| 5. Взаимная блокировка | прошёл | 4 с | `DeadlockDemoTests`: `Passed: 2` |
| 6. `Mutex` | прошёл | 4 с | `MutexCounterTests`: `Passed: 3` |
| 7. `SemaphoreSlim` и `ReaderWriterLockSlim` | прошёл | 4 с | `OtherPrimitivesTests`: `Passed: 3` |
| 8. Сравнение и `Program.cs` | прошёл | 8 с | `dotnet test`: `Passed: 16`; `dotnet run`: все счётчики 100000 |

## Наблюдения и непонятные места

Это не дефекты (ни один шаг не застрял), а места, где текст можно улучшить:

1. **Шаг 1, формулировка про SDK.** «формат `slnx` поддерживает .NET SDK 9+,
   здесь 10.0» — понятно только из контекста, что «здесь 10.0» про версию SDK
   на машине. На 10.0.402 команда `--format slnx` прошла без предупреждений.
2. **Шаг 1, ожидаемый вывод.** В фрагменте нет строк restore и
   «Processing post-creation actions…», которые реально печатаются. Это
   подано как фрагмент, поэтому не сбивает, но полный вывод длиннее.
3. **Шаг 4, второй тест.** `Put_NaPolnojOcheredi_Zhdet` крутится в цикле по
   `ThreadState.WaitSleepJoin`. На прогоне прошло быстро, но конструкция
   зависит от планировщика; текст объясняет, зачем она нужна, поэтому
   вопросов не возникло.
4. **Шаг 8, ожидаемый вывод.** Число в строке «без защиты» каждый раз новое
   (у меня 83779 вместо 77976) — текст прямо предупреждает об этом. Остальные
   строки совпали одна в одну.
5. **«Требования к репозиторию» и скриншоты.** Пункт «Три скриншота в
   `course/chapter-03/assets/screenshots/3-p7/`» для студента означает класть
   свои снимки в каталог курса, что конфликтует с правилом «не изменяйте
   материалы курса». Для прогона это не мешало: все три файла, на которые
   ссылается текст (`step01-race.png`, `step05-deadlock.png`,
   `step08-final.png`), в каталоге есть. Сами изображения в текстовом режиме
   не проверялись.

## Прогоны

| Команда | Код | Итог |
|---------|-----|------|
| `dotnet test --nologo --filter "FullyQualifiedName~RaceCounterTests"` | 0 | `Passed: 2` |
| `dotnet test --nologo --filter "FullyQualifiedName~SafeCounterTests"` | 0 | `Passed: 1` |
| `dotnet test --nologo --filter "FullyQualifiedName~MonitorCounterTests"` | 0 | `Passed: 2` |
| `dotnet test --nologo --filter "FullyQualifiedName~SlotQueueTests"` | 0 | `Passed: 2` |
| `dotnet test --nologo --filter "FullyQualifiedName~DeadlockDemoTests"` | 0 | `Passed: 2` |
| `dotnet test --nologo --filter "FullyQualifiedName~MutexCounterTests"` | 0 | `Passed: 3` |
| `dotnet test --nologo --filter "FullyQualifiedName~OtherPrimitivesTests"` | 0 | `Passed: 3` |
| `dotnet test --nologo` | 0 | `Passed: 16` |
| `dotnet run --project src/Practice07` | 0 | все счётчики 100000, потоки завершены |

**Можно ли отдавать преподавателю:** да.
