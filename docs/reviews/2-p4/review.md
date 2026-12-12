---
object: course/chapter-02/practice-04.md
object_id: 2-p4
verdict: да
rubric: material-practice@1
object_sha: sha256:993b21420623b99e8943960d713247cc21e51041b83b6317f1b4b8248406e654
reviewed_at: 2026-12-12
reviewer: methodist-agent
model: subq-savant-1.4-free
rework: 0
return_to: none
scores:
  outcomes: 4
  walkthrough: 5
  variants: 5
  reference: 5
  criteria: 4
  environment: 4
---

Рубрика: material-practice@1

## Оценки

| Критерий | Оценка | Порог | Чем подтверждено |
|----------|--------|-------|------------------|
| outcomes | 4 | 4 | Занятие `2-p4` в `plan.yml:169–182`: ПК 1.2 и ОК 05, 2 ч. Практика тренирует именно их: иерархия событий аудита, `base(...)`, `override`, абстрактный класс, полиморфный список, `protected`/`sealed`, `ToString` (`practice-04.md:24–36, 69–793`). Не 5: пререквизиты названы в тексте (`:22` — лекция `lecture-03.md` и практика 7), но пусты в метаданных (`:7`, `plan.yml:174`); лекция-опора разбирает наследование, `virtual`/`override`, `abstract` и `protected` (`lecture-03.md:148–363`), но не `sealed override` и не переопределение `ToString` — практика объясняет их сама (`:65, 67, 496, 647`). |
| walkthrough | 5 | 5 | `docs/student-run-2-p4.md`: verdict «да», `object_sha` совпадает с текущей версией (`993b214…6e654`), все 8 шагов пройдены, ожидаемые выводы и число тестов (2 → 4 → 5 → 6 → 8 → 11 → 13 → 14) совпали, суммарное время около 12 мин при лимите 2 ч (`:17–28`), блокеров нет (`:36–40`). |
| variants | 5 | 4 | 15 вариантов одного контракта (`practice-04.md:795–817`): сигнатуры `AuditEvent`, `LoginEvent`, `FileAccessEvent`, `CriticalLoginEvent` не меняются, все 14 тестов остаются общими, у каждой бригады свои три важности и контекст. Все 15 строк сверены с формулами `2 × важность`, `важность + 3`, `2 × важность + 10` и отсортированными рисками с суммой — совпали все, включая граничные и вариант 1, совпадающий с основным прогоном (`8, 10, 28; сумма 46`). |
| reference | 5 | 5 | `dotnet test solutions/practice-04/Practice04.slnx` — код 0, `Passed: 14, Failed: 0`. Тесты (`solutions/practice-04/tests/Practice04.Tests/AuditEventTests.cs`) проверяют приёмку, а не реализацию: значения `Source`/`Severity`/`User`/`Path`, точные риски 12/10/28, базовую часть через `StartsWith`, полиморфизм через ссылку `AuditEvent`, маркер и уровень, `ToString` через `object`, порядок сортировки `[8, 10, 28]`. Пустая заглушка с тем же API этих утверждений не пройдёт: они сравнивают конкретные значения и строки. |
| criteria | 4 | 4 | Таблица (`practice-04.md:821–832`): 10 критериев, сумма ровно 100 (10+20+10+10+10+10+10+10+5+5), каждый измерим (сборка без предупреждений, 14 тестов, `base(...)`, `base.Describe()`, абстрактный `RiskScore`, полиморфный список, `protected`/`sealed`, `ToString`, вариант бригады, вопросы и отчёт). Не 5: рубрика для образцового уровня ожидает 2–5 критериев, здесь 10. |
| environment | 4 | 4 | Пути нейтральные (`practice-04`, `src/Practice04`, `tests/Practice04.Tests`), .NET SDK 10 назван (`practice-04.md:174`), три скриншота существуют (`course/chapter-02/assets/screenshots/2-p4/`), секретов и чужих путей нет (поиск по `sudo\|/home/\|/tmp/\|C:\\\|password\|пароль\|токен\|secret` — пусто). Не 5: версии NuGet-пакетов (xunit и др.) не зафиксированы, их подставляет шаблон `dotnet new xunit`. |

## Находки

| Severity | Место | Проблема | Что сделать | Чем подтверждено |
|----------|-------|----------|-------------|------------------|
| minor | `course/chapter-02/practice-04.md:7, 22`; `plan.yml:174` | `prerequisites: []`, хотя текст прямо называет пререквизитами лекцию `course/chapter-02/lecture-03.md` и практическую работу 7. | Внести `2-l3` и `2-p3` в `prerequisites` фронтматтера и `plan.yml` либо убрать строку о пререквизитах из текста. | `practice-04.md:7, 22`; `plan.yml:169–182` |
| minor | `course/chapter-02/practice-04.md:108, 318`; `solutions/practice-04/src/Practice04/AuditEvent.cs:5` | В тексте конструктор `AuditEvent` остаётся `public` и после того, как класс стал абстрактным; в эталоне он `protected`. Тестами это не проверяется, но текст и эталон расходятся. | Либо добавить в шаг 4 замену `public` на `protected`, либо вернуть `public` в эталон. | `practice-04.md:108, 316–321`; `AuditEvent.cs:5` |

## Прогоны

| Команда | Код | Итог |
|---------|-----|------|
| `python3 scripts/pipeline.py sha course/chapter-02/practice-04.md` | 0 | `sha256:993b21420623b99e8943960d713247cc21e51041b83b6317f1b4b8248406e654` — записан в `object_sha` |
| `python3 scripts/check_materials.py .` | 0 | «Материалы: ошибок нет, предупреждений 3». Предупреждения: не написаны презентации `presentation-01.md`, `presentation-02.md`, `presentation-03.md` — внешние по отношению к практике объекты |
| `python3 scripts/exec_examples.py . --only course/chapter-02/practice-04.md` | 1 | Первый запуск шёл одновременно с `dotnet test` по тому же решению: «эталон solutions/practice-04 не прошёл тесты», таймаут 180 с |
| то же, повторно в одиночку | 0 | «Исполняемая документация: файлов 1, ошибок 0, предупреждений 0», 3.65 с — таймаут был следствием параллельного `dotnet test`, а не дефекта материала |
| `dotnet test solutions/practice-04/Practice04.slnx` | 0 | `Passed! - Failed: 0, Passed: 14, Skipped: 0, Total: 14` (длительность тестов 19 с) |
| `python3 scripts/check_links.py` | 0 | «Локальные ссылки: проверено 25, битых 0»; проверка сайта пропущена — `dist/site` не собран |

Вердикт выведен по рубрике: все критерии не ниже порога (`walkthrough` 5 при пороге 5, `reference` 5 при пороге 5, остальные 4 при пороге 4), поэтому `да`. Прогон студента есть, свежий и относится к текущей версии файла; находки minor не мешают отдавать практику преподавателю.

**Можно ли отдавать преподавателю:** да
