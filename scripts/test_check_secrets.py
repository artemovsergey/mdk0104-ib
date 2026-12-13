#!/usr/bin/env python3
"""Тесты ворот секретов: токены, ключи и пароли ловятся, примеры не мешают.

Значения собираются во время выполнения, чтобы сам тест не был найден
стражем секретов при проверке репозитория.
"""

from __future__ import annotations

import subprocess
import sys
import tempfile
import unittest
from pathlib import Path

SCRIPT = Path(__file__).with_name("check_secrets.py")

GITHUB_TOKEN = "ghp_" + "a" * 36
AWS_KEY = "AKIA" + "A" * 16
SK_KEY = "sk-" + "b" * 32
PRIVATE_KEY = "-----BEGIN " + "RSA PRIVATE KEY-----"
PASSWORD_LINE = "password = " + "hunter2hunter2"


class Repo:
    def __init__(self) -> None:
        self.tmp = tempfile.TemporaryDirectory()
        self.root = Path(self.tmp.name)

    def write(self, rel: str, text: str) -> None:
        path = self.root / rel
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_text(text, encoding="utf-8")

    def write_bytes(self, rel: str, data: bytes) -> None:
        path = self.root / rel
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_bytes(data)

    def run(self) -> subprocess.CompletedProcess[str]:
        return subprocess.run(
            [sys.executable, str(SCRIPT), "--root", str(self.root)],
            text=True,
            capture_output=True,
        )

    def cleanup(self) -> None:
        self.tmp.cleanup()


class SecretsTest(unittest.TestCase):
    def setUp(self) -> None:
        self.repo = Repo()
        self.addCleanup(self.repo.cleanup)

    def test_clean_file_passes(self) -> None:
        self.repo.write("scripts/app.py", "print('hello')\n")
        result = self.repo.run()
        self.assertEqual(result.returncode, 0, result.stdout)

    def test_github_token_is_found(self) -> None:
        self.repo.write("config.env", f"TOKEN={GITHUB_TOKEN}\n")
        result = self.repo.run()
        self.assertEqual(result.returncode, 1)
        self.assertIn("GitHub-токен", result.stdout)
        self.assertNotIn(GITHUB_TOKEN, result.stdout)

    def test_aws_key_is_found(self) -> None:
        self.repo.write("config.env", f"AWS_ACCESS_KEY_ID={AWS_KEY}\n")
        result = self.repo.run()
        self.assertEqual(result.returncode, 1)
        self.assertIn("AWS access key", result.stdout)

    def test_sk_key_is_found(self) -> None:
        self.repo.write("config.env", f"API_KEY={SK_KEY}\n")
        result = self.repo.run()
        self.assertEqual(result.returncode, 1)
        self.assertIn("sk-", result.stdout)

    def test_private_key_is_found(self) -> None:
        self.repo.write("id_rsa", f"{PRIVATE_KEY}\nMIIE...\n")
        result = self.repo.run()
        self.assertEqual(result.returncode, 1)
        self.assertIn("приватный ключ", result.stdout)

    def test_password_assignment_is_found(self) -> None:
        self.repo.write("settings.ini", PASSWORD_LINE + "\n")
        result = self.repo.run()
        self.assertEqual(result.returncode, 1)
        self.assertIn("пароль", result.stdout)

    def test_placeholder_password_passes(self) -> None:
        self.repo.write("docs/example.md", "password: <пароль>\n")
        result = self.repo.run()
        self.assertEqual(result.returncode, 0, result.stdout)

    def test_documented_example_is_allowlisted(self) -> None:
        self.repo.write(
            "docs/setup.md",
            "Пример конфигурации: password:" + " example12345\n",
        )
        result = self.repo.run()
        self.assertEqual(result.returncode, 0, result.stdout)

    def test_real_secret_in_docs_is_still_found(self) -> None:
        self.repo.write(
            "docs/setup.md",
            "password: " + "hunter2hunter2" + "\n",
        )
        result = self.repo.run()
        self.assertEqual(result.returncode, 1)
        self.assertIn("пароль", result.stdout)

    def test_binary_file_is_skipped(self) -> None:
        self.repo.write_bytes("app.dll", b"\0\1" + GITHUB_TOKEN.encode())
        result = self.repo.run()
        self.assertEqual(result.returncode, 0, result.stdout)

    def test_environment_reference_is_not_a_secret(self) -> None:
        self.repo.write(
            "scripts/app.py",
            "password = os.environ['APP_PASSWORD']\n"
            "pwd = get_password()\n",
        )
        result = self.repo.run()
        self.assertEqual(result.returncode, 0, result.stdout)


if __name__ == "__main__":
    unittest.main(verbosity=2)
