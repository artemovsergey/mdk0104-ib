# Доработка: 1-l1

- Этап: 5 — материалы занятий
- Артефакт: `course/chapter-01/lecture-01.md`
- Попытка: 1
- Отчёт проверки: `нет`

## Причина возврата

агент content-agent завершился с кодом 1

## Что показали ворота и проверка

```text
[0m
> content-agent · deepseek-v4.1-flash
[91m[1mError: [0mOpenCode Go monthly usage limit reached. Switch to a free model, or turn on Extra Usage on the Go page in OpenCode Console to keep going.
```

## Что сделать

1. Прочитай причину и замечания выше.
2. Исправь артефакт `course/chapter-01/lecture-01.md` и связанные с ним файлы.
3. Не правь `plan.yml` руками: он собирается из `ktp.yml` и frontmatter.
4. После правки запусти `python3 scripts/pipeline.py next --apply`.
