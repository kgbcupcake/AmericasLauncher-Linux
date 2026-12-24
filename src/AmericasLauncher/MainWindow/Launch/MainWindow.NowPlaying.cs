// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using System.Diagnostics;
using System.IO;
using AmericasLauncher.Controls;
using AmericasLauncher.Platform;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// A running game, after upstream v3.4.0: one game at a time, so every Play button is locked while one runs (on Larp
/// Based the other runners can still be looked at); a Now Playing bar at the bottom with the game screen and Stop; and
/// the game screen with the runner's art, the session's stats, shortcuts, details and the live log. A game the launcher
/// did not start (one left running when the launcher was closed and opened again, or one started by hand) is found
/// by its runner's exe among the running processes and followed the same way, its play time included.
/// </summary>
public partial class MainWindow
{
    /// <summary>The running game. Kind tells where it came from: "cnf", "darner", "launch" or "found".</summary>
    private sealed record PlayingGame(string Kind, string Name, string? Version, string? Exe, string? Folder, string? Saves,
        Action Stop, Action? OpenPage, (double X, double Y, double Side)? Portrait);

    /// <summary>A runner's game exe, as a running process shows it.</summary>
    private sealed record KnownGame(string Name, string Exe, string? Folder, string? Saves, (double X, double Y, double Side)? Portrait = null);

    /// <summary>A game found running that the launcher did not start.</summary>
    private sealed record OutsideGame(KnownGame Game, int Pid, DateTime StartedUtc);

    private DispatcherTimer? _nowTimer;
    private string? _nowKey;          // Kind + name of the game shown, to see when it changes
    private DateTime _nowStartedUtc;
    private OutsideGame? _found;
    private DateTime _ownGameEndedUtc = DateTime.MinValue;
    private int _nowTicks;
    private bool _detecting;

    private void StartNowPlaying()
    {
        if (_nowTimer != null) return;
        HookQuietMode();   // MainWindow.Quiet.cs
        _nowTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _nowTimer.Tick += async (_, _) => await NowPlayingTickAsync();
        _nowTimer.Start();
    }

    private PlayingGame? CurrentGame()
    {
        if (_cnfRunning && _cnfRunningRunner is { } runner)
        {
            var folder = CnfFolderFor(runner);
            return new PlayingGame("cnf", CnfDisplayName(runner), CnfTagFor(runner), CnfExeFor(runner), folder, CnfSavesIn(folder),
                () => _cnfCts?.Cancel(), () => { CnfNavButton.IsChecked = true; CnfSelectRunner(runner); },
                Portraits.TryGetValue(runner, out var at) ? at : null);
        }
        if (_nvidiaRunning && !_nvQueueRunning)
            return new PlayingGame("darner", "Darner", string.IsNullOrEmpty(_config.NvidiaTag) ? null : _config.NvidiaTag, NvidiaExe,
                _config.NvidiaFolder, AutoSaveSavesFolder(AutoSaveDarner), () => _nvidiaCts?.Cancel(), () => NvidiaNavButton.IsChecked = true, DarnerPortrait);
        if (_launchCts != null)
        {
            var profile = _launchProfile ?? Selected;
            string? exe = null;
            try { if (profile != null) exe = RunnerService.ExePath(profile); } catch { /* a runner without an exe yet */ }
            return new PlayingGame("launch", profile?.Name ?? "Runner", null, exe, exe == null ? null : Path.GetDirectoryName(exe),
                AutoSaveSavesFolder(AutoSaveVictory), StopGame, () => LaunchNavButton.IsChecked = true, null);
        }
        if (_found is { } found)
            return new PlayingGame("found", found.Game.Name, null, found.Game.Exe, found.Game.Folder, found.Game.Saves,
                () => StopFoundGame(found), null, found.Game.Portrait);
        return null;
    }

    /// <summary>True while any game runs: then no Play button starts another.</summary>
    private bool AnyGameRunning => CurrentGame() != null;

