// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using AmericasLauncher.Platform;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Larp Based > Larp More Better (upstream v3.4.8). Installed like the other larp builds (Install last, Install old,
/// Install from a zip file), into larp-more-better beside them, and only from a release whose zip has a SHA-256 on
/// GitHub. On Windows Play runs series-s.cmd or series-x.cmd. On Linux it runs the package's own bin/launch.ps1 with
/// PowerShell 7, which starts larp.exe under Proton with umu-run in the launcher's Wine prefix; its output goes to the
/// log below, and the log box's input goes to it.
/// </summary>
public partial class MainWindow
{
    private bool CnfIsLmb => CnfActive == CnfRunner.Lmb;

    private static string CnfLmbFolder => Path.Combine(Platforms.Current.RunnerLocalAppData, LmbPackage.FolderName);

    /// <summary>The SHA-256 GitHub gave for each LMB zip read from its releases, by download link.</summary>
    private readonly Dictionary<string, string?> _lmbDigests = new(StringComparer.Ordinal);

    private string LmbAssetUrl(System.Text.Json.JsonElement release)
    {
        var (url, sha256) = LmbPackage.Asset(release);
        if (url.Length > 0) _lmbDigests[url] = sha256;
        return url;
    }

    /// <summary>The download must match the SHA-256 GitHub gives for it; a zip without one is not installed (as upstream).</summary>
    private async Task LmbCheckDownloadAsync(string url, string zip)
    {
        if (!_lmbDigests.TryGetValue(url, out var expected) || expected == null)
            throw new InvalidDataException("GitHub gave no SHA-256 for this file, so it was not installed.");
        await using var stream = File.OpenRead(zip);
        var actual = Convert.ToHexString(await System.Security.Cryptography.SHA256.HashDataAsync(stream)).ToLowerInvariant();
        if (actual != expected) throw new InvalidDataException("The download does not match its SHA-256. Nothing was installed.");
        CnfLog("Checked against the SHA-256 GitHub gives for it.");
    }

