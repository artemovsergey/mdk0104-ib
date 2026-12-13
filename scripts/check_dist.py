#!/usr/bin/env python3
"""Сверяет отслеживаемый dist/site с пересборкой из исходников.

Запуск из корня репозитория предмета:
    python3 scripts/check_dist.py

Скрипт не доверяет рабочей копии: он собирает временную копию только из
отслеживаемых файлов (и новых, не попавших под `.gitignore`), поэтому
игнорируемые артефакты `bin/`, `obj/`, `presentations/built/*/course.pdf`
на результат не влияют. Затем запускает `build_site.py --no-pdf`,
`build_readme.py` и, если есть python-docx, `build_ktp_docx.py --check`,
и сравнивает получившийся `dist/site` с тем, что лежит в git.

Код возврата: 0 — совпадает, 1 — расхождение или ошибка сборки.
"""

from __future__ import annotations

import argparse
import fnmatch
import importlib.util
import shutil
import subprocess
import sys
import tempfile
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent

# Опубликованная PDF-презентация остаётся в dist/site, но не пересобирается
# из Markdown: источник презентации — Markdown, а старый PDF уже напечатан.
ARCHIVED_SITE = ("presentations/*/course.pdf",)


def git(root: Path, *args: str) -> subprocess.CompletedProcess[str]:
    return subprocess.run(
        ["git", "-C", str(root), *args],
        capture_output=True, text=True,
    )


def source_files(root: Path) -> list[str]:
    """Файлы, которые увидит CI: отслеживаемые плюс новые, кроме игнорируемых."""
    result = git(root, "ls-files", "-z", "--cached", "--others", "--exclude-standard")
    if result.returncode != 0:
        raise SystemExit(f"ERROR: {root} не git-репозиторий: {result.stderr.strip()}")
    files = [rel for rel in result.stdout.split("\0") if rel]
    return [rel for rel in files if (root / rel).exists()]


def copy_sources(root: Path, target: Path) -> int:
    copied = 0
    for rel in source_files(root):
        src = root / rel
        dst = target / rel
        dst.parent.mkdir(parents=True, exist_ok=True)
        shutil.copy2(src, dst)
        copied += 1
    return copied


def run(cmd: list[str], cwd: Path) -> str:
    result = subprocess.run(cmd, cwd=cwd, capture_output=True, text=True)
    output = (result.stdout + result.stderr).strip()
    if result.returncode != 0:
        raise RuntimeError(
            f"команда {' '.join(cmd)} вернула код {result.returncode}\n{output}"
        )
    return output


def tracked_site(root: Path) -> set[str]:
    """Отслеживаемые файлы dist/site путями относительно самого dist/site."""
    result = git(root, "ls-files", "-z", "--", "dist/site")
    prefix = "dist/site/"
    return {
        rel[len(prefix):]
        for rel in result.stdout.split("\0")
        if rel.startswith(prefix)
    }


def compare_site(fresh: Path, published: Path, tracked: set[str],
                 archived: tuple[str, ...] = ARCHIVED_SITE) -> list[str]:
    """Расхождения пересборки с опубликованным dist/site."""
    problems: list[str] = []
    fresh_files = {
        path.relative_to(fresh).as_posix()
        for path in fresh.rglob("*") if path.is_file()
    } if fresh.is_dir() else set()
    for rel in sorted(tracked):
        if any(fnmatch.fnmatch(rel, pattern) for pattern in archived):
            continue
        if rel not in fresh_files:
            problems.append(f"нет в пересборке: {rel}")
        elif (fresh / rel).read_bytes() != (published / rel).read_bytes():
            problems.append(f"изменился: {rel}")
    for rel in sorted(fresh_files - tracked):
        problems.append(f"лишний файл: {rel}")
    return problems


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--root", default="", help="корень проверяемого репозитория")
    args = parser.parse_args()
    root = Path(args.root).resolve() if args.root else ROOT

    with tempfile.TemporaryDirectory(prefix="check-dist-") as tmp:
        work = Path(tmp)
        copied = copy_sources(root, work)
        print(f"Временная копия: файлов {copied}")
        try:
            run([sys.executable, "scripts/build_site.py", "--no-pdf"], work)
            run([sys.executable, "scripts/build_readme.py"], work)
            if (work / "templates" / "ktp.docx").exists() \
                    and importlib.util.find_spec("docx"):
                run([sys.executable, "scripts/build_ktp_docx.py", "--check"], work)
            else:
                print("КТП: build_ktp_docx.py пропущен (нет python-docx или бланка)")
        except RuntimeError as exc:
            print(f"ERROR: пересборка не прошла\n{exc}", file=sys.stderr)
            return 1
        problems = compare_site(work / "dist" / "site",
                                root / "dist" / "site",
                                tracked_site(root))

    if problems:
        for line in problems:
            print(f"ERROR: {line}")
        print(f"dist/site: расхождений {len(problems)} — пересоберите "
              f"python3 scripts/build_site.py --no-pdf и закоммитьте dist")
        return 1
    print("dist/site: совпадает с пересборкой")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
