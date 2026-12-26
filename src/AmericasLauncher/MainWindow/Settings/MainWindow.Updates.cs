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

/// <summary>The launcher's own updates, its language, and the switches Auto Update and Review before build.</summary>
public partial class MainWindow
{
    /// <summary>
    /// "Github Page" and "Questions &amp; Requests?" in the sidebar go to the repository this build updates from (a
    /// fork's builds go to the fork), the second to its issues: questions about this build belong where it is made.
    /// </summary>
    private void SetRepositoryLinks()
    {
        RepositoryLink.Tag = LauncherUpdateService.RepositoryUrl;
        QuestionsLink.Tag = LauncherUpdateService.RepositoryUrl + "/issues";
        ToolTip.SetTip(RepositoryLink, LauncherUpdateService.RepositoryUrl);
        ToolTip.SetTip(QuestionsLink, LauncherUpdateService.RepositoryUrl + "/issues");
    }

    internal async void CheckLauncherUpdate_Click(object? sender, RoutedEventArgs e)
    {
        CheckLauncherUpdateButton.IsEnabled = false;
        OpenReleaseButton.IsVisible = false;
        LauncherUpdateStatusText.Text = "Checking for updates...";
        LauncherUpdateStatusText.Foreground = Brushes.LightSlateGray;

        try
        {
            var res = await _launcherUpdates.CheckForUpdateAsync(releaseCandidates: WantsLauncherRcs);
            SetUpdateIndicator(res.IsUpdateAvailable);
            LauncherUpdateStatusText.Text = res.Message;
            LauncherUpdateStatusText.Foreground = res.IsUpdateAvailable
                ? Brushes.Orange
                : res.HasRelease ? Brushes.LimeGreen : Brushes.LightSlateGray;

            _latestReleaseUrl = res.ReleaseUrl;
            _latestUpdate = res.IsUpdateAvailable ? res : null;
            OpenReleaseButton.Content = CanInstall(res) ? "Update Now" : "Open Release";
            OpenReleaseButton.IsVisible = res.IsUpdateAvailable &&
                (!string.IsNullOrWhiteSpace(res.DownloadUrl) || !string.IsNullOrWhiteSpace(res.ReleaseUrl));
        }
        catch (Exception ex)
        {
            LauncherUpdateStatusText.Text = "Could not check for updates: " + ex.Message;
            LauncherUpdateStatusText.Foreground = Brushes.IndianRed;
        }
        finally
        {
            CheckLauncherUpdateButton.IsEnabled = true;
        }
    }

    internal async void OpenRelease_Click(object? sender, RoutedEventArgs e)
    {
        if (_latestUpdate is { } update && CanInstall(update))
        {
            CheckLauncherUpdateButton.IsEnabled = false;
            OpenReleaseButton.IsEnabled = false;
            try
            {
                await RunLauncherUpdateAsync(update, msg => LauncherUpdateStatusText.Text = msg);
                ShutdownApp();
            }
            catch (Exception ex)
            {
                LauncherUpdateService.LogProblem($"manual update to {update.LatestVersion} failed: " + ex);
                LauncherUpdateStatusText.Text = "Update failed: " + ex.Message;
                LauncherUpdateStatusText.Foreground = Brushes.IndianRed;
                CheckLauncherUpdateButton.IsEnabled = true;
                OpenReleaseButton.IsEnabled = true;
            }
            return;
        }

        if (!string.IsNullOrWhiteSpace(_latestReleaseUrl))
            Platforms.Current.OpenUrl(_latestReleaseUrl);
    }

    private Task? _launcherUpdateTask;