    /// <summary>
    /// Play for Larp More Better. 0.8.0 and later (larp-launcher.exe beside bin): larp-launcher.exe --play through Proton,
    /// with the hardware reading it gives itself and --profile only when the preset changed (upstream v3.5.2/v3.5.3);
    /// it starts bin\larp.exe and waits for it. Older releases: bin/launch.ps1 with PowerShell 7, as before.
    /// </summary>
    private async Task LmbRunAsync(bool seriesS, string? profile = null)
    {
        var folder = CnfLmbFolder;
        var hasLauncher = LmbPackage.HasLauncher(folder);
        profile ??= seriesS ? "Series S" : "Series X";
        if (!hasLauncher && LmbPackage.LinuxStartProblem(folder, ModFindTool) is { } problem)
        {
            CnfLog("[!] " + problem);
            await LocBox.Show(problem, "Larp More Better", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (string.IsNullOrWhiteSpace(_config.GameFolder) || !Directory.Exists(_config.GameFolder))
        {
            await LocBox.Show("Set the Game Folder in Settings first.", "Larp More Better", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        var cts = new CancellationTokenSource();
        _cnfCts = cts;
        _cnfRunning = true;
        _cnfRunningRunner = CnfRunner.Lmb;
        var tag = _config.CnfLmbTag;
        DiscordRpcService.SetBuild("Larp More Better");
        _cnfNote = null;
        UpdateCnfState();
        DateTime? started = null;
        try
        {
            if (!await Platforms.Current.PrepareAsync(CnfLog, cts.Token)) return;
            CnfWriteGameDir();
            if (Linux is { } linux && D3dCompilerService.NeedsInstall(linux.Prefix))
            {
                CnfLog("d3dcompiler_47.dll in the Wine prefix is missing or too old for larp: installing Microsoft's current one...");
                if (!await linux.InstallD3dCompilerAsync(CnfLog, cts.Token))
                    CnfLog("Larp More Better starts anyway, but the screen may stay black.");
            }
            // Its options grid, Performance switches and Resolution: its launchers clear inherited LARP_* variables, but
            // env.ini in its folder wins last (its docs/environment-variables.md), so they are written there.
            var envValues = CnfService.EnvIniValues(CnfRunnerSwitches, _config.VodkaOptions.GetValueOrDefault(CnfOptionsKey), CnfResolution);
            var envIni = Path.Combine(folder, "env.ini");
            var envText = File.Exists(envIni) ? await File.ReadAllTextAsync(envIni, cts.Token) : "";
            var envNew = CnfService.WithEnvIniValues(envText, envValues);
            if (envNew != envText && !(envText.Length == 0 && envValues.Count == 0))
            {
                await File.WriteAllTextAsync(envIni, envNew, cts.Token);
                CnfLog(envValues.Count > 0
                    ? "env.ini: " + string.Join(", ", envValues.Select(v => $"{v.Name}={(v.Value.Length > 0 ? v.Value : "(the game's own)")}"))
                    : "env.ini: the launcher's earlier lines are taken out.");
            }
            int code;
            if (hasLauncher)
            {
                var exe = Path.Combine(folder, LmbPackage.LauncherExe);
                var hardware = await LmbHardwareAsync(exe, folder, cts.Token);
                var args = LmbPackage.PlayArguments(folder, profile, hardware);
                var psi = Platforms.Current.ExeStartInfo(exe, "", folder, game: true);
                if (SaveProfilePaths.SelectedDataRoot(_config, "cnf-lmb") is { } saveDataRoot)
                {
                    Directory.CreateDirectory(saveDataRoot);
                    psi.Environment["LARP_DATA_DIR"] = Platforms.Current.ToRunnerPath(saveDataRoot);
                }
                foreach (var arg in args) psi.ArgumentList.Add(arg);
                CnfLog($"> larp-launcher.exe {string.Join(' ', args.Select(a => a.StartsWith('{') ? "<hardware>" : a.Contains(' ') ? $"\"{a}\"" : a))}");
                CnfLog(args.Contains("--profile")
                    ? $"Larp More Better {tag}, preset {profile}. The preset is applied now; later starts keep what you change in the game (F10)."
                    : $"Larp More Better {tag}, preset {profile} (already applied: the game's own settings are kept).");
                started = DateTime.UtcNow;
                code = await ProcessRunner.RunInteractiveAsync(psi, CnfLog, send => { _cnfSend = send; }, cts.Token);
                CnfLog($"larp-launcher.exe exited with code {code}.");
                if (code == 0) LmbPackage.MarkProfileApplied(folder, profile);
            }
            else
            {
                // The variables the launcher gives umu-run for a game (prefix, Proton, Settings > Linux), passed on to the script.
                var proton = Platforms.Current.ExeStartInfo(Path.Combine(folder, "bin", "larp.exe"), "", folder, game: true);
                var environment = proton.Environment
                    .Where(v => v.Value != Environment.GetEnvironmentVariable(v.Key))
                    .ToDictionary(v => v.Key, v => v.Value);
                if (SaveProfilePaths.SelectedDataRoot(_config, "cnf-lmb") is { } saveDataRoot)
                {
                    Directory.CreateDirectory(saveDataRoot);
                    environment["LARP_DATA_DIR"] = Platforms.Current.ToRunnerPath(saveDataRoot);
                }
                var psi = LmbPackage.PlayStartInfo(ModFindTool("pwsh")!, folder, seriesS, ModFindTool("umu-run")!);
                CnfLog($"> pwsh bin/launch.ps1 -Profile \"{LmbPackage.Profile(seriesS)}\"");
                CnfLog($"Larp More Better {tag}, as an Xbox Series {(seriesS ? "S" : "X")}. game-dir.txt: {_config.GameFolder}");
                started = DateTime.UtcNow;
                code = await ProcessRunner.RunInteractiveAsync(psi, CnfLog, send => { _cnfSend = send; }, cts.Token, environment);
                CnfLog($"bin/launch.ps1 exited with code {code}.");
            }
            NoteRun(new RunInfo("Larp More Better", CnfExeFor(CnfRunner.Lmb), tag, code, started.Value, DateTime.UtcNow - started.Value, StoppedByUser: false), CnfLog);
        }
        catch (OperationCanceledException)
        {
            if (started is { } at)
                NoteRun(new RunInfo("Larp More Better", CnfExeFor(CnfRunner.Lmb), tag, null, at, DateTime.UtcNow - at, StoppedByUser: true), CnfLog);
            Platforms.Current.AfterStop(CnfLog);
            CnfLog("Larp More Better stopped.");
        }
        catch (Exception ex)
        {
            CnfLog("ERROR: " + ex.Message);
        }
        finally
        {
            _cnfSend = null;
            _cnfCts = null;
            cts.Dispose();
            _cnfRunning = false;
            _cnfRunningRunner = null;
            UpdateCnfState();
            DiscordRpcService.ClearBuild();
            SaveBackupAfterGame();
            LoadCnfSettings();
            RefreshCnfPaths();
        }
    }

    /// <summary>
    /// larp-launcher.exe --hardware-json under Wine: the reading its own window passes with --hardware. Without it frame
    /// generation is not offered (upstream v3.5.3). Null when it gives none within 90 seconds.
    /// </summary>
    private async Task<string?> LmbHardwareAsync(string exe, string folder, CancellationToken ct)
    {
        try
        {
            var psi = Platforms.Current.ExeStartInfo(exe, "", folder);
            psi.ArgumentList.Add("--hardware-json");
            psi.RedirectStandardOutput = true;
            psi.RedirectStandardError = true;
            psi.CreateNoWindow = true;
            using var proc = System.Diagnostics.Process.Start(psi);
            if (proc == null) return null;
            var output = proc.StandardOutput.ReadToEndAsync(ct);
            _ = proc.StandardError.ReadToEndAsync(ct);
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
            timeout.CancelAfter(TimeSpan.FromSeconds(90));
            try { await proc.WaitForExitAsync(timeout.Token); }
            catch (OperationCanceledException) when (!ct.IsCancellationRequested)
            {
                try { proc.Kill(true); } catch (InvalidOperationException) { }
                CnfLog("The hardware reading took too long, so the game starts without it (frame generation may not be offered).");
                return null;
            }
            var text = (await output).Trim();
            // Proton may print its own lines first: the reading is the JSON object.
            var at = text.IndexOf('{');
            return proc.ExitCode == 0 && at >= 0 ? text[at..] : null;
        }
        catch (Exception ex) when (ex is IOException or InvalidOperationException or System.ComponentModel.Win32Exception)
        {
            CnfLog("Hardware check skipped: " + ex.Message);
            return null;
        }
    }

    /// <summary>Gear > DLC switches (LMB 0.8+): the [addons] lines of lmb.toml, read by the game at its next start.</summary>
    internal void LmbAddon_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (sender is not Avalonia.Controls.CheckBox box || box.Tag is not string key) return;
        try
        {
            LmbToml.WriteAddon(CnfLmbFolder, key, box.IsChecked == true);
            CnfLog($"lmb.toml: {key} = {(box.IsChecked == true ? "true" : "false")}. It takes effect the next time the game starts.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            CnfLog("[!] lmb.toml could not be written: " + ex.Message);
        }
    }
}
