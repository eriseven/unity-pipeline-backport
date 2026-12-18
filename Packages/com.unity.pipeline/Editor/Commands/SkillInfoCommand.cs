using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Unity.Pipeline.Commands;
using Unity.Pipeline.Models;
using UnityEngine;

namespace Unity.Pipeline.Editor.Commands
{
    /// <summary>
    /// Reports whether the <c>unity-pipeline</c> agent skill is installed, by looking for its
    /// <c>SKILL.md</c> where each AI agent client the Unity CLI installs skills for reads them.
    /// </summary>
    static class SkillInfoCommand
    {
        const string Group = "editor";

        internal const string SkillName = "unity-pipeline";

        const string k_SkillFile = "SKILL.md";
        const string k_InstallCommand = "unity skill install <client> --skill " + SkillName;
        const string k_PackageInstallCommand = "unity pipeline install";
        internal const string BundledSkillPath = ".claude/skills/" + SkillName + "/" + k_SkillFile;
        const string k_PluginGuide = "The package bundles " + BundledSkillPath +
            " for Unity CLI. This scan counts only standalone client installations. " +
            "For AI assistance, enable Unity's official unity-agent-plugin in your client and use using-unity. " +
            "https://github.com/Unity-Technologies/unity-agent-plugin#install";

        /// <summary>
        /// Each client's skills folders, as the Unity CLI's <c>skill install</c> writes them: under the
        /// user's home (or, for OpenCode, the XDG config folder) and under the project.
        /// </summary>
        static readonly (string Client, string[] User, string[] Project)[] k_Clients =
        {
            ("claude-code", new[] { ".claude", "skills" }, new[] { ".claude", "skills" }),
            ("grok", new[] { ".grok", "skills" }, new[] { ".grok", "skills" }),
            ("cursor", new[] { ".cursor", "skills" }, new[] { ".cursor", "skills" }),
            ("windsurf", new[] { ".codeium", "windsurf", "skills" }, new[] { ".windsurf", "skills" }),
            ("vscode", new[] { ".copilot", "skills" }, new[] { ".github", "skills" }),
            ("cline", new[] { ".cline", "skills" }, new[] { ".cline", "skills" }),
            ("codex", new[] { ".agents", "skills" }, new[] { ".agents", "skills" }),
            ("opencode", null, new[] { ".opencode", "skills" }),
            ("antigravity", new[] { ".gemini", "config", "skills" }, new[] { ".agents", "skills" }),
            ("qwen", new[] { ".qwen", "skills" }, new[] { ".qwen", "skills" }),
        };

        [CliGroupCommand(Group, "List standalone unity-pipeline skill files. The bundled skill and agent plugin are separate from this scan.",
            Tags = new[] { "editor" }, Effect = CommandEffect.ReadOnly)]
        internal static ExitCode SkillInfo(CommandContext cmd)
        {
            var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            var project = Path.GetDirectoryName(Application.dataPath);
            var info = Describe(home, project, Environment.GetEnvironmentVariable("XDG_CONFIG_HOME"));

            // The human format reads as sentences; every other format gets the result itself.
            var current = CommandExecutionContext.Current;
            if (current?.Result is ResultWriter writer && writer.Format == OutputFormat.Human && current.Std != null)
                cmd.Std.Out.Write(HumanText(info));
            else
                cmd.Result.Write(info);
            return ExitCode.Success;
        }

        /// <summary>
        /// Looks for the skill under <paramref name="home"/>, and under <paramref name="project"/> and
        /// each folder above it up to its repository root, where an agent started in the repository
        /// reads it. OpenCode's user folder is under <paramref name="xdgConfigHome"/>, or
        /// <c>~/.config</c> when it is empty.
        /// </summary>
        internal static SkillInfoResponse Describe(string home, string project, string xdgConfigHome)
        {
            var response = new SkillInfoResponse
            {
                InstallCommand = k_InstallCommand,
                PackageInstallCommand = k_PackageInstallCommand,
            };
            var config = string.IsNullOrEmpty(xdgConfigHome) ? Path.Combine(home ?? "", ".config") : xdgConfigHome;
            var projectFolders = ProjectFolders(project);
            foreach (var (client, user, inProject) in k_Clients)
            {
                var userFolder = user == null ? Path.Combine(config, "opencode", "skills") : Combine(home, user);
                Add(response, client, "user", userFolder);
                foreach (var folder in projectFolders)
                    Add(response, client, "project", Combine(folder, inProject));
            }

            response.Installed = response.Locations.Count > 0;
            // The plugin exposes using-unity. Its installation is independent of this file scan.
            response.Message = (response.Installed
                ? $"Found standalone {SkillName} skill files. "
                : $"No standalone {SkillName} skill files found. ") + k_PluginGuide;
            return response;
        }

        /// <summary>
        /// The text the human format prints: whether the skill is installed and where, or how to
        /// install it.
        /// </summary>
        internal static string HumanText(SkillInfoResponse info)
        {
            var text = new StringBuilder().AppendLine(info.Message);
            foreach (var location in info.Locations)
                text.AppendLine($"  {string.Join(", ", location.Clients)} ({location.Scope}): {location.Path}");
            return text.ToString();
        }

        /// <summary>
        /// <paramref name="project"/>, then each folder above it up to the repository root (the first
        /// one holding <c>.git</c>). Only the project when it is not inside a repository.
        /// </summary>
        static List<string> ProjectFolders(string project)
        {
            var folders = new List<string>();
            if (string.IsNullOrEmpty(project))
                return folders;
            for (var folder = new DirectoryInfo(project); folder != null; folder = folder.Parent)
            {
                folders.Add(folder.FullName);
                if (Directory.Exists(Path.Combine(folder.FullName, ".git")) || File.Exists(Path.Combine(folder.FullName, ".git")))
                    return folders;
            }
            return new List<string> { project };
        }

        static void Add(SkillInfoResponse response, string client, string scope, string skillsFolder)
        {
            if (string.IsNullOrEmpty(skillsFolder))
                return;
            var file = Path.Combine(skillsFolder, SkillName, k_SkillFile);
            if (!File.Exists(file))
                return;
            var path = file.Replace('\\', '/');
            var location = response.Locations.Find(l => l.Path == path);
            if (location == null)
            {
                location = new SkillLocation { Scope = scope, Path = path };
                response.Locations.Add(location);
            }
            location.Clients.Add(client);
        }

        static string Combine(string root, string[] parts)
        {
            if (string.IsNullOrEmpty(root))
                return null;
            var path = root;
            foreach (var part in parts)
                path = Path.Combine(path, part);
            return path;
        }
    }
}
