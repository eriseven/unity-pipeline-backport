# com.unity.pipeline — Unity 2022 port

This package tracks upstream 1.2.0. Read the [compatibility guide](Documentation~/unity-2022-compatibility.md) for version gates and the [package README](README.md) for installation.

## Layout

- `Runtime/Attributes`: unconstrained `Unity.Pipeline.Attributes` assembly for command and MethodReload attributes.
- `Runtime/`: `Unity.Pipeline`, gated to Editor, instrumented players, or `ENABLE_RUNTIME_PIPELINE`.
- `Runtime/IlInterpreter`: interpreter VM with the same gating.
- `Runtime/MethodReload`: code-reload registry, transforms, and player push transport.
- `Editor/`: HTTP server, commands, test runner, JSON settings, and source watcher.
- `CodeGen/`: Mono.Cecil IL postprocessor; keep this assembly at package root.
- `Tests/`: retained and migrated regression suite; upstream 0.8 omits tests from its core tarball.

## Compatibility

Keep the Unity 2022 Roslyn bundle/checksum manifest and import plugins through Unity.
Do not hand-edit binary assets or metadata. Existing script GUIDs are preserved with AssetDatabase.
Editor settings live in `UserSettings/Packages/com.unity.pipeline/EditorPipelineConfig.json`.
Runtime settings remain in Project Settings > Pipeline > Runtime. The 0.x migration helpers were removed in 1.2.0.
Use `[MethodReload]`, `methodreload_status` and `cleanup_methodreload`; the override-file helper workflow
and generated link.xml no longer exist. Samples are distributed separately upstream.

Keep the AI Navigation reference in the Editor assembly. Preserve existing assembly boundaries and test visibility when integrating upstream changes.

## Working and verifying

When working in the development repository, follow the root `AGENTS.md` and `UNITY-GUIDE.md`. Use `using-unity` to find the `unity-pipeline` guidance.
If unavailable, ask the user to install or enable Unity's official
[unity-agent-plugin](https://github.com/Unity-Technologies/unity-agent-plugin#install).
Keep the upstream `.claude/skills/unity-pipeline/SKILL.md` inside this package when syncing. Do not install project-level skills. Discover the
live command catalog and explicitly target the project. Batch source changes, then use `unity command script recompile --wait` with CLI 1.4.0. Use asynchronous test runs with `--wait`. Restore the previous auto-tick setting if you change it.

`console` replaces `get_console_logs`. Check native ground truth as well as buffered historical
logs. Both listeners accept IPv4 loopback (`127.0.0.1`).

Do not commit or push without an explicit request.