    /// <summary>
    /// Locks every Play button while a game runs (each page's own refresh enables its buttons; this runs after it).
    /// The Launch page's button stays usable while it is that page's own Stop Game.
    /// </summary>
    private void ApplyPlayLock()
    {
        if (!AnyGameRunning) return;
        const string why = "A game is running. Stop it first (Now Playing bar at the bottom).";
        void Lock(Button? button)
        {
            if (button == null) return;
            button.IsEnabled = false;
            ToolTip.SetTip(button, Localizer.T(why));
        }
        Lock(CnfPlaySButton);
        Lock(CnfPlayXButton);
        Lock(CnfPlayProButton);
        Lock(CnfPlayLowSpecButton);
        Lock(CnfPlayHighEndButton);
        Lock(NvidiaFramegenButton);
        Lock(OneClickPlayButton);
        Lock(FoxHoundOpenButton);
        if (_launchCts == null) Lock(LaunchButton);
    }

    private async Task NowPlayingTickAsync()
    {
        _nowTicks++;
        if (_nowTicks % 3 == 0) await DetectFoundGameAsync();
        var game = CurrentGame();
        // Installed mods' companion programs (a Discord bridge) run while their runner's game does, however it started.
        // Darner's preload is not a game a mod's companion follows.
        CompanionPrograms.Sync(game?.Kind == "darner" ? null : game?.Exe, Log);
        var key = game == null ? null : game.Kind + ":" + game.Name;
        if (key != _nowKey)
        {
            var wasOwn = _nowKey != null && !_nowKey.StartsWith("found:", StringComparison.Ordinal);
            if (wasOwn) _ownGameEndedUtc = DateTime.UtcNow;
            _nowKey = key;
            UpdateKeepAwake();   // MainWindow.KeepAwake.cs: held while a game runs, let go when it ends, stops or crashes
            _nowStartedUtc = game?.Kind == "found" && _found != null ? _found.StartedUtc : DateTime.UtcNow;
            if (game == null)
            {
                // The game has ended: the pages put their own buttons back.
                GameScreen.IsVisible = false;
                UpdateCnfState();
                UpdateNvidiaState();
                UpdateFoxHoundState();
                UpdateOneClickState();
                UpdateRunnerLegendAndButtons(Selected);
            }
            else
            {
                GameScreenLogBox.Clear();
                // What the page has logged since the start is shown from the beginning.
                if (GameLogSource is { } source) GameScreenLogBox.AppendLines(source.LastLines(300));
                GameScreenLogNote.Text = Localizer.T(game.Kind == "found"
                    ? "Live log: this game was not started from the launcher, so its log is not here."
                    : "Live log");
                ShowGameScreenArt(game);
#if DEBUG
                if (Environment.GetEnvironmentVariable("AL_DEBUG_GAMESCREEN") == "1") NowPlayingScreen_Click(null, new RoutedEventArgs());
#endif
            }
            ApplyPlayLock();
        }
        UpdateQuiet();
        NowPlayingBar.IsVisible = game != null;
        if (game == null) return;
        var length = DateTime.UtcNow - _nowStartedUtc;
        NowPlayingName.Text = game.Name;
        NowPlayingClock.Text = Clock(length);
        if (GameScreen.IsVisible) FillGameScreen(game, length);
    }

    private static string Clock(TimeSpan t) => $"{(int)t.TotalHours:00}:{t.Minutes:00}:{t.Seconds:00}";

    /// <summary>The log box of the page whose game runs, so its lines also go to the game screen.</summary>
    private AnsiLogBox? GameLogSource => CurrentGame()?.Kind switch
    {
        "cnf" => CnfLogBox, "darner" => NvidiaLogBox, "launch" => LogBox, _ => null,
    };

    // ---- The bar and the game screen -------------------------------------------------------------------------------

    internal void NowPlayingStop_Click(object? sender, RoutedEventArgs e) => CurrentGame()?.Stop();

    internal void NowPlayingScreen_Click(object? sender, RoutedEventArgs e)
    {
        if (CurrentGame() is not { } game) return;
        GameScreen.IsVisible = true;
        FillGameScreen(game, DateTime.UtcNow - _nowStartedUtc);
    }

    internal void GameScreenBack_Click(object? sender, RoutedEventArgs e) => GameScreen.IsVisible = false;

    internal void GameScreenPage_Click(object? sender, RoutedEventArgs e)
    {
        GameScreen.IsVisible = false;
        CurrentGame()?.OpenPage?.Invoke();
    }

    internal void GameScreenSaves_Click(object? sender, RoutedEventArgs e)
    {
        if (CurrentGame()?.Saves is { } saves && Directory.Exists(saves)) OpenFolder(saves);
    }

