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
    /// Linux: pwsh bin/launch.ps1 -Profile "Series S"|XSX in the LMB folder, with game-dir.txt naming the Game Folder as it
    /// is here (the script turns its paths into Wine's). The Proton settings of Settings > Linux (prefix, Proton
    /// version) go to umu-run through the script.
    /// </summary>
    private async Task LmbRunAsync(bool seriesS)
    {
        var folder = CnfLmbFolder;
        if (LmbPackage.LinuxStartProblem(folder, ModFindTool) is { } problem)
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
            // The variables the launcher gives umu-run for a game (prefix, Proton, Settings > Linux), passed on to the script.
            var proton = Platforms.Current.ExeStartInfo(Path.Combine(folder, "bin", "larp.exe"), "", folder, game: true);
            var environment = proton.Environment
                .Where(v => v.Value != Environment.GetEnvironmentVariable(v.Key))
                .ToDictionary(v => v.Key, v => v.Value);
            var psi = LmbPackage.PlayStartInfo(ModFindTool("pwsh")!, folder, seriesS, ModFindTool("umu-run")!);
            CnfLog($"> pwsh bin/launch.ps1 -Profile \"{LmbPackage.Profile(seriesS)}\"");
            CnfLog($"Larp More Better {tag}, as an Xbox Series {(seriesS ? "S" : "X")}. game-dir.txt: {_config.GameFolder}");
            started = DateTime.UtcNow;
            var code = await ProcessRunner.RunInteractiveAsync(psi, CnfLog, send => { _cnfSend = send; }, cts.Token, environment);
            CnfLog($"bin/launch.ps1 exited with code {code}.");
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
}
