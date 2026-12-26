// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using AmericasLauncher.Models;
using AmericasLauncher.Platform;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Desktop notifications for what changes while the launcher is open: a port followed on the Port Status page
/// reaches another stage (<see cref="PortWatch"/>), an installed runner has new commits or a new release
/// (<see cref="WatchReleasesAsync"/>, which also shows the update badges in the sidebar). Looked up shortly after
/// the start and then every 30 minutes. Linux only (notify-send).
/// </summary>
public partial class MainWindow
{
    private static readonly TimeSpan WatchEvery = TimeSpan.FromMinutes(30);
    private DispatcherTimer? _watchTimer;
    private bool _watchRunning;

    private void StartWatching()
    {
        if (_watchTimer != null || !OperatingSystem.IsLinux()) return;
        _watchTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(45) };
        _watchTimer.Tick += async (_, _) =>
        {
            _watchTimer!.Interval = WatchEvery;
            await WatchAsync();
        };
        _watchTimer.Start();
        Closed += (_, _) => _watchTimer.Stop();
    }

    private async Task WatchAsync()
    {
        if (_watchRunning) return;
        _watchRunning = true;
        try
        {
            // Each look on its own: one site that is down does not stop the others.
            async Task Look(string what, Func<Task> look)
            {
                try { await look(); }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    LauncherUpdateService.LogProblem($"{what}: " + ex.Message);   // offline, the site is down: next time
                }
            }
            if (_config.NotifyPortChanges && _config.FollowedPorts.Count > 0) await Look("notifications", WatchPortsAsync);
            if (_config.NotifyRunnerUpdates) await Look("notifications", WatchRunnersAsync);
            await Look("update badges", WatchReleasesAsync);   // the badges also show with notifications off
        }
        finally
        {
            _watchRunning = false;
            RefreshUpdateBadges();
        }
    }

    private async Task WatchPortsAsync()
    {
        var report = await _portStatus.FetchAsync();
        var seen = PortWatch.Load();
        var changes = PortWatch.Changes(seen, report.Race, _config.FollowedPorts);
        PortWatch.Save(PortWatch.Merge(seen, report.Race));
        if (changes.Count > 0) Notify("Port Status", string.Join("\n", changes));
        if (PortStatusView.IsVisible && !PortShowsGtaHub) ShowPortReport(report);
    }

    private async Task WatchRunnersAsync()
    {
        if (LinuxPlatform.FindTool("git") == null) return;
        var updated = new List<string>();
        foreach (var runner in _launchProfiles.Where(p => !IsLeila(p)))
        {
            var remote = await _runners.NewRemoteRevisionAsync(runner);
            if (remote.Length == 0) continue;
            if (runner.HealthState == RunnerHealthState.UpToDate)
            {
                runner.HealthState = RunnerHealthState.UpdateAvailable;   // its card turns yellow
                if (Selected?.Id == runner.Id) UpdateRunnerLegendAndButtons(runner);
            }
            if (_config.NotifiedRunnerRevisions.TryGetValue(runner.Id, out var told) && told == remote) continue;
            _config.NotifiedRunnerRevisions[runner.Id] = remote;
            updated.Add(runner.Name);
        }
        if (updated.Count == 0) return;
        _configService.Save(_config);
        Notify(updated.Count == 1 ? $"{updated[0]} has new commits" : "Runners have new commits",
            updated.Count == 1 ? "Update it on the Launch page." : string.Join(", ", updated) + ". Update them on the Launch page.");
    }

    // ---- Port Status: follow a build

    private PortStatusReport? _portReport;

    private void ShowPortReport(PortStatusReport report)
    {
        _portReport = report;
        if (PortShowsGtaHub) return;   // GTAHub's race is on screen (MainWindow.PortStatus.cs)
        var leader = report.Leader;
        PortUpdatedText.Text = string.IsNullOrWhiteSpace(report.UpdatedAt) ? "Updated" : $"Updated: {report.UpdatedAt}";
        PortLeaderNameText.Text = leader?.Name ?? "-";
        PortOverallScoreText.Text = leader == null ? "--%" : leader.ScoreText;
        PortOverallProgressBar.Value = leader?.Score ?? 0;
        PortTop3Text.Text = $"Top 3 avg: {report.Top3Average:0.0}% · Reached: {leader?.Reached ?? "-"}";
        PortRaceList.ItemsSource = report.Race.Select(e => e with { Followed = _config.FollowedPorts.Contains(e.Key) }).ToList();
    }

    internal void PortFollow_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: string key } || key.Length == 0 || _portReport is not { } report) return;
        if (!_config.FollowedPorts.Remove(key)) _config.FollowedPorts.Add(key);
        _configService.Save(_config);
        // What the build has reached now is where its notifications start from.
        try { PortWatch.Save(PortWatch.Merge(PortWatch.Load(), report.Race)); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* the next look writes it */ }
        ShowPortReport(report);
    }

    // ---- Settings > Linux > Notifications

    internal void Notify_Changed(object? sender, RoutedEventArgs e)
    {
        if (_linuxLoading) return;
        _config.NotifyPortChanges = NotifyPortsToggle.IsChecked == true;
        _config.NotifyRunnerUpdates = NotifyRunnersToggle.IsChecked == true;
        _configService.Save(_config);
    }

    private void UpdateNotifyText()
    {
        var missing = LinuxPlatform.FindTool("notify-send") == null;
        NotifyText.Text = missing
            ? "notify-send is not installed, so no notification can be shown. Install it with your package manager, e.g. sudo dnf install libnotify"
            : "The launcher looks every 30 minutes while it is open. Follow a port with the Follow button on its card on the Port Status page.";
        NotifyText.Foreground = missing ? Brushes.Orange : Brushes.LightSlateGray;
    }
}
