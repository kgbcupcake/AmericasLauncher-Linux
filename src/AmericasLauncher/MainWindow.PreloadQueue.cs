// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Interactivity;
using System.IO;
using AmericasLauncher.Platform;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Darner page: shader preloads in the background. A build that was just installed or added (or one "Preload" was
/// pressed on) is preloaded with Darner's own "darner.exe preload GAME-FOLDER", which makes the shaders and ends
/// without starting the game. Darner keeps what it makes by the exe's path, so the build is put in the game folder
/// as darner.exe for its preload and the build that was in use is put back after it. One at a time, never beside
/// the game: Play is off while a preload runs, Stop ends it (what it made is kept).
/// </summary>
public partial class MainWindow
{
    private readonly PreloadQueue _nvQueue = new();
    private bool _nvQueueRunning;
    private Task? _nvQueueTask;
    private bool _closingAfterPreload;
    private DateTime _nvQueueKicked;

    /// <summary>
    /// From the log timer, every two seconds: a build that waited for something to end (a Launch-page game, Leila,
    /// an install) starts now that it has. Nothing tells the queue when each of those ends, so it looks.
    /// </summary>
    private void NvQueueTick()
    {
        if (_nvQueue.Count == 0 || DateTime.UtcNow - _nvQueueKicked < TimeSpan.FromSeconds(2)) return;
        _nvQueueKicked = DateTime.UtcNow;
        NvStartPreloadQueue();
    }

    private void NvStartPreloadQueue()
    {
        if (_nvQueueTask is { IsCompleted: false }) return;
        _nvQueueTask = NvRunPreloadQueueAsync();
    }

    /// <summary>
    /// The window is closing while a background preload has its build in the game folder: the preload is stopped
    /// and the build that was in use is put back first, then the window closes.
    /// </summary>
    private async void ClosingDuringPreload(object? sender, WindowClosingEventArgs e)
    {
        if (_closingAfterPreload || !_nvQueueRunning || _nvQueueTask is not { IsCompleted: false } task) return;
        e.Cancel = true;
        _closingAfterPreload = true;
        _nvQueue.Clear();
        _nvidiaCts?.Cancel();
        try { await task; } catch (Exception) { /* closing either way */ }
        Close();
    }

    /// <summary>
    /// At the launcher's start: a background preload that never got to put the build in use back (the launcher was
    /// ended in the middle of it) is finished now, unless darner.exe is running.
    /// </summary>
    private void NvPutBackAfterInterruptedPreload()
    {
        try
        {
            if (NvBuilds.PendingPutBack == null || !Directory.Exists(_config.NvidiaFolder)) return;
            if (OperatingSystem.IsLinux() && LinuxPreflight.OpenRunners(["darner.exe"]).Count > 0) return;
            if (NvBuilds.PutBack(Path.Combine(_config.NvidiaFolder, "darner.exe")) is { } build)
                NvidiaLog($"A shader preload was cut off when the launcher closed: \"{build.Name}\" is back in the game folder.");
            UpdateNvidiaState();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            NvidiaLog("Could not put the build in use back after a preload that was cut off: " + ex.Message + " Choose it under Build in use.");
        }
    }

    /// <summary>Puts a build in the queue and starts on it when nothing else runs.</summary>
    private void NvQueuePreload(RunnerBuild build, bool byHand)
    {
        if (build.PreloadedUtc != null) return;
        if (!_nvQueue.Add(build.Sha256)) return;
        NvidiaLog(_nvQueueRunning || _nvidiaRunning || GameRunningHere
            ? $"\"{build.Name}\" waits for its shader preload: it starts when nothing else is running."
            : byHand ? $"Preloading the shaders of \"{build.Name}\" in the background."
            : $"\"{build.Name}\" is new: its shaders are preloaded in the background, so it is ready when you play. Stop ends it; the switch for this is under Game Settings.");
        NvStartPreloadQueue();
    }

    private Task NvPreloadBuildAsync(RunnerBuild build)
    {
        NvQueuePreload(build, byHand: true);
        RefreshNvBuilds();
        return Task.CompletedTask;
    }

    internal void NvPreloadNew_Changed(object? sender, RoutedEventArgs e)
    {
        if (_nvLoading || !IsLoaded) return;
        _config.PreloadNewBuilds = NvPreloadNewCheck.IsChecked == true;
        _configService.Save(_config);
    }

    /// <summary>Works through the queue. Returns at once while the game or another preload runs; called again when they end.</summary>
    private async Task NvRunPreloadQueueAsync()
    {
        if (_nvQueueRunning || _nvidiaRunning || _nvidiaBusy || GameRunningHere) return;
        _nvQueueRunning = true;
        try
        {
            while (_nvQueue.Next(sha => NvBuilds.Find(sha) is { PreloadedUtc: null }) is { } sha)
            {
                if (NvBuilds.Find(sha) is not { } build) continue;
                if (!await NvPreloadOneAsync(build))
                {
                    // Stopped by hand: the rest does not start by itself either.
                    if (_nvQueue.Count > 0) NvidiaLog($"{_nvQueue.Count} more build(s) were waiting for a preload: press Preload on them to go on.");
                    _nvQueue.Clear();
                    break;
                }
            }
        }
        finally
        {
            _nvQueueRunning = false;
            UpdateNvidiaState();
        }
    }

    /// <summary>Preloads one build. False when it was stopped from the launcher.</summary>
    private async Task<bool> NvPreloadOneAsync(RunnerBuild build)
    {
        var folder = _config.NvidiaFolder;
        if (!Directory.Exists(folder))
        {
            NvidiaLog($"\"{build.Name}\" was not preloaded: the game folder is not set. Click Install, or Use on a build.");
            return true;
        }
        var exe = Path.Combine(folder, "darner.exe");
        var cts = new CancellationTokenSource();
        _nvidiaCts = cts;
        _nvidiaRunning = true;
        UpdateNvidiaState();
        RunnerBuild? putBack = null;
        int? exitCode = null;
        var stopped = false;
        var noCommand = false;
        try
        {
            if (!await Platforms.Current.PrepareAsync(NvidiaLog, cts.Token)) return true;
            // The exe in the game folder is kept as a build before another one takes its place.
            var inUse = NvActiveBuild();
            if (inUse?.Sha256 != build.Sha256)
            {
                putBack = inUse;
                await Task.Run(() => NvBuilds.Place(build, exe, inUse), cts.Token);
                NvidiaLog($"\"{build.Name}\" is in the game folder for its preload" +
                          (putBack != null ? $"; \"{putBack.Name}\" is put back after it." : "."));
            }
            NvBeginPreload(build);
            NvPreloadTitleText.Text = _nvQueue.Count > 0
                ? $"Preloading in the background: {build.Name} ({_nvQueue.Count} more waiting)"
                : $"Preloading in the background: {build.Name}";
            NvPreloadTitleText.IsVisible = true;
            NvidiaLog($"> {exe} preload {Win(folder)}");
            exitCode = await ProcessRunner.RunInteractiveAsync(
                Platforms.Current.ExeStartInfo(exe, $"preload \"{Win(folder).TrimEnd('\\', '/')}\"", folder),
                line =>
                {
                    NvidiaLog(line);
                    NvNotePreload(line);
                    if (line.Contains("unrecognized subcommand", StringComparison.OrdinalIgnoreCase)) noCommand = true;
                },
                _ => { }, cts.Token, closeInput: true);
            // It ended well: the preload is whole, also when there was nothing left to make and no count was printed.
            bool unsaid;
            lock (_nvPreloadLock) { unsaid = exitCode == 0 && !_nvPreloadDone; if (unsaid) _nvPreloadDone = true; }
            if (unsaid) NvPreloadFinished();
        }
        catch (OperationCanceledException)
        {
            stopped = true;
            Platforms.Current.AfterStop(NvidiaLog);
            NvidiaLog("Preload stopped. What it made is kept: the next preload of this build goes on from there.");
        }
        catch (Exception ex)
        {
            NvidiaLog("ERROR: " + ex.Message);
        }
        finally
        {
            _nvidiaCts = null;
            cts.Dispose();
            NvPreloadTitleText.IsVisible = false;
            if (stopped) { lock (_nvPreloadLock) _nvPreloadDone = true; }   // said above
            NvEndPreload(exitCode);
            if (noCommand)
                NvidiaLog($"\"{build.Name}\" is too old for a preload in the background. Tick \"Preload shaders\" before its first start instead.");
            if (putBack != null)
            {
                try
                {
                    NvBuilds.PutBack(exe);
                    NvidiaLog($"\"{putBack.Name}\" is back in the game folder.");
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    NvidiaLog($"Could not put \"{putBack.Name}\" back: {ex.Message}. Choose it under Build in use.");
                }
            }
            _nvidiaRunning = false;
            UpdateNvidiaState();
        }
        return !stopped;
    }
}
