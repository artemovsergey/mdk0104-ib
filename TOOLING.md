# Инструментарий курса

**Реестр, а не меню.** Этот документ отвечает на один вопрос: чем делать
конкретный артефакт курса. У каждого типа артефакта есть основной
инструмент, запасной и граница «не берём»; выбор не зависит от вкуса агента
или настроения.

Дата: 2026-12-13. Курс: МДК 01.04 «Системное программирование»,
специальность 09.02.07, группа ИБ-243.

Документ обязателен для пайплайна и лежит в корне репозитория рядом с
`AGENTS.md`. Связанные документы: `docs/pipeline.md` (этапы и ворота),
`docs/writing-style.md` (как писать), `docs/visual-style.md` (как выглядит
визуал), `docs/architecture.md` (устройство репозитория).

## 1. Зачем этот документ и как им пользоваться

Инструментов много, а занятие одно. Без реестра каждый новый агент
начинает выбирать заново: Mermaid или D2, Playwright или «нарисовать
интерфейс», Pandoc или LibreOffice. В итоге в одном курсе оказываются три
стиля схем и два способа собрать один и тот же PDF.

Реестр фиксирует выбор один раз:

- **основной инструмент** — тот, которым делается большинство артефактов;
- **запасной** — тот, который разрешён, если основной недоступен;
- **не берём** — инструмент, который не появляется в курсе даже как
  «удобно».

Как читать разделы про инструменты. У каждого есть паспорт: зачем нужен,
когда брать, как выглядит команда, что на входе и выходе, где лежит
результат, чем заменить и когда НЕ брать. Команды записаны так, чтобы их
можно было скопировать в терминал из корня репозитория, если не сказано
иное.

Если задача не попадает ни в одну строку таблиц — агент останавливается и
спрашивает преподавателя. Изобретать новый стек на ходу запрещено.

Карта документа: разделы 2–4 — принцип, выбор и слои; 5 — сквозной
сценарий одного занятия; 6–15 — инструменты по классам; 16–18 — агенты,
модели, проверки и готовность; 19–20 — неполадки и типичные ошибки;
21 — как обновлять реестр.

Пометка «**нет**» в таблицах означает «не установлен в этом окружении», а
не «запрещён». Команда локальной установки дана в разделе инструмента.

## 2. Принцип: контент как код, проверка как часть сборки

**Контент как код.** Markdown, YAML и текст схемы (`.mmd`, `.d2`,
`.excalidraw`, Vega-Lite JSON) лежат в Git и проходят ревью как код. DOCX,
PDF, PPTX, PNG, MP4 и сайт — производные артефакты. Они тоже коммитятся,
чтобы результат открывался на GitHub без локальной сборки, но источником
правды не становятся.

```mermaid
flowchart LR
    A["Исходник<br/>Markdown, .mmd, .d2, JSON"] --> B["Детерминированный CLI"]
    B --> C["Артефакт<br/>PNG, SVG, PDF, PPTX, DOCX"]
    C --> D{"Проверка"}
    D -->|"прошла"| E["Публикация<br/>dist/site, dist/umk"]
    D -->|"не прошла"| F["Доработка"]
    F --> A
```

**Один артефакт — один исходник и одна команда.** Рядом с картинкой или
документом лежит файл-источник и команда сборки. Нет исходника — артефакт
не готов.

**Проверка как часть сборки.** Ворота — это скрипты, а не обещания. Агент
может ошибиться, поэтому проверка воспроизводится в CI без агента:

- `scripts/check_materials.py` — текст и структура материалов;
- `scripts/exec_examples.py` — команды из блоков `text` против реального
  прогона;
- `scripts/check_links.py` — локальные и внешние ссылки;
- `scripts/check_presentation_layout.py` — вёрстка PPTX;
- `scripts/check_presentation_visual.py` — вёрстка HTML-презентации;
- `scripts/pipeline.py audit` — статусы занятий.

Визуальная проверка глазами остаётся: скрипт ловит вылет за границы, но не
«некрасиво» и не «схема врёт». Поэтому у каждого визуала есть подпись и
место, а после рендера PNG открывается и смотрится.

| Звено | Что это | Пример |
|---|---|---|
| Исходник | текст в Git | `course/chapter-01/lecture-01.md` |
| Команда | детерминированный CLI | `python3 scripts/build_site.py` |
| Артефакт | то, что видит читатель | `dist/site/chapter-01/lecture-01.html` |
| Проверка | скрипт + глаза | `check_materials.py`, просмотр PNG |
| Публикация | место, откуда берут | `dist/site/`, `dist/umk/` |

Никаких «нарисованных» скриншотов и цифр без источника. Скриншот снимается
фактическим прогоном, число берётся из данных, схема строится из исходника.

## 3. Кто что берёт

Таблица для быстрого выбора. Если строка подходит, берите основной
инструмент и не ищите альтернативу.

| Задача | Основной | Запасной | Не брать |
|---|---|---|---|
| Процесс, sequence, ER, state | Mermaid | D2 | draw.io XML |
| Архитектура, слои, deployment | D2 | Mermaid | PlantUML по умолчанию |
| Объяснение, доска, скетч | Excalidraw | SVG | tldraw без лицензии |
| Слайды PPTX | Markdown + python-pptx | PPTX → PDF через LibreOffice | Slidev, Marp |
| HTML-презентация к лекции | Vite + React + reveal | PPTX | дефолтная тема reveal |
| Доска к презентации | `scripts/build_board.py` + Excalidraw | SVG | ручная правка JSON |
| Печатный конспект | Markdown → DOCX (Pandoc) | быстрый DOCX через LibreOffice | Typst |
| PDF для печати | Chrome из HTML сайта | LibreOffice (DOCX/PPTX → PDF) | вторая вёрстка УМК |
| Графики по данным | Vega-Lite | matplotlib | график без данных |
| Скриншоты web/API | Playwright (`scripts/shot.mjs`) | `google-chrome --headless` | «нарисованный» интерфейс |
| Скриншоты терминала | VHS | xterm + ffmpeg | текст «как в терминале» |
| Desktop-клиент | Xvfb + ffmpeg | Avalonia headless | скриншот с чужого экрана |
| БД и ERD | DBeaver CE | `dbvr` / CloudBeaver | ERD без реальной схемы |
| Анимация | SVG + ffmpeg | Manim, Remotion | видео без исходника |
| Редактируемый PPTX | python-pptx | PptxGenJS | правка PPTX руками |
| Документы колледжа | Pandoc | LibreOffice | правка DOCX руками |

