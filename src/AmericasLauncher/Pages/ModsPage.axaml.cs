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

    private void BrowsePortwatch_Click(object? sender, RoutedEventArgs e) => Host?.BrowsePortwatch_Click(sender, e);
    private void CnfModsOpen_Click(object? sender, RoutedEventArgs e) => Host?.CnfModsOpen_Click(sender!, e);
    private void CnfCommunityModsOpen_Click(object? sender, RoutedEventArgs e) => Host?.CnfCommunityModsOpen_Click(sender!, e);
    private void ModsOpen_Click(object? sender, RoutedEventArgs e) => Host?.ModsOpen_Click(sender!, e);
    private void ModsRefresh_Click(object? sender, RoutedEventArgs e) => Host?.ModsRefresh_Click(sender!, e);
    private void ModsVicOpen_Click(object? sender, RoutedEventArgs e) => Host?.ModsVicOpen_Click(sender!, e);
    private void ModsCheckUpdates_Click(object? sender, RoutedEventArgs e) => Host?.ModsCheckUpdates_Click(sender, e);
    private void ModsUpdateAll_Click(object? sender, RoutedEventArgs e) => Host?.ModsUpdateAll_Click(sender, e);
    private void BogdyAddMod_Click(object? sender, RoutedEventArgs e) => Host?.BogdyAddMod_Click(sender, e);
    private void RunWindowsProgram_Click(object? sender, RoutedEventArgs e) => Host?.RunWindowsProgram_Click(sender, e);
    private void LocalModInstall_Click(object? sender, RoutedEventArgs e) => Host?.LocalModInstall_Click(sender, e);
    private void LocalModBuild_Click(object? sender, RoutedEventArgs e) => Host?.LocalModBuild_Click(sender, e);
    private void BogdyModsOpen_Click(object? sender, RoutedEventArgs e) => Host?.BogdyModsOpen_Click(sender, e);
    private void ModsVicRefresh_Click(object? sender, RoutedEventArgs e) => Host?.ModsVicRefresh_Click(sender!, e);
    private void MfgInstallMenu_Click(object? sender, RoutedEventArgs e) => Host?.MfgInstallMenu_Click(sender!, e);
    private void MfgInstallLatest_Click(object? sender, RoutedEventArgs e) => Host?.MfgInstallLatest_Click(sender!, e);
    private void MfgInstallOld_Click(object? sender, RoutedEventArgs e) => Host?.MfgInstallOld_Click(sender!, e);
    private void MfgCheck_Click(object? sender, RoutedEventArgs e) => Host?.MfgCheck_Click(sender!, e);
    private void MfgGitHub_Click(object? sender, RoutedEventArgs e) => Host?.MfgGitHub_Click(sender!, e);
    private void MfgDelete_Click(object? sender, RoutedEventArgs e) => Host?.MfgDelete_Click(sender!, e);
    private void WsInstallMenu_Click(object? sender, RoutedEventArgs e) => Host?.WsInstallMenu_Click(sender!, e);
    private void WsInstallLatest_Click(object? sender, RoutedEventArgs e) => Host?.WsInstallLatest_Click(sender!, e);
    private void WsInstallOld_Click(object? sender, RoutedEventArgs e) => Host?.WsInstallOld_Click(sender!, e);
    private void WsCheck_Click(object? sender, RoutedEventArgs e) => Host?.WsCheck_Click(sender!, e);
    private void WsGitHub_Click(object? sender, RoutedEventArgs e) => Host?.WsGitHub_Click(sender!, e);
    private void WsDelete_Click(object? sender, RoutedEventArgs e) => Host?.WsDelete_Click(sender!, e);
}
