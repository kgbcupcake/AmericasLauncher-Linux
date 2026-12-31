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
        Gta6ModsSearchText.Text = text.Trim().Length > 0 ? $"Search \"{text.Trim()}\" on gta6-mods.fr" : "Search on gta6-mods.fr";
    }

    private static MainWindow? Host => MainWindow.Current;

    // Portwatch: the catalog the launcher installs from. GTA6 Mods: gta6-mods.fr closed its catalog to apps (12/29/2026),
    // so its tab only sends the player to the site and installs a file they downloaded there.
    private void PortwatchSource_Click(object? sender, RoutedEventArgs e) => ShowSource(portwatch: true);
    private void Gta6ModsSource_Click(object? sender, RoutedEventArgs e) => ShowSource(portwatch: false);

    private void ShowSource(bool portwatch)
    {
        PortwatchBrowserHost.IsVisible = portwatch;
        Gta6ModsHost.IsVisible = !portwatch;
        PortwatchSourceButton.Classes.Set("Active", portwatch);
        Gta6ModsSourceButton.Classes.Set("Active", !portwatch);
        PushSearch();
    }

    private const string Gta6ModsSite = "https://gta6-mods.fr/en/";

    private void Gta6ModsOpen_Click(object? sender, RoutedEventArgs e) => ExternalLink.Open(Gta6ModsSite);

    private void Gta6ModsSearch_Click(object? sender, RoutedEventArgs e)
    {
        var text = ModSearchBox?.Text?.Trim() ?? "";
        ExternalLink.Open(text.Length > 0 ? Gta6ModsSite + "?s=" + Uri.EscapeDataString(text) : Gta6ModsSite);
    }

    /// <summary>Install local mod, with the runner picker under this button.</summary>
    private void Gta6ModsInstall_Click(object? sender, RoutedEventArgs e) => Host?.LocalModInstall_Click(Gta6ModsInstallButton, e);

    private void CnfModsOpen_Click(object? sender, RoutedEventArgs e) => Host?.CnfModsOpen_Click(sender!, e);
    private void CnfCommunityModsOpen_Click(object? sender, RoutedEventArgs e) => Host?.CnfCommunityModsOpen_Click(sender!, e);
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