Правила к таблице:

1. Один артефакт делается одним инструментом. В одном занятии
   допускается не больше двух стилей схем.
2. Mermaid — процессы и связи, D2 — архитектура, Excalidraw — объяснение
   «на пальцах», Vega-Lite — данные.
3. Если инструмент не установлен, сначала проверяется запасной, а установка
   оформляется отдельным шагом (раздел 4).
4. Платные и hosted-сервисы не становятся зависимостью пайплайна.

## 4. Решение по слоям

Три уровня: **ядро**, **эксперимент**, **не берём**.

| Уровень | Что это | Можно ли агенту |
|---|---|---|
| **Ядро** | инструменты из таблиц раздела 3 | да, по назначению, без отдельного разрешения |
| **Эксперимент** | новый инструмент без пилота | только по явной задаче преподавателя, с отчётом |
| **Не берём** | список ниже | нет, даже если «удобно» |

| Слой | Берём | Зачем | Резерв |
|---|---|---|---|
| Лекция, практика, УМК | Markdown + YAML frontmatter, код в Git | один исходник, diff, ревью | — |
| Простые схемы | Mermaid (`.mmd`) | flowchart, sequence, ER, state | D2 |
| Архитектура | D2 (`.d2`) | слои API, БД, клиенты, deployment | Mermaid |
| Концепт-доски | Excalidraw (`.excalidraw`) | объяснение, рукописный стиль | SVG |
| Слайды | Markdown + python-pptx | PPTX; PDF — резерв через LibreOffice | Slidev, Marp |
| Презентация для показа | Vite + React + reveal | заметки, тема курса, PDF | PPTX |
| Печать и конспект | Markdown → DOCX (Pandoc) | A4-конспект, методичка | LibreOffice |
| Графики | Vega-Lite (JSON + CSV) | воспроизводимые данные, оси | matplotlib |
| Скриншоты web | Playwright | Swagger, React, сайт курса | Chrome headless |
| Скриншоты терминала | VHS (`.tape`) | реальный `dotnet`, `git` | xterm + ffmpeg |
| Desktop-клиент | Xvfb + ffmpeg | окно без физического дисплея | Avalonia headless |
| Мобильное | Expo web | проверка без устройства | Maestro при устройстве |
| Анимации | SVG + ffmpeg | 1–2 технических explainer | Manim, Remotion |
| Документы колледжа | Pandoc | DOCX из Markdown | LibreOffice |

### Что не берём в ядро

- **TALA** — платный closed-source add-on к D2; сам D2 остаётся MPL-2.0.
- **tldraw** — production-лицензия; для курса не нужен.
- **draw.io XML** — многословен для слабых моделей; сложные схемы
  закрывает D2.
- **PlantUML** — только если понадобится C4/UML-набор; не по умолчанию.
- **Платные генераторы** (Gamma, Napkin, Recraft, Canva) — не критическая
  зависимость.
- **SchemaCrawler** — лицензия не MIT; для ERD берём `tbls` или Mermaid.
- **21 библиотека Visual Lab** — это лаборатория, не продакшн-стек.
- **Graphviz** — в этом окружении не установлен; Mermaid и D2 покрывают
  те же задачи.

### Резервы и условия перехода

| Основной | Резерв | Когда переключаться |
|---|---|---|
| Mermaid | D2 | больше 15 узлов или нужна строгая архитектура |
| D2 | Mermaid | простая последовательность или процесс |
| Excalidraw | SVG | нужен точный вектор для печати |
| Playwright | Chrome headless | Playwright не установлен, снимок нужен сейчас |
| VHS | xterm + ffmpeg | VHS не установлен или нужен точный кадр |
| Vega-Lite | matplotlib | график нужен в PPTX, а `vl2vg` недоступен |
| Pandoc | LibreOffice | нужен PDF из готового DOCX |
| PPTX | HTML-презентация | нужны заметки и показ в браузере |

### Что есть в этом окружении

Проверено 2026-12-13 на машине, где готовился документ. На другой машине
версии могут отличаться; проверяйте `--version`.

| Инструмент | Статус | Версия или путь |
|---|---|---|
| Python | есть | 3.12.3 |
| Node.js / npm | есть | 24.21.0 / 11.19.0 |
| .NET SDK | есть | `~/.dotnet/dotnet` |
| Pandoc | есть | 3.1.3 |
| LibreOffice | есть | 24.2.7.2 |
| FFmpeg | есть | 6.1.1 |
| Google Chrome | есть | 153.0.8010.36 |
| Xvfb, xdotool | есть | без вывода версии |
| rsvg-convert | есть | без вывода версии |
| pdftoppm, pdfinfo, pdftotext | есть | poppler |
| Mermaid CLI (`mmdc`) | **нет** | раздел 7.1 |
| D2 | **нет** | раздел 7.2 |
| Excalidraw (MCP/редактор) | **нет** | раздел 7.3 |
| Vega-Lite / `vl2vg` | **нет** | раздел 10 |
| VHS | **нет** | раздел 12 |
| DBeaver CE | **нет** | раздел 14 |
| Chromium | **нет** | не нужен: есть Google Chrome |
| Graphviz | **нет** | не берём в ядро |
| Playwright | **нет** | раздел 11 |

Правила установки:

1. Глобальные пакеты не ставятся, система молча не меняется.
2. npm-инструменты ставятся локально: `npm install --no-save <пакет>`,
   запускаются через `npx`. Каталог `node_modules/` уже в `.gitignore`.
3. Python-пакеты ставятся в локальное окружение `.venv`.
4. Бинарники — в `.tools/` или `~/.local/opt`, без прав root.
5. Установка оформляется записью в `docs/tooling-decisions/`:
   `YYYY-MM-DD-<tool>.md` — лицензия, команда, реальный артефакт, проверка,
   время, ограничения, вывод «берём в ядро или нет».

