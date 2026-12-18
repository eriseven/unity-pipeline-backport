# Unity 2022.3.62f3 compatibility notes

This embedded port is synchronized with official Unity Pipeline **1.1.0** and retains
Unity **2022.3** as its minimum version. The Unity Editor itself was not upgraded.

## 1.1.0 upstream synchronization — 2026-12-17

Merged the [Unity 1.1.0 release](https://download.packages.unity.com/com.unity.pipeline/-/com.unity.pipeline-1.1.0.tgz)
against official 1.0.1. The release tarball SHA-1 is
`5d81101b72287fa047ebad31da47575e02b92568` and the upstream revision is
`ebe5da6f85f22046543c35a34b0517428ecfc743`. The upstream signatures describe the
original distribution. The embedded port includes local compatibility changes.

- Retain Test Framework 1.4.6, AI Navigation 1.1.7, Roslyn 3.11, the analytics adapter,
  Console fallback, material aliases and TestRunner cancellation handling. Roslyn compiler
  plugins now exclude IL2CPP players through Unity's plugin import settings.
- Keep the Unity 6 Scene Preview guards. Terrain editing requires 7000.0.0a12 or newer.
  The new GLB importer is conditional on glTFast 6 or newer. This port omits the upstream
  skill copy. Install [unity-agent-plugin](https://github.com/Unity-Technologies/unity-agent-plugin#install)
  in your AI client for Unity guidance.
- Project settings setters leave unsaved changes. Use `editor save_project` to write all
  dirty assets and settings. Save scenes separately. Build and test automation must handle
  unsaved scenes and Prefab Mode before starting a run.
- Auto-tick defaults to off. Test runs and Profiler recordings can temporarily keep the
  Editor ticking. Command logs now contain one JSON object per line. The old local
  eval telemetry store, report command and their dedicated tests have been retired.
- Unity CLI 1.4.0 supports `--wait` with this port for recompiles and async tests.
  Unity CLI 1.3.0 rejects the generic `--wait` flag on `script recompile`. Use the operation
  ID returned by the command with `script recompile_status --id <id>`. For async tests,
  use `test status --id <id>` after domain reload.

### Validation on Unity 2022.3.62f3

The non-explicit Unity.Pipeline selection passed with **1,131 EditMode passes, 2 inherited
skips and 15 PlayMode passes**. Verified command-log migration, scene overwrite and unsaved
scene guards, recompile IDs, background ticking and analytics coverage. The live Editor
loaded 1.1.0 and finished with zero Console errors. Two existing compiler warnings come
from the enum switch probe and the intentionally unrelated reload attribute fixture.
Play Mode stopped with the scene clean and auto-tick enabled at 16 ms.

The Profiler tests exercise the frame stall deadline and restoration of auto-tick. A native
capture was not started because stopping it previously hung this Editor. The Unity 2022
native recording limitation remains unverified. No Player build, IL2CPP run or optional GLB
export was performed. The project settings, manifest, lock file and 260 project skill files
match their pre-upgrade hashes. See [validation-1.1.0.json](https://github.com/eriseven/unity-cli-2022-mod/blob/main/docs/validation/validation-1.1.0.json).

## 1.0.1 upstream synchronization — 2026-12-07

Synchronized with the official 2026-11-19 release (UUM-161354), tarball SHA-1
`c0af79690db1fdbc7076658c338a320f40a3b41d`, revision
`512189c9769c868ce266139406f42112088a2673`. `AutoTickCommand.cs` matches upstream:
auto-tick flushes pending `EditorApplication.delayCall` callbacks through Unity's internal
`Internal_CallDelayFunctions` at a 150 ms cadence when Unity does not handle them natively.
Foreground and unpaused Play Mode leave callback processing to Unity. Missing internal APIs
produce a warning without disabling the existing tick mechanism.

Keep the Unity 2022 manifest/dependencies, Roslyn compiler, existing compatibility adaptations
and all script GUIDs. Official changelog, lifecycle documentation and signatures are synchronized.
The stable-version regression expectation is updated to 1.0.1. The skills subtree is unchanged.

Validation on Unity 2022.3.62f3: compilation passed, auto-tick **19/19** (12 new cases),
stable API **9/9**, eval **23/23**, and PlayMode **15/15**. Auto-tick tests invoke the real
Unity delay-call dispatcher with a controlled clock and background-state input, checking
one-shot consumption, nested callbacks, throttling, disable/re-enable, and native ownership.
Existing global callbacks and auto-tick settings are restored after each test.

An additional live callback check completed, but Unity reported itself active throughout:
window automation did not reliably establish minimization/background focus, so that check is
not proof of real minimized-window behavior. The deterministic background-branch tests passed.
The earlier Profiler recording limitation has not been retested or declared fixed by this patch.
No full EditMode-suite rerun or Player build was performed for this single-file implementation change.

Final Console errors are zero; Play Mode is stopped and the scene is clean. Auto-tick remains
at its original enabled/16 ms setting. All 260 skills files, 571 existing package metadata files,
and snapshotted project settings/manifest/lock files retain their pre-upgrade hashes.
Detailed evidence is in [validation-1.0.1.json](https://github.com/eriseven/unity-cli-2022-mod/blob/main/docs/validation/validation-1.0.1.json).

## 1.0.0 upstream synchronization — 2026-11-13

Source: [Unity package registry](https://packages.unity.com/com.unity.pipeline).
The official stable tarball SHA-1 is `178b93997022dac70383e98be82e92f4cd42de6b`;
upstream revision is `ce87150fe76742893213dac8aa3fac1a3fadf577`. The merge base is the
previous official `0.10.0-exp.1` package, with this project's Unity 2022 adaptations retained.

### Stable API changes

- Commands use `CommandContext` for results, logs, cancellation and standard streams, and
  return `ExitCode`. Command discovery includes effect hints. Output supports binary data,
  log levels and JSON log formatting.
- `script eval` returns the evaluated value directly. Diagnose failures through the exit code
  and logs. Use `script eval --file` instead of the removed `script eval_file`.
- List commands stream records instead of the retired asset/GameObject wrapper objects.
  A single `component get_fields --field` returns its descriptor directly; an unfiltered
  field listing streams descriptors. Numeric enums, flags, vectors and serializable structs
  include the upstream fixes.
- `test run` defaults to Editor mode; PlayMode and all-mode runs require `--async-tests`.
  Invalid filters, no matches and failed tests produce a non-zero exit. Test status supports
  `--detail full|failures|summary`, with camelCase result fields.
- Profiler capture sessions, frame summaries, marker rankings, sample drilldown, counters and
  GPU-analysis commands are included. Availability of data still depends on the recorded capture.
- `capture screenshot`, old ungrouped command redirects and `MethodReloadAttribute.Id` are
  removed. Use current capture commands and method-derived reload identifiers.
- Editor method reload rejects files outside `Assets/` and loaded packages. Regression fixtures
  now use a package-local `Tests/ReloadSources~` scratch directory, excluded from asset imports;
  production scope checks are unchanged.

### Unity 2022 port decisions

- Keep Unity 2022.3, Test Framework 1.4.6, AI Navigation 1.1.7, Roslyn 3.11 and its existing
  plugin import settings/checksums. Keep unprefixed compiler namespaces, the Unity 2022 analytics
  adapter and Console reflection fallback, material compatibility and legacy serialized manager.
- Match upstream's narrowed API visibility. The legacy manager's Server, Config and
  ValidateConfiguration members are internal because their types are now internal; its serialized
  fields and script GUID remain intact.
- Scene Preview requires Unity 6 Build Profiles and content archives. Its Editor implementation
  and runtime archive loader are guarded by `UNITY_6000_0_OR_NEWER`; Unity 2022's settings page
  explains the unavailable feature. The existing PNG asset preview importer remains available.
- Adopt upstream's main-thread timeout/cancellation handling in the test runner, retaining the
  port's callback cleanup. Preserve script identities with AssetDatabase moves; Unity generates
  metadata for new scripts and assemblies.
- Migrate the retained test suite to the new result/exit-code contracts. Test-only `CommandTest`
  captures a command's results and logs independently from its exit code; it adds no production
  compatibility API. `Unity2022Pipeline100Tests` covers the stable eval result, failures, dry-run,
  effect metadata, test-status validation, package version and Unity 6 feature exclusion.
- The project's `.agents/skills` subtree is unchanged.

### Validation

Unity 2022.3.62f3 compiled successfully. EditMode passed **1146 tests**, with **0 failures**
and **2 existing skips**; all **15 PlayMode tests passed**. All 9 new 1.0 regression cases
passed. Follow-up eval (23) and batch (28) tests also passed. Native TestRunner XML is the
authority for the full self-hosted suite because its CLI status can outlive native completion.
Detailed results and report hashes are in [validation-1.0.0.json](https://github.com/eriseven/unity-cli-2022-mod/blob/main/docs/validation/validation-1.0.0.json).

Profiler live verification did **not** pass: Editor recordings produced no frames despite
auto-tick, and ending the recording blocked Unity in native `Profiling Progress`. A clean
Editor session reproduced this behavior. No usable capture was generated, so the new capture
analysis commands were not exercised against a live fixture. The root cause is not established.
The target Editor was restarted and recovered; this limitation remains to be investigated.

Final Console errors are zero, Play Mode is stopped, the scene is clean and the original external
code editor is restored. InputManager, PlayerSettings, manifest and pre-existing settings files
match their pre-upgrade contents. All 242 project skills files are unchanged. Existing metadata
was preserved, including four GUID-preserving script moves; new metadata was generated by Unity.
Temporary asset folders were removed through AssetDatabase. Unity refreshed the already-untracked
`.slnx` during project generation.

No Player build, target switch or IL2CPP validation is performed by this migration.

## 0.10.0 upstream synchronization — 2026-11-06

Source: [Unity package registry](https://packages.unity.com/com.unity.pipeline).
The official 0.10.0-exp.1 tarball SHA-1 is `303cb578aa664fd6f4c220c3d85bb2ba6ca78d0b`;
upstream revision is `8c52ede3f9f3514111961927c9688a70a6322309`. Changes were merged
against the official 0.9.1-exp.1 tarball, preserving the existing Unity 2022 port.

### API and workflow changes

- Pipeline protocol transport, streamed command results, `--format human|tsv|json`, field
  selection, structured-input binding, and current CLI exit codes are synchronized.
- `script eval` uses Roslyn script compilation and supports top-level `await`, `--file`,
  `--dry-run`, `--auto-import`, `--internals`, and the `Wait` helpers. Direct C# callers now
  await `Task<EvalResponse>`. `script eval_file` remains available with a deprecation warning.
- `component get_fields` uses `--detail value`; `--format` belongs to the output formatter.
  Command argument names now consistently use hyphens (for example `--async-tests`).
- Capture commands support Editor windows, Scene view screen capture, camera fallback,
  and SRP overlay UI. Relative capture file paths resolve from the project root.
- Profiler recording, memory snapshots, analytics diagnostics, and on-demand PNG asset
  preview importers are included. Runtime profiling remains an experimental desktop workflow.
- Editor settings migrate through the package's loader from
  `ProjectSettings/Packages/com.unity.pipeline/EditorPipelineConfig.json` to the corresponding
  `UserSettings/Packages/` path. Background-run command overrides end when the Editor exits;
  the save guard keeps the override out of version-controlled Player Settings.
- Recompile completion tracking, listener recovery after reload, and async test collector
  persistence/cleanup include the upstream fixes.

### Unity 2022 compatibility

- Retain Unity 2022.3, Test Framework 1.4.6, AI Navigation 1.1.7, the validated Roslyn 3.11
  DLLs/import settings/checksums, extension assembly references, analytics adapter, Console
  reflection fallback, material compatibility, and the legacy runtime-manager shell.
- New compiler sources use the retained unprefixed Roslyn namespaces. Upstream's compiler
  namespace isolation is still not provided by this port.
- Keep explicit legacy repush-setting JSON migration and the synchronous test-cancellation
  repair while adopting upstream's new settings location and collector lifecycle.
- Unity 6.3 toolbar and Play Mode Scenario features and Unity 6.6 Multiplayer Roles remain
  version-gated. Build Profiles still return `feature_unavailable` on Unity 2022.
- Existing script and plugin metadata remain intact; Unity generates metadata for new sources.
- Existing Eval and field-read tests were migrated to the new API. `Unity2022Pipeline010Tests`
  covers async continuation on the Unity thread, dry-run, auto-import, Wait helpers, output
  streaming/options, capture fallback/paths, per-user settings, and command discovery.

### Validation

Unity 2022.3.62f3 compiled successfully. The final EditMode run passed **1150 tests**, with
**0 failures** and **2 existing skips**; all **15 PlayMode tests passed**. All 10 new 0.10
regression cases passed. The Editor Profiler recording smoke check saved all 5 requested frames.
Detailed results and report hashes are in [validation-0.10.0.json](https://github.com/eriseven/unity-cli-2022-mod/blob/main/docs/validation/validation-0.10.0.json).

Unity rebuilt a corrupted Library with user authorization. The final EditMode run temporarily
disabled external-editor integration to avoid VS Code project-generation sharing violations;
the original selection was restored afterwards. InputManager, PlayerSettings, and manifest
match their pre-upgrade contents, including the user's existing edits. Existing package metadata
is unchanged, the Editor is stopped, and test-created folders were cleaned via AssetDatabase.
Unity-generated SceneTemplate and ShaderGraph default settings from the Library rebuild remain.
No Player build, target switch, IL2CPP, or Unity 6-only feature validation was performed.

## 0.9.1 upstream synchronization — 2026-10-27

Source: [Unity package registry](https://packages.unity.com/com.unity.pipeline), whose `latest`
tag was `0.9.1-exp.1` at the time of this upgrade. The official tarball SHA-1 is
`363b8bb9e91d34dcfcd1c8b60373422d978b6d57`; upstream revision is
`5857811f46dead8df0e98fb813c46a71c5cab2b5`. Changes were merged against the official
`0.8.0-exp.1` tarball, retaining the port's Unity 2022 compatibility changes.

### API and workflow changes

- Core commands use groups, for example `editor status`, `script recompile`, `test run`,
  `scene get_hierarchy`, and `script.methodreload reload`. Old flat names report migration
  guidance. The optional extensions retain their existing names in the `global` group.
- `[MethodReload]` replaces `[CodeReload]`; `[OnMethodReloaded]` replaces `[OnCodeReload]`.
  The namespace is `Unity.Pipeline.MethodReload`. Existing project code using the old attributes
  must migrate, as in the included regression suite.
- Command timeout arguments use **seconds**. Internal operations use `TimeSpan`; HTTP request
  envelope timeouts remain milliseconds. Detached commands validate their arguments before enqueueing.
- Dotted command attributes, inferred command names, grouped dynamic registration, the execution
  queue/executor architecture, descriptor endpoint publication, independent heartbeat, and
  PlayMode background execution controls are synchronized with upstream.
- Runtime inclusion uses separate development and release build symbols. The legacy
  `enableInBuilds` and `requestTimeoutMs` runtime configuration fields are retired. The upstream
  settings migration remains enabled. `RuntimePipelineManager` remains an inert serialized
  compatibility shell, preserving existing scene bindings.
- Build Profile commands retain upstream's feature detection and return `feature_unavailable`
  on Unity 2022. The non-Standalone build subtarget fix is included; no Player build or target
  switch is required for the compatibility tests.

### Retained port adjustments

- Keep Unity 2022.3, Test Framework 1.4.6, AI Navigation 1.1.7, extension `.asmref` integration,
  Unity 2022 analytics transport, Console reflection fallback, physics-material alias, and
  material render-queue fallback.
- Keep the validated Roslyn 3.11 bundle and checksum manifest. Source uses unprefixed Roslyn
  namespaces, so this port still does not provide upstream's compiler namespace isolation.
  PluginImporter build constraints now match the 0.9 runtime assembly's development/release
  gates; Editor/desktop compiler availability and interpreter support-library availability are retained.
- Import the official 0.9.1 interpreter analyzer through Unity. Move renamed scripts/directories
  through AssetDatabase, preserving the port's GUIDs; Unity generates metadata for new sources.
- Retain the Unity 2022 synchronous test-cancellation repair. Descriptor heartbeat/recovery is now
  owned by upstream `LiveDescriptorFile`; the old server watchdog heartbeat hook is removed.
- Explicitly migrate legacy method-reload repush JSON keys when loading editor settings. Unity 2022's
  `JsonUtility` does not apply `FormerlySerializedAs` here; existing disabled values must stay disabled.
- Migrate the retained regression suite to grouped command names, the executor/queue test seams,
  current runtime settings, and the new timeout and response contracts. Tests for the retired
  `dialogsDuringExecution` field now verify its absence. Update local agent command examples.

Validation: Unity 2022.3.62f3 compiles successfully. The full EditMode run passes 1140 tests with
0 failures and 2 existing skips; all 15 PlayMode tests pass. Script creation uses a dedicated compilation fixture and verifies
the generated `MonoScript` resolves to its compiled type after domain reload. Detailed counts,
report hashes, GUID checks, and validation boundaries are recorded in [validation-0.9.1.json](https://github.com/eriseven/unity-cli-2022-mod/blob/main/docs/validation/validation-0.9.1.json).

## 0.8.0 upstream synchronization — 2026-10-15

Source: [Unity package registry](https://packages.unity.com/com.unity.pipeline).
The official tarball SHA-1 is `62c08c808737255821f3449466689a527a2eea50`; upstream revision is
`dde7080264d32a1091171d4b358351279fa10ddb`. The merge base was the official 0.6.0-exp.1 tarball
(`9bb4172c603cda2626bacac4d4c64bdb8270a3e0`), so local compatibility changes were reconciled
against upstream changes rather than replacing the package wholesale.

### Included behavior changes

- `Unity.Pipeline.Attributes` now owns command and code-reload attributes. Runtime assemblies and
  plugins use upstream's `UNITY_EDITOR || ENABLE_PROFILER || ENABLE_RUNTIME_PIPELINE` gating.
- Public dynamic command registration, the `runtime` command tag, tag-summary discovery,
  `wait_for` / `wait_status` / `wait_cancel`, native Console backfill and session-aware cursors,
  and structured status-command results are synchronized.
- Code reload uses `[CodeReload]`, `[OnCodeReload]`, `codereload_status` and `cleanup_codereload`.
  The old helper/override-file workflow and generated code-reload `link.xml` are removed upstream.
- Editor configuration is stored under
  `ProjectSettings/Packages/com.unity.pipeline/EditorPipelineConfig.json`. This project's prior
  settings were copied through the config API; the legacy asset retains its script GUID and is
  inert. The upstream warning identifies it as obsolete. No user asset was deleted.
- Both HTTP listeners bind to IPv4 loopback and accept `127.0.0.1`, matching upstream 0.8.
- Game-view screen capture works in Edit Mode and is the default. Samples now belong to upstream's
  separate `com.unity.pipeline.samples` package, which was not added to this project.

### Retained and new port adjustments

- Keep Test Framework 1.4.6, AI Navigation 1.1.7, the existing extension `.asmref` integration,
  legacy runtime-manager compatibility shell, analytics adapter, material render-queue fallback,
  physics-material type alias, and descriptor heartbeat recovery.
- Retain the existing Unity-2022-compatible Roslyn 3.11 DLL bundle and its SHA-256 manifest.
  Upstream's newly prefixed dependency bundle references System.Memory 4.0.5.0 and newer framework
  assemblies; this port continues to use its previously validated dependency set instead. Source
  references to `UnityPipeline.Microsoft.*` / `UnityPipeline.System.*` use the corresponding
  unprefixed namespaces. This means the port does not provide upstream's Roslyn namespace isolation.
  Roslyn compiler DLLs are restricted to Editor/desktop platforms through PluginImporter; support
  libraries required by the interpreter retain their platform availability and release gating.
- Import the official 0.8 IL interpreter analyzer through Unity, preserving its importer identity
  and RoslynAnalyzer label. Script moves use AssetDatabase and preserve existing GUIDs; new metadata
  is generated by Unity.
- Unity 2022 lacks `ConsoleWindowUtility`. Native counts are read from `UnityEditor.LogEntries`
  through reflection; the upstream 250 ms polling/backfill path remains active. Unity 6 retains the
  direct API/event path. A regression test verifies counts and recovery of a missed log entry.
- The 0.8 core tarball no longer ships `Tests/`. Retain the local 0.6 regression suite, migrate
  assertions to the changed 0.8 contracts, and remove only retired override-file/link.xml cases.
  Add `Unity2022Pipeline080Tests` for the new assembly boundary, dynamic registration, JSON status
  results, waiting, Console backfill, interpreted delegates, and `new string(char[])`.
- Native modal-dialog tracking remains unavailable on Unity 2022 because the requisite Unity 6
  native event API does not exist. Synchronous test cancellation now observes the collector's
  completion task as well as the native callback, so a missing `RunFinished` callback cannot leave
  the command execution gate held forever. Timeout callbacks only cancel managed state; callback
  unregistration stays on the main thread. Two regression tests cover this wait path.
- The inherited Windows Player build fixture is now `[Explicit]`: ordinary Editor regression runs
  must not start a Player build. It was inadvertently included by the old suite during validation
  (one run passed; a later interrupted run failed). These results are not release-build or IL2CPP
  validation. No further Player builds or build-target switches were requested.

### Validation

- Unity 2022.3.62f3 compilation completed with `failed=false` and `compilationFailed=false`.
- All 11 added `Unity2022Pipeline080Tests` passed, including interpreted delegates and string
  construction using the retained Unity 2022 Roslyn bundle.
- Final EditMode run: **1135 selected, 1133 passed, 0 failed, 2 inherited skips**. This includes
  the extension tests, the 11 new 0.8 compatibility cases, and both cancellation regression cases.
  Native Test Framework XML is authoritative after domain reloads; Pipeline's polling state can
  remain `running` after the native run has completed on Unity 2022.
- Final PlayMode run: **15 selected, 15 passed, 0 failed**. The runtime server smoke test now
  connects through `127.0.0.1`, matching the new listener contract.
- Focused verification also passed: Batch 28/28 and result-collector/cancellation 6/6. Earlier
  assertion failures and a Rider project-generation sharing violation were absent in the final run.
- The two inherited skips are `FullAuthoringLoop_CreatesAssetsSceneAndPrefab_AndSerializedReferenceReadsBack`
  (CLI-196 dependencies) and `Request_WithOriginHeader_Returns403` (existing `6.0 Issues` ignore).
- All 20 renamed script/directory identities retain the project's original GUIDs. Existing
  InputManager and PlayerSettings file hashes match their pre-test values.
- The legacy settings asset remains bound; the new JSON configuration was saved through the
  package's configuration API. Extension dependencies and Unity-generated package lock now
  reference 0.8.0-exp.1.
- Test-created assets and settings were cleaned through Pipeline. The Editor is stopped in a clean
  unnamed scene, original Enter Play Mode settings are restored, and watchdog/auto-tick are enabled.
  Machine-readable counts, skipped cases, and native-report hashes are in
  [validation-0.8.0.json](https://github.com/eriseven/unity-cli-2022-mod/blob/main/docs/validation/validation-0.8.0.json).

Broad and self-hosted tests should be run asynchronously. On Unity 2022, a native unsaved-scene
prompt can block a test launch while `/api/status` remains ready; the 6000.7-only native-dialog
observer cannot detect it. Resolve the dialog before continuing commands. Test guards and temporary
scene/settings state must be restored after a canceled run.

## Historical 0.6 port record

The remaining sections document the previous 0.6 migration and its historical results. Where they
describe HotReload names, removed samples, or older importer settings, the 0.8 decisions above apply.

## 0.6.0 upstream synchronization

The baseline is the official Unity registry package, not a version-only change:

| Package | Registry tarball SHA-1 | Upstream revision |
| --- | --- | --- |
| `0.5.0-exp.1` | `24975d51528a67809794e52185267762a9561e15` | `17df0ac8d6533a8c22830c89dc85a24c01f30ade` |
| `0.6.0-exp.1` | `9bb4172c603cda2626bacac4d4c64bdb8270a3e0` | `27af91a943315a5702ac7679241399b649d6a20d` |

Source: `https://packages.unity.com/com.unity.pipeline`, with tarballs from
`https://download.packages.unity.com/com.unity.pipeline/-/com.unity.pipeline-<version>.tgz`.
Existing local changes were merged against the official 0.5 baseline before applying 0.6.
See [CHANGELOG](../CHANGELOG.md) for the complete upstream release notes.

The update includes server-side `argv`/`commandLine` binding, compact responses, batch operations,
`run_script`, eval usage reporting, editor analytics, runtime settings commands, automatic runtime
bootstrap, the IL interpreter, signed player hot-reload pushes, the source watcher, and the upstream
regression tests and documentation.

Port-specific decisions:

- Declare `unity: 2022.3`. Keep the already-tested Test Framework `1.4.6` dependency rather than
  downgrading to upstream 0.6's `1.1.33`.
- Preserve the existing Unity 2022 Roslyn DLL bundle, importer settings, checksums, and explicit
  test-assembly references. Add the new interpreter assembly references from upstream.
- Keep upstream 0.6 type visibility. The extensions package uses `.asmref` files to compile its
  Editor code into `Unity.Pipeline.Editor` and tests into `Unity.Pipeline.Tests.Editor`; Runtime
  already grants internal access to both hosts. Extension implementation types are internal too.
  The Editor host references `Unity.AI.Navigation`, with its `1.1.7` package dependency declared
  by this backport. Extension commands remain discoverable without widening Pipeline's public API.
- Use `EditorAnalytics.RegisterEventWithLimit` / `SendEventWithLimit` on Unity 2022, with the same
  event payloads and the Editor analytics enablement check. Unity 2023.2+ uses upstream's
  `IAnalytic` transport. The compatibility interface is private to the Pipeline Editor assembly's
  namespace, not a replacement type in Unity's namespace.
- Keep the physics-material alias, render-queue fallback, public test-facing runtime members,
  and descriptor watchdog recovery from the previous port.
- Use the two-argument `LogAssert.Expect(LogType.Error, ...)` overload in new regression tests.
- Use explicit IPv4 loopback in the test-server convenience client and live-server guard. On this
  Windows/Mono installation, a `localhost` status probe took 2052 ms versus 3 ms on `127.0.0.1`.
  Explicit-host connectivity tests and production server binding are unchanged.
- Import the official IL interpreter analyzer through Unity, with the `RoslynAnalyzer` label and
  all platform compatibility disabled. SHA-256:
  `d2db688b33e8504c04fcd31800e3efbd26bb177ee3b67f8ef2a59a3d5dc19700`.
- Retain `RuntimePipelineManager` and its script GUID as an obsolete compatibility shell. It does
  not start another server or own global discovery state. Its explicit control methods forward to
  the new bootstrap driver; old serialized fields remain available for migration but no longer
  configure a server. Configure **Project Settings > Pipeline > Runtime** before using the runtime
  server. The existing sample scenes retain their bindings through this shell.
- Supply the new Pong example as `PongScript.cs` (matching its MonoBehaviour class) plus an Editor
  menu that authors and saves `PongScene.unity` after sample import. This replaces the upstream
  Unity 6 serialized scene, which still references the removed legacy manager. No sample scene or
  script GUID is edited by hand.
- Native modal-dialog observation remains guarded by upstream's `UNITY_6000_7_OR_NEWER` condition.
  The protocol and dialog tracker are present, but Unity 2022 cannot provide native dialog events.
- The existing Input System assembly references are retained, including the project's subsequent
  restoration of those references. The historical removal described below is not the current state.

### Assembly-reference verification on 2026-10-15

Unity `2022.3.62f3` compiled the restored upstream visibility and both extension `.asmref` files.
All 8 `CustomCommandRegistrationTests` passed, including command discovery, reflection invocation,
GameObject duplication, profiler snapshots, and the assembly/visibility regression check.
Unity generated the new reference metadata and removed the obsolete definition metadata.
The prior full-suite results below predate this assembly migration.

### Verification on 2026-10-14

Validated in the running Unity `2022.3.62f3` Editor through the Unity CLI/Pipeline:

| Suite | Passed | Failed | Skipped |
| --- | ---: | ---: | ---: |
| Core EditMode (default, non-explicit selection) | 1161 | 0 | 2 |
| Extensions EditMode | 7 | 0 | 0 |
| Runtime PlayMode (Editor/Mono) | 15 | 0 | 17 |

The two core skips are upstream's disabled authoring E2E and Origin-header tests. The 17 PlayMode
skips are upstream's disabled legacy in-place hot-reload suites; they were not newly disabled by
this port. The passing PlayMode tests include interpreter host bindings, the AOT probe corpus
executed on Mono, and runtime-server startup/request handling. This is **not** an IL2CPP Player
build validation; no Player build or target switch was performed.

The broad self-test run crosses a domain reload and can leave the HTTP result collector reporting
`running` after the native run has finished. `Tests/Editor/Unity2022TestReport.cs` provides an opt-in
native Test Framework callback for authoritative NUnit XML results across that reload. Set
`SessionState["Unity.Pipeline.Tests.XmlReportPath"]` to an absolute output filename before a run
and erase the key afterwards. The counts above were read from these native XML reports; extension
and PlayMode counts also agree with `test_status`.

Also checked: clean script compilation with the imported analyzer, CLI argument binding,
non-transactional batch execution, sample import, Pong scene creation/save and its PlayMode
camera capture. Temporary sample/test assets and test-induced project settings were cleaned up;
the Editor was returned to stopped mode with its original clean unnamed default scene.

The sections below explain the original 2022 port and its retained compatibility decisions.

The upstream package declares `"unity": "6000.0"` and uses several Unity 6-era API and plugin import
assumptions. Unity 2022 can compile most of the package, but it needs explicit adjustments around
Roslyn dependencies, renamed Unity APIs, test assembly references, and optional packages.

## Scope

Core changes are in `Packages/com.unity.pipeline`; the extensions package dependency is updated
to `0.6.0-exp.1` as well.

The goal is compile compatibility with Unity `2022.3.62f3`, not a behavioral rewrite of the package.
Unity Editor has confirmed the project reloads with no compile errors after these changes.

## Changes

### Roslyn dependency bundle

Files changed:

- `Runtime/Unity.Pipeline.asmdef`
- `Runtime/Plugins/CodeAnalysis/*.dll`
- `Runtime/Plugins/CodeAnalysis/*.dll.meta`
- `Runtime/Plugins/CodeAnalysis/CHECKSUMS`

What changed:

- Replaced Unity-2022-incompatible Roslyn transitive DLLs with versions available from the Unity
  `2022.3.62f3` editor installation.
- Added missing Roslyn transitive dependencies:
  - `System.Memory.dll`
  - `System.Threading.Tasks.Extensions.dll`
  - `System.Text.Encoding.CodePages.dll`
- Added those DLLs to `Unity.Pipeline.asmdef` `precompiledReferences`.
- Converted Roslyn plugin `.meta` files to Unity 2022-compatible plugin importer metadata.
- Enabled the Roslyn plugin DLLs for the Editor platform so `Unity.Pipeline.dll` can load in the
  editor domain.
- Updated `CHECKSUMS` so `PipelineRuntimeBuildProcessor.VerifyBundledChecksums()` matches the local
  DLL bundle.

Why:

- Unity 2022 rejected the original Roslyn DLL import metadata and reported the assemblies as
  incompatible with the editor.
- `Unity.Pipeline` references `Microsoft.CodeAnalysis` APIs at compile time and runtime, so those
  assemblies must be both referenced during script compilation and loadable by the editor.
- Roslyn `3.11.0.0` expects older dependency versions than the bundled Unity 6 package dependencies.
  Using Unity 2022's own compatible dependency set avoids assembly load/version conflicts.

Potential impact:

- The package now carries Roslyn dependencies tailored for Unity 2022. If the package is later moved
  back to Unity 6, these DLLs and `.meta` import settings should be reviewed against the upstream
  package bundle.
- `CHECKSUMS` intentionally changed because the physical DLL payload changed. Future DLL updates must
  regenerate these hashes.
- Enabling these DLLs for Editor is required for Unity 2022. If a future Unity version changes plugin
  compatibility rules, re-check plugin importer settings instead of only changing asmdefs.

### Runtime asmdef references

File changed:

- `Runtime/Unity.Pipeline.asmdef`

What changed:

- Removed the hard assembly reference to `Unity.InputSystem`.
- Kept Input System-dependent source behind `#if ENABLE_INPUT_SYSTEM`.

Why:

- This project is an empty Unity 2022 project and does not install the Input System package.
- A hard asmdef reference to `Unity.InputSystem` makes the package fail to compile before the guarded
  code can fall back to the unavailable response path.

Potential impact:

- In projects that later install and enable the Input System package, `RuntimeInputCommand.cs` should
  be revisited. With the hard reference removed, the current empty-project configuration is correct,
  but a project that defines `ENABLE_INPUT_SYSTEM` may need either a restored assembly reference or a
  separate optional input-system assembly.
- Without Input System, runtime input simulation commands compile but return an unavailable response.

### Unity API compatibility

Files changed:

- `Editor/Commands/Assets/AssetCommands.cs`
- `Editor/Commands/Materials/MaterialCommands.cs`
- `Tests/Editor/Assets/PhysicsMaterialAssetCommandsTests.cs`
- `Tests/Editor/Materials/MaterialCommandsTests.cs`

What changed:

- Added a Unity 2022 alias:

```csharp
#if !UNITY_6000_0_OR_NEWER
using PhysicsMaterial = UnityEngine.PhysicMaterial;
#endif
```

- Added a `Material` render queue compatibility helper:

```csharp
private static int GetRawRenderQueue(Material mat)
{
#if UNITY_6000_0_OR_NEWER
    return mat.rawRenderQueue;
#else
    return mat.renderQueue;
#endif
}
```

Why:

- Unity 6 uses `UnityEngine.PhysicsMaterial`; Unity 2022 uses `UnityEngine.PhysicMaterial`.
- Unity 6 exposes `Material.rawRenderQueue`; Unity 2022 does not.

Potential impact:

- `PhysicsMaterial` command inputs still accept both `"PhysicsMaterial"` and `"PhysicMaterial"`.
  On Unity 2022 they resolve to `UnityEngine.PhysicMaterial`.
- On Unity 2022, `get_material_properties` reports `material.renderQueue` as the closest compatible
  value. This loses the Unity 6-only distinction that `rawRenderQueue == -1` explicitly means
  "inherit from shader". The setter still assigns `renderQueue`, including `-1`.

### Test assembly references

Files changed:

- `Tests/Runtime/Unity.Pipeline.Tests.Runtime.asmdef`
- `Tests/Editor/Unity.Pipeline.Tests.Editor.asmdef`
- `Tests/Editor/ApiEndpointsTests.cs`

What changed:

- Enabled `overrideReferences` for the test asmdefs and explicitly listed required precompiled
  references.
- Runtime tests now explicitly reference:
  - `nunit.framework.dll`
  - `Newtonsoft.Json.dll`
- Editor tests now explicitly reference:
  - `nunit.framework.dll`
  - `Newtonsoft.Json.dll`
  - Roslyn DLLs used by test-visible API return types
- Removed `Unity.InputSystem` and `Unity.InputSystem.TestFramework` hard references from the editor
  test asmdef.
- Updated `LogAssert.Expect(...)` calls to the Unity 2022-compatible overload that includes
  `LogType.Error`.

Why:

- Unity 2022 did not pass `nunit.framework.dll` to the Runtime test assembly while
  `overrideReferences` was false, producing errors for `NUnit`, `Test`, `SetUp`, `TearDown`, and
  related attributes.
- Some editor tests inspect APIs whose signatures expose Roslyn types, so the test assembly needs
  direct Roslyn references.
- The empty project does not install Input System packages, so test asmdefs cannot hard-reference
  those assemblies.
- Unity 2022's `LogAssert.Expect` API does not support the Unity 6 single-argument overload used by
  the package.

Potential impact:

- Test assemblies are now stricter about their precompiled reference list. Adding tests that use new
  third-party assemblies requires updating the relevant asmdef.
- Input System-specific editor tests are not compiled in this empty-project configuration because the
  hard package reference was removed.

### Package internal API visibility

Files changed:

- `Runtime/Common/BasePipelineServer.cs`
- `Runtime/Commands/HotReloadCommands.cs`

What changed:

- Made `BasePipelineServer.Token` public.
- Made `HotReloadCommands.ReloadFileOverride(...)` public.

Why:

- Runtime tests compile as a separate assembly and directly use these members.
- The methods/properties are part of the package's test-facing workflow in the current source, but
  Unity 2022 compilation surfaced that their accessibility did not match that usage.

Potential impact:

- This slightly increases the public surface of the runtime assembly.
- `Token` is still derived from the server's existing token source; this change does not alter token
  generation or authentication behavior.
- `ReloadFileOverride` was already exposed as a CLI command via `[CliCommand]`; making the C# method
  public aligns direct API visibility with the command surface.

### Descriptor watchdog recovery

File changed:

- `Runtime/Common/BasePipelineServer.cs`

What changed:

- A healthy watchdog tick now also refreshes the instance descriptor heartbeat.

Why:

- During the `0.5.0-exp.1` upgrade validation, the HTTP listener remained healthy on port 7800
  while `Library/Pipeline/.unity-pipeline-port` was absent, so the Unity CLI could not discover the
  running server.
- Refreshing the heartbeat recreates a missing descriptor from the server's in-memory descriptor
  without requiring a domain reload or a manual Editor restart.
- Test servers are unaffected because they override `WritesDescriptor` to `false`.

## Verification

Historical verification of the previous **0.5.0** port (not the 0.6 results):

- Unity `2022.3.62f3`
- Embedded package reports `com.unity.pipeline` version `0.5.0-exp.1`
- Project refresh completed with `Mono: successfully reloaded assembly`
- Latest editor refresh showed `LogAssemblyErrors (0ms)`
- No current compile errors remained in the Unity Console
- Unity CLI discovered the live server on port 7800 and listed 191 registered commands, including
  the new `audit` and `audit_status` commands
- Core EditMode tests: 651 total, 649 passed, 0 failed, 2 skipped for version/package constraints
- Extension EditMode tests: 7 total, 7 passed, 0 failed
- `audit` returned the expected structured `unavailable` result because Project Auditor is not
  installed in this Unity 2022 project

Also verified with Unity-generated Bee response files through Roslyn `csc`:

- `Unity.Pipeline`
- `Unity.Pipeline.Editor`
- `Unity.Pipeline.CodeGen`
- `Unity.Pipeline.Tests.Runtime`
- `Unity.Pipeline.Tests.Editor`

Generated response files confirmed that:

- Runtime tests include `nunit.framework.dll` and `Newtonsoft.Json.dll`.
- Editor tests include `nunit.framework.dll`, `Newtonsoft.Json.dll`, and Roslyn DLL references.

## Maintenance notes

- If upgrading Unity back to Unity 6, compare this package against the upstream package before keeping
  these compatibility changes.
- If updating any DLL under `Runtime/Plugins/CodeAnalysis`, regenerate `CHECKSUMS`.
- If installing Input System in this project, re-check `RuntimeInputCommand.cs` and the test asmdefs.
- If adding test dependencies, update `precompiledReferences` because test asmdefs now use
  `overrideReferences: true`.
- Keep this document with the local package until the package officially supports Unity 2022.
