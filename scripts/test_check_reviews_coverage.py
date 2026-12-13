#!/usr/bin/env python3
"""Тесты ворот покрытия проверок.

Главное свойство: отчёт считается, только если он лежит по id объекта, имеет
вердикт «да»/«после исправлений» и привязан к текущей версии текста. Старый
«да» после правки материала не проходит.
"""

from __future__ import annotations

import hashlib
import subprocess
import sys
import tempfile
import unittest
from pathlib import Path

SCRIPT = Path(__file__).with_name("check_reviews_coverage.py")

PLAN = """\
schema: 1
hours:
  total: 2
sections:
  - number: 1
    hours: 2
    lessons:
      - id: 1-l1
        number: 1
        kind: lecture
        hours: 2
        title: Лекция
        file: course/chapter-01/lecture-01.md
"""
LESSON = "# Лекция\n\nТекст лекции.\n"


def sha(text: str) -> str:
    data = text.replace("\r\n", "\n").encode("utf-8")
    return "sha256:" + hashlib.sha256(data).hexdigest()


def report(verdict: str, object_path: str, object_sha: str) -> str:
    return (
        "---\n"
        f"object: {object_path}\n"
        f"verdict: {verdict}\n"
        f"object_sha: {object_sha}\n"
        "reviewed_at: 2026-12-01\n"
        "reviewer: methodist-agent\n"
        "---\n"
    )


class Repo:
    """Минимальный репозиторий курса во временном каталоге."""

    def __init__(self) -> None:
        self.tmp = tempfile.TemporaryDirectory()
        self.root = Path(self.tmp.name)
        self.write("plan.yml", PLAN)
        self.write("course/chapter-01/lecture-01.md", LESSON)
        self.write(
            "docs/reviews/1-l1/review.md",
            report("да", "course/chapter-01/lecture-01.md", sha(LESSON)),
        )

    def write(self, rel: str, text: str) -> None:
        path = self.root / rel
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_text(text, encoding="utf-8")

    def remove(self, rel: str) -> None:
        (self.root / rel).unlink()

    def run(self) -> subprocess.CompletedProcess[str]:
        return subprocess.run(
            [sys.executable, str(SCRIPT)],
            cwd=self.root,
            text=True,
            capture_output=True,
        )

    def cleanup(self) -> None:
        self.tmp.cleanup()


class ReviewsCoverageTest(unittest.TestCase):
    def setUp(self) -> None:
        self.repo = Repo()
        self.addCleanup(self.repo.cleanup)

    def test_matching_report_passes(self) -> None:
        result = self.repo.run()
        self.assertEqual(result.returncode, 0, result.stdout)

    def test_missing_report_fails(self) -> None:
        self.repo.remove("docs/reviews/1-l1/review.md")
        result = self.repo.run()
        self.assertEqual(result.returncode, 1)
        self.assertIn("1-l1: нет отчёта", result.stdout)

    def test_negative_verdict_fails(self) -> None:
        self.repo.write(
            "docs/reviews/1-l1/review.md",
            report("нет", "course/chapter-01/lecture-01.md", sha(LESSON)),
        )
        result = self.repo.run()
        self.assertEqual(result.returncode, 1)
        self.assertIn("вердиктом «нет»", result.stdout)

    def test_stale_report_fails(self) -> None:
        self.repo.write("course/chapter-01/lecture-01.md", LESSON + "\nПравка.\n")
        result = self.repo.run()
        self.assertEqual(result.returncode, 1)
        self.assertIn("устарел", result.stdout)

    def test_latest_recheck_wins(self) -> None:
        self.repo.write(
            "docs/reviews/1-l1/review.md",
            report("после исправлений", "course/chapter-01/lecture-01.md", sha(LESSON)),
        )
        self.repo.write(
            "docs/reviews/1-l1/recheck-1.md",
            report("да", "course/chapter-01/lecture-01.md", sha(LESSON)),
        )
        result = self.repo.run()
        self.assertEqual(result.returncode, 0, result.stdout)

    def test_planned_lesson_is_skipped(self) -> None:
        self.repo.write(
            "plan.yml",
            PLAN.replace(
                "        file: course/chapter-01/lecture-01.md\n",
                "        file: course/chapter-01/lecture-01.md\n"
                "        planned: true\n",
            ),
        )
        self.repo.remove("docs/reviews/1-l1/review.md")
        result = self.repo.run()
        self.assertEqual(result.returncode, 0, result.stdout)

    def test_empty_plan_without_approvals_passes(self) -> None:
        self.repo.write("plan.yml", "schema: 1\n")
        result = self.repo.run()
        self.assertEqual(result.returncode, 0, result.stdout)

    def test_approval_object_is_checked(self) -> None:
        self.repo.write(
            "docs/reviews/plan/review.md",
            report("да", "plan.yml", sha(PLAN)),
        )
        self.repo.write(
            "docs/approvals.yml",
            "schema: 1\napprovals:\n  plan:\n"
            "    approved_by: Тестовый преподаватель\n"
            "    approved_at: 2026-12-01\n"
            f"    object_sha: {sha(PLAN)}\n",
        )
        result = self.repo.run()
        self.assertEqual(result.returncode, 0, result.stdout)

    def test_approval_sha_mismatch_fails(self) -> None:
        self.repo.write(
            "docs/reviews/plan/review.md",
            report("да", "plan.yml", sha(PLAN)),
        )
        self.repo.write(
            "docs/approvals.yml",
            "schema: 1\napprovals:\n  plan:\n"
            "    approved_by: Тестовый преподаватель\n"
            "    approved_at: 2026-12-01\n"
            f"    object_sha: {sha(PLAN + 'старое')}\n",
        )
        result = self.repo.run()
        self.assertEqual(result.returncode, 1)
        self.assertIn("утверждён для другой версии", result.stdout)

    def test_unknown_approval_object_fails(self) -> None:
        self.repo.write(
            "docs/approvals.yml",
            "schema: 1\napprovals:\n  unknown:\n    object_sha: sha256:abc\n",
        )
        result = self.repo.run()
        self.assertEqual(result.returncode, 1)
        self.assertIn("неизвестный объект утверждения", result.stdout)


if __name__ == "__main__":
    unittest.main(verbosity=2)