## 5. Сквозной сценарий: одно занятие

Возьмём занятие `1-l1` из `plan.yml`: лекция «Основы C# и .NET, типы
данных», 2 часа, файл `course/chapter-01/lecture-01.md`.

1. **Прочитать план.** `python3 scripts/pipeline.py next` показывает, что
   делать дальше. Запись занятия: `grep -A 20 'id: 1-l1' plan.yml`.
   В плане уже есть путь материала, презентация и пререквизиты.
2. **Написать лекцию.** Источник правды — `course/chapter-01/lecture-01.md`
   с frontmatter. Объяснение, код, типичная ошибка, проверка понимания.
3. **Сделать схемы и графики.** Исходник — в
   `course/chapter-01/assets/diagrams/1-l1/`, рендер SVG/PNG — туда же.
   Mermaid для процесса, D2 для архитектуры, Excalidraw для объяснения,
   Vega-Lite для графика по данным. Не больше двух стилей на занятие.
4. **Собрать презентацию.** `course/chapter-01/presentation-01.md` →
   PPTX (`tools/render_presentation.py`) или HTML-презентация
   (`templates/presentation`). Доска — `scripts/build_board.py`.
5. **Написать практику и самостоятельную.** `course/chapter-01/practice-01.md`
   и `selfwork-01.md`: шаги с командами, реальный вывод, проверка. Эталон и
   тесты практики — в `solutions/practice-01/`.
6. **Снять скриншоты.** Фактический прогон: web/API — Playwright или
   Chrome headless, терминал — VHS или xterm + ffmpeg, desktop — Xvfb +
   ffmpeg. Результат — `course/chapter-01/assets/screenshots/1-p1/`.
7. **Проверить.** `python3 scripts/check_materials.py .`,
   `python3 scripts/exec_examples.py . --only course/chapter-01/lecture-01.md`,
   `python3 scripts/check_presentation_layout.py dist/presentations`,
   `python3 scripts/check_links.py`.
8. **Собрать и опубликовать.** `python3 scripts/build_umk.py`,
   `python3 scripts/build_site.py --no-pdf` (сайт) или
   `python3 scripts/build_site.py` (сайт + PDF). Затем
   `python3 scripts/pipeline.py audit`.

```mermaid
flowchart TD
    P["plan.yml: занятие 1-l1"] --> L["Лекция<br/>lecture-01.md"]
    L --> PR["Презентация<br/>presentation-01.md"]
    L --> V["Схемы и графики<br/>Mermaid, D2, Excalidraw, Vega-Lite"]
    PR --> S["Слайды<br/>PPTX или HTML"]
    PR --> BD["Доска<br/>board.excalidraw"]
    L --> W["Практика и самостоятельная<br/>practice-01.md, selfwork-01.md"]
    W --> SC["Скриншоты<br/>Playwright, VHS, Xvfb"]
    V --> AS["assets/visuals"]
    SC --> AS2["assets/screenshots"]
    L --> U["УМК<br/>umk.md, umk.docx"]
    W --> U
    S --> U
    U --> PDF["Сайт и PDF<br/>dist/site, dist/pdf"]
```

![Таблица плана курса на сайте](docs/tooling/screenshots/plan-table.png)

*Фактический фрагмент `dist/site/index.html`: план занятий, который
`scripts/build_site.py` собирает из `plan.yml`. Видны номера, разделы,
часы и ссылки на материалы.*

![Страница курса на сайте](docs/tooling/screenshots/course-site.png)

*Фактический вид `dist/site/index.html`: шапка, часы курса и начало
таблицы плана. Это результат сборки, а не макет.*

## 6. Markdown и конспект

| Поле | Значение |
|---|---|
| Зачем | единый источник текста для сайта, УМК, DOCX и PDF |
| Вход → выход | `.md` с frontmatter → `.html`, `.docx`, `.pdf` |
| Где результат | `course/chapter-NN/*.md`, собранное — в `dist/` |
| Замена | GitHub-рендер для чтения; Pandoc для DOCX |

**Когда брать.** Всегда, когда пишется текст: лекция, практика,
самостоятельная, презентация, README, документация.

**Правила текста.**

- Один H1 на файл; разделы — H2, подразделы — H3.
- Блок кода — с языком (`csharp`, `bash`, `sql`, `yaml`), строки не
  длиннее 80 символов.
- Вывод консоли — отдельный блок `text`, не закомментированный код.
- Термин определяется при первом употреблении.
- Русский язык, обращение «вы», кавычки-ёлочки.
- Нет заглушек и шаблонных вставок без явной пометки.

**Просмотр.** Быстрая проверка вёрстки без сборки сайта:

```bash
pandoc -f markdown -t html5 course/chapter-01/lecture-01.md \
  -o /tmp/lecture-01.html
```

Сайт целиком:

```bash
python3 scripts/build_site.py --no-pdf   # только HTML
python3 scripts/build_site.py           # HTML и PDF через Chrome
```

**Вход и выход.** На входе Markdown с frontmatter, на выходе
`dist/site/chapter-01/lecture-01.html` и `dist/pdf/lecture-01.pdf`
(если PDF включён). Вложения копируются рядом со страницей.

**Когда НЕ брать.** Нельзя править собранный HTML или DOCX руками: правка
идёт в Markdown, потом пересборка. Нельзя держать в Markdown данные,
которые уже есть в `plan.yml` или `course.yaml` (часы, номера, названия).

![Фрагмент страницы лекции](docs/tooling/screenshots/code-highlight.png)

*Фактический фрагмент `dist/site/chapter-01/lecture-01.html`: подсветка
C#-кода и отдельный блок вывода `text`. Так выглядит правильная пара
«код + реальный вывод».*

## 7. Схемы

Правило стиля: одна схема — один тезис. В одном занятии не должно быть
три разных стиля схем.

