// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace AmericasLauncher.Pages;

/// <summary>
/// Save page: where the save games are. Only the layout is here (SavePage.axaml). What the page does is in MainWindow's
/// parts: each event of the page is passed on to MainWindow's method of the same name, and MainWindow reaches the
/// page's controls through MainWindow.PageControls.cs.
/// </summary>
public partial class SavePage : UserControl
{
    public SavePage() => InitializeComponent();

    private static MainWindow? Host => MainWindow.Current;

    private void CnfSaveOpen_Click(object? sender, RoutedEventArgs e) => Host?.CnfSaveOpen_Click(sender!, e);
    private void CnfCommunitySaveOpen_Click(object? sender, RoutedEventArgs e) => Host?.CnfCommunitySaveOpen_Click(sender!, e);
    private void CnfSaveRefresh_Click(object? sender, RoutedEventArgs e) => Host?.CnfSaveRefresh_Click(sender!, e);
    private void SaveOpen_Click(object? sender, RoutedEventArgs e) => Host?.SaveOpen_Click(sender!, e);
    private void SaveRefresh_Click(object? sender, RoutedEventArgs e) => Host?.SaveRefresh_Click(sender!, e);
    private void SaveVicOpen_Click(object? sender, RoutedEventArgs e) => Host?.SaveVicOpen_Click(sender!, e);
    private void SaveVicRefresh_Click(object? sender, RoutedEventArgs e) => Host?.SaveVicRefresh_Click(sender!, e);
}
