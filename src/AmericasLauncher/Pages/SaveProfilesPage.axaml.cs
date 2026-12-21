// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AmericasLauncher.Pages;

public partial class SaveProfilesPage : UserControl
{
    public SaveProfilesPage() => InitializeComponent();
    private static MainWindow? Host => MainWindow.Current;
    private void Runner_Changed(object? sender, SelectionChangedEventArgs e) => Host?.SaveProfileRunnerChanged();
    private void Profile_Changed(object? sender, SelectionChangedEventArgs e) => Host?.SaveProfileChanged();
    private void New_Click(object? sender, RoutedEventArgs e) => Host?.SaveProfileNew_Click();
    private void Rename_Click(object? sender, RoutedEventArgs e) => Host?.SaveProfileRename_Click();
    private void Remove_Click(object? sender, RoutedEventArgs e) => Host?.SaveProfileRemove_Click();
    private void ChooseSave_Click(object? sender, RoutedEventArgs e) => Host?.SaveProfileChooseSave_Click();
    private void LocalSaves_Click(object? sender, RoutedEventArgs e) => Host?.SaveProfileLocalSaves_Click();
    private void Open_Click(object? sender, RoutedEventArgs e) => Host?.SaveProfileOpen_Click();
}