```mermaid
flowchart TD
    Q["Что нужно показать?"] --> P["Процесс, связи, ER"]
    Q --> A["Архитектура и слои"]
    Q --> E["Объяснение на пальцах"]
    Q --> G["Данные и числа"]
    P --> M["Mermaid"]
    A --> D["D2"]
    E --> X["Excalidraw"]
    G --> V["Vega-Lite"]
    M --> C{"Стилей в занятии<br/>не больше двух?"}
    D --> C
    X --> C
    V --> C
    C -->|"да"| OK["Вставляем с подписью"]
    C -->|"нет"| R["Оставляем один стиль<br/>или делим на два занятия"]
```

### 7.1 Mermaid

| Поле | Значение |
|---|---|
| Зачем | быстрые процессы, sequence, ER, state, простая архитектура |
| Вход → выход | `.mmd` или блок `mermaid` → SVG/PNG (если нужен файл) |
| Где результат | `course/chapter-NN/assets/diagrams/<lesson-id>/` |
| Замена | D2 для сложной архитектуры |

**Когда брать.** Процесс из 5–15 шагов, последовательность вызовов, ER-
схема для практики, диаграмма состояний, простая схема «как что связано».

**Команда.** GitHub рендерит блок `mermaid` сам, поэтому для вставки в
Markdown ничего ставить не нужно. Для PNG/SVG локально:

```bash
npm install --no-save @mermaid-js/mermaid-cli
npx mmdc -i <источник>.mmd -o <артефакт>.svg
```

В этом окружении `mmdc` не установлен; схема в Markdown всё равно
отрендерится на GitHub. Если нужен файл для PPTX или DOCX, сначала
устанавливается локально.

**Правила.**

- ID узлов латиницей, подписи в кавычках: `A["Начало"]`.
- Длинную подпись разбивать `<br/>`, а не растягивать узел.
- Не более 15 узлов; больше — это уже D2.
- Стрелки подписывать глаголом: `-->|"проверка"|`.
- Секреты, ФИО и внутренние адреса в подписи не попадают.

**Когда НЕ брать.** Сложная архитектура со слоями и группами (D2),
рукописная доска (Excalidraw), данные и числа (Vega-Lite), точная схема
интерфейса (скриншот реального UI).

### 7.2 D2

| Поле | Значение |
|---|---|
| Зачем | архитектура, слои, deployment, строгие блоки и связи |
| Вход → выход | `.d2` → `.svg` (основной), `.png` при необходимости |
| Где результат | `course/chapter-NN/assets/diagrams/<lesson-id>/` |
| Замена | Mermaid для простых процессов |

**Когда брать.** Больше 15 узлов, несколько слоёв (клиент → API → БД →
внешние сервисы), deployment, схема окружения.

**Локальная установка.** Официальный установщик D2 в локальный каталог:

```bash
mkdir -p .tools/d2
curl -fsSL https://d2lang.com/install.sh | sh -s -- --prefix .tools/d2
export PATH="$PWD/.tools/d2/bin:$PATH"
d2 diagram.d2 diagram.svg
```

Если есть Go, допустим `go install oss.terrastruct.com/d2@latest`; в этом
окружении Go нет. В этом окружении D2 не установлен.

**Правила.**

- Имена блоков латиницей, подписи можно по-русски.
- Слои группировать `grid` или контейнером, а не разбрасывать узлы.
- Направление задавать явно (`direction: right`), если схема читается
  слева направо.
- После рендера открыть SVG и проверить: нет пересечений подписей и линий.

**Когда НЕ брать.** Простая последовательность шагов (Mermaid), доска для
объяснения (Excalidraw), данные (Vega-Lite).

### 7.3 Excalidraw

| Поле | Значение |
|---|---|
| Зачем | объяснение «на пальцах», доска, рукописный стиль |
| Вход → выход | `.excalidraw` JSON → PNG/SVG, share-ссылка |
| Где результат | `course/chapter-NN/assets/visuals/`, доски — в `presentations/built/<id>/` |
| Замена | SVG, если нужен точный вектор |

**Когда брать.** Нужна доска к лекции, концепт-схема, «нарисуем от руки»,
чтобы показать связь, а не точность.

**Два режима.**

1. **Доска к презентации** собирается скриптом, а не руками:

   ```bash
   python3 scripts/build_board.py \
     --source course/chapter-01/presentation-01.md \
     --output presentations/1-l1/board.excalidraw \
     --plan plan.yml --lesson 1-l1
   ```

   Результат публикации: `presentations/built/1-l1/board.excalidraw`,
   `board.png`, `board.url`.

2. **Отдельная концепт-схема** рисуется в Excalidraw (MCP `excalidraw`,
   canvas `http://127.0.0.1:3010`) и сохраняется как `.excalidraw` рядом с
   PNG.

**Локальная установка.** Отдельного CLI в проекте нет: MCP-сервер
excalidraw включается на время задачи через `mcp_lazy.enable`. В этом
окружении Excalidraw не установлен. `rsvg-convert` для растеризации SVG
есть.

**Правила.** Холст 1600×900, шрифт Nunito, заголовок 44 pt, подписи 30 pt,
минимум 24 pt; стрелки привязывать к блокам; после экспорта открыть PNG и
проверить обрезку, перекрытия и кириллицу.

**Когда НЕ брать.** Точные API-схемы (Mermaid/D2), данные (Vega-Lite).
Нельзя править JSON доски руками: пересборка перезапишет правки.

## 8. Слайды

Два маршрута, один источник тезисов: Markdown-презентация
`course/chapter-NN/presentation-NN.md`. Один слайд — один тезис; заголовок-
утверждение; не больше 6 пунктов и 70 слов; код не больше 12 строк и 80
символов; заметки на каждом слайде.

### 8.1 Markdown → PPTX (python-pptx)

| Поле | Значение |
|---|---|
| Зачем | редактируемый PPTX для показа и печати |
| Вход → выход | `presentation-NN.md` → `dist/presentations/*.pptx` |
| Где результат | `dist/presentations/` |
| Замена | HTML-презентация (8.2) |

```bash
python3 -m venv .venv
.venv/bin/pip install python-pptx
.venv/bin/python tools/render_presentation.py \
  --input course/chapter-01/presentation-01.md \
  --out dist/presentations
python3 scripts/check_presentation_layout.py dist/presentations
```

Ворота `check_presentation_layout.py` проверяют, что фигура не выходит за
край слайда, текст помещается в рамку, основной кегль не меньше 12 pt.

