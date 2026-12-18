# Unity Pipeline for Unity 2022.3

Unity Pipeline 的非官方 Unity 2022.3 移植版。当前基于上游 1.1.0，验证环境为 Unity 2022.3.62f3 和 Unity CLI 1.4.0。

## 在其他 Unity 项目中安装

已有项目只需安装 [com.unity.pipeline](Packages/com.unity.pipeline/README.md)。包 ID 与上游保持一致，便于 Unity CLI 识别。切换来源前请先备份并移除目标项目中同名的嵌入包，避免它覆盖 Git 或本地压缩包依赖。

### Git 子目录

在 **Window → Package Manager → + → Add package from git URL** 中填写以下地址。该地址在本次迁移合入 GitHub 的 `main` 后生效。

```text
https://github.com/eriseven/unity-cli-2022-mod.git?path=/Packages/com.unity.pipeline#main
```

团队项目建议把 `#main` 换为[已发布的标签](https://github.com/eriseven/unity-cli-2022-mod/tags)或完整提交 SHA，并提交目标工程的 `Packages/packages-lock.json`。请保留 `?path=` 参数，仓库根目录是验证工程。

### 本地压缩包

从 [Releases](https://github.com/eriseven/unity-cli-2022-mod/releases) 下载对应版本的 `.tgz` 和 `.sha256`，或在仓库根目录执行 `python tools/upm.py pack` 自行生成。在 Package Manager 中选择 **Add package from tarball**，选中该 `.tgz`。本地文件依赖需要在每台开发机上提供同一路径的包。

## 维护移植包

克隆仓库后直接用 Unity 2022.3 打开根目录。所有可发布代码只维护一份。

| 路径 | 用途 |
| --- | --- |
| [Packages/com.unity.pipeline/](Packages/com.unity.pipeline/) | UPM 包根目录，包含 Runtime、Editor、CodeGen、Tests 和 Documentation~ |
| `Assets/`、`ProjectSettings/`、`Packages/manifest.json` | 验证工程及其依赖，不进入发布包 |
| [tools/upm.py](tools/upm.py) | 本地及 CI 共用的检查和打包工具，依赖 Git 和 Python 3.10+ |
| [docs/](docs/) | [分支与发布流程](docs/releasing.md)、上游来源、历史验证记录和迁移报告 |
| `dist/` | 本地构建产物，由 Git 忽略 |

日常开发从 `main` 切短期分支，合并前运行 `python tools/upm.py check` 和 Unity 测试。版本发布使用 `v<package.json 版本>` 标签。参阅 [UPM 安装验证](docs/validation/upm-1.1.0.md)、[原授权说明](Packages/com.unity.pipeline/LICENSE.md)和[第三方声明](Packages/com.unity.pipeline/Third%20Party%20Notices.md)。

## 使用 AI 编程助手

请在所用的 AI 客户端里安装并启用 Unity 官方插件 [unity-agent-plugin](https://github.com/Unity-Technologies/unity-agent-plugin#install)。仓库不再附带 Skills，也无需同步 Git Subtree。只使用 Unity Editor 或 Unity CLI 时可以跳过这一步。

### Codex

在终端运行以下命令。已添加过该插件市场时，跳过第一行。

```sh
codex plugin marketplace add Unity-Technologies/unity-agent-plugin
codex plugin add unity@unity-agent-plugin
codex plugin list
```

确认 `unity@unity-agent-plugin` 的状态为 `installed, enabled`。

### Claude Code

在 Claude Code 会话中依次输入以下命令。

```text
/plugin marketplace add Unity-Technologies/unity-agent-plugin
/plugin install unity@unity-agent-plugin
```

输入 `/unity:`，确认列表中出现 `/unity:using-unity`。其他客户端请参阅[官方安装说明](https://github.com/Unity-Technologies/unity-agent-plugin#install)。

## 连接移植版

用 Unity 2022.3 打开工程后，在项目根目录运行 `unity command editor status`。返回 `ready` 即表示 CLI 已连接到编辑器。插件通过 `using-unity` 提供技能指引，命令可用性以当前编辑器的 `unity command` 输出为准。

**请保留项目内嵌的移植包。** 安装插件无需执行 `unity pipeline install`、`unity pipeline upgrade` 或 `unity skill install --local`。这些命令可能重新写入项目级 Skills 或改变包配置。

开发前请阅读 [Unity 操作规范](UNITY-GUIDE.md)和[移植兼容性说明](Packages/com.unity.pipeline/Documentation~/unity-2022-compatibility.md)。
