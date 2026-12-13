#!/usr/bin/env python3
"""Ворота секретов: в отслеживаемых файлах нет токенов, ключей и паролей.

Запуск из корня репозитория предмета:
    python3 scripts/check_secrets.py
    python3 scripts/check_secrets.py --root PATH

Без внешних зависимостей: список файлов берётся из ``git ls-files`` (вне
git-репозитория — обход каталога), двоичные файлы пропускаются. Проверяются
GitHub-токены, ключи вида ``sk-``, AWS access key, блоки приватных ключей и
присваивания паролей. Документация может показывать учебные примеры — для неё
есть allowlist заведомо несекретных значений; настоящий токен в документации
всё равно ловится.
"""

from __future__ import annotations

import argparse
import fnmatch
import re
import subprocess
import sys
from pathlib import Path

DEFAULT_ROOT = Path(__file__).resolve().parent.parent
SKIP_DIRS = {".git", "node_modules", "__pycache__", ".venv", "bin", "obj"}

SECRET_PATTERNS = (
    ("GitHub-токен", re.compile(r"\bgh[pousr]_[A-Za-z0-9]{20,}\b")),
    ("GitHub fine-grained токен", re.compile(r"\bgithub_pat_[A-Za-z0-9_]{20,}\b")),
    ("ключ вида sk-", re.compile(r"\bsk-[A-Za-z0-9_-]{20,}\b")),
    ("AWS access key", re.compile(r"\bAKIA[0-9A-Z]{16}\b")),
    ("приватный ключ", re.compile(r"-----BEGIN (?:[A-Z0-9]+ )?PRIVATE KEY-----")),
)
PASSWORD = re.compile(
    r"(?i)\b(?:password|passwd|pwd)\b\s*[:=]\s*"
    r"(?:['\"]([^'\"]{8,})['\"]|([A-Za-z0-9._@#$%^&*+\-/]{8,}))"
)
# Учебные заглушки: это синтаксис, а не секрет.
PLACEHOLDERS = re.compile(
    r"(?i)^(?:<.*>|new\(|null|none|true|false|undefined|password|passwd|secret|"
    r"token|example|changeme|placeholder|\*+|x+|\.{3})$"
)
# Allowlist документации: строка с явной пометкой примера не считается
# утечкой. Проверяется построчно, поэтому настоящий секрет рядом с примером
# в другом файле или строке всё равно будет найден.
DOC_ALLOWLIST = re.compile(
    r"(?i)(?:example|пример|placeholder|changeme|<[^>]+>|"
    r"your[-_ ]?(?:token|key|password)|\.\.\.)"
)


def tracked_files(root: Path) -> list[Path]:
    try:
        out = subprocess.run(
            ["git", "-C", str(root), "ls-files", "-z"],
            capture_output=True,
            check=True,
        ).stdout
    except (OSError, subprocess.CalledProcessError):
        out = None
    if out is not None:
        return [root / name for name in out.decode("utf-8", "replace").split("\0") if name]
    result: list[Path] = []
    for path in sorted(root.rglob("*")):
        if not path.is_file():
            continue
        rel = path.relative_to(root)
        if any(part in SKIP_DIRS for part in rel.parts):
            continue
        result.append(path)
    return result


def read_text(path: Path) -> str | None:
    """Текст файла или None для двоичных и нечитаемых файлов."""
    try:
        data = path.read_bytes()
    except OSError:
        return None
    if b"\0" in data[:8192]:
        return None
    try:
        return data.decode("utf-8")
    except UnicodeDecodeError:
        return None


def allowed(rel: str, line: str) -> bool:
    if not DOC_ALLOWLIST.search(line):
        return False
    return fnmatch.fnmatch(rel, "*.md") or fnmatch.fnmatch(rel, "docs/*")


def password_found(line: str) -> bool:
    for match in PASSWORD.finditer(line):
        value = match.group(1) or match.group(2) or ""
        if PLACEHOLDERS.match(value):
            continue
        tail = line[match.end():]
        # `password = os.environ[...]`, `pwd = getPassword()` — выражение, а не
        # записанный секрет.
        if tail[:1] in {"(", "["}:
            continue
        return True
    return False


def scan(rel: str, text: str) -> list[tuple[int, str]]:
    findings: list[tuple[int, str]] = []
    seen: set[tuple[int, str]] = set()
    for number, line in enumerate(text.splitlines(), 1):
        if allowed(rel, line):
            continue
        for name, pattern in SECRET_PATTERNS:
            if pattern.search(line) and (number, name) not in seen:
                seen.add((number, name))
                findings.append((number, name))
        if password_found(line) and (number, "пароль") not in seen:
            seen.add((number, "пароль"))
            findings.append((number, "пароль"))
    return findings


def main() -> int:
    ap = argparse.ArgumentParser(description=__doc__)
    ap.add_argument("--root", default=str(DEFAULT_ROOT), help="корень репозитория")
    args = ap.parse_args()
    root = Path(args.root).resolve()

    files = tracked_files(root)
    problems = 0
    scanned = 0
    for path in files:
        text = read_text(path)
        if text is None:
            continue
        scanned += 1
        rel = path.relative_to(root).as_posix()
        for number, name in scan(rel, text):
            print(f"ERROR: {rel}:{number}: похоже на {name}")
            problems += 1

    if problems:
        print(f"Секреты: проверено {scanned} файлов, подозрений {problems}")
        return 1
    print(f"Секреты: проверено {scanned} файлов, подозрений нет")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