**Когда НЕ брать.** Если нужен показ в браузере с заметками и переходами —
берите HTML-презентацию. Нельзя править PPTX руками: правка в Markdown и
пересборка.

### 8.2 HTML-презентация (Vite + React + reveal)

| Поле | Значение |
|---|---|
| Зачем | показ с заметками, тема курса, PDF из браузера |
| Вход → выход | тезисы лекции → `index.html`, `assets/`, `course.pdf` |
| Где результат | `presentations/built/<lesson-id>/` |
| Замена | PPTX (8.1) |

```bash
cp -r templates/presentation presentations/<lesson-id>
cd presentations/<lesson-id>
npm install
npm run build
node print-pdf.mjs
```

Готовые `index.html`, `assets/` и `course.pdf` переносятся в
`presentations/built/1-l1/`. Проверка вёрстки:

```bash
python3 scripts/check_presentation_visual.py presentations/built/1-l1
```

**Когда НЕ брать.** Если нужен редактируемый PPTX для коллег или печати.
Нельзя оставлять дефолтную тему reveal: тема берётся из
`templates/presentation`.

### 8.3 Доска к презентации

Доска — альтернативный рендер тех же тезисов, а не второй материал.
Сборка и публикация описаны в 7.3. Проверка: PNG открыт глазами, число
кадров совпадает с числом слайдов, share-ссылка ведёт на проверенную
версию.

## 9. Печатные документы

| Поле | Значение |
|---|---|
| Зачем | DOCX и PDF для методиста, администрации и печати |
| Вход → выход | Markdown (УМК, РП, КТП) → `.docx`, `.pdf` |
| Где результат | `dist/umk/`, `syllabus/`, `dist/site/documents/` |
| Замена | LibreOffice для PDF из готового DOCX |

### 9.1 Pandoc → DOCX

```bash
python3 scripts/build_umk.py           # dist/umk/umk.md + umk.docx
python3 scripts/build_umk.py --md-only  # только umk.md
```

Сборка УМК идёт по `plan.yml`: титул, РП, КТП, разделы, материалы,
оценочные средства, приложения, источники. Материалы вставляются как
есть; меняется только уровень заголовков и пути вложений. Шаблон DOCX —
`templates/umk-reference.docx`, титул — `templates/titlepage.md`.

Точечная конвертация одного файла (без сборки УМК):

```bash
pandoc syllabus/rp.md -f markdown -t docx \
  --reference-doc=templates/rp-pm.docx \
  -o /tmp/rp.docx
```

`scripts/build_ktp_docx.py` собирает `syllabus/ktp.docx` из `ktp.yml` по
форме колледжа. DOCX руками не правится: правка в источнике и пересборка.

### 9.2 LibreOffice → PDF

Основной PDF курса печатает **Chrome из того же HTML**, что и сайт:
`scripts/build_site.py` вызывает `google-chrome --headless --print-to-pdf`.
Одна вёрстка для сайта и печати, без второй вёрстки УМК.

```bash
python3 scripts/build_site.py        # сайт + dist/pdf/*.pdf
python3 scripts/build_site.py --no-pdf  # только сайт
```

LibreOffice — резерв, когда нужен PDF именно из офисного документа
(DOCX/PPTX), а не из HTML:

```bash
soffice --headless --convert-to pdf --outdir /tmp /tmp/rp.docx
soffice --headless --convert-to pdf --outdir /tmp \
  dist/presentations/presentation-01.pptx
```

Проверка PDF: файл не пустой, страницы не пустые, текст извлекается.

```bash
pdfinfo /tmp/rp.pdf | head -20
pdftotext /tmp/rp.pdf - | head -20
pdftoppm -f 1 -l 1 -r 80 -png /tmp/rp.pdf /tmp/rp-page
```

![Таблица документов на сайте](docs/tooling/screenshots/documents-table.png)

*Фактический фрагмент `dist/site/index.html`: таблица документов. DOCX и
PDF лежат рядом на сайте и открываются без локальной сборки.*

**Когда НЕ брать.** Нельзя печатать PDF «второй вёрсткой» УМК из DOCX, если
тот же материал уже есть на сайте: версии разойдутся. Нельзя править
готовый DOCX или PDF руками.

## 10. Графики: Vega-Lite

| Поле | Значение |
|---|---|
| Зачем | воспроизводимый график по данным с осями и единицами |
| Вход → выход | `.vl.json` + CSV → `.svg`/`.png` |
| Где результат | `course/chapter-NN/assets/visuals/chapter-NN/` |
| Замена | matplotlib |

**Когда брать.** Есть реальные данные (CSV, JSON), нужны оси, единицы,
подписи и повторяемость. График без данных не рисуется.

**Локальная установка.** В этом окружении Vega-Lite не установлен.

```bash
npm install --no-save vega vega-lite vega-cli
npx vl2vg <график>.vl.json > <график>.vg.json
npx vg2svg <график>.vg.json > <график>.svg
```

Минимальный фрагмент спецификации (не файл репозитория):

```json
{
  "$schema": "https://vega.github.io/schema/vega-lite/v5.json",
  "data": {"values": [{"x": "A", "y": 2}, {"x": "B", "y": 4}]},
  "mark": "bar",
  "encoding": {
    "x": {"field": "x", "type": "nominal"},
    "y": {"field": "y", "type": "quantitative"}
  }
}
```

**Правила.** Оси подписаны, единицы указаны, источник данных в подписи,
без 3D и «украшений». Данные коммитятся вместе со спецификацией.

**Когда НЕ брать.** Нет данных; нужен скетч идеи (Excalidraw); нужен точный
технический чертёж (SVG).

## 11. Скриншоты web и API: Playwright

| Поле | Значение |
|---|---|
| Зачем | фактический снимок Swagger, React-интерфейса, сайта курса |
| Вход → выход | URL или команда → `.png` |
| Где результат | `dist/shots/` или `course/chapter-NN/assets/screenshots/<id>/` |
| Замена | `google-chrome --headless` |

**Когда брать.** Всегда, когда скриншот показывает интерфейс или вывод
команды. Только фактический прогон: никакого «нарисованного» UI.

**Команды** (`scripts/shot.mjs`):

