// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using AmericasLauncher.Platform;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using AmericasLauncher.Controls;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>Settings: the game folder and the game exe, chosen by hand or with Find game.</summary>
public partial class MainWindow
{
    internal async void BrowseFolder_Click(object? sender, RoutedEventArgs e)
    {
        var folder = await Dialogs.PickFolderAsync(this, "Select the game folder", _config.GameFolder);
        if (folder != null) SetGameFolder(folder);
    }

    private void SetGameFolder(string folder)
    {
        // The game's own folder (or one a level or two above it): its exe is filled in too.
        if (GameLocator.FindIn(folder) is { } game)
        {
            UseFoundGame(game);
            return;
        }
        GameFolderBox.Text = Win(_config.GameFolder = folder);
        _configService.Save(_config);
        UpdateMissingPathsBanner();
        FindGameStatus.Foreground = Brushes.Orange;
        FindGameStatus.Text = GameLocator.IsWinePrefix(folder)
            ? "This folder is a Wine prefix (Lutris, Proton or Bottles), not the game: choose the folder with the game's files (the one with MicrosoftGame.config and game_scarlett_master.exe), or press Find game."
            : "No MicrosoftGame.config or game_scarlett*.exe in this folder: choose the game exe below, or press Find game.";
    }

    private void UseFoundGame(FoundGame game)
    {
        _config.GameFolder = game.Folder;
        _config.GameExe = game.Exe;
        _configService.Save(_config);
        GameFolderBox.Text = Win(game.Folder);
        GameExeBox.Text = Win(game.Exe);
        UpdateMissingPathsBanner();
        FindGameStatus.Foreground = Brushes.LimeGreen;
        FindGameStatus.Text = $"{game.Name}: {Path.GetFileName(game.Exe)}";
    }

    internal async void FindGame_Click(object? sender, RoutedEventArgs e)
    {
        FindGameButton.IsEnabled = false;
        FindGameStatus.Foreground = Brushes.LightSlateGray;
        FindGameStatus.Text = "Searching your drives for Xbox Series games...";
        try
        {
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(60));
            var games = await Task.Run(() => GameLocator.Search(GameLocator.DefaultRoots(), 6, cts.Token));
            if (games.Count == 0)
            {
                FindGameStatus.Foreground = Brushes.Orange;
                FindGameStatus.Text = "No game found. Choose the game exe below (the folder with MicrosoftGame.config).";
                return;
            }
            var game = games.Count == 1 ? games[0] : await PickGameAsync(games);
            if (game != null) UseFoundGame(game);
            else FindGameStatus.Text = "";
        }
        finally
        {
            FindGameButton.IsEnabled = true;
        }
    }

    private async Task<FoundGame?> PickGameAsync(List<FoundGame> games)
    {
        FoundGame? picked = null;
        var win = NewDialog("Find game", 640, 0);
        win.SizeToContent = SizeToContent.Height;
        var list = new StackPanel();
        foreach (var game in games)
        {
            var button = new Button
            {
                Theme = Dialogs.Theme("SecondaryButton"), HorizontalAlignment = HorizontalAlignment.Stretch,
                HorizontalContentAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 0, 0, 6),
                Content = new StackPanel
                {
                    Children =
                    {
                        new TextBlock { Text = game.Name, FontWeight = FontWeight.Bold },
                        new TextBlock { Text = Win(game.Exe), FontSize = 11.5, Foreground = Hex("#94A3B8"), TextWrapping = TextWrapping.Wrap }
                    }
                }
            };
            button.Click += (_, _) => { picked = game; win.Close(); };
            list.Children.Add(button);
        }
        var cancel = new Button { Content = "Cancel", Theme = Dialogs.Theme("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        cancel.Click += (_, _) => win.Close();
        win.Content = DialogLayout(new Control[] { Txt("Choose the game:", 14, "#F8FAFC"), new ScrollViewer { Content = list, MaxHeight = 420 } }, cancel);
        await Dialogs.ShowAsync(win, this);
        return picked;
    }

    internal async void BrowseExe_Click(object? sender, RoutedEventArgs e)
    {
        var file = await Dialogs.PickFileAsync(this, "Select the game exe (game_scarlett_master.exe)", "Game executable (*.exe)", ["*.exe", "*.EXE", "*.Exe"], _config.GameFolder);
        if (file != null) SetGameExe(file);
    }

    private void SetGameExe(string file)
    {
        FindGameStatus.Text = "";
        GameExeBox.Text = Win(_config.GameExe = file);

        // Convenience: if no folder was chosen yet, use the exe's folder.
        if (string.IsNullOrWhiteSpace(_config.GameFolder))
            GameFolderBox.Text = Win(_config.GameFolder = Path.GetDirectoryName(file) ?? "");

        _configService.Save(_config);
        UpdateReShadeStatus();
        UpdateMissingPathsBanner();
    }
}
