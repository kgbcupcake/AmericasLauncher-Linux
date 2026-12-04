// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO;

namespace AmericasLauncher.Services;

/// <summary>
/// The launcher's entry in the application menu (~/.local/share/applications/americas-launcher.desktop, written by
/// scripts/install-linux.sh). An update from inside the launcher only replaces the program's files, so an entry
/// written by an older version would never get what a newer one adds to it: the right-click actions that start a
/// runner right away. At its start the launcher adds them to an entry that is its own and has none.
/// </summary>
public static class LinuxMenuEntry
{
    public static string DesktopFile => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "applications", "americas-launcher.desktop");

    /// <summary>
    /// <paramref name="desktop"/> with the right-click actions added, or null when there is nothing to do: it is the
    /// entry of another install (its Exec is not <paramref name="exe"/>), or it has actions already (the user's too).
    /// </summary>
    internal static string? WithActions(string desktop, string exe)
    {
        var lines = desktop.Replace("\r\n", "\n").TrimEnd('\n').Split('\n').ToList();
        var start = lines.FindIndex(l => l.Trim() == "[Desktop Entry]");
        if (start < 0) return null;
        var end = lines.FindIndex(start + 1, l => l.TrimStart().StartsWith('['));
        if (end < 0) end = lines.Count;
        var entry = lines.GetRange(start + 1, end - start - 1);
        if (entry.Any(l => l.StartsWith("Actions", StringComparison.Ordinal))) return null;
        if (lines.Any(l => l.TrimStart().StartsWith("[Desktop Action ", StringComparison.Ordinal))) return null;
        var exec = entry.FirstOrDefault(l => l.StartsWith("Exec=", StringComparison.Ordinal));
        if (exec == null || exec["Exec=".Length..].Trim().Trim('"') != exe) return null;

        // After the last key of [Desktop Entry], not after the empty lines that end it.
        var at = end;
        while (at > start + 1 && lines[at - 1].Trim().Length == 0) at--;
        lines.Insert(at, "Actions=PlayDarner;PlaySelected;");
        lines.AddRange(
        [
            "",
            "[Desktop Action PlayDarner]",
            "Name=Play with Darner",
            $"Exec=\"{exe}\" --launch darner",
            "",
            "[Desktop Action PlaySelected]",
            "Name=Play with the runner chosen on the Launch page",
            $"Exec=\"{exe}\" --launch",
        ]);
        return string.Join("\n", lines) + "\n";
    }

    /// <summary>Adds the actions to this install's menu entry when it has none. Never throws.</summary>
    public static void Refresh()
    {
        if (!OperatingSystem.IsLinux()) return;
        try
        {
            var file = DesktopFile;
            if (!File.Exists(file)) return;
            var exe = Path.Combine(LauncherUpdateService.InstallDir, "AmericasLauncher");
            if (WithActions(File.ReadAllText(file), exe) is not { } updated) return;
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