```bash
node scripts/shot.mjs --url http://localhost:5000/swagger \
  --out dist/shots/swagger.png --size 1440x900 --scale 2

node scripts/shot.mjs --command "dotnet --info" \
  --out dist/shots/dotnet-info.png

node scripts/shot.mjs --routes scripts/routes.yml \
  --out-dir dist/shots
```

`scripts/routes.yml` уже содержит маршруты `dotnet-version`, `dotnet-info`,
`git-log`.

**Локальная установка.** В этом окружении Playwright не установлен.

```bash
npm install --no-save playwright
npx playwright install chromium
```

**Правила.**

- Два viewport для UI: 1440×900 (desktop) и 390×844 (mobile).
- Масштаб 2x, тёмное окно, моноширинный шрифт.
- Перед вставкой проверить токены, пароли, ФИО, домашние пути и
  внутренние адреса. `shot.mjs` ищет секреты и возвращает код 2, если
  нашёл: такой снимок не публикуется.
- Подпись: что запускали и что видно; для тестов — «Фактический прогон».

**Резерв в этом окружении.** Пока Playwright нет, снимок страницы делается
системным Chrome (так сделаны скриншоты этого документа):

```bash
google-chrome --headless --disable-gpu --no-sandbox \
  --hide-scrollbars --screenshot=/tmp/page.png \
  --window-size=1440,1100 file:///абсолютный/путь/page.html
```

**Когда НЕ брать.** Нельзя снимать чужой экран, чужой интерфейс или
подделывать UI. Нельзя снимать секреты и персональные данные.

## 12. Терминал: VHS

| Поле | Значение |
|---|---|
| Зачем | воспроизводимый снимок терминала с реальными командами |
| Вход → выход | `.tape` → `.gif`, `.mp4`, `.png` |
| Где результат | `course/chapter-NN/assets/screenshots/<id>/` |
| Замена | xterm + ffmpeg |

**Когда брать.** Нужно показать `dotnet`, `git` или `dotnet test` так, как
они реально печатают.

**Локальная установка.** В этом окружении VHS нет. Нужны `ffmpeg` (есть)
и `ttyd` (нет).

```bash
# если есть Go
go install github.com/charmbracelet/vhs@latest
# иначе: бинарный релиз VHS в .tools/vhs с GitHub charmbracelet/vhs
```

Пример `demo.tape`:

```text
Output demo.gif
Set FontSize 20
Set Width 1200
Set Height 700
Type "dotnet --version"
Enter
Sleep 2s
```

Запуск: `vhs demo.tape`. Текст в кадре настоящий: команда выполняется, а не
печатается вручную.

**Резерв.** Если VHS нет, кадр снимается через Xvfb + xterm + ffmpeg
(раздел 13).

**Когда НЕ брать.** Нельзя создавать картинку «как в терминале» из
раскрашенного HTML: это подделка. Нельзя снимать терминал с секретами.

## 13. Desktop-клиенты: Xvfb + ffmpeg

| Поле | Значение |
|---|---|
| Зачем | скриншот или короткое видео окна приложения без дисплея |
| Вход → выход | запущенное приложение → `.png`, `.mp4` |
| Где результат | `course/chapter-NN/assets/screenshots/<id>/` |
| Замена | Avalonia headless |

**Когда брать.** Практика показывает desktop-клиент (Avalonia/WPF), а
физического дисплея нет.

```bash
Xvfb :99 -screen 0 1440x900x24 &
export DISPLAY=:99
dotnet run --project solutions/practice-01/src/OrderApp &
sleep 5
xdotool key --clearmodifiers F5
ffmpeg -y -f x11grab -video_size 1440x900 -i :99 \
  -frames:v 1 desktop.png
ffmpeg -y -f x11grab -video_size 1440x900 -i :99 \
  -t 10 -r 15 desktop.mp4
kill %1 %2
```

**Правила.** Один снимок — один проверяемый сценарий. В подписи указано,
что нажали и что видно. Секреты и реальные ФИО вырезаны.

**Когда НЕ брать.** Нельзя брать скриншот с чужого экрана и выдавать за
прогон. Нельзя показывать окно без реального запуска приложения.

## 14. Базы данных: DBeaver CE

| Поле | Значение |
|---|---|
| Зачем | посмотреть реальную схему, связи, выполнить запрос, сделать ERD |
| Вход → выход | подключение к БД → скриншот схемы/запроса, ERD |
| Где результат | `course/chapter-NN/assets/screenshots/<id>/` |
| Замена | `dbvr`, CloudBeaver |

**Когда брать.** Практика по EF Core, SQL, REST API: нужно увидеть
таблицы, ключи, данные после миграции.

**Локальная установка.** GUI ставится приложением, не пакетом проекта.
В этом окружении DBeaver CE нет. Без прав root:

```bash
mkdir -p ~/.local/opt
tar -xzf dbeaver-ce-*.tar.gz -C ~/.local/opt
~/.local/opt/dbeaver/dbeaver
```

Точный архив берётся с официального сайта DBeaver. Альтернатива для
сервера без GUI — CloudBeaver или `dbvr` (резерв).

**Правила.** Подключение к локальной учебной БД, не к продакшену.
Скриншот без паролей и строк подключения. ERD строится из реальной схемы,
а не рисуется «по памяти».

**Когда НЕ брать.** Нельзя рисовать ERD, которого нет в БД. Нельзя
открывать чужие базы без разрешения.

## 15. Анимация: SVG + ffmpeg

| Поле | Значение |
|---|---|
| Зачем | короткий технический explainer с исходником |
| Вход → выход | кадры SVG → PNG → `.mp4` |
| Где результат | `dist/anim/` или `course/chapter-NN/assets/visuals/` |
| Замена | Manim, Remotion |

**Когда брать.** Нужно показать изменение во времени: поток данных,
состояния, порядок вызовов. Один–два explainer на курс, не больше.

```bash
# кадры frames/frame-001.svg ... собираются генератором из исходника
for f in frames/*.svg; do
  google-chrome --headless --disable-gpu --no-sandbox \
    --screenshot="${f%.svg}.png" --window-size=1280,720 \
    "file://$PWD/$f"
done
ffmpeg -y -framerate 30 -i frames/frame-%03d.png \
  -c:v libx264 -pix_fmt yuv420p dist/anim/explainer.mp4
```

