// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;
using System.IO;
using AmericasLauncher.Controls;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// First-start welcome, after upstream v3.3's: a short intro (logo, "Welcome to", the launcher's name) over the cover
/// art, then a setup window in three steps: language and game, a runner, how to use the launcher. Every step can be
/// skipped, and closing the window ends the setup too. An install that already had a config never sees it.
/// </summary>
public partial class MainWindow
{
    /// <summary>Every language the launcher is translated into, as the language box lists them.</summary>
    internal static readonly (string Tag, string Name)[] LauncherLanguages =
    [
        ("en", "English"), ("ru", "Русский"), ("uk", "Українська"), ("ro", "Română"), ("es", "Español"), ("fr", "Français"),
        ("tr", "Türkçe"), ("pl", "Polski"), ("pt", "Português (BR)"), ("zh-Hans", "简体中文"), ("zh-Hant", "繁體中文"),
        ("ca", "Català"), ("gl", "Galego"), ("de", "Deutsch"), ("nl", "Nederlands"), ("it", "Italiano"), ("fa", "فارسی"),
        ("ar", "العربية"), ("th", "ไทย"),
    ];

    private static readonly Lazy<Bitmap?> LogoArt = new(() =>
    {
        try
        {
            using var stream = AssetLoader.Open(new Uri("avares://AmericasLauncher/assets/logo.png"));
            return new Bitmap(stream);
        }
        catch (Exception e) when (e is IOException or FileNotFoundException or InvalidOperationException or ArgumentException)
        {
            return null;
        }
    });

