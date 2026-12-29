// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using AmericasLauncher.Models;

namespace AmericasLauncher.Services;

/// <summary>
/// Tequila (github.com/recompdev/tequila) on Play > Launchers: its own desktop launcher, tequila-launcher.exe, which
/// comes in every release's tequila-win64.zip beside tequila.exe and picks the game, runtimes and settings itself.
/// The launcher installs that release (RunnerService.InstallReleaseAsync: downloaded, checked against the release's
/// SHA256SUMS.txt, unpacked into releases\tequila-launcher) and opens tequila-launcher.exe, through Proton on Linux.
/// It is not one of the runners: Tequila's launcher starts the game itself.
/// </summary>
public static class TequilaLauncher
{
    public const string Name = "Tequila";
    public const string RepoUrl = "https://github.com/recompdev/tequila";
    public const string LauncherExe = "tequila-launcher.exe";

    /// <summary>
    /// What the release installer works with. Its id gives the install folder (releases\tequila-launcher), and its exe
    /// makes the installer record tequila-launcher.exe as the program to start.
    /// </summary>
    public static RunnerProfile Profile { get; } = new()
    {
        Id = "tequila-launcher", Name = Name, GitUrl = RepoUrl, Exe = LauncherExe,
    };

    /// <summary>Where Tequila is installed: the release folder, whether it is there yet or not.</summary>
    public static string Folder => RunnerService.ReleaseDir(Profile);

    /// <summary>The installed tequila-launcher.exe, or null when Tequila is not installed (or its folder lost it).</summary>
    public static string? InstalledExe()
    {
        if (RunnerService.ReadRelease(Profile) is not { } release) return null;
        var exe = Path.Combine(Folder, release.Exe);
        if (!string.Equals(Path.GetFileName(exe), LauncherExe, StringComparison.OrdinalIgnoreCase))
            exe = Path.Combine(Path.GetDirectoryName(exe)!, LauncherExe);   // a release whose larger exe was picked
        return File.Exists(exe) ? exe : null;
    }

    /// <summary>The installed release's tag ("v0.8.2"), or "" when Tequila is not installed.</summary>
    public static string InstalledVersion => InstalledExe() != null ? RunnerService.ReadRelease(Profile)?.Tag ?? "" : "";
}
