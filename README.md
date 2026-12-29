# Unity Pipeline Backport

**English** · [简体中文](README.zh-CN.md)

Control the Unity 2022.3 Editor from a terminal, CI job or AI assistant. This unofficial backport of [Unity Pipeline](https://packages.unity.com/com.unity.pipeline) lets Unity CLI inspect scenes, edit assets, recompile scripts and run tests through a local server.

| Package | Upstream baseline | Primary test environment |
| --- | --- | --- |
| `com.unity.pipeline` | 1.2.0 | Unity 2022.3.62f3 · Unity CLI 1.4.0 · Windows |

[Package manual](Packages/com.unity.pipeline/Documentation~/index.md) · [Commands](Packages/com.unity.pipeline/Documentation~/command-reference.md) · [Compatibility](Packages/com.unity.pipeline/Documentation~/unity-2022-compatibility.md) · [Changelog](Packages/com.unity.pipeline/CHANGELOG.md)

## Install in an existing project

Install [Unity CLI](https://docs.unity.com/en-us/unity-cli) on your machine. Install **one** copy of the package in your project. This port uses the same ID as Unity's package. Back up local edits before switching sources. An embedded `Packages/com.unity.pipeline` takes precedence over a Git or tarball dependency.

In Unity 2022.3, open **Window → Package Manager → +** and choose one source.

| Source | Package Manager action |
| --- | --- |
| Local checkout | **Add package from disk** → select [Packages/com.unity.pipeline/package.json](Packages/com.unity.pipeline/package.json) in this checkout. |
| Tarball | **Add package from tarball** → select the `.tgz` from [Releases](https://github.com/eriseven/unity-pipeline-backport/releases) when available, or [build it locally](#develop-and-package). |
| Git | **Add package from git URL** → paste the URL below. Git must be on your PATH. |

```text
https://github.com/eriseven/unity-pipeline-backport.git?path=/Packages/com.unity.pipeline#main
```

The URL tracks the latest commit on `main`. Keep `?path=` because the repository root is a test project. For team builds, replace `#main` with a [published tag](https://github.com/eriseven/unity-pipeline-backport/tags) or full commit SHA and commit the consuming project's `Packages/manifest.json` and `Packages/packages-lock.json`. Local dependencies require the same files on each machine.

## Verify the connection

Let the Editor finish compiling. From the project root, run these read-only commands.

```sh
unity command editor status
unity command package list --offline true
unity command scene get_hierarchy --depth 1
```

Look for `ready`, confirm the package version **and source**, then check the active scene's root objects. An empty scene can return `roots: []`. Run `unity command` to discover the commands this Editor exposes.

If multiple Editors are running, use `unity command --project-path "/path/to/project" editor status`. If the Editor is unreachable, check compilation errors and **Window → Pipeline → Start Server**. See [connection troubleshooting](Packages/com.unity.pipeline/Documentation~/connect-to-unity.md).

## Compatibility

Read the [1.2.0 validation report](docs/validation/upm-1.2.0.md). When upgrading, treat `instanceId` in results as a decimal string. Install Test Framework 1.1.33+ for test commands. Projects on Pipeline 0.x should first open with 1.0.x or 1.1.x to migrate their settings.

For **1.1.0**, see the [macOS release candidate checks](docs/validation/macos-1.1.0.md) and [earlier Windows checks](docs/validation/upm-1.1.0.md) for the exact revisions and test coverage.

- **Unity 2022.3** is the target. Scene Preview needs Unity 6. Native Profiler recording has previously stalled on 2022.3.62f3. Save your work before trying it.
- **Unity 6.6 and 6.7** with backport 1.1.0 passed [basic Editor checks](docs/validation/upm-1.1.0.md) on two specific builds. Prefer the official package for Unity 6 projects. This port retains different Roslyn dependencies.
- **Development Players** require [separate configuration](Packages/com.unity.pipeline/Documentation~/run-in-development-build.md). The Editor checks do not cover Player builds or IL2CPP.

## AI assistants

The UPM package includes the [upstream `unity-pipeline` skill](Packages/com.unity.pipeline/.claude/skills/unity-pipeline/SKILL.md) for Unity CLI. Installing the package alone does not install a skill in your AI client.

For AI assistance, install Unity's official [unity-agent-plugin](https://github.com/Unity-Technologies/unity-agent-plugin#install) in your AI client. Use `using-unity` to find the CLI and Pipeline guides. Skip the marketplace step if already configured.

### Codex

```sh
codex plugin marketplace add Unity-Technologies/unity-agent-plugin
codex plugin add unity@unity-agent-plugin
codex plugin list
```

Verify that `unity@unity-agent-plugin` is installed and enabled.

### Claude Code

```text
/plugin marketplace add Unity-Technologies/unity-agent-plugin
/plugin install unity@unity-agent-plugin
```

Type `/unity:` and look for `/unity:using-unity`. The `editor skill_info` command counts standalone client installations only. It excludes the bundled file and does not detect the plugin. Keep project-level skill folders out of this repository. Avoid `unity pipeline install` and `unity pipeline upgrade` for this port because they can change the package source or install project files.

## Develop and package

Open the repository root with Unity 2022.3.62f3. The project already embeds [the package](Packages/com.unity.pipeline/). With Git and Python 3.10+ installed, run the following from the root.

```sh
python -m unittest discover -s tools
python tools/upm.py check
python tools/upm.py pack
```

Find the tarball and SHA-256 file in `dist/`. Only tracked files under `Packages/com.unity.pipeline/` enter the archive. See the [documentation map](docs/README.md), [release guide](docs/releasing.md) and [Unity working rules](UNITY-GUIDE.md).

## Origin and license

This repository started from [rocwood/unity-cli-2022-mod](https://github.com/rocwood/unity-cli-2022-mod). The package tracks [Unity's upstream releases](docs/upstream/1.2.0/README.md). Unity Technologies owns the upstream package. See the [package license](Packages/com.unity.pipeline/LICENSE.md) and [third-party notices](Packages/com.unity.pipeline/Third%20Party%20Notices.md).