    private static IBrush BrandGradient => new LinearGradientBrush
    {
        StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative), EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
        GradientStops = { new GradientStop(Color.Parse("#ff3d8b"), 0), new GradientStop(Color.Parse("#b45cd6"), 0.55), new GradientStop(Color.Parse("#2ef2c4"), 1) },
    };

    private void StartWelcomeIfPending()
    {
        if (_config.WelcomeSetupDone == true) return;
        ShowWelcomeIntro();
    }

    /// <summary>The intro: an opaque layer over the whole window, so nothing behind it can be clicked. A click or a key skips it.</summary>
    private void ShowWelcomeIntro()
    {
        var fade = new Transitions { new DoubleTransition { Property = OpacityProperty, Duration = TimeSpan.FromMilliseconds(600) } };
        var content = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, Opacity = 0, Transitions = fade };
        if (LogoArt.Value is { } logo) content.Children.Add(new Image { Source = logo, Width = 148, HorizontalAlignment = HorizontalAlignment.Center });
        content.Children.Add(new TextBlock
        {
            Text = Localizer.T("Welcome to"), FontSize = 22, Foreground = ThemeBrush("TextDimBrush"),
            HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 28, 0, 0),
        });
        content.Children.Add(new TextBlock
        {
            Text = "Americas Launcher", FontSize = 60, FontWeight = FontWeight.SemiBold, Foreground = Brushes.White,
            HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 4, 0, 0),
        });
        content.Children.Add(new Border { Width = 240, Height = 3, CornerRadius = new CornerRadius(1.5), Margin = new Thickness(0, 20, 0, 0), Background = BrandGradient });

        var layer = new Grid { Background = Hex("#0f0a16"), Focusable = true, ClipToBounds = true, ZIndex = 1000 };
        if (CoverArt.Value is { } art) layer.Children.Add(new Image { Source = art, Stretch = Stretch.UniformToFill, Opacity = 0.4 });
        layer.Children.Add(new Border
        {
            Background = new RadialGradientBrush
            {
                RadiusX = new RelativeScalar(0.75, RelativeUnit.Relative), RadiusY = new RelativeScalar(0.75, RelativeUnit.Relative),
                GradientStops = { new GradientStop(Color.Parse("#8C0f0a16"), 0), new GradientStop(Color.Parse("#E00f0a16"), 1) },
            },
        });
        layer.Children.Add(content);
        Grid.SetRowSpan(layer, Math.Max(1, RootGrid.RowDefinitions.Count));
        Grid.SetColumnSpan(layer, Math.Max(1, RootGrid.ColumnDefinitions.Count));
        RootGrid.Children.Add(layer);
        layer.Focus();

        var opened = false;
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(2800) };
        void OpenSetup()
        {
            if (opened) return;
            opened = true;
            timer.Stop();
            content.IsVisible = false;
            Dispatcher.UIThread.Post(async () => await ShowWelcomeSetupAsync(layer), DispatcherPriority.Background);
        }
        timer.Tick += (_, _) => OpenSetup();
        layer.PointerPressed += (_, _) => OpenSetup();
        layer.KeyDown += (_, _) => OpenSetup();
        Dispatcher.UIThread.Post(() => content.Opacity = 1, DispatcherPriority.Background);
        timer.Start();
    }

    private async Task ShowWelcomeSetupAsync(Grid layer)
    {
        Func<Task>? next = null;
        await new WelcomeSetup(this).ShowAsync(after => next = after);
        layer.Transitions = new Transitions { new DoubleTransition { Property = OpacityProperty, Duration = TimeSpan.FromMilliseconds(300) } };
        layer.IsHitTestVisible = false;
        layer.Opacity = 0;
        DispatcherTimer.RunOnce(() => RootGrid.Children.Remove(layer), TimeSpan.FromMilliseconds(350));
        // A runner picked in the setup is installed from its own page, with the launcher usable.
        if (next != null) await next();
    }

    /// <summary>Saves the language picked in the setup and puts the launcher in it.</summary>
    internal void SetLauncherLanguage(string language)
    {
        _config.Language = language;
        _configService.Save(_config);
        Localizer.SetLanguage(language);
        SyncLanguageBox();
    }

    private void SyncLanguageBox()
    {
        _languageInit = true;
        try
        {
            LanguageBox.SelectedItem = LanguageBox.Items.OfType<ComboBoxItem>().FirstOrDefault(i => i.Tag as string == Localizer.Language)
                                       ?? LanguageBox.Items.OfType<ComboBoxItem>().FirstOrDefault();
        }
        finally { _languageInit = false; }
    }

    /// <summary>What is wrong with the chosen game, or null when the folder and the exe are good.</summary>
    internal string? WelcomeGameProblem()
    {
        if (string.IsNullOrWhiteSpace(_config.GameFolder) || !Directory.Exists(_config.GameFolder)) return "Choose the game folder.";
        if (string.IsNullOrWhiteSpace(_config.GameExe) || !File.Exists(_config.GameExe)) return "Choose the game exe.";
        return string.Equals(Path.GetFullPath(Path.GetDirectoryName(_config.GameExe)!), Path.GetFullPath(_config.GameFolder).TrimEnd(Path.DirectorySeparatorChar), StringComparison.Ordinal)
            ? null
            : "The game exe must be directly inside the game folder. If it is not, first move the game exe into the game folder.";
    }

    internal bool WelcomeGameChosen => !string.IsNullOrWhiteSpace(_config.GameFolder) && !string.IsNullOrWhiteSpace(_config.GameExe);

    internal async Task WelcomePickFolderAsync(Window owner)
    {
        var folder = await Dialogs.PickFolderAsync(owner, "Select the game folder", _config.GameFolder);
        if (folder != null) SetGameFolder(folder);
    }

    internal async Task WelcomePickExeAsync(Window owner)
    {
        var file = await Dialogs.PickFileAsync(owner, "Select the game exe (game_scarlett_master.exe)", "Game executable (*.exe)", ["*.exe", "*.EXE", "*.Exe"], _config.GameFolder);
        if (file != null) SetGameExe(file);
    }

    /// <summary>Find game, as in Settings. Returns what to show under the paths.</summary>
    internal async Task<string> WelcomeFindGameAsync()
    {
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(60));
        var games = await Task.Run(() => GameLocator.Search(GameLocator.DefaultRoots(), 6, cts.Token));
        if (games.Count == 0) return "No game found. Choose the game folder and exe yourself.";
        var game = games.Count == 1 ? games[0] : await PickGameAsync(games);
        if (game == null) return "";
        UseFoundGame(game);
        return $"{game.Name}: {Path.GetFileName(game.Exe)}";
    }

    internal void SaveWelcomeDone()
    {
        _config.WelcomeSetupDone = true;
        _configService.Save(_config);
    }

    /// <summary>A runner picked in the setup: Larp Based opens on it, and a runner not installed yet is installed.</summary>
    internal async Task WelcomeSetUpRunnerAsync(CnfRunner runner)
    {
        CnfNavButton.IsChecked = true;
        CnfSelectRunner(runner);
        if (!CnfInstalledFor(runner)) await CnfInstallLastAsync();
    }

    internal void WelcomeOpenLaunch() => LaunchNavButton.IsChecked = true;
}

