#!/usr/bin/env python3
"""Тесты README: модели берутся из реестра, а не из хардкода.

Публичный README не должен утверждать, что все агенты работают на одной
модели: роли могут использовать разные модели, и источник правды — models.yml.
"""

from __future__ import annotations

import importlib.util
import sys
import tempfile
import unittest
from pathlib import Path

import yaml

MODULE = Path(__file__).with_name("build_readme.py")

COURSE = {
    "course": {"code": "МДК 01.03", "title": "Разработка мобильных приложений"},
}
PLAN = {
    "sections": [{
        "number": 1,
        "title": "Основы",
        "lessons": [{
            "id": "1-l1",
            "kind": "lecture",
            "title": "Введение",
            "file": "course/chapter-01/lecture-01.md",
            "planned": True,
        }],
    }],
}
MODELS = {
    "schema": 1,
    "agents": {
        "course-architect-agent": {
            "role": "архитектор начального контура",
            "primary": "opencode-go/deepseek-v4-pro",
            "fallback": "opencode-go/kimi-k3.1-pro",
        },
        "content-agent": {
            "role": "контент",
            "primary": "opencode-go/deepseek-v4.1-flash",
            "fallback": "opencode-go/glm-5.3-flash",
        },
        "methodist-agent": {
            "role": "методист и слепой студент",
            "primary": "opencode-go/kimi-k3.1-pro",
            "fallback": "opencode-go/deepseek-v4-pro",
        },
    },
}


class ReadmeModelsTest(unittest.TestCase):
    def setUp(self) -> None:
        self.tmp = tempfile.TemporaryDirectory()
        self.addCleanup(self.tmp.cleanup)
        self.root = Path(self.tmp.name)
        spec = importlib.util.spec_from_file_location("build_readme_under_test", MODULE)
        self.module = importlib.util.module_from_spec(spec)
        sys.modules["build_readme_under_test"] = self.module
        spec.loader.exec_module(self.module)
        self.module.ROOT = self.root

    def render(self) -> str:
        meta = self.module.course_meta(COURSE)
        return self.module.readme_text(PLAN, meta)

    def test_readme_has_no_agent_models(self) -> None:
        text = self.render()
        self.assertNotIn("Модели агентов", text)
        self.assertNotIn("models.yml", text)

    def test_existing_local_link_passes(self) -> None:
        target = self.root / "course" / "chapter-01" / "lecture-01.md"
        target.parent.mkdir(parents=True)
        target.write_text("текст", encoding="utf-8")
        missing, total = self.module.check_links(
            "[лекция](course/chapter-01/lecture-01.md)"
        )
        self.assertEqual(missing, [])
        self.assertEqual(total, 1)

    def test_missing_local_link_is_reported(self) -> None:
        missing, total = self.module.check_links(
            "[лекция](course/chapter-01/lecture-01.md)"
        )
        self.assertEqual(missing, ["course/chapter-01/lecture-01.md"])
        self.assertEqual(total, 1)

    def test_external_links_and_anchors_are_ignored(self) -> None:
        missing, total = self.module.check_links(
            "[сайт](https://example.org) [почта](mailto:a@b.ru) [раздел](#раздел)"
        )
        self.assertEqual(missing, [])
        self.assertEqual(total, 0)


if __name__ == "__main__":
    unittest.main(verbosity=2)
