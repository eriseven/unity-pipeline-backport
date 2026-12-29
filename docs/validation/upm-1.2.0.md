# Unity Pipeline Backport 1.2.0 validation

[Upstream archive](../upstream/1.2.0/README.md) · [Compatibility notes](../../Packages/com.unity.pipeline/Documentation~/unity-2022-compatibility.md) · [Release process](../releasing.md)

Tested on 2026-12-29 under Windows with Unity 2022.3.62f3 in batch mode and Unity CLI 1.4.0. The local working tree was based on `58396c4`. This report covers the backport candidate before tagging.

| Check | Result |
| --- | --- |
| Embedded package, Test Framework 1.4.6 | Compiled and served Editor commands |
| EditMode, `Unity.Pipeline` | 1,136 selected, 1,130 passed, 6 skipped, 0 failed |
| Unity 2022 regression tests within that selection | All 42 matching `Unity2022Pipeline` passed |
| PlayMode, `Unity.Pipeline` | 15 of 15 passed twice in succession |
| Packaging tests | 11 passed |
| Package inventory | 1,180 files, 597 unique GUIDs, 9 assemblies, 8 Roslyn and support DLLs |
| Separate 3D project, local tarball and local Git subfolder | Both reported 1.2.0, returned 42 from script evaluation and loaded the bundled skill file without Test Framework |

Four EditMode tests need an interactive Game View, Scene View or Editor. The other two skips were the deferred full authoring loop and the Origin-header test marked “6.0 Issues”. The Console backfill test intentionally writes an error. The Editor reported zero current Console errors after testing.

## Reproduce

In an isolated checkout, open the root project with Unity 2022.3.62f3 and wait for compilation. Run the commands from the project root. Repeat the PlayMode command once to check that the runner resets between runs.

```sh
python -B -m unittest discover -s tools
python -B tools/upm.py check
unity command test run --mode editor --filter Unity.Pipeline --async-tests true --wait --timeout 300
unity command test run --mode playmode --filter Unity.Pipeline --async-tests true --wait --timeout 300
```

## Installation checks

The tested `com.unity.pipeline-1.2.0.tgz` had SHA-256 `8bba3be6af7087abc4c6fe874635a2d6d402fe2dbec64a215db3c690172f42ff`. Check the checksum supplied with each release. The local Git fixture used the same files under `Packages/com.unity.pipeline` and the repository's Git attributes. No public tag was used.

Both installs were checked after script reload by querying the registered package source and version, reading the Console state, and evaluating C# in the Editor. Reloads sometimes interrupted the original CLI connection. Reconnecting confirmed the requested package was active. Without Test Framework, `test run` reported that version 1.1.33 or later was required.

The source and installed tarball contained the exact [upstream skill](../upstream/1.2.0/README.md). The Git installation on this Windows machine used CRLF in the package cache. Normalizing it to LF reproduced the same SHA-256.

No interactive visual checks, Player builds, macOS runs or Unity 6 runs were performed for 1.2.0. The [1.1.0 checks](upm-1.1.0.md) are historical.

## 中文摘要

Windows 下使用 Unity 2022.3.62f3 和 Unity CLI 1.4.0 验证。EditMode 通过 1,130 项，跳过 6 项，失败 0 项，其中移植专项 42 项全部通过。PlayMode 连续两轮各通过 15 项。独立工程通过本地压缩包和 Git 子目录两种安装验证，缺少 Test Framework 时普通命令仍可工作。此次未验证交互界面、Player 构建、macOS 或 Unity 6。
