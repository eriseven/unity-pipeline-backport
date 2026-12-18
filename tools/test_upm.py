"""Regression checks use only in-memory copies of the package contents."""
import unittest

import upm


class PackageChecks(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.files = upm.package_files()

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
