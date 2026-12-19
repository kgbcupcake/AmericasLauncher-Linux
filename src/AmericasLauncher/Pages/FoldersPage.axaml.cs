// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AmericasLauncher.Pages;

/// <summary>Library > Mods > Folders. Runner folder actions are handled by MainWindow.</summary>
public partial class FoldersPage : UserControl
{
    public FoldersPage() => InitializeComponent();

    private static MainWindow? Host => MainWindow.Current;

    private void CnfModsOpen_Click(object? sender, RoutedEventArgs e) => Host?.CnfModsOpen_Click(sender!, e);
    private void CnfCommunityModsOpen_Click(object? sender, RoutedEventArgs e) => Host?.CnfCommunityModsOpen_Click(sender!, e);
    private void ModsOpen_Click(object? sender, RoutedEventArgs e) => Host?.ModsOpen_Click(sender!, e);
    private void ModsRefresh_Click(object? sender, RoutedEventArgs e) => Host?.ModsRefresh_Click(sender!, e);
    private void ModsVicOpen_Click(object? sender, RoutedEventArgs e) => Host?.ModsVicOpen_Click(sender!, e);
    private void ModsVicRefresh_Click(object? sender, RoutedEventArgs e) => Host?.ModsVicRefresh_Click(sender!, e);
    private void BogdyAddMod_Click(object? sender, RoutedEventArgs e) => Host?.BogdyAddMod_Click(sender, e);
    private void LocalModInstall_Click(object? sender, RoutedEventArgs e) => Host?.LocalModInstall_Click(sender, e);
    private void LocalModBuild_Click(object? sender, RoutedEventArgs e) => Host?.LocalModBuild_Click(sender, e);
    private void BogdyModsOpen_Click(object? sender, RoutedEventArgs e) => Host?.BogdyModsOpen_Click(sender, e);
}
