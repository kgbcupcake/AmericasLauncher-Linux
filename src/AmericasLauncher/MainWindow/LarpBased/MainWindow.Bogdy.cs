// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Larp Based > VIctory - Bogdy (upstream v3.4.5 to v3.4.7): installed from its release zips like Darner (BogdyPackage),
/// started with the package's own linux/play.sh, which runs it under Proton through umu-launcher in its own prefix. Its data
/// folder (saves and settings.ini) is the one Bogdy's own launcher uses, so Saves, Save Backup and Game Settings find it.
/// </summary>
public partial class MainWindow
{
    /// <summary>Downloads and installs the release with <paramref name="tag"/>. Returns true once it is in place.</summary>
    private async Task<bool> BogdyInstallAsync(string tag)
    {
        _cnfBusy = true;
        _cnfNote = "Loading releases...";
        UpdateCnfState();
        try
        {
            var release = BogdyPackage.Parse(await GetJsonAsync(BogdyPackage.ReleasesApi))
                              .FirstOrDefault(r => string.Equals(r.Tag, tag, StringComparison.OrdinalIgnoreCase))
                          ?? throw new InvalidOperationException($"release {tag} has no zip.");
            CnfLog($"=== VIctory - Bogdy {release.Tag}: installing ===");
            await BogdyPackage.InstallAsync(NvidiaHttp, release, _config.GameFolder, CnfLog, note =>
            {
                _cnfNote = note;
                UpdateCnfState();
            });
            _cnfLatestTag ??= release.Tag;
            CnfLog($"Installed VIctory - Bogdy {release.Tag} into {BogdyPackage.Root}.");
            if (BogdyPackage.LinuxStartProblem() is { } problem) CnfLog("[!] " + problem);
            _cnfNote = null;
            return true;
        }
        catch (Exception ex)
        {
            CnfLog("VIctory - Bogdy install failed: " + ex.Message);
            _cnfNote = ex is System.Net.Http.HttpRequestException or TaskCanceledException
                ? CnfReadError("Install failed", ex)
                : "Install failed: " + ex.Message;
            return false;
        }
        finally
        {
            _cnfBusy = false;
            UpdateCnfState();
            LoadCnfSettings();
            RefreshCnfPaths();
        }
    }

    /// <summary>Install from a zip file: a VIctory - Bogdy package that is on this PC already.</summary>
    private async Task BogdyInstallZipAsync(string zip)
    {
        _cnfBusy = true;
        UpdateCnfState();
        try
        {
            await BogdyPackage.InstallZipAsync(zip, "from " + Path.GetFileName(zip), _config.GameFolder, CnfLog, note =>
            {
                _cnfNote = note;
                UpdateCnfState();
            });
            CnfLog($"Installed {zip} into {BogdyPackage.Root}.");
            _cnfNote = null;
        }
        catch (Exception ex)
        {
            _cnfNote = "Install failed: " + ex.Message;
        }
        finally
        {
            _cnfBusy = false;
            UpdateCnfState();
            LoadCnfSettings();
            RefreshCnfPaths();
        }
    }

