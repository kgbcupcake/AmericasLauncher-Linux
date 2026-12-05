// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace AmericasLauncher.Pages;

/// <summary>
/// Port Status page. Only the layout is here (PortStatusPage.axaml). What the page does is in MainWindow's
/// parts: each event of the page is passed on to MainWindow's method of the same name, and MainWindow reaches the
/// page's controls through MainWindow.PageControls.cs.
/// </summary>
public partial class PortStatusPage : UserControl
{
    public PortStatusPage() => InitializeComponent();

    private static MainWindow? Host => MainWindow.Current;

    private void Link_Click(object? sender, RoutedEventArgs e) => Host?.Link_Click(sender!, e);
    private void PortFollow_Click(object? sender, RoutedEventArgs e) => Host?.PortFollow_Click(sender!, e);
    private void PortRefresh_Click(object? sender, RoutedEventArgs e) => Host?.PortRefresh_Click(sender!, e);
    private void PortRepo_Click(object? sender, RoutedEventArgs e) => Host?.PortRepo_Click(sender!, e);
    private void PortReport_Click(object? sender, RoutedEventArgs e) => Host?.PortReport_Click(sender!, e);
}
