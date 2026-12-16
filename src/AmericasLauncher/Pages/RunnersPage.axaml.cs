// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace AmericasLauncher.Pages;

/// <summary>
/// Runners page: the runners and where their code comes from. Only the layout is here (RunnersPage.axaml). What the page does is in MainWindow's
/// parts: each event of the page is passed on to MainWindow's method of the same name, and MainWindow reaches the
/// page's controls through MainWindow.PageControls.cs.
/// </summary>
public partial class RunnersPage : UserControl
{
    public RunnersPage() => InitializeComponent();

    private static MainWindow? Host => MainWindow.Current;

    private void OpenRunnerGithub_Click(object? sender, RoutedEventArgs e) => Host?.OpenRunnerGithub_Click(sender!, e);
    private void RemoveRunner_Click(object? sender, RoutedEventArgs e) => Host?.RemoveRunner_Click(sender!, e);
    private void RestoreRunner_Click(object? sender, RoutedEventArgs e) => Host?.RestoreRunner_Click(sender!, e);
    private void AddCustomRunner_Click(object? sender, RoutedEventArgs e) => Host?.AddCustomRunner_Click(sender!, e);
    private void PortRepo_Click(object? sender, RoutedEventArgs e) => Host?.PortRepo_Click(sender!, e);
}
