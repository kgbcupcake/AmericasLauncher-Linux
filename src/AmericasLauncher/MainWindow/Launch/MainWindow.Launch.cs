// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using AmericasLauncher.Platform;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using AmericasLauncher.Controls;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>Launch page: Update Source, Build, and starting and stopping the game with its log input.</summary>
public partial class MainWindow
{
    internal async void UpdateSource_Click(object? sender, RoutedEventArgs e)
    {
        if (Selected is not { } profile) return;
        SetBusy(true);
        try
        {
            var ok = await _runners.UpdateSourceAsync(profile, Log);
            _config.SelectedRunnerId = profile.Id;
            _configService.Save(_config);
            if (!ok) Log("Source update did not finish. Check the messages above.");

            await RefreshVersionAsync();
            await CheckAllRunnersHealthAsync();
        }
        catch (Exception ex)
        {
            Log("ERROR: " + ex.Message);
        }
        finally
        {
            SetBusy(false);
        }
    }

    /// <summary>Release downloads of Install / Update: long, so no overall time limit (a stalled read still fails).</summary>
    private static readonly System.Net.Http.HttpClient ReleaseHttp = new() { Timeout = Timeout.InfiniteTimeSpan };

    /// <summary>The Install / Update that is running (its Stop), and the runner it is for.</summary>
    private CancellationTokenSource? _installCts;
    private string? _installingId;

    /// <summary>Whether Install / Update of this runner is running and can be stopped.</summary>
    internal bool IsInstallingRunner(RunnerProfile? profile) => profile != null && _installCts != null && _installingId == profile.Id;

    /// <summary>Stops the running Install / Update: the download or the build (cargo with everything it started).</summary>
    internal void StopRunnerInstall()
    {
        if (_installCts is not { IsCancellationRequested: false } cts) return;
        Log("Stopping…");
        cts.Cancel();
    }

    /// <summary>
    /// "Install / Update": a runner added from a repository installs its newest published release when there is one
    /// (nothing is compiled); otherwise its source is downloaded and built. "Build" (build only) with Review Before Build on.
    /// </summary>
    internal async void Install_Click(object? sender, RoutedEventArgs e)
    {
        if (Selected is not { } profile) return;
        if (IsLeila(profile)) { await LeilaInstallAsync(null, null); return; }   // prebuilt: nothing is built
        if (_installCts != null) return;   // one at a time
        var cts = new CancellationTokenSource();
        _installCts = cts;
        _installingId = profile.Id;
        SetBusy(true);
        try
        {
            var ok = await _runners.InstallLatestReleaseAsync(profile, ReleaseHttp, Log, cts.Token)
                ?? (_config.ReviewBeforeBuild
                    ? await _runners.BuildAsync(profile, _config, Log, cts.Token)
                    : await _runners.InstallOrUpdateAsync(profile, _config, Log, cts.Token));
            _config.SelectedRunnerId = profile.Id;
            _configService.Save(_config);

            if (ok)
            {
                Log("Done. You can launch the game now.");
                if (!string.IsNullOrWhiteSpace(profile.Notes)) Log("NOTE: " + profile.Notes);
            }
            else
            {
                Log("Setup did not finish. Check the messages above.");
            }

            await RefreshVersionAsync();
            await CheckAllRunnersHealthAsync();   // recolours the cards (yellow -> green after an update)
        }
        catch (OperationCanceledException) when (cts.IsCancellationRequested)
        {
            // cargo keeps what it compiled, so Install / Update carries on from there next time.
            Log($"[..] Stopped. {profile.Name} was not installed. Install / Update starts again where it stopped.");
        }
        catch (Exception ex)
        {
            Log("ERROR: " + ex.Message);
        }
        finally
        {
            _installCts = null;
            _installingId = null;
            cts.Dispose();
            SetBusy(false);
        }
    }

    internal async void Launch_Click(object? sender, RoutedEventArgs e) => await LaunchGameAsync();

