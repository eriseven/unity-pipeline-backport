using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using Unity.Pipeline.Commands;
using Unity.Pipeline.Editor;
using Unity.Pipeline.Editor.Authoring;
using Unity.Pipeline.Editor.Commands.Capture;
using Unity.Pipeline.Runtime.Commands;
using UnityEngine;

namespace Unity.Pipeline.Tests.Editor
{
    class Unity2022Pipeline010Tests
    {
        [Test]
        public async Task Eval_AwaitResumesOnUnityThread_WithRetainedRoslyn()
        {
            var result = await CodeEvalCommand.EvaluateAsync(
                "var thread = System.Threading.Thread.CurrentThread.ManagedThreadId; " +
                "await System.Threading.Tasks.Task.Yield(); " +
                "return thread == System.Threading.Thread.CurrentThread.ManagedThreadId && Application.isEditor;");
            Assert.IsTrue(result.Success, result.ErrorDetails);
            Assert.AreEqual(true, result.Result);
        }

        [Test]
        public async Task Eval_DryRunDoesNotExecute()
        {
            var result = await CodeEvalCommand.EvaluateAsync("throw new System.Exception(\"must not execute\");", dryRun: true);
            Assert.IsTrue(result.Success, result.ErrorDetails);
        }

        [Test]
        public async Task Eval_AutoImportsUnityNamespace()
        {
            var result = await CodeEvalCommand.EvaluateAsync("return typeof(NavMeshAgent).FullName;", autoImport: true);
            Assert.IsTrue(result.Success, result.ErrorDetails);
            Assert.AreEqual("UnityEngine.AI.NavMeshAgent", result.Result);
            CollectionAssert.Contains(result.AddedUsings, "UnityEngine.AI");
        }

        [Test]
        public async Task Eval_WaitHelperIsAvailable()
        {
            var result = await CodeEvalCommand.EvaluateAsync("await Wait.Until(() => Application.isEditor); return 42;");
            Assert.IsTrue(result.Success, result.ErrorDetails);
            Assert.AreEqual(42, result.Result);
        }

        [Test]
        public void CommandOutput_StreamsJsonRecords()
        {
            using var output = new StringWriter();
            var request = new CommandRequest("probe", new[] { "--format", "json" }, null, output, null)
                { FormatOutput = true };
            var result = new ResultWriter(request);
            result.WriteRecord(new { number = 1 });
            result.WriteRecord(new { number = 2 });
            var records = output.ToString().Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            Assert.AreEqual(2, records.Length);
            Assert.AreEqual(1, JObject.Parse(records[0])["number"].Value<int>());
            Assert.AreEqual(2, JObject.Parse(records[1])["number"].Value<int>());
        }

        [Test]
        public void CommandOutput_ExtractsGlobalOptionsAndPreservesArguments()
        {
            var rest = CommandRequest.ReadOptions(new[] { "--format", "tsv", "--fields", "name,path", "--code", "42" },
                out _, out _, out var format, out var fields);
            Assert.AreEqual(OutputFormat.Tsv, format);
            CollectionAssert.AreEqual(new[] { "name", "path" }, fields);
            CollectionAssert.AreEqual(new[] { "--code", "42" }, rest);
        }

        [Test]
        public void Capture_DefaultFallsBackToCameraWhenNoScreenFrame()
        {
            Assert.AreEqual("camera", CaptureCommands.ResolveGameViewSource(null, null, false, out var fallback));
            Assert.IsTrue(fallback);
            Assert.AreEqual("screen", CaptureCommands.ResolveGameViewSource("screen", null, false, out fallback));
            Assert.IsFalse(fallback);
        }

        [Test]
        public void Capture_FilePathsResolveFromProjectRoot()
        {
            Assert.AreEqual(Path.GetFullPath(Path.Combine(ProjectPaths.ProjectRoot, "Captures/probe.png")),
                Path.GetFullPath(ProjectPaths.ResolveFile("Captures/probe.png")));
        }

        [Test]
        public void EditorSettings_ArePerUserAndRetainLegacyRepushValue()
        {
            var settingsPath = (string)typeof(EditorPipelineConfig).GetMethod("GetAbsoluteSettingsPath",
                System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic).Invoke(null, null);
            StringAssert.Contains("/UserSettings/", settingsPath.Replace('\\', '/'));
            var config = ScriptableObject.CreateInstance<EditorPipelineConfig>();
            try
            {
                config.OverwriteFromJson("{\"m_HotReloadRepushOnConnect\":false}");
                Assert.IsFalse(config.MethodReloadRepushOnConnect);
            }
            finally { UnityEngine.Object.DestroyImmediate(config); }
        }

        [Test]
        public void NewCommands_AreDiscoveredOnUnity2022()
        {
            var names = CommandRegistry.DiscoverCommands().Select(c => c.FullName).ToArray();
            foreach (var command in new[] { "capture editor_window", "diagnostics profiler_record", "diagnostics memory_snapshot", "diagnostics recent_analytics" })
                CollectionAssert.Contains(names, command);
        }
    }
}
