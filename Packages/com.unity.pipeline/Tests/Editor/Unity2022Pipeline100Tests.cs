using System;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using Unity.Pipeline.Commands;
using Unity.Pipeline.Editor.Commands;
using Unity.Pipeline.Runtime.Commands;

namespace Unity.Pipeline.Tests.Editor
{
    class Unity2022Pipeline100Tests
    {
        [Test]
        public void PackageVersion_MatchesInstalledManifest()
        {
            var package = UnityEditor.PackageManager.PackageInfo.FindForAssembly(typeof(PipelinePackageVersion).Assembly);
            Assert.IsNotNull(package);
            var manifest = JObject.Parse(System.IO.File.ReadAllText(System.IO.Path.Combine(package.resolvedPath, "package.json")));
            Assert.AreEqual("com.unity.pipeline", (string)manifest["name"]);
            Assert.AreEqual((string)manifest["version"], PipelinePackageVersion.Current);
        }

        [Test]
        public void SkillInfo_PackageContainsUpstreamSkill()
        {
            var package = UnityEditor.PackageManager.PackageInfo.FindForAssembly(typeof(SkillInfoCommand).Assembly);
            Assert.IsNotNull(package);
            var skill = System.IO.Path.Combine(package.resolvedPath, SkillInfoCommand.BundledSkillPath);
            Assert.IsTrue(System.IO.File.Exists(skill), skill);
            StringAssert.Contains("name: unity-pipeline", System.IO.File.ReadAllText(skill));
        }

        [Test]
        public void SkillInfo_NoStandaloneFiles_RecommendsOfficialPlugin()
        {
            var emptyRoot = System.IO.Path.Combine(System.IO.Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            var info = SkillInfoCommand.Describe(emptyRoot, null, emptyRoot);
            Assert.IsFalse(info.Installed);
            Assert.IsEmpty(info.Locations);
            StringAssert.Contains("Unity-Technologies/unity-agent-plugin#install", info.Message);
            var text = SkillInfoCommand.HumanText(info);
            StringAssert.Contains(".claude/skills/unity-pipeline/SKILL.md", text);
            StringAssert.Contains("only standalone client installations", text);
            StringAssert.Contains("using-unity", text);
            StringAssert.DoesNotContain("unity pipeline install", text);
        }

        [Test]
        public void Eval_ViaClient_ReturnsScalarWithoutLegacyEnvelope()
        {
            using var server = new PipelineTestServer();
            var response = server.Execute("script eval", new { code = "return 42;" });
            Assert.IsTrue(response.IsSuccess, response.RawResponse);
            Assert.AreEqual(JTokenType.Integer, response.JsonResponse["result"].Type);
            Assert.AreEqual(42, response.JsonResponse["result"].Value<int>());
        }

        [Test]
        public async Task Eval_DiagnosticsUseLogAndFailedExit()
        {
            var captured = await CommandTest.InvokeAsync(cmd => CodeEvalCommand.Eval(cmd, "return DoesNotExist;"));
            Assert.AreEqual(ExitCode.Failed, captured.Code);
            Assert.IsNull(captured.Value);
            StringAssert.Contains("COMPILATION_ERROR", captured.Error);
            StringAssert.Contains("CS0103", captured.Error);
        }

        [Test]
        public async Task Eval_DryRunProducesNoValueOrSideEffect()
        {
            var captured = await CommandTest.InvokeAsync(cmd => CodeEvalCommand.Eval(cmd, "throw new Exception();", dryRun: true));
            Assert.AreEqual(ExitCode.Success, captured.Code);
            Assert.IsNull(captured.Value);
        }

        [Test]
        public void Catalog_DeclaresEffectsWithoutContextParameter()
        {
            var commands = CommandRegistry.DiscoverCommands().ToArray();
            var status = commands.Single(c => c.FullName == "editor status");
            Assert.AreEqual(CommandEffect.ReadOnly, status.Effect);
            Assert.IsEmpty(status.Parameters);
            Assert.AreEqual(CommandEffect.Destructive, commands.Single(c => c.FullName == "script eval").Effect);
            Assert.AreEqual(CommandEffect.Additive, commands.Single(c => c.FullName == "gameobject create").Effect);
        }

        [Test]
        public void Context_ReturnsFailureSeparatelyFromOutput()
        {
            var capture = CommandTest.Invoke(cmd => { cmd.Log.Error("expected failure"); return ExitCode.InvalidUsage; });
            Assert.AreEqual(ExitCode.InvalidUsage, capture.Code);
            Assert.IsNull(capture.Value);
            StringAssert.Contains("expected failure", capture.Error);
        }

        [Test]
        public void TestStatus_InvalidDetailIsRejected()
        {
            var capture = CommandTest.Invoke(cmd => TestCommands.Status(cmd, "invalid"));
            Assert.AreEqual(ExitCode.InvalidUsage, capture.Code);
            Assert.IsNull(capture.Value);
            StringAssert.Contains("detail", capture.Error);
        }

        [Test]
        public void ScenePreview_Unity6ApisAreExcludedFromUnity2022()
        {
            Assert.IsFalse(AppDomain.CurrentDomain.GetAssemblies().Any(a =>
                a.GetType("Unity.Pipeline.ScenePreview.ContentArchiveLoader", false) != null));
            Assert.IsNull(typeof(Unity.Pipeline.Editor.EditorPipelineConfig).Assembly.GetType(
                "Unity.Pipeline.Editor.Previews.PreviewSceneArtifactImporter", false));
        }

        [Test]
        public void RetiredEvalFile_IsAbsent()
        {
            Assert.IsFalse(CommandRegistry.DiscoverCommands().Any(c => c.FullName == "script eval_file"));
        }
    }
}
