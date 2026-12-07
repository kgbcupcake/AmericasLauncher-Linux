// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace AmericasLauncher.Pages;

/// <summary>
/// Mods page: where the mods are. Only the layout is here (ModsPage.axaml). What the page does is in MainWindow's
/// parts: each event of the page is passed on to MainWindow's method of the same name, and MainWindow reaches the
/// page's controls through MainWindow.PageControls.cs.
/// </summary>
public partial class ModsPage : UserControl
{
    public ModsPage() => InitializeComponent();

    private static MainWindow? Host => MainWindow.Current;

    private void CnfModsOpen_Click(object? sender, RoutedEventArgs e) => Host?.CnfModsOpen_Click(sender!, e);
    private void CnfCommunityModsOpen_Click(object? sender, RoutedEventArgs e) => Host?.CnfCommunityModsOpen_Click(sender!, e);
    private void ModsOpen_Click(object? sender, RoutedEventArgs e) => Host?.ModsOpen_Click(sender!, e);
    private void ModsRefresh_Click(object? sender, RoutedEventArgs e) => Host?.ModsRefresh_Click(sender!, e);
    private void ModsVicOpen_Click(object? sender, RoutedEventArgs e) => Host?.ModsVicOpen_Click(sender!, e);
    private void ModsVicRefresh_Click(object? sender, RoutedEventArgs e) => Host?.ModsVicRefresh_Click(sender!, e);
}
