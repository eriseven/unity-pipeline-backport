using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Unity.Pipeline.Commands;
using Unity.Pipeline.Editor.Commands.ProjectSettings;
using Unity.Pipeline.Editor.Commands.Scripts;
using Unity.Pipeline.Runtime.Commands;

namespace Unity.Pipeline.Tests.Editor
{
    /// <summary>
    /// Runs command bodies with a real CommandContext contract. Captures output separately from
    /// exit codes and logs; this helper is test-only and does not recreate the old wire envelope.
    /// Run asserts successful commands; Capture supports tests that deliberately exercise failures.
    /// </summary>
    static class CommandTest
    {
        internal static string ReloadSourceRoot
        {
            get
            {
                var path = Path.GetFullPath("Packages/com.unity.pipeline/Tests/ReloadSources~");
                Directory.CreateDirectory(path);
                return path;
            }
        }
        internal sealed class Capture : ICommandHost
        {
            public ExitCode Code;
            public object Value;
            public readonly List<object> Records = new List<object>();
            public readonly List<string> Messages = new List<string>();
            public bool Success => Code == ExitCode.Success;
            public string Message => string.Join("\n", Messages);
            public string Error => Message;
            public string ErrorDetails => Message;
            public IReadOnlyList<string> Arguments => Array.Empty<string>();
            public CancellationToken CancellationToken => CancellationToken.None;
            public void WriteResult(object value) { Value = value; }
            public void WriteRecord(object value) { Records.Add(value); }
            public void Log(CommandLogLevel level, string message) { Messages.Add(message); }
            public TextWriter Writer(CommandStream stream) => TextWriter.Null;
            public void Write(CommandStream stream, ReadOnlySpan<byte> data) { throw new NotSupportedException("Use protocol tests for binary IO"); }
            public ValueTask<string> ReadLineAsync() => new ValueTask<string>((string)null);
            public ValueTask<int> ReadAsync(Memory<byte> buffer) => new ValueTask<int>(0);
        }
        public static Capture Invoke(Func<CommandContext, ExitCode> action)
        {
            var capture = new Capture();
            capture.Code = action(new CommandContext(capture));
            return capture;
        }
        public static async Task<Capture> InvokeAsync(Func<CommandContext, Task<ExitCode>> action)
        {
            var capture = new Capture();
            capture.Code = await action(new CommandContext(capture));
            return capture;
        }
        static T Value<T>(Capture c)
        {
            if (!c.Success)
            {
                if (c.Code == ExitCode.InvalidUsage) throw new ArgumentException(c.Message);
                throw new InvalidOperationException(c.Message);
            }
            if (typeof(T) == typeof(string) && c.Value == null) return (T)(object)c.Message;
            if (c.Value is T value) return value;
            if (c.Records.Count > 0) return JArray.FromObject(c.Records).ToObject<T>();
            return c.Value == null ? default : JToken.FromObject(c.Value).ToObject<T>();
        }
        public static T Run<T>(Func<CommandContext, ExitCode> action) => Value<T>(Invoke(action));
        public static async Task<T> RunAsync<T>(Func<CommandContext, Task<ExitCode>> action) => Value<T>(await InvokeAsync(action));
        public static List<T> Records<T>(Func<CommandContext, ExitCode> action)
        {
            var c=Invoke(action);
            if (!c.Success) Value<object>(c);
            return c.Records.Cast<T>().ToList();
        }
        public static async Task<List<T>> RecordsAsync<T>(Func<CommandContext, Task<ExitCode>> action)
        {
            var c = await InvokeAsync(action);
            if (!c.Success) Value<object>(c);
            return c.Records.Cast<T>().ToList();
        }
        internal sealed class SettingsCapture : ProjectSettingsResponse
        {
            public Capture Capture;
            public bool Success => Capture.Success;
            public string Message => Capture.Message;
            public string Error => Capture.Error;
        }
        public static SettingsCapture Settings(Func<CommandContext, ExitCode> action)
        {
            var c=Invoke(action);
            var result=c.Value == null ? new SettingsCapture() : JToken.FromObject(c.Value).ToObject<SettingsCapture>();
            result.Capture=c;
            return result;
        }
        internal sealed class ScriptCapture : RunScriptResult
        {
            public Capture Capture;
            public bool Success => Capture.Success;
            public string Message => Capture.Message;
            public string Error => Capture.Error;
            public string ErrorDetails => Capture.ErrorDetails;
        }
        public static async Task<ScriptCapture> ScriptAsync(Func<CommandContext, Task<ExitCode>> action)
        {
            var c=await InvokeAsync(action);
            var value=c.Value as RunScriptResult;
            return new ScriptCapture { Capture=c, Result=value?.Result, AssemblyName=value?.AssemblyName,
                CompileMs=value?.CompileMs ?? 0, ExecuteMs=value?.ExecuteMs ?? 0,
                Diagnostics=value?.Diagnostics ?? new List<Unity.Pipeline.Models.DiagnosticInfo>() };
        }
        internal sealed class ReloadCapture : MethodReloadResult
        {
            public Capture Capture;
            public bool Success => Capture.Success;
            public string Message => Capture.Message;
            public string Error => Capture.Error;
            public string ErrorDetails => Capture.ErrorDetails;
        }
        public static ReloadCapture Reload(Func<CommandContext, ExitCode> action)
        {
            var c=Invoke(action); var value=c.Value as MethodReloadResult;
            return new ReloadCapture { Capture=c, AssemblyName=value?.AssemblyName, Items=value?.Items ?? new List<string>() };
        }
    }
}
