// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AmericasLauncher.Pages;

/// <summary>Games page: only the layout is here. The cards and what they do are in MainWindow.Games.cs.</summary>
public partial class GamesPage : UserControl
{
    public GamesPage() => InitializeComponent();

    private static MainWindow? Host => MainWindow.Current;

    private void AddGame_Click(object? sender, RoutedEventArgs e) => Host?.AddGame_Click();
}
