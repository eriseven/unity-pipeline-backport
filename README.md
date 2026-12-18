# Unity Pipeline for Unity 2022.3

本工程将 Unity Pipeline 1.1.0 移植到 Unity 2022.3。项目已内嵌 [com.unity.pipeline](Packages/com.unity.pipeline/README.md)，可直接用 Unity CLI 连接编辑器。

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