/// <summary>The setup window of the first-start welcome (see <see cref="MainWindow.StartWelcomeIfPending"/>).</summary>
internal sealed class WelcomeSetup
{
    private const int PageCount = 3;
    private readonly MainWindow _owner;
    private readonly Window _win;
    private readonly Control[] _pages = new Control[PageCount];
    private readonly (Border Dot, TextBlock Number, TextBlock Text)[] _steps = new (Border, TextBlock, TextBlock)[PageCount];
    private readonly ScrollViewer _scroller = new();
    private readonly Button _back = Dialogs.NewButton("Back", false);
    private readonly Button _next = Dialogs.NewButton("Next", true);
    private readonly TextBlock _recommend = new() { FontSize = 12.5, TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center, Foreground = Dialogs.Hex("#7d6c85") };
    private readonly TextBlock _folderPath = PathText(), _exePath = PathText();
    private readonly TextBlock _folderMark = Mark(), _exeMark = Mark();
    private readonly TextBlock _pathNote = new() { FontSize = 12.5, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 12, 0, 0) };
    private int _page;
    private Func<Task>? _after;
    private Action<Func<Task>>? _setAfter;

    public WelcomeSetup(MainWindow owner)
    {
        _owner = owner;
        _win = Dialogs.NewWindow("Welcome to Americas Launcher", 1000, 640);
        _win.MinWidth = 760;
        _win.MinHeight = 520;
        _win.Background = Dialogs.Hex("#0f0a16");
        _pages[0] = BeginPage();
        _pages[1] = RunnerPage();
        _pages[2] = HowToPage();

        var rail = Rail();
        var host = new Grid();
        foreach (var page in _pages) host.Children.Add(page);
        _scroller.Content = new Border { Padding = new Thickness(44, 36, 44, 24), Child = host };
        _back.Click += (_, _) => ShowPage(_page - 1);
        _next.Click += (_, _) => { if (_page == PageCount - 1) _win.Close(); else ShowPage(_page + 1); };
        var footer = new Border
        {
            Padding = new Thickness(44, 14, 44, 18), BorderBrush = Dialogs.Hex("#2a1d38"), BorderThickness = new Thickness(0, 1, 0, 0),
            Child = new DockPanel
            {
                Children =
                {
                    new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10, [DockPanel.DockProperty] = Dock.Right, Children = { _back, _next } },
                    _recommend,
                },
            },
        };
        var right = new Grid { RowDefinitions = new RowDefinitions("*,Auto") };
        right.Children.Add(_scroller);
        Grid.SetRow(footer, 1);
        right.Children.Add(footer);
        var root = new Grid { ColumnDefinitions = new ColumnDefinitions("250,*") };
        root.Children.Add(rail);
        Grid.SetColumn(right, 1);
        root.Children.Add(right);
        _win.Content = root;
        _win.Activated += (_, _) => UpdateState();
        // Closing the window ends the setup like Finish: it never comes back on its own.
        _win.Closed += (_, _) => _owner.SaveWelcomeDone();
        ShowPage(0);
#if DEBUG
        if (int.TryParse(Environment.GetEnvironmentVariable("AL_DEBUG_WELCOME_PAGE"), out var debugPage)) ShowPage(debugPage);
