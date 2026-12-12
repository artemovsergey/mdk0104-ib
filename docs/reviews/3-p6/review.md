---
object: course/chapter-03/practice-06.md
object_id: 3-p6
verdict: нет
rubric: material-practice@1
object_sha: sha256:55b5f2dbab464aa61150afa3513db7397d60c7523a5d42eff0c6b8ff84401eeb
reviewed_at: 2026-12-12
reviewer: methodist-agent
model: subq-savant-1.4-free
rework: 0
return_to: 3-p6
scores:
  outcomes: 4
  walkthrough: 4
  variants: 5
  reference: 4
  criteria: 4
  environment: 4
---

Рубрика: material-practice@1

## Оценки

| Критерий | Оценка | Порог | Чем подтверждено |
|----------|--------|-------|------------------|
| outcomes | 4 | 4 | ПК 1.3 и ОК 07 совпадают с `plan.yml:227–228` и `syllabus/outcomes.yml`, практика тренирует именно их (потоки, синхронизация, пул потоков); пререквизит лекции-04 назван в тексте `:25–26`, но не в метаданных `:7` |
| walkthrough | 4 | 5 | Прогон есть: все 8 шагов, 17 тестов, 409 с; но его `object_sha` `f22d40…` не совпадает с текущим `55b5f2…` — прогон не покрывает проверяемый текст |
| variants | 5 | 4 | 15 строк одного контракта `:1101–1129`; все суммы диапазонов и произведения потоков на инкременты пересчитаны вручную и верны, строки самодостаточны |
| reference | 4 | 5 | `dotnet test solutions/practice-06/Practice06.slnx` — 17/17 зелёные; но `MutexCounterTests.cs:5–23` не проверяет `MutexCounter`, а эталон не соответствует варианту 1 по итогам `Mutex` и `ThreadTaskCompare` |
| criteria | 4 | 4 | 12 критериев `:1131–1146`, сумма ровно 100, формулировки измеримы; не 5: критериев больше рекомендуемых 2–5 и часть перекрывается с «Все 17 тестов проходят» |
| environment | 4 | 4 | Пути нейтральные, секретов и `sudo` нет, скриншоты `:1189` существуют (3 PNG 3200×1800); не 5: версия SDK не названа, команды шага 1 рассчитаны на Unix-оболочку |

## Находки

| Severity | Место | Проблема | Что сделать | Чем подтверждено |
|----------|-------|----------|-------------|------------------|
| blocker | `docs/student-run-3-p6.md:5` | Прогон сделан для версии `f22d40…`, текущая практика — `55b5f2…`: для проверяемого текста прогона нет | Перепройти текущую версию и перезаписать прогон с `object_sha` текущей практики | `python3 scripts/pipeline.py sha` → `55b5f2…`; `scripts/pipeline.py` (`student_run_ok`) отклоняет такой прогон: «практика изменилась после прогона»; mtime прогона 04:21:02 раньше mtime практики 04:22:46 |
| major | `solutions/practice-06/tests/Practice06.Tests/MutexCounterTests.cs:5–23` | `Mutex_ReentrantDlyaOdnogoPotoka` создаёт собственный `new Mutex()` и не обращается к `MutexCounter`: пройдёт и на пустом классе, поэтому 10 баллов критерия «реентерабельность показана» не проверяют работу студента | Переписать тест на API `MutexCounter` (например, метод, который повторно захватывает мьютекс внутри счётчика, и проверка счётчика после этого) | Чтение теста: `MutexCounter` в нём не упоминается; `dotnet test` на эталоне — 17/17 |
| major | `course/chapter-03/practice-06.md:1107` | «Эталон соответствует варианту 1» неверно: в эталоне `Mutex` и `ThreadTaskCompare` считают 4×10 000 = 40 000, а вариант 1 требует 4×25 000 = 100 000 | Согласовать константы эталона с вариантом 1 или исправить утверждение и таблицу | `solutions/practice-06/src/Practice06/Program.cs:48` (`MutexCounter.Run(threads, 10_000)`) и `ThreadTaskCompare.cs:11–12` против `practice-06.md:1111`; `MutexCounterTests.cs:29` ждёт 40 000 |
| major | `course/chapter-03/practice-06.md:860–863` | Проверка «уберите второй `ReleaseMutex` → исключение» неверна: на .NET 10 dispose мьютекса, удерживаемого потоком, не бросает исключение, тест остаётся зелёным | Переписать проверку: исключение даёт лишний `ReleaseMutex` или `ReleaseMutex` из чужого потока (`ApplicationException`), а не отсутствие второго `Release` | Проба на .NET 10 (`/tmp/opencode/mutexprobe`, код 0): без второго `ReleaseMutex` — «без исключения»; лишний `ReleaseMutex` — `ApplicationException`; `ReleaseMutex` из чужого потока — необработанное `ApplicationException` в том потоке |
| minor | `course/chapter-03/practice-06.md:7`, `plan.yml:220` | `prerequisites: []`, хотя `:25–26` называют обязательной лекцию-04 «Процессы и потоки» | Заполнить `prerequisites` (3-l4) или убрать обязательность лекции из текста | `practice-06.md:25–26`; `plan.yml:220` |
| minor | `course/chapter-03/practice-06.md:132–139` | Команды шага 1 рассчитаны на Unix-оболочку (`rm`, продолжение строки `\`); версия SDK не названа, поэтому на SDK 8/9 `dotnet new sln` создаст `.sln`, а оговорка стоит только в `:213–215` уже после команд | Дать варианты для PowerShell/cmd и назвать SDK (10.0) или `dotnet new sln --format slnx` | `practice-06.md:132–139`, `:213–215`; `syllabus/rp.yml` — лаборатория Visual Studio (Windows) |

## Прогоны

| Команда | Код | Итог |
|---------|-----|------|
| `python3 scripts/pipeline.py sha course/chapter-03/practice-06.md` | 0 | `sha256:55b5f2dbab464aa61150afa3513db7397d60c7523a5d42eff0c6b8ff84401eeb` |
| `python3 scripts/check_materials.py .` | 0 | ошибок нет, предупреждений 4 (презентации 1–4 не написаны, 7 заготовок); к practice-06 претензий нет |
| `python3 scripts/exec_examples.py . --only course/chapter-03/practice-06.md` | 0 | файлов 1, ошибок 0, предупреждений 0 |
| `dotnet test solutions/practice-06/Practice06.slnx` | 0 | Passed 17, Failed 0, Skipped 0, Total 17 (net10.0) |
| `python3 scripts/check_links.py` | 0 | сайт не собран; локальных ссылок 34, битых 0 |
| `dotnet run` — проба `Mutex` и `ThreadState` (`/tmp/opencode/mutexprobe`) | 0 | без второго `ReleaseMutex` исключения нет; лишний `ReleaseMutex` — `ApplicationException`; после `Join` — `ThreadStateException`; у запущенного потока `IsBackground`/`Priority` меняются без исключения (текст `:99–101`, `:393–394` верен) |

**Можно ли отдавать преподавателю:** нет
