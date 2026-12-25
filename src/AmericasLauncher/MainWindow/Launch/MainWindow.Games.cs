// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using System.IO;
using AmericasLauncher.Controls;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Games (Play > Games): the games the player added (AppConfig.Games), each played with the runner chosen for it.
/// Based on upstream PR #1239 (Launch Games), fitted to this launcher's Avalonia pages.
/// A game is named from its own files (Services/GameIdentity.cs). Playing it makes it the game the runners start
/// (Settings > Game Folder and Game Exe); a different folder is asked first. Remove takes only the entry off the list.
/// </summary>
public partial class MainWindow
{
    private const string GamesCaption = "Games";
    private const string CnfRunnerPrefix = "cnf:";

    /// <summary>A runner a game can be played with: a runner profile, or a Larp Based runner.</summary>
    private sealed record GameRunner(string Id, string Name, RunnerProfile? Profile, CnfRunner? Cnf);

    private static string GameRunnerId(CnfRunner cnf) => CnfRunnerPrefix + cnf;

    /// <summary>The runner a game names; null when it names none, or one this launcher no longer has.</summary>
    private GameRunner? FindGameRunner(string id)
    {
        if (string.IsNullOrEmpty(id)) return null;
        if (id.StartsWith(CnfRunnerPrefix, StringComparison.Ordinal))
            return Enum.TryParse<CnfRunner>(id[CnfRunnerPrefix.Length..], out var cnf) && Enum.IsDefined(cnf)
                ? new GameRunner(id, CnfDisplayName(cnf), null, cnf) : null;
        return _launchProfiles.FirstOrDefault(p => p.Id == id) is { } profile ? new GameRunner(id, profile.Name, profile, null) : null;
    }

    private bool GameRunnerInstalled(GameRunner runner) =>
        runner.Cnf is { } cnf ? CnfInstalledFor(cnf) : runner.Profile is { } p && RunnerInstalled(p);

    /// <summary>The runners a game can be given: the installed ones, and the one it has now even when it is not installed.</summary>
    private List<GameRunner> GameRunnerChoices(string currentId)
    {
        var all = Enum.GetValues<CnfRunner>().Select(c => new GameRunner(GameRunnerId(c), CnfDisplayName(c), null, c))
            .Concat(_launchProfiles.Select(p => new GameRunner(p.Id, p.Name, p, null)));
        return all.Where(r => r.Id == currentId || GameRunnerInstalled(r)).ToList();
    }

    // ---- The cards ------------------------------------------------------------------------------------------------------

    private bool _gamesFilling;

    private void RenderGameCards()
    {
        if (GamesView?.GameCards is not { } panel) return;
        _config.Games ??= new();
        panel.Children.Clear();
        GamesView.GamesEmptyText.IsVisible = _config.Games.Count == 0;
        foreach (var game in _config.Games)
            panel.Children.Add(GameCard(game));
    }

