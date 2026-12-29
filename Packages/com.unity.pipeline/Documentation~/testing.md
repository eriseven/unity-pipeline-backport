---
uid: testing
---
# Tests architecture

How the package's tests exercise commands. There are two complementary styles — **ViaClient** (over real HTTP, end-to-end) and **CommandDirect** (calling the static command method straight) — backed by a small set of shared test helpers.

## Run the backport tests

Use the repository's embedded package in an isolated Unity 2022.3 checkout. Save scenes, exit Prefab Mode and run from the root with Unity CLI 1.4.0.

```sh
unity command console status
unity command test run --mode editor --filter Unity2022Pipeline --async-tests true --wait
unity command test run --mode playmode --filter Unity.Pipeline --async-tests true --wait
unity command console status
```

The first filter selects the port regression tests. Use `Unity.Pipeline` in EditMode for the broader suite. Check the test summary and the native Console counts. The Console recovery test deliberately logs an error. This project pins Test Framework 1.4.6. The package itself leaves that dependency to the consumer.

## Test helpers in this repository

- Use `PipelineTestServer.Execute` for the HTTP path. Check `IsSuccess` and `JsonResponse` to test serialized types and command errors. See [BatchCommandTests](../Tests/Editor/Batch/BatchCommandTests.cs).
- Use `CommandTest.Invoke` or `InvokeAsync` for a handler. Inspect the exit code, value and error separately. Use `CommandTest.Settings` to verify dry runs without saving project settings. See [ProjectSettingsCommandTests](../Tests/Editor/ProjectSettingsCommandTests.cs).
- Keep test sessions isolated from live Editor authentication. Restore the scene, Play Mode settings and temporary assets after each run.

For the current CLI options, see [build and test commands](commands/build-and-compilation.md).
