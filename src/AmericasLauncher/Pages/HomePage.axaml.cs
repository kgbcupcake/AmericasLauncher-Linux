// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace AmericasLauncher.Pages;

/// <summary>
/// Home page: Quick Play, recommended runners, planned updates and profiles. Only the layout is here (HomePage.axaml). What the page does is in MainWindow's
/// parts: each event of the page is passed on to MainWindow's method of the same name, and MainWindow reaches the
/// page's controls through MainWindow.PageControls.cs.
/// </summary>
public partial class HomePage : UserControl
{
    public HomePage() => InitializeComponent();

    private static MainWindow? Host => MainWindow.Current;

    private void RunnerChip_Click(object? sender, RoutedEventArgs e) => Host?.OpenPage((sender as Control)?.Tag as string);
    private void OneClickBuild_Click(object? sender, RoutedEventArgs e) => Host?.OneClickBuild_Click(sender!, e);
    private void OneClickChange_Click(object? sender, RoutedEventArgs e) => Host?.OneClickChange_Click(sender!, e);
    private void OneClickCheck_Click(object? sender, RoutedEventArgs e) => Host?.OneClickCheck_Click(sender!, e);
    private void OneClickDelete_Click(object? sender, RoutedEventArgs e) => Host?.OneClickDelete_Click(sender!, e);
    private void OneClickGear_Click(object? sender, RoutedEventArgs e) => Host?.OneClickGear_Click(sender!, e);
    private void OneClickNewSetup_Click(object? sender, RoutedEventArgs e) => Host?.OneClickNewSetup_Click(sender!, e);
    private void OneClickPlay_Click(object? sender, RoutedEventArgs e) => Host?.OneClickPlay_Click(sender!, e);
    private void ProfileSave_Click(object? sender, RoutedEventArgs e) => Host?.ProfileSave_Click(sender!, e);
}
