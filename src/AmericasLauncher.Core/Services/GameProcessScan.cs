// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO;

namespace AmericasLauncher.Services;

/// <summary>
/// Finds a runner's game among the running processes on Linux. Under Wine or Proton a Windows program's command line
/// starts with its Windows path (C:\users\steamuser\AppData\Local\CNF-Vodka\vodka.exe) or its Unix path, so the
/// exe's name and the two folders above it are compared, which a different program by the same name does not match.
/// </summary>
public static class GameProcessScan
{
    public sealed record Hit(string Exe, int Pid, DateTime StartedUtc);

    /// <summary>The first running process of one of <paramref name="exes"/>, or null.</summary>
    public static Hit? Find(IReadOnlyList<string> exes, string procRoot = "/proc")
    {
        if (exes.Count == 0 || !Directory.Exists(procRoot)) return null;
        var own = Environment.ProcessId;
        foreach (var dir in Directory.EnumerateDirectories(procRoot))
        {
            if (!int.TryParse(Path.GetFileName(dir), out var pid) || pid == own) continue;
            string[] args;
            try { args = File.ReadAllText(Path.Combine(dir, "cmdline")).Split('\0', StringSplitOptions.RemoveEmptyEntries); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { continue; }
            foreach (var arg in args.Take(2))
                foreach (var exe in exes)
                    if (SameExe(arg, exe))
                        return new Hit(exe, pid, StartTime(pid));
        }
        return null;
    }

    /// <summary>The same exe: its name and the two folders above it, whichever slashes and case.</summary>
    public static bool SameExe(string commandArg, string exe)
    {
        static string[] Tail(string path) =>
            path.Replace('\\', '/').Split('/', StringSplitOptions.RemoveEmptyEntries).TakeLast(3).Select(p => p.ToLowerInvariant()).ToArray();
        if (!commandArg.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) return false;
        var a = Tail(commandArg);
        var b = Tail(exe);
        return a.Length == 3 && b.Length == 3 && a.SequenceEqual(b);
    }

    private static DateTime StartTime(int pid)
    {
        try
        {
            using var process = Process.GetProcessById(pid);
            return process.StartTime.ToUniversalTime();
        }
        catch { return DateTime.UtcNow; }
    }
}
