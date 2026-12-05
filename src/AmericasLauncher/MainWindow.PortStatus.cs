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

/// <summary>Port Status page: the community's list of how far each port is.</summary>
public partial class MainWindow
{
    private async void PortRefresh_Click(object? sender, RoutedEventArgs e) => await LoadPortStatusAsync();

    private async Task LoadPortStatusAsync()
    {
        PortRefreshButton.IsEnabled = false;
        PortUpdatedText.Text = "Loading...";
        try
        {
            var report = await _portStatus.FetchAsync();
            var leader = report.Leader;
            PortUpdatedText.Text = string.IsNullOrWhiteSpace(report.UpdatedAt) ? "Updated" : $"Updated: {report.UpdatedAt}";
            PortLeaderNameText.Text = leader?.Name ?? "-";
            PortOverallScoreText.Text = leader == null ? "--%" : leader.ScoreText;
            PortOverallProgressBar.Value = leader?.Score ?? 0;
            PortTop3Text.Text = $"Top 3 avg: {report.Top3Average:0.0}% · Reached: {leader?.Reached ?? "-"}";
            PortRaceList.ItemsSource = report.Race;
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

    private void PortReport_Click(object? sender, RoutedEventArgs e) => OpenSite(PortStatusService.SiteUrl);

    private void PortRepo_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: string url } && url.Length > 0) OpenSite(url);
    }

    private static async void OpenSite(string url)
    {
        try { Platforms.Current.OpenUrl(url); }
        catch (Exception ex) { await LocBox.Show("Could not open browser: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error); }
    }
}