    /// <summary>Removes the package's own files only: saves, settings, mods, the Proton prefix and caches stay.</summary>
    private async Task BogdyUninstallAsync()
    {
        if (!File.Exists(BogdyPackage.ExePath) && BogdyPackage.InstalledTag == null)
        {
            await LocBox.Show("VIctory - Bogdy is not installed.", "CNF", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var answer = await LocBox.Show(
            $"Uninstall VIctory - Bogdy? The package's files are removed from {BogdyPackage.Root}.\n\n" +
            "Your saves and settings (data), mods, its Proton prefix, caches and logs stay, so installing it again finds them.",
            "Uninstall this runner", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (answer != MessageBoxResult.Yes) return;
        try
        {
            var removed = await Task.Run(() => BogdyPackage.Uninstall(BogdyPackage.Root));
            CnfLog($"VIctory - Bogdy uninstalled ({removed} file(s) removed). Your saves, settings and mods are still in {BogdyPackage.Root}.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            CnfLog($"VIctory - Bogdy could not be uninstalled completely (is the game still running?): {ex.Message}");
            await LocBox.Show($"VIctory - Bogdy could not be uninstalled completely: {ex.Message}", "CNF", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            UpdateCnfState();
            RefreshCnfExtras();
            RefreshCnfPaths();
            _ = RefreshStorageAsync();
        }
    }

    /// <summary>
    /// Starts the installed package: bash linux/play.sh --console series-x|series-s GAME_FOLDER, with the folders Bogdy's own
    /// launcher gives it. The script picks Proton (GE-Proton 11-16 or newer, else Proton Experimental) unless PROTONPATH is set.
    /// Its output goes to the log below; Stop ends the script and what it started.
    /// </summary>
    private async Task BogdyRunAsync(bool seriesS)
    {
        if (BogdyPackage.LinuxStartProblem() is { } problem)
        {
            CnfLog("[!] " + problem);
            await LocBox.Show(problem, "VIctory - Bogdy", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (string.IsNullOrWhiteSpace(_config.GameFolder) || !Directory.Exists(_config.GameFolder))
        {
            await LocBox.Show("Set the Game Folder in Settings first.", "VIctory - Bogdy", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        var cts = new CancellationTokenSource();
        _cnfCts = cts;
        _cnfRunning = true;
        _cnfRunningRunner = CnfRunner.Bogdy;
        var tag = BogdyPackage.InstalledTag;
        DiscordRpcService.SetBuild("VIctory - Bogdy");
        _cnfNote = null;
        UpdateCnfState();
        var started = DateTime.UtcNow;
        try
        {
            File.WriteAllText(Path.Combine(BogdyPackage.Root, BogdyPackage.GameFolderFile), _config.GameFolder);
            var psi = BogdyPackage.PlayStartInfo(_config.GameFolder, seriesS);
            var environment = BogdyPackage.PlayEnvironment();
            // Its options grid, Performance switches and Resolution, as for the other larp runners.
            var tuned = new Dictionary<string, string?>();
            CnfService.ApplyPerformanceOptions(tuned, CnfRunnerSwitches, _config.VodkaOptions.GetValueOrDefault(CnfOptionsKey));
            CnfService.ApplyResolution(tuned, CnfResolution);
            foreach (var (key, value) in tuned) environment[key] = value;
            if (tuned.Count > 0) CnfLog("Runner settings: " + string.Join(", ", tuned.Select(t => $"{t.Key}={t.Value}")));
            if (SaveProfilePaths.SelectedDataRoot(_config, "cnf-victory-bogdy") is { } saveDataRoot)
            {
                Directory.CreateDirectory(saveDataRoot);
                if (OperatingSystem.IsLinux())
                    // linux/play.sh derives its data and Proton prefix from this host path.
                    environment["VICTORY_LINUX_DATA"] = Path.GetDirectoryName(saveDataRoot);
                else
                    environment["VICTORY_DATA_DIR"] = saveDataRoot;
            }
            Directory.CreateDirectory(environment["VICTORY_LINUX_LOGS"]!);
            CnfLog($"> {psi.FileName} {string.Join(' ', psi.ArgumentList.Select(a => a.Contains(' ') ? $"\"{a}\"" : a))}");
            CnfLog($"VIctory - Bogdy {tag}, as an Xbox Series {(seriesS ? "S" : "X")}. Proton: linux/play.sh's own choice" +
                   (Environment.GetEnvironmentVariable("PROTONPATH") is { Length: > 0 } proton ? $" (PROTONPATH={proton})." : "."));
            var code = await ProcessRunner.RunInteractiveAsync(psi, CnfLog, send => { _cnfSend = send; }, cts.Token, environment);
            CnfLog($"linux/play.sh exited with code {code}.");
            NoteRun(new RunInfo("VIctory - Bogdy", BogdyPackage.ExePath, tag, code, started, DateTime.UtcNow - started, StoppedByUser: false), CnfLog);
        }
        catch (OperationCanceledException)
        {
            NoteRun(new RunInfo("VIctory - Bogdy", BogdyPackage.ExePath, tag, null, started, DateTime.UtcNow - started, StoppedByUser: true), CnfLog);
            CnfLog("VIctory - Bogdy stopped.");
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

    // ---- Mods page: Add mod (upstream v3.4.7: on the Mods page, not on the card) ----------------------------------

    private void RefreshBogdyMods()
    {
        if (BogdyModsPathBox == null) return;
        var installed = File.Exists(BogdyPackage.ExePath);
        // Not installed: the card shows where the folder will be, an Unavailable badge and a note, with its buttons off.
        BogdyModsPathBox.Text = Win(Path.Combine(BogdyPackage.Root, "mods"));
        BogdyAddModButton.IsEnabled = BogdyBuildButton.IsEnabled = BogdyMoreButton.IsEnabled = installed;
        BogdyModsOpenButton.IsEnabled = installed;
        BogdyUnavailableBadge.IsVisible = BogdyUnavailableNote.IsVisible = !installed;
    }

    internal async void BogdyAddMod_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (!File.Exists(BogdyPackage.ExePath))
        {
            await LocBox.Show("Install VIctory - Bogdy on the Larp Based page first.", "VIctory - Bogdy", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var file = await Dialogs.PickFileAsync(this, "Choose a VIctory - Bogdy mod", "Mods (zip, dll, asi)", ["*.zip", "*.dll", "*.asi"]);
        if (string.IsNullOrEmpty(file)) return;
        try
        {
            var written = await Task.Run(() => BogdyMods.Install(file));
            CnfLog($"VIctory - Bogdy mod installed: {string.Join(", ", written)}");
            await LocBox.Show($"Installed into VIctory - Bogdy:\n{string.Join("\n", written.Take(12))}{(written.Count > 12 ? "\n..." : "")}",
                "VIctory - Bogdy", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            await LocBox.Show("The mod was not installed: " + ex.Message, "VIctory - Bogdy", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        RefreshBogdyMods();
    }

    internal void BogdyModsOpen_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var mods = Path.Combine(BogdyPackage.Root, "mods");
        Directory.CreateDirectory(mods);
        OpenFolder(mods);
    }
}