**Правила.** Исходник кадров (скрипт или SVG) коммитится вместе с MP4.
Длительность 5–15 секунд, без музыки и эффектов. В подписи сказано, что
меняется.

**Когда НЕ брать.** Нет исходника; длинное видео; анимация ради анимации.
Manim и Remotion — только эксперимент для 1–2 explainer.

## 16. Агенты и модели

В пайплайне три роли:

| Агент | Что делает | Скиллы |
|---|---|---|
| `course-architect-agent` | репозиторий, РП, КТП, `plan.yml`, README | `init-course-repository`, `create-rp`, `create-ktp`, `build-course-plan` |
| `content-agent` | лекции, практики, самостоятельные, презентации, доски | `write-deep-lecture`, `write-guided-practice`, `build-presentation`, `build-presentation-board` |
| `methodist-agent` | проверка по рубрикам и слепой прогон практики | рубрики + режим студента |

Модели ролей записаны в `.opencode/agents/models.yml`. Это
**рекомендации, а не ограничение**: в зависимости от обстоятельств можно
использовать любую доступную модель. Модель вне рекомендаций даёт
предупреждение, а не отказ.

| Роль | Основная (рекомендация) | Запасная |
|---|---|---|
| Архитектор начального контура | `opencode-go/deepseek-v4-pro` | `opencode-go/kimi-k3.1-pro` |
| Контент | `opencode-go/deepseek-v4.1-flash` | `opencode-go/glm-5.3-flash` |
| Методист и слепой студент | `opencode-go/kimi-k3.1-pro` | `opencode-go/deepseek-v4-pro` |

Проверка реестра моделей:

```bash
python3 scripts/check_agents.py
```

```mermaid
sequenceDiagram
    participant A as course-architect-agent
    participant C as content-agent
    participant M as methodist-agent
    participant T as преподаватель
    A->>A: РП, КТП, plan.yml
    A->>C: занятие из plan.yml
    C->>C: материал, схемы, скриншоты
    C->>M: готовый материал
    M-->>C: отчёт, return_to
    M->>T: reviewed
    T->>T: утверждение
```

Правила:

- Сильная модель не отменяет ворота: методист проверяет тот же материал,
  что написал контент-агент.
- Модель не запускает проверки. Их запускают скрипты; в CI агентов нет.
- Одна общая модель для всех ролей не требуется: архитектор и методист
  могут работать на сильной модели, контент — на быстрой.
- Смена модели не меняет статус материала: статус считает
  `scripts/pipeline.py status` по файлам и отчётам.

## 17. Обязательные проверки

```mermaid
flowchart LR
    MD["Материал Markdown"] --> CM["check_materials.py"]
    MD --> EE["exec_examples.py"]
    MD --> CL["check_links.py"]
    PPTX["Собранная PPTX"] --> LP["check_presentation_layout.py"]
    HTML["HTML-презентация"] --> VP["check_presentation_visual.py"]
    SOL["Эталон practice-NN"] --> DT["dotnet test"]
    CM --> RV["Отчёт методиста"]
    EE --> RV
    CL --> RV
    LP --> RV
    VP --> RV
    DT --> RV
    RV -->|"да"| RD["reviewed"]
    RV -->|"после исправлений"| RW["unverified / rework"]
```

| Что проверяется | Чем | Когда |
|---|---|---|
| Код решений | `dotnet build`, `dotnet test` | перед сдачей практики |
| API | smoke-тест `/health`, `/api/...`, `/swagger` | после запуска API |
| Web/UI | Playwright, viewport 1440×900 и 390×844 | для каждого UI-скриншота |
| Терминал | VHS или xterm + ffmpeg | для каждого снимка команд |
| Доска | `board.png` глазами, JSON через `python3 -m json.tool` | перед публикацией |
| PPTX | `check_presentation_layout.py` | после сборки |
| HTML-презентация | `check_presentation_visual.py` | после сборки |
| PDF | `pdfinfo`, `pdftotext`, `pdftoppm` | после печати |
| Ссылки | `check_links.py` (`--online` для внешних) | перед публикацией |
| Материалы | `check_materials.py .` | перед сдачей |
| Примеры | `exec_examples.py . --only <файл>` | перед сдачей |
| Статусы | `pipeline.py audit` | перед публикацией |
| Методист | рубрика и `return_to` | после ворот |

Визуальный QA обязателен даже при зелёных скриптах: наложения, обрезка,
контраст, кириллица, мелкий кегль, «висячие» стрелки.

Команды ворот репозитория (из корня, код 0 — прошли):

```bash
python3 scripts/check_repo.py
python3 scripts/preflight.py
python3 scripts/pipeline.py check
python3 scripts/pipeline.py status --json
python3 scripts/pipeline.py audit
python3 scripts/check_ktp.py
python3 scripts/check_materials.py .
python3 scripts/exec_examples.py . --only course/chapter-01/lecture-01.md
python3 scripts/check_presentation_layout.py dist/presentations
python3 scripts/check_docs_drift.py
python3 scripts/check_links.py
python3 scripts/build_umk.py
python3 scripts/build_site.py --no-pdf
```

Каждая картинка лежит рядом с командой или исходником, которые её создали.

## 18. Что считается готовым

| Материал | Готов, когда |
|---|---|
| Лекция | объяснение, схема процесса или архитектуры, код, проверка понимания; нет blocker/major методиста |
| Практика | 5–9 шагов, у шага команда, ожидаемый вывод, проверка и скриншот; тесты эталона зелёные; прогон студента |
| Самостоятельная | задание, критерии, эталон или тесты, скриншот фактического прогона |
| Презентация | исходник слайдов, заметки на каждом слайде, PPTX/PDF или доска; вёрстка проверена |
| Доска | `board.excalidraw`, `board.png`, `board.url`; число кадров равно числу слайдов |
| УМК | `build_umk.py` без ERROR, титул заполнен, состав выпуска перечислен |
| Сайт | `build_site.py` собрал, `check_links.py` без битых локальных ссылок |
| Занятие в плане | статус `reviewed` или `ready`, не `draft`/`unverified`/`stale` |

