---
object: plan.yml
object_id: plan
verdict: да
rubric: course-plan@1
object_sha: sha256:978d8ee98526df44e5a1aa964e1b6760cc7dd7dcc60b9782d75a5473b7fc7a01
reviewed_at: 2026-12-11
reviewer: methodist-agent
model: subq-savant-1.4-free
rework: 0
return_to: none
scores:
  hours: 5
  ids: 5
  order: 5
  outcomes: 5
  files: 5
---

Рубрика: course-plan@1

## Оценки

| Критерий | Оценка | Порог | Чем подтверждено |
|----------|--------|-------|------------------|
| hours | 5 | 5 | 18 занятий по 2 ч = 36 ч = `plan.yml hours.total` = `course.yaml hours.total` = `ktp.yml hours.total` = `scope.semester_total`; 5 лекций = 10 ч теории, 12 практик = 24 ч, 1 СР = 2 ч; `pipeline.py check` — код 0 |
| ids | 5 | 5 | 18 id в `plan.yml` и 18 в `ktp.yml`, наборы совпадают, повторов нет; `pipeline.py check` не нашёл ни потерянных, ни лишних занятий — код 0 |
| order | 5 | 4 | каждая практика идёт после своей лекции-опоры: 1-p1 после 1-l1, 1-p2 после 1-l2, 2-p3 после 2-l3, 3-p6 после 3-l4, 4-p9 после 4-l5; в источнике (КТП) пререквизиты не заданы |
| outcomes | 5 | 4 | все коды занятий есть в `outcomes.yml` (ПК 1.2, ПК 1.3, ОК 01–09), все 11 кодов реестра использованы хотя бы раз; `pipeline.py check` неизвестных кодов не нашёл |
| files | 5 | 5 | все 18 путей `file` существуют (заготовки с frontmatter), у всех 18 занятий `planned: true`; `slides` пуст; `build_plan.py --check` подтверждает совпадение |

## Находки

Находок, влияющих на вердикт, нет: ни один критерий не ниже порога.

## Наблюдения (не влияют на оценку)

- У 5 лекций в `presentation` указаны `course/chapter-*/presentation-0N.md`, но этих файлов ещё нет. Занятие помечено `planned: true`, поэтому для рубрики это не дефект, а задел на этап контента.
- `prerequisites` пусты у всех 18 занятий. Порядок в плане линейный и корректен (практика не раньше лекции), но граф зависимостей план не описывает; в КТП пререквизиты тоже не заданы.
- `sources: []` у всех занятий, хотя в КТП у занятий заполнено поле `source` («ИР 1» и т. п.) и есть домашние задания со ссылками ОЛ/ИР. Поле `sources` не входит в критерии `course-plan@1`; если оно должно переноситься из КТП, это вопрос к `build_plan.py`.

## Прогоны

| Команда | Код | Итог |
|---------|-----|------|
| `python3 scripts/pipeline.py check` | 0 | OK: проверка пройдена, предупреждений 0 |
| `python3 .agents/skills/build-course-plan/scripts/build_plan.py --check` | 0 | OK: 4 разделов, 18 занятий, 36 ч, заготовок 18; CHECK: plan.yml совпадает |
| `python3 scripts/build_readme.py --check` | 0 | README.md совпадает с планом |
| `python3 scripts/check_repo.py` | 0 | Репозиторий: ошибок нет, предупреждений 0 — этап 1 пройден |
| `python3 scripts/preflight.py` | 0 | PREFLIGHT: к РП можно приступать |

`python3 scripts/pipeline.py sha plan.yml` → `sha256:978d8ee98526df44e5a1aa964e1b6760cc7dd7dcc60b9782d75a5473b7fc7a01` (совпадает с `object_sha` в frontmatter).

**Можно ли передавать дальше:** да
