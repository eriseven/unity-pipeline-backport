"""Regression checks use only in-memory copies of the package contents."""
import json
import unittest

import upm


class PackageChecks(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.files = upm.package_files()

    def test_bundled_skill_is_required(self):
        files = self.files.copy()
        del files[upm.BUNDLED_SKILL]
        with self.assertRaisesRegex(ValueError, "Missing required file: .*SKILL.md"):
            upm.validate(files)

    def test_bundled_skill_matches_upstream(self):
        files = self.files.copy()
        files[upm.BUNDLED_SKILL] += b"local edit"
        with self.assertRaisesRegex(ValueError, "Upstream skill checksum mismatch"):
            upm.validate(files)

    def test_no_other_hidden_files_or_skills(self):
        for path in (".claude/skills/unity-pipeline/extra.md", ".claude/skills/other/SKILL.md",
                     ".agents/skills/unity-pipeline/SKILL.md", ".signature",
                     "Documentation~/Skills/extra.md", "Samples~/SKILL.md"):
            with self.subTest(path=path):
                with self.assertRaisesRegex(ValueError, "Unexpected hidden file or skill"):
                    upm.validate({**self.files, path: b"unexpected"})

    def test_missing_assembly(self):
        files = self.files.copy()
        del files["Runtime/Unity.Pipeline.asmdef"]
        with self.assertRaisesRegex(ValueError, "Missing required file"):
            upm.validate(files)

    def test_missing_meta(self):
        files = self.files.copy()
        del files["Runtime.meta"]
        with self.assertRaisesRegex(ValueError, "Missing or orphaned"):
            upm.validate(files)

    def test_duplicate_guid(self):
        files = self.files.copy()
        files["Runtime.meta"] = files["Editor.meta"]
        with self.assertRaisesRegex(ValueError, "duplicate GUID"):
            upm.validate(files)

    def test_changed_compiler(self):
        files = self.files.copy()
        files["Runtime/Plugins/CodeAnalysis/Microsoft.CodeAnalysis.dll"] = b"unexpected"
        with self.assertRaisesRegex(ValueError, "Roslyn bundle"):
            upm.validate(files)

    def test_wrong_release_tag(self):
        with self.assertRaisesRegex(ValueError, "Expected tag"):
            upm.validate(self.files, "v-wrong")

    def test_upstream_history_alone_is_not_a_backport_changelog(self):
        files = self.files.copy()
        version = json.loads(files["package.json"])["version"]
        files["CHANGELOG.md"] = f"## [{version}] - 2026-12-18\n".encode()
        with self.assertRaisesRegex(ValueError, "backport changelog"):
            upm.validate(files)

    def test_dependency_versions_match_third_party_notices(self):
        files = self.files.copy()
        name = "Third Party Notices.md"
        files[name] = files[name].replace(b"System.Memory 4.5.4", b"System.Memory 4.5.5")
        with self.assertRaisesRegex(ValueError, "third-party notice: System.Memory.dll"):
            upm.validate(files)

    def test_dependency_notice_files_are_required(self):
        files = self.files.copy()
        del files["Documentation~/notices/roslyn.txt"]
        with self.assertRaisesRegex(ValueError, "Missing required file: .*roslyn.txt"):
            upm.validate(files)
