using System.Collections;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Unity.Pipeline.Commands;
using Object = UnityEngine.Object;
using System.Threading.Tasks;
using NUnit.Framework;
using Unity.Pipeline.Runtime.Commands;
using Unity.Pipeline.Security;
using UnityEngine;
using UnityEngine.TestTools;

namespace Unity.Pipeline.Tests.Runtime
{
    /// <summary>
    /// Thin PlayMode smoke suite for paths that genuinely require a running player:
    /// the autoStart lifecycle (MonoBehaviour Start) and quit (DontDestroyOnLoad, play-mode only).
    /// General command behavior is covered by the EditMode *CommandTests — this only covers
    /// play-mode-only paths and one end-to-end server check.
    /// </summary>
    class RuntimeServerPlayModeSmokeTests
    {
        [UnityTest]
        public IEnumerator AutoStart_StartsServer_AndServesRequest()
        {
            var config = ScriptableObject.CreateInstance<Unity.Pipeline.Config.RuntimePipelineConfig>();

            config.autoStart = true;

            var go = new GameObject("SmokeRuntimeDriver");
            var driver = go.AddComponent<RuntimePipelineDriver>();
            driver.Initialize(config, null);

            // Start() -> autoStart -> StartServer runs on the next frame (MonoBehaviour lifecycle), not synchronously here.
            float t = 0f;
            while (!driver.IsServerRunning && t < 5f) { t += Time.unscaledDeltaTime; yield return null; }
            Assert.IsTrue(driver.IsServerRunning, "autoStart should start the runtime server");

            var serve = ServeStatus(driver.ActualPort, SecurityTokenManager.GetOrCreateToken());
            while (!serve.IsCompleted) yield return null;
            Assert.IsTrue(serve.Result, "runtime server should serve a runtime_status request");

            driver.StopServer();
            Object.Destroy(go);
            Object.Destroy(config);
        }

        static async Task<bool> ServeStatus(int port, string token)
        {
            using (var client = new PipelineClient($"http://127.0.0.1:{port}", token))
            {
                var response = await client.ExecuteCommandAsync("runtime status", null);
                return response.IsSuccess;
            }
        }

        [Test]
        public void Quit_SchedulesQuit()
        {
#if UNITY_EDITOR
            // 0.10 routes runtime quit through EditorQuit. It must refuse to discard Play Mode
            // implicitly, rather than terminating the Editor that hosts this test run.
            var error = Assert.Throws<System.InvalidOperationException>(() => RuntimeApplicationCommand.Quit(new CommandContext(new QuitCommandHost()), 0));
            StringAssert.Contains("Play Mode", error.Message);
            Assert.IsTrue(Application.isPlaying);
#else
            // QuitApplication uses DontDestroyOnLoad, which is play-mode only. Application.Quit is a
            // no-op in the editor, but destroy the scheduler anyway so nothing lingers.
            var host = new QuitCommandHost();
            var result = RuntimeApplicationCommand.Quit(new CommandContext(host), 0);
            Assert.AreEqual(ExitCode.Success, result);
            StringAssert.Contains("quit scheduled", host.Message);

            foreach (var go in PipelineUtils.FindObjectsByType<GameObject>())
            {
                if (go.name.Contains("QuitScheduler")) { Object.Destroy(go); break; }
            }
#endif
        }
        sealed class QuitCommandHost : ICommandHost
        {
            public string Message;
            public IReadOnlyList<string> Arguments => Array.Empty<string>();
            public CancellationToken CancellationToken => CancellationToken.None;
            public void WriteResult(object value) { }
            public void WriteRecord(object value) { }
            public void Log(CommandLogLevel level, string message) => Message = message;
            public TextWriter Writer(CommandStream stream) => TextWriter.Null;
            public void Write(CommandStream stream, ReadOnlySpan<byte> data) => throw new NotSupportedException();
            public ValueTask<string> ReadLineAsync() => new ValueTask<string>((string)null);
            public ValueTask<int> ReadAsync(Memory<byte> buffer) => new ValueTask<int>(0);
        }
    }
}