    /// <summary>The Launch button: returns once the game was started, or was not (the log says why).</summary>
    private async Task LaunchGameAsync()
    {
        var sessionProfile = _sessionProfile;
        _sessionProfile = null;
        // The button is "Stop Game" from the first moment of the launch.
        if (_launchCts != null)
        {
            StopGame();
            return;
        }

        if (Selected is not { } profile) return;
        // A fork of VODKA (or Vodka-RDNA) has its own runner page and starts from it, with that page's settings.
        if (RunnerBase.RunnerOf(profile) != null && RunnerInstalled(profile))
        {
            CnfSelectCustom(profile);
            if (_cnfRunning) { CnfLog("A game is running already. Stop it first."); return; }
            var mode = _config.CnfQuickPlayConsoleMode.GetValueOrDefault(profile.Id, SelectedConsoleMode);
            _ = CnfRunAsync(seriesS: mode == "s");
            return;
        }
        // A background preload has the graphics card and the Wine prefix: a game beside it would starve, and
        // stopping either one ends both.
        if (_nvidiaRunning)
        {
            _autoLaunch = null;
            await LocBox.Show(_nvQueueRunning
                    ? "A shader preload is running on the Darner page. Wait for it to finish, or press Stop there, then start the game."
                    : "Darner is running. Stop it on the Darner page first.",
                "Launch", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        FlushLaunchOptionsSave();

        if (IsLeila(profile))
        {
            if (!LeilaInstalled) { Log("Click 'Install last' first."); return; }
            LaunchLeila(profile);
            return;
        }

        if (!RunnerInstalled(profile))
        {
            Log(_config.ReviewBeforeBuild ? "Click 'Update Source', then 'Build' first." : "Click 'Install / Update' first.");
            return;
        }
        if (string.IsNullOrWhiteSpace(_config.GameFolder) || string.IsNullOrWhiteSpace(_config.GameExe))
        {
            UpdateMissingPathsBanner();
            Log("Game Folder and Game Exe are not selected. Please select them in Settings.");
            return;
        }

        var folder = Path.TrimEndingDirectorySeparator(Path.GetFullPath(_config.GameFolder)) + Path.DirectorySeparatorChar;
        var exe = Path.GetFullPath(_config.GameExe);
        if (!exe.StartsWith(folder, StringComparison.OrdinalIgnoreCase))
        {
            Log("The game exe must be inside the selected game folder.");
            return;
        }

        if (!await ChecksAllowStartAsync(Log)) return;
        if (_launchCts != null) return;   // clicked twice while the checks ran

        // Tell the player what changed before the game starts; Cancel keeps the game from starting.
        if (_autoLaunch == null && !await ConfirmBeforeLaunchAsync()) return;
        if (_launchCts != null) return;
        ApplyReShade();

        var cts = new CancellationTokenSource();
        _launchCts = cts;
        _launchProfile = profile;
        DiscordRpcService.SetBuild(DiscordBuildName(profile));
        SetLaunchUi(true);
        var started = DateTime.UtcNow;

        try
        {
            var options = _launchStore.Get(profile.Id) ?? new RunnerLaunchOptions();
            var process = await _launcher.Launch(
                profile, _config.GameFolder, _config.GameExe, Log,
                onExited: () =>
                {
                    try
                    {
                        Dispatcher.UIThread.Invoke(() =>
                        {
                            var own = ReferenceEquals(_launchCts, cts);   // false: Stop Game has ended it already
                            var endedWell = own && _runningProcess is { HasExited: true, ExitCode: 0 };
                            int? code = own && _runningProcess is { HasExited: true } ended ? ended.ExitCode : null;
                            NoteRun(new RunInfo(profile.Name, _config.GameExe, null, code, started, DateTime.UtcNow - started, StoppedByUser: !own), Log,
                                profile: sessionProfile);
                            EndLaunch(cts);
                            _ = RefreshChecksAsync();
                            AutoLaunchEnded(endedWell);
                        });
                    }
                    catch { /* the window is closing */ }
                },
                ct: cts.Token,
                options: options,
                consoleMode: SelectedConsoleMode,
                gpu: SelectedGpu,
                useRecommended: _config.UseRecommended,
                saveDataRoot: SaveProfilePaths.SelectedDataRoot(_config, profile.Id));

            // Stop was clicked just as the game process was being started: close it right away.
            if (!ReferenceEquals(_launchCts, cts))
            {
                try { process.Kill(entireProcessTree: true); } catch { /* already exited */ }
                return;
            }

            _runningProcess = process;
            // The log's input box writes to the game's input.
            SetLogInputSender(text =>
            {
                try
                {
                    if (!process.HasExited)
                    {
                        process.StandardInput.WriteLine(text);
                        process.StandardInput.Flush();
                    }
                }
                catch { /* the game has exited */ }
            });
            Log("Started.");
            AutoLaunchStarted();
        }
        catch (OperationCanceledException)
        {
            // Stop Game: StopGame() has already cleaned up and logged.
            EndLaunch(cts);
        }
        catch (Exception ex)
        {
            if (ReferenceEquals(_launchCts, cts)) Log("ERROR: " + ex.Message);
            EndLaunch(cts);
        }
    }

    private Action<string>? _sendLogInput;

    private void SetLogInputSender(Action<string>? sender)
    {
        _sendLogInput = sender;
        Dispatcher.UIThread.Invoke(() =>
        {
            if (sender != null)
                LogInputBox?.Focus();
        });
    }

    internal void LogInputBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            e.Handled = true;
            SendCurrentLogInput();
        }
    }

    internal void LogInputSend_Click(object? sender, RoutedEventArgs e) => SendCurrentLogInput();

    private void SendCurrentLogInput()
    {
        if (LogInputBox == null) return;
        var text = LogInputBox.Text ?? "";
        LogInputBox.Clear();
        Log($"> {text}");
        if (_sendLogInput != null) _sendLogInput(text);
        else Log("(Nothing is running that can receive this.)");
    }
}
