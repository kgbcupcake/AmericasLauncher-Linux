// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AmericasLauncher.Pages;

/// <summary>
/// VIctory Suspect page. Only the layout is here (SuspectPage.axaml). What the page does is in MainWindow.Suspect.cs:
/// each event of the page is passed on to MainWindow's method of the same name, and MainWindow reaches the page's
/// controls through MainWindow.PageControls.cs.
/// </summary>
public partial class SuspectPage : UserControl
{
    public SuspectPage() => InitializeComponent();

    private static MainWindow? Host => MainWindow.Current;

    private void SuspectOpen_Click(object? sender, RoutedEventArgs e) => Host?.SuspectOpen_Click(sender, e);
    private void SuspectInstall_Click(object? sender, RoutedEventArgs e) => Host?.SuspectInstall_Click(sender, e);
    private void SuspectCheck_Click(object? sender, RoutedEventArgs e) => Host?.SuspectCheck_Click(sender, e);
    private void SuspectFolder_Click(object? sender, RoutedEventArgs e) => Host?.SuspectFolder_Click(sender, e);
    private void SuspectWebsite_Click(object? sender, RoutedEventArgs e) => Host?.SuspectWebsite_Click(sender, e);
    private void SuspectGit_Click(object? sender, RoutedEventArgs e) => Host?.SuspectGit_Click(sender, e);
}