    /// <summary>
    /// The one launcher update that runs. Auto Update and Update Now both come here: a second ask while the first is
    /// still downloading or installing waits for that one instead of starting another download, which would race it
    /// to swap the launcher's files. A finished one (failed or cancelled; a good one shuts the launcher down) no longer
    /// counts, so the next click tries again.
    /// </summary>
    private Task RunLauncherUpdateAsync(LauncherUpdateResult release, Action<string> onStatus)
    {
        if (_launcherUpdateTask is { IsCompleted: false } running)
        {
            onStatus("The update is already downloading; the launcher restarts when it is done.");
            return running;
        }
        return _launcherUpdateTask = _launcherUpdates.DownloadAndApplyUpdateAsync(release, msg => Dispatcher.UIThread.Invoke(() => onStatus(msg)));
    }

    /// <summary>"Update Now" installs in place; a release without its zip yet, or a development build, opens the page.</summary>
    private static bool CanInstall(LauncherUpdateResult res) =>
        res.IsUpdateAvailable && !string.IsNullOrWhiteSpace(res.DownloadUrl) && LauncherUpdateService.CanSelfUpdate;

    /// <summary>The red warning across the top, for a launcher two or more releases behind (upstream v3.4.0).</summary>
    private void ShowOutdatedWarning(string? latest)
    {
        var current = LauncherUpdateService.CurrentVersionString;
        var old = LauncherAge.IsVeryOld(current, latest);
        OutdatedBanner.IsVisible = old;
        if (old) OutdatedTitleText.Text = Localizer.T("Your launcher is very out of date") + $"  (v{current} → {latest})";
    }

    internal void OutdatedUpdate_Click(object? sender, RoutedEventArgs e)
    {
        OutdatedBanner.IsVisible = false;
        OpenRelease_Click(sender, e);
    }

    internal void OutdatedClose_Click(object? sender, RoutedEventArgs e) => OutdatedBanner.IsVisible = false;

    private async Task AutoCheckUpdateAsync()
    {
        // Auto Update ON: the new version is downloaded and installed right away, no click needed.
        // A failed check (no network yet, GitHub busy) is tried once more.
        for (var attempt = 1; attempt <= 2; attempt++)
        {
            try
            {
                var res = await _launcherUpdates.CheckForUpdateAsync(releaseCandidates: WantsLauncherRcs);
                SetUpdateIndicator(res.IsUpdateAvailable);
                if (res.IsUpdateAvailable) { _latestReleaseUrl = res.ReleaseUrl; _latestUpdate = res; }
                ShowOutdatedWarning(res.LatestVersion);
                // A development build (run from the source tree) never installs over its own build output.
                if (_config.AutoUpdate && res.IsUpdateAvailable && LauncherUpdateService.CanSelfUpdate)
                {
                    if (string.IsNullOrWhiteSpace(res.DownloadUrl))
                    {
                        LauncherUpdateStatusText.Text = $"Update {res.LatestVersion} found, but its download is not ready yet.";
                        LauncherUpdateService.LogProblem($"auto update: {res.LatestVersion} has no zip asset yet");
                        return;
                    }
                    AutoUpdateBannerText.Text = $"Updating to {res.LatestVersion}... the launcher restarts by itself.";
                    AutoUpdateBanner.IsVisible = true;
                    OpenReleaseButton.IsEnabled = false;
                    try
                    {
                        await RunLauncherUpdateAsync(res, msg =>
                        {
                            AutoUpdateBannerText.Text = $"Updating to {res.LatestVersion}: {msg}";
                            LauncherUpdateStatusText.Text = msg;
                        });
                    }
                    catch
                    {
                        AutoUpdateBanner.IsVisible = false;
                        OpenReleaseButton.IsEnabled = true;
                        throw;
                    }
                    ShutdownApp();
                }
                return;
            }
            catch (Exception ex)
            {
                // Silent on startup, but written to %LocalAppData%\AmericasLauncher\update.log
                LauncherUpdateService.LogProblem($"startup update check failed (attempt {attempt}): " + ex.Message);
                if (attempt == 2) { LauncherUpdateStatusText.Text = "Auto Update failed: " + ex.Message; return; }
                await Task.Delay(TimeSpan.FromSeconds(3));
            }
        }
    }

