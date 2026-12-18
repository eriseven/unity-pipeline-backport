# Unity 2022 UPM 安装验证

2026-12-18 在 Windows、Unity 2022.3.62f3 和 Unity CLI 1.4.0 上验证。开发基线为 `0e7b7e1`，版本为 `com.unity.pipeline@1.1.0`。

| 环境 | 验证内容 | 结果 |
| --- | --- | --- |
| 开发工程 | `package list --offline true` | Embedded，版本 1.1.0 |
| EditMode | `Unity2022Pipeline` 过滤器 | 41 通过，0 失败 |
| PlayMode | `Unity.Pipeline` 过滤器 | 15 通过，0 失败 |
| 空白 3D 工程 | 通过 Unity Package Manager 安装本地压缩包 | LocalTarball，AI Navigation 1.1.7、Test Framework 1.4.6 |
| 同一 3D 工程 | 通过 Pipeline 的 `package add` 改用临时本地 Git 仓库的 `?path=/Packages/com.unity.pipeline#v1.1.0` | Git，版本 1.1.0 |
| 两种安装来源 | `editor status`、`script eval` 和 `console status` | ready，计算结果 42，原生 Console 零错误 |

独立 Git 仓库以压缩包的文件树构造，使用临时测试标签，未推送到 GitHub。开发工程的 Console 回填用例主动写入一次测试错误，PlayMode 结束后原生 Console 错误为零。

验证样本的 SHA-256 为 `c0ca0c94acb96ce2a43e9dae548e54d0dee6936161b924f13f5d28d3d0a1d864`。连续打包的内容一致，含 1,162 个文件、596 个不同 GUID 和 9 个程序集定义。8 个 Roslyn DLL 的校验值与清单一致。

本轮覆盖安装和定向回归。没有运行完整 EditMode 套件、构建 Player 或在 GitHub 上执行发布工作流。
