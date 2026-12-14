// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher.Platform;

/// <summary>Windows: requirements come from winget, runners are built with MSVC and started directly.</summary>
public sealed class WindowsPlatform : IPlatform
{
    private readonly DependencyService _dependencies = new();

    public Task<bool> EnsureDependencyAsync(Dependency dependency, Action<string> log, CancellationToken ct) =>
        _dependencies.EnsureAsync(dependency, log, ct);

    public async Task<bool> EnsureBuildRequirementsAsync(RunnerProfile p, Action<string> log, CancellationToken ct)
    {
        foreach (var dependency in p.Dependencies)
        {
            if (!await _dependencies.EnsureAsync(dependency, log, ct)) return false;
        }
        // Rust needs the MSVC linker AND the Windows SDK libraries; Build Tools installed by hand often lack the SDK.
        if (p.Dependencies.Any(d => d.Check == "vsbuildtools") && !await DependencyService.EnsureWindowsSdkAsync(log, ct))
            return false;
        return true;
    }

    public async Task<bool> RunBuildCommandsAsync(RunnerProfile p, string dir, Action<string> log, CancellationToken ct)
    {
        var buildEnv = await AgilityService.BuildEnvironmentAsync(log, dir, ct);
        var vcvars = await DependencyService.FindVcvars64Async(ct) ?? FindVcvars64();
        // No vcvars64.bat (a Visual Studio layout that lacks it): LIB and INCLUDE are set from the MSVC and Windows SDK folders.
        var manualEnv = vcvars == null ? DependencyService.FindMsvcEnvironment(null) : null;
        if (vcvars == null && manualEnv == null)
            log("[!!] vcvars64.bat was not found and the MSVC / Windows SDK folders could not be used: the build may fail to find link.exe or msvcrt.lib.");
        else if (manualEnv != null)
            log("[..] vcvars64.bat was not found: using the MSVC and Windows SDK folders directly.");
        var buildScript = Path.Combine(Path.GetTempPath(), "AmericasLauncher-build.cmd");
        foreach (var command in p.BuildCommands)
        {
            log($"> {command}");
            // Run through a script file instead of one long "cmd /c" line: no quoting surprises with "(x86)" paths,
            // vcvars' own noise ("The system cannot find the file specified.") is hidden, and a missing LIB is reported.
            var lines = new List<string> { "@echo off", "chcp 65001 >NUL" };
            if (vcvars != null)
            {
                lines.Add("set \"VSCMD_SKIP_SENDTELEMETRY=1\"");
                lines.Add($"call \"{vcvars}\" >NUL 2>&1");
                lines.Add("if not defined LIB echo [!!] vcvars did not set LIB: the Windows SDK or C++ tools are not installed correctly.");
            }
            if (manualEnv is { } env)
            {
                lines.Add($"set \"LIB={env.Lib};%LIB%\"");
                lines.Add($"set \"INCLUDE={env.Include};%INCLUDE%\"");
            }
            // The build commands use "rustup" and "cargo +toolchain", which only rustup's proxies understand. Put
            // rustup's bin folder first so another cargo on PATH (Chocolatey, MSYS2, a standalone Rust) is not used.
            lines.Add("set \"AL_CARGO_BIN=%USERPROFILE%\\.cargo\\bin\"");
            lines.Add("if defined CARGO_HOME set \"AL_CARGO_BIN=%CARGO_HOME%\\bin\"");
            lines.Add("if exist \"%AL_CARGO_BIN%\\rustup.exe\" set \"PATH=%AL_CARGO_BIN%;%PATH%\"");
            lines.Add(command);
            lines.Add("exit /b %ERRORLEVEL%");
            await File.WriteAllLinesAsync(buildScript, lines, new System.Text.UTF8Encoding(false), ct);

            var duplicateSymbols = false;
            void BuildLog(string line)
            {
                if (line.Contains("LNK2005", StringComparison.Ordinal) || line.Contains("LNK1169", StringComparison.Ordinal))
                    duplicateSymbols = true;
                log(line);
            }

            var code = await ProcessRunner.RunAsync("cmd.exe", $"/d /c \"\"{buildScript}\"\"", dir, BuildLog, ct, buildEnv);
            if (code != 0 && duplicateSymbols && buildEnv != null)
            {
                // The runner already defines the Agility SDK symbols (its source was not recognised): link without
                // the launcher's exports object and use the runner's own runtime version.
                log("[!!] Duplicate D3D12SDKVersion / D3D12SDKPath symbols: the runner exports them itself. Building again without the launcher's exports.");
                buildEnv = null;
                code = await ProcessRunner.RunAsync("cmd.exe", $"/d /c \"\"{buildScript}\"\"", dir, log, ct, null);
            }
            if (code != 0)
            {
                log($"[!!] Command failed with exit code {code}.");
                if (code == 1181 || !DependencyService.HasWindowsSdk())
                    log("[!!] LNK1181 means the linker cannot find a system library. Install \"Windows 11 SDK\" (or Windows 10 SDK) " +
                        "with the Visual Studio Installer (Modify on Build Tools), then run Install / Update (or Build) again.");
                return false;
            }
        }
        return true;
    }

