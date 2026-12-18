---
uid: connect-to-unity
---
# Connect to Unity from the command line

Connect the Unity CLI to an open Unity Editor or a running development Player, so you can run Pipeline commands against it.

## Prerequisites

- Install [Unity CLI](https://docs.unity.com/en-us/unity-cli) on the host and [the backport](../README.md#install) in the project. These examples were checked with CLI 1.4.0.
- To connect to the Editor: a project open in the Unity Editor, with the Pipeline server running. The server starts with the Editor by default. To start it manually, refer to [Manage the Editor server](#manage-the-editor-server).

## Connect to the Editor

The CLI can find the Editor automatically from your project folder, or you can point it at a specific project.

### Connect from your project folder

To connect to a running Editor, run `unity command` from inside your Unity project folder with no group or command name.

```bash
# Auto-discover a Unity instance from the current directory and list its command groups
unity command
```

The CLI finds the running Editor and lists its command groups.

### Connect to a specific project

If you're not in the project folder, or you have more than one project open, use `--project-path` to specify the project:

```bash
# Connect to a specific project
unity command --project-path /path/to/your/unity/project
```

The CLI finds the running Editor and lists its command groups.

## Connect to a running development Player

The runtime server runs in a development Player build with the Pipeline server enabled. To build one, refer to [Run Pipeline in a development build](run-in-development-build.md).

To connect to a running development Player, add one of these options to `unity command`:

- `--runtime`: connect by the Player's process name, for example, `MyGame.exe`.
- `--runtime-path`: connect by the Player's location. On Windows and Linux, use the folder that contains the executable. On macOS, use the `.app` bundle.

Put the option after `command` and before the group:

```bash
# By Player process
unity command --runtime MyGame.exe runtime status

# By the Player's location
# Windows: the folder that contains the .exe
unity command --runtime-path "C:\Builds\MyGame" runtime status

# macOS: the .app bundle
unity command --runtime-path "/Users/me/Builds/MyGame.app" runtime status

# Linux: the folder that contains the executable
unity command --runtime-path "/home/me/Builds/MyGame" runtime status
```

## Run a command

To run a command, add its group and name to `unity command`:

```bash
unity command editor status
```

Use `unity command <group>` to list the available commands in a group.

## Manage the Editor server

The Editor server starts when the Editor opens, unless you disable **Auto Start**. Use **Project Settings** or the **Window** menu on Unity 2022.3. Unity 6.3+ also has a toolbar toggle.

To manage the server from Project Settings:

1. Navigate to Unity’s main menu and select, **Edit** > **Project Settings** > **Pipeline** > **Editor**.
1. Do one of the following:
    - Select **Start**, **Stop**, or **Restart**.
    - Enable or disable **Auto Start** to change whether the server starts with the Editor.

To manage the server from the main menu: Navigate to Unity’s main menu and select **Window** > **Pipeline** > **Start Server** or **Window** > **Pipeline** > **Stop Server**.

### Use the Pipeline Server toggle

In Unity 6.3 and later, you can also start or stop the server from the **Pipeline Server** toggle on the main toolbar. If the toggle isn't on the toolbar, add it:

1. Right-click (macOS: **Ctrl**+click) an empty area of the toolbar, or open the **More** (**⋮**) menu.
1. Select **Pipeline/Server**.

To start or stop the server, select the **Pipeline Server** toggle.

A green dot means the server is running and a red dot means the server is stopped. To view the port, hover over the toggle.

## Troubleshooting

| Symptom | First checks |
| --- | --- |
| The CLI cannot find an Editor | Check the project path, wait for compilation, inspect Console errors, then check the server in **Window → Pipeline**. |
| The version matches but behavior differs | Run `unity command package list --offline true`. Check the source of `com.unity.pipeline` and look for an embedded copy overriding the dependency. |
| A command is missing | Run `unity command` on the intended Editor or Player. Check [feature requirements](unity-2022-compatibility.md) before changing packages. |
| Connection drops during compilation | A domain reload can restart the server. Use `unity command script recompile --wait` with CLI 1.4.0, then check `editor status`. |

## Additional resources

- [Connectivity](connectivity.md)
- [Introduction to the runtime Pipeline](runtime-setup.md)
- [Command reference](command-reference.md)
