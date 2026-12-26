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

public partial class MainWindow : Window
{
    private readonly ConfigService _configService = new();
    private readonly RunnerService _runners = new();
    private readonly LaunchService _launcher = new();
    private readonly LauncherUpdateService _launcherUpdates = new();
    private readonly PortStatusService _portStatus = new();
    private readonly AppConfig _config;
    private readonly List<RunnerProfile> _profiles;
    private readonly List<RunnerProfile> _launchProfiles;   // _profiles without the Nvidia page runner
    private bool _portLoadedOnce;
    private string? _latestReleaseUrl;
    private LauncherUpdateResult? _latestUpdate;   // the newer release, when one was found

    private Process? _runningProcess;
    private Task<bool>? _gitAvailability;
    private bool _reportedMissingGit;

    // Non-null from the moment Launch is clicked  until the game has exited or was stopped.
    private CancellationTokenSource? _launchCts;
    private RunnerProfile? _launchProfile;

    public MainWindow()
    {
        Current = this;   // before the pages are built: their events come here from the first moment
        InitializeComponent();

        // 1600x900 by default, but never larger than the usable area of a smaller screen.
        if ((Screens.ScreenFromWindow(this) ?? Screens.Primary) is { } screen)
        {
            Width = Math.Min(1600, screen.WorkingArea.Width / screen.Scaling);
            Height = Math.Min(900, screen.WorkingArea.Height / screen.Scaling);
        }
        // Windows: the launcher draws its own title bar, as the WPF version did. Linux: the desktop's own frame
        // (X11 cannot extend into it, and a frameless window could not be resized there); the title strip stays.
        if (OperatingSystem.IsWindows())
        {
            ExtendClientAreaToDecorationsHint = true;
            ExtendClientAreaChromeHints = Avalonia.Platform.ExtendClientAreaChromeHints.NoChrome;
            ExtendClientAreaTitleBarHeightHint = 52;
        }
        else
        {
            CaptionButtons.IsVisible = false;
        }
        BuildNvOtherSettings();

        // The version always comes from the assembly (csproj / release tag), never from hard-coded text.
        var version = LauncherUpdateService.CurrentVersionString;
        Title = "Americas Launcher";
        TitleBarText.Text = Title.ToUpperInvariant();
        InitStatusStrip();
        SidebarVersionText.Text = $"v{version}";
        LauncherUpdateStatusText.Text = $"Current version: v{version}";

        // A fresh install has no config file yet; an existing one already has, so it skips the welcome setup.
        var freshInstall = !File.Exists(Paths.ConfigFile) && !File.Exists(Paths.ConfigFile + ".bak");
        _config = _configService.Load();
        if (_config.WelcomeSetupDone == null)
        {
            _config.WelcomeSetupDone = !freshInstall;
            _configService.Save(_config);
        }
        // The game set in Settings becomes the first of Your games, once (MainWindow.Games.cs).
        if (GameList.AddConfiguredGame(_config)) _configService.Save(_config);
        ApplyMultiplayerRepos();
        Platforms.Configure(() => _config);   // Linux reads Proton, prefix and DXC from the settings
        LinuxPlatform.Notice = Log;           // e.g. a full NVIDIA shader cache removed before a start
        LocalizerScreen.Attach();
        _profiles = ConfigService.LoadProfiles();
        _config.CustomRunners ??= new();
        foreach (var custom in _config.CustomRunners.Where(p => p != null && p.Id.StartsWith("custom-", StringComparison.OrdinalIgnoreCase) &&
                     Guid.TryParseExact(p.Id[7..], "N", out _) && !string.IsNullOrWhiteSpace(p.GitUrl) &&
                     !_profiles.Any(b => b.Id.Equals(p.Id, StringComparison.OrdinalIgnoreCase))))
            _profiles.Add(custom);
        foreach (var id in CustomIds)
        {
            var customProfile = _profiles.FirstOrDefault(p => string.Equals(p.Id, id, StringComparison.OrdinalIgnoreCase));
            var url = CustomUrl(id);
            if (customProfile != null && !string.IsNullOrWhiteSpace(url))
                customProfile.GitUrl = url;
            var (box, _) = CustomUi(id);
            if (box != null) box.Text = url;
        }
        _launchStore = LaunchOptionsStore.Load();   // never throws; an unreadable file is set aside
        if (_launchStore.LoadProblem != null) Log("[!] " + _launchStore.LoadProblem);

        // Darner has its own page (Launch > Darner), not a card.
        ApplyCustomRunnerNames();
        RunnerService.CustomRunnersRoot = _config.CustomRunnersDir;
        RunnerService.CustomCacheRoot = _config.CustomCacheDir;
        _launchProfiles = new List<RunnerProfile>();
        RefreshRunnerLists();   // the Launch list and the Runners page, without removed runners

        RunnerBox.SelectedItem = _launchProfiles.FirstOrDefault(p => p.Id == _config.SelectedRunnerId) ?? _launchProfiles.FirstOrDefault();
        GameFolderBox.Text = Win(_config.GameFolder);
        GameExeBox.Text = Win(_config.GameExe);
        AutoUpdateToggle.IsChecked = _config.AutoUpdate;
        ShowLauncherChannel();

        // Launcher language (English / Russian / Spanish / French / Turkish / Polish / Portuguese / Simplified Chinese).
        _languageInit = true;
        foreach (var (tag, name) in LauncherLanguages.Where(l => !LanguageBox.Items.OfType<ComboBoxItem>().Any(i => i.Tag as string == l.Tag)))
            LanguageBox.Items.Add(new ComboBoxItem { Tag = tag, Content = name });
        LanguageBox.SelectedItem = LanguageBox.Items.OfType<ComboBoxItem>().FirstOrDefault(i => i.Tag as string == _config.Language) ?? LanguageBox.Items[0];
        _languageInit = false;
        Localizer.SetLanguage(_config.Language);
        UseRecommendedToggle.IsChecked = _config.UseRecommended;
        UseRecommendedToggle.Content = _config.UseRecommended ? "Recommended settings: ON" : "Recommended settings: OFF";
        AutoUpdateToggle.Content = _config.AutoUpdate ? "Auto Update: ON" : "Auto Update: OFF";
        ReviewBeforeBuildToggle.IsChecked = _config.ReviewBeforeBuild;
        ApplyReviewBeforeBuild();
        InitLauncherSwitches();
        UpdateMissingPathsBanner();
        UpdateConsoleState();
        UpdateGpuState();
        UpdateCustomDirBoxes();
        InitLinuxSettings();
        HookPathBoxes();
        // AMERICAS_PAGE=launch|settings|... opens that page at startup (handy for screenshots and testing).
        Opened += (_, _) =>
        {
            ApplyNavSections();
            var page = Environment.GetEnvironmentVariable("AMERICAS_PAGE")?.ToLowerInvariant();
            var nav = page switch
            {
                "games" => GamesNavButton, "launch" => LaunchNavButton, "mp" => MpNavButton, "launchers" => LaunchersNavButton, "settings" => SettingsNavButton, "port" => PortStatusNavButton,
                "runners" => RunnersNavButton, "darner" => NvidiaNavButton, "checks" => LaunchNavButton, "report" => NvidiaNavButton, "compare" => NvidiaNavButton,
                "home" => HomeNavButton, "foxhound" => FoxHoundNavButton, "cnf" => CnfNavButton, "save" => SaveNavButton, "profiles" => SaveProfilesNavButton, "mods" => ModsNavButton, "installed" => InstalledModsNavButton, "folders" => FoldersNavButton, "gtahub" => GtaHubNavButton,
                "suspect" => CnfNavButton, _ => null
            };
            if (nav != null) nav.IsChecked = true;
            if (page == "suspect") Dispatcher.UIThread.Post(() => CnfCardSuspect_Click(null, new RoutedEventArgs()), DispatcherPriority.Background);
            if (page == "checks") Dispatcher.UIThread.Post(() => Checks_Click(LaunchChecksButton, new RoutedEventArgs()), DispatcherPriority.Background);
            if (page == "report") Dispatcher.UIThread.Post(() => Report_Click(NvReportButton, new RoutedEventArgs()), DispatcherPriority.Background);
            // --launch: once the window is up and its first checks are under way.
            Dispatcher.UIThread.Post(async () => await StartAutoLaunchAsync(), DispatcherPriority.Background);
        };
        EnsureLogTimer();


        Loaded += (_, _) => { SetRepositoryLinks(); UpdateOneClickState(); UpdateHomePlayTime(); _ = RefreshHomeChecksAsync(); RefreshProfiles(); RefreshProfileMenu(); NvPreloadNewCheck.IsChecked = _config.PreloadNewBuilds; LocalizerScreen.ApplyAll(); };   // the launcher opens on Home
        Loaded += async (_, _) => await AutoCheckUpdateAsync();

        Loaded += async (_, _) => await CheckAllRunnersHealthAsync();
        Loaded += (_, _) => StartWatching();
        Loaded += (_, _) => StartSaveBackupTimers();
        Loaded += (_, _) => StartNowPlaying();   // MainWindow.NowPlaying.cs
        Loaded += (_, _) => StartWelcomeIfPending();   // MainWindow.Welcome.cs
        UpdateRunnerLegendAndButtons(Selected);

        // Attached after the initial selection so it does not fire during setup.
        RunnerBox.SelectionChanged += async (_, _) =>
        {
            if (Selected is { } profile)
            {
                _config.SelectedRunnerId = profile.Id;
                _configService.Save(_config);
            }
            UpdateConsoleState();
            UpdateGpuState();
            UpdateRunnerLegendAndButtons(Selected);
            UpdateLeilaButtons();
            await RefreshVersionAsync();
        };
        Loaded += async (_, _) => await RefreshVersionAsync();
        Closing += (_, _) => FlushLaunchOptionsSave();   // a launch-options edit made just before closing is saved
        Closing += ClosingDuringPreload;
        Loaded += (_, _) => NvPutBackAfterInterruptedPreload();
#if DEBUG
        // Development only: AL_DEBUG_PAGE=larp (or launch, save, mods, settings) opens that page at start, for screenshots.
        Loaded += (_, _) =>
        {
            var page = Environment.GetEnvironmentVariable("AL_DEBUG_PAGE") switch
            {
                "larp" => CnfNavButton, "launch" => LaunchNavButton, "mp" => MpNavButton, "launchers" => LaunchersNavButton, "save" => SaveNavButton, "mods" => ModsNavButton, "installed" => InstalledModsNavButton, "folders" => FoldersNavButton,
                "settings" => SettingsNavButton, "darner" => NvidiaNavButton, "foxhound" => FoxHoundNavButton, _ => null,
            };
            if (page != null) page.IsChecked = true;
        };
#endif
        PropertyChanged += (_, e) =>
        {
            if (e.Property != WindowStateProperty) return;
            var isMax = WindowState == WindowState.Maximized;
            MaxRestoreIcon.Data = Geometry.Parse(isMax ? "M0,2 H7 V9 H0 Z M2,2 V0 H9 V7 H7" : "M0,0 H9 V9 H0 Z");
        };
    }