Статусы занятия считает `scripts/pipeline.py status`:

| Статус | Что означает |
|---|---|
| `planned` | материала нет (`planned: true`) |
| `draft` | материал написан, отчёта проверки нет |
| `unverified` | отчёт есть, но не переводит в проверенные |
| `rejected` | вердикт «нет»: отдавать нельзя |
| `stale` | материал изменился после проверки |
| `awaiting-student` | для практики нет прогона студента по этой версии |
| `reviewed` | отчёт методиста «да», `object_sha` совпадает |
| `ready` | `reviewed` и занятие вошло в собранный УМК |

Правило: правка после проверки сбрасывает статус в `stale`. Перепроверка
обязательна, даже если правка «мелкая».

## 19. Устранение неполадок

| Симптом | Причина | Что делать |
|---|---|---|
| `mmdc: command not found` | Mermaid CLI не установлен | `npm install --no-save @mermaid-js/mermaid-cli`, затем `npx mmdc` |
| `d2: command not found` | D2 не установлен | установить в `.tools/d2` (7.2) и добавить в PATH |
| `vl2vg: command not found` | Vega-Lite не установлен | `npm install --no-save vega vega-lite vega-cli` |
| `vhs: command not found` | VHS не установлен | бинарный релиз в `.tools/vhs` или `go install` |
| `Executable doesn't exist` в Playwright | браузер не скачан | `npx playwright install chromium` |
| `dotnet: command not found` | SDK не в PATH | `export PATH="$HOME/.dotnet:$PATH"` |
| `Failed to connect to the bus` от Chrome | нет D-Bus в контейнере | это предупреждение, снимок делается; игнорировать |
| Скриншот пустой или белый | страница не догрузилась или закрыта | открыть файл напрямую, увеличить окно, подождать загрузку |
| Кириллица квадратами | нет шрифта с кириллицей | поставить шрифт локально, проверить PNG глазами |
| Текст вылезает из слайда | слишком много текста или мелкий кегль | сократить текст, `check_presentation_layout.py` |
| PDF не напечатался | Chrome не найден или ошибка печати | `python3 scripts/build_site.py --no-pdf`, проверить `google-chrome` |
| Битые ссылки на сайте | файл не скопирован или путь неверный | `python3 scripts/check_links.py`, править источник |
| `plan.yml` расходится с КТП | план не пересобран | `python3 scripts/pipeline.py check`; план не править руками |
| Материал вдруг `stale` | текст изменился после отчёта | перепроверить методистом; не поднимать статус вручную |
| `1-p1` и `11-p1` путаются | поиск по подстроке | ID искать по границам, как `pipeline.py` |

## 20. Типичные ошибки

1. **Скриншот «как должно быть».** Нарисованный интерфейс выглядит лучше
   реального, но врёт. Правильно: фактический прогон, даже если он некрасив.
2. **Схема ради схемы.** Три стиля в одном занятии и схема, повторяющая
   абзац. Правильно: одна схема на один тезис, не больше двух стилей.
3. **График без данных.** Красивая картинка без источника. Правильно:
   данные + спецификация + подпись.
4. **Ручная правка сгенерированного.** Правка HTML сайта, `board.excalidraw`,
   `plan.yml`, `umk.docx`. Правильно: источник и пересборка.
5. **Код без языка и вывод в блоке кода.** Нельзя отличить вывод от
   исходника. Правильно: язык у кода, `text` у вывода.
6. **Секреты на скриншоте.** Токены, пароли, ФИО, домашние пути. Правильно:
   вырезать до вставки.
7. **Глобальная установка.** `npm install -g`, `sudo apt install`.
   Правильно: локально (`npm install --no-save`, `.venv`, `.tools/`).
8. **Артефакт без исходника.** PNG есть, `.mmd` потерян. Правильно:
   исходник коммитится рядом.
9. **Длинные строки в коде.** Больше 80 символов. Правильно: переносить.
10. **Презентация-пересказ лекции.** Абзацы лекции на слайде. Правильно:
    один тезис на слайд, заметки с подробностями.
11. **`draft` выдан за `ready`.** Нет отчёта или `object_sha`. Правильно:
    статус считает `pipeline.py`, а не автор.
12. **Правка после проверки без перепроверки.** Статус `stale` игнорируется.
    Правильно: новая версия → новая проверка.
13. **Чужие данные.** Скриншот из чужого проекта. Правильно: свой прогон.

## 21. Источники и как обновлять документ

Реестр обновляется по мере появления инструментов, но не «по вкусу»:

1. Новый инструмент сначала проходит **пилот**: лицензия, локальная
   установка, один реальный артефакт, проверка глазами, `check_links.py`
   и `check_materials.py`.
2. Результат пилота записывается в `docs/tooling-decisions/` по форме
   `YYYY-MM-DD-<tool>.md`: лицензия, команда установки, реальный артефакт,
   проверка, время, ограничения и вывод «берём в ядро или нет».
3. После записи инструмент появляется в таблицах этого документа.
4. Инструмент, который перестал использоваться, уходит в «не берём» с
   причиной, а не исчезает молча.

Официальные источники для деталей:

- Mermaid — документация mermaid.js.org и GitHub Docs (рендер Markdown).
- D2 — d2lang.com и исходники terrastruct/d2.
- Excalidraw — excalidraw.com/docs и excalidraw/excalidraw.
- Pandoc — pandoc.org/MANUAL.html.
- LibreOffice — documentation.libreoffice.org.
- Vega-Lite — vega.github.io/vega-lite.
- Playwright — playwright.dev.
- VHS — github.com/charmbracelet/vhs.
- DBeaver — dbeaver.com/docs.
- .NET и EF Core — learn.microsoft.com (через `ms_learn`).
- C# и ASP.NET Core — learn.microsoft.com (через `ms_learn`).

Ссылки на внешние источники проверяются `check_links.py --online`;
каталожные записи ЭБС сверяются вручную по `syllabus/sources.yml`.

Дата последней сверки: 2026-12-13. При изменении окружения обновляется
таблица в разделе 4 и дата здесь.
