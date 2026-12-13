#!/usr/bin/env python3
"""Собирает syllabus/rp.docx из syllabus/rp.md по бланку templates/rp-pm.docx.

Pandoc берёт стили, шрифты и поля из официального бланка колледжа, поэтому
документ наследует оформление формы, а не дефолтный шаблон Word.

Запуск из корня репозитория предмета:
    python3 scripts/build_rp_docx.py
"""

from __future__ import annotations

import subprocess
import sys
from pathlib import Path

from docx import Document
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.shared import Cm, Pt

ROOT = Path(__file__).resolve().parent.parent
SRC = ROOT / "syllabus" / "rp.md"
OUT = ROOT / "syllabus" / "rp.docx"
REFERENCE = ROOT / "templates" / "rp-pm.docx"


def postprocess() -> None:
    """Приводит стили к видимому оформлению бланка: TNR 14, поля, отступ."""
    document = Document(str(OUT))
    normal = document.styles["Normal"]
    normal.font.name = "Times New Roman"
    normal.font.size = Pt(14)
    normal.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    normal.paragraph_format.first_line_indent = Cm(1.25)
    normal.paragraph_format.line_spacing = 1.0
    for section in document.sections:
        section.left_margin = Cm(3.0)
        section.right_margin = Cm(1.5)
        section.top_margin = Cm(2.0)
        section.bottom_margin = Cm(2.0)
    for style in document.styles:
        name = style.name or ""
        if name.startswith("Heading"):
            style.font.name = "Times New Roman"
        elif name in ("Table", "Compact"):
            style.font.size = Pt(10)
    document.save(str(OUT))


def main() -> int:
    if not SRC.exists() or not REFERENCE.exists():
        print("ERROR: нет syllabus/rp.md или templates/rp-pm.docx", file=sys.stderr)
        return 1
    result = subprocess.run(
        ["pandoc", str(SRC), "-f", "markdown", "-t", "docx",
         "--reference-doc", str(REFERENCE), "-o", str(OUT)],
        capture_output=True, text=True,
    )
    if result.returncode != 0:
        print("ERROR: pandoc: " + result.stderr.strip(), file=sys.stderr)
        return 1
    postprocess()
    print(f"РП: собран {OUT.relative_to(ROOT)} по бланку")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
