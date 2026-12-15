// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace AmericasLauncher.Pages;

/// <summary>
/// FoxHound page. Only the layout is here (FoxHoundPage.axaml). What the page does is in MainWindow's
/// parts: each event of the page is passed on to MainWindow's method of the same name, and MainWindow reaches the
/// page's controls through MainWindow.PageControls.cs.
/// </summary>
public partial class FoxHoundPage : UserControl
{
    public FoxHoundPage() => InitializeComponent();

    private static MainWindow? Host => MainWindow.Current;

    private void FoxBrowseExe_Click(object? sender, RoutedEventArgs e) => Host?.FoxBrowseExe_Click(sender!, e);
    private void FoxBrowseStreamline_Click(object? sender, RoutedEventArgs e) => Host?.FoxBrowseStreamline_Click(sender!, e);
    private void FoxHoundCheck_Click(object? sender, RoutedEventArgs e) => Host?.FoxHoundCheck_Click(sender!, e);
    private void FoxHoundInstallLast_Click(object? sender, RoutedEventArgs e) => Host?.FoxHoundInstallLast_Click(sender!, e);
    private void FoxHoundInstallOld_Click(object? sender, RoutedEventArgs e) => Host?.FoxHoundInstallOld_Click(sender!, e);
    private void FoxHoundInstall_Click(object? sender, RoutedEventArgs e) => Host?.FoxHoundInstall_Click(sender!, e);
    private void FoxHoundOpen_Click(object? sender, RoutedEventArgs e) => Host?.FoxHoundOpen_Click(sender!, e);
    private void FoxHoundReleases_Click(object? sender, RoutedEventArgs e) => Host?.FoxHoundReleases_Click(sender!, e);
    private void FoxSave_Click(object? sender, RoutedEventArgs e) => Host?.FoxSave_Click(sender!, e);
    private void StandaloneDarner_Tapped(object? sender, TappedEventArgs e) => Host?.StandaloneDarner_Tapped(sender, e);
    private void StandaloneFoxHound_Tapped(object? sender, TappedEventArgs e) => Host?.StandaloneFoxHound_Tapped(sender, e);
}
