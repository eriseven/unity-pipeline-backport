# UPM installation and Editor checks for 1.1.0

Tests ran on Windows on 2026-12-18 with Unity CLI 1.4.0 and `com.unity.pipeline@1.1.0`. The Unity 2022 tests cover the main target. Unity 6 results describe two clean URP projects.

## Validation artifact

The test build used the port based on `0e7b7e1` with the UPM layout changes. Two local builds produced the same archive. It contained 1,162 files, 596 distinct GUIDs and nine assembly definitions. The eight Roslyn DLLs matched [CHECKSUMS](../../Packages/com.unity.pipeline/Runtime/Plugins/CodeAnalysis/CHECKSUMS).

Test archive SHA-256 · `c0ca0c94acb96ce2a43e9dae548e54d0dee6936161b924f13f5d28d3d0a1d864`

This hash identifies the tested snapshot before subsequent documentation and repository URL edits. For a new download, verify the checksum published with that exact file.

## Unity 2022.3.62f3

| Project | Check | Result |
| --- | --- | --- |
| Development project | `package list --offline true` | Embedded, 1.1.0 |
| Development project | EditMode, `Unity2022Pipeline` filter | 41 passed, 0 failed |
| Development project | PlayMode, `Unity.Pipeline` filter | 15 passed, 0 failed |
| Blank 3D project | Package Manager installed the tarball | LocalTarball, AI Navigation 1.1.7, Test Framework 1.4.6 |
| Same 3D project | Switched to a Git subfolder via `package add` | Git, 1.1.0 |
| Both install sources | Editor status, C# evaluation, native Console | Ready, 42, zero errors |

The Git fixture used the package contents in a temporary local repository with `?path=/Packages/com.unity.pipeline#v1.1.0`. The test tag existed only in that fixture. The Console recovery test deliberately logged an error in the development project. The native error count was zero after PlayMode.

The earlier [1.1.0 synchronization run](validation-1.1.0.json) used CLI 1.3.0 and a broader EditMode selection. Its results are separate from the focused checks above.

## Unity 6

Each project installed the local tarball through UPM with the Editor in batch mode. Both reported `LocalTarball` and version 1.1.0.

| Editor | Test Framework | AI Navigation | Groups / commands | Native Console errors |
| --- | --- | --- | --- | --- |
| 6000.6.9f1 | 1.8.0 | 2.0.16 | 41 / 259 | 0 |
| 6000.7.0f1 | 1.9.0 | 2.0.17 | 46 / 283 | 0 |

Both Editors reported `ready` and returned an empty hierarchy for the blank scene. An asynchronous `script eval` returned 42 and confirmed that `ScenePreviewEngine` and unprefixed `Microsoft.CodeAnalysis.CSharp` 3.11.0.0 were loaded. Unity 6.7 reported two static-field warnings in the temporary installation script. The new capture commands were listed on 6.7.

Command counts include everything registered in each project. They vary by version and dependencies. These checks did not render a Scene Preview, test every command against the official package, run the full Unity 6 test suite, build a Player, exercise IL2CPP, or verify a GitHub release.

## 验证摘要

Unity 2022.3.62f3 通过本地压缩包和临时 Git 子目录安装验证，定向 EditMode 通过 41 项，PlayMode 通过 15 项。两个 Unity 6 版本仅做编辑器基础验证，不能据此推断全部功能与官方一致。上面的 SHA-256 对应当时的样本，下载或重新打包后请核对随包校验文件。
