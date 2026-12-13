#!/usr/bin/env python3
"""Собирает УМК из готовых материалов курса.

Запуск из корня репозитория предмета:
    python3 scripts/build_umk.py            # dist/umk/umk.md + .docx
    python3 scripts/build_umk.py --md-only  # только Markdown

Состав — по Положению об УМК (раздел 7): титульный лист, нормативно-правовое
обеспечение, учебно-методические материалы, оценочные средства, приложения.
Источник правды не переписывается: материалы вставляются как есть, меняется
только уровень заголовков и пути к вложениям.

Занятия без материала в УМК не попадают, но перечисляются в разделе «Состав
выпуска» — молча пропускать их нельзя.
"""

from __future__ import annotations

import argparse
import os
import re
import shutil
import subprocess
import sys
from pathlib import Path

import yaml

ROOT = Path(__file__).resolve().parent.parent
OUT_DIR = ROOT / "dist" / "umk"
ASSESSMENT_FILE = "docs/assessment/intermediate-attestation.md"
ENTRY_CONTROL_FILE = "docs/assessment/entry-control.md"
MILESTONE_CONTROL_FILE = "docs/assessment/milestone-control.md"
PAGEBREAK = "<!-- PAGEBREAK -->"
PAGEBREAK_OPENXML = (
    "```{=openxml}\n"
    '<w:p><w:r><w:br w:type="page"/></w:r></w:p>\n'
    "```\n"
)
TOC_OPENXML = (
    "```{=openxml}\n"
    '<w:p><w:pPr><w:pStyle w:val="TOCHeading"/></w:pPr>'
    "<w:r><w:t>Содержание</w:t></w:r></w:p>\n"
    '<w:p><w:r><w:fldChar w:fldCharType="begin"/></w:r>'
    '<w:r><w:instrText xml:space="preserve"> TOC \\o "1-2" \\h \\z \\u </w:instrText></w:r>'
    '<w:r><w:fldChar w:fldCharType="separate"/></w:r>'
    "<w:r><w:t>Обновите поле оглавления (F9), чтобы увидеть содержание.</w:t></w:r>"
    '<w:r><w:fldChar w:fldCharType="end"/></w:r></w:p>\n'
    "```\n"
)

KIND_LABEL = {
    "lecture": "Лекция",
    "practice": "Практическое занятие",
    "selfstudy": "Самостоятельная работа",
    "coursedesign": "Курсовое проектирование",
    "consultation": "Консультация",
    "exam": "Промежуточная аттестация",
}


def load(rel: str) -> dict:
    path = ROOT / rel
    if not path.exists():
        return {}
    return yaml.safe_load(path.read_text(encoding="utf-8")) or {}

def text(rel: str) -> str:
    path = ROOT / rel
    return path.read_text(encoding="utf-8") if path.exists() else ""


def shift_headings(md: str, levels: int = 2) -> str:
    """Понижает заголовки вне блоков кода, чтобы материал встал внутрь УМК."""
    out: list[str] = []
    fenced = False
    for line in md.splitlines():
        if line.startswith("```"):
            fenced = not fenced
            out.append(line)
            continue
        if not fenced and line.startswith("#"):
            out.append("#" * levels + line)
        else:
            out.append(line)
    return "\n".join(out)


def retarget_assets(md: str, source: Path) -> str:
    """Переписывает относительные пути вложений на путь от dist/umk."""

    def fix(match: re.Match[str]) -> str:
        target = match.group(2)
        if target.startswith(("http://", "https://", "/", "dist/", "..")):
            return match.group(0)
        absolute = (source.parent / target).resolve()
        rel = os.path.relpath(absolute, OUT_DIR.resolve())
        return f"{match.group(1)}({rel})"

    return re.sub(r"(!?\[[^\]]*\])\(([^)]+)\)", fix, md)


def drop_first_h1(md: str) -> str:
    """Убирает заголовок документа: его роль играет заголовок раздела УМК."""
    lines = md.splitlines()
    for index, line in enumerate(lines):
        if line.startswith("# "):
            return "\n".join(lines[:index] + lines[index + 1:])
    return md


def frontmatter_planned(rel: str) -> bool:
    body = text(rel)
    match = re.match(r"^---\n(.*?)\n---\n", body, re.S)
    if not match:
        return False
    try:
        data = yaml.safe_load(match.group(1)) or {}
    except yaml.YAMLError:
        return False
    return bool(data.get("planned", False))


def strip_frontmatter(md: str) -> str:
    return re.sub(r"^---\n.*?\n---\n", "", md, count=1, flags=re.S)


def course_code() -> str:
    data = load("course.yaml")
    course = data.get("course") or data
    return str(course.get("code", ""))