#endif
    }

    public async Task ShowAsync(Action<Func<Task>> setAfter)
    {
        _setAfter = setAfter;
        await Dialogs.ShowAsync(_win, _owner);
        if (_after != null) _setAfter(_after);
    }

    // ---- The rail: the cover art, the launcher's name and the three steps ------------------------------------------

    private Control Rail()
    {
        var grid = new Grid { ClipToBounds = true };
        if (CoverBitmap() is { } art) grid.Children.Add(new Image { Source = art, Stretch = Stretch.UniformToFill, Opacity = 0.4 });
        grid.Children.Add(new Border { Background = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative), EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
            GradientStops = { new GradientStop(Color.Parse("#F40f0a16"), 0), new GradientStop(Color.Parse("#EC0f0a16"), 0.6), new GradientStop(Color.Parse("#A00f0a16"), 1) },
        } });
        var stack = new StackPanel { Margin = new Thickness(26, 34, 22, 26) };
        stack.Children.Add(new TextBlock { Text = "Americas Launcher", FontSize = 21, FontWeight = FontWeight.SemiBold, Foreground = Brushes.White });
        stack.Children.Add(new Border { Width = 120, Height = 3, CornerRadius = new CornerRadius(1.5), HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 10, 0, 30),
            Background = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative), EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
                GradientStops = { new GradientStop(Color.Parse("#ff3d8b"), 0), new GradientStop(Color.Parse("#2ef2c4"), 1) },
            } });
        string[] names = ["Let's begin", "Setup your Runner", "How to use"];
        for (var i = 0; i < PageCount; i++)
        {
            var page = i;
            var number = new TextBlock { Text = (i + 1).ToString(), FontSize = 13, FontWeight = FontWeight.SemiBold, Foreground = Brushes.White, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
            var dot = new Border { Width = 30, Height = 30, CornerRadius = new CornerRadius(15), BorderThickness = new Thickness(1.5), Child = number };
            var text = new TextBlock { Text = names[i], FontSize = 15, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(14, 0, 0, 0) };
            var button = new Button
            {
                Background = Brushes.Transparent, BorderThickness = new Thickness(0), Padding = new Thickness(0, 8), Margin = new Thickness(0, 0, 0, 6),
                HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Left, Cursor = new Cursor(StandardCursorType.Hand),
                Content = new StackPanel { Orientation = Orientation.Horizontal, Children = { dot, text } },
            };
            button.Click += (_, _) => ShowPage(page);
            _steps[i] = (dot, number, text);
            stack.Children.Add(button);
        }
        grid.Children.Add(stack);
        return grid;
    }

    private static Bitmap? CoverBitmap()
    {
        try
        {
            using var stream = AssetLoader.Open(new Uri("avares://AmericasLauncher/assets/covers/cover.png"));
            return new Bitmap(stream);
        }
        catch (Exception e) when (e is IOException or FileNotFoundException or InvalidOperationException or ArgumentException)
        {
            return null;
        }
    }

    // ---- Page 1: language and game -----------------------------------------------------------------------------------

    private Control BeginPage()
    {
        var page = new StackPanel();
        page.Children.Add(Heading("Let's begin"));
        page.Children.Add(Lead("Welcome to Americas Launcher. This launcher sets up, updates, builds and starts compatibility layers for Xbox Series X|S (GDK) games on Linux. It is meant only for games you legally own, unpacked on your own PC. Americas Launcher does not include, download or share games, keys or console SDK files."));

        var language = new ComboBox { Theme = Dialogs.Theme("ModernComboBox"), MinWidth = 220, HorizontalAlignment = HorizontalAlignment.Right };
        foreach (var (tag, name) in MainWindow.LauncherLanguages) language.Items.Add(new ComboBoxItem { Tag = tag, Content = name });
        language.SelectedItem = language.Items.OfType<ComboBoxItem>().FirstOrDefault(i => i.Tag as string == Localizer.Language) ?? language.Items[0];
        language.SelectionChanged += (_, _) =>
        {
            if (language.SelectedItem is ComboBoxItem { Tag: string tag } && tag != Localizer.Language)
            {
                _owner.SetLauncherLanguage(tag);
                UpdateState();
            }
        };
        page.Children.Add(Card(Row("Select your language", null, language)));

        var folderButton = Dialogs.NewButton("Select Game Folder", false);
        folderButton.Click += async (_, _) => { await _owner.WelcomePickFolderAsync(_win); UpdateState(); };
        var exeButton = Dialogs.NewButton("Select Game Exe", false);
        exeButton.Click += async (_, _) => { await _owner.WelcomePickExeAsync(_win); UpdateState(); };
        var find = Dialogs.NewButton("Find game", true);
        var found = new TextBlock { FontSize = 12.5, Foreground = Dialogs.Hex("#b3a3b8"), Margin = new Thickness(0, 10, 0, 0), TextWrapping = TextWrapping.Wrap };
        find.Click += async (_, _) =>
        {
            find.IsEnabled = false;
            found.Text = Localizer.T("Searching your drives for Xbox Series games...");
            try { found.Text = Localizer.T(await _owner.WelcomeFindGameAsync()); }
            finally { find.IsEnabled = true; UpdateState(); }
        };
        var paths = new StackPanel
        {
            Children =
            {
                Row("Game Folder", PathLine(_folderMark, _folderPath), folderButton),
                new Border { Height = 1, Background = Dialogs.Hex("#2a1d38"), Margin = new Thickness(0, 14) },
                Row("Game Executable", PathLine(_exeMark, _exePath), exeButton),
                new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 16, 0, 0), Children = { find } },
                found,
                _pathNote,
            },
        };
        page.Children.Add(Card(paths));
        return page;
    }

    // ---- Page 2: a runner ------------------------------------------------------------------------------------------

    private Control RunnerPage()
    {
        var page = new StackPanel();
        page.Children.Add(Heading("Setup your Runner"));
        page.Children.Add(Lead("Click one of the runners below: Larp Based opens on it and installs it. Other runners opens the Launch page, where the runners built from source are."));
        page.Children.Add(new TextBlock { Text = "Recommended Runners for now", FontSize = 15, FontWeight = FontWeight.SemiBold, Foreground = Dialogs.Hex("#fff5f8"), Margin = new Thickness(0, 22, 0, 12) });
        var columns = new Grid { ColumnDefinitions = new ColumnDefinitions("*,16,*") };
        columns.Children.Add(Column("NVIDIA", [(CnfRunner.Vodka, "VODKA"), (CnfRunner.Community, "Larpcity"), (CnfRunner.Original, "Original CNF"), (CnfRunner.Gimzzy, "Gimzzy"), (CnfRunner.MiniXs, "MiniXS")]));
        var amd = Column("AMD", [(CnfRunner.VodkaRdna, "Vodka-RDNA"), (CnfRunner.Bogdy, "VIctory - Bogdy"), (CnfRunner.Community, "Larpcity"), (CnfRunner.MiniXs, "MiniXS")]);
        var other = new Button
        {
            Content = Localizer.T("Other runners"), Theme = Dialogs.Theme("SecondaryButton"), HorizontalAlignment = HorizontalAlignment.Stretch,
            HorizontalContentAlignment = HorizontalAlignment.Left, Padding = new Thickness(16, 12), Margin = new Thickness(0, 0, 0, 8),
        };
        other.Click += (_, _) => Continue(() => { _owner.WelcomeOpenLaunch(); return Task.CompletedTask; });
        ((StackPanel)amd).Children.Add(other);
        Grid.SetColumn(amd, 2);
        columns.Children.Add(amd);
        page.Children.Add(columns);
        return page;
    }

    private Control Column(string vendor, (CnfRunner Runner, string Name)[] runners)
    {
        var stack = new StackPanel();
        stack.Children.Add(new TextBlock { Text = vendor, FontWeight = FontWeight.SemiBold, Foreground = Dialogs.Hex("#b3a3b8"), Margin = new Thickness(0, 0, 0, 8) });
        foreach (var (runner, name) in runners)
        {
            var tile = new Button
            {
                Theme = Dialogs.Theme("SecondaryButton"), HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Stretch,
                Padding = new Thickness(16, 12), Margin = new Thickness(0, 0, 0, 8),
                Content = new DockPanel
                {
                    Children =
                    {
                        new TextBlock { Text = Localizer.T("Larp Based"), FontSize = 12, Foreground = Dialogs.Hex("#7d6c85"), VerticalAlignment = VerticalAlignment.Center, [DockPanel.DockProperty] = Dock.Right },
                        new TextBlock { Text = name, VerticalAlignment = VerticalAlignment.Center },
                    },
                },
            };
            tile.Click += async (_, _) =>
            {
                if (!await GameReadyAsync()) return;
                Continue(() => _owner.WelcomeSetUpRunnerAsync(runner));
            };
            stack.Children.Add(tile);
        }
        return stack;
    }

    /// <summary>A runner needs the game: it is asked for here, so the player is not sent to Settings behind this window.</summary>
    private async Task<bool> GameReadyAsync()
    {
        if (_owner.WelcomeGameChosen && _owner.WelcomeGameProblem() == null) return true;
        await LocBox.Show(_win, Localizer.T(_owner.WelcomeGameProblem() ?? "Choose the game folder.") + "\n\n" + Localizer.T("You can choose them on the first page of this setup."),
            "Setup your Runner", MessageBoxButton.OK, MessageBoxImage.Information);
        ShowPage(0);
        return false;
    }

    /// <summary>Ends the setup, then runs <paramref name="next"/> in the launcher, where its page and log can be used.</summary>
    private void Continue(Func<Task> next)
    {
        _after = next;
        _win.Close();
    }

    // ---- Page 3: how to use ------------------------------------------------------------------------------------------

    private static Control HowToPage()
    {
        var page = new StackPanel();
        page.Children.Add(Heading("How to use"));
        var grid = new UniformGrid { Columns = 2, Margin = new Thickness(-6, 20, -6, 0) };
        (string Title, string Text)[] cards =
        [
            ("Home", "Press Play to start the game with your runner. If you skipped the runner, press Start setup here first."),
            ("Larp Based", "Install, update and start VODKA, Vodka-RDNA, Larpcity, Gimzzy, VIctory - Bogdy, MiniXS and the original CNF."),
            ("Launchers", "Open the other launchers, and install, update and build the other runners."),
            ("Mods", "Add mods to your runners and open their mod folders."),
            ("Save", "Back up your saves and move them between runners."),
            ("Settings", "Change the game folder, the exe, Proton, the language and more."),
        ];
        foreach (var (title, text) in cards)
            grid.Children.Add(new Border
            {
                Margin = new Thickness(6), Padding = new Thickness(20), CornerRadius = new CornerRadius(12), MinHeight = 120,
                Background = Dialogs.Hex("#171020"), BorderBrush = Dialogs.Hex("#2a1d38"), BorderThickness = new Thickness(1),
                Child = new StackPanel
                {
                    Children =
                    {
                        new Border { Width = 36, Height = 4, CornerRadius = new CornerRadius(2), HorizontalAlignment = HorizontalAlignment.Left, Background = BrandBar() },
                        new TextBlock { Text = title, FontSize = 17, FontWeight = FontWeight.SemiBold, Foreground = Dialogs.Hex("#fff5f8"), Margin = new Thickness(0, 12, 0, 0) },
                        new TextBlock { Text = text, FontSize = 13, TextWrapping = TextWrapping.Wrap, Foreground = Dialogs.Hex("#b3a3b8"), Margin = new Thickness(0, 6, 0, 0) },
                    },
                },
            });
        page.Children.Add(grid);
        return page;
    }

    private static IBrush BrandBar() => new LinearGradientBrush
    {
        StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative), EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
        GradientStops = { new GradientStop(Color.Parse("#ff3d8b"), 0), new GradientStop(Color.Parse("#2ef2c4"), 1) },
    };

    // ---- State ---------------------------------------------------------------------------------------------------

    private void ShowPage(int page)
    {
        if (page < 0 || page >= PageCount) return;
        _page = page;
        for (var i = 0; i < PageCount; i++) _pages[i].IsVisible = i == page;
        _scroller.Offset = default;
        UpdateState();
    }

    private void UpdateState()
    {
        for (var i = 0; i < PageCount; i++)
        {
            var (dot, number, text) = _steps[i];
            var current = i == _page;
            dot.Background = current ? Dialogs.Hex("#ff3d8b") : Brushes.Transparent;
            dot.BorderBrush = current ? Brushes.White : Dialogs.Hex("#52525E");
            number.Text = i < _page ? "✓" : (i + 1).ToString();
            text.Foreground = current ? Brushes.White : Dialogs.Hex("#C7C7CF");
            text.FontWeight = current ? FontWeight.SemiBold : FontWeight.Normal;
        }

        var config = _owner.Config;
        var folderOk = !string.IsNullOrWhiteSpace(config.GameFolder) && Directory.Exists(config.GameFolder);
        var problem = _owner.WelcomeGameProblem();
        ShowPath(_folderMark, _folderPath, config.GameFolder, folderOk);
        ShowPath(_exeMark, _exePath, config.GameExe, problem == null);
        var wrongPair = _owner.WelcomeGameChosen && problem != null;
        _pathNote.Text = Localizer.T(wrongPair ? problem! : "The game exe must be directly inside the game folder. If it is not, first move the game exe into the game folder.");
        _pathNote.Foreground = Dialogs.Hex(wrongPair ? "#ffc93c" : "#7d6c85");

        _recommend.Text = _page == 0 && !_owner.WelcomeGameChosen ? Localizer.T("We recommend selecting the game folder and exe.") : "";
        _back.IsVisible = _page > 0;
        var done = _page == 0 ? _owner.WelcomeGameChosen : _page != 1;
        _next.Content = Localizer.T(_page == PageCount - 1 ? "Finish" : done ? "Next" : "Skip");
    }

    private static void ShowPath(TextBlock mark, TextBlock text, string path, bool ok)
    {
        mark.Text = ok ? "✓" : "•";
        mark.Foreground = Dialogs.Hex(ok ? "#2ef2c4" : "#7d6c85");
        text.Text = string.IsNullOrWhiteSpace(path) ? "—" : path;
        ToolTip.SetTip(text, string.IsNullOrWhiteSpace(path) ? null : path);
    }

    // ---- Small parts -------------------------------------------------------------------------------------------------

    private static TextBlock Heading(string text) => new() { Text = text, FontSize = 28, FontWeight = FontWeight.SemiBold, Foreground = Dialogs.Hex("#fff5f8") };

    private static TextBlock Lead(string text) => new()
    {
        Text = text, FontSize = 14, TextWrapping = TextWrapping.Wrap, Foreground = Dialogs.Hex("#b3a3b8"), Margin = new Thickness(0, 10, 0, 18), MaxWidth = 680,
        HorizontalAlignment = HorizontalAlignment.Left,
    };

    private static Border Card(Control child) => new()
    {
        Padding = new Thickness(20), Margin = new Thickness(0, 0, 0, 14), CornerRadius = new CornerRadius(12),
        Background = Dialogs.Hex("#171020"), BorderBrush = Dialogs.Hex("#2a1d38"), BorderThickness = new Thickness(1), Child = child,
    };

    private static Grid Row(string title, Control? under, Control right)
    {
        var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
        var left = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 16, 0) };
        left.Children.Add(new TextBlock { Text = title, FontSize = 15, FontWeight = FontWeight.SemiBold, Foreground = Dialogs.Hex("#fff5f8") });
        if (under != null) left.Children.Add(under);
        grid.Children.Add(left);
        right.VerticalAlignment = VerticalAlignment.Center;
        Grid.SetColumn(right, 1);
        grid.Children.Add(right);
        return grid;
    }

    private static TextBlock PathText() => new() { FontSize = 12.5, Foreground = Dialogs.Hex("#b3a3b8"), TextTrimming = TextTrimming.CharacterEllipsis, VerticalAlignment = VerticalAlignment.Center };

    private static TextBlock Mark() => new() { FontSize = 13, Width = 18, VerticalAlignment = VerticalAlignment.Center };

    private static Control PathLine(TextBlock mark, TextBlock path) =>
        new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 6, 0, 0), Children = { mark, path } };
}
