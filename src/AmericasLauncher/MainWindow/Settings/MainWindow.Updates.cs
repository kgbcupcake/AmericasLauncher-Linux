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

    // ---- Settings > Launcher version: install any released version ----------------------------------------------------

    private IReadOnlyList<LauncherUpdateResult>? _launcherVersions;
    private bool _launcherVersionsLoading;

    /// <summary>The versions are read from GitHub the first time the list is opened (and again after a failed read).</summary>
    internal async void LauncherVersionBox_DropDownOpened()
    {
        if (_launcherVersions != null || _launcherVersionsLoading) return;
        _launcherVersionsLoading = true;
        LauncherVersionBox.ItemsSource = null;
        LauncherVersionBox.Items.Clear();
        LauncherVersionBox.Items.Add(new ComboBoxItem { Content = Localizer.T("Loading versions..."), IsEnabled = false });
        try
        {
            var versions = await _launcherUpdates.ListVersionsAsync();
            LauncherVersionBox.Items.Clear();
            if (versions.Count == 0)
            {
                LauncherVersionBox.Items.Add(new ComboBoxItem { Content = Localizer.T("No versions were found."), IsEnabled = false });
                return;
            }
            _launcherVersions = versions;
            var newestStable = versions.FirstOrDefault(v => LauncherVersion.TryParse(v.LatestVersion, out var n) && !n.IsReleaseCandidate);
            foreach (var version in versions)
                LauncherVersionBox.Items.Add(new ComboBoxItem { Content = VersionLabel(version, version == newestStable), Tag = version });
        }
        catch (Exception ex)
        {
            LauncherUpdateService.LogProblem("launcher version list: " + ex.Message);
            LauncherVersionBox.Items.Clear();
            LauncherVersionBox.Items.Add(new ComboBoxItem { Content = Localizer.T("Could not load versions") + ": " + ex.Message, IsEnabled = false });
        }
        finally
        {
            _launcherVersionsLoading = false;
            LauncherVersionBox_SelectionChanged();
        }
    }

    /// <summary>"v2.2.18-rc.1 · Release candidate · Installed": the real tag, then what it is.</summary>
    private static string VersionLabel(LauncherUpdateResult version, bool newestStable)
    {
        var label = version.LatestVersion ?? "";
        var parsed = LauncherVersion.TryParse(label, out var v);
        var current = LauncherVersion.TryParse(LauncherUpdateService.CurrentVersionString, out var c);
        if (parsed && v.IsReleaseCandidate) label += " · " + Localizer.T("Release candidate");
        if (newestStable) label += " · " + Localizer.T("Latest stable");
        if (parsed && current && v.CompareTo(c) == 0) label += " · " + Localizer.T("Installed");
        if (string.IsNullOrWhiteSpace(version.DownloadUrl)) label += " · " + Localizer.T("No download for this system");
        return label;
    }

    private LauncherUpdateResult? ChosenLauncherVersion =>
        (LauncherVersionBox.SelectedItem as ComboBoxItem)?.Tag as LauncherUpdateResult;

    /// <summary>Install is on for a chosen version that has a download for this system and is not the one running.</summary>
    internal void LauncherVersionBox_SelectionChanged()
    {
        var chosen = ChosenLauncherVersion;
        var installed = chosen != null && LauncherVersion.TryParse(chosen.LatestVersion, out var v)
                        && LauncherVersion.TryParse(LauncherUpdateService.CurrentVersionString, out var c) && v.CompareTo(c) == 0;
        InstallLauncherVersionButton.IsEnabled = chosen != null && !installed && !string.IsNullOrWhiteSpace(chosen.DownloadUrl)
                                                 && LauncherUpdateService.CanSelfUpdate && _launcherUpdateTask is not { IsCompleted: false };
        ToolTip.SetTip(InstallLauncherVersionButton, chosen == null ? Localizer.T("Choose a version first.")
            : installed ? Localizer.T("This version is already installed.")
            : string.IsNullOrWhiteSpace(chosen.DownloadUrl) ? Localizer.T("This version has no download for this system.")
            : !LauncherUpdateService.CanSelfUpdate ? Localizer.T("This copy of the launcher cannot update itself (it runs from its source folder, or its folder cannot be written).")
            : Localizer.T("Install") + " " + chosen.LatestVersion);
    }

    /// <summary>
    /// Installs the chosen version after a confirmation that names it, warns when it is older, and says when an older
    /// version cannot check signatures. The install itself is the normal update path: signed manifest, hash, swap, restart.
    /// </summary>
    internal async void InstallLauncherVersion_Click()
    {
        if (ChosenLauncherVersion is not { } chosen || !InstallLauncherVersionButton.IsEnabled) return;
        var tag = chosen.LatestVersion ?? "";
        var older = LauncherUpdateService.IsNewer(LauncherUpdateService.CurrentVersionString, tag) == true;
        var question = string.Format(Localizer.T("Install {0}? The launcher downloads it, checks it, and restarts."), tag);
        if (LauncherVersion.TryParse(tag, out var v) && v.IsReleaseCandidate)
            question += "\n\n" + Localizer.T("This is a release candidate for testing and may contain bugs.");
        if (older)
            question += "\n\n" + string.Format(Localizer.T("{0} is older than the version you have (v{1}). Settings saved by a newer version may not all work in it."),
                tag, LauncherUpdateService.CurrentVersionString);
        if (!LauncherReleaseSignature.RequiresSignature(tag))
            question += "\n\n" + Localizer.T("Versions before v2.2.18 do not check the signature of their own later updates.");
        if (await LocBox.Show(question, Localizer.T("Install launcher version"), MessageBoxButton.YesNo,
                older ? MessageBoxImage.Warning : MessageBoxImage.Question) != MessageBoxResult.Yes)
            return;

        InstallLauncherVersionButton.IsEnabled = false;
        LauncherVersionBox.IsEnabled = false;
        CheckLauncherUpdateButton.IsEnabled = false;
        OpenReleaseButton.IsEnabled = false;
        LauncherUpdateStatusText.Foreground = Brushes.LightSlateGray;
        try
        {
            await RunLauncherUpdateAsync(chosen, msg => LauncherUpdateStatusText.Text = msg);
            ShutdownApp();
        }
        catch (Exception ex)
        {
            LauncherUpdateService.LogProblem($"install of launcher {tag} failed: " + ex);
            LauncherUpdateStatusText.Text = Localizer.T("Install failed") + ": " + ex.Message;
            LauncherUpdateStatusText.Foreground = Brushes.IndianRed;
            LauncherVersionBox.IsEnabled = true;
            CheckLauncherUpdateButton.IsEnabled = true;
            OpenReleaseButton.IsEnabled = true;
            LauncherVersionBox_SelectionChanged();
        }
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