def specialty_name() -> str:
    """Название специальности берётся из утверждённой РП, а не придумывается."""
    match = re.search(r"Специальность\s+\S+\s+«([^»]+)»", text("syllabus/rp.md"))
    return match.group(1) if match else ""


def teacher_short(full: str) -> str:
    parts = full.split()
    if len(parts) < 2:
        return full
    return parts[0] + " " + " ".join(part[0] + "." for part in parts[1:])


def title_page() -> str:
    data = load("course.yaml")
    course = data.get("course") or data
    tpl = text("templates/titlepage.md")
    if not tpl:
        print("ERROR: нет templates/titlepage.md", file=sys.stderr)
        sys.exit(1)
    year = str(course.get("year", ""))
    values = {
        "code": course.get("code", ""),
        "title": course.get("title", ""),
        "specialty": course.get("specialty", ""),
        "specialty_title": specialty_name(),
        "group": course.get("group", ""),
        "teacher": course.get("teacher", ""),
        "teacher_short": teacher_short(str(course.get("teacher", ""))),
        "year": year,
        "year_start": year.split("/")[0],
    }
    page = tpl
    for key, value in values.items():
        page = page.replace("{{ %s }}" % key, str(value))
    if "{{" in page:
        print("ERROR: в титульном листе остались плейсхолдеры", file=sys.stderr)
        sys.exit(1)
    return page.strip() + "\n\n" + PAGEBREAK + "\n"


def normative_block() -> str:
    parts = ["# Нормативно-правовое обеспечение\n", PAGEBREAK + "\n"]
    parts.append("## Рабочая программа\n\n")
    rp = drop_first_h1(strip_frontmatter(text("syllabus/rp.md")))
    parts.append(shift_headings(rp, 1) + "\n\n")
    parts.append(PAGEBREAK + "\n## Календарно-тематический план\n\n")
    ktp = drop_first_h1(strip_frontmatter(text("syllabus/ktp.md")))
    parts.append(shift_headings(ktp, 1) + "\n\n")
    return "".join(parts)


def materials_block(plan: dict) -> tuple[str, list[str], list[str]]:
    """Возвращает раздел, список вошедших занятий и список пропущенных."""
    parts = ["# Учебно-методические материалы\n", PAGEBREAK + "\n"]
    included: list[str] = []
    skipped: list[str] = []
    for section in plan.get("sections") or []:
        parts.append(f"## Раздел {section.get('number')}. {section.get('title', '')}\n\n")
        for lesson in section.get("lessons") or []:
            lid = str(lesson.get("id", ""))
            rel = str(lesson.get("file") or "")
            label = KIND_LABEL.get(str(lesson.get("kind")), "Занятие")
            title = lesson.get("title", "")
            if not rel or not (ROOT / rel).exists() or frontmatter_planned(rel):
                skipped.append(f"{lid} — {label.lower()} «{title}»")
                continue
            body = drop_first_h1(strip_frontmatter(text(rel)))
            body = retarget_assets(body, ROOT / rel)
            parts.append(f"### {label} {lesson.get('number')}. {title}\n\n")
            parts.append(shift_headings(body, 2) + "\n\n")
            included.append(f"{lid} — {label.lower()} «{title}»")
            deck = str(lesson.get("presentation") or "")
            if deck and (ROOT / deck).exists():
                deck_body = drop_first_h1(strip_frontmatter(text(deck)))
                deck_body = retarget_assets(deck_body, ROOT / deck)
                parts.append(f"#### Презентация к занятию {lid}\n\n")
                parts.append(shift_headings(deck_body, 3) + "\n\n")
                included.append(f"{lid} — презентация `{deck}`")
            parts.append(PAGEBREAK + "\n")
    return "".join(parts), included, skipped


def section_body(body: str, pattern: str) -> str | None:
    """Возвращает раздел без его заголовка: заголовок с id добавляет сборка."""
    chunk = re.search(pattern, body, re.S | re.M)
    if not chunk:
        return None
    return re.sub(r"\A##[^\n]*\n+", "", chunk.group(0))


def control_section(title: str, rel: str) -> str:
    """Раздел оценочных средств из отдельного документа."""
    parts = [f"## {title}\n\n"]
    body = drop_first_h1(strip_frontmatter(text(rel)))
    if body.strip():
        parts.append(shift_headings(body, 1) + "\n\n")
    else:
        print(f"WARN: нет {rel} — материалы «{title}» не включены",
              file=sys.stderr)
    return "".join(parts)


