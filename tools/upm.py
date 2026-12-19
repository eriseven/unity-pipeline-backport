"""Validate and package the tracked Unity 2022 port. Python 3.10+, Git, no npm registry."""
import argparse
import gzip
import hashlib
import io
import json
from pathlib import Path, PurePosixPath
import re
import subprocess
import tarfile

ROOT = Path(__file__).resolve().parents[1]
NAME = "com.unity.pipeline"
PACKAGE = ROOT / "Packages" / NAME
DIST = ROOT / "dist"
# Sync this file and hash together from the verified upstream tarball.
BUNDLED_SKILL = ".claude/skills/unity-pipeline/SKILL.md"
BUNDLED_SKILL_SHA256 = "e2a3609f08a1604c14a644f7385f75234d5d53b5c7bf033620aee5f6b4cdc902"
VERSION = r"(?:0|[1-9]\d*)\.(?:0|[1-9]\d*)\.(?:0|[1-9]\d*)(?:-[0-9A-Za-z-]+(?:\.[0-9A-Za-z-]+)*)?"


def require(condition, message):
    if not condition:
        raise ValueError(message)


def git(*args):
    return subprocess.check_output(["git", *args], cwd=PACKAGE).decode("utf-8").strip()


def package_files():
    # Avoid accidentally shipping Unity caches or local experiments. Untracked package
    # files require a deliberate git add. For previews, include edits to tracked files.
    extra = git("ls-files", "--others", "--exclude-standard", "-z", "--", ".")
    require(not extra, f"Untracked package files. Review before packing: {extra!r}")
    files = {}
    for name in sorted(git("ls-files", "-z", "--", ".").split("\0")):
        if not name:
            continue
        path = PACKAGE / name
        require(path.is_file() and not path.is_symlink() and path.resolve().is_relative_to(PACKAGE),
                f"Missing or linked file: {name}")
        data = path.read_bytes()
        if path.suffix in {".cs", ".asmdef", ".json", ".md", ".meta", ".txt", ".yml"} or path.name in {"CHECKSUMS", "CODEOWNERS"}:
            data = data.replace(b"\r\n", b"\n")
        files[name] = data
    return files


