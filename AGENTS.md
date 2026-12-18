# Project Instructions

进行 Unity 开发时，必须阅读并遵循 [UNITY-GUIDE.md](UNITY-GUIDE.md)。

维护 UPM 包时请遵循 [分支与发布流程](docs/releasing.md)。唯一发布源为 `Packages/com.unity.pipeline/`，根目录是 Unity 2022 验证工程。保持包 ID 和现有 GUID 稳定。

通过 Unity 官方插件 `unity-agent-plugin` 的 `using-unity` 入口查找技能。如果当前会话无法使用该入口，先提示用户按 [安装指引](README.zh-CN.md#使用-ai-编程助手) 安装或启用插件。不要在仓库内安装 Skills 或恢复旧的 Skills Subtree。