def assessment_block(plan: dict) -> str:
    parts = ["# Оценочные средства контроля обучения\n", PAGEBREAK + "\n"]
    parts.append(control_section("Входной контроль", ENTRY_CONTROL_FILE))
    parts.append(
        "## Текущий контроль\n\n"
        "Средства текущего контроля — приёмочные критерии практических занятий\n"
        "и тесты эталонных решений. Проверяются командами из текста практики.\n\n"
    )
    for section in plan.get("sections") or []:
        for lesson in section.get("lessons") or []:
            if lesson.get("kind") != "practice":
                continue
            rel = str(lesson.get("file") or "")
            if not rel or not (ROOT / rel).exists() or frontmatter_planned(rel):
                continue
            body = text(rel)
            variants = section_body(body, r"^## Варианты заданий.*?(?=^## |\Z)")
            if variants:
                parts.append(f"### Варианты заданий: {lesson.get('id')}\n\n")
                parts.append(shift_headings(retarget_assets(variants, ROOT / rel), 1) + "\n\n")
            criteria = section_body(body, r"^## Критерии оценки.*?(?=^## |\Z)")
            if criteria:
                parts.append(f"### Критерии оценки: {lesson.get('id')}\n\n")
                parts.append(shift_headings(criteria, 1) + "\n\n")
    parts.append(control_section("Рубежный контроль", MILESTONE_CONTROL_FILE))
    parts.append("## Промежуточная аттестация\n\n")
    assessment = drop_first_h1(strip_frontmatter(text(ASSESSMENT_FILE)))
    if assessment.strip():
        parts.append(shift_headings(assessment, 1) + "\n\n")
    else:
        print(f"WARN: нет {ASSESSMENT_FILE} — материалы промежуточной аттестации не включены",
              file=sys.stderr)
    return "".join(parts)


def sources_block() -> str:
    """Источники: явный список sources, иначе библиографические lists."""
    data = load("syllabus/sources.yml")
    sources = data.get("sources") or []
    if sources:
        parts = ["| Источник | Ссылка | Дата обращения |\n|---|---|---|\n"]
        for item in sources:
            parts.append(
                f"| {item.get('title', '')} | {item.get('url', '')} "
                f"| {item.get('accessed', '')} |\n"
            )
        return "".join(parts)

    labels = [
        ("main", "Основная литература"),
        ("additional", "Дополнительная литература"),
        ("internet", "Интернет-ресурсы"),
    ]
    lists = data.get("lists") or {}
    parts: list[str] = []
    for key, label in labels:
        items = lists.get(key) or []
        if not items:
            continue
        parts.append(f"### {label}\n\n")
        for item in items:
            if isinstance(item, dict):
                title = item.get("title", "")
                url = item.get("url", "")
                parts.append(f"- {title}" + (f" — {url}" if url else "") + "\n")
            else:
                parts.append(f"- {item}\n")
        parts.append("\n")
    if not parts:
        parts.append("Источники в `syllabus/sources.yml` не заданы.\n")
    return "".join(parts)


def appendix_block(included: list[str], skipped: list[str]) -> str:
    normative = load("syllabus/normative.yml").get("documents") or []
    outcomes = load("syllabus/outcomes.yml").get("outcomes") or []

    parts = ["# Приложения\n", PAGEBREAK + "\n## Приложение 1. Состав выпуска\n\n"]
    parts.append(f"Вошло в УМК: {len(included)}.\n\n")
    for line in included:
        parts.append(f"- {line}\n")
    parts.append(f"\nНе вошло: {len(skipped)}.\n\n")
    if skipped:
        for line in skipped:
            parts.append(f"- {line}\n")
        parts.append(
            "\nЗанятия из списка «не вошло» есть в плане и КТП, но материал по ним\n"
            "ещё не написан. В УМК они попадут после прохождения ворот этапа 4.\n"
        )
    else:
        parts.append("Все занятия плана вошли в УМК.\n")

    parts.append("\n## Приложение 2. Планируемые результаты\n\n")
    parts.append("| Код | Результат |\n|---|---|\n")
    for item in outcomes:
        parts.append(f"| {item.get('code', '')} | {item.get('text', '')} |\n")

    parts.append("\n## Приложение 3. Нормативные документы\n\n")
    parts.append("| Документ | Файл |\n|---|---|\n")
    for item in normative:
        parts.append(f"| {item.get('title', '')} | `{item.get('file', '')}` |\n")

    parts.append("\n## Приложение 4. Источники\n\n")
    parts.append(sources_block())
    return "".join(parts)


def report(included: list[str], skipped: list[str], out_md: Path) -> int:
    print(f"УМК: {out_md.relative_to(ROOT)}; вошло {len(included)}, не вошло {len(skipped)}")
    if not included:
        print("ERROR: в УМК не вошло ни одного занятия", file=sys.stderr)
        return 1
    return 0


