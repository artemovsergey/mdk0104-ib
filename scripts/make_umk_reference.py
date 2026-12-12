#!/usr/bin/env python3
"""Собирает templates/umk-reference.docx для pandoc: стили УМК и формат A4.

Запуск: python3 scripts/make_umk_reference.py
"""
from __future__ import annotations

import subprocess
from pathlib import Path

from docx import Document
from docx.enum.style import WD_STYLE_TYPE
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
from docx.shared import Emu, Pt

ROOT = Path(__file__).resolve().parent.parent
OUT = ROOT / "templates" / "umk-reference.docx"

# Формат страницы как в templates/rp-pm.docx (A4, поля по Положению).
PAGE_WIDTH = Emu(7560310)
PAGE_HEIGHT = Emu(10692130)
MARGIN_TOP = Emu(1080135)
MARGIN_RIGHT = Emu(539750)
MARGIN_BOTTOM = Emu(720090)
MARGIN_LEFT = Emu(720090)


def find_style(document: Document, name: str):
    for style in document.styles:
        if style.name == name:
            return style
    return None


def ensure_style(document: Document, name: str):
    return find_style(document, name) or document.styles.add_style(
        name, WD_STYLE_TYPE.PARAGRAPH
    )


def main() -> int:
    OUT.parent.mkdir(parents=True, exist_ok=True)
    res = subprocess.run(
        ["pandoc", "--print-default-data-file", "reference.docx"],
        capture_output=True,
    )
    if res.returncode != 0:
        print("ERROR: pandoc не отдал reference.docx")
        return 1
    temp = OUT.with_suffix(".tmp.docx")
    temp.write_bytes(res.stdout)

    document = Document(str(temp))
    for section in document.sections:
        section.page_width = PAGE_WIDTH
        section.page_height = PAGE_HEIGHT
        section.top_margin = MARGIN_TOP
        section.right_margin = MARGIN_RIGHT
        section.bottom_margin = MARGIN_BOTTOM
        section.left_margin = MARGIN_LEFT

    normal = find_style(document, "Normal")
    title_page = ensure_style(document, "Title Page")
    title_page.base_style = normal
    title_page.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.CENTER
    title_page.paragraph_format.first_line_indent = Emu(0)
    title_page.paragraph_format.space_after = Emu(0)

    source_code = ensure_style(document, "Source Code")
    source_code.base_style = normal
    source_code.font.name = "Consolas"
    source_code.font.size = Pt(10)

    for level in range(1, 6):
        style = find_style(document, f"Heading {level}")
        if style is None:
            continue
        p_pr = style.element.get_or_add_pPr()
        if p_pr.find(qn("w:outlineLvl")) is None:
            outline = OxmlElement("w:outlineLvl")
            outline.set(qn("w:val"), str(level - 1))
            p_pr.append(outline)

    document.save(str(OUT))
    temp.unlink(missing_ok=True)
    print(f"Справочный документ: {OUT.relative_to(ROOT)}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
