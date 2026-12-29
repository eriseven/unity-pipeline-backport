---
uid: unity-2022-compatibility
---
# Unity 2022.3 compatibility

This backport targets Unity 2022.3. Its package ID and version match Unity Pipeline 1.2.0, so check the **source** with `unity command package list --offline true` when diagnosing a project. See the [installation guide](../README.md) and [command reference](command-reference.md).

## Upgrading to 1.2.0

- Read object `instanceId` results as decimal strings. Check the server capability `instanceId.string` before parsing. Avoid conversion through a floating-point number.
- The [test commands](commands/build-and-compilation.md#test-run) require Test Framework 1.1.33 or later in the project. The validation project explicitly installs 1.4.6.
- Scripts that directly use `Unity.Pipeline.IlInterpreter` or `Unity.Pipeline.ScenePreview` need explicit assembly references. Both assemblies now disable automatic references.
- To carry settings over from 0.x, open the project once with 1.0.x or 1.1.x before installing 1.2.0. The backport retains a serialized runtime compatibility component. It does not run the retired 0.x migration.
- Unity 2022 maps pointer coordinates with `RuntimePanelUtils.ScreenToPanel`. The `RenderingLayerMask` property API and `build activate_profile` require Unity 6. `LayerMask` and integer vectors, bounds and rectangles are supported on 2022.3.

See the [1.2.0 validation report](https://github.com/eriseven/unity-pipeline-backport/blob/main/docs/validation/upm-1.2.0.md) for the exact Windows environment and limitations.

## Previous checks for 1.1.0

### macOS (Apple silicon)

The [macOS validation report](https://github.com/eriseven/unity-pipeline-backport/blob/main/docs/validation/macos-1.1.0.md) covers Unity 2022.3.62f3 with CLI 1.4.0. The token rotation tests use a separate session key so the Editor can continue serving the CLI during the test run. Batch mode skips four extra tests that require interactive windows. Check both the CLI exit code and the final test summary.

### Windows

| Editor on Windows | Coverage | Result |
| --- | --- | --- |
| 2022.3.62f3 | Embedded package, upstream synchronization | 1,131 EditMode passes, 2 skipped, 15 PlayMode passes with CLI 1.3.0 |
| 2022.3.62f3 | UPM packaging, CLI 1.4.0 | 41 focused EditMode and 15 PlayMode passes. Local tarball and Git subfolder installs both passed. |
| 6000.6.9f1 and 6000.7.0f1 | Clean URP projects, local tarball, CLI 1.4.0 | Editor startup, package discovery, scene queries and async C# evaluation passed on both. |

These checks cover specific builds. Use Unity's official release for Unity 6 unless you need the port's behavior. Full Unity 6 command parity, Player builds, IL2CPP, Unity 7 and other Editor versions remain unverified in these runs.

[Regression report](https://github.com/eriseven/unity-pipeline-backport/blob/main/docs/validation/validation-1.1.0.json) · [Install and Unity 6 results](https://github.com/eriseven/unity-pipeline-backport/blob/main/docs/validation/upm-1.1.0.md) · [Porting history](https://github.com/eriseven/unity-pipeline-backport/blob/main/docs/history/porting-notes.md)

## Availability by feature

Run `unity command` against your project to see which groups are registered. A command can also require a package, a particular Editor API or a connected Player.

| Feature | What to expect |
| --- | --- |
| [Materials](commands/materials.md) | Unity 2022 reports the effective `renderQueue`. Reading it cannot distinguish shader inheritance from an identical explicit value. Setting `-1` still restores inheritance. Unity 6 reads `rawRenderQueue`. |
| Physics materials and Console | The 2022 code uses `PhysicMaterial` and reflects over `LogEntries` for native counts. Unity 6 uses the newer type and Console APIs. |
| [Asset previews](asset-previews.md) and [Scene Preview](scene-preview.md) | PNG asset previews work independently. GLB export supports glTFast 6 and 7. Scene Preview and its runtime archive loader require Unity 6. |
| [Build Profiles](commands/build-and-compilation.md) | Unity 2022 uses Build Settings. Profile operations rely on Unity 6 APIs. |
| [Multiplayer scenarios](commands/multiplayer-play-mode.md) | Require Unity 6.3+ and the Multiplayer Play Mode package. [Role commands](commands/multiplayer-roles.md) require Unity 6.6+. |
| [UI Toolkit element capture](commands/capture.md) | Requires Unity 6.7+. Game View and Scene View capture have separate commands. |
| [Terrain editing](commands/terrain.md) | Requires Unity 7000.0.0a12+ and the Terrain module. |
| [Profiler recording](commands/profiling-and-memory.md) | On 2022.3.62f3 a native recording collected no frames and stopping it hung the Editor. The managed stall deadline and auto-tick restoration have tests. Native recovery remains unverified. Save work before recording. |

## Differences that remain on Unity 6

- The [manifest](../package.json) requests AI Navigation 1.1.7 and the IMGUI module. UPM can resolve different versions in other projects. Check the project's lock file.
- Both distributions use Roslyn 3.11. The port bundles eight unprefixed assemblies in [CodeAnalysis](../Runtime/Plugins/CodeAnalysis/CHECKSUMS). Unity's distribution isolates its compiler dependencies with a `UnityPipeline.` prefix. Check for other Roslyn copies if assembly loading, script evaluation or method reload fails.
- The test runner observes cancellation even when Unity omits the completion callback. Older serialized runtime manager data remains readable. Configure new projects under **Project Settings → Pipeline → Runtime**.
- Install [unity-agent-plugin](https://github.com/Unity-Technologies/unity-agent-plugin#install) in your AI client. The package retains the [upstream skill](../.claude/skills/unity-pipeline/SKILL.md) for Unity CLI. `editor skill_info` scans standalone client installations only.

## Automation on 2022.3

Use Unity CLI 1.4.0 for `unity command script recompile --wait` and asynchronous test runs with `--wait`. With CLI 1.3.0, keep the returned operation ID and poll `script recompile_status --id <id>` or `test status --id <id>` after domain reload.

Save scenes and exit Prefab Mode before tests or builds. Project settings setters can leave changes unsaved. `editor save_project` writes **all** dirty assets and settings. Save scenes separately. Auto-tick defaults to off and can be enabled temporarily during tests or recording.
