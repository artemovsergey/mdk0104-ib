# Доработка: rp

- Этап: 2 — рабочая программа
- Артефакт: `syllabus/rp.md`
- Попытка: 1
- Отчёт проверки: `docs/reviews/rp/review.md`

## Причина возврата

review.md: вердикт «нет»; возврат: rp

## Что показали ворота и проверка

```text

$ python3 scripts/preflight.py
✅ ФГОС специальности: syllabus/normative/fgos-09.02.07-1547.txt — 126232 символов текста; сверен 30.11.2026; repo
⬜ Примерная образовательная программа (ПООП): — — 
✅ Учебный план группы: syllabus/normative/uchebny-plan-ib243.txt — 54592 символов текста; сверен 07.12.2026; repo
✅ Профессиональный стандарт: syllabus/normative/profstandard-06.011-408n.txt — 127135 символов текста; сверен 30.11.2026; repo
✅ Методические рекомендации по КТП: syllabus/normative/metodrekomendacii-ktp.txt — 37068 символов текста; сверен 07.12.2026; repo
✅ Шаблон РП: templates/rp-pm.docx — DOCX, 23 КБ; файл обновлялся 27 дней назад; repo

PREFLIGHT: к РП можно приступать — обязательные документы на месте
methodist-agent: ✱ [0mGrep "цель|задач|практическ|теори|лекци|отладк|тестирован" [90min syllabus/rp.md · 37 matches[0m
> methodist-agent · kimi-k3.1-pro
[0m→ [0mRead docs/reviews 
[0m✱ [0mGrep "Рабочая программа|ПАСПОРТ|Паспорт|СТРУКТУРА|Структура|СОДЕРЖАНИЕ|Содержание|УСЛОВИЯ|Условия|КОНТРОЛЬ|Контроль" [90min syllabus/normative/polozhenie-umk.txt · 12 matches[0m
[0m→ [0mRead docs/init-report.md [90m[offset=1, limit=90][0m
[0m→ [0mRead docs/preflight.md 
> methodist-agent · kimi-k3.1-pro
[0m→ [0mRead docs/reviews/rp 
[0m→ [0mRead syllabus/normative/uchebny-plan-ib243.txt [90m[offset=1, limit=150][0m
[0m→ [0mRead syllabus/normative/polozhenie-umk.txt [90m[offset=280, limit=105][0m
> methodist-agent · kimi-k3.1-pro
[0m✱ [0mGrep "ОП\.01|ОП\.02|ОП\.03|ОП\.04|Операционные системы и среды|Архитектура аппаратных средств|Основы алгоритмизации" [90min syllabus/normative/uchebny-plan-ib243.txt · 4 matches[0m
[0m✱ [0mGrep "25 шт|Intel Core|Internet Explorer|Mozilla|Visual Studio|Программного обеспечения и сопровождения|маркерная доска|тестовая контролирующая" [90min syllabus/normative · 1 match[0m
[0m✱ [0mGrep "Жулабова|Девицын|Макарова|Головнин|Миронов|978-5-406-11053-9|978-5-7883-1695-6|978-5-507-52265-1" [90min syllabus/normative · 0 matches[0m
[0m✱ [0mGrep "рабочая программа|паспорт|тематический план|условия реализации|контроль и оценка|область применения" [90min scripts · 7 matches[0m
> methodist-agent · kimi-k3.1-pro
[0m→ [0mRead syllabus 
[0m→ [0mRead syllabus/normative/uchebny-plan-ib243.txt [90m[offset=940, limit=60][0m
[0m✱ [0mGrep "module_total|mdk_total|hours|паспорт|structure|competenc|рубрик|rubric" [90min scripts/check_repo.py · 10 matches[0m
[0m✱ [0mGrep "module_total|mdk_total|hours|competenc|практик|лекци|SKIP" [90min scripts/check_ktp.py · 35 matches[0m
> methodist-agent · kimi-k3.1-pro
[0m→ [0mRead syllabus/source 
> methodist-agent · kimi-k3.1-pro
[0m✱ [0mGrep "МДК\.01\.04|МДК 01\.04|Системное программирование|162|724|36|Количество часов|ПАСПОРТ|Паспорт|СТРУКТУРА|Структура|СОДЕРЖАНИЕ|Содержание|УСЛОВИЯ|Условия|КОНТРОЛЬ|Контроль" [90min syllabus/source/rp-pm01.txt · 47 matches[0m
[0m✱ [0mGrep "36|10|24|2|Системное программирование|МДК|Всего|Итого|семестр" [90min syllabus/source/ktp-mdk0104-ib.txt · 46 matches[0m
[0m→ [0mRead syllabus/source/ktp-mdk0104-ib.txt [90m[offset=1, limit=100][0m
> methodist-agent · kimi-k3.1-pro
[0m→ [0mRead syllabus/source/rp-pm01.txt [90m[offset=65, limit=110][0m
[0m→ [0mRead syllabus/source/rp-pm01.txt [90m[offset=1160, limit=330][0m
[0m→ [0mRead syllabus/source/rp-pm01.txt [90m[offset=169, limit=125][0m
> methodist-agent · kimi-k3.1-pro
[0m→ [0mRead syllabus/source/rp-pm01.txt [90m[offset=1505, limit=85][0m
> methodist-agent · kimi-k3.1-pro
[0m← [0mWrite docs/reviews/rp/review.md
Created file successfully: docs/reviews/rp/review.md
> methodist-agent · kimi-k3.1-pro
[0m→ [0mRead docs/reviews/rp/review.md 
> methodist-agent · kimi-k3.1-pro
```

## Что сделать

1. Прочитай причину и замечания выше.
2. Исправь артефакт `syllabus/rp.md` и связанные с ним файлы.
3. Не правь `plan.yml` руками: он собирается из `ktp.yml` и frontmatter.
4. После правки запусти `python3 scripts/pipeline.py next --apply`.