    internal void GameScreenFolder_Click(object? sender, RoutedEventArgs e)
    {
        if (CurrentGame()?.Folder is { } folder && Directory.Exists(folder)) OpenFolder(folder);
    }

    internal void GameScreenGameFolder_Click(object? sender, RoutedEventArgs e)
    {
        if (Directory.Exists(_config.GameFolder)) OpenFolder(_config.GameFolder);
    }

    private void ShowGameScreenArt(PlayingGame game)
    {
        if (CoverArt.Value is not { } cover) return;
        GameScreenArt.Background = game.Portrait is { } at ? HeroPortrait(cover, at) : new ImageBrush(cover) { Stretch = Stretch.UniformToFill };
        if (_gameScreenArtPlaced) return;
        _gameScreenArtPlaced = true;
        HeroArt(GameScreenHero, GameScreenArt, GameScreenHeroText, cover, DarnerPortrait);
        // HeroArt sets the Darner picture: put the running game's back.
        GameScreenArt.Background = game.Portrait is { } again ? HeroPortrait(cover, again) : new ImageBrush(cover) { Stretch = Stretch.UniformToFill };
    }

    private bool _gameScreenArtPlaced;

    private void FillGameScreen(PlayingGame game, TimeSpan length)
    {
        GameScreenTitle.Text = game.Name;
        GameScreenSubtitle.Text = Localizer.T(game.Kind == "found" ? "Started outside the launcher." : "Started from the launcher.")
                                  + (game.Version is { Length: > 0 } v ? "  " + game.Version : "");
        GameScreenClock.Text = Clock(length);
        GameScreenStarted.Text = _nowStartedUtc.ToLocalTime().ToString("HH:mm");
        var mine = Sessions.Sessions.Where(s => s.Runner == game.Name).ToList();
        GameScreenTotal.Text = Localizer.T(SessionStore.PlayedText(TimeSpan.FromSeconds(mine.Sum(s => (long)s.Seconds)) + length));
        GameScreenSessions.Text = (mine.Count + 1).ToString();
        GameScreenPageButton.IsVisible = game.OpenPage != null;
        GameScreenSavesButton.IsEnabled = game.Saves != null && Directory.Exists(game.Saves);
        GameScreenFolderButton.IsEnabled = game.Folder != null && Directory.Exists(game.Folder);

        GameScreenDetails.Children.Clear();
        void Row(string label, string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return;
            var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("110,*") };
            grid.Children.Add(new TextBlock { Text = Localizer.T(label), FontSize = 12, Foreground = ThemeBrush("TextDimBrush") });
            var text = new TextBlock { Text = value, FontSize = 12, Foreground = ThemeBrush("TextBrush"), TextWrapping = TextWrapping.Wrap };
            Grid.SetColumn(text, 1);
            grid.Children.Add(text);
            GameScreenDetails.Children.Add(grid);
        }
        Row("Runner", game.Name);
        Row("Version", game.Version);
        Row("Program", game.Exe == null ? null : Win(game.Exe));
        Row("Game", string.IsNullOrWhiteSpace(_config.GameExe) ? null : Win(_config.GameExe));
        Row("Saves", game.Saves == null ? null : Win(game.Saves));
    }

    // ---- The runners' names, versions and exes ------------------------------------------------------------------------

    private static string CnfDisplayName(CnfRunner runner) => runner switch
    {
        CnfRunner.Community => "Larpcity (Community)", CnfRunner.Vodka => "VODKA", CnfRunner.VodkaRdna => "Vodka-RDNA",
        CnfRunner.Gimzzy => "Gimzzy", CnfRunner.Bogdy => "VIctory - Bogdy", CnfRunner.MiniXs => "MiniXS", CnfRunner.Lmb => "Larp More Better", _ => "Original CNF",
    };

    private string CnfTagFor(CnfRunner runner) => runner switch
    {
        CnfRunner.Community => _config.CnfCommunityTag, CnfRunner.Vodka => VodkaInstalledTag, CnfRunner.VodkaRdna => _config.CnfVodkaRdnaTag,
        CnfRunner.Gimzzy => _config.CnfGimzzyTag, CnfRunner.Bogdy => BogdyPackage.InstalledTag ?? "", CnfRunner.MiniXs => _config.CnfMiniXsTag, CnfRunner.Lmb => _config.CnfLmbTag, _ => _config.CnfTag,
    } ?? "";

    private string CnfExeFor(CnfRunner runner)
    {
        var folder = CnfFolderFor(runner);
        return runner switch
        {
            CnfRunner.MiniXs => Path.Combine(folder, CnfService.MiniXsExe),
            CnfRunner.Bogdy => BogdyPackage.ExePath,
            CnfRunner.Vodka or CnfRunner.VodkaRdna => Path.Combine(folder, CnfService.VodkaExe),
            _ => Path.Combine(folder, "bin", "larp.exe"),
        };
    }

    // ---- A game the launcher did not start -------------------------------------------------------------------------

    private List<KnownGame> KnownGames()
    {
        var known = new List<KnownGame>();
        foreach (var runner in Enum.GetValues<CnfRunner>())
        {
            var folder = CnfFolderFor(runner);
            known.Add(new KnownGame(CnfDisplayName(runner), CnfExeFor(runner), folder, CnfSavesIn(folder), Portraits.TryGetValue(runner, out var at) ? at : null));
        }
        if (NvidiaExe.Length > 0) known.Add(new KnownGame("Darner", NvidiaExe, _config.NvidiaFolder, AutoSaveSavesFolder(AutoSaveDarner), DarnerPortrait));
        foreach (var profile in _launchProfiles)
        {
            try
            {
                var exe = RunnerService.ExePath(profile);
                if (exe.Length > 0) known.Add(new KnownGame(profile.Name, exe, Path.GetDirectoryName(exe), null));
            }
            catch { /* a runner with no exe yet is not watched */ }
        }
        return known;
    }

    private async Task DetectFoundGameAsync()
    {
        if (_detecting || !OperatingSystem.IsLinux()) return;
        _detecting = true;
        try
        {
            if (_found is { } found && !ProcessAlive(found.Pid))
            {
                EndFoundGame(found);
                return;
            }
            // A game of the launcher's own is followed already; one that just ended takes a moment to go.
            if (_found != null || _cnfRunning || _launchCts != null || (_nvidiaRunning && !_nvQueueRunning)
                || DateTime.UtcNow - _ownGameEndedUtc < TimeSpan.FromSeconds(10)) return;
            var known = KnownGames();
            // Proton's start.exe wrappers left behind by games that ended: Discord reads their command lines and shows
            // the game as played for hours. No game of the launcher's runs now, so they are closed.
            var exes = known.Select(k => k.Exe).ToList();
            if (await Task.Run(() => WineLeftovers.FindOrphanedStarts(exes)) is { Count: > 0 } leftovers)
                CnfLog($"Closed {WineLeftovers.Close(leftovers)} start.exe left behind by Proton after a game (pid {string.Join(", ", leftovers)}).");
            if (await Task.Run(() => GameProcessScan.Find(exes)) is { } hit)
            {
                var game = known.First(k => string.Equals(k.Exe, hit.Exe, StringComparison.Ordinal));
                _found = new OutsideGame(game, hit.Pid, hit.StartedUtc);
                DiscordRpcService.SetBuild(game.Name);
            }
        }
        catch { /* the next tick looks again */ }
        finally { _detecting = false; }
    }

    private static bool ProcessAlive(int pid)
    {
        try
        {
            using var process = Process.GetProcessById(pid);
            return !process.HasExited;
        }
        catch { return false; }
    }

    /// <summary>A found game has ended: its time is kept as a session like any other.</summary>
    private void EndFoundGame(OutsideGame found)
    {
        _found = null;
        DiscordRpcService.ClearBuild();
        var seconds = (int)Math.Max(0, (DateTime.UtcNow - found.StartedUtc).TotalSeconds);
        if (seconds < 5) return;
        try
        {
            Sessions.Add(new GameSession { Runner = found.Game.Name, StartedUtc = found.StartedUtc, Seconds = seconds, Ended = "ok" });
            UpdateHomePlayTime();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* the time is not kept */ }
    }

    private void StopFoundGame(OutsideGame found)
    {
        try
        {
            using var process = Process.GetProcessById(found.Pid);
            process.Kill(entireProcessTree: true);
        }
        catch { /* it has just ended */ }
        Platforms.Current.AfterStop(_ => { });
    }
}
