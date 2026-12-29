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
    /// right-click actions gets them (one that has actions keeps its own, the user's too). The "Play with Darner"
    /// action of older versions goes: Darner is no longer a runner of the launcher's own.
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

        if (RemoveAction(lines, "PlayDarner"))
        {
            changed = true;
            end = lines.FindIndex(start + 1, l => l.TrimStart().StartsWith('['));
            if (end < 0) end = lines.Count;
        }

        var entry = lines.GetRange(start + 1, end - start - 1);
        if (!entry.Any(l => l.StartsWith("Actions", StringComparison.Ordinal)) &&
            !lines.Any(l => l.TrimStart().StartsWith("[Desktop Action ", StringComparison.Ordinal)))
        {
            // After the last key of [Desktop Entry], not after the empty lines that end it.
            var at = end;
            while (at > start + 1 && lines[at - 1].Trim().Length == 0) at--;
            lines.Insert(at, "Actions=PlaySelected;");
            lines.AddRange(
            [
                "",
                "[Desktop Action PlaySelected]",
                "Name=Play with the runner chosen on the Launch page",
                $"Exec=\"{run}\" --launch",
            ]);
            changed = true;
        }
        return changed ? string.Join("\n", lines) + "\n" : null;
    }

    /// <summary>Takes one action out: its group (and the empty line before it), and its id in "Actions=".</summary>
    private static bool RemoveAction(List<string> lines, string id)
    {
        var changed = false;
        var group = lines.FindIndex(l => l.Trim() == $"[Desktop Action {id}]");
        if (group >= 0)
        {
            var next = lines.FindIndex(group + 1, l => l.TrimStart().StartsWith('['));
            if (next < 0) next = lines.Count;
            var from = group > 0 && lines[group - 1].Trim().Length == 0 ? group - 1 : group;
            lines.RemoveRange(from, next - from);
            changed = true;
        }
        var actions = lines.FindIndex(l => l.StartsWith("Actions=", StringComparison.Ordinal));
        if (actions < 0) return changed;
        var ids = lines[actions]["Actions=".Length..].Split(';', StringSplitOptions.RemoveEmptyEntries).ToList();
        if (!ids.Remove(id)) return changed;
        // An entry whose only action this was has none left: it gets the launcher's own again.
        if (ids.Count == 0) lines.RemoveAt(actions);
        else lines[actions] = "Actions=" + string.Join(";", ids) + ";";
        return true;
    }

    /// <summary>The most profiles the menu entry lists: a right-click menu is not a place for a long list.</summary>
    public const int MaxProfiles = 8;

    /// <summary>
    /// <paramref name="desktop"/> with one right-click action per profile ("Play: NAME", which starts
    /// <paramref name="run"/> --profile NAME), in place of the ones it had. Other actions stay as they are.
    /// </summary>
    internal static string WithProfiles(string desktop, string run, IReadOnlyList<string> profiles)
    {
        var lines = desktop.Replace("\r\n", "\n").TrimEnd('\n').Split('\n').ToList();
        // The profile actions that are there go: their groups, and their names in "Actions=".
        for (var i = 0; i < lines.Count; i++)
        {
            if (!IsProfileGroup(lines[i])) continue;
            var end = lines.FindIndex(i + 1, l => l.TrimStart().StartsWith('['));
            if (end < 0) end = lines.Count;
            var from = i > 0 && lines[i - 1].Trim().Length == 0 ? i - 1 : i;
            lines.RemoveRange(from, end - from);
            i = from - 1;
        }
        while (lines.Count > 0 && lines[^1].Trim().Length == 0) lines.RemoveAt(lines.Count - 1);
        var names = profiles.Where(n => n.Trim().Length > 0 && !n.Contains('\n')).Take(MaxProfiles).ToList();
        var actions = lines.FindIndex(l => l.StartsWith("Actions=", StringComparison.Ordinal));
        if (actions < 0) return string.Join("\n", lines) + "\n";   // not an entry with actions: nothing to add them to
        var ids = lines[actions]["Actions=".Length..].Split(';', StringSplitOptions.RemoveEmptyEntries)
            .Where(id => !IsProfileId(id)).ToList();
        ids.AddRange(names.Select((_, n) => $"Profile{n + 1}"));
        lines[actions] = "Actions=" + string.Join(";", ids) + ";";
        for (var n = 0; n < names.Count; n++)
            lines.AddRange(["", $"[Desktop Action Profile{n + 1}]", $"Name=Play: {names[n]}", $"Exec=\"{run}\" --profile \"{ExecQuoted(names[n])}\""]);
        return string.Join("\n", lines) + "\n";
    }

    private static bool IsProfileId(string id) => id.StartsWith("Profile", StringComparison.Ordinal) && id.Length > 7 && id[7..].All(char.IsAsciiDigit);

    private static bool IsProfileGroup(string line) =>
        line.StartsWith("[Desktop Action ", StringComparison.Ordinal) && line.EndsWith(']') && IsProfileId(line["[Desktop Action ".Length..^1]);

    /// <summary>A word inside the double quotes of an Exec line: the menu's rules, then the shell-like ones.</summary>
    internal static string ExecQuoted(string word) =>
        word.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("`", "\\`").Replace("$", "\\$").Replace("%", "%%");

    /// <summary>
    /// Brings this install's menu entry up to date: the start through start.sh, the right-click actions and,
    /// when <paramref name="profiles"/> is given, one action per profile. Never throws.
    /// </summary>
    public static void Refresh(IReadOnlyList<string>? profiles = null)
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
            var before = File.ReadAllText(file);
            if (!IsOwn(before, exe, hasStarter ? starter : null)) return;
            var updated = Updated(before, exe, hasStarter ? starter : null) ?? before;
            if (profiles != null) updated = WithProfiles(updated, hasStarter ? starter : exe, profiles);
            if (updated.TrimEnd('\n') == before.Replace("\r\n", "\n").TrimEnd('\n')) return;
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

    /// <summary>The entry starts this install: its Exec is <paramref name="exe"/> or <paramref name="starter"/>.</summary>
    internal static bool IsOwn(string desktop, string exe, string? starter)
    {
        var lines = desktop.Replace("\r\n", "\n").Split('\n');
        var start = Array.FindIndex(lines, l => l.Trim() == "[Desktop Entry]");
        if (start < 0) return false;
        for (var i = start + 1; i < lines.Length && !lines[i].TrimStart().StartsWith('['); i++)
            if (lines[i].StartsWith("Exec=", StringComparison.Ordinal))
                return lines[i]["Exec=".Length..].Trim().Trim('"') is var program && (program == exe || program == starter);
        return false;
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
