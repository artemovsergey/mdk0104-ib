#!/usr/bin/env python3
"""Тесты check_dist.py: сравнение пересборки с опубликованным dist/site."""

from __future__ import annotations

import importlib.util
import sys
import tempfile
import unittest
from pathlib import Path

MODULE = Path(__file__).with_name("check_dist.py")


def write(root: Path, rel: str, text: str) -> None:
    path = root / rel
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(text, encoding="utf-8")


class CompareSiteTest(unittest.TestCase):
    def setUp(self) -> None:
        self.tmp = tempfile.TemporaryDirectory()
        self.addCleanup(self.tmp.cleanup)
        self.root = Path(self.tmp.name)
        self.fresh = self.root / "fresh"
        self.published = self.root / "published"
        self.fresh.mkdir()
        self.published.mkdir()
        spec = importlib.util.spec_from_file_location("check_dist_under_test", MODULE)
        self.module = importlib.util.module_from_spec(spec)
        sys.modules["check_dist_under_test"] = self.module
        spec.loader.exec_module(self.module)

    def pair(self, rel: str, fresh: str, published: str | None = None) -> None:
        write(self.fresh, rel, fresh)
        write(self.published, rel, fresh if published is None else published)

    def test_matching_site_has_no_problems(self) -> None:
        self.pair("index.html", "<html></html>")
        self.pair("chapter-01/lecture-01.html", "<p>лекция</p>")
        tracked = {"index.html", "chapter-01/lecture-01.html"}
        self.assertEqual(
            self.module.compare_site(self.fresh, self.published, tracked), []
        )

    def test_missing_file_is_reported(self) -> None:
        self.pair("index.html", "<html></html>")
        problems = self.module.compare_site(
            self.fresh, self.published, {"index.html", "chapter-01/lost.html"}
        )
        self.assertEqual(problems, ["нет в пересборке: chapter-01/lost.html"])

    def test_changed_file_is_reported(self) -> None:
        self.pair("index.html", "<html>new</html>", "<html>old</html>")
        problems = self.module.compare_site(
            self.fresh, self.published, {"index.html"}
        )
        self.assertEqual(problems, ["изменился: index.html"])

    def test_extra_file_is_reported(self) -> None:
        self.pair("index.html", "<html></html>")
        write(self.fresh, "stale.html", "<p>старое</p>")
        problems = self.module.compare_site(
            self.fresh, self.published, {"index.html"}
        )
        self.assertEqual(problems, ["лишний файл: stale.html"])

    def test_archived_presentation_pdf_is_skipped(self) -> None:
        self.pair("index.html", "<html></html>")
        tracked = {"index.html", "presentations/1-l1/course.pdf"}
        self.assertEqual(
            self.module.compare_site(self.fresh, self.published, tracked), []
        )


if __name__ == "__main__":
    unittest.main(verbosity=2)
