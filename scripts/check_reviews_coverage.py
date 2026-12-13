#!/usr/bin/env python3
"""Ворота покрытия проверок: у каждого объекта есть свежий отчёт методиста.

Запуск из корня репозитория предмета:
    python3 scripts/check_reviews_coverage.py

Проверяется две группы объектов:

- занятия из ``plan.yml``: у каждого написанного занятия есть отчёт в
  ``docs/reviews/<id>/`` с вердиктом «да» или «после исправлений» и
  ``object_sha``, равным текущему отпечатку файла;
- объекты из ``docs/approvals.yml`` (``rp``, ``ktp``, ``plan``; ``umk``
  появится позже): тот же отчёт и совпадение отпечатка утверждения.

Отчёт без ``object_sha`` или с отпечатком другой версии текста не считается:
именно на «мелких правках без перепроверки» материал разъезжается с тем, что
проверяли. Код возврата 1 — есть пропуск или несовпадение.
"""

from __future__ import annotations

from pathlib import Path

import pipeline

OK_VERDICTS = ("да", "после исправлений")
# Объекты утверждения: ключ docs/approvals.yml → файл. `umk` добавляется,
# когда УМК появится в approvals.yml.
APPROVAL_OBJECTS = {
    "rp": "syllabus/rp.md",
    "ktp": "syllabus/ktp.md",
    "plan": "plan.yml",
    "umk": "dist/umk/umk.md",
}


def latest_report(key: str) -> Path | None:
    """Последний отчёт в docs/reviews/<id>: review, затем recheck-N."""
    folder = pipeline.report_dir(key)
    if not folder.is_dir():
        return None
    reports = list(folder.glob("review*.md")) + list(folder.glob("recheck*.md"))
    if not reports:
        return None
    # Порядок по номеру перепроверки, а не по mtime: после git clone время
    # файлов одинаковое, и старый «да» не должен перекрывать свежий «нет».
    return sorted(set(reports), key=pipeline.report_order)[-1]


def check_object(
    object_id: str,
    rel: str,
    problems: list[str],
) -> str | None:
    """Проверить один объект; вернуть текущий отпечаток, если он есть."""
    path = pipeline.ROOT / rel
    if not path.exists():
        problems.append(f"{object_id}: нет объекта {rel}")
        return None
    actual = pipeline.file_sha(path)
    report = latest_report(object_id)
    if report is None:
        problems.append(f"{object_id}: нет отчёта в docs/reviews/{object_id}/")
        return actual

    head = pipeline.read_frontmatter(report)
    if not head:
        problems.append(f"{object_id}: {report.name} без машиночитаемого frontmatter")
        return actual
    verdict = str(head.get("verdict", "")).strip().lower()
    if verdict not in OK_VERDICTS:
        shown = verdict or "нет"
        problems.append(
            f"{object_id}: последний отчёт {report.name} с вердиктом «{shown}»"
        )
    declared = str(head.get("object_sha", "")).strip()
    if not declared:
        problems.append(f"{object_id}: в {report.name} нет object_sha")
    elif declared != actual:
        problems.append(
            f"{object_id}: {report.name} устарел "
            f"({declared[:20]}… ≠ {actual[:20]}…) — нужна перепроверка"
        )
    return actual


def plan_lessons() -> list[dict]:
    plan = pipeline.load("plan.yml")
    return [lesson for _section, lesson in pipeline.iter_lessons(plan)]


def main() -> int:
    problems: list[str] = []
    checked = 0
    skipped: list[str] = []

    for lesson in plan_lessons():
        lid = str(lesson.get("id", "")).strip()
        file = str(lesson.get("file", "") or "").strip()
        planned = bool(lesson.get("planned", False))
        if not lid:
            problems.append("plan.yml: у занятия нет id")
            continue
        if planned or not file or not (pipeline.ROOT / file).exists():
            skipped.append(lid)
            continue
        check_object(lid, file, problems)
        checked += 1

    approvals = pipeline.load("docs/approvals.yml").get("approvals") or {}
    for key, entry in approvals.items():
        key = str(key)
        if key not in APPROVAL_OBJECTS:
            problems.append(
                f"{key}: неизвестный объект утверждения "
                f"(известны: {', '.join(sorted(APPROVAL_OBJECTS))})"
            )
            continue
        actual = check_object(key, APPROVAL_OBJECTS[key], problems)
        declared = ""
        if isinstance(entry, dict):
            declared = str(entry.get("object_sha", "")).strip()
        if declared and actual and declared != actual:
            problems.append(
                f"{key}: docs/approvals.yml утверждён для другой версии "
                f"({declared[:20]}… ≠ {actual[:20]}…)"
            )
        checked += 1

    if problems:
        for item in problems:
            print(f"ERROR: {item}")
        print(f"Покрытие проверок: объектов {checked}, проблем {len(problems)}")
        return 1

    tail = f"; заготовок пропущено {len(skipped)}" if skipped else ""
    print(f"Покрытие проверок: объектов {checked}, все со свежим отчётом{tail}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
