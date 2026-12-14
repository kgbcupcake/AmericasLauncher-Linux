// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AmericasLauncher.Pages;

/// <summary>
/// VODKA page (a sub-page of Launch, under CNF): only the layout. What it does is in MainWindow.Vodka.cs; each event
/// is passed on to MainWindow's method of the same name.
/// </summary>
public partial class VodkaPage : UserControl
{
    public VodkaPage() => InitializeComponent();

    private static MainWindow? Host => MainWindow.Current;

    private void VodkaToCnf_Click(object? sender, RoutedEventArgs e) => Host?.VodkaToCnf_Click(sender, e);
    private void VodkaFolder_Click(object? sender, RoutedEventArgs e) => Host?.VodkaFolder_Click(sender, e);
    private void VodkaGitHub_Click(object? sender, RoutedEventArgs e) => Host?.VodkaGitHub_Click(sender, e);
    private void VodkaLauncher_Click(object? sender, RoutedEventArgs e) => Host?.VodkaLauncher_Click(sender, e);
    private void VodkaRefresh_Click(object? sender, RoutedEventArgs e) => Host?.VodkaRefresh_Click(sender, e);
}
