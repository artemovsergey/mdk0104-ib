---
object: course/chapter-03/practice-07.md
object_id: 3-p7
verdict: да
rubric: material-practice@1
object_sha: sha256:15c4c795c46f362bf22a52d9f53743aecaac491c4b8b72344bb5168f0705a5de
reviewed_at: 2026-12-12
reviewer: methodist-agent
model: subq-savant-1.4-free
rework: 0
return_to: none
scores:
  outcomes: 4
  walkthrough: 5
  variants: 4
  reference: 5
  criteria: 4
  environment: 4
---

Рубрика: material-practice@1

## Оценки

| Критерий | Оценка | Порог | Чем подтверждено |
|----------|--------|-------|------------------|
| outcomes | 4 | 4 | `practice-07.md:7–8` объявляет пререквизит `3-l4` и outcomes «ПК 1.3, ОК 02»; это совпадает с `plan.yml:230–244` и `syllabus/outcomes.yml`. Практика тренирует синхронизацию потоков и отладку тестами. Не 5: шаг 7 (`:960–1154`) вводит `SemaphoreSlim` и `ReaderWriterLockSlim`, которых нет в лекции-опоре `lecture-04.md` (grep по обоим именам в лекции — 0 совпадений); практика объясняет их сама (`:89–91`, `:964`), поэтому это не разрыв. |
| walkthrough | 5 | 5 | `docs/student-run-3-p7.md`: verdict «да», все 8 шагов пройдены, 16/16 тестов, около 55 с машинного времени при лимите 2 ч; `object_sha` прогона `15c4c795…` совпадает с текущей практикой. Блокеров нет. |
| variants | 4 | 4 | 15 строк `:1375–1401` одного контракта, номер варианта = номер бригады; произведения «производители × элементы» и «потоки × инкременты» пересчитаны и совпадают с приёмочными критериями. Не 5: `:1400` называет только `threads`, `increments` и параметры `SlotQueue.Run`, но `100_000` и `2×50` жёстко зашиты в шести тестовых файлах (`SafeCounterTests.cs:8`, `MonitorCounterTests.cs:8`, `MutexCounterTests.cs:8`, `DeadlockDemoTests.cs:17`, `SyncCompareTests.cs:10`, `SlotQueueTests.cs:10–11`) — студенту придётся править тесты, о чём текст не говорит. |
| reference | 5 | 5 | `dotnet test solutions/practice-07/Practice07.slnx` — 16/16 зелёные. Тесты проверяют поведение: детерминированную потерю через `Barrier`, `lock`, `Monitor.TryEnter`, очередь, флаги deadlock, реентерабельность `Mutex`, лимит семафора, читателей/писателя. Отдельного TODO-скелета нет, поэтому «красные на TODO» неприменимо; пустое решение не компилируется и поведенческие тесты пройти не может. |
| criteria | 4 | 4 | `:1403–1417`: 10 критериев, сумма ровно 100 (10+10+10+10+15+10+10+10+10+5), каждый привязан к шагу или тесту и проверяем. Не 5: рубрика описывает пятёрку как 2–5 критериев, здесь их 10. |
| environment | 4 | 4 | Пути относительные, `sudo`, паролей и секретов нет (grep пуст), SDK назван (`:106` — .NET 10.0), все три скриншота существуют: `course/chapter-03/assets/screenshots/3-p7/*.png` (валидные PNG 3200×1800). Не 5: версия xunit приходит из шаблона и не названа; пометки об отсутствии скриншотов оформлены как «**Скриншот.** Отсутствует:» вместо `> **Скриншот отсутствует:**` (`docs/writing-style.md` §7); в ожидаемом выводе нет restore-строк, которые печатает фактический прогон. |

## Находки

| Severity | Место | Проблема | Что сделать | Чем подтверждено |
|----------|-------|----------|-------------|------------------|
| minor | `course/chapter-03/practice-07.md:960–1154` | Шаг 7 тренирует `SemaphoreSlim` и `ReaderWriterLockSlim`, которых нет в лекции-опоре `lecture-04.md` | Добавить эти примитивы в лекцию-04 или явно пометить шаг как новую тему, разобранную на месте | grep по `lecture-04.md` даёт 0 совпадений для обоих имён; объяснение в практике — `:89–91`, `:964` |
| minor | `course/chapter-03/practice-07.md:1400` | Инструкция к вариантам не упоминает, что константы зашиты в тестах | Перечислить тестовые константы, которые меняются под вариант, или вынести их в один файл данных | `SafeCounterTests.cs:8`, `MonitorCounterTests.cs:8`, `MutexCounterTests.cs:8`, `DeadlockDemoTests.cs:17`, `SyncCompareTests.cs:10`, `SlotQueueTests.cs:10–11` |
| minor | `course/chapter-03/practice-07.md:622` | Тест очереди крутится в `while` по `ThreadState` производителя и зависит от планировщика | Ждать событие/`Monitor`-сигнал или проверять очередь по наблюдаемому результату | `solutions/practice-07/tests/Practice07.Tests/SlotQueueTests.cs:26` — тот же цикл; наблюдение 3 в `docs/student-run-3-p7.md` |
| minor | `course/chapter-03/practice-07.md:332, 485, 650, 951, 1154` | Пометки об отсутствии скриншотов не в требуемом формате `> **Скриншот отсутствует:**` | Привести пометки к формату из `docs/writing-style.md` §7 | Прочтение строк; `docs/writing-style.md:136–137` |

## Прогоны

| Команда | Код | Итог |
|---------|-----|------|
| `python3 scripts/pipeline.py sha course/chapter-03/practice-07.md` | 0 | `sha256:15c4c795c46f362bf22a52d9f53743aecaac491c4b8b72344bb5168f0705a5de` |
| `python3 scripts/check_materials.py .` | 0 | ошибок нет, предупреждений 4 (презентации 1–4 не написаны, 6 заготовок); к practice-07 претензий нет |
| `python3 scripts/exec_examples.py . --only course/chapter-03/practice-07.md` | 0 | файлов 1, ошибок 0, предупреждений 0; сценария `assets/exec/3-p7` нет, поэтому проверен эталон (`check_practice_reference`) |
| `dotnet test solutions/practice-07/Practice07.slnx --nologo` | 0 | Passed 16, Failed 0, Skipped 0, Total 16 |
| `python3 scripts/check_links.py` | 0 | сайт не собран; локальных ссылок 39, битых 0 |

**Можно ли отдавать преподавателю:** да
