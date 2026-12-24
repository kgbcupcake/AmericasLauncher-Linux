// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using AmericasLauncher.Models;

namespace AmericasLauncher.Pages;

public partial class RunnersPage : UserControl
{
    public RunnersPage() => InitializeComponent();

    private static MainWindow? Host => MainWindow.Current;
    private static readonly Lazy<Bitmap[]> FallbackIcons = new(() =>
        new[] { "palms", "night-drive", "sunset-coast", "neon-skyline" }.Select(name =>
        {
            using var stream = AssetLoader.Open(new Uri($"avares://AmericasLauncher/assets/port-status/{name}.png"));
            return Bitmap.DecodeToWidth(stream, 300);
        }).ToArray());

    internal static Bitmap FallbackFor(string id)
    {
        uint hash = 0;
        foreach (var c in id) hash = unchecked(hash * 31 + c);
        return FallbackIcons.Value[hash % (uint)FallbackIcons.Value.Length];
    }

    private async void RunnerIcon_Loaded(object? sender, RoutedEventArgs e)
    {
        if (sender is not Image { Tag: RunnerProfile profile } image) return;
        image.Source = FallbackFor(profile.Id);
        if (Host is { } host)
            try { await host.LoadRunnerIconAsync(image, profile); }
            catch (OperationCanceledException) { /* keep the bundled fallback */ }
    }

    private void OpenRunnerGithub_Click(object? sender, RoutedEventArgs e) => Host?.OpenRunnerGithub_Click(sender!, e);
    private void RemoveRunner_Click(object? sender, RoutedEventArgs e) => Host?.RemoveRunner_Click(sender!, e);
    private void RestoreRunner_Click(object? sender, RoutedEventArgs e) => Host?.RestoreRunner_Click(sender!, e);
    private void AddCustomRunner_Click(object? sender, RoutedEventArgs e) => Host?.AddCustomRunner_Click(sender!, e);
    private void AddListedRunner_Click(object? sender, RoutedEventArgs e) => Host?.AddListedRunner_Click(sender!, e);
    private void OpenListedRunnerRepo_Click(object? sender, RoutedEventArgs e) => Host?.OpenListedRunnerRepo_Click(sender!, e);
    private void OpenRunnerPage_Click(object? sender, RoutedEventArgs e) => Host?.OpenRunnerSettings_Click(sender!, e);
    private void EditRunner_Click(object? sender, RoutedEventArgs e) => Host?.EditRunner_Click(sender!, e);
    private void OpenLaunch_Click(object? sender, RoutedEventArgs e) => Host?.OpenLaunchFromRunners();
    private void Search_Changed(object? sender, TextChangedEventArgs e) => Host?.RunnersSearchChanged();
}
