---
object: course/chapter-03/practice-08.md
object_id: 3-p8
verdict: да
rubric: material-practice@1
object_sha: sha256:aa13339a63aff89d4752ef3bb5693ab03c7d5b42d85ab1ff8f4af0e2a5e43c8c
reviewed_at: 2026-12-12
reviewer: methodist-agent
model: subq-savant-1.4-free
rework: 1
return_to: none
scores:
  outcomes: 4
  walkthrough: 5
  variants: 4
  reference: 5
  criteria: 5
  environment: 4
---

Рубрика: material-practice@1

## Оценки

| Критерий | Оценка | Порог | Чем подтверждено |
|----------|--------|-------|------------------|
| outcomes | 4 | 4 | `practice-08.md:8` и `plan.yml:252-254` совпадают (ПК 1.3, ОК 05), обе компетенции есть в `syllabus/outcomes.yml:13,33`; пререквизит 3-l4 назван (`practice-08.md:7,21-22`). Замечание по `rp.yml` снято: РП утверждена и в этой перепроверке не меняется. |
| walkthrough | 5 | 5 | `docs/student-run-3-p8.md`: verdict «да», `object_sha` `aa1333…` совпадает с текущей практикой; все 8 шагов пройдены, ожидаемые выводы воспроизведены, блокеров нет. |
| variants | 4 | 4 | 15 вариантов одного контракта (`practice-08.md:1225-1241`), данные и приёмочный критерий у каждого свои; пункты `1207-1218` перечисляют, что менять в `src/` и какие ожидания обновлять в тестах. Не 5: вариант 1 подписан «Учебный эталон», хотя и он требует правки `ToolCompare` (сумма 60 против 6 в эталоне). |
| reference | 5 | 5 | `dotnet test solutions/practice-08/Practice08.slnx`: 19/19, код 0; `dotnet run --project solutions/practice-08/src/Practice08` даёт вывод, дословно совпадающий с ожидаемым на `1152-1175`. TODO-заготовки в репозитории нет, поэтому часть «красные на TODO» проверить нечем — это ограничение эталона, а не текста. |
| criteria | 5 | 4 | 10 критериев, сумма 100 (10+10+10+10+15+10+10+15+5+5), каждый проверяется тестами или прогоном (`practice-08.md:1250-1262`). |
| environment | 4 | 4 | Относительные пути, .NET SDK 10.0 назван (`120`), есть вариант для PowerShell (`134-135`), секретов нет. Версии NuGet-пакетов не зафиксированы — поэтому 4, а не 5. |

## Проверка находок предыдущей проверки

| Severity | Место | Статус | Чем подтверждено |
|----------|-------|--------|------------------|
| major | `practice-08.md:1198-1205` (было) | исправлено | В `1215-1218` теперь есть требование обновить константы в `src/` и ожидаемые значения в `BatchRunnerTests`, `ReportBuilderTests`, `ToolCompareTests`; отмена описана отдельно (`1209-1210`). |
| major | `practice-08.md:1207` (было) | исправлено | `1220-1223` больше не утверждают, что эталон проверен на варианте 1: сказано, что эталон проверен на базовых значениях, а данные варианта отличаются (вариант 1 — сумма 60, эталон и тест — 6), и после выбора варианта нужно обновить и код, и тесты. |
| minor | `practice-08.md:124` (было) | исправлено | Шаг 8 начинается с `cd ../..` (`1177-1181`) перед командами из корня курса. |
| minor | `practice-08.md:193-201` (было) | исправлено | `203-204` поясняют, что строки `Restoring ...` / `Restore succeeded` могут появляться между сообщениями шаблонов. |
| minor | `practice-08.md:915-916` (было) | исправлено | В `DeadlockReport` поля теперь `FinishedBeforePump`, `WorkerFinished`, `Result` (`857-860`); `finishedWithoutPump` передаётся в `WorkerFinished` (`919`), и именно `WorkerFinished` проверяет тест (`946`). Листинг совпадает с `solutions/practice-08/src/Practice08/DeadlockLab.cs`. |
| minor | Скриншоты | исправлено | Все три файла на месте: `course/chapter-03/assets/screenshots/3-p8/step01-async.png`, `step07-deadlock.png`, `step08-final.png` — валидные PNG 3200×1800, ссылки в тексте разрешаются (`check_links.py`: 45 локальных ссылок, битых 0). Содержимое снимков в слепом прогоне не проверялось — это остаётся ограничением прогона, а не текста. |

## Новые находки

Нет.

## Прогоны

| Команда | Код | Итог |
|---------|-----|------|
| `python3 scripts/pipeline.py sha course/chapter-03/practice-08.md` | 0 | `sha256:aa13339a63aff89d4752ef3bb5693ab03c7d5b42d85ab1ff8f4af0e2a5e43c8c` — совпадает с `object_sha` в `docs/student-run-3-p8.md` |
| `python3 scripts/check_materials.py .` | 0 | «ошибок нет, предупреждений 4» — только ненаписанные презентации, к практике претензий нет |
| `python3 scripts/exec_examples.py . --only course/chapter-03/practice-08.md` | 0 | «файлов 1, ошибок 0, предупреждений 0» |
| `dotnet test solutions/practice-08/Practice08.slnx` | 0 | `Passed! - Failed: 0, Passed: 19, Skipped: 0, Total: 19` |
| `python3 scripts/check_links.py` | 0 | 45 локальных ссылок, битых 0; `dist/site` не собран, проверка сайта пропущена |
| `dotnet run --project solutions/practice-08/src/Practice08` | 0 | Отчёт совпадает с ожидаемым (`1152-1175`), включая `WhenAll сумма: 6` и `ConfigureAwait(false): True, итог 40` |

## Прогон в режиме студента

`docs/student-run-3-p8.md` — verdict «да», `object_sha` совпадает с текущей версией практики. Восемь шагов пройдены в чистой песочнице, блокеров нет; замечания по навигации, ожидаемому выводу и именам полей из прошлой проверки закрыты правками текста. Варианты в прогоне не выполнялись, поэтому раздел «Варианты заданий» проверен по тексту и таблице (`variants: 4`), а не исполнением.

**Можно ли отдавать преподавателю:** да.
