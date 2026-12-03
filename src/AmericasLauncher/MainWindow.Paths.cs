// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Input;
using AmericasLauncher.Platform;

namespace AmericasLauncher;

/// <summary>
/// The path boxes show Windows paths on every system (Linux: C:\… inside the prefix, Z:\… for the rest, as Wine shows
/// them to the runners; the settings keep the real path). Either kind can be typed or pasted (C:\Games\…, "quoted",
/// /home/…, ~/…). Enter or leaving the box takes it; a path that does not exist turns the box red and says so.
/// </summary>
public partial class MainWindow
{
    private void HookPathBoxes()
    {
        HookPathBox(GameFolderBox, PathKind.Folder, SetGameFolder);
        HookPathBox(GameExeBox, PathKind.File, SetGameExe);
        HookPathBox(CustomRunnersDirBox, PathKind.Folder, SetCustomRunnersDir);
        HookPathBox(CustomCacheDirBox, PathKind.Folder, SetCustomCacheDir);
        HookPathBox(WinePrefixBox, PathKind.NewFolder, folder =>
        {
            _config.WinePrefix = folder;
            _configService.Save(_config);
            InitLinuxSettings();
        });
        HookPathBox(DxcDirBox, PathKind.Folder, folder =>
        {
            _config.DxcDir = folder;
            _configService.Save(_config);
            InitLinuxSettings();
        });
        // FoxHound reads these itself, so they are kept as Windows paths (Z:\… on Linux); either kind can be typed.
        HookRunnerPathBox(FoxGameExeBox);
        HookRunnerPathBox(FoxStreamlineBox);
    }

    private enum PathKind { File, Folder, NewFolder }

    private void HookPathBox(TextBox box, PathKind kind, Action<string> apply)
    {
        string? before = null;   // the text when the box got the focus: unchanged text is not saved again
        void Take()
        {
            var typed = box.Text ?? "";
            if (typed.Trim().Length == 0 || typed == before) return;
            var path = Platforms.Current.FromUserPath(typed);
            var exists = kind switch
            {
                PathKind.File => File.Exists(path),
                PathKind.Folder => Directory.Exists(path),
                _ => Path.IsPathRooted(path)   // a new prefix may not exist yet; it is created at the first start
            };
            box.Classes.Set("error", !exists);
            if (!exists)
            {
                ToolTip.SetTip(box, (kind == PathKind.File ? "File not found: " : "Folder not found: ") + Win(path));
                return;
            }
            ToolTip.SetTip(box, null);
            apply(path);
            box.Text = before = Win(path);
        }
        box.GotFocus += (_, _) => before = box.Text;
        box.LostFocus += (_, _) => Take();
        box.KeyDown += (_, e) =>
        {
            if (e.Key != Key.Enter) return;
            e.Handled = true;
            Take();
        };
    }

    private static void HookRunnerPathBox(TextBox box)
    {
        void Normalize()
        {
            var typed = box.Text ?? "";
            if (typed.Trim().Length == 0) return;
            var runnerPath = Platforms.Current.ToRunnerPath(Platforms.Current.FromUserPath(typed));
            if (runnerPath != typed) box.Text = runnerPath;
        }
        box.LostFocus += (_, _) => Normalize();
        box.KeyDown += (_, e) => { if (e.Key == Key.Enter) Normalize(); };
    }

    /// <summary>
    /// A path as the launcher shows it: the Windows form on every system (Linux: as Wine shows it to the runners,
    /// C:\… inside the prefix and Z:\… for the rest). The settings keep the real path.
    /// </summary>
    private static string Win(string? path) =>
        string.IsNullOrEmpty(path) ? "" : Platforms.Current.ToRunnerPath(path);
}
