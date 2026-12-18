# Profiler capture analysis

**English** · [简体中文](#简体中文)

> On Unity 2022.3.62f3 a native recording stalled and stopping it hung the Editor. Save work first. If you already have a `.data` capture, start with `profiler_session`. See [compatibility notes](../../../Documentation~/unity-2022-compatibility.md).

`diagnostics profiler_*` commands that record a Unity Profiler capture (`.data`) and analyze it:
find slow frames, trace them to the responsible code, and read GPU time, counters and allocations.
Parameters and return shapes: [profiling-and-memory.md](../../../Documentation~/commands/profiling-and-memory.md).
For an agent workflow, find `analyze-profiler-captures` through `using-unity` in the [Unity agent plugin](https://github.com/Unity-Technologies/unity-agent-plugin#install).

## Lifecycle

```mermaid
flowchart LR
    R[profiler_record] -->|.data file| S["profiler_session<br/>--capture --confirm"]
    X[existing .data] --> S
    S -->|sessionId| A[analysis commands]
    A --> C[profiler_close]
```

`profiler_session` replaces the Editor's Profiler history, so it needs `--confirm`
(`--dry-run` previews). Reopening an open capture returns the same session and loads nothing.

## Finding the cause

```mermaid
flowchart TD
    SUM["profiler_summary<br/>slow frames, spikes"] -->|frame| FR["profiler_frame<br/>hotPaths, topSelf, topGc"]
    SUM -->|whole range| MK["profiler_markers<br/>heaviest, heaviestGc"]
    FR -->|sampleId| SA["profiler_sample<br/>children, objects, callstacks"]
    MK -->|sampleId| SA
    SA -->|"--callstacks"| GC[GC allocation call stacks]
    SA -->|"--related-thread"| OV[overlapping samples on another thread]
```

## GPU and counters

```mermaid
flowchart LR
    SUM[profiler_summary] --> FG["profiler_frame --domain gpu"]
    SUM --> MG["profiler_markers --domain gpu"]
    SUM --> CT["profiler_counters<br/>GC, active time, ..."]
```

GPU commands need a capture recorded with `profiler_record --areas GPU`.

## Commands

| Command | Use it to |
|---|---|
| `profiler_targets`, `profiler_connect` | Choose what to record: this Editor or a development Player. |
| `profiler_record`, `_status`, `_stop` | Record frames to a `.data` file. |
| `profiler_session`, `profiler_close` | Open a capture for analysis; release it. |
| `profiler_summary` | Rank frames, list spikes, and say CPU, GPU or GC bound. |
| `profiler_frame` | Hot paths and top markers of one frame. |
| `profiler_markers` | Aggregate markers over a frame range. |
| `profiler_sample` | Drill into one sample: children, Unity objects, callstacks. |
| `profiler_counters` | Counter statistics over a frame range. |

Maintainers can consult [AGENTS.md](AGENTS.md).

## 简体中文

通过 `unity command diagnostics` 查看可用的 Profiler 命令。Unity 2022.3.62f3 曾在录制零帧后停止时卡住，尝试前请保存工作。已有 `.data` 文件时可以直接开始分析。

1. 用 `profiler_session` 打开文件。该操作会替换编辑器的 Profiler 历史，先用 `--dry-run` 预览，再用 `--confirm` 确认。后续命令使用返回的 `sessionId`。
2. 用 `profiler_summary` 查找耗时帧。`profiler_frame` 展示单帧热点，`profiler_markers` 汇总多帧开销。
3. 用 `profiler_sample` 查看子样本、对象、调用栈和时间重叠的其他线程。用 `profiler_counters` 查看计数器。分析 GPU 时间需要录制时包含 GPU 数据。
4. 用 `profiler_close` 关闭会话。完整参数见[命令参考](../../../Documentation~/commands/profiling-and-memory.md)。