    private Control GameCard(GameEntry game)
    {
        var info = GameIdentity.Detect(game.Exe, game.Folder);
        var runner = FindGameRunner(game.RunnerId);
        var inUse = GamePaths.GameExeExists(game.Exe) && string.Equals(game.Exe, _config.GameExe, StringComparison.Ordinal);

        // The cover: the game's splash, else its logo, else a picture of the launcher's own.
        var cover = new Grid { Height = 110, ClipToBounds = true, Background = ThemeBrush("AccentSubtleBrush") };
        var art = LoadGameImage(info.Splash) ?? LoadGameImage(info.Logo);
        cover.Children.Add(new Image
        {
            Source = (IImage?)art ?? Pages.RunnersPage.FallbackFor(game.Id), Stretch = Stretch.UniformToFill, Opacity = art == null ? 0.7 : 1
        });
        cover.Children.Add(new Border { Background = Dialogs.Hex("#7608121C") });
        cover.Children.Add(new TextBlock
        {
            Text = game.Name, FontSize = 18, FontWeight = FontWeight.Bold, Foreground = ThemeBrush("TextBrightBrush"),
            TextTrimming = TextTrimming.CharacterEllipsis, VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(12, 0, 12, 12)
        });

        var body = new StackPanel { Margin = new Thickness(12, 10, 12, 12), Spacing = 7 };
        body.Children.Add(new TextBlock
        {
            Text = (runner == null ? "NO RUNNER YET" : "WITH " + runner.Name.ToUpperInvariant()) + (inUse ? "  ·  IN USE" : ""),
            FontSize = 10, FontWeight = FontWeight.SemiBold, Foreground = ThemeBrush(runner == null ? "TextDimBrush" : "AccentBrush"),
            TextTrimming = TextTrimming.CharacterEllipsis
        });
        var detail = string.Join("  ·  ", new[] { info.Publisher, info.Version }.Where(s => s.Length > 0));
        body.Children.Add(new TextBlock
        {
            Text = detail.Length > 0 ? detail : Win(game.Exe), FontSize = 11, Foreground = ThemeBrush("TextDimBrush"),
            TextTrimming = TextTrimming.CharacterEllipsis
        });
        ToolTip.SetTip(body.Children[^1], Win(game.Exe));

        // The runner that plays it, changed at any time.
        var box = new ComboBox { HorizontalAlignment = HorizontalAlignment.Stretch };
        ToolTip.SetTip(box, "The runner that plays this game");
        _gamesFilling = true;
        try
        {
            box.Items.Add(new ComboBoxItem { Content = "Choose a runner", Tag = "" });
            foreach (var choice in GameRunnerChoices(game.RunnerId))
                box.Items.Add(new ComboBoxItem { Content = choice.Name, Tag = choice.Id });
            box.SelectedItem = box.Items.OfType<ComboBoxItem>().FirstOrDefault(i => (string)i.Tag! == game.RunnerId) ?? box.Items[0];
        }
        finally { _gamesFilling = false; }
        box.SelectionChanged += (_, _) =>
        {
            if (_gamesFilling || box.SelectedItem is not ComboBoxItem { Tag: string id } || id == game.RunnerId) return;
            game.RunnerId = id;
            _configService.Save(_config);
            // Built again once the drop-down has closed: replacing it while it handles the click would reopen it.
            Dispatcher.UIThread.Post(RenderGameCards);
        };
        body.Children.Add(box);

        // ··· (Copy, Rename, Remove) on the left, Play on the right.
        var copy = new MenuItem { Header = "Copy, for another runner" };
        copy.Click += async (_, _) => await CopyGameAsync(game);
        var rename = new MenuItem { Header = "Rename" };
        rename.Click += async (_, _) => await RenameGameAsync(game);
        var remove = new MenuItem { Header = "Remove from the list" };
        remove.Click += async (_, _) => await RemoveGameAsync(game);
        var menu = new MenuFlyout { Placement = PlacementMode.BottomEdgeAlignedLeft };
        foreach (var item in new[] { copy, rename, remove }) menu.Items.Add(item);
        var more = new Button { Content = "···", Theme = Dialogs.Theme("SecondaryButton"), Padding = new Thickness(10, 5), Flyout = menu };
        ToolTip.SetTip(more, "Copy, rename or remove");
        var installed = runner != null && GameRunnerInstalled(runner);
        var play = new Button
        {
            Content = runner == null || installed ? "Play" : "Install runner",
            Theme = Dialogs.Theme(runner == null || installed ? "PlayButton" : "PatriotBlueButton"),
            Padding = new Thickness(9, 5), Margin = new Thickness(6, 0, 0, 0), IsEnabled = runner != null && !_cnfBusy
        };
        play.Click += async (_, _) => await PlayGameAsync(game);
        var buttons = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto") };
        Grid.SetColumn(play, 2);
        buttons.Children.Add(more);
        buttons.Children.Add(play);
        body.Children.Add(buttons);

        var content = new StackPanel();
        content.Children.Add(cover);
        content.Children.Add(body);
        return new Border
        {
            Width = 286, Margin = new Thickness(0, 0, 12, 12),
            Background = ThemeBrush("CardBrush"), BorderBrush = ThemeBrush(inUse ? "AccentDimBrush" : "CardBorderBrush"),
            BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), ClipToBounds = true, Child = content
        };
    }

    private readonly Dictionary<string, Bitmap?> _gameArtCache = new(StringComparer.Ordinal);

    /// <summary>An image the game ships (its logo or splash), read once; null when there is none or it cannot be read.</summary>
    private Bitmap? LoadGameImage(string path)
    {
        if (string.IsNullOrEmpty(path)) return null;
        if (_gameArtCache.TryGetValue(path, out var cached)) return cached;
        Bitmap? bitmap = null;
        try
        {
            using var stream = File.OpenRead(path);
            bitmap = Bitmap.DecodeToWidth(stream, 900);
        }
        catch (Exception) { /* an unreadable or broken image only means no art */ }
        return _gameArtCache[path] = bitmap;
    }

    // ---- Play ----------------------------------------------------------------------------------------------------------

    /// <summary>Makes the game the one the runners start, then starts it with its runner (or installs the runner).</summary>
    private async Task PlayGameAsync(GameEntry game)
    {
        if (FindGameRunner(game.RunnerId) is not { } runner)
        {
            await LocBox.Show($"Choose the runner that plays {game.Name} first, on its card on the Games page.",
                GamesCaption, MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (!GamePaths.GameExeExists(game.Exe))
        {
            await LocBox.Show($"{game.Name}'s .exe is not there any more:\n\n{Win(game.Exe)}\n\nRemove the game and add it again.",
                GamesCaption, MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        var installed = GameRunnerInstalled(runner);
        if (installed && (SaveBackupGameRunning || _launchCts != null))
        {
            await LocBox.Show("A game is running already. Stop it first.", GamesCaption, MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (!await UseGameForRunnersAsync(game)) return;

        if (runner.Cnf is { } cnf)
        {
            CnfSelectRunner(cnf);
            if (installed) CnfQuickPlay_Click(null, new RoutedEventArgs());
            else CnfNavButton.IsChecked = true;   // its page installs it
            return;
        }
        RunnerBox.SelectedItem = runner.Profile;
        LaunchNavButton.IsChecked = true;   // the runner console shows what happens
        if (installed) Launch_Click(null, new RoutedEventArgs());
        else Install_Click(null, new RoutedEventArgs());
    }

    /// <summary>
    /// Makes the game the one the runners start (Game Folder and Game Exe). A different Game Folder also changes where
    /// some runners are installed, so that is asked first. False when the player declines.
    /// </summary>
    private async Task<bool> UseGameForRunnersAsync(GameEntry game)
    {
        var sameFolder = string.Equals(Path.TrimEndingDirectorySeparator(_config.GameFolder), Path.TrimEndingDirectorySeparator(game.Folder),
            StringComparison.Ordinal);
        if (sameFolder && string.Equals(game.Exe, _config.GameExe, StringComparison.Ordinal)) return true;
        if (!sameFolder && !string.IsNullOrWhiteSpace(_config.GameFolder))
        {
            var answer = await LocBox.Show(
                $"Play {game.Name}? Its folder becomes the Game Folder, which also changes where some runners are installed.\n\n{Win(game.Folder)}",
                GamesCaption, MessageBoxButton.OKCancel, MessageBoxImage.Question);
            if (answer != MessageBoxResult.OK) return false;
        }
        _config.GameFolder = game.Folder;
        _config.GameExe = game.Exe;
        _configService.Save(_config);
        GameFolderBox.Text = Win(game.Folder);
        GameExeBox.Text = Win(game.Exe);
        UpdateReShadeStatus();
        UpdateMissingPathsBanner();
        RenderGameCards();   // the card now says IN USE
        return true;
    }

    // ---- Add, copy, rename, remove ------------------------------------------------------------------------------------

    internal async void AddGame_Click()
    {
        var exe = await Dialogs.PickFileAsync(this, "Select the game's .exe", "Game executable (*.exe)", ["*.exe", "*.EXE", "*.Exe"],
            string.IsNullOrWhiteSpace(_config.GameFolder) ? null : _config.GameFolder);
        if (exe == null || !GamePaths.GameExeExists(exe) || Path.GetDirectoryName(exe) is not { } folder) return;
        if (GamePaths.IsLauncherOrRunner(exe))
        {
            await LocBox.Show("That .exe is the launcher or a runner, not a game. Select the game's own .exe.", GamesCaption,
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (GamePaths.Is32BitProgram(exe))
        {
            await LocBox.Show("That .exe is a 32-bit program. The runners start 64-bit games: select the game's own .exe.", GamesCaption,
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        // The game's own folder is the one with its manifest (MicrosoftGame.config), when the exe is in a sub-folder.
        if (GameLocator.FindIn(folder) is { } found && string.Equals(found.Exe, exe, StringComparison.Ordinal)) folder = found.Folder;
        var info = GameIdentity.Detect(exe, folder);
        var game = new GameEntry { Id = GameEntry.NewId(), Name = info.Name, Folder = folder, Exe = exe };
        game.RunnerId = await PickGameRunnerAsync(game.Name) ?? "";
        _config.Games.Add(game);
        _configService.Save(_config);
        RenderGameCards();
    }

    /// <summary>Asks which runner plays the game. Null when the player chooses later.</summary>
    private async Task<string?> PickGameRunnerAsync(string gameName)
    {
        var choices = GameRunnerChoices("");
        string? picked = null;
        var win = NewDialog(GamesCaption, 440, 0);
        win.SizeToContent = SizeToContent.Height;
        var list = new StackPanel();
        foreach (var choice in choices)
        {
            var button = new Button
            {
                Content = choice.Name, Theme = Dialogs.Theme("SecondaryButton"), Padding = new Thickness(18, 8),
                Margin = new Thickness(0, 0, 0, 6), HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Left
            };
            button.Click += (_, _) => { picked = choice.Id; win.Close(); };
            list.Children.Add(button);
        }
        var later = new Button { Content = "Choose later", Theme = Dialogs.Theme("SecondaryButton"), Padding = new Thickness(18, 8), IsCancel = true };
        later.Click += (_, _) => win.Close();
        win.Content = DialogLayout(new Control[]
        {
            Txt(choices.Count == 0
                ? "No runner is installed yet. Install one under Play > Runners, then choose it on the game's card."
                : $"Which runner plays {gameName}? You can change it at any time on the game's card."),
            new ScrollViewer { Content = list, MaxHeight = 420 }
        }, later);
        await Dialogs.ShowAsync(win, this);
        return picked;
    }

    private async Task CopyGameAsync(GameEntry game)
    {
        var copy = GameList.Copy(game);
        copy.RunnerId = await PickGameRunnerAsync(copy.Name) ?? "";
        _config.Games.Insert(_config.Games.IndexOf(game) + 1, copy);
        _configService.Save(_config);
        RenderGameCards();
    }

    private async Task RenameGameAsync(GameEntry game)
    {
        var name = (await AskText("Rename game", "Name for this game:", game.Name))?.Trim();
        if (string.IsNullOrEmpty(name) || name == game.Name) return;
        game.Name = name;
        game.NameSetByPlayer = true;
        _configService.Save(_config);
        RenderGameCards();
    }

    /// <summary>Takes the game off the list. Its files, saves and runner stay as they are.</summary>
    private async Task RemoveGameAsync(GameEntry game)
    {
        var answer = await LocBox.Show(
            $"Remove {game.Name} from Games? Only the entry goes: the game's files, its saves and the runner stay as they are.",
            GamesCaption, MessageBoxButton.OKCancel, MessageBoxImage.Question);
        if (answer != MessageBoxResult.OK) return;
        GameList.Remove(_config, game);
        _configService.Save(_config);
        RenderGameCards();
    }
}
