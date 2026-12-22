// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AmericasLauncher.Pages;

/// <summary>
/// SixM page. Only the layout is here (SixMPage.axaml). What the page does is in MainWindow.SixM.cs: each event of the
/// page is passed on to MainWindow's method of the same name, and MainWindow reaches the page's controls through
/// MainWindow.PageControls.cs.
/// </summary>
public partial class SixMPage : UserControl
{
    public SixMPage() => InitializeComponent();

    private static MainWindow? Host => MainWindow.Current;

    private void SixMOpen_Click(object? sender, RoutedEventArgs e) => Host?.SixMOpen_Click(sender, e);
    private void SixMInstall_Click(object? sender, RoutedEventArgs e) => Host?.SixMInstall_Click(sender, e);
    private void SixMUpdate_Click(object? sender, RoutedEventArgs e) => Host?.SixMUpdate_Click(sender, e);
    private void SixMCheck_Click(object? sender, RoutedEventArgs e) => Host?.SixMCheck_Click(sender, e);
    private void SixMFolder_Click(object? sender, RoutedEventArgs e) => Host?.SixMFolder_Click(sender, e);
    private void SixMQuit_Click(object? sender, RoutedEventArgs e) => Host?.SixMQuit_Click(sender, e);
    private void SixMWebsite_Click(object? sender, RoutedEventArgs e) => Host?.SixMWebsite_Click(sender, e);
    private void SixMEditRepo_Click(object? sender, RoutedEventArgs e) => Host?.SixMEditRepo_Click(sender, e);
    private void SixMGitHub_Click(object? sender, RoutedEventArgs e) => Host?.SixMGitHub_Click(sender, e);
}
