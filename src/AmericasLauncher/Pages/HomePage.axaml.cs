// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AmericasLauncher.Pages;

/// <summary>
/// Home page overview. Its recent activity and monthly totals come from launcher sessions; runner selection stays on Launch.
/// </summary>
public partial class HomePage : UserControl
{
    public HomePage() => InitializeComponent();

    private static MainWindow? Host => MainWindow.Current;

    private void OpenChecks_Click(object? sender, RoutedEventArgs e) => Host?.Checks_Click(sender, e);
    private void OpenRunners_Click(object? sender, RoutedEventArgs e) => Host?.OpenPage("LaunchNavButton");
    private void OpenInstalledMods_Click(object? sender, RoutedEventArgs e) => Host?.OpenPage("InstalledModsNavButton");
}
