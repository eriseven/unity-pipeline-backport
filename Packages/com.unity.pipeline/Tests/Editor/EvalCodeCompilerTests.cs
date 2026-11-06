using NUnit.Framework;
using Unity.Pipeline.Compilation;

namespace Unity.Pipeline.Tests.Editor
{
    /// <summary>
    /// Tests for EvalCodeCompiler's synchronous main-thread compilation/execution.
    /// eval is a MainThreadRequired command, so the server marshals to the main thread before
    /// invoking; the compiler runs synchronously on the caller (no background/dispatcher path).
    /// </summary>
    class EvalCodeCompilerTests
    {
        [Test]
        public async System.Threading.Tasks.Task CompileAndExecuteAsync_ReturnsValue()
        {
            var result = await EvalCodeCompiler.CompileAndExecuteAsync("return 42;", null);

            Assert.IsTrue(result.Success, $"Should succeed. Error: {result.Error}");
            Assert.AreEqual(42, result.Result, "Should return the evaluated value");
        }

        [Test]
        public async System.Threading.Tasks.Task CompileAndExecuteAsync_AccessesUnityApi()
        {
            var result = await EvalCodeCompiler.CompileAndExecuteAsync("return Application.unityVersion;", null);

            Assert.IsTrue(result.Success, $"Unity API access should work. Error: {result.Error}");
            Assert.IsInstanceOf<string>(result.Result, "Unity version should be a string");
            Assert.IsNotEmpty((string)result.Result, "Unity version should not be empty");
        }

        [Test]
        public async System.Threading.Tasks.Task CompileAndExecuteAsync_CompilationError_ReturnsDiagnostics()
        {
            var result = await EvalCodeCompiler.CompileAndExecuteAsync("return 2 +;", null);

            Assert.IsFalse(result.Success, "Invalid syntax should fail");
            Assert.AreEqual("Compilation Failed", result.Error, "Should report a compilation error");
            Assert.IsNotNull(result.Diagnostics, "Should have diagnostics");
            Assert.Greater(result.Diagnostics.Count, 0, "Should include compilation diagnostics");
        }
    }
}
