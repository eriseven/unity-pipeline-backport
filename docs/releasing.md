# Maintaining and releasing Unity Pipeline Backport

[English checklist](#release-checklist) · [中文维护流程](#目录与职责)

## Release checklist

1. Branch from `main`. Use `feat/`, `fix/`, `chore/` or `sync/upstream-<version>`. Keep `Packages/com.unity.pipeline/` as the only release source. The project at the repository root exercises the embedded package.
2. For an upstream sync, compare both original tarballs, preserve the Unity 2022 changes and record the [upstream revision and checksum](upstream/1.1.0/README.md). Keep only the original `.claude/skills/unity-pipeline/SKILL.md` inside the UPM package. Verify its bytes against the upstream tarball and update `BUNDLED_SKILL_SHA256` in [tools/upm.py](../tools/upm.py). Exclude project-level skills and original signatures. Review licensing and redistribution rights before publishing.
3. Update [package.json](../Packages/com.unity.pipeline/package.json), the [changelog](../Packages/com.unity.pipeline/CHANGELOG.md), [compatibility notes](../Packages/com.unity.pipeline/Documentation~/unity-2022-compatibility.md) and both [English](../README.md) and [Chinese](../README.zh-CN.md) instructions. Use the heading `## [<version>] - Unity 2022.3 backport` in the changelog. Record the port publication date separately in GitHub Releases.
4. Run the [package and Editor checks](#验证). Test the Git subfolder and tarball in a clean consumer project. Record the exact artifact hash and test coverage in [validation](validation/).
5. Merge the reviewed change to `main`. From a clean checkout tag the tested commit as `v<package version>`. Run `python tools/upm.py pack --tag v<package version>` with the real tag, then push that tag. The Git URL becomes usable immediately.
6. Inspect the [workflow](../.github/workflows/upm.yml) output and draft release. Verify the checksum, installation instructions and release notes before publishing. If a release fails, pin the last working commit and prepare a new version. Never move a published tag.

The workflow runs Python checks and builds artifacts. Unity compilation and test runs are separate checks.

## 目录与职责

- 只在 [Packages/com.unity.pipeline](../Packages/com.unity.pipeline/) 维护发布源。保持现有 ID、程序集名、插件导入设置和脚本 GUID。保留包根目录的 CodeGen，供 IL 后处理器使用。
- 仓库根目录是可直接用 Unity 2022.3 打开的开发工程。测试用的 Assets、ProjectSettings、manifest.json 和 packages-lock.json 属于宿主。不要手动把包再复制一份到根目录。
- [upstream](upstream/) 按上游版本保存来源资料，[validation](validation/) 保存回归证据，[history](history/) 保存早期对比报告。包内 Documentation~ 供安装者查阅。
- [tools/upm.py](../tools/upm.py) 和 [GitHub Actions](../.github/workflows/upm.yml) 共用同一套检查。dist/ 是临时输出，禁止加入版本库。

## 分支约定

| 名称 | 何时使用 |
| --- | --- |
| `main` | 唯一长期开发主线。日常变更通过 PR 合并，保持可编译、可打包 |
| `feat/<topic>`、`fix/<topic>`、`chore/<topic>` | 从最新主线切出，合并后删除 |
| `sync/upstream-<version>` | 合入一个上游版本的适配改动，记录基线和回归结果 |
| `maintenance/<major>.<minor>` | 仅当已发布旧版本仍需修复时从对应标签切出。适用的修复同步回主线 |
| `archive/*` | 保留历史快照，不接收日常改动，不作为依赖地址 |
| `v<version>` | 不可移动的发布标签，必须与 package.json 的版本相同 |

例如，开始一次修复时使用 `git switch -c fix/compile-status main`。无须额外维护 develop 分支、复制包内容的 upm 分支或用 subtree 同步发布目录。

### 从旧仓库地址迁移

旧克隆可先运行 `git remote -v` 检查远端。如果 `origin` 仍指向本项目改名前的地址，请按使用的协议更新。个人 Fork 应保留自己的 `origin`。

```sh
# SSH
git remote set-url origin git@github.com:eriseven/unity-pipeline-backport.git
# HTTPS alternative
# git remote set-url origin https://github.com/eriseven/unity-pipeline-backport.git
```

### 首次迁移

原 `main` 的安装脚本和 `unity-cli` 是两条独立历史。迁移提交 `a655cde` 的第一父提交是 `0e7b7e1`，第二父提交是 `b512299`。文件树以第一父提交为准。历史安装脚本在本地 `archive/cli-installer`，原开发基线在 `archive/unity-cli`。本地实验分支也已归入 `archive/`。

第一次更新 GitHub 前核对旧的 `main/cli/install.*` 外部链接，迁移后这些脚本仅在旧提交或归档分支可用。以下命令供维护者在审阅并提交本轮改动后执行。

```sh
git fetch origin
git merge-base --is-ancestor origin/main main
git push --dry-run origin main
```

只在祖先检查和试推成功后执行 `git push origin main`。如果远端要求 PR，推送迁移分支并使用保留双亲历史的合并方式。远端有新提交时先审查并整合，禁止强推。远端 `unity-cli` 可暂时保留供旧引用迁移。归档分支按需单独备份，避免 `git push --all`。迁移完成后建议保护 main，要求 PR、通过 verify、禁止强推和删除。

## 版本与上游同步

移植版版本以 [package.json](../Packages/com.unity.pipeline/package.json) 为准。当前为 1.1.0。使用 SemVer，移植修复也要递增版本。上游版本与移植版版本分别记录，后续同步不能覆盖已发布的同名标签。

1. 对比前后两个官方包，按上次上游版本做三方合并。记录来源、修订号和校验值。将原包签名归档在 docs/upstream/，签名不适用于修改后的发布包。
2. 延续 Unity 2022 兼容层，跳过内部仓库地址和注册表生成字段。仅同步官方原包中 `package/.claude/skills/unity-pipeline/SKILL.md` 到移植包的相同相对路径，核对官方原文件的 SHA-256，并同步更新 `tools/upm.py` 中的 `BUNDLED_SKILL_SHA256`。不要把技能复制到工程根目录。复核原许可证、第三方声明及二进制来源。保留 `com.unity.pipeline` 是为了兼容既有 CLI 与项目引用。此流程使用 Git 和压缩包分发，不向公共 npm 注册表发布 Unity 命名空间。
3. 更新包清单、CHANGELOG、兼容性说明和回归记录。将待发布变更移入对应版本的章节，注明上游基线，移植版的实际发布日期由 GitHub Release 记录。版本相同时也要区分上游发布记录与本项目记录。
4. 公开推送代码或分发前，确认 Unity 条款和第三方授权覆盖预定用途。仓库保留的上游授权说明不能替代再分发许可。

## 1.1.0 发布前核对

- 先核对[候选包验证记录](validation/macos-1.1.0.md)中的包目录 Git 树和目标提交。包目录若有变化，应重新验证。Windows 历史报告对应较早的提交。
- 公开再分发的授权依据仍待确认。公开推送前，请核实针对修改后的 Unity 包源码、分析器 DLL、随附 Skill 和现有包 ID 的授权范围。参考[包内许可](../Packages/com.unity.pipeline/LICENSE.md)、[Unity 服务条款](https://unity.com/legal/terms-of-service)及[Unity Editor 软件条款第 2.7 节](https://unity.com/legal/editor-terms-of-service/software)。第三方 DLL 及其版本见[声明](../Packages/com.unity.pipeline/Third%20Party%20Notices.md)。
- 获得授权后，通过 PR 审阅改动并确认候选提交的 CI 通过。合并后再按下方步骤发布。草稿发布说明来自[标签注释](releases/1.1.0.md)，公开前复核 Git 安装地址、附件和校验值。

## 验证

先将准备发布的新增文件纳入 Git。开发预览包含已跟踪文件的本地编辑。检查工具会拒绝未跟踪的包内文件、丢失或重复的 GUID、孤立元数据、缺失的核心程序集、包内 Skill 缺失或与上游不符、额外隐藏文件或 Skills、Roslyn 校验值不一致及不匹配的发布标签。

```sh
python -m unittest discover -s tools
python tools/upm.py check
python tools/upm.py pack
```

用 Unity 2022.3 打开仓库根目录，在主工程中运行以下命令。建议使用独立、干净的开发副本完成全量测试，避免测试生成的设置或资源混入发布提交。

```sh
unity command editor status
unity command console status
unity command test run --mode editor --filter Unity.Pipeline --async-tests true --wait
unity command test run --mode playmode --filter Unity.Pipeline --async-tests true --wait
unity command console status
```

命令示例使用 Unity CLI 1.4.0。启动前先保存场景并退出 Prefab Mode。如果有多个编辑器，在 `unity command` 后追加 `--project-path` 和工程路径。检查最终汇总和原生控制台错误。测试在嵌入式包中运行，普通用户项目不需要启用包测试。另用空白 Unity 2022.3 项目通过 Package Manager 安装生成的 tgz，确认 `unity command package list --offline true` 的来源为 `LocalTarball`、版本正确，且 `unity command editor status` 就绪。再从 Git 子目录安装，核对来源为 `Git`，确认不存在同名嵌入副本。CI 的静态检查不能替代编辑器验证。

## 发布

在干净的已审阅提交上操作。版本号示例仅在该版本尚未发布时使用。

```sh
git switch main
git pull --ff-only
git status --short
python tools/upm.py check
git tag -a v1.1.0 -F docs/releases/1.1.0.md
python tools/upm.py pack --tag v1.1.0
git push origin v1.1.0
```

推送标签会让 Git 依赖立即可用。Actions 在 PR、main、标签和手动触发时构建并校验产物。只有推送匹配的版本标签才创建 **GitHub Release 草稿**，附带 tgz 和 SHA-256 文件。检查标签、发布说明和安装结果后再手动公开草稿。草稿任务需要仓库允许 Actions 写入 Releases。若未启用，下载 verify 任务的产物手动创建草稿即可。

出现问题时，让消费者固定到上一个已验证的标签或提交，修复后发布新版本。不要移动已有标签。

### 核对发布文件

在 `dist/` 下用同一版本的校验文件核对下载内容。macOS 可运行 `shasum -a 256 -c com.unity.pipeline-1.1.0.tgz.sha256`。Linux 可运行 `sha256sum --check com.unity.pipeline-1.1.0.tgz.sha256`。Windows PowerShell 示例会输出 `True` 或 `False`。

```powershell
$archive = 'com.unity.pipeline-1.1.0.tgz'
$expected = (Get-Content -LiteralPath "$archive.sha256" -Raw).Split(' ')[0]
(Get-FileHash -LiteralPath $archive -Algorithm SHA256).Hash -eq $expected
```

如果校验不一致，停止安装，重新获取同一发布版本的压缩包与校验文件。不要用[历史验证记录](validation/upm-1.1.0.md)中的样本哈希校验后续构建。

## 参考

- [Unity 2022.3 包目录结构](https://docs.unity3d.com/2022.3/Documentation/Manual/cus-layout.html)
- [Git 依赖的子目录和版本选择](https://docs.unity3d.com/2022.3/Documentation/Manual/upm-git.html)
- [本地 tarball 安装](https://docs.unity3d.com/2022.3/Documentation/Manual/upm-ui-tarball.html)
- [包测试的发现规则](https://docs.unity3d.com/2022.3/Documentation/Manual/cus-tests.html)
