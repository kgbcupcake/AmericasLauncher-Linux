// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AmericasLauncher.Pages;

/// <summary>
/// VI:MP page, shown by the gear of its Launch card. Only the layout is here (VimpPage.axaml). What the page does is in
/// MainWindow.Vimp.cs: each event is passed on to MainWindow's method of the same name.
/// </summary>
public partial class VimpPage : UserControl
{
    public VimpPage() => InitializeComponent();

    private static MainWindow? Host => MainWindow.Current;

    private void VimpOpen_Click(object? sender, RoutedEventArgs e) => Host?.VimpOpen_Click(sender, e);
    private void VimpInstall_Click(object? sender, RoutedEventArgs e) => Host?.VimpInstall_Click(sender, e);
    private void VimpCheck_Click(object? sender, RoutedEventArgs e) => Host?.VimpCheck_Click(sender, e);
    private void VimpUpdate_Click(object? sender, RoutedEventArgs e) => Host?.VimpUpdate_Click(sender, e);
    private void VimpDelete_Click(object? sender, RoutedEventArgs e) => Host?.VimpDelete_Click(sender, e);
    private void VimpFolder_Click(object? sender, RoutedEventArgs e) => Host?.VimpFolder_Click(sender, e);
    private void VimpWebsite_Click(object? sender, RoutedEventArgs e) => Host?.VimpWebsite_Click(sender, e);
    private void VimpHost_Click(object? sender, RoutedEventArgs e) => Host?.VimpHost_Click(sender, e);
    private void VimpEditRepo_Click(object? sender, RoutedEventArgs e) => Host?.VimpEditRepo_Click(sender, e);
    private void VimpGitHub_Click(object? sender, RoutedEventArgs e) => Host?.VimpGitHub_Click(sender, e);
}
