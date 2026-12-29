# Unity Pipeline Backport documentation

[English quick start](../README.md) · [中文快速入门](../README.zh-CN.md)

## Using the package · 使用移植包

| I want to… | Guide | 中文索引 |
| --- | --- | --- |
| Install and check the connection | [Package README](../Packages/com.unity.pipeline/README.md) · [Connection guide](../Packages/com.unity.pipeline/Documentation~/connect-to-unity.md) | [安装与连接](../Packages/com.unity.pipeline/README.md#简体中文) |
| Check a feature before using it | [Compatibility](../Packages/com.unity.pipeline/Documentation~/unity-2022-compatibility.md) · [1.2.0 checks](validation/upm-1.2.0.md) | 版本限制与实测范围 |
| Find a command | [Manual and command index](../Packages/com.unity.pipeline/Documentation~/index.md) · [Reference by topic](../Packages/com.unity.pipeline/Documentation~/command-reference.md) | 命令索引与参数 |
| Make changes safely | [Safety and mutations](../Packages/com.unity.pipeline/Documentation~/safety-and-mutations.md) · [Write a command](../Packages/com.unity.pipeline/Documentation~/creating-commands.md) | 修改操作与自定义命令 |
| Connect an AI client | [Agent setup](../README.md#ai-assistants) | [插件安装](../README.zh-CN.md#使用-ai-编程助手) |

## Maintaining the backport · 维护移植包

- [Development and packaging](../README.md#develop-and-package) · [Release checklist](releasing.md#release-checklist) · [分支、验证与发布](releasing.md) · [Unity 操作规范](../UNITY-GUIDE.md)
- [Source and checksums](upstream/1.2.0/README.md) · [更新记录](../Packages/com.unity.pipeline/CHANGELOG.md) · [CI workflow](../.github/workflows/upm.yml)
- [1.2.0 release notes](releases/1.2.0.md) · [Windows 验证](validation/upm-1.2.0.md)
- [Test architecture](../Packages/com.unity.pipeline/Documentation~/testing.md) · [1.1.0 regression results](validation/validation-1.1.0.json) · [Windows 安装与跨版本测试](validation/upm-1.1.0.md) · [macOS 候选包验证](validation/macos-1.1.0.md) · [1.1.0 发布说明](releases/1.1.0.md)

## Historical records · 历史资料

These records describe the project at the time of each test. Paths, dependencies and commands may have changed. 旧记录中的 Skills、分支与目录仅用于追溯。

- [Porting decisions by version](history/porting-notes.md) · [JSON test reports](validation/)
- [Unity MCP 与 Pipeline 技能迁移报告](history/UNITY-MCP-PIPELINE-PARITY-REPORT.md)
