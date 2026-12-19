# Unity Pipeline Backport 1.1.0 · macOS validation

On 2026-12-19, Unity 2022.3.62f3 and Unity CLI 1.4.0 completed both full suites on macOS 26.7.3 arm64. The CLI returned exit code 0 with `--wait` in interactive and batch mode. No release tag was published during validation. [Earlier Windows results](upm-1.1.0.md) cover different snapshots.

## 候选包

| 核对项 | 实测值 |
| --- | --- |
| 验证提交 | `e8b7889cb2a3673ee98022894c5db0d8282df3b7` |
| `git rev-parse HEAD:Packages/com.unity.pipeline` | `e768eeebb623082105136d60e825a94891b69c75` |
| 本地 tgz SHA-256 | `673d000a1b9b77f6aca0eb109349c2bc5810cf2d75130799828f58afb20dee7f` |
| 包内容 | 1,166 个文件、596 个 GUID、9 个程序集定义、8 个 Roslyn 及支持库 DLL |
| 工具 | Python 3.14.7，11 项单测通过，两次打包字节一致 |

发布附件应使用其配套 SHA-256 文件核验。本地样本哈希只标识本次实测的归档。版本 1.1.0 沿用尚未打标签的移植版本号，发布日以实际 GitHub Release 为准。

## Unity 2022.3.62f3

| 模式 | 范围 | 通过 | 失败 | 跳过 |
| --- | --- | ---: | ---: | ---: |
| 交互式 EditMode | Unity.Pipeline | 1,134 | 0 | 2 |
| 交互式 EditMode | Unity2022Pipeline | 42 | 0 | 0 |
| 交互式 PlayMode | Unity.Pipeline | 15 | 0 | 0 |
| 批处理 EditMode | Unity.Pipeline | 1,130 | 0 | 6 |
| 批处理 PlayMode | Unity.Pipeline | 15 | 0 | 0 |

使用[维护流程](../releasing.md#验证)中的异步命令，默认不包含 Explicit。定向测试包含在完整套件中。批处理验证使用修复提交 `8130dbbf`，交互式验证使用上表列出的候选提交。二者 C# 源码一致。两种模式退出时均已停止 Play Mode、恢复 Auto-tick，原生 Console 错误和警告均为零。日志中的 `port080_backfill_` 来自预期的 Console 恢复测试。

两个既有跳过项与 [Windows 同步报告](validation-1.1.0.json) 相同，分别为 AgentAuthoringE2ETests 的完整创作流程和 ServerAuthTests 的 Origin 请求头用例。批处理额外跳过三个窗口捕获用例和一个交互模式用例，四项均在图形编辑器中通过。

### CLI 等待回归

在 `a464b90` 上，完整 EditMode 两次均出现 HTTP 401，CLI 退出码为 6。随后查询能取得编辑器的通过结果。SecurityTokenTests 清空了运行中 Editor 使用的缓存及 SessionState，连接描述文件中的凭据可能要到下一次心跳才更新。

修复后，测试与服务端使用相同的 SessionTokenStore 实现，各自拥有独立的缓存和会话键。新增用例同时检查真实会话的缓存和持久化状态。脚本重新编译及域重载成功，连续三次执行下列定向检查，每轮通过 12 项，后续状态查询立即成功。完整 EditMode 和 PlayMode 均由 CLI 直接等待到结束。

```sh
unity command test run --mode editor --filter SecurityTokenTests --async-tests true --wait
unity command editor status
```

## 安装验证

在临时空白工程中通过 UPM 安装候选包，实际读取 package list 中的来源和版本，查询场景并执行异步 C#。所有来源均返回版本 1.1.0，场景根对象为空，求值返回 42，原生控制台错误数为零。

| 编辑器 | 来源 | Test Framework | AI Navigation |
| --- | --- | --- | --- |
| 2022.3.62f3 | LocalTarball，随后切换至 Git | 1.4.6 | 1.1.7 |
| 6000.6.9f1 | LocalTarball | 1.8.0 | 2.0.16 |
| 6000.7.1f1 | LocalTarball | 1.9.0 | 2.0.17 |

Git 来源使用隔离的本地仓库，URL 指定 `?path=/Packages/com.unity.pipeline` 和完整提交 SHA，锁文件中的 hash 与候选提交一致。公开远端尚未提供此候选版本。Unity 6 两个版本都加载了 ScenePreviewEngine 和 Roslyn 3.11，6.7 另有临时安装脚本的 3 条静态字段相关警告，日志提示本地包未签名。

## 来源核对与范围

- [Unity 原始归档](../upstream/1.1.0/README.md)的 SHA-1、包内 Skill、许可、分析器 DLL 和归档签名均与记录相符。签名不进入移植包。
- [第三方声明](../../Packages/com.unity.pipeline/Third%20Party%20Notices.md)列出的 8 个 NuGet 文件均与[本地校验清单](../../Packages/com.unity.pipeline/Runtime/Plugins/CodeAnalysis/CHECKSUMS)的 SHA-256 匹配。未替换 DLL。技术校验无法确认 Unity 独立再分发授权。
- 本轮未在 Windows 上重新运行候选提交。Unity 6 仅做安装和基础编辑器验证，未测试完整命令集、Scene Preview 渲染、Player 构建、IL2CPP、原生 Profiler 录制或可选 GLB 导出。
