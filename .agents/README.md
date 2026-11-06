# Unity 官方技能

`.agents/skills/` 通过 Git subtree 引入官方仓库的 `skills/` 子目录：

- 上游：https://github.com/Unity-Technologies/skills.git
- 跟踪分支：`main`
- 上游子目录：`skills/`
- 本地目录：`.agents/skills/`
- 导入方式：先 `git subtree split`，再以 `--squash` 导入；不是 submodule。
- 首次导入的上游提交：`ba28c24fc7e569fa0fd5b6bf16ab2bb0acef0594`
- 对应的 split 提交：`0dc55f45e4b26b78b5e32b710365d1e8e603dafc`

技能内容保持与上游一致。本项目的 Unity 2022 兼容要求和操作边界仍以
[UNITY-GUIDE.md](../UNITY-GUIDE.md) 为准；技能中的 Unity 6 功能须先查询当前
Editor 的命令能力。无需更新 Unity Editor 或覆盖本项目的 Pipeline 移植包。

## 更新到 main 最新版本

在项目根目录、已提交或妥善保存现有修改后，用 PowerShell 执行：

```powershell
$skillsCheckout = Join-Path ([IO.Path]::GetTempPath()) ("unity-skills-" + [guid]::NewGuid().ToString('N'))
git clone --single-branch --branch main https://github.com/Unity-Technologies/skills.git $skillsCheckout
if ($LASTEXITCODE -ne 0) { throw 'Clone failed' }
git -C $skillsCheckout subtree split --prefix=skills --branch skills-only
if ($LASTEXITCODE -ne 0) { throw 'Subtree split failed' }
git subtree pull --prefix=.agents/skills $skillsCheckout skills-only --squash
if ($LASTEXITCODE -ne 0) { throw 'Subtree update failed; inspect git status' }
```

`git subtree pull` 会创建更新提交。更新成功后可删除 `$skillsCheckout` 指向的临时克隆。
不要直接将原仓库 `main` 拉入 subtree：那会引入仓库根目录，而不是 `skills/`。
subtree 提交中的 `git-subtree-dir` / `git-subtree-split` 保留更新所需的关联信息。

上游根目录的许可证保存在 [unity-skills-LICENSE.md](unity-skills-LICENSE.md)。
