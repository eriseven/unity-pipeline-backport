# Unity Pipeline Backport

**English** · [简体中文](#简体中文)

An unofficial Unity 2022.3 port of `com.unity.pipeline` 1.2.0. Use [Unity CLI](https://docs.unity.com/en-us/unity-cli) to inspect a scene, edit assets, compile C# or run tests in an open Editor.

## Install

For test commands, install `com.unity.test-framework` 1.1.33 or later in your project. For migration from 0.x, open the project with 1.0.x or 1.1.x first. See [1.2.0 compatibility](Documentation~/unity-2022-compatibility.md) for changes to object IDs and assembly references.

In **Window → Package Manager → +**, choose **Add package from git URL**. Pin a published tag or full commit SHA for reproducible installs.

```text
https://github.com/eriseven/unity-pipeline-backport.git?path=/Packages/com.unity.pipeline#main
```

For a local install, use **Add package from disk** with this folder's `package.json` or **Add package from tarball** with the backport's `.tgz`. Keep only one copy of `com.unity.pipeline`. The development repository already embeds it.

## Connect

From the project directory, wait for compilation to finish and check for `ready`. Use `--project-path` after `command` to select a specific project.

```sh
unity command editor status
unity command package list --offline true
unity command scene get_hierarchy --depth 1
```

Verify the package source as well as its version. Run `unity command` to list available groups. The package ships the matching [upstream skill](.claude/skills/unity-pipeline/SKILL.md) for Unity CLI. `editor skill_info` lists standalone client installations only. For AI workflows, install [unity-agent-plugin](https://github.com/Unity-Technologies/unity-agent-plugin#install) in the client. Keep the backport installed when updating the plugin.

## Guides

- [Manual](Documentation~/index.md) · [Command reference](Documentation~/command-reference.md) · [Troubleshooting](Documentation~/connect-to-unity.md)
- [Compatibility and known limitations](Documentation~/unity-2022-compatibility.md) · [Development Players](Documentation~/run-in-development-build.md)
- [Repository](https://github.com/eriseven/unity-pipeline-backport) · [Changelog](CHANGELOG.md) · [License](LICENSE.md) · [Third-party notices](Third%20Party%20Notices.md)

## 简体中文

[English](#unity-pipeline-backport) · **简体中文**

本包将 `com.unity.pipeline` 1.2.0 移植到 Unity 2022.3。通过 [Unity CLI](https://docs.unity.com/en-us/unity-cli) 可以查看场景、编辑资源、编译脚本和运行测试。

### 安装与连接

测试命令要求工程安装 `com.unity.test-framework` 1.1.33 及以上。0.x 项目请先用 1.0.x 或 1.1.x 打开一次完成迁移。命令结果中的 `instanceId` 现为十进制字符串。

在 **Window → Package Manager → +** 下任选一种安装方式。

- **Add package from git URL** 用于[上方的 Git 地址](#install)。建议固定到已发布的标签或完整提交 SHA。
- **Add package from disk** 用于本目录的 `package.json`。
- **Add package from tarball** 用于移植版的 `.tgz`。

同一工程只保留一个 `com.unity.pipeline` 来源。开发仓库已经内嵌此包。编译结束后，在工程根目录运行[连接检查命令](#connect)，确认返回 `ready`，并核对包版本、来源和场景层级。多工程环境请在 `command` 后添加 `--project-path` 指定路径。

包内保留了与上游版本匹配的 [Skill](.claude/skills/unity-pipeline/SKILL.md)，供 Unity CLI 使用。`editor skill_info` 只列出客户端独立安装的技能。使用 AI 助手时，在客户端安装 [unity-agent-plugin](https://github.com/Unity-Technologies/unity-agent-plugin#install)。更新插件时保留本移植包。

[中文项目说明](https://github.com/eriseven/unity-pipeline-backport/blob/main/README.zh-CN.md) · [命令参考](Documentation~/command-reference.md) · [兼容性与已知限制](Documentation~/unity-2022-compatibility.md) · [连接排查](Documentation~/connect-to-unity.md) · [开发版 Player](Documentation~/run-in-development-build.md) · [许可](LICENSE.md) · [第三方声明](Third%20Party%20Notices.md)
