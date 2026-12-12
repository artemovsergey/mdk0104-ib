---
object: course/chapter-03/practice-08.md
object_id: 3-p8
verdict: после исправлений
rubric: material-practice@1
object_sha: sha256:cc07f43f4595125fa9cc27e1b96b9a35da284c046f0c494f5ac34dd79cccb7c7
reviewed_at: 2026-12-12
reviewer: methodist-agent
model: subq-savant-1.4-free
rework: 0
return_to: 3-p8
scores:
  outcomes: 4
  walkthrough: 5
  variants: 3
  reference: 5
  criteria: 5
  environment: 4
---

Рубрика: material-practice@1

## Оценки

| Критерий | Оценка | Порог | Чем подтверждено |
|----------|--------|-------|------------------|
| outcomes | 4 | 4 | `practice-08.md:8` и `plan.yml:252-254` совпадают (ПК 1.3, ОК 05), пререквизит 3-l4 назван (`practice-08.md:21-22`). Но тема РП перечисляет другой набор ОК (`rp.yml:120`), а `ConfigureAwait(false)`, `SynchronizationContext`, `WhenAny`, `Task.Yield` и `AggregateException` в лекции-опоре не разобраны (rg по `lecture-04.md`: совпадение только `async void`, строка 358). |
| walkthrough | 5 | 5 | `docs/student-run-3-p8.md`: verdict «да», `object_sha` совпадает с текущим; все 8 шагов пройдены за 1 мин 58 с, блокеров нет. |
| variants | 3 | 4 | 15 вариантов одного контракта, но инструкции меняют код и не требуют обновить утверждения тестов; вариант 1 заявляет сумму 60 (`practice-08.md:1211`), а `ToolCompareTests.cs:13` ждёт 6. |
| reference | 5 | 5 | `dotnet test solutions/practice-08/Practice08.slnx`: 19/19, код 0; 10 файлов src и 8 файлов тестов дословно совпадают с листингами практики. TODO-заготовки в репозитории нет, поэтому часть «красные на TODO» проверить нечем. |
| criteria | 5 | 4 | 10 критериев, сумма 100 (10+10+10+10+15+10+10+15+5+5), каждый проверяем тестами или прогоном (`practice-08.md:1232-1246`). |
| environment | 4 | 4 | Относительные пути, .NET SDK 10.0 назван (`practice-08.md:120`), есть вариант команд для PowerShell (`134-135`), секретов нет. Версии NuGet-пакетов не зафиксированы. |

## Находки

