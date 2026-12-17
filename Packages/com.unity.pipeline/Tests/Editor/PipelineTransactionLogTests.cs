using System;
using System.IO;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using Unity.Pipeline.Editor;

namespace Unity.Pipeline.Tests.Editor
{
    /// <summary>
    /// Tests for <see cref="PipelineTransactionLog"/>: the JSON Lines command log and its
    /// session rotation. Exercises the directory-parameterized seams against an isolated temp
    /// directory so the real project Logs folder and the global SessionState gate are untouched.
    /// </summary>
    class PipelineTransactionLogTests
    {
        private string m_LogsDir;

        private string LogPath => Path.Combine(m_LogsDir, "pipeline.log");
        private string OldLogPath => Path.Combine(m_LogsDir, "pipeline_old.log");

        [SetUp]
        public void SetUp()
        {
            m_LogsDir = Path.Combine(Path.GetTempPath(), "PipelineTxnLogTest_" + Guid.NewGuid().ToString("N")[..8]);
            Directory.CreateDirectory(m_LogsDir);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(m_LogsDir))
            {
                try { Directory.Delete(m_LogsDir, true); }
                catch { /* Ignore cleanup failures */ }
            }
        }

        [Test]
        public void Append_WritesTimestampedCommandAndOmitsUnsetFields()
        {
            var entry = new CommandLogEntry { Command = "ping", Success = true };
            PipelineTransactionLog.Append(m_LogsDir, entry);
            var line = JObject.Parse(File.ReadAllText(LogPath));
            Assert.AreEqual("ping", (string)line["command"]);
            Assert.IsTrue((bool)line["success"]);
            Assert.IsNull(line["error"]);
            Assert.AreEqual(JTokenType.Date, line["time"].Type);
        }

        [Test]
        public void Append_StoresParametersAsEmbeddedJson()
        {
            var parameters = new JObject { ["mode"] = "editor" };
            PipelineTransactionLog.Append(m_LogsDir, new CommandLogEntry { Parameters = parameters });
            Assert.IsTrue(JToken.DeepEquals(parameters, JObject.Parse(File.ReadAllText(LogPath))["parameters"]));
        }

        [Test]
        public void Append_MultilineOutputStaysOnOneLine()
        {
            const string output = "first\nsecond";
            PipelineTransactionLog.Append(m_LogsDir, new CommandLogEntry { Output = output });
            var lines = File.ReadAllLines(LogPath);
            Assert.AreEqual(1, lines.Length);
            Assert.AreEqual(output, (string)JObject.Parse(lines[0])["output"]);
        }

        [Test]
        public void Append_RotatesLegacyArrayBeforeFirstEntry()
        {
            File.WriteAllText(LogPath, "[{}]");
            PipelineTransactionLog.Append(m_LogsDir, new CommandLogEntry { Command = "ping" });
            Assert.AreEqual("[{}]", File.ReadAllText(OldLogPath));
            Assert.AreEqual("ping", (string)JObject.Parse(File.ReadAllText(LogPath))["command"]);
        }

        [Test]
        public void Append_Accumulates_PreservingOrder()
        {
            for (int i = 1; i <= 3; i++)
                PipelineTransactionLog.Append(m_LogsDir, new CommandLogEntry { CommandId = i });
            var lines = File.ReadAllLines(LogPath);
            Assert.AreEqual(3, lines.Length);
            for (int i = 0; i < lines.Length; i++)
                Assert.AreEqual(i + 1, (int)JObject.Parse(lines[i])["commandId"]);
        }

        [Test]
        public void Rotate_ExistingLog_MovedToOldLog_AndFreshStart()
        {
            PipelineTransactionLog.Append(m_LogsDir, new CommandLogEntry { CommandId = 1 });
            PipelineTransactionLog.Rotate(m_LogsDir);
            Assert.IsFalse(File.Exists(LogPath));
            Assert.AreEqual(1, (int)JObject.Parse(File.ReadAllText(OldLogPath))["commandId"]);
        }

        [Test]
        public void Rotate_ReplacesPreviousOldLog()
        {
            PipelineTransactionLog.Append(m_LogsDir, new CommandLogEntry { Command = "A" });
            PipelineTransactionLog.Rotate(m_LogsDir);
            PipelineTransactionLog.Append(m_LogsDir, new CommandLogEntry { Command = "B" });
            PipelineTransactionLog.Append(m_LogsDir, new CommandLogEntry { Command = "B" });
            PipelineTransactionLog.Rotate(m_LogsDir);
            var lines = File.ReadAllLines(OldLogPath);
            Assert.AreEqual(2, lines.Length);
            Assert.AreEqual("B", (string)JObject.Parse(lines[0])["command"]);
        }

        [Test]
        public void Rotate_NoExistingLog_IsNoOp()
        {
            Assert.DoesNotThrow(() => PipelineTransactionLog.Rotate(m_LogsDir));
            Assert.IsFalse(File.Exists(LogPath));
            Assert.IsFalse(File.Exists(OldLogPath));
        }
    }
}
