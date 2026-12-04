// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using AmericasLauncher.Models;

namespace AmericasLauncher.Platform;

/// <summary>
/// Everything the launcher does differently on Windows and on Linux. The runners are always Windows programs:
/// on Windows they are built with MSVC and started directly, on Linux they are cross-compiled with cargo-xwin and
/// started through Proton (umu-run).
/// </summary>
public interface IPlatform
{
    /// <summary>Makes sure one requirement from runners.json is there (Windows installs it with winget).</summary>
    Task<bool> EnsureDependencyAsync(Dependency dependency, Action<string> log, CancellationToken ct);

    /// <summary>Checks or installs everything <paramref name="p"/>'s build needs.</summary>
    Task<bool> EnsureBuildRequirementsAsync(RunnerProfile p, Action<string> log, CancellationToken ct);

    /// <summary>Runs <paramref name="p"/>'s build commands in <paramref name="sourceDir"/>. True when every command succeeded.</summary>
    Task<bool> RunBuildCommandsAsync(RunnerProfile p, string sourceDir, Action<string> log, CancellationToken ct);

    /// <summary>Where the built exe ends up, relative to the source folder (the "exe" field, adjusted for the build).</summary>
    string ExeRelativePath(RunnerProfile p);

    /// <summary>The folder the runners know as %LOCALAPPDATA%, as a path on this machine.</summary>
    string RunnerLocalAppData { get; }

    /// <summary>A path on this machine as the runner (a Windows program) sees it.</summary>
    string ToRunnerPath(string hostPath);

    /// <summary>
    /// A path typed or pasted by the user as a path on this machine. Linux accepts both kinds: Windows paths as the
    /// runners see them (C:\…, Z:\…, C:/…) and Linux paths (/home/…, ~/…), with or without quotes or file://.
    /// </summary>
    string FromUserPath(string input);

    /// <summary>
    /// How to start a runner exe with <paramref name="args"/> (a Windows command line) so that its output is appended
    /// to <paramref name="logPath"/> and its standard input can be written to.
    /// </summary>
    ProcessStartInfo GameStartInfo(string exe, string args, string workDir, string logPath);

    /// <summary>
    /// Gets ready to start Windows programs: Linux sets up the launcher's Wine prefix the first time (about ten
    /// seconds). False when that failed (said in <paramref name="log"/>).
    /// </summary>
    Task<bool> PrepareAsync(Action<string> log, CancellationToken ct);

    /// <summary>
    /// How to start a prebuilt Windows program the launcher downloaded (darner.exe, leila.exe, Foxhound.exe) with
    /// <paramref name="args"/> (a Windows command line). Output and input are not redirected; the caller may.
    /// <paramref name="game"/>: the program runs the game (Linux then adds MangoHud, GameMode and gamescope when
    /// they are turned on); false for a tool with its own window.
    /// </summary>
    ProcessStartInfo ExeStartInfo(string exe, string args, string workDir, bool game = false);

    /// <summary>Running processes started from <paramref name="exePath"/>. The caller disposes them.</summary>
    List<Process> FindRunnerProcesses(string exePath);

    /// <summary>Called after the game and the runner's processes were stopped (Linux stops the Wine prefix too).</summary>
    void AfterStop(Action<string>? log);

    /// <summary>Why the game cannot be started at all (shown instead of starting), or null.</summary>
    string? LaunchProblem();

    /// <summary>Things that may go wrong at launch, written to the log before the game starts.</summary>
    IReadOnlyList<string> LaunchWarnings(RunnerProfile p);

    void OpenFolder(string path);
    /// <summary>Opens a web address in the browser. Anything that is not http(s) is ignored: see <see cref="WebLink"/>.</summary>
    void OpenUrl(string url);
}

/// <summary>The platform the launcher runs on.</summary>
public static class Platforms
{
    private static IPlatform? _current;

    public static IPlatform Current => _current ??= OperatingSystem.IsWindows()
        ? new WindowsPlatform()
        : new LinuxPlatform(() => new AppConfig());

    /// <summary>Called once at startup with the loaded settings (Linux reads Proton, prefix and DXC from them).</summary>
    public static void Configure(Func<AppConfig> config) =>
        _current = OperatingSystem.IsWindows() ? new WindowsPlatform() : new LinuxPlatform(config);

    /// <summary>For tests.</summary>
    internal static void Set(IPlatform platform) => _current = platform;
}
