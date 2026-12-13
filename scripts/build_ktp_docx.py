#!/usr/bin/env python3
"""Собирает syllabus/ktp.docx, заполняя официальный бланк templates/ktp.docx.

Бланк колледжа не содержит placeholders, поэтому документ не строится заново:
заполняются существующие абзацы, ячейки и строки таблицы, а стили, поля,
колонтитулы и разрывы секций остаются бланковыми.

Запуск из корня репозитория предмета:
    python3 scripts/build_ktp_docx.py
    python3 scripts/build_ktp_docx.py --check
"""

from __future__ import annotations

import argparse
import copy
import sys
from pathlib import Path

import yaml
from docx import Document
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.table import _Row
from docx.text.paragraph import Paragraph

ROOT = Path(__file__).resolve().parent.parent
TEMPLATE = ROOT / "templates" / "ktp.docx"
OUT = ROOT / "syllabus" / "ktp.docx"

KIND_LABELS = {
    "lecture": "Лекция",
    "practice": "Практическая работа",
    "selfstudy": "Самостоятельная работа",
    "lab": "Лабораторная работа",
}
SPECIALTY_NAME = "Информационные системы и программирование"


def load(rel: str) -> dict:
    return yaml.safe_load((ROOT / rel).read_text(encoding="utf-8")) or {}


def set_text(paragraph: Paragraph, text: str) -> None:
    """Заменить текст абзаца, сохранив формат первого run (стиль бланка)."""
    runs = paragraph.runs
    if runs:
        runs[0].text = text
        for run in runs[1:]:
            run._element.getparent().remove(run._element)
    else:
        paragraph.add_run(text)


def insert_after(paragraph: Paragraph, text: str, *, bold: bool | None = None) -> Paragraph:
    new_p = copy.deepcopy(paragraph._p)
    paragraph._p.addnext(new_p)
    result = Paragraph(new_p, paragraph._parent)
    set_text(result, text)
    if bold is not None:
        for run in result.runs:
            run.bold = bold
    return result


def append_lines(paragraph: Paragraph, lines: list[str]) -> None:
    current = paragraph
    for line in lines:
        current = insert_after(current, str(line), bold=False)


def set_cell(cell, text: str) -> None:
    first = cell.paragraphs[0]
    set_text(first, text)
    for extra in cell.paragraphs[1:]:
        extra._p.getparent().remove(extra._p)


def fill_row(row: _Row, values: list[str]) -> None:
    for cell, value in zip(row.cells, values):
        set_cell(cell, value)


def initials(full_name: str) -> str:
    parts = full_name.split()
    if len(parts) < 2:
        return full_name
    return " ".join(p[0] + "." for p in parts[1:]) + " " + parts[0]


def title_page(doc: Document, data: dict) -> None:
    course = data.get("course") or {}
    header = data.get("header") or {}
    hours = data.get("hours") or {}
    ps = doc.paragraphs

    approved = str(header.get("approved_by") or "")
    role, name = "Заместитель директора по учебно-воспитательной работе", "Е.В. Саклакова"
    if approved:
        bits = approved.rsplit(" ", 2)
        if len(bits) == 3:
            role, name = bits[0], f"{bits[1]} {bits[2]}"
    set_text(ps[7], role)
    set_text(ps[8], f"________________ {name}")
    set_text(ps[9], "«_____» _____________ 2026 года")

    set_text(ps[13], f"По {course.get('code', '')} «{course.get('title', '')}»")
    set_text(ps[14],
             f"на {course.get('semester', '')} семестр {course.get('year', '')} "
             f"учебный год\tкурс {course.get('study_year', '')}\t"
             f"группа {course.get('group', '')}")
    set_text(ps[15], "")
    set_text(ps[16], f"Преподаватель(и): {course.get('teacher', '')}")

    set_text(ps[17],
             f"Курс {course.get('study_year', '')}, Специальность "
             f"{course.get('specialty', '')} «{SPECIALTY_NAME}»"
             f"\t\t\tОбщее количество часов – {hours.get('total', 0)}, "
             f"аудиторных – {hours.get('teacher', 0)}")
    set_text(ps[18],
             f"в том числе:\tтеоретические занятия – {hours.get('theory', 0)}\t\t\t\t"
             f" практические занятия – {hours.get('practice', 0)}\t\t\t\t"
             f" лабораторные работы – {hours.get('lab', 0)}\t\t\t"
             f" курсовая работа – {hours.get('course_design', 0)}\t"
             f" самостоятельная работа – {hours.get('selfstudy', 0)}\t\t")
    set_text(ps[19], ps[19].text.replace("в 2023 году", "в 2026 году"))

    table = doc.tables[0]
    set_cell(table.rows[0].cells[0],
             "Рассмотрено на заседании цикловой комиссии\n"
             f"{header.get('considered_at', '')}")
    set_cell(table.rows[1].cells[0], f"Протокол {header.get('protocol', '')}")
    set_cell(table.rows[1].cells[2],
             f"Методист _____________________ {header.get('methodist', '')}")
    set_cell(table.rows[2].cells[0],
             f"Председатель _________________ / {header.get('chairman', '')}")
    set_cell(table.rows[2].cells[2], "« ____ » _____________________ 2026 г.")


