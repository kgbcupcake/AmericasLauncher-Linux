// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using Microsoft.Win32;

namespace AmericasLauncher.Services;

internal static class GitInstallation
{
    internal static bool IsGit(string command) =>
        command.Equals("git", StringComparison.OrdinalIgnoreCase) ||
        command.Equals("git.exe", StringComparison.OrdinalIgnoreCase);

    // Use the same executable for the card, the dependency check and git operations. An installer
    // can finish while the launcher is open, so don't cache a missing or removed installation.
    // Linux has no registry or Git for Windows: there Registry.CurrentUser is null, and reading it crashed every
    // git command the launcher ran ("Object reference not set to an instance of an object"). Only PATH is searched.
    internal static Task<string?> FindAsync(CancellationToken ct) => Task.Run(
        () => OperatingSystem.IsWindows()
            ? Find(Environment.GetEnvironmentVariable("PATH"), InstallRoots())
            : FindOnPath(Environment.GetEnvironmentVariable("PATH"), ':', "git"), ct);

    internal static string? Find(string? path, IEnumerable<string> roots)
    {
        if (FindOnPath(path, ';', "git.exe") is { } onPath) return onPath;
        foreach (var root in roots)
        {
            if (!Path.IsPathFullyQualified(root)) continue;
            foreach (var subdir in new[] { "cmd", "bin" })
            {
                var file = Path.Combine(root, subdir, "git.exe");
                if (File.Exists(file)) return file;
            }
        }
        return null;
    }

    internal static string? FindOnPath(string? path, char separator, string name)
    {
        foreach (var entry in (path ?? "").Split(separator, StringSplitOptions.RemoveEmptyEntries))
        {
            var dir = entry.Trim().Trim('"');
            if (!Path.IsPathFullyQualified(dir)) continue;
            var file = Path.Combine(dir, name);
            if (File.Exists(file)) return file;
        }
        return null;
    }

    [System.Runtime.Versioning.SupportedOSPlatform("windows")]
    private static IEnumerable<string> InstallRoots()
    {
        foreach (var hive in new[] { Registry.CurrentUser, Registry.LocalMachine })
        {
            string? location;
            try
            {
                using var key = hive.OpenSubKey(@"SOFTWARE\GitForWindows");
                location = key?.GetValue("InstallPath") as string;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Security.SecurityException)
            {
                continue;
            }
            if (!string.IsNullOrWhiteSpace(location)) yield return location;
        }
        yield return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Git");
        yield return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Git");
        yield return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "Git");
    }
}
