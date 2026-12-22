// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AmericasLauncher.Pages;

/// <summary>
/// AmericasM page. Only the layout is here (AmericasMPage.axaml). What the page does is in MainWindow.AmericasM.cs:
/// each event of the page is passed on to MainWindow's method of the same name, and MainWindow reaches the page's
/// controls through MainWindow.PageControls.cs.
/// </summary>
public partial class AmericasMPage : UserControl
{
    public AmericasMPage() => InitializeComponent();

    private static MainWindow? Host => MainWindow.Current;

    private void AmericasMOpen_Click(object? sender, RoutedEventArgs e) => Host?.AmericasMOpen_Click(sender, e);
    private void AmericasMInstall_Click(object? sender, RoutedEventArgs e) => Host?.AmericasMInstall_Click(sender, e);
    private void AmericasMCheck_Click(object? sender, RoutedEventArgs e) => Host?.AmericasMCheck_Click(sender, e);
    private void AmericasMFolder_Click(object? sender, RoutedEventArgs e) => Host?.AmericasMFolder_Click(sender, e);
    private void AmericasMWebsite_Click(object? sender, RoutedEventArgs e) => Host?.AmericasMWebsite_Click(sender, e);
    private void AmericasMServers_Click(object? sender, RoutedEventArgs e) => Host?.AmericasMServers_Click(sender, e);
    private void AmericasMEditRepo_Click(object? sender, RoutedEventArgs e) => Host?.AmericasMEditRepo_Click(sender, e);
    private void AmericasMGitHub_Click(object? sender, RoutedEventArgs e) => Host?.AmericasMGitHub_Click(sender, e);
}
