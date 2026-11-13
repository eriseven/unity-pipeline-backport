using System.Text.RegularExpressions;
using NUnit.Framework;
using Unity.Pipeline.Runtime.Commands;
using Unity.Pipeline.Tests;
using UnityEngine;
using UnityEngine.TestTools;

namespace Unity.Pipeline.Tests.Editor
{
    /// <summary>
    /// Tests for the log command (RuntimeLogCommand), exercised directly and via PipelineClient.
    /// </summary>
    class RuntimeLogCommandTests
    {
        #region Direct

        [Test]
        public void LogMessage_InfoLevel_LogsAndReturns()
        {
            var result = CommandTest.Invoke(cmd => RuntimeLogCommand.Write(cmd, "info msg", "info"));
            Assert.IsTrue(result.Success);
            Assert.AreEqual("info", (string)Newtonsoft.Json.Linq.JObject.FromObject(result.Value)["level"]);
            LogAssert.Expect(LogType.Log, new Regex(".*info msg.*"));
        }

        [Test]
        public void LogMessage_WarningLevel_LogsAndReturns()
        {
            var result = CommandTest.Invoke(cmd => RuntimeLogCommand.Write(cmd, "warn msg", "warning"));
            Assert.IsTrue(result.Success);
            Assert.AreEqual("warning", (string)Newtonsoft.Json.Linq.JObject.FromObject(result.Value)["level"]);
            LogAssert.Expect(LogType.Warning, new Regex(".*warn msg.*"));
        }

        [Test]
        public void LogMessage_ErrorLevel_LogsAndReturns()
        {
            var result = CommandTest.Invoke(cmd => RuntimeLogCommand.Write(cmd, "err msg", "error"));
            Assert.IsTrue(result.Success);
            Assert.AreEqual("error", (string)Newtonsoft.Json.Linq.JObject.FromObject(result.Value)["level"]);
            LogAssert.Expect(LogType.Error, new Regex(".*err msg.*"));
        }

        [Test]
        public void LogMessage_InvalidLevel_DefaultsToInfo()
        {
            var result = CommandTest.Invoke(cmd => RuntimeLogCommand.Write(cmd, "default msg", "bogus"));
            Assert.IsTrue(result.Success);
            Assert.AreEqual("info", (string)Newtonsoft.Json.Linq.JObject.FromObject(result.Value)["level"]);
            LogAssert.Expect(LogType.Warning, new Regex(".*Unknown log level.*"));
            LogAssert.Expect(LogType.Log, new Regex(".*default msg.*"));
        }

        [Test]
        public void LogMessage_EmptyMessage_ReturnsError()
        {
            var result = CommandTest.Invoke(cmd => RuntimeLogCommand.Write(cmd, "", "info"));
            Assert.IsFalse(result.Success);
            StringAssert.Contains("cannot be empty", result.Error);
        }

        #endregion

        #region ViaClient

        [Test]
        public void Log_ViaClient_Succeeds()
        {
            using (var server = new PipelineTestServer())
            {
                var response = server.Execute("console write", new { message = "http log msg", level = "info" });
                Assert.IsTrue(response.IsSuccess, $"log should succeed: {response.Error}");
                LogAssert.Expect(LogType.Log, new Regex(".*http log msg.*"));
            }
        }

        #endregion
    }
}