def postprocess_docx(docx: Path) -> None:
    """Доводит DOCX до требований колледжа: рамки, стили, поля, заголовки."""
    from docx import Document
    from docx.enum.text import WD_ALIGN_PARAGRAPH
    from docx.oxml import OxmlElement
    from docx.oxml.ns import qn
    from docx.shared import Cm, Pt

    document = Document(str(docx))

    normal = document.styles["Normal"]
    normal.font.name = "Times New Roman"
    normal.font.size = Pt(14)
    normal.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    normal.paragraph_format.first_line_indent = Cm(1.5)
    normal.paragraph_format.line_spacing = 1.0
    for section in document.sections:
        section.left_margin = Cm(3.0)
        section.right_margin = Cm(1.0)
        section.top_margin = Cm(2.0)
        section.bottom_margin = Cm(2.0)

    for style in document.styles:
        name = style.name or ""
        if name in ("Table", "Compact", "Table Paragraph"):
            style.font.size = Pt(10)
        elif name.startswith("Heading"):
            style.font.name = "Times New Roman"

    for table in document.tables:
        tbl_pr = table._tbl.tblPr
        for old in tbl_pr.findall(qn("w:tblBorders")):
            tbl_pr.remove(old)
        borders = OxmlElement("w:tblBorders")
        for edge in ("top", "left", "bottom", "right", "insideH", "insideV"):
            element = OxmlElement(f"w:{edge}")
            element.set(qn("w:val"), "single")
            element.set(qn("w:sz"), "4")
            element.set(qn("w:space"), "0")
            element.set(qn("w:color"), "000000")
            borders.append(element)
        for tag in ("w:tblLayout", "w:tblCellMar", "w:tblLook"):
            successor = tbl_pr.find(qn(tag))
            if successor is not None:
                successor.addprevious(borders)
                break
        else:
            tbl_pr.append(borders)

    for level in range(1, 6):
        style = next((item for item in document.styles
                      if item.style_id == f"Heading{level}"), None)
        if style is None:
            continue
        p_pr = style.element.get_or_add_pPr()
        if p_pr.find(qn("w:outlineLvl")) is None:
            outline = OxmlElement("w:outlineLvl")
            outline.set(qn("w:val"), str(level - 1))
            p_pr.append(outline)
    document.save(str(docx))


def to_docx(md: Path) -> Path | None:
    docx = md.with_suffix(".docx")
    ref = ROOT / "templates" / "umk-reference.docx"
    if not ref.exists():
        ref = ROOT / "templates" / "rp-pm.docx"
    cmd = ["pandoc", md.name, "-f", "markdown", "-t", "docx", "-o", docx.name]
    if ref.exists():
        cmd += ["--reference-doc", str(ref)]
    if not shutil.which("pandoc"):
        print("WARN: pandoc не найден — DOCX не собран", file=sys.stderr)
        return None
    res = subprocess.run(cmd, capture_output=True, text=True, cwd=str(md.parent))
    if res.stderr.strip():
        for line in res.stderr.strip().splitlines():
            print(f"WARN pandoc: {line}", file=sys.stderr)
    if res.returncode != 0:
        print("ERROR: pandoc: " + res.stderr.strip(), file=sys.stderr)
        return None
    return docx


def main() -> int:
    ap = argparse.ArgumentParser(description=__doc__)
    ap.add_argument("--md-only", action="store_true", help="не собирать DOCX")
    args = ap.parse_args()

    plan = load("plan.yml")
    if not plan.get("sections"):
        print("ERROR: plan.yml пуст — УМК собирать не из чего", file=sys.stderr)
        return 1
    if not text("syllabus/rp.md") or not text("syllabus/ktp.md"):
        print("ERROR: нет syllabus/rp.md или ktp.md", file=sys.stderr)
        return 1

    materials, included, skipped = materials_block(plan)
    toc = TOC_OPENXML + "\n" + PAGEBREAK + "\n"
    parts = [title_page(), toc, normative_block(), materials,
             assessment_block(plan), appendix_block(included, skipped)]

    OUT_DIR.mkdir(parents=True, exist_ok=True)
    out_md = OUT_DIR / "umk.md"
    out_md.write_text("".join(parts), encoding="utf-8")

    code = report(included, skipped, out_md)
    if code:
        return code

    if args.md_only:
        return 0

    prepared = OUT_DIR / "_umk_docx.md"
    prepared.write_text(out_md.read_text(encoding="utf-8").replace(PAGEBREAK, PAGEBREAK_OPENXML), encoding="utf-8")
    docx = to_docx(prepared)
    if docx:
        docx.replace(OUT_DIR / "umk.docx")
        postprocess_docx(OUT_DIR / "umk.docx")
        print(f"DOCX: {(OUT_DIR / 'umk.docx').relative_to(ROOT)}")
        print("PDF:  печатает scripts/build_site.py из HTML (Chrome), не LibreOffice")
    prepared.unlink(missing_ok=True)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
