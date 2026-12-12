---
object: course/chapter-01/practice-02.md
object_id: 1-p2
verdict: да
rubric: material-practice@1
object_sha: sha256:06aaf359b0353505f8ea1a120b5e28491582ecf8c3dcfb2d0c9949fe99d476f8
reviewed_at: 2026-12-11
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
| outcomes | 4 | 4 | Практика тренирует заявленные ПК 1.3 и ОК 02 (`course/chapter-01/practice-02.md:8`, `plan.yml:110-112`, `syllabus/outcomes.yml`): студент читает предупреждение компилятора CS8509, гоняет тесты и разбирает исключения (`practice-02.md:33-37, 236-354, 420-422`). Пререквизит «лекция 2» назван в тексте (`:25`), но отсутствует в метаданных (`practice-02.md:7`, `plan.yml:109`). ОК 02 заявлен в цели (`:33-37`), отдельной задачи на поиск и анализ информации в шагах нет — только ссылка на документацию в конце (`:857-862`). |
| walkthrough | 5 | 5 | Прогон слепого студента: `docs/student-run-1-p2.md`, verdict «да», все 8 шагов пройдены, общее время около 3,5 мин при лимите 2 ч (`student-run-1-p2.md:17-29`); `object_sha` отчёта совпадает с текущей версией практики (`06aaf359…76f8`). Блокеров и мест, где студент застрял, в отчёте нет (`:31-34`). |
| variants | 5 | 4 | 15 вариантов одного контракта (`practice-02.md:766-793`): сигнатуры не меняются, у каждой бригады свои балл, уровень, журнал и сетка. Все 15 строк независимо сверены с эталонной реализацией программой в `/tmp/opencode/p2-variants`: 15 из 15 совпали по `Verdict`, `SeverityExpression`, `FindFirstFailed`, `CountRowsWithErrors`. |
| reference | 5 | 5 | `dotnet test Practice02.slnx` в чистой копии эталона (`/tmp/opencode/p2-ref`) — код 0, `Passed: 17, Failed: 0`. На пустой реализации (все методы возвращают значение по умолчанию) тот же набор даёт `Failed: 17, Passed: 0` (`/tmp/opencode/p2-empty`), то есть тесты проверяют поведение и не проходят тривиально. `dotnet build` эталона — 0 предупреждений, 0 ошибок. |
| criteria | 4 | 4 | 10 критериев в таблице (`practice-02.md:795-808`), сумма ровно 100 баллов, каждый измерим (сборка, 17 тестов, конкретные методы, контрольные вопросы). Не 5, потому что рубрика для образцового уровня ожидает 2–5 критериев, а здесь 10. |
| environment | 4 | 4 | Путь нейтральный (`practice-02`, `src/Practice02`), секретов, паролей, `sudo` и чужих домашних путей в тексте нет (поиск по `sudo|/home/|C:\|password|пароль|токен|secret` — пусто), .NET SDK 10 назван (`practice-02.md:135`), все три скриншота существуют (`assets/screenshots/1-p2/`). Не 5, потому что версии NuGet-пакетов (xunit и др.) не зафиксированы: их подставляет шаблон `dotnet new xunit`. |

## Находки

| Severity | Место | Проблема | Что сделать | Чем подтверждено |
|----------|-------|----------|-------------|------------------|
| minor | `course/chapter-01/practice-02.md:7`, `plan.yml:109` | Пререквизит `prerequisites: []`, хотя в тексте практики (`:25`) указана лекция 2 | Внести `1-l2` в `prerequisites` фронтматтера и `plan.yml` либо убрать строку о пререквизите из текста | `practice-02.md:7,25`; `plan.yml:104-109` |
| minor | `course/chapter-01/practice-02.md:329-337` | «Ожидаемый вывод» шага 3 показывает только блок «Уровни события», хотя `dotnet run` печатает ещё и блок «Оценки» из шага 2 | Пометьте блок как фрагмент нового вывода или приведите вывод целиком | `docs/student-run-1-p2.md:40-43`; фактический `dotnet run` в `/tmp/opencode/p2-ref` |
| minor | `course/chapter-01/practice-02.md:795-808` | 10 критериев оценивания при ожидаемых рубрикой 2–5 | Свести к 5 укрупнённым критериям с той же суммой 100 | Таблица `## Критерии оценки`, 10 строк, сумма баллов 100 |

## Прогоны

| Команда | Код | Итог |
|---------|-----|------|
| `python3 scripts/pipeline.py sha course/chapter-01/practice-02.md` | 0 | `sha256:06aaf359b0353505f8ea1a120b5e28491582ecf8c3dcfb2d0c9949fe99d476f8` — совпадает с `object_sha` прогона студента |
| `python3 scripts/check_materials.py .` | 0 | «Материалы: ошибок нет, предупреждений 2»; предупреждения — о ненаписанных презентациях `presentation-01.md` и `presentation-02.md`, к практике не относятся |
| `python3 scripts/exec_examples.py . --only course/chapter-01/practice-02.md` | 0 | «Исполняемая документация: файлов 1, ошибок 0, предупреждений 0» |
| `python3 scripts/check_links.py` | 0 | «Локальные ссылки: проверено 13, битых 0» (проверка сайта пропущена: `dist/site` не собран) |
| `dotnet test solutions/practice-02/Practice02.slnx` | 1 | `MSB3030: Could not copy .../obj/Debug/net10.0/apphost because it was not found` — в рабочей копии остались stale-артефакты `obj/`; это не дефект кода |
| `dotnet test solutions/practice-02/Practice02.slnx --artifacts-path /tmp/opencode/p2-artifacts` | 0 | `Passed! - Failed: 0, Passed: 17, Skipped: 0, Total: 17` |
| `dotnet test Practice02.slnx` в чистой копии `/tmp/opencode/p2-ref` | 0 | `Passed! - Failed: 0, Passed: 17, Skipped: 0, Total: 17` |
| `dotnet test Practice02.slnx` на пустой реализации в `/tmp/opencode/p2-empty` | 1 | `Failed! - Failed: 17, Passed: 0` — тесты красные на заглушках |
| `dotnet run` программы сверки вариантов в `/tmp/opencode/p2-variants` | 0 | «Варианты: 15 из 15 совпали» |

Вердикт по рубрике: все критерии не ниже порога (минимальный запас — 0 у `walkthrough` и `reference`, оба по 5), поэтому `да`. Прогон студента есть, свежий и относится к текущей версии файла; минорные находки не мешают отдавать практику преподавателю.

**Можно ли отдавать преподавателю:** да
