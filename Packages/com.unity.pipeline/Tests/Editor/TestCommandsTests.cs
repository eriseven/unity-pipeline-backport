using System.Collections;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using Unity.Pipeline.Commands;
using Unity.Pipeline.Editor;
using Unity.Pipeline.Editor.Commands;
using UnityEngine;
using UnityEngine.TestTools;

namespace Unity.Pipeline.Tests.Editor
{
    /// <summary>
    /// Tests for the test commands (run_tests, test_status, cancel_tests): input validation and
    /// registration/discovery. Does not execute a real test run (that would be self-referential).
    /// </summary>
    class TestCommandsTests
    {
        [SetUp]
        public void SetUp()
        {
            CommandRegistry.SetDiscovery(new TypeCacheCommandDiscovery());
        }

        #region Behavior

        [Test]
        public async Task RunTests_InvalidMode_ReturnsError()
        {
            // RunTests returns a structured failure (Success=false + Error) rather than throwing,
            // so the client receives the full response.
            var result = await CommandTest.InvokeAsync(cmd => TestCommands.Run(cmd, mode: "invalid_mode"));
            Assert.IsFalse(result.Success, "Invalid mode should fail");
            Assert.IsTrue(result.Error.Contains("Invalid mode"), $"Error should mention invalid mode: {result.Error}");
        }

        [Test]
        public async Task RunTests_InvalidFilterType_ReturnsError()
        {
            var result = await CommandTest.InvokeAsync(cmd => TestCommands.Run(cmd, filter: "x", filterType: (Unity.Pipeline.Editor.Testing.TestFilterType)999));
            Assert.IsFalse(result.Success, "Invalid filterType should fail");
            Assert.IsTrue(result.Error.Contains("Invalid filter-type"), $"Error should mention invalid filterType: {result.Error}");
        }

        [Test]
        public void GetTestStatus_ReturnsJsonWithStatus()
        {
            var status = CommandTest.Run<global::Newtonsoft.Json.Linq.JToken>(cmd => TestCommands.Status(cmd));
            Assert.IsNotNull(status);
            Assert.IsNotNull(status["status"]);
        }

        #endregion

        #region list_tests

        [UnityTest]
        public IEnumerator ListTests_Editor_ReturnsTestsWithoutRunning()
        {
            var task = CommandTest.RecordsAsync<global::Unity.Pipeline.Editor.Commands.TestListItem>(cmd => TestCommands.List(cmd, "editor"));
            yield return new WaitUntil(() => task.IsCompleted);

            Assert.IsNull(task.Exception, task.Exception?.ToString());
            var response = task.Result;

            Assert.Greater(response.Count, 0, "Should list at least one EditMode test");
            Assert.IsTrue(response.All(t => t.Mode == "EditMode"), "Editor mode should only list EditMode tests");
            Assert.IsTrue(response.All(t => !string.IsNullOrEmpty(t.FullName)), "Every entry should have a full name");

            // This very test class is an EditMode test, so it must appear in the listing.
            Assert.IsTrue(response.Any(t => t.FullName.Contains("TestCommandsTests")),
                "Listing should include this test class");
        }

        [UnityTest]
        public IEnumerator ListTests_All_IsSupersetOfEditorAndIncludesEditMode()
        {
            var editorTask = CommandTest.RecordsAsync<global::Unity.Pipeline.Editor.Commands.TestListItem>(cmd => TestCommands.List(cmd, "editor"));
            yield return new WaitUntil(() => editorTask.IsCompleted);

            var allTask = CommandTest.RecordsAsync<global::Unity.Pipeline.Editor.Commands.TestListItem>(cmd => TestCommands.List(cmd, "all"));
            yield return new WaitUntil(() => allTask.IsCompleted);

            Assert.IsNull(allTask.Exception, allTask.Exception?.ToString());
            var all = allTask.Result;

            Assert.GreaterOrEqual(all.Count, editorTask.Result.Count, "'all' should include at least the EditMode tests");
            Assert.IsTrue(all.Any(t => t.Mode == "EditMode"), "'all' should include EditMode tests");
        }

        [UnityTest]
        public IEnumerator ListTests_InvalidMode_ReturnsError()
        {
            var task = CommandTest.InvokeAsync(cmd => TestCommands.List(cmd, "bogus"));
            yield return new WaitUntil(() => task.IsCompleted);

            var response = task.Result;
            Assert.IsFalse(response.Success);
            Assert.IsNotNull(response.Error);
            Assert.AreEqual(0, response.Records.Count);
        }

        #endregion

        #region Registration

        [Test]
        public void TestCommands_AreDiscovered_WithCorrectThreadingFlags()
        {
            var cmds = CommandRegistry.DiscoverCommands();

            var run = cmds.FirstOrDefault(c => c.FullName == "test run");
            var status = cmds.FirstOrDefault(c => c.FullName == "test status");
            var cancel = cmds.FirstOrDefault(c => c.FullName == "test cancel");
            var list = cmds.FirstOrDefault(c => c.FullName == "test list");

            Assert.IsNotNull(run, "run_tests should be discovered");
            Assert.IsTrue(run.MainThreadRequired, "run_tests requires main thread");
            Assert.IsNotNull(status, "test_status should be discovered");
            Assert.IsFalse(status.MainThreadRequired, "test_status does not require main thread");
            Assert.IsNotNull(cancel, "cancel_tests should be discovered");
            Assert.IsTrue(cancel.MainThreadRequired, "cancel_tests requires main thread");
            Assert.IsNotNull(list, "list_tests should be discovered");
            Assert.IsTrue(list.MainThreadRequired, "list_tests requires main thread");
        }

        [Test]
        public void RunTests_HasExpectedParametersAndDefaults()
        {
            var run = CommandRegistry.DiscoverCommands().FirstOrDefault(c => c.FullName == "test run");
            Assert.IsNotNull(run);

            var names = run.Parameters.Select(p => p.Name).ToList();
            foreach (var n in new[] { "mode", "filter", "filter-type", "include-explicit", "async-tests", "timeout" })
                Assert.Contains(n, names, $"run_tests should have '{n}' parameter");

            Assert.AreEqual("editor", run.Parameters.First(p => p.Name == "mode").DefaultValue);
            Assert.AreEqual(600, run.Parameters.First(p => p.Name == "timeout").DefaultValue);
        }

        #endregion
    }
}