def sources(doc: Document) -> None:
    lists = (load("syllabus/sources.yml") or {}).get("lists") or {}
    ps = doc.paragraphs
    headings = {"main": ps[25], "additional": ps[27], "internet": ps[29]}
    for key in ("internet", "additional", "main"):
        items = lists.get(key) or []
        if items:
            append_lines(headings[key], [str(item) for item in items])


def lessons_table(doc: Document, data: dict) -> None:
    table = doc.tables[1]
    rows = list(table.rows[1:])
    needed = sum(1 + len(s.get("lessons") or []) for s in data.get("sections") or [])
    while len(rows) < needed:
        new_tr = copy.deepcopy(table.rows[-1]._tr)
        table._tbl.append(new_tr)
        rows.append(_Row(new_tr, table))
    index = 0
    number = 0
    for section in data.get("sections") or []:
        row = rows[index]
        index += 1
        merged = row.cells[0].merge(row.cells[-1])
        set_cell(merged, f"Раздел {section.get('number')}. {section.get('title', '')}")
        for run in merged.paragraphs[0].runs:
            run.bold = True
        for lesson in section.get("lessons") or []:
            number += 1
            fill_row(rows[index], [
                str(lesson.get("number", number)),
                str(lesson.get("title", "")),
                str(lesson.get("hours", 0)),
                KIND_LABELS.get(str(lesson.get("kind")), str(lesson.get("kind"))),
                str(lesson.get("visual", "")),
                str(lesson.get("homework", "")),
            ])
            index += 1
    for row in rows[index:]:
        table._tbl.remove(row._tr)


def main() -> int:
    parser = argparse.ArgumentParser(description="Заполнение syllabus/ktp.docx по бланку")
    parser.add_argument("--check", action="store_true", help="только проверить вход")
    args = parser.parse_args()

    if not TEMPLATE.exists():
        print(f"ERROR: нет формы {TEMPLATE.relative_to(ROOT)}", file=sys.stderr)
        return 1
    data = load("syllabus/ktp.yml")
    lessons = [lesson for section in data.get("sections") or []
               for lesson in section.get("lessons") or []]
    if not lessons:
        print("ERROR: syllabus/ktp.yml не заполнен", file=sys.stderr)
        return 1
    if args.check:
        print(f"КТП: бланк читается, занятий {len(lessons)}")
        return 0

    doc = Document(TEMPLATE)
    signature = doc.paragraphs[33]
    title_page(doc, data)
    lessons_table(doc, data)
    sources(doc)
    set_text(signature,
             "Преподаватель(и) разработчик(и) _______________________ / "
             f"{initials(str((data.get('course') or {}).get('teacher', '')))}")
    doc.save(OUT)
    print(f"КТП: собран {OUT.relative_to(ROOT)} по бланку; занятий {len(lessons)}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
