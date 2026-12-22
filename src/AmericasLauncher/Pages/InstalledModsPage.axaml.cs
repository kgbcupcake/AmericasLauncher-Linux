// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AmericasLauncher.Pages;

/// <summary>Library > Mods > Installed. Mod state changes are handled by MainWindow.</summary>
public partial class InstalledModsPage : UserControl
{
    public InstalledModsPage() => InitializeComponent();

    private static MainWindow? Host => MainWindow.Current;

    private void Runner_SelectionChanged(object? sender, SelectionChangedEventArgs e) => Host?.InstalledModsRunnerChanged();
    private void RefreshInstalledMods_Click(object? sender, RoutedEventArgs e) => Host?.RefreshInstalledMods_Click(sender, e);
    private void InstalledVodkaLauncher_Click(object? sender, RoutedEventArgs e) => Host?.InstalledVodkaLauncher_Click(sender, e);
    private void ModsCheckUpdates_Click(object? sender, RoutedEventArgs e) => Host?.ModsCheckUpdates_Click(sender, e);
    private void ModsUpdateAll_Click(object? sender, RoutedEventArgs e) => Host?.ModsUpdateAll_Click(sender, e);
    private void BannerUpdateAll_Click(object? sender, RoutedEventArgs e) => Host?.InstalledBannerUpdateAll_Click();
    private void BannerCheck_Click(object? sender, RoutedEventArgs e) => Host?.InstalledBannerCheck_Click();
    private void Filter_SelectionChanged(object? sender, SelectionChangedEventArgs e) => Host?.InstalledModsFilterChanged();

    private void ViewUpdates_Click(object? sender, RoutedEventArgs e)
    {
        UpdateDetailsPanel.IsVisible = !UpdateDetailsPanel.IsVisible;
        ViewUpdatesButton.Content = UpdateDetailsPanel.IsVisible ? "Hide updates" : "View updates";
    }
}
