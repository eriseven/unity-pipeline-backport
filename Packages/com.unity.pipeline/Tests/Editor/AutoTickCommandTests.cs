using NUnit.Framework;
using Unity.Pipeline.Editor.Commands;
using UnityEditor;
using Unity.Pipeline.Editor.Commands.Profiling;
using System;

namespace Unity.Pipeline.Tests.Editor
{
    /// <summary>
    /// Tests for auto-tick's SessionState persistence across (simulated) domain reloads.
    /// The live editor's own server may already have auto-tick enabled, so SetUp/TearDown save and
    /// restore whatever state was live before each test instead of assuming it starts off.
    /// </summary>
    class AutoTickCommandTests
    {
        private bool m_PrevEnabled;
        private long m_PrevIntervalMs;
        private bool m_HadPersisted;
        private bool m_PrevPersistedEnabled;
        private long m_PrevPersistedIntervalMs;

        [SetUp]
        public void SetUp()
        {
            AutoTickCommand.SetTestRunInProgressForTests(() => false);
            m_PrevEnabled = AutoTickCommand.IsEnabled;
            m_PrevIntervalMs = AutoTickCommand.CurrentIntervalMs;
            m_HadPersisted = AutoTickCommand.TryGetPersistedSessionForTests(out m_PrevPersistedEnabled, out m_PrevPersistedIntervalMs);
            AutoTickCommand.EraseSessionForTests();
        }

        [TearDown]
        public void TearDown()
        {
            AutoTickCommand.SetTestRunInProgressForTests(null);
            // persist:false so this only restores the live in-memory state, not SessionState -
            // the persisted baseline (or lack thereof) is restored/erased separately below.
            CommandTest.Run<global::System.Object>(cmd => AutoTickCommand.SetAutoTick(cmd, m_PrevEnabled, (int)m_PrevIntervalMs, persist: false));

            if (m_HadPersisted)
                AutoTickCommand.SetPersistedSessionForTests(m_PrevPersistedEnabled, m_PrevPersistedIntervalMs);
            else
                AutoTickCommand.EraseSessionForTests();
        }

        [TestCase(false, false, false, false)]
        [TestCase(false, false, true, false)]
        [TestCase(false, true, false, true)]
        [TestCase(false, true, true, false)]
        [TestCase(true, false, false, true)]
        [TestCase(true, false, true, true)]
        [TestCase(true, true, false, true)]
        [TestCase(true, true, true, true)]
        public void DelayCalls_NativeOwnershipMatchesFocusAndPlayState(bool focused, bool playing, bool paused, bool nativeOwns)
        {
            Assert.AreEqual(nativeOwns, AutoTickCommand.IsEditorActive(focused, playing, paused));
        }

        // Synchronous tests isolate only the global callback list while exercising Unity's real
        // Internal_CallDelayFunctions. Restore other callers' work even when an assertion fails.
        private void WithIsolatedDelayCalls(Action<Action<long>> test)
        {
            var original = EditorApplication.delayCall;
            EditorApplication.delayCall = null;
            long now = 1000;
            try
            {
                CommandTest.Run<object>(cmd => AutoTickCommand.SetAutoTick(cmd, false, persist: false));
                CommandTest.Run<object>(cmd => AutoTickCommand.SetAutoTick(cmd, true, persist: false));
                AutoTickCommand.SetDelayCallClockForTests(() => now);
                AutoTickCommand.ExpireDelayCallFlushTimerForTests();
                test(value => now = value);
            }
            finally
            {
                EditorApplication.delayCall = original;
                AutoTickCommand.SetDelayCallClockForTests(null);
                AutoTickCommand.ExpireDelayCallFlushTimerForTests();
            }
        }

        [Test]
        public void BackgroundDelayCalls_ExecuteOnceAndRespect150Milliseconds()
        {
            WithIsolatedDelayCalls(setTime =>
            {
                var calls = 0;
                EditorApplication.delayCall += () => calls++;
                AutoTickCommand.Pump(false);
                Assert.AreEqual(1, calls, "Unity 2022 must bind and execute the real delayCall API.");
                AutoTickCommand.Pump(false);
                Assert.AreEqual(1, calls, "A consumed callback must not run twice.");
                EditorApplication.delayCall += () => calls++;
                setTime(1149);
                AutoTickCommand.Pump(false);
                Assert.AreEqual(1, calls);
                setTime(1150);
                AutoTickCommand.Pump(false);
                Assert.AreEqual(2, calls);
            });
        }

        [Test]
        public void BackgroundDelayCalls_NestedCallbackWaitsForNextFlush()
        {
            WithIsolatedDelayCalls(setTime =>
            {
                var calls = 0;
                EditorApplication.delayCall += () =>
                {
                    calls++;
                    EditorApplication.delayCall += () => calls++;
                };
                AutoTickCommand.Pump(false);
                Assert.AreEqual(1, calls);
                setTime(1150);
                AutoTickCommand.Pump(false);
                Assert.AreEqual(2, calls);
            });
        }

        [Test]
        public void ForegroundDelayCalls_RemainQueuedForNativeTick()
        {
            WithIsolatedDelayCalls(setTime =>
            {
                var calls = 0;
                EditorApplication.delayCall += () => calls++;
                AutoTickCommand.Pump(true);
                Assert.AreEqual(0, calls);
                AutoTickCommand.Pump(false);
                Assert.AreEqual(1, calls);
            });
        }

