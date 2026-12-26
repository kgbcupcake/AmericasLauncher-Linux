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

/// <summary>
/// Port Status page: the community's list of how far each port is. Two races, chosen with the pills at the top
/// (AppConfig.PortStatusSource): Portwatch (portwatch-vi.xyz, player tests) and GTAHub (gtahub.st, ranked by
/// actiVIty's fair benchmark runs). Following a build and its notifications are Portwatch's.
/// </summary>
public partial class MainWindow
{
    private readonly GtaHubRace _gtaHubRace = new();

    private bool PortShowsGtaHub => _config.PortStatusSource == "gtahub";

    internal async void PortRefresh_Click(object? sender, RoutedEventArgs e) => await LoadPortStatusAsync();

    internal async void PortRaceSource_Click(bool gtaHub)
    {
        if (PortShowsGtaHub == gtaHub) return;
        _config.PortStatusSource = gtaHub ? "gtahub" : "portwatch";
        _configService.Save(_config);
        await LoadPortStatusAsync();
    }

    /// <summary>The pills, the line under the title and which list shows, for the race chosen.</summary>
    private void ApplyPortRaceSource()
    {
        var hub = PortShowsGtaHub;
        PortwatchRaceButton.Classes.Set("Active", !hub);
        GtaHubRaceButton.Classes.Set("Active", hub);
        PortSourceText.Text = hub ? "Top 10 of The race, ranked by actiVIty, from " : "Top 10 of The race, from ";
        PortSourceLink.Tag = hub ? GtaHubRace.SiteUrl : PortStatusService.SiteUrl;
        PortSourceLinkText.Text = hub ? "gtahub.st" : "portwatch-vi.xyz";
        PortReportButton.IsVisible = !hub;
        PortRaceList.IsVisible = !hub;
        PortHubList.IsVisible = hub;
    }

    private async Task LoadPortStatusAsync()
    {
        ApplyPortRaceSource();
        PortRefreshButton.IsEnabled = false;
        PortUpdatedText.Text = "Loading...";
        try
        {
            if (PortShowsGtaHub) ShowHubRace(await _gtaHubRace.FetchAsync());
            else ShowPortReport(await _portStatus.FetchAsync());
        }
        catch (Exception ex)
        {
            PortUpdatedText.Text = "Failed to load: " + ex.Message;
        }
        finally
        {
            PortRefreshButton.IsEnabled = true;
        }
    }

    private void ShowHubRace(HubRaceReport report)
    {
        if (!PortShowsGtaHub) return;   // the player switched back while it loaded
        var leader = report.Leader;
        PortUpdatedText.Text = string.IsNullOrWhiteSpace(report.UpdatedAt) ? "Updated" : $"Updated: {report.UpdatedAt}";
        PortLeaderNameText.Text = leader?.Name ?? "-";
        PortOverallScoreText.Text = leader?.ScoreText ?? "--%";
        PortOverallProgressBar.Value = leader?.Score ?? 0;
        PortTop3Text.Text = $"{report.Playable} playable of {report.Total} builds · {leader?.Status ?? "-"}";
        PortHubList.ItemsSource = report.Race;
    }

    internal void PortReport_Click(object? sender, RoutedEventArgs e) => OpenSite(PortStatusService.SiteUrl);

    internal void PortRepo_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: string url } && url.Length > 0) OpenSite(url);
    }

    private static async void OpenSite(string url)
    {
        try { Platforms.Current.OpenUrl(url); }
        catch (Exception ex) { await LocBox.Show("Could not open browser: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error); }
    }
}