| Severity | Место | Проблема | Что сделать | Чем подтверждено |
|----------|-------|----------|-------------|------------------|
| major | `course/chapter-03/practice-08.md:1198-1205` | Инструкции варианта меняют значения в коде и разделитель, но не требуют обновить тесты. `BatchRunnerTests` ждёт 20 и `[10, 20, 30]`, `ReportBuilderTests` — `"; "`, `ToolCompareTests` — сумму 6; после варианта 2 и далее `dotnet test` станет красным. Исключение — отмена: там тест править велено (`1200`). | Добавить пункт «обновите ожидаемые значения в тестах `BatchRunnerTests`, `ReportBuilderTests`, `ToolCompareTests`» или вынести параметры варианта в общий файл. | `practice-08.md:1198-1205`; `solutions/practice-08/tests/Practice08.Tests/BatchRunnerTests.cs:37-38`; `ReportBuilderTests.cs:11`; `ToolCompareTests.cs:13`; прогон `dotnet test` — 19/19 на базовом эталоне. |
| major | `course/chapter-03/practice-08.md:1207` | Утверждение «Эталон проверен на варианте 1» неверно для `ToolCompare`: вариант 1 требует сумму 60 (`1211`), а эталон и тест дают 6. | Исправить утверждение или привести `ToolCompare` к данным варианта 1. | `practice-08.md:1207`, `1211`; `solutions/practice-08/src/Practice08/ToolCompare.cs:23`; `ToolCompareTests.cs:13`. |
| minor | `course/chapter-03/practice-08.md:124` | После шага 1 оболочка остаётся в `solutions/practice-08`, а шаг 8 требует запуск «из корня курса»; явного `cd ../..` нет. | Добавить `cd ../..` перед командами шага 8. | `practice-08.md:124`, `1173-1175`; `docs/student-run-3-p8.md:57-59`. |
| minor | `course/chapter-03/practice-08.md:193-201` | Ожидаемый вывод создания проектов опускает строки восстановления (`Restoring ...`, `Restore succeeded`), которые реально печатает `dotnet`. | Добавить многоточие или строку о выводе восстановления. | `docs/student-run-3-p8.md:53-56`. |
| minor | `course/chapter-03/practice-08.md:915-916` | В `DeadlockLab.RunNoContext` переменная `finishedWithoutPump` передаётся в поле `FinishedAfterPump`, а тест проверяет именно `FinishedAfterPump`; имя вводит в заблуждение. | Переименовать поле или переменную (либо добавить комментарий). | `practice-08.md:915-916`, `943`; `solutions/practice-08/src/Practice08/DeadlockLab.cs`; `docs/student-run-3-p8.md:60-64`. |
| minor | `syllabus/rp.yml:120` | Тема «Многопоточность и асинхронность» перечисляет ОК 01, ОК 02, ОК 09, а практика, `plan.yml` и КТП заявляют ОК 05; ОК 05 появляется только на уровне раздела (`rp.yml:104`). | Согласовать перечень ОК темы с `plan.yml`. | `rp.yml:104`, `120`; `practice-08.md:8`; `plan.yml:252-254`. |
| minor | `course/chapter-03/lecture-04.md` (3-l4) | В лекции-опоре нет `ConfigureAwait(false)`, `SynchronizationContext`, `WhenAny`, `Task.Yield`, `AggregateException` — на них опираются шаги 1, 3, 5 и 7. Практика объясняет их сама, поэтому блокером это не является. | Добавить разбор в лекцию при следующей ревизии. | rg по `lecture-04.md`: совпадение только `async void` (строка 358). |

`return_to: 3-p8` — дефект, влияющий на вердикт (варианты), находится в самой практике. Расхождение РП и пробел лекции отмечены как minor и не требуют остановки проверки.

## Прогоны

| Команда | Код | Итог |
|---------|-----|------|
| `python3 scripts/pipeline.py sha course/chapter-03/practice-08.md` | 0 | `sha256:cc07f43f4595125fa9cc27e1b96b9a35da284c046f0c494f5ac34dd79cccb7c7` — совпадает с `object_sha` в `docs/student-run-3-p8.md` |
| `python3 scripts/check_materials.py .` | 0 | ошибок нет, 4 предупреждения (не написаны презентации); к практике претензий нет |
| `python3 scripts/exec_examples.py . --only course/chapter-03/practice-08.md` | 0 | файлов 1, ошибок 0, предупреждений 0 |
| `dotnet test solutions/practice-08/Practice08.slnx` | 0 | `Passed! - Failed: 0, Passed: 19, Skipped: 0, Total: 19` |
| `python3 scripts/check_links.py` | 0 | локальных ссылок 45, битых 0; `dist/site` не собран, проверка сайта пропущена |

## Прогон в режиме студента

`docs/student-run-3-p8.md` — verdict «да», `object_sha` совпадает с проверяемой версией. Все 8 шагов пройдены, ожидаемые числа тестов и вывод `dotnet run` воспроизведены, блокеров нет. Замечания прогона (навигация, ожидаемый вывод, имена полей) учтены как minor в таблице находок. Варианты в прогоне не выполнялись, поэтому раздел «Варианты заданий» остаётся непроверенным на проходимость.

**Можно ли отдавать преподавателю:** после исправлений.
