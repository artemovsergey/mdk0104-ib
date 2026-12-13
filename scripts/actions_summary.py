#!/usr/bin/env python3
"""Печатает сводку развёртывания для страницы GitHub Actions.

Таблица повторяет содержание курса: разделы, темы, виды занятий, часы и
ссылки на материалы. Ссылки на документы курса (DOCX и PDF) выводятся
отдельным блоком.

    python3 scripts/actions_summary.py --base-url https://user.github.io/repo/
"""

from __future__ import annotations

import argparse
from pathlib import Path

import yaml

ROOT = Path(__file__).resolve().parent.parent
KINDS = {
    "lecture": "Лекция",
    "practice": "Практика",
    "selfstudy": "Самостоятельная",
    "lab": "Лабораторная",
}
DOCUMENTS = [
    ("Рабочая программа", "syllabus/rp.docx", "rp.docx"),
    ("Рабочая программа, просмотр", "syllabus/rp.pdf", "rp.pdf"),
    ("Календарно-тематический план", "syllabus/ktp.docx", "ktp.docx"),
    ("Календарно-тематический план, просмотр", "syllabus/ktp.pdf", "ktp.pdf"),
    ("УМК", "dist/umk/umk.docx", "umk.docx"),
    ("УМК, просмотр", "dist/umk/umk.pdf", "umk.pdf"),
]


def load(rel: str) -> dict:
    path = ROOT / rel
    if not path.exists():
        return {}
    return yaml.safe_load(path.read_text(encoding="utf-8")) or {}


def cell(value: object) -> str:
    return str(value).replace("|", "\\|").replace("\n", " ")


def material_links(lesson: dict, base: str) -> list[str]:
    lid = str(lesson.get("id") or "")
    file = str(lesson.get("file") or "")
    links = []
    if file and (ROOT / file).exists():
        links.append(f"[конспект]({base}chapter-01/{Path(file).stem}.html)")
    built = ROOT / "presentations" / "built" / lid
    deck = str(lesson.get("presentation") or "")
    if (built / "course.pdf").exists():
        links.append(f"[презентация]({base}presentations/{lid}/course.pdf)")
    elif deck and (ROOT / deck).exists():
        links.append(f"[презентация]({base}chapter-01/{Path(deck).stem}.html)")
    if (built / "board.excalidraw").exists():
        links.append(f"[доска]({base}presentations/{lid}/board.excalidraw)")
    return links


def summary(base: str) -> str:
    plan = load("plan.yml")
    meta = (load("course.yaml").get("course") or {})
    title = f"{meta.get('code', '')}. {meta.get('title', '')}".strip(". ")
    lines = [f"## {title}", ""]
    if base:
        lines.extend([f"[Страница курса]({base})", ""])
    lines.extend([
        "| № | Раздел | Тема | Вид | Часы | Материалы |",
        "|---:|---|---|---|---:|---|",
    ])
    number = 0
    for section in plan.get("sections") or []:
        lessons = section.get("lessons") or []
        for offset, lesson in enumerate(lessons):
            number += 1
            section_cell = ""
            if offset == 0:
                section_cell = (
                    f"Раздел {section.get('number', '')}. "
                    f"{section.get('title', '')}"
                )
            links = material_links(lesson, base)
            lines.append(
                f"| {number} | {cell(section_cell)} | {cell(lesson.get('title', ''))} "
                f"| {KINDS.get(str(lesson.get('kind')), 'Занятие')} "
                f"| {cell(lesson.get('hours', ''))} "
                f"| {' · '.join(links) if links else '—'} |"
            )
    documents = [
        f"[{name}]({base}documents/{target})"
        for name, source, target in DOCUMENTS
        if (ROOT / source).exists()
    ]
    if documents:
        lines.extend(["", "### Документы", ""])
        lines.extend(f"- {link}" for link in documents)
    lines.append("")
    return "\n".join(lines)


def main() -> int:
    ap = argparse.ArgumentParser(description=__doc__)
    ap.add_argument("--base-url", default="", help="адрес опубликованного сайта")
    ap.add_argument("--output", default="-", help="файл вывода или - для stdout")
    args = ap.parse_args()
    base = args.base_url.rstrip("/") + "/" if args.base_url else ""
    text = summary(base)
    if args.output == "-":
        print(text, end="")
    else:
        Path(args.output).write_text(text, encoding="utf-8")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