def validate(files, tag=None):
    required = ["package.json", "README.md", "CHANGELOG.md", "LICENSE.md", BUNDLED_SKILL,
                "Third Party Notices.md", "Documentation~/index.md", "Documentation~/notices/roslyn.txt",
                "Documentation~/notices/dotnet-core.txt", "Documentation~/notices/dotnet-runtime.txt",
                "Runtime/Unity.Pipeline.asmdef", "Editor/Unity.Pipeline.Editor.asmdef",
                "CodeGen/Unity.Pipeline.CodeGen.asmdef", "Tests/Editor/Unity.Pipeline.Tests.Editor.asmdef",
                "Tests/Runtime/Unity.Pipeline.Tests.Runtime.asmdef", "Runtime/Analyzers/IlInterpreterAnalyzer.dll"]
    for name in required:
        require(name in files and files[name], f"Missing required file: {name}")
    require(hashlib.sha256(files[BUNDLED_SKILL]).hexdigest() == BUNDLED_SKILL_SHA256,
            f"Upstream skill checksum mismatch: {BUNDLED_SKILL}")
    manifest = json.loads(files["package.json"])
    version = manifest["version"]
    require(manifest["name"] == NAME and manifest["unity"] == "2022.3", "Unexpected package ID or Editor baseline")
    require(manifest["repository"]["directory"] == PACKAGE.relative_to(ROOT).as_posix(), "Wrong UPM path")
    require(re.fullmatch(VERSION, version), f"Invalid package version: {version}")
    if tag is not None:
        require(tag == "v" + version, f"Expected tag v{version}, got {tag}")
        require(not git("status", "--porcelain", "--", "."), "Tagged build requires a clean package")
        require(git("rev-parse", f"refs/tags/{tag}^{{commit}}") == git("rev-parse", "HEAD"), "Wrong tag checkout")
    for name, dependency in manifest["dependencies"].items():
        require(re.fullmatch(VERSION, dependency), f"Expected an exact dependency version: {name}")
    require(re.search(r"^## \[" + re.escape(version) + r"\] - Unity 2022\.3 backport\b",
                      files["CHANGELOG.md"].decode(), re.M), "Missing backport changelog section")

    assets, metas, guids, assemblies = set(), set(), set(), set()
    for name, data in files.items():
        # Unity ignores dot directories. Only the upstream CLI payload bypasses asset metadata.
        if name == BUNDLED_SKILL:
            continue
        parts = PurePosixPath(name).parts
        require(not any(part.startswith(".") or part.lower() in {"skills", "skill.md"} for part in parts),
                f"Unexpected hidden file or skill: {name}")
        if name.startswith(("Documentation~/", "Samples~/")):
            continue
        if name.endswith(".meta"):
            match = re.search(rb"^guid: ([a-f0-9]{32})$", data, re.M)
            require(match and match[1] not in guids, f"Missing or duplicate GUID: {name}")
            guids.add(match[1])
            metas.add(name[:-5])
            continue
        assets.add(name)
        assets.update(str(d) for d in PurePosixPath(name).parents if str(d) != ".")
        if name.endswith(".asmdef"):
            assembly = json.loads(data)["name"]
            require(assembly not in assemblies, f"Duplicate assembly: {assembly}")
            assemblies.add(assembly)
    require(assets == metas, f"Missing or orphaned .meta: {sorted(assets ^ metas)}")

    base = "Runtime/Plugins/CodeAnalysis/"
    expected = {}
    notices = files["Third Party Notices.md"].decode().splitlines()
    for line in files[base + "CHECKSUMS"].decode().splitlines():
        content, _, provenance = line.partition("#")
        fields = content.split()
        if fields:
            digest, filename = fields
            package, release, target = provenance.split()
            require(re.fullmatch(VERSION, release) and
                    any(f"[{package} {release}]" in row and f"lib/{target}/{filename}`" in row
                        for row in notices), f"Missing or incorrect third-party notice: {filename}")
            expected[base + filename] = digest
    actual = {name: hashlib.sha256(data).hexdigest() for name, data in files.items()
              if name.startswith(base) and name.endswith(".dll")}
    require(actual and actual == expected, "Roslyn bundle does not match CHECKSUMS")
    print(f"{NAME}@{version}: {len(files)} files, {len(guids)} GUIDs, {len(assemblies)} assemblies, {len(actual)} Roslyn DLLs")
    return version


def pack(files, version):
    # UPM expects one package/ root. Fix timestamps, ownership and file mode for reproducible output.
    DIST.mkdir(exist_ok=True)
    path = DIST / f"{NAME}-{version}.tgz"
    with path.open("wb") as out, gzip.GzipFile(filename="", fileobj=out, mode="wb", mtime=0, compresslevel=9) as gz:
        with tarfile.open(fileobj=gz, mode="w|", format=tarfile.PAX_FORMAT) as archive:
            for name, data in sorted(files.items()):
                entry = tarfile.TarInfo("package/" + name)
                entry.size = len(data)
                entry.mode = 0o644
                archive.addfile(entry, io.BytesIO(data))
    with tarfile.open(path, "r:gz") as archive:
        entries = archive.getmembers()
        require([e.name for e in entries] == ["package/" + n for n in sorted(files)], "Archive layout mismatch")
        for entry in entries:
            require(archive.extractfile(entry).read() == files[entry.name.removeprefix("package/")],
                    f"Corrupt file: {entry.name}")
    digest = hashlib.sha256(path.read_bytes()).hexdigest()
    path.with_suffix(".tgz.sha256").write_bytes(f"{digest}  {path.name}\n".encode())
    print(f"{path.relative_to(ROOT)}  SHA256 {digest}")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("command", choices=["check", "pack"])
    parser.add_argument("--tag", help="Also verify the publication tag against HEAD and package.json")
    args = parser.parse_args()
    try:
        contents = package_files()
        release = validate(contents, args.tag)
        if args.command == "pack":
            pack(contents, release)
    except (ValueError, OSError, KeyError, subprocess.CalledProcessError) as error:
        parser.error(str(error))
