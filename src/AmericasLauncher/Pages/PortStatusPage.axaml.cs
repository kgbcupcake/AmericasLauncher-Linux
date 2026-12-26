// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using AmericasLauncher.Services;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace AmericasLauncher.Pages;

/// <summary>
/// Port Status page. Only the layout is here (PortStatusPage.axaml). What the page does is in MainWindow's
/// parts: each event of the page is passed on to MainWindow's method of the same name, and MainWindow reaches the
/// page's controls through MainWindow.PageControls.cs.
/// </summary>
public partial class PortStatusPage : UserControl
{
    public PortStatusPage() => InitializeComponent();

    private static MainWindow? Host => MainWindow.Current;

    // Keep a small decoded copy of each bundled fallback for the lifetime of the page type.
    private static readonly Lazy<Bitmap[]> FallbackIcons = new(() =>
        new[] { "palms", "night-drive", "sunset-coast", "neon-skyline" }.Select(name =>
        {
            using var stream = AssetLoader.Open(new Uri($"avares://AmericasLauncher/assets/port-status/{name}.png"));
            return Bitmap.DecodeToWidth(stream, 96);
        }).ToArray());

    private async void CreatorIcon_Loaded(object? sender, RoutedEventArgs e)
    {
        if (sender is not Image { Tag: RaceEntry entry } image) return;
        // Stable across refreshes, following, and changes in rank; do not use randomized string hashes.
        uint hash = 0;
        foreach (var c in entry.Key.Length > 0 ? entry.Key : entry.Name)
            hash = unchecked(hash * 31 + c);
        image.Source = FallbackIcons.Value[hash % (uint)FallbackIcons.Value.Length];
        if (Host is { } host)
        {
            try { await host.LoadPortwatchImageAsync(image, entry.IconUrl, entry.CreatorAvatarUrl); }
            catch (OperationCanceledException) { /* Keep the bundled icon when the request times out. */ }
        }
    }

    private async void HubIcon_Loaded(object? sender, RoutedEventArgs e)
    {
        if (sender is not Image { Tag: HubBuild build } image) return;
        uint hash = 0;
        foreach (var c in build.Key) hash = unchecked(hash * 31 + c);
        image.Source = FallbackIcons.Value[hash % (uint)FallbackIcons.Value.Length];
        if (Host is { } host)
        {
            try { await host.LoadPortwatchImageAsync(image, build.AvatarUrl); }
            catch (OperationCanceledException) { /* Keep the bundled icon when the request times out. */ }
        }
    }

    private void PortwatchRace_Click(object? sender, RoutedEventArgs e) => Host?.PortRaceSource_Click(gtaHub: false);
    private void GtaHubRace_Click(object? sender, RoutedEventArgs e) => Host?.PortRaceSource_Click(gtaHub: true);
    private void Link_Click(object? sender, RoutedEventArgs e) => Host?.Link_Click(sender!, e);
    private void PortFollow_Click(object? sender, RoutedEventArgs e) => Host?.PortFollow_Click(sender!, e);
    private void PortRefresh_Click(object? sender, RoutedEventArgs e) => Host?.PortRefresh_Click(sender!, e);
    private void PortRepo_Click(object? sender, RoutedEventArgs e) => Host?.PortRepo_Click(sender!, e);
    private void PortReport_Click(object? sender, RoutedEventArgs e) => Host?.PortReport_Click(sender!, e);
}
