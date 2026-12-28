// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using AmericasLauncher.Controls;

namespace AmericasLauncher.Pages;

/// <summary>
/// Mods page: where the mods are. Only the layout is here (ModsPage.axaml). What the page does is in MainWindow's
/// parts: each event of the page is passed on to MainWindow's method of the same name, and MainWindow reaches the
/// page's controls through MainWindow.PageControls.cs.
/// </summary>
public partial class ModsPage : UserControl
{
    private Gta6ModsBrowser? _gta6ModsBrowser;
    public ModsPage()
    {
        InitializeComponent();
        // Ctrl+K jumps to the search box, as its hint says.
        AddHandler(KeyDownEvent, (_, e) =>
        {
            if (e.Key == Key.K && e.KeyModifiers.HasFlag(KeyModifiers.Control))
            {
                ModSearchBox.Focus();
                ModSearchBox.SelectAll();
                e.Handled = true;
            }
        }, RoutingStrategies.Tunnel);
    }

    /// <summary>The header's search box drives whichever catalog is showing.</summary>
    private void ModSearch_TextChanged(object? sender, TextChangedEventArgs e) => PushSearch();

    private void PushSearch()
    {
        var text = ModSearchBox?.Text ?? "";
        if (PortwatchBrowserHost.IsVisible && PortwatchBrowserHost.Content is PortwatchBrowser portwatch) portwatch.SetSearch(text);
        if (Gta6ModsHost.IsVisible) _gta6ModsBrowser?.SetSearch(text);
    }

    private static MainWindow? Host => MainWindow.Current;

    private void PortwatchSource_Click(object? sender, RoutedEventArgs e) => ShowSource(showPortwatch: true);
    private void Gta6ModsSource_Click(object? sender, RoutedEventArgs e) => ShowSource(showPortwatch: false);

    private void ShowSource(bool showPortwatch)
    {
        PortwatchBrowserHost.IsVisible = showPortwatch;
        Gta6ModsHost.IsVisible = !showPortwatch;
        PortwatchSourceButton.Classes.Set("Active", showPortwatch);
        Gta6ModsSourceButton.Classes.Set("Active", !showPortwatch);
        if (!showPortwatch && _gta6ModsBrowser == null)
        {
            _gta6ModsBrowser = new Gta6ModsBrowser(
                () => Host?.Gta6ModsRunners() ?? [],
                (mod, build, path) => Host?.InstallGta6ModsFileAsync(mod, build, path) ?? Task.CompletedTask);
            Gta6ModsHost.Content = _gta6ModsBrowser;
            _ = _gta6ModsBrowser.InitializeAsync();
        }
        PushSearch();
    }

    private void CnfModsOpen_Click(object? sender, RoutedEventArgs e) => Host?.CnfModsOpen_Click(sender!, e);
    private void CnfCommunityModsOpen_Click(object? sender, RoutedEventArgs e) => Host?.CnfCommunityModsOpen_Click(sender!, e);
    private void ModsOpen_Click(object? sender, RoutedEventArgs e) => Host?.ModsOpen_Click(sender!, e);
    private void ModsRefresh_Click(object? sender, RoutedEventArgs e) => Host?.ModsRefresh_Click(sender!, e);
    private void ModsVicOpen_Click(object? sender, RoutedEventArgs e) => Host?.ModsVicOpen_Click(sender!, e);
    private void BogdyAddMod_Click(object? sender, RoutedEventArgs e) => Host?.BogdyAddMod_Click(sender, e);
    private void RunWindowsProgram_Click(object? sender, RoutedEventArgs e) => Host?.RunWindowsProgram_Click(sender, e);
    private void LocalModInstall_Click(object? sender, RoutedEventArgs e)
    {
        // The import action lives in a menu; the runner picker needs the persistent button as its anchor.
        // Let the import menu finish closing before opening the runner picker.
        ImportModButton.Flyout?.Hide();
        Dispatcher.UIThread.Post(() => Host?.LocalModInstall_Click(ImportModButton, e));
    }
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