    // The support buttons in the sidebar: each one's Tag is its address (Ko-fi for the Linux port, Buy me a coffee for the original).
    internal async void Coffee_Click(object? sender, RoutedEventArgs e)
    {
        var url = (sender as Control)?.Tag as string ?? "https://buymeacoffee.com/americaslauncher";
        try { Platforms.Current.OpenUrl(url); }
        catch (Exception ex) { await LocBox.Show("Could not open browser: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error); }
    }

    private bool _languageInit;

    private void Language_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (_languageInit || !IsLoaded || LanguageBox.SelectedItem is not ComboBoxItem { Tag: string language }) return;
        _config.Language = language;
        _configService.Save(_config);
        Localizer.SetLanguage(language);
    }

    internal void AutoUpdate_Changed(object? sender, RoutedEventArgs e)
    {
        var enabled = AutoUpdateToggle.IsChecked == true;
        AutoUpdateToggle.Content = enabled ? "Auto Update: ON" : "Auto Update: OFF";
        _config.AutoUpdate = enabled;
        _configService.Save(_config);
    }

    private bool WantsLauncherRcs => LauncherUpdateChannel.WantsReleaseCandidates(_config.LauncherUpdateChannel);

    private bool _channelInit;

    /// <summary>Shows the saved channel in Settings. An unknown saved value shows (and acts) as Stable.</summary>
    private void ShowLauncherChannel()
    {
        _channelInit = true;
        var tag = WantsLauncherRcs ? LauncherUpdateChannel.ReleaseCandidate : LauncherUpdateChannel.Stable;
        LauncherChannelBox.SelectedItem = LauncherChannelBox.Items.OfType<ComboBoxItem>().FirstOrDefault(i => i.Tag as string == tag);
        _channelInit = false;
        LauncherChannelHint.Text = Localizer.T(WantsLauncherRcs
            ? "Stable releases and release candidates for testing. Release candidates may contain bugs."
            : "Stable releases only.");
    }

    /// <summary>
    /// Stable or Release candidate for the launcher's own updates. Changing it checks again right away. Going back to
    /// Stable never installs an older version: a release candidate newer than the newest stable release stays.
    /// </summary>
    internal void LauncherChannel_Changed(object? sender, SelectionChangedEventArgs e)
    {
        // The page's own SelectedIndex fires this while it is built, before the settings are loaded.
        if (_channelInit || !IsLoaded || LauncherChannelBox.SelectedItem is not ComboBoxItem { Tag: string tag }) return;
        if (string.Equals(tag, _config.LauncherUpdateChannel, StringComparison.OrdinalIgnoreCase)) return;
        _config.LauncherUpdateChannel = tag;
        _configService.Save(_config);
        ShowLauncherChannel();
        _latestUpdate = null;
        CheckLauncherUpdate_Click(null, new RoutedEventArgs());
    }

    internal void ReviewBeforeBuild_Changed(object? sender, RoutedEventArgs e)
    {
        var enabled = ReviewBeforeBuildToggle.IsChecked == true;
        if (_config.ReviewBeforeBuild == enabled) return;   // set at startup
        _config.ReviewBeforeBuild = enabled;
        _configService.Save(_config);
        ApplyReviewBeforeBuild();
        _ = RefreshVersionAsync();
    }

    /// <summary>
    /// Off: one "Install / Update" button (download and build). On: "Update Source" (download only)
    /// and "Build" (build the downloaded source only), so new runner code can be checked in between.
    /// </summary>
    private async void ApplyReviewBeforeBuild()
    {
        var review = _config.ReviewBeforeBuild;
        ReviewBeforeBuildToggle.Content = review ? "Review Before Build: ON" : "Review Before Build: OFF";
        UpdateSourceButton.IsVisible = review;
        InstallButton.Content = review ? "⚙  Build" : "Install / Update";
        ToolTip.SetTip(InstallButton, review ? "Build the source that is already downloaded. The source is not updated." : null);
        UpdateRunnerLegendAndButtons(Selected);
    }
}
