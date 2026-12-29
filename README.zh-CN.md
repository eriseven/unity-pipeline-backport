# Unity Pipeline Backport

[English](README.md) · **简体中文**

在终端、CI 或 AI 编程助手中操作 Unity 2022.3 编辑器。本项目是 [Unity Pipeline](https://packages.unity.com/com.unity.pipeline) 的非官方移植版，通过本地服务让 Unity CLI 查询场景、编辑资源、重新编译脚本和运行测试。

| 包名 | 上游基线 | 主要验证环境 |
| --- | --- | --- |
| `com.unity.pipeline` | 1.2.0 | Unity 2022.3.62f3 · Unity CLI 1.4.0 · Windows |

[包手册](Packages/com.unity.pipeline/Documentation~/index.md) · [命令参考](Packages/com.unity.pipeline/Documentation~/command-reference.md) · [兼容性](Packages/com.unity.pipeline/Documentation~/unity-2022-compatibility.md) · [更新记录](Packages/com.unity.pipeline/CHANGELOG.md)

## 在已有工程中安装

先在本机安装 [Unity CLI](https://docs.unity.com/en-us/unity-cli)。移植版与官方包使用相同的包名，工程中只保留一个来源。切换前请备份本地修改。嵌入式目录 `Packages/com.unity.pipeline` 的优先级高于 Git 和压缩包依赖。

在 Unity 2022.3 中打开 **Window → Package Manager → +**，任选一种方式。

| 来源 | 操作 |
| --- | --- |
| 本地仓库 | 选择 **Add package from disk**，打开本仓库中的 [Packages/com.unity.pipeline/package.json](Packages/com.unity.pipeline/package.json)。 |
| 压缩包 | 选择 **Add package from tarball**，使用 [Releases](https://github.com/eriseven/unity-pipeline-backport/releases) 中已发布的 `.tgz`，也可[自行打包](#开发与打包)。 |
| Git | 选择 **Add package from git URL**，粘贴以下地址。请确保系统 PATH 中能找到 Git。 |

```text
https://github.com/eriseven/unity-pipeline-backport.git?path=/Packages/com.unity.pipeline#main
```

上述地址跟随 GitHub 的 `main` 分支。仓库根目录是验证工程，请保留 `?path=`。团队项目建议将 `#main` 换成[已发布的标签](https://github.com/eriseven/unity-pipeline-backport/tags)或完整提交 SHA，并提交使用方工程的 `Packages/manifest.json` 和 `Packages/packages-lock.json`。使用本地依赖时，每台机器都要能访问相应文件。

## 验证连接

等待编辑器编译完成，在工程根目录执行以下只读命令。

```sh
unity command editor status
unity command package list --offline true
unity command scene get_hierarchy --depth 1
```

确认编辑器返回 `ready`，核对包的**版本和来源**，再查看当前场景的根对象。空场景可能返回 `roots: []`。运行 `unity command` 查看当前编辑器实际提供的命令。

打开多个编辑器时，用 `unity command --project-path "/path/to/project" editor status` 指定工程。连接失败时先检查编译错误，再查看 **Window → Pipeline → Start Server**。详见[连接排查](Packages/com.unity.pipeline/Documentation~/connect-to-unity.md)。

## 兼容性

[1.2.0 验证记录](docs/validation/upm-1.2.0.md)列出本次测试范围。升级后，命令结果中的 `instanceId` 为十进制字符串。需要测试命令时请安装 Test Framework 1.1.33 或更高版本。仍在使用 Pipeline 0.x 的项目请先用 1.0.x 或 1.1.x 打开一次，完成旧设置迁移。

1.1.0 的具体提交和测试范围见 [macOS 候选包验证](docs/validation/macos-1.1.0.md)和[此前的 Windows 验证](docs/validation/upm-1.1.0.md)。

- **Unity 2022.3** 是主要目标。Scene Preview 需要 Unity 6。2022.3.62f3 上曾出现原生 Profiler 录制卡住的情况，尝试前请保存工作。
- **Unity 6.6 和 6.7** 在移植版 1.1.0 上各有一个具体版本通过了[编辑器基础验证](docs/validation/upm-1.1.0.md)。Unity 6 项目优先使用官方包。移植版仍使用不同的 Roslyn 依赖。
- **开发版 Player** 需要[单独配置](Packages/com.unity.pipeline/Documentation~/run-in-development-build.md)。编辑器验证不覆盖 Player 构建和 IL2CPP。

## 使用 AI 编程助手

UPM 包保留了官方随版本发布的 [`unity-pipeline` 技能文件](Packages/com.unity.pipeline/.claude/skills/unity-pipeline/SKILL.md)，供 Unity CLI 使用。仅安装 UPM 包不会向 AI 客户端安装技能。

仅使用编辑器和 CLI 时可以跳过插件配置。请在 AI 客户端安装 Unity 官方 [unity-agent-plugin](https://github.com/Unity-Technologies/unity-agent-plugin#install)，通过 `using-unity` 查找 CLI 和 Pipeline 指引。已添加插件市场时跳过第一行。

### Codex

```sh
codex plugin marketplace add Unity-Technologies/unity-agent-plugin
codex plugin add unity@unity-agent-plugin
codex plugin list
```

确认 `unity@unity-agent-plugin` 已安装并启用。

### Claude Code

```text
/plugin marketplace add Unity-Technologies/unity-agent-plugin
/plugin install unity@unity-agent-plugin
```

输入 `/unity:`，确认出现 `/unity:using-unity`。`editor skill_info` 只统计客户端独立安装的技能，不统计包内文件，也不检测插件状态。请勿在仓库根目录安装项目级 Skills，避免对本移植版执行 `unity pipeline install` 或 `unity pipeline upgrade`，以免改变包来源或写入项目文件。

## 开发与打包

用 Unity 2022.3.62f3 打开仓库根目录，工程已嵌入[移植包](Packages/com.unity.pipeline/)。安装 Git 和 Python 3.10+ 后，在根目录执行以下命令。

```sh
python -m unittest discover -s tools
python tools/upm.py check
python tools/upm.py pack
```

压缩包与 SHA-256 校验文件生成在 `dist/`。只有 `Packages/com.unity.pipeline/` 内已被 Git 跟踪的文件进入压缩包。另见[文档导航](docs/README.md)、[分支与发布流程](docs/releasing.md)和 [Unity 操作规范](UNITY-GUIDE.md)。

## 来源与许可

本仓库源自 [rocwood/unity-cli-2022-mod](https://github.com/rocwood/unity-cli-2022-mod)，移植包跟进 [Unity 官方版本](docs/upstream/1.2.0/README.md)。上游包版权归 Unity Technologies 所有。请参阅[包许可](Packages/com.unity.pipeline/LICENSE.md)和[第三方声明](Packages/com.unity.pipeline/Third%20Party%20Notices.md)。