    private void Minimize_Click(object? sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;

    private void Maximize_Click(object? sender, RoutedEventArgs e) =>
        WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;

    private void Close_Click(object? sender, RoutedEventArgs e) => Close();

    // The title strip moves the window when the launcher draws its own frame (Windows).
    private void TitleBar_PointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (OperatingSystem.IsWindows() && e.Source is not Button && e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            BeginMoveDrag(e);
    }

    private void TitleBar_DoubleTapped(object? sender, TappedEventArgs e)
    {
        if (OperatingSystem.IsWindows() && e.Source is not Button) Maximize_Click(sender, e);
    }

    private RunnerProfile? Selected => RunnerBox.SelectedItem as RunnerProfile;

    // Queue both logs so runner output can be received independently of UI rendering.
    private readonly ConcurrentQueue<string> _logQueue = new();
    private readonly ConcurrentQueue<string> _nvidiaLogQueue = new();
    private DispatcherTimer? _logTimer;

    private void Log(string msg)
    {
        _logQueue.Enqueue(msg);
        // A runner that was updated can drop an option the launcher still passes (ReVIctory dropped --no-rt): its own
        // message does not say where the option came from.
        if (msg.StartsWith("error: unexpected argument", StringComparison.Ordinal))
            _logQueue.Enqueue("[!!] The runner does not know this option. It comes from its recommended settings or its launch options: see Settings > Recommended Settings & Launch Options, and switch the recommended settings off or remove the option there.");
    }

    private void EnsureLogTimer()
    {
        if (_logTimer != null) return;
        _logTimer = new DispatcherTimer(DispatcherPriority.Background) { Interval = _quiet ? LogEveryQuiet : LogEveryNormal };
        _logTimer.Tick += (_, _) =>
        {
            FlushLog(_logQueue, LogBox);
            FlushLog(_nvidiaLogQueue, NvidiaLogBox);
            FlushLog(_cnfLogQueue, CnfLogBox);
            NvPreloadTick();
            NvQueueTick();
        };
        _logTimer.Start();
        Closed += (_, _) => { _logTimer!.Stop(); GtaHubView.Deactivate(); DiscordRpcService.Shutdown(); CompanionPrograms.StopAll(); };
    }

    private void FlushLog(ConcurrentQueue<string> queue, AnsiLogBox log)
    {
        if (queue.IsEmpty) return;
        var lines = new List<string>();
        var all = _config.ShowAllLogLines;
        // Lines that say nothing about the game (see LogNoise) are left out, and a line printed at every frame is
        // folded into a count (see LogRepeats), unless Settings > Linux asks for all.
        if (!_logRepeats.TryGetValue(log, out var repeats)) _logRepeats[log] = repeats = new LogRepeats();
        // Quiet (a game in front): drawn once a second, so a second's lines are taken at once.
        for (var taken = 0; taken < (_quiet ? 4000 : 80) && queue.TryDequeue(out var line); taken++)
        {
            if (all) lines.Add(line);
            else if (!LogNoise.IsNoise(line)) lines.AddRange(repeats.Feed(line));
        }
        if (lines.Count == 0) return;
        log.AppendLines(lines);
        if (GameScreenLogBox != null && ReferenceEquals(log, GameLogSource)) GameScreenLogBox.AppendLines(lines);
    }

    private readonly Dictionary<AnsiLogBox, LogRepeats> _logRepeats = new();

    private int _refreshCounter;

    private void SetStatus(string text, IBrush color)
    {
        StatusText.Text = text;
        StatusText.Foreground = color;
        UpdateStripRunner(text, color);
    }

    /// <summary>The launcher's settings, for its own windows (the welcome setup).</summary>
    internal AppConfig Config => _config;

    private void UpdateMissingPathsBanner()
    {
        if (MissingPathsBanner == null) return;
        var missing = string.IsNullOrWhiteSpace(_config.GameFolder) || string.IsNullOrWhiteSpace(_config.GameExe);
        MissingPathsBanner.IsVisible = missing;
        UpdateStripGame();
    }
}