        [Test]
        public void DisabledAutoTick_DoesNotConsumeDelayedWork()
        {
            WithIsolatedDelayCalls(setTime =>
            {
                var calls = 0;
                EditorApplication.delayCall += () => calls++;
                CommandTest.Run<object>(cmd => AutoTickCommand.SetAutoTick(cmd, false, persist: false));
                AutoTickCommand.Pump(false);
                Assert.AreEqual(0, calls);
                CommandTest.Run<object>(cmd => AutoTickCommand.SetAutoTick(cmd, true, persist: false));
                AutoTickCommand.Pump(false);
                Assert.AreEqual(1, calls);
            });
        }

        [TestCase(false)]
        [TestCase(true)]
        public void RecordingAutoTick_RestoresPreviousChoice(bool alreadyOn)
        {
            Assert.IsTrue(AutoTickCommand.Set(alreadyOn, 42, false, out _));
            var recording = RecordingAutoTick.Acquire();
            try
            {
                Assert.IsTrue(AutoTickCommand.IsEnabled);
                Assert.AreEqual(alreadyOn ? 42 : AutoTickCommand.DefaultIntervalMs, AutoTickCommand.CurrentIntervalMs);
                Assert.IsFalse(AutoTickCommand.TryGetPersistedSessionForTests(out _, out _));
            }
            finally
            {
                recording.Restore();
            }
            Assert.AreEqual(alreadyOn, AutoTickCommand.IsEnabled);
        }

        [Test]
        public void Recording_OnlyNewFramesResetStallDeadline()
        {
            var arrival = new FrameArrival(10, 0);
            arrival.Observe(10, 20);
            Assert.IsTrue(arrival.IsStalled(30, 30));
            Assert.IsFalse(arrival.IsStalled(30, 0));
            arrival.Observe(11, 31);
            arrival.Observe(10, 50);
            Assert.IsFalse(arrival.IsStalled(60, 30));
            Assert.IsTrue(arrival.IsStalled(61, 30));
        }

        [TestCase(true, 5)]
        [TestCase(true, 250)]
        [TestCase(false, 40)]
        public void RestoreFromSession_AfterSimulatedReload_RestoresExactPriorState(bool enable, int intervalMs)
        {
            CommandTest.Run<global::System.Object>(cmd => AutoTickCommand.SetAutoTick(cmd, enable, intervalMs));

            // A domain reload clears the statics (and the update-loop subscription with them) but
            // leaves the SessionState copy this call just wrote intact.
            AutoTickCommand.ResetForTests();

            AutoTickCommand.RestoreFromSession();

            Assert.AreEqual(enable, AutoTickCommand.IsEnabled,
                "Restore must bring back the exact enabled state set via SetAutoTick, not the startup default.");
            if (enable)
            {
                Assert.AreEqual(intervalMs, AutoTickCommand.CurrentIntervalMs,
                    "Restore must bring back the exact interval set via SetAutoTick, not the default interval.");
            }
        }

        [Test]
        public void RestoreFromSession_NoPersistedChoice_DefaultsToOff()
        {
            AutoTickCommand.ResetForTests();
            AutoTickCommand.RestoreFromSession();
            Assert.IsFalse(AutoTickCommand.IsEnabled);
            Assert.IsFalse(AutoTickCommand.IsTicking);
        }

        [Test]
        public void TestRun_KeepsTickingWithoutEnablingAutoTick()
        {
            AutoTickCommand.ResetForTests();
            AutoTickCommand.SetTestRunInProgressForTests(() => true);
            AutoTickCommand.KeepTickingForTestRun();
            Assert.IsTrue(AutoTickCommand.IsTicking);
            Assert.IsFalse(AutoTickCommand.IsEnabled);
            Assert.AreEqual(AutoTickCommand.DefaultIntervalMs, AutoTickCommand.EffectiveIntervalMs);
            AutoTickCommand.SetTestRunInProgressForTests(() => false);
            AutoTickCommand.Pump(true);
            Assert.IsFalse(AutoTickCommand.IsTicking);
        }

        [Test]
        public void SetAutoTick_WithPersistFalse_RevertsToPriorPersistedBaselineAfterSimulatedReload()
        {
            // Establish a persisted baseline, as if the user had configured a normal auto-tick rate.
            CommandTest.Run<global::System.Object>(cmd => AutoTickCommand.SetAutoTick(cmd, true, 200));

            // A temporary, expensive override (interval_ms=0 pegs a CPU core) that must not overwrite
            // the baseline above.
            CommandTest.Run<global::System.Object>(cmd => AutoTickCommand.SetAutoTick(cmd, true, 0, persist: false));
            Assert.AreEqual(0, AutoTickCommand.CurrentIntervalMs, "The temporary override should still apply immediately.");

            AutoTickCommand.ResetForTests();
            AutoTickCommand.RestoreFromSession();

            Assert.AreEqual(200, AutoTickCommand.CurrentIntervalMs,
                "persist:false must not clobber the previously persisted baseline.");
        }

        [Test]
        public void SetAutoTick_WithPersistFalse_NoPriorBaseline_DoesNotSurviveSimulatedReload()
        {
            CommandTest.Run<global::System.Object>(cmd => AutoTickCommand.SetAutoTick(cmd, true, 0, persist: false));
            Assert.IsTrue(AutoTickCommand.IsEnabled);

            AutoTickCommand.ResetForTests();
            AutoTickCommand.RestoreFromSession();

            Assert.IsFalse(AutoTickCommand.IsEnabled,
                "With no persisted baseline, a session-only (persist:false) call must not survive a reload.");
        }
    }
}
