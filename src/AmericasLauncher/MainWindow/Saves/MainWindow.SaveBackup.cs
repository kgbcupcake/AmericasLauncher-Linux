// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;
using AmericasLauncher.Controls;
using AmericasLauncher.Models;
using AmericasLauncher.Services;
using System.IO;

namespace AmericasLauncher;

/// <summary>
/// Save Backup page. Looks in the saves folder of every runner (and in folders the user added), reads each save's
/// header (<see cref="SaveScanner"/>) and picks the best save: the most story progress, then the newest (or the other
/// way round). The automatic backup copies that save into one of 10 backup slots (<see cref="SaveBackupStore"/>):
/// when the launcher starts, every few minutes while it is open, and a few seconds after a game closes. A save that has
/// not changed is not backed up again. Back up, Restore, Lock and Delete do the same by hand. Ported from upstream's
/// WPF page; the backups are in the launcher's data folder, under save-backups.
/// </summary>
public partial class MainWindow
{
    /// <summary>A place saves are looked for. <see cref="AutoSaveLabel"/> ties it to the Auto Save page, null when it has none.</summary>
    private sealed record BackupSource(string Label, string? Saves, string Hint, bool Custom, string? AutoSaveLabel, string? CustomPath = null);

    private sealed record ScannedSource(BackupSource Source, SaveScanner.SaveSummary? Summary, string? Error)
    {
        public bool HasSaves => Summary?.HasSaves == true;
    }

    private static readonly int[] SaveBackupIntervals = { 5, 10, 15, 30, 60, 0 };
    private static readonly TimeSpan SaveBackupStartDelay = TimeSpan.FromSeconds(20);
    private static readonly TimeSpan SaveBackupAfterGameDelay = TimeSpan.FromSeconds(8);

    // Paths.Root, not a fixed folder: a portable launcher keeps its backups beside itself.
    private static string SaveBackupRoot => Path.Combine(Paths.Root, "save-backups");

    private SaveBackupStore? _saveBackupStore;
    private SaveBackupStore BackupStore => _saveBackupStore ??= new SaveBackupStore(SaveBackupRoot);

    /// <summary>One backup or restore at a time: the automatic backup waits for nothing, a button waits its turn.</summary>
    private readonly SemaphoreSlim _saveBackupGate = new(1, 1);
    private DispatcherTimer? _saveBackupTimer;
    private DispatcherTimer? _saveBackupSoon;
    private List<ScannedSource> _saveBackupScanned = new();
    private string _saveBackupStatus = "";
    private DateTime? _saveBackupLastCheck;
    private TextBlock? _saveBackupStatusText;
    private string _saveBackupSearch = "";
    private string _saveBackupRunnerFilterValue = "All runners";
    private TextBox? _saveBackupSearchInput;
    private ComboBox? _saveBackupRunnerFilter;
    private Grid? _saveBackupSourcesGrid;

    /// <summary>Saves folder -> its fingerprint when it was last backed up (or found unchanged), so an idle check reads nothing.</summary>
    private readonly Dictionary<string, SaveScanner.Fingerprint> _saveBackupSeen = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>True while a game started from this launcher runs: a save cannot be restored then.</summary>
    private bool SaveBackupGameRunning => _cnfRunning || _nvidiaRunning || _runningProcess is { HasExited: false };

    // ---- Sources ------------------------------------------------------------------------------------------------

    private List<BackupSource> SaveBackupSources()
    {
        var list = new List<BackupSource>
        {
            new("Darner", FindDefaultSavesFolder(), Path.Combine(VictoryHome(), "data"), false, AutoSaveDarner),
            new("VIctory Based Runners", FindSavesFolderIn(Path.Combine(VictoryBasedHome(), "data")), Path.Combine(VictoryBasedHome(), "data"), false, AutoSaveVictory),
            new("Original CNF", CnfDefaultSavesIn(CnfOriginalFolder), Path.Combine(CnfOriginalFolder, "data"), false, AutoSaveCnf),
            new("Larpcity (Community)", CnfDefaultSavesIn(CnfCommunityFolder), Path.Combine(CnfCommunityFolder, "data"), false, AutoSaveCommunity),
            new("VODKA", CnfDefaultSavesIn(CnfVodkaFolder), Path.Combine(CnfVodkaFolder, "data"), false, AutoSaveVodka),
            new("Vodka-RDNA", CnfDefaultSavesIn(CnfVodkaRdnaFolder), Path.Combine(CnfVodkaRdnaFolder, "data"), false, AutoSaveVodkaRdna),
            new("Gimzzy", CnfDefaultSavesIn(CnfGimzzyFolder), Path.Combine(CnfGimzzyFolder, "data"), false, AutoSaveGimzzy),
            new("VIctory - Bogdy", CnfDefaultSavesIn(BogdyPackage.Root), Path.Combine(BogdyPackage.Root, "data"), false, AutoSaveBogdy),
            new("MiniXS", CnfDefaultSavesIn(CnfMiniXsFolder), Path.Combine(CnfMiniXsFolder, "data"), false, AutoSaveMiniXs),
            new("Larp More Better", CnfDefaultSavesIn(CnfLmbFolder), Path.Combine(CnfLmbFolder, "data"), false, null),   // upstream v3.4.8
        };
        foreach (var profile in _config.SaveProfiles ?? new())
        {
            try
            {
                var data = SaveProfilePaths.DataRoot(profile);
                list.Add(new BackupSource(profile.RunnerId + " / " + profile.Name,
                    FindSavesFolderIn(data), data, false, null));
            }
            catch (Exception ex) when (ex is InvalidDataException or IOException) { /* invalid stored profile cannot point a backup at an arbitrary path */ }
        }
        foreach (var folder in _config.SaveBackupFolders)
            list.Add(new BackupSource(CustomFolderLabel(folder), ResolveSavesFolder(folder), folder, true, null, folder));

        // Two runners can share a folder (a moved or added folder): each saves folder is listed once.
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        return list.Where(s => s.Saves == null || seen.Add(Path.GetFullPath(s.Saves))).ToList();
    }

    private static string CustomFolderLabel(string folder)
    {
        var name = Path.GetFileName(folder.TrimEnd('\\', '/'));
        return string.IsNullOrEmpty(name) ? folder : name;
    }

