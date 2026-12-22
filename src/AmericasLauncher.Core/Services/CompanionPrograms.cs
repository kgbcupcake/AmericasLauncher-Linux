// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO;
using AmericasLauncher.Platform;

namespace AmericasLauncher.Services;

/// <summary>
/// The companion programs of installed Portwatch mods (GTA VI Rich Presence's Discord bridge): each sits in a
/// companion-NAME folder beside its runner's exe (<see cref="PortwatchPackage.CompanionProgram"/>). While that runner's
/// game runs, its enabled companions run too; when the game ends, or another one starts, they are stopped. Whatever
/// started the game (Launch, a runner page, a game found running) is followed through the Now Playing check.
/// </summary>
internal static class CompanionPrograms
{
    private static readonly object Gate = new();
    private static readonly List<(Process Process, string Name)> Running = new();
    private static string? _game;

    /// <summary>Called with the running game's exe (null when none runs): starts or stops companions when that changes.</summary>
    internal static void Sync(string? gameExe, Action<string> log)
    {
        string? game = null;
        try { if (!string.IsNullOrEmpty(gameExe)) game = Path.GetFullPath(gameExe); }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException) { }
        lock (Gate)
        {
            if (string.Equals(game, _game, StringComparison.Ordinal)) return;
            StopLocked(log);
            _game = game;
            if (game == null) return;
            foreach (var program in For(game, PortwatchInstalls.Load()))
                StartLocked(program, log);
        }
    }

    /// <summary>Stops every companion (the launcher is closing).</summary>
    internal static void StopAll(Action<string>? log = null)
    {
        lock (Gate)
        {
            StopLocked(log ?? (_ => { }));
            _game = null;
        }
    }

    /// <summary>The enabled companion programs installed beside <paramref name="gameExe"/> that are on disk.</summary>
    internal static List<string> For(string gameExe, IEnumerable<PortwatchInstall> installs)
    {
        var bin = Path.GetDirectoryName(Path.GetFullPath(gameExe));
        if (bin == null) return [];
        return installs.Where(i => i.Enabled)
            .SelectMany(i => i.Files.Select(f => f.Path))
            .Where(PortwatchPackage.IsCompanionProgram)
            .Where(p => string.Equals(Path.GetDirectoryName(Path.GetDirectoryName(p)), bin, StringComparison.OrdinalIgnoreCase))
            .Where(File.Exists)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    /// <summary>How a companion is started: a Python bridge with the system's python3, a Windows program like the game.</summary>
    internal static ProcessStartInfo? StartInfo(string program, Func<string, string?> findTool)
    {
        var folder = Path.GetDirectoryName(program)!;
        if (program.EndsWith(".py", StringComparison.OrdinalIgnoreCase))
        {
            if (OperatingSystem.IsWindows() || findTool("python3") is not { } python) return null;
            var psi = new ProcessStartInfo(python) { WorkingDirectory = folder, UseShellExecute = false };
            psi.ArgumentList.Add(program);
            return psi;
        }
        if (OperatingSystem.IsWindows())
            return new ProcessStartInfo(program) { WorkingDirectory = folder, UseShellExecute = false };
        // In the game's Wine prefix, beside the game.
        return Platforms.Current.ExeStartInfo(program, "", folder);
    }

    private static void StartLocked(string program, Action<string> log)
    {
        var name = Path.GetFileName(program);
        try
        {
            if (StartInfo(program, FindOnPath) is not { } psi)
            {
                log($"[Companion] {name} needs Python 3 (python3). Install it from your distribution's packages to use this mod.");
                return;
            }
            psi.RedirectStandardOutput = psi.RedirectStandardError = true;
            psi.RedirectStandardInput = true;   // nothing waits for the player's typing (a "Press Enter" at the end)
            var process = new Process { StartInfo = psi, EnableRaisingEvents = true };
            process.OutputDataReceived += (_, e) => { if (!string.IsNullOrWhiteSpace(e.Data)) log($"[{name}] {e.Data}"); };
            process.ErrorDataReceived += (_, e) => { if (!string.IsNullOrWhiteSpace(e.Data)) log($"[{name}] {e.Data}"); };
            process.Start();
            process.StandardInput.Close();
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();
            Running.Add((process, name));
            log($"[Companion] Started {name} with the game.");
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or IOException or InvalidOperationException)
        {
            log($"[Companion] Could not start {name}: {ex.Message}");
        }
    }

    private static void StopLocked(Action<string> log)
    {
        foreach (var (process, name) in Running)
        {
            try
            {
                if (!process.HasExited)
                {
                    process.Kill(entireProcessTree: true);
                    log($"[Companion] Stopped {name}.");
                }
            }
            catch (Exception ex) when (ex is InvalidOperationException or System.ComponentModel.Win32Exception) { /* already ended */ }
            finally { process.Dispose(); }
        }
        Running.Clear();
    }

    private static string? FindOnPath(string tool)
    {
        foreach (var dir in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
        {
            var candidate = Path.Combine(dir, tool);
            if (File.Exists(candidate)) return candidate;
        }
        return null;
    }
}
