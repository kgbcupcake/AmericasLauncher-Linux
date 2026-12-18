// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;

namespace AmericasLauncher.Services;

/// <summary>
/// Proton starts a game as "start.exe /exec &lt;game exe&gt; &lt;args&gt;". When the game closes, that start.exe is sometimes
/// left behind on its own: its Proton container is gone, so systemd (or init) has adopted it, and it sleeps forever with
/// the game's command line, game_scarlett_master.exe included. Discord's game detection reads that command line and
/// shows the game as played since the wrapper started (hours later, "playing for 10 hours"). This finds such
/// wrappers of a runner's exe, so they can be closed once no game is running. A start.exe whose parent is still Proton
/// (a game that runs) is never one.
/// </summary>
public static class WineLeftovers
{
    /// <summary>The pids of orphaned "start.exe /exec &lt;one of exes&gt;" processes.</summary>
    public static List<int> FindOrphanedStarts(IReadOnlyList<string> exes, string procRoot = "/proc")
    {
        var found = new List<int>();
        if (exes.Count == 0 || !Directory.Exists(procRoot)) return found;
        foreach (var dir in Directory.EnumerateDirectories(procRoot))
        {
            if (!int.TryParse(Path.GetFileName(dir), out var pid)) continue;
            string[] args;
            try { args = File.ReadAllText(Path.Combine(dir, "cmdline")).Split('\0', StringSplitOptions.RemoveEmptyEntries); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { continue; }
            if (args.Length < 3 || !IsStartExe(args[0]) || !args[1].Equals("/exec", StringComparison.OrdinalIgnoreCase)) continue;
            if (!exes.Any(exe => GameProcessScan.SameExe(args[2], exe))) continue;
            if (IsOrphan(procRoot, dir)) found.Add(pid);
        }
        return found;
    }

    private static bool IsStartExe(string arg) =>
        arg.Replace('\\', '/').Split('/').Last().Equals("start.exe", StringComparison.OrdinalIgnoreCase);

    /// <summary>Adopted by init (pid 1) or by a systemd user manager: what is left when its Proton container ended.</summary>
    private static bool IsOrphan(string procRoot, string dir)
    {
        try
        {
            // /proc/<pid>/stat: "pid (comm) state ppid ..."; comm may hold spaces or brackets, so read after the last ')'.
            var stat = File.ReadAllText(Path.Combine(dir, "stat"));
            var rest = stat[(stat.LastIndexOf(')') + 1)..].Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (rest.Length < 2 || !int.TryParse(rest[1], out var ppid)) return false;
            if (ppid <= 1) return true;
            var comm = File.ReadAllText(Path.Combine(procRoot, ppid.ToString(), "comm")).Trim();
            return comm == "systemd";
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentOutOfRangeException) { return false; }
    }

    /// <summary>Closes the given processes. Returns how many were closed.</summary>
    public static int Close(IEnumerable<int> pids)
    {
        var closed = 0;
        foreach (var pid in pids)
        {
            try
            {
                using var p = Process.GetProcessById(pid);
                p.Kill();
                closed++;
            }
            catch (Exception e) when (e is ArgumentException or InvalidOperationException or System.ComponentModel.Win32Exception) { /* already gone */ }
        }
        return closed;
    }
}