    /// <summary>
    /// The saves folder inside a folder the user picked: the folder itself when it is called "saves", its "saves"
    /// subfolder, data/TITLE_ID/saves inside it, or a folder that holds the save containers directly. Null when none.
    /// </summary>
    private static string? ResolveSavesFolder(string folder)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder)) return null;
            if (string.Equals(Path.GetFileName(folder.TrimEnd('\\', '/')), "saves", StringComparison.OrdinalIgnoreCase)) return folder;
            var direct = Path.Combine(folder, "saves");
            if (Directory.Exists(direct)) return direct;
            if (FindSavesFolderIn(Path.Combine(folder, "data")) is { } inData) return inData;
            if (FindSavesFolderIn(folder) is { } inTitle) return inTitle;
            return HasSaveContainers(folder, 4) ? folder : null;
        }
        catch { return null; }
    }

    /// <summary>True when a SARC save container is within <paramref name="depth"/> levels. Never walks a whole drive.</summary>
    private static bool HasSaveContainers(string folder, int depth)
    {
        if (depth < 0) return false;
        try
        {
            foreach (var dir in Directory.EnumerateDirectories(folder))
            {
                if (Path.GetFileName(dir).StartsWith("SARC", StringComparison.OrdinalIgnoreCase)) return true;
                if (HasSaveContainers(dir, depth - 1)) return true;
            }
        }
        catch { /* an unreadable folder holds no saves for us */ }
        return false;
    }

    private static Task<List<ScannedSource>> ScanSourcesAsync(List<BackupSource> sources) => Task.Run(() =>
        sources.Select(s =>
        {
            if (s.Saves == null || !Directory.Exists(s.Saves)) return new ScannedSource(s, null, null);
            try { return new ScannedSource(s, SaveScanner.Scan(s.Saves), null); }
            catch (Exception ex) { return new ScannedSource(s, null, ex.Message); }
        }).ToList());

    /// <summary>The best save: most progress then newest ("progress"), or newest then most progress ("latest").</summary>
    private ScannedSource? PickBestSave(IEnumerable<ScannedSource> scanned)
    {
        var withSaves = scanned.Where(s => s.HasSaves).ToList();
        if (withSaves.Count == 0) return null;
        return _config.SaveBackupPick == "latest"
            ? withSaves.OrderByDescending(s => s.Summary!.SavedAtUtc).ThenByDescending(s => s.Summary!.Progress).First()
            : withSaves.OrderByDescending(s => s.Summary!.Progress).ThenByDescending(s => s.Summary!.SavedAtUtc).First();
    }

    // ---- Backing up ---------------------------------------------------------------------------------------------

    /// <summary>
    /// Backs up one saves folder. The folder is first copied to a snapshot (again if a file changed while it was being
    /// copied), so a save the game writes at that moment is never zipped half-written. Returns a line for the status.
    /// Call it with the gate held.
    /// </summary>
    private Task<string> BackupSourceCoreAsync(BackupSource source, bool manual, string note = "") => Task.Run(() =>
    {
        var saves = source.Saves;
        if (saves == null || !Directory.Exists(saves)) return source.Label + ": no saves folder found.";

        var now = SaveScanner.Quick(saves);
        if (!manual && _saveBackupSeen.TryGetValue(saves, out var seen) && seen == now)
            return source.Label + " has not changed since the last backup.";

        var snapshot = Path.Combine(Path.GetTempPath(), "AmericasLauncher-backup-" + Guid.NewGuid().ToString("N")[..8]);
        try
        {
            SaveScanner.Fingerprint before = default;
            var steady = false;
            for (var attempt = 0; attempt < 3 && !steady; attempt++)
            {
                if (attempt > 0) Thread.Sleep(1500);
                if (Directory.Exists(snapshot)) Directory.Delete(snapshot, true);
                before = SaveScanner.Quick(saves);
                CopyFolderShared(saves, snapshot);
                steady = SaveScanner.Quick(saves) == before;
            }
            if (!steady) return source.Label + " is being written by the game. The next check tries again.";

            var summary = SaveScanner.Scan(snapshot);
            if (!summary.HasSaves && summary.FileCount == 0) return source.Label + ": the saves folder is empty.";
            var hash = SaveScanner.ContentHash(snapshot);
            var result = BackupStore.Create(snapshot, source.Label, hash, summary, manual, note, saves);
            _saveBackupSeen[saves] = before;
            return result.Outcome switch
            {
                SaveBackupStore.Outcome.Created => "Backed up " + source.Label + DescribeSave(summary)
                    + (result.Removed.Count > 0 ? " The oldest backup made room." : ""),
                SaveBackupStore.Outcome.Unchanged => source.Label + " is already backed up (" + result.Entry!.CreatedUtc.ToLocalTime().ToString("g") + ").",
                _ => "All " + SaveBackupStore.SlotCount + " slots are locked. Unlock or delete a backup to make room.",
            };
        }
        finally
        {
            try { if (Directory.Exists(snapshot)) Directory.Delete(snapshot, true); } catch { /* the temp folder is cleaned later */ }
        }
    });

    private static string DescribeSave(SaveScanner.SaveSummary summary) => summary.HasSaves
        ? ": " + (string.IsNullOrEmpty(summary.Title) ? "save" : summary.Title) + ", " + SaveScanner.FormatProgress(summary.Progress) + "."
        : ".";

    /// <summary>Copies a folder; files the game holds open are still read (FileShare.ReadWrite).</summary>
    private static void CopyFolderShared(string from, string to)
    {
        Directory.CreateDirectory(to);
        foreach (var dir in Directory.EnumerateDirectories(from, "*", SearchOption.AllDirectories))
            Directory.CreateDirectory(Path.Combine(to, Path.GetRelativePath(from, dir)));
        foreach (var file in Directory.EnumerateFiles(from, "*", SearchOption.AllDirectories))
        {
            var target = Path.Combine(to, Path.GetRelativePath(from, file));
            using (var input = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
            using (var output = File.Create(target))
                input.CopyTo(output);
            File.SetLastWriteTimeUtc(target, File.GetLastWriteTimeUtc(file));
        }
    }

    /// <summary>The automatic backup: scans every source, picks the best save and backs it up. Skipped when busy.</summary>
    private async Task AutoSaveBackupAsync(string reason)
    {
        if (!_config.SaveBackupAuto) return;
        if (!await _saveBackupGate.WaitAsync(0)) return;   // a backup is running already
        try
        {
            _saveBackupScanned = await ScanSourcesAsync(SaveBackupSources());
            _saveBackupLastCheck = DateTime.Now;
            var best = PickBestSave(_saveBackupScanned);
            var line = best == null ? "No saves found yet." : await BackupSourceCoreAsync(best.Source, manual: false);
            SetSaveBackupStatus(DateTime.Now.ToString("t") + " (" + reason + "): " + line);
        }
        catch (Exception ex)
        {
            SetSaveBackupStatus(DateTime.Now.ToString("t") + ": automatic backup failed: " + ex.Message);
        }
        finally
        {
            _saveBackupGate.Release();
        }
        await RefreshSaveBackupPageIfShownAsync();
    }

    private void SetSaveBackupStatus(string text)
    {
        _saveBackupStatus = text;
        if (_saveBackupStatusText != null) _saveBackupStatusText.Text = text;
    }

    /// <summary>Runs a button's work with the gate held; says so when a backup is already running.</summary>
    private async Task RunSaveBackupActionAsync(string working, Func<Task<string>> action)
    {
        if (!await _saveBackupGate.WaitAsync(0))
        {
            SetSaveBackupStatus("A backup is running. Try again in a moment.");
            return;
        }
        try
        {
            SetSaveBackupStatus(working);
            SetSaveBackupStatus(await action());
        }
        catch (Exception ex)
        {
            SetSaveBackupStatus("Failed: " + ex.Message);
        }
        finally
        {
            _saveBackupGate.Release();
        }
        await RefreshSaveBackupPageAsync();
    }

    // ---- Timers -------------------------------------------------------------------------------------------------

    /// <summary>Called once when the window has loaded: the first check soon after start, then every few minutes.</summary>
    private void StartSaveBackupTimers()
    {
        ScheduleSaveBackupSoon(SaveBackupStartDelay, "launcher started");
        RestartSaveBackupTimer();
    }

    private void RestartSaveBackupTimer()
    {
        _saveBackupTimer?.Stop();
        var minutes = _config.SaveBackupIntervalMinutes;
        if (!_config.SaveBackupAuto || minutes <= 0) return;
        _saveBackupTimer ??= new DispatcherTimer();
        _saveBackupTimer.Tick -= SaveBackupTimer_Tick;
        _saveBackupTimer.Tick += SaveBackupTimer_Tick;
        _saveBackupTimer.Interval = TimeSpan.FromMinutes(minutes);
        _saveBackupTimer.Start();
    }

    private async void SaveBackupTimer_Tick(object? sender, EventArgs e) => await AutoSaveBackupAsync("every " + _config.SaveBackupIntervalMinutes + " min");

    /// <summary>One check after a short wait; a second call before it fires moves it back.</summary>
    private void ScheduleSaveBackupSoon(TimeSpan delay, string reason)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            Dispatcher.UIThread.Post(() => ScheduleSaveBackupSoon(delay, reason));
            return;
        }
        _saveBackupSoon?.Stop();
        var timer = new DispatcherTimer { Interval = delay };
        timer.Tick += async (_, _) =>
        {
            timer.Stop();
            await AutoSaveBackupAsync(reason);
        };
        _saveBackupSoon = timer;
        timer.Start();
    }

    /// <summary>A game has closed (from <see cref="RecordSession"/> and the CNF run): its last save is backed up a few seconds later.</summary>
    private void SaveBackupAfterGame() => ScheduleSaveBackupSoon(SaveBackupAfterGameDelay, "game closed");

    // ---- Page ---------------------------------------------------------------------------------------------------

    private async Task RefreshSaveBackupPageIfShownAsync()
    {
        if (SaveBackupView?.IsVisible == true) await RefreshSaveBackupPageAsync();
    }

    private async Task RefreshSaveBackupPageAsync()
    {
        if (SaveBackupPanel == null) return;
        if (_saveBackupGate.CurrentCount > 0)   // not while a backup runs: it scans itself and refreshes after
            _saveBackupScanned = await ScanSourcesAsync(SaveBackupSources());
        var backups = await Task.Run(() => BackupStore.List());
        var best = PickBestSave(_saveBackupScanned);

        SaveBackupPanel.Children.Clear();
        SaveBackupPanel.Children.Add(AutoBackupCard(best, backups));
        SaveBackupPanel.Children.Add(SaveBackupStats(backups));
        SaveBackupPanel.Children.Add(SourcesLibrarySection());
        SaveBackupPanel.Children.Add(BackupsCard(backups));
        LocalizerScreen.ApplyAll();
    }

    private static Border SbCard(Control content, double bottom = 12, bool featured = false) => new()
    {
        Background = Hex(featured ? "#142936" : "#E0212838"),
        BorderBrush = Hex(featured ? "#347A76" : "#2E3A52"), BorderThickness = new Thickness(1),
        CornerRadius = new CornerRadius(12), Margin = new Thickness(0, 0, 0, bottom), Child = content,
    };

    private static TextBlock SbTitle(string text) => new()
    {
        Text = text, FontSize = 16, FontWeight = FontWeight.SemiBold, Foreground = Hex("#F8FAFC"), VerticalAlignment = VerticalAlignment.Center,
    };

    private static Border SbPill(string text, string background = "#2A3550", string foreground = "#CBD5E1") => new()
    {
        Background = Hex(background), CornerRadius = new CornerRadius(6), Padding = new Thickness(7, 1, 7, 2),
        Margin = new Thickness(8, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center,
        Child = new TextBlock { Text = text, FontSize = 11, FontWeight = FontWeight.SemiBold, Foreground = Hex(foreground) },
    };

    private static Border SbDivider() => new() { Height = 1, Background = Hex("#2E3A52") };

    private static Button SbRowButton(string text, bool enabled, Func<Task> onClick, string? tip = null, bool danger = false)
    {
        var b = new Button { Content = text, Theme = Dialogs.Theme(danger ? "PatriotRedButton" : "SecondaryButton"), IsEnabled = enabled, Padding = new Thickness(12, 5), Margin = new Thickness(6, 0, 0, 0) };
        if (tip != null) ToolTip.SetTip(b, tip);
        b.Click += async (_, _) => await onClick();
        return b;
    }

    private static Control SbLabeled(string label, Control control)
    {
        var s = new StackPanel { Margin = new Thickness(0, 0, 24, 8) };
        s.Children.Add(new TextBlock { Text = label, FontSize = 12, Foreground = Hex("#94A3B8") });
        s.Children.Add(control);
        return s;
    }

    private Control AutoBackupCard(ScannedSource? best, List<SaveBackupStore.Entry> backups)
    {
        var content = new Grid
        {
            Margin = new Thickness(18, 16, 18, 12),
            ColumnDefinitions = new ColumnDefinitions("2.2*,Auto,Auto,Auto,Auto,Auto"),
            RowDefinitions = new RowDefinitions("Auto,Auto"),
        };
        var info = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*"), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 14, 0) };
        var text = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        Grid.SetColumn(text, 1);
        info.Children.Add(text);
        if (best == null)
        {
            text.Children.Add(SbTitle("Automatic backup"));
            text.Children.Add(new TextBlock
            {
                Text = "No saves found yet. Start a runner and save the game once, or add a folder below.",
                FontSize = 12, Foreground = Hex("#CBD5E1"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 4, 0, 0),
            });
        }
        else
        {
            var s = best.Summary!;
            var logo = SaveBackupLogo(best.Source, 60);
            logo.Margin = new Thickness(0, 0, 14, 0);
            logo.VerticalAlignment = VerticalAlignment.Center;
            info.Children.Add(logo);
            text.Children.Add(new TextBlock { Text = "Best save · " + best.Source.Label, FontSize = 12, Foreground = Hex("#A4B9C0") });
            text.Children.Add(new TextBlock
            {
                Text = string.IsNullOrEmpty(s.Title) ? "Untitled save" : s.Title,
                FontSize = 20, FontWeight = FontWeight.Bold, Foreground = Hex("#F8FAFC"), TextTrimming = TextTrimming.CharacterEllipsis,
            });
            var line = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 2, 0, 0) };
            line.Children.Add(new TextBlock { Text = SaveScanner.FormatProgress(s.Progress), FontSize = 20, FontWeight = FontWeight.Bold, Foreground = Hex("#7BE0D4"), VerticalAlignment = VerticalAlignment.Center });
            var last = backups.Where(b => b.Source == best.Source.Label).Select(b => (DateTime?)b.CreatedUtc).DefaultIfEmpty().Max();
            line.Children.Add(new TextBlock
            {
                Text = last is { } at ? "Backed up " + SbAgo(at) : "Not backed up yet",
                FontSize = 12, Foreground = Hex("#A4B9C0"), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 2, 0, 0),
            });
            line.Children.Add(new TextBlock
            {
                Text = "Automatic backup", FontSize = 11, Foreground = Hex("#718B98"), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 2, 0, 0),
            });
            text.Children.Add(line);
            text.Children.Add(SbProgressBar(s.Progress, 4, new Thickness(0, 8, 0, 0)));
        }
        content.Children.Add(info);

        var toggle = new CheckBox { IsChecked = _config.SaveBackupAuto, Content = "Automatic backup", Foreground = Hex("#F8FAFC") };
        toggle.VerticalAlignment = VerticalAlignment.Center;
        toggle.Margin = new Thickness(14, 0, 14, 0);
        toggle.IsCheckedChanged += async (_, _) =>
        {
            if ((toggle.IsChecked == true) == _config.SaveBackupAuto) return;
            _config.SaveBackupAuto = toggle.IsChecked == true;
            _configService.Save(_config);
            RestartSaveBackupTimer();
            if (_config.SaveBackupAuto) await AutoSaveBackupAsync("turned on");
            await RefreshSaveBackupPageAsync();
        };
        Grid.SetColumn(toggle, 1);
        content.Children.Add(toggle);

        var pick = new ComboBox { Width = 230 };
        pick.Items.Add(new ComboBoxItem { Content = "Most progress, then newest", Tag = "progress" });
        pick.Items.Add(new ComboBoxItem { Content = "Newest, then most progress", Tag = "latest" });
        pick.SelectedIndex = _config.SaveBackupPick == "latest" ? 1 : 0;
        pick.SelectionChanged += async (_, _) =>
        {
            if (pick.SelectedItem is not ComboBoxItem { Tag: string tag } || tag == _config.SaveBackupPick) return;
            _config.SaveBackupPick = tag;
            _configService.Save(_config);
            await RefreshSaveBackupPageAsync();
        };
        var pickControl = SbLabeled("Best save", pick);
        pickControl.VerticalAlignment = VerticalAlignment.Center;
        Grid.SetColumn(pickControl, 2);
        content.Children.Add(pickControl);

        var every = new ComboBox { Width = 230, IsEnabled = _config.SaveBackupAuto };
        foreach (var m in SaveBackupIntervals)
            every.Items.Add(new ComboBoxItem { Content = m == 0 ? "Only on start and after a game" : "Every " + m + " minutes", Tag = m });
        every.SelectedIndex = Math.Max(0, Array.IndexOf(SaveBackupIntervals, _config.SaveBackupIntervalMinutes));
        every.SelectionChanged += (_, _) =>
        {
            if (every.SelectedItem is not ComboBoxItem { Tag: int m } || m == _config.SaveBackupIntervalMinutes) return;
            _config.SaveBackupIntervalMinutes = m;
            _configService.Save(_config);
            RestartSaveBackupTimer();
        };
        var everyControl = SbLabeled("Check", every);
        everyControl.VerticalAlignment = VerticalAlignment.Center;
        Grid.SetColumn(everyControl, 3);
        content.Children.Add(everyControl);

        var now = new Button { Content = "Back up now", Theme = Dialogs.Theme("PatriotBlueButton"), Padding = new Thickness(16, 8), Margin = new Thickness(12, 0, 0, 0), IsEnabled = best != null, VerticalAlignment = VerticalAlignment.Center };
        now.Click += async (_, _) =>
        {
            if (best == null) return;
            await RunSaveBackupActionAsync("Backing up " + best.Source.Label + "...", () => BackupSourceCoreAsync(best.Source, manual: true));
        };
        Grid.SetColumn(now, 4);
        content.Children.Add(now);

        var open = new Button { Content = "Open folder", Theme = Dialogs.Theme("SecondaryButton"), Padding = new Thickness(14, 8), Margin = new Thickness(8, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center };
        open.Click += (_, _) => { Directory.CreateDirectory(SaveBackupRoot); OpenFolder(SaveBackupRoot); };
        Grid.SetColumn(open, 5);
        content.Children.Add(open);

        var status = _saveBackupStatus;
        if (string.IsNullOrEmpty(status) && _saveBackupLastCheck is { } lastCheck) status = "Last check: " + lastCheck.ToString("t");
        _saveBackupStatusText = new TextBlock { Text = status, FontSize = 12, Foreground = Hex("#94A3B8"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 10, 0, 0) };
        Grid.SetRow(_saveBackupStatusText, 1);
        Grid.SetColumnSpan(_saveBackupStatusText, 6);
        content.Children.Add(_saveBackupStatusText);

        // The coast banner behind the card, darkest under the text so it stays readable.
        // A brush, not an Image: the picture fills the card without making it as tall as the picture.
        var layers = new Grid();
        if (SaveBackupHeroArt.Value is { } art)
            layers.Background = new ImageBrush(art) { Stretch = Avalonia.Media.Stretch.UniformToFill, Opacity = 0.55, AlignmentY = AlignmentY.Center };
        layers.Children.Add(new Border
        {
            Background = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative), EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
                GradientStops =
                {
                    new GradientStop(Color.Parse("#F2142936"), 0), new GradientStop(Color.Parse("#D0142936"), 0.45),
                    new GradientStop(Color.Parse("#E6142936"), 1),
                },
            },
        });
        layers.Children.Add(content);
        var card = SbCard(layers, featured: true);
        card.ClipToBounds = true;
        return card;
    }

    /// <summary>Backups, size, oldest and locked at a glance, between the hero card and the saves.</summary>
    private static Control SaveBackupStats(List<SaveBackupStore.Entry> backups)
    {
        var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("*,*,*,*"), Margin = new Thickness(-5, 0, -5, 12) };
        var oldest = backups.Count == 0 ? "—" : backups.Min(b => b.CreatedUtc).ToLocalTime().ToString("MMM d");
        var tiles = new (string Label, string Value, string Icon)[]
        {
            ("Backups", backups.Count + " of " + SaveBackupStore.SlotCount, ""),
            ("Total size", SbBytes(backups.Sum(b => b.Bytes)), ""),
            ("Oldest", oldest, ""),
            ("Locked", backups.Count(b => b.Locked).ToString(), ""),
        };
        for (var i = 0; i < tiles.Length; i++)
        {
            var row = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*") };
            row.Children.Add(new TextBlock
            {
                Text = tiles[i].Icon, FontFamily = new FontFamily(Program.IconFont), FontSize = 16, Foreground = Hex("#5DCAA5"),
                VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 12, 0),
            });
            var stack = new StackPanel();
            stack.Children.Add(new TextBlock { Text = tiles[i].Label, FontSize = 11.5, Foreground = Hex("#94A3B8") });
            stack.Children.Add(new TextBlock { Text = tiles[i].Value, FontSize = 17, FontWeight = FontWeight.Bold, Foreground = Hex("#F8FAFC") });
            Grid.SetColumn(stack, 1);
            row.Children.Add(stack);
            var tile = new Border
            {
                Background = Hex("#E01A2733"), BorderBrush = Hex("#2E3A52"), BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10), Padding = new Thickness(14, 10), Margin = new Thickness(5, 0), Child = row,
            };
            Grid.SetColumn(tile, i);
            grid.Children.Add(tile);
        }
        return grid;
    }

    private Control SourcesLibrarySection()
    {
        var stack = new StackPanel();
        var head = new Grid { Margin = new Thickness(18, 14, 18, 12), ColumnDefinitions = new ColumnDefinitions("*,Auto,Auto,Auto") };
        head.Children.Add(SbTitle("Saves found"));

        _saveBackupSearchInput = new TextBox { Width = 250, Watermark = "Search saves or runners", Text = _saveBackupSearch, Margin = new Thickness(0, 0, 8, 0) };
        _saveBackupSearchInput.TextChanged += (_, _) =>
        {
            _saveBackupSearch = _saveBackupSearchInput.Text ?? "";
            RefreshSaveBackupSourcesGrid();
        };
        Grid.SetColumn(_saveBackupSearchInput, 1);
        head.Children.Add(_saveBackupSearchInput);

        _saveBackupRunnerFilter = new ComboBox { Width = 170 };
        var sourceLabels = _saveBackupScanned.Where(s => s.Source.Saves != null || s.Source.Custom)
            .Select(s => s.Source.Label).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(x => x).ToList();
        _saveBackupRunnerFilter.Items.Add("All runners");
        foreach (var label in sourceLabels) _saveBackupRunnerFilter.Items.Add(label);
        if (!sourceLabels.Contains(_saveBackupRunnerFilterValue, StringComparer.OrdinalIgnoreCase))
            _saveBackupRunnerFilterValue = "All runners";
        _saveBackupRunnerFilter.SelectedItem = _saveBackupRunnerFilterValue;
        _saveBackupRunnerFilter.SelectionChanged += (_, _) =>
        {
            if (_saveBackupRunnerFilter.SelectedItem is string filter) _saveBackupRunnerFilterValue = filter;
            RefreshSaveBackupSourcesGrid();
        };
        Grid.SetColumn(_saveBackupRunnerFilter, 2);
        head.Children.Add(_saveBackupRunnerFilter);

        var add = new Button { Content = "Add folder", Theme = Dialogs.Theme("SecondaryButton"), Padding = new Thickness(12, 5), Margin = new Thickness(8, 0, 0, 0) };
        ToolTip.SetTip(add, "Add a saves folder the launcher does not know, e.g. a copy on another drive");
        add.Click += async (_, _) => await AddSaveBackupFolderAsync();
        Grid.SetColumn(add, 3);
        head.Children.Add(add);

        stack.Children.Add(head);

        _saveBackupSourcesGrid = new Grid { ColumnDefinitions = new ColumnDefinitions("*,*") };
        stack.Children.Add(_saveBackupSourcesGrid);
        RefreshSaveBackupSourcesGrid();

        return SbCard(stack);
    }

    private void RefreshSaveBackupSourcesGrid()
    {
        if (_saveBackupSourcesGrid == null) return;
        _saveBackupSourcesGrid.Children.Clear();
        _saveBackupSourcesGrid.RowDefinitions.Clear();

        var search = _saveBackupSearch.Trim();
        var filter = _saveBackupRunnerFilterValue;
        var sources = _saveBackupScanned.Where(s => s.Source.Saves != null || s.Source.Custom)
            .Where(s => filter == "All runners" || string.Equals(s.Source.Label, filter, StringComparison.OrdinalIgnoreCase))
            .Where(s => search.Length == 0 || s.Source.Label.Contains(search, StringComparison.OrdinalIgnoreCase)
                || (s.Summary?.Title?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false)
                || (s.Source.Saves?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false))
            .ToList();

        var rows = Math.Max(1, (sources.Count + 1) / 2);
        for (var row = 0; row < rows; row++) _saveBackupSourcesGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        if (sources.Count == 0)
        {
            _saveBackupSourcesGrid.ColumnDefinitions = new ColumnDefinitions("*");
            var empty = new TextBlock { Text = "No matching save sources.", FontSize = 13, Foreground = Hex("#94A3B8"), Margin = new Thickness(18, 8, 18, 16) };
            _saveBackupSourcesGrid.Children.Add(empty);
            return;
        }
        _saveBackupSourcesGrid.ColumnDefinitions = new ColumnDefinitions("*,*");
        for (var i = 0; i < sources.Count; i++)
        {
            var card = SourceTile(sources[i]);
            Grid.SetRow(card, i / 2);
            Grid.SetColumn(card, i % 2);
            _saveBackupSourcesGrid.Children.Add(card);
        }
    }

    private Control SourceTile(ScannedSource s)
    {
        var card = new Border
        {
            Background = Hex("#162633"), BorderBrush = Hex("#2E4554"), BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(10), Margin = new Thickness(6), ClipToBounds = true,
        };
        var layout = new StackPanel();

        // Banner: a bundled picture across the card (the same one for a runner every time), decoded at full size so
        // it stays sharp. A brush in a fixed-height banner, so the picture never sets the card's height.
        var banner = new Grid
        {
            Height = 150,
            Background = new ImageBrush(SaveBackupBanner(s.Source.Label)) { Stretch = Avalonia.Media.Stretch.UniformToFill, Opacity = s.HasSaves ? 0.95 : 0.4 },
        };
        banner.Children.Add(new Border
        {
            Background = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative), EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
                GradientStops = { new GradientStop(Color.Parse("#00162633"), 0.6), new GradientStop(Color.Parse("#FF162633"), 1) },
            },
        });
        Border? badge = null;
        if (s.HasSaves)
            badge = new Border
            {
                Background = Hex("#D90F2E2B"), BorderBrush = Hex("#347A76"), BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(7), Padding = new Thickness(9, 3),
                Child = new TextBlock { Text = SaveScanner.FormatProgress(s.Summary!.Progress), FontSize = 14, FontWeight = FontWeight.Bold, Foreground = Hex("#7BE0D4") },
            };
        else if (s.Source.Custom)
            badge = SbPill("Added", "#D929384A", "#B9C7D8");
        if (badge != null)
        {
            badge.HorizontalAlignment = HorizontalAlignment.Right;
            badge.VerticalAlignment = VerticalAlignment.Top;
            badge.Margin = new Thickness(0, 10, 10, 0);
            banner.Children.Add(badge);
        }
        layout.Children.Add(banner);

        // The runner's icon beside its name, under the banner.
        var stack = new StackPanel { Margin = new Thickness(14, 10, 14, 12) };
        var head = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*") };
        var logo = SaveBackupLogo(s.Source, 34);
        logo.VerticalAlignment = VerticalAlignment.Center;
        head.Children.Add(logo);
        var title = new TextBlock
        {
            Text = s.Source.Label, FontSize = 15, FontWeight = FontWeight.SemiBold, Foreground = Hex("#F8FAFC"),
            VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis, Margin = new Thickness(10, 0, 0, 0),
        };
        Grid.SetColumn(title, 1);
        head.Children.Add(title);
        stack.Children.Add(head);
        if (s.HasSaves) stack.Children.Add(SbProgressBar(s.Summary!.Progress, 4, new Thickness(0, 10, 0, 0)));

        var details = s.Error != null ? "Could not read: " + s.Error
            : s.Source.Saves == null ? "No saves folder found in " + s.Source.Hint
            : !s.HasSaves ? "No save slots in this folder yet."
            : (string.IsNullOrEmpty(s.Summary!.Title) ? "untitled" : s.Summary.Title)
                + " · " + s.Summary.SavedAtUtc!.Value.ToLocalTime().ToString("g");
        stack.Children.Add(new TextBlock { Text = details, FontSize = 12, Foreground = Hex("#A4B9C0"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 8, 0, 0) });
        if (s.HasSaves)
            stack.Children.Add(new TextBlock { Text = s.Summary!.Slots.Count + " save slot" + (s.Summary.Slots.Count == 1 ? "" : "s"), FontSize = 11.5, Foreground = Hex("#718B98"), Margin = new Thickness(0, 3, 0, 0) });
        if (s.Source.Saves != null) ToolTip.SetTip(card, s.Source.Saves);

        var actions = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 10, 0, 0) };
        var saves = s.Source.Saves;
        var there = saves != null && Directory.Exists(saves);
        actions.Children.Add(SbRowButton("Back up", there,
            () => RunSaveBackupActionAsync("Backing up " + s.Source.Label + "...", () => BackupSourceCoreAsync(s.Source, manual: true))));
        actions.Children.Add(SbRowButton("Open folder", there, () => { OpenFolder(saves!); return Task.CompletedTask; }));
        if (s.Source.Custom)
            actions.Children.Add(SbRowButton("Remove", true, async () =>
            {
                _config.SaveBackupFolders.RemoveAll(f => string.Equals(f, s.Source.CustomPath, StringComparison.OrdinalIgnoreCase));
                _configService.Save(_config);
                SetSaveBackupStatus("Removed " + s.Source.Label + " from the list. Its files and backups are not touched.");
                await RefreshSaveBackupPageAsync();
            }, "Remove this added folder from the list. Its files and backups are not deleted."));
        stack.Children.Add(actions);
        layout.Children.Add(stack);
        card.Child = layout;
        return card;
    }

    // ---- Art ----------------------------------------------------------------------------------------------------

    private static readonly Lazy<Bitmap?> SaveBackupHeroArt = new(() =>
    {
        try
        {
            using var stream = AssetLoader.Open(new Uri("avares://AmericasLauncher/assets/home-coast-banner.png"));
            return Bitmap.DecodeToWidth(stream, 1400);
        }
        catch (Exception e) when (e is IOException or FileNotFoundException or InvalidOperationException or ArgumentException)
        {
            return null;
        }
    });

    // Full size, not SaveCardArtwork's 440 px: a tile is ~700 px wide and a smaller picture is blown up and blurred.
    private static readonly Lazy<Bitmap[]> SaveBackupBannerArt = new(() =>
        new[] { "neon-skyline", "night-drive", "palms", "sunset-coast" }.Select(name =>
        {
            using var stream = AssetLoader.Open(new Uri($"avares://AmericasLauncher/assets/port-status/{name}.png"));
            return Bitmap.DecodeToWidth(stream, 1254);
        }).ToArray());

    /// <summary>The banner of a save tile: one of the bundled pictures, picked from the label so it never changes.</summary>
    private static Bitmap SaveBackupBanner(string label)
    {
        var art = SaveBackupBannerArt.Value;
        uint hash = 0;
        foreach (var c in label) hash = unchecked(hash * 31 + c);
        return art[hash % (uint)art.Length];
    }

    /// <summary>The runner's picture: its portrait from the cover art, else its icon, in a rounded frame.</summary>
    private Border SaveBackupLogo(BackupSource source, double size)
    {
        var profile = SaveBackupRunnerProfile(source);
        var image = new Image { Stretch = Avalonia.Media.Stretch.UniformToFill, Source = Pages.RunnersPage.FallbackFor(profile?.Id ?? source.Label) };
        if (SaveBackupBundledIcon(source.Label) is { } icon) image.Source = icon;
        else if (SaveBackupRunnerPortrait(source.Label) is { } portrait) image.Source = portrait;
        else if (profile != null) _ = SetRunnerCardIconAsync(image, profile);
        return new Border
        {
            Width = size, Height = size, CornerRadius = new CornerRadius(Math.Round(size * 0.22)), ClipToBounds = true,
            Background = Hex("#0F1B26"), BorderBrush = Hex("#162633"), BorderThickness = new Thickness(size >= 40 ? 3 : 1.5), Child = image,
        };
    }

    private static readonly Dictionary<string, Bitmap?> SaveBackupIcons = new();

    /// <summary>A runner's own app icon when it is bundled (assets/launchers): it beats the cover portrait.</summary>
    private static Bitmap? SaveBackupBundledIcon(string label)
    {
        var file = label switch
        {
            "VODKA" or "Vodka-RDNA" => "vodka",
            "Darner" => "darner",
            _ => null,
        };
        if (file == null) return null;
        if (SaveBackupIcons.TryGetValue(file, out var cached)) return cached;
        Bitmap? bitmap = null;
        try
        {
            using var stream = AssetLoader.Open(new Uri($"avares://AmericasLauncher/assets/launchers/{file}.png"));
            bitmap = Bitmap.DecodeToWidth(stream, 128);
        }
        catch (Exception e) when (e is IOException or FileNotFoundException or InvalidOperationException or ArgumentException) { }
        return SaveBackupIcons[file] = bitmap;
    }

    /// <summary>The logo for a backup, found by the label it was saved under.</summary>
    private Border SaveBackupLogo(string label, double size) =>
        SaveBackupLogo(_saveBackupScanned.Select(s => s.Source).FirstOrDefault(s => s.Label == label)
            ?? new BackupSource(label, null, "", false, null), size);

    private static Control SbProgressBar(double progress, double height, Thickness margin)
    {
        var p = Math.Clamp(progress, 0, 1);
        var grid = new Grid { Height = height, Margin = margin };
        grid.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(Math.Max(p, 0.001), GridUnitType.Star)));
        grid.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(Math.Max(1 - p, 0.001), GridUnitType.Star)));
        var track = new Border { Background = Hex("#22303F"), CornerRadius = new CornerRadius(height / 2) };
        Grid.SetColumnSpan(track, 2);
        grid.Children.Add(track);
        grid.Children.Add(new Border { Background = Hex("#5DCAA5"), CornerRadius = new CornerRadius(height / 2), MinWidth = height });
        return grid;
    }

    private static string SbAgo(DateTime utc)
    {
        var ago = DateTime.UtcNow - utc;
        if (ago.TotalMinutes < 1) return "just now";
        if (ago.TotalMinutes < 60) return (int)ago.TotalMinutes + " min ago";
        if (ago.TotalHours < 24) return (int)ago.TotalHours + " h ago";
        return utc.ToLocalTime().ToString("g");
    }

    private RunnerProfile? SaveBackupRunnerProfile(BackupSource source)
    {
        // Save source labels are friendlier than the catalog names, so resolve known ids first.
        var id = source.AutoSaveLabel is { } label ? AutoSaveRunnerId(label) : "";
        var profile = id.Length > 0 ? _profiles.FirstOrDefault(p => p.Id.Equals(id, StringComparison.OrdinalIgnoreCase)) : null;
        if (profile != null) return profile;

        // CNF launchers are not in the main runner catalog, but their storage entries carry the same runner ids.
        profile = source.Label switch
        {
            "Original CNF" => _cnfStorageEntry,
            "Larpcity (Community)" => _cnfCommunityStorageEntry,
            "VODKA" => _cnfVodkaStorageEntry,
            "Vodka-RDNA" => _cnfVodkaRdnaStorageEntry,
            "Gimzzy" => _cnfGimzzyStorageEntry,
            "VIctory - Bogdy" => _cnfBogdyStorageEntry,
            "MiniXS" => _cnfMiniXsStorageEntry,
            _ => null,
        };
        if (profile != null) return profile;

        var aliases = source.Label switch
        {
            "Darner" => new[] { "nvidia" },
            "VIctory Based Runners" => new[] { "revictory" },
            "Original CNF" => new[] { "cnf-original" },
            "Larpcity (Community)" => new[] { "cnf-community" },
            "VODKA" => new[] { "cnf-vodka" },
            "Vodka-RDNA" => new[] { "cnf-vodka-rdna" },
            "Gimzzy" => new[] { "cnf-gimzzy" },
            "VIctory - Bogdy" => new[] { "cnf-victory-bogdy" },
            "MiniXS" => new[] { "cnf-minixs" },
            "Larp More Better" => new[] { "cnf-lmb" },
            _ => Array.Empty<string>(),
        };
        profile = _profiles.FirstOrDefault(p => aliases.Contains(p.Id, StringComparer.OrdinalIgnoreCase));
        if (profile != null) return profile;

        return _profiles.FirstOrDefault(p =>
            source.Label.Contains(p.Name, StringComparison.OrdinalIgnoreCase)
            || p.Name.Contains(source.Label, StringComparison.OrdinalIgnoreCase));
    }

    private static CroppedBitmap? SaveBackupRunnerPortrait(string label)
    {
        if (CoverArt.Value is not { } cover) return null;
        var runner = label switch
        {
            "Original CNF" => CnfRunner.Original,
            "Larpcity (Community)" => CnfRunner.Community,
            "VODKA" => CnfRunner.Vodka,
            "Vodka-RDNA" => CnfRunner.VodkaRdna,
            "Gimzzy" => CnfRunner.Gimzzy,
            "VIctory - Bogdy" => CnfRunner.Bogdy,
            "MiniXS" => CnfRunner.MiniXs,
            "Larp More Better" => CnfRunner.Lmb,
            _ => (CnfRunner?)null,
        };
        if (runner is not { } key || !Portraits.TryGetValue(key, out var at)) return null;
        var scaleX = cover.Size.Width / 1672d;
        var scaleY = cover.Size.Height / 941d;
        return new CroppedBitmap(cover, new PixelRect(
            (int)((at.X - at.Side / 2) * scaleX),
            (int)((at.Y - at.Side / 2) * scaleY),
            Math.Max(1, (int)(at.Side * scaleX)),
            Math.Max(1, (int)(at.Side * scaleY))));
    }

    /// <summary>Groups of backups the user opened (by the newest backup's file), kept across refreshes.</summary>
    private readonly HashSet<string> _saveBackupExpanded = new(StringComparer.OrdinalIgnoreCase);

    private const string BackupColumns = "48,*,150,110,80,Auto";

    private Control BackupsCard(List<SaveBackupStore.Entry> backups)
    {
        var stack = new StackPanel();
        var head = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(18, 14, 18, 12) };
        head.Children.Add(SbTitle("Backups"));
        head.Children.Add(SbPill(backups.Count + " of " + SaveBackupStore.SlotCount));
        stack.Children.Add(head);

        var tableHead = new Grid { ColumnDefinitions = new ColumnDefinitions(BackupColumns), Margin = new Thickness(16, 0, 16, 0) };
        AddBackupTableHeader(tableHead, "SAVE", 1);
        AddBackupTableHeader(tableHead, "RUNNER", 2);
        AddBackupTableHeader(tableHead, "TIME", 3);
        AddBackupTableHeader(tableHead, "SIZE", 4);
        stack.Children.Add(tableHead);

        if (backups.Count == 0)
        {
            stack.Children.Add(SbDivider());
            stack.Children.Add(new TextBlock
            {
                Text = "No backups yet. Use Back up now to save the best game save, or back up a source below.",
                FontSize = 13, Foreground = Hex("#94A3B8"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(18, 14, 18, 16),
            });
            return SbCard(stack, 0);
        }

        // By day, newest first; backups of the same save in a row become one row that opens.
        var today = DateTime.Now.Date;
        foreach (var day in backups.OrderByDescending(b => b.CreatedUtc).GroupBy(b => b.CreatedUtc.ToLocalTime().Date))
        {
            var name = day.Key == today ? "TODAY" : day.Key == today.AddDays(-1) ? "YESTERDAY" : day.Key.ToString("dddd, MMM d").ToUpperInvariant();
            stack.Children.Add(new Border
            {
                Background = Hex("#16222D"), BorderBrush = Hex("#2E3A52"), BorderThickness = new Thickness(0, 1, 0, 1), Padding = new Thickness(18, 5),
                Child = new TextBlock { Text = name, FontSize = 10.5, FontWeight = FontWeight.Bold, Foreground = Hex("#718B98") },
            });
            var first = true;
            foreach (var run in BackupRuns(day.ToList()))
            {
                if (!first) stack.Children.Add(SbDivider());
                first = false;
                if (run.Count == 1) { stack.Children.Add(BackupRow(run[0])); continue; }

                var key = run[0].File;
                var open = _saveBackupExpanded.Contains(key);
                var children = new StackPanel { IsVisible = open, Background = Hex("#0D1720") };
                foreach (var e in run)
                {
                    children.Children.Add(SbDivider());
                    children.Children.Add(BackupRow(e, child: true));
                }
                stack.Children.Add(BackupGroupRow(run, open, expanded =>
                {
                    children.IsVisible = expanded;
                    if (expanded) _saveBackupExpanded.Add(key); else _saveBackupExpanded.Remove(key);
                }));
                stack.Children.Add(children);
            }
        }
        return SbCard(stack, 0);
    }

    /// <summary>Splits one day into runs of the same save (runner, title, progress, auto or manual). A locked backup stands alone.</summary>
    private static List<List<SaveBackupStore.Entry>> BackupRuns(List<SaveBackupStore.Entry> day)
    {
        static string Key(SaveBackupStore.Entry e) => e.Source + "|" + e.Title + "|" + SaveScanner.FormatProgress(e.Progress) + "|" + e.Manual + "|" + e.Note;
        var runs = new List<List<SaveBackupStore.Entry>>();
        foreach (var e in day)
        {
            var last = runs.Count > 0 ? runs[^1] : null;
            if (last != null && !e.Locked && !last[0].Locked && Key(last[0]) == Key(e)) last.Add(e);
            else runs.Add(new List<SaveBackupStore.Entry> { e });
        }
        return runs;
    }

    private static void AddBackupTableHeader(Grid grid, string text, int column)
    {
        if (string.IsNullOrEmpty(text)) return;
        var label = new TextBlock
        {
            Text = text, FontSize = 10, FontWeight = FontWeight.Bold, Foreground = Hex("#718B98"),
            VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 9),
        };
        Grid.SetColumn(label, column);
        grid.Children.Add(label);
    }

    private static TextBlock BackupCell(string text, string color = "#A4B9C0") => new()
    {
        Text = text, FontSize = 12, Foreground = Hex(color), VerticalAlignment = VerticalAlignment.Center,
        TextTrimming = TextTrimming.CharacterEllipsis, Margin = new Thickness(0, 0, 8, 0),
    };

    /// <summary>Runner, time and size columns, shared by single rows and group rows.</summary>
    private void AddBackupCells(Grid grid, SaveBackupStore.Entry e, string time)
    {
        var runner = BackupCell(e.Source);
        Grid.SetColumn(runner, 2);
        grid.Children.Add(runner);
        var backedUp = BackupCell(time);
        ToolTip.SetTip(backedUp, "Backed up " + e.CreatedUtc.ToLocalTime().ToString("g"));
        Grid.SetColumn(backedUp, 3);
        grid.Children.Add(backedUp);
        var size = BackupCell(SbBytes(e.Bytes), "#718B98");
        Grid.SetColumn(size, 4);
        grid.Children.Add(size);
    }

    private Control BackupGroupRow(List<SaveBackupStore.Entry> run, bool open, Action<bool> toggle)
    {
        var newest = run[0];
        var grid = new Grid { Margin = new Thickness(16, 9, 14, 9), ColumnDefinitions = new ColumnDefinitions(BackupColumns) };
        var logo = SaveBackupLogo(newest.Source, 36);
        logo.VerticalAlignment = VerticalAlignment.Center;
        grid.Children.Add(logo);

        var save = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        var title = new StackPanel { Orientation = Orientation.Horizontal };
        title.Children.Add(new TextBlock { Text = string.IsNullOrEmpty(newest.Title) ? "Untitled save" : newest.Title, FontSize = 13.5, FontWeight = FontWeight.SemiBold, Foreground = Hex("#F8FAFC") });
        title.Children.Add(new TextBlock { Text = "×" + run.Count, FontSize = 13, Foreground = Hex("#7BE0D4"), Margin = new Thickness(6, 0, 0, 0) });
        save.Children.Add(title);
        var labels = new WrapPanel { Margin = new Thickness(-8, 3, 0, 0) };
        if (newest.SlotsInSave > 0) labels.Children.Add(SbPill(SaveScanner.FormatProgress(newest.Progress), "#243342", "#D7E2E8"));
        labels.Children.Add(SbPill(newest.Manual ? "Manual" : "Auto", "#243342", "#B9C7D8"));
        labels.Children.Add(new TextBlock
        {
            Text = run[^1].CreatedUtc.ToLocalTime().ToString("t") + " – " + newest.CreatedUtc.ToLocalTime().ToString("t"),
            FontSize = 11.5, Foreground = Hex("#718B98"), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0, 0, 0),
        });
        save.Children.Add(labels);
        Grid.SetColumn(save, 1);
        grid.Children.Add(save);
        AddBackupCells(grid, newest, newest.CreatedUtc.ToLocalTime().ToString("t"));

        var actions = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 0, 0, 0) };
        actions.Children.Add(SbRowButton("Restore", true, () => RestoreBackupAsync(newest), "Put the newest of these saves back into a runner's saves folder"));
        var more = new Button
        {
            Content = open ? "Hide" : "Show " + run.Count, Theme = Dialogs.Theme("SecondaryButton"), Padding = new Thickness(12, 5),
            Margin = new Thickness(6, 0, 0, 0), MinWidth = 74,
        };
        ToolTip.SetTip(more, "Show each backup of this save");
        more.Click += (_, _) =>
        {
            open = !open;
            more.Content = open ? "Hide" : "Show " + run.Count;
            toggle(open);
        };
        actions.Children.Add(more);
        Grid.SetColumn(actions, 5);
        grid.Children.Add(actions);
        return grid;
    }

    private Control BackupRow(SaveBackupStore.Entry e, bool child = false)
    {
        var grid = new Grid { Margin = new Thickness(child ? 13 : 16, child ? 6 : 9, 14, child ? 6 : 9), ColumnDefinitions = new ColumnDefinitions(BackupColumns) };
        if (!child)
        {
            var logo = SaveBackupLogo(e.Source, 36);
            logo.VerticalAlignment = VerticalAlignment.Center;
            grid.Children.Add(logo);
        }

        var save = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        save.Children.Add(new TextBlock
        {
            Text = string.IsNullOrEmpty(e.Title) ? "Untitled save" : e.Title,
            FontSize = child ? 12.5 : 13.5, FontWeight = child ? FontWeight.Normal : FontWeight.SemiBold, Foreground = Hex(child ? "#CBD5E1" : "#F8FAFC"),
        });
        var labels = new WrapPanel { Margin = new Thickness(-8, 3, 0, 0) };
        if (e.SlotsInSave > 0) labels.Children.Add(SbPill(SaveScanner.FormatProgress(e.Progress), "#243342", "#D7E2E8"));
        labels.Children.Add(SbPill(e.Manual ? "Manual" : "Auto", "#243342", "#B9C7D8"));
        if (e.Locked) labels.Children.Add(SbPill("  Locked", "#3D3115", "#FAC775"));
        if (!string.IsNullOrEmpty(e.Note)) labels.Children.Add(SbPill(e.Note, "#243342", "#B9C7D8"));
        save.Children.Add(labels);
        if (e.SavedAtUtc is { } saved) ToolTip.SetTip(save, "Saved in game " + saved.ToLocalTime().ToString("g") + (string.IsNullOrEmpty(e.Note) ? "" : " · " + e.Note));
        Grid.SetColumn(save, 1);
        grid.Children.Add(save);
        AddBackupCells(grid, e, e.CreatedUtc.ToLocalTime().ToString("t"));

        var actions = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 0, 0, 0) };
        actions.Children.Add(SbRowButton("Restore", true, () => RestoreBackupAsync(e), "Put this save back into a runner's saves folder"));

        // Lock and Delete live behind ···, so the list is not a column of red buttons.
        var menu = new ContextMenu();
        var lockItem = new MenuItem { Header = e.Locked ? "Unlock" : "Lock" };
        ToolTip.SetTip(lockItem, e.Locked ? "Let the rotation delete this backup when the slots are full" : "Keep this backup: the rotation never deletes a locked backup");
        lockItem.Click += async (_, _) =>
        {
            await Task.Run(() => BackupStore.SetLocked(e, !e.Locked));
            SetSaveBackupStatus(e.Locked ? "Locked: this backup is kept when the slots fill up." : "Unlocked: this backup can make room for newer ones.");
            await RefreshSaveBackupPageAsync();
        };
        menu.Items.Add(lockItem);
        var deleteItem = new MenuItem { Header = "Delete", Foreground = Hex("#F87171") };
        deleteItem.Click += async (_, _) => await DeleteBackupAsync(e);
        menu.Items.Add(deleteItem);
        var dots = new Button { Content = "···", Theme = Dialogs.Theme("SecondaryButton"), Padding = new Thickness(10, 5), Margin = new Thickness(6, 0, 0, 0), MinWidth = 74, ContextMenu = menu };
        ToolTip.SetTip(dots, "Lock or delete this backup");
        dots.Click += (_, _) => menu.Open(dots);
        actions.Children.Add(dots);
        Grid.SetColumn(actions, 5);
        grid.Children.Add(actions);

        if (!e.Locked) return grid;
        return new Border { BorderBrush = Hex("#D8A43A"), BorderThickness = new Thickness(3, 0, 0, 0), Background = Hex("#0FD8A43A"), Child = grid };
    }

    private static string SbBytes(long bytes) =>
        bytes >= 1024 * 1024 ? (bytes / 1024.0 / 1024.0).ToString("0.0") + " MB" : Math.Max(1, bytes / 1024) + " KB";

    // ---- Manual actions -----------------------------------------------------------------------------------------

    private async Task AddSaveBackupFolderAsync()
    {
        var picked = await Dialogs.PickFolderAsync(this, "Choose a saves folder, a runner's data folder, or the runner folder");
        if (string.IsNullOrWhiteSpace(picked)) return;
        var folder = picked.TrimEnd('\\', '/');
        if (ResolveSavesFolder(folder) == null)
        {
            await LocBox.Show("No saves were found in that folder. Choose a saves folder, the data folder that holds TITLE_ID/saves, or the runner folder that holds data.",
                "Save Backup", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (!_config.SaveBackupFolders.Contains(folder, StringComparer.OrdinalIgnoreCase))
        {
            _config.SaveBackupFolders.Add(folder);
            _configService.Save(_config);
        }
        SetSaveBackupStatus("Added " + folder + ".");
        await RefreshSaveBackupPageAsync();
    }

    private async Task DeleteBackupAsync(SaveBackupStore.Entry e)
    {
        var text = "Delete the backup \"" + (string.IsNullOrEmpty(e.Title) ? "Untitled save" : e.Title) + "\" from " + e.CreatedUtc.ToLocalTime().ToString("g") + "? This cannot be undone.";
        if (e.Locked) text += "\n\n" + Localizer.T("This backup is locked.");
        if (await LocBox.Show(text, "Save Backup", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        await RunSaveBackupActionAsync("Deleting...", async () =>
        {
            await Task.Run(() => BackupStore.Delete(e));
            return "Deleted the backup from " + e.CreatedUtc.ToLocalTime().ToString("g") + ".";
        });
    }

    private async Task RestoreBackupAsync(SaveBackupStore.Entry e)
    {
        if (SaveBackupGameRunning)
        {
            await LocBox.Show("Close the game first. A save cannot be restored while a game is running.", "Restore", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var zip = BackupStore.PathOf(e);
        if (!File.Exists(zip))
        {
            await RefreshSaveBackupPageAsync();
            return;
        }

        // Where to: every place that has a saves folder, and every runner that is set up (its data folder is there) but
        // has not saved yet: its saves folder (data\TITLE_ID\saves, with the backup's own title id) is made on restore.
        // The place the backup came from first.
        var targets = new List<BackupSource>();
        var toCreate = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var source in SaveBackupSources())
        {
            if (source.Saves != null && Directory.Exists(source.Saves)) targets.Add(source);
            else if (!source.Custom && source.Saves == null && SaveFolders.SavesToCreate(source.Hint, e.SourcePath) is { } made)
            {
                targets.Add(source with { Saves = made });
                toCreate.Add(made);
            }
        }
        if (targets.Count == 0)
        {
            await LocBox.Show("No runner is set up yet. Install and start a runner once, then restore into it.", "Restore", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        targets = targets.OrderByDescending(s => string.Equals(s.Saves, e.SourcePath, StringComparison.OrdinalIgnoreCase) || s.Label == e.Source).ToList();
        var target = await PickRestoreTargetAsync(targets, e, toCreate);
        if (target == null) return;
        var create = toCreate.Contains(target.Saves!);

        if (await LocBox.Show(Localizer.T("Restore this save into " + target.Label + "?") + "\n\n"
                + (create
                    ? "It has no saves yet, so its saves folder is made first:\n" + target.Saves
                    : Localizer.T("The current save there is backed up first, then replaced. The replaced folder is also kept as saves.replaced until the next restore or install.")),
                "Restore", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return;

        await RunSaveBackupActionAsync("Restoring into " + target.Label + "...", async () =>
        {
            // The safety backup may rotate the backup being restored away: restore from a copy of it.
            var copy = Path.Combine(Path.GetTempPath(), "AmericasLauncher-restore-" + Guid.NewGuid().ToString("N")[..8] + ".zip");
            File.Copy(zip, copy, true);
            try
            {
                // A runner that has not saved yet: its saves folder is made first (as the Profiles page does).
                if (create) Directory.CreateDirectory(target.Saves!);
                var safety = create ? "" : await BackupSourceCoreAsync(target, manual: true, note: "Before restore");
                await Task.Run(() => SaveZip.ReplaceSavesFolder(copy, target.Saves!));
                _saveBackupSeen.Remove(target.Saves!);
                if (target.AutoSaveLabel != null && _config.AutoSaveInstalled.Remove(target.AutoSaveLabel)) _configService.Save(_config);
                return "Restored \"" + (string.IsNullOrEmpty(e.Title) ? "save" : e.Title) + "\" into " + target.Label + ". " + safety;
            }
            finally
            {
                try { File.Delete(copy); } catch { /* removed with the temp folder later */ }
            }
        });
    }

    private async Task<BackupSource?> PickRestoreTargetAsync(List<BackupSource> targets, SaveBackupStore.Entry e, IReadOnlySet<string> toCreate)
    {
        BackupSource? result = null;
        var win = NewDialog("Restore", 440, 0);
        var stack = new StackPanel();
        stack.Children.Add(Txt("Restore \"" + (string.IsNullOrEmpty(e.Title) ? "Untitled save" : e.Title) + "\" into:", 14, "#F8FAFC"));
        foreach (var t in targets)
        {
            var target = t;
            var button = new Button
            {
                Content = target.Label + (target.Label == e.Source ? "  (where it came from)" : "")
                          + (toCreate.Contains(target.Saves!) ? "  (no saves yet)" : ""),
                Theme = Dialogs.Theme("SecondaryButton"),
                HorizontalContentAlignment = HorizontalAlignment.Left,
                Padding = new Thickness(14, 8), Margin = new Thickness(0, 6, 0, 0),
            };
            ToolTip.SetTip(button, target.Saves);
            button.Click += (_, _) => { result = target; win.Close(); };
            stack.Children.Add(button);
        }
        var cancel = new Button { Content = "Cancel", Theme = Dialogs.Theme("SecondaryButton"), Padding = new Thickness(18, 8), IsCancel = true };
        win.Content = DialogLayout(new Control[] { stack }, cancel);
        await Dialogs.ShowAsync(win, this);
        return result;
    }
}