    public string ExeRelativePath(RunnerProfile p) => p.Exe;

    public string RunnerLocalAppData => Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

    public string ToRunnerPath(string hostPath) => hostPath;

    public string FromUserPath(string input)
    {
        var path = PathInput.Clean(input);
        if (path.StartsWith("file://", StringComparison.OrdinalIgnoreCase) && Uri.TryCreate(path, UriKind.Absolute, out var uri))
            path = uri.LocalPath;
        return path.Replace('/', '\\');
    }

    public ProcessStartInfo GameStartInfo(string exe, string args, string workDir, string logPath)
    {
        // The game's output goes straight into a log file (cmd redirects it), NOT through a pipe owned by the launcher.
        // With a pipe, a slow reader (the launcher's UI) fills the small pipe buffer and the game's logging threads
        // block inside victory.exe. A file never blocks the game, and the game also survives the launcher closing.
        var psi = new ProcessStartInfo
        {
            FileName = Environment.GetEnvironmentVariable("ComSpec") ?? "cmd.exe",
            Arguments = "/d /c \"\"%AL_EXE%\" %AL_ARGS% >>\"%AL_LOG%\" 2>&1\"",
            WorkingDirectory = workDir,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardInput = true   // the Launch log's input box writes to the game
        };
        psi.Environment["AL_EXE"] = exe;
        psi.Environment["AL_ARGS"] = args;
        psi.Environment["AL_LOG"] = logPath;
        return psi;
    }

    public Task<bool> PrepareAsync(Action<string> log, CancellationToken ct) => Task.FromResult(true);

    public ProcessStartInfo ExeStartInfo(string exe, string args, string workDir, bool game = false) =>
        new(exe, args) { WorkingDirectory = workDir, UseShellExecute = false };

    public List<Process> FindRunnerProcesses(string exePath)
    {
        exePath = Path.GetFullPath(exePath);
        var found = new List<Process>();
        foreach (var proc in Process.GetProcessesByName(Path.GetFileNameWithoutExtension(exePath)))
        {
            try
            {
                var path = proc.MainModule?.FileName;
                if (path != null && string.Equals(Path.GetFullPath(path), exePath, StringComparison.OrdinalIgnoreCase))
                {
                    found.Add(proc);
                    continue;
                }
            }
            catch { /* access denied, or the process already exited */ }

            proc.Dispose();
        }
        return found;
    }

    public void AfterStop(Action<string>? log) { }

    public string? LaunchProblem() => null;

    public IReadOnlyList<string> LaunchWarnings(RunnerProfile p) => [];

    public void OpenFolder(string path) =>
        Process.Start(new ProcessStartInfo("explorer.exe", $"\"{path}\"") { UseShellExecute = true });

    public void OpenUrl(string url)
    {
        if (WebLink.IsWeb(url)) Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
    }

    private static string? FindVcvars64()
    {
        var pf86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
        var pf = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
        string[] roots = [pf86, pf];
        string[] years = ["2022", "2019", "18"];
        string[] editions = ["BuildTools", "Community", "Professional", "Enterprise"];

        foreach (var root in roots)
        {
            if (string.IsNullOrEmpty(root)) continue;
            foreach (var year in years)
            {
                foreach (var ed in editions)
                {
                    var candidate = Path.Combine(root, "Microsoft Visual Studio", year, ed, "VC", "Auxiliary", "Build", "vcvars64.bat");
                    if (File.Exists(candidate)) return candidate;
                }
            }
        }
        return null;
    }
}
