// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO;

namespace AmericasLauncher.Services;

/// <summary>
/// The launcher's entry in the application menu (~/.local/share/applications/americas-launcher.desktop, written by
/// scripts/install-linux.sh). An update from inside the launcher only replaces the program's files, so an entry
/// written by an older version would never get what a newer one adds to it: the right-click actions that start a
/// runner right away, and the start through start.sh. At its start the launcher brings an entry that is its own up to date.
/// </summary>
public static class LinuxMenuEntry
{
    public static string DesktopFile => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "applications", "americas-launcher.desktop");

    /// <summary>
    /// <paramref name="desktop"/> brought up to date, or null when there is nothing to do or it is the entry of
    /// another install (its Exec is neither <paramref name="exe"/> nor <paramref name="starter"/>). Two things are
    /// done: every Exec that starts <paramref name="exe"/> starts <paramref name="starter"/> instead (start.sh,
    /// which says so when a library the launcher needs is missing; null: there is none), and an entry without
    /// right-click actions gets them (one that has actions keeps its own, the user's too).
    /// </summary>
    internal static string? Updated(string desktop, string exe, string? starter = null)
    {
        var lines = desktop.Replace("\r\n", "\n").TrimEnd('\n').Split('\n').ToList();
        var start = lines.FindIndex(l => l.Trim() == "[Desktop Entry]");
        if (start < 0) return null;
        var end = lines.FindIndex(start + 1, l => l.TrimStart().StartsWith('['));
        if (end < 0) end = lines.Count;
        var exec = lines.GetRange(start + 1, end - start - 1).FirstOrDefault(l => l.StartsWith("Exec=", StringComparison.Ordinal));
        var program = exec?["Exec=".Length..].Trim().Trim('"');
        if (program == null || (program != exe && program != starter)) return null;

        var changed = false;
        var run = starter ?? exe;
        if (starter != null)
        {
            for (var i = 0; i < lines.Count; i++)
            {
                if (!lines[i].StartsWith($"Exec=\"{exe}\"", StringComparison.Ordinal) && lines[i] != $"Exec={exe}") continue;
                lines[i] = $"Exec=\"{starter}\"" + lines[i][(lines[i].StartsWith("Exec=\"", StringComparison.Ordinal) ? exe.Length + 7 : exe.Length + 5)..];
                changed = true;
            }
        }

        var entry = lines.GetRange(start + 1, end - start - 1);
        if (!entry.Any(l => l.StartsWith("Actions", StringComparison.Ordinal)) &&
            !lines.Any(l => l.TrimStart().StartsWith("[Desktop Action ", StringComparison.Ordinal)))
        {
            // After the last key of [Desktop Entry], not after the empty lines that end it.
            var at = end;
            while (at > start + 1 && lines[at - 1].Trim().Length == 0) at--;
            lines.Insert(at, "Actions=PlayDarner;PlaySelected;");
            lines.AddRange(
            [
                "",
                "[Desktop Action PlayDarner]",
                "Name=Play with Darner",
                $"Exec=\"{run}\" --launch darner",
                "",
                "[Desktop Action PlaySelected]",
                "Name=Play with the runner chosen on the Launch page",
                $"Exec=\"{run}\" --launch",
            ]);
            changed = true;
        }
        return changed ? string.Join("\n", lines) + "\n" : null;
    }

    /// <summary>Brings this install's menu entry up to date. Never throws.</summary>
    public static void Refresh()
    {
        if (!OperatingSystem.IsLinux()) return;
        try
        {
            var file = DesktopFile;
            if (!File.Exists(file)) return;
            var exe = Path.Combine(LauncherUpdateService.InstallDir, "AmericasLauncher");
            var starter = Path.Combine(LauncherUpdateService.InstallDir, "start.sh");
            var hasStarter = File.Exists(starter);
            // An update that lost the file's mode would leave a menu entry that starts nothing.
            if (hasStarter && (File.GetUnixFileMode(starter) & UnixFileMode.UserExecute) == 0)
                File.SetUnixFileMode(starter, File.GetUnixFileMode(starter) | UnixFileMode.UserExecute | UnixFileMode.GroupExecute | UnixFileMode.OtherExecute);
            if (Updated(File.ReadAllText(file), exe, hasStarter ? starter : null) is not { } updated) return;
            var part = file + ".part";
            File.WriteAllText(part, updated);
            File.SetUnixFileMode(part, File.GetUnixFileMode(file));
            File.Move(part, file, overwrite: true);
            // The menu reads the file again by itself on most desktops; these make it sooner where they exist.
            Run("update-desktop-database", Path.GetDirectoryName(file)!);
            Run("kbuildsycoca6", "");
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            LauncherUpdateService.LogProblem("menu entry not updated: " + e.Message);
        }
    }

    private static void Run(string tool, string args)
    {
        try
        {
            using var p = Process.Start(new ProcessStartInfo(tool, args)
            {
                UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true,
            });
            p?.WaitForExit(15000);
        }
        catch (Exception e) when (e is System.ComponentModel.Win32Exception or InvalidOperationException or IOException) { /* not installed */ }
    }
}
