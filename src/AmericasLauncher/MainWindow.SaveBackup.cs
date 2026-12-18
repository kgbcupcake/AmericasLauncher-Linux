// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using AmericasLauncher.Controls;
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

    /// <summary>Saves folder -> its fingerprint when it was last backed up (or found unchanged), so an idle check reads nothing.</summary>
    private readonly Dictionary<string, SaveScanner.Fingerprint> _saveBackupSeen = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>True while a game started from this launcher runs: a save cannot be restored then.</summary>
    private bool SaveBackupGameRunning => _cnfRunning || _runningProcess is { HasExited: false };

    // ---- Sources ------------------------------------------------------------------------------------------------

    private List<BackupSource> SaveBackupSources()
    {
        var list = new List<BackupSource>
        {
            new("Darner", FindSavesFolder(), Path.Combine(VictoryHome(), "data"), false, AutoSaveDarner),
            new("VIctory Based Runners", FindSavesFolderIn(Path.Combine(VictoryBasedHome(), "data")), Path.Combine(VictoryBasedHome(), "data"), false, AutoSaveVictory),
            new("Original CNF", CnfSavesIn(CnfOriginalFolder), Path.Combine(CnfOriginalFolder, "data"), false, AutoSaveCnf),
            new("Larpcity (Community)", CnfSavesIn(CnfCommunityFolder), Path.Combine(CnfCommunityFolder, "data"), false, AutoSaveCommunity),
            new("VODKA", CnfSavesIn(CnfVodkaFolder), Path.Combine(CnfVodkaFolder, "data"), false, AutoSaveVodka),
            new("Vodka-RDNA", CnfSavesIn(CnfVodkaRdnaFolder), Path.Combine(CnfVodkaRdnaFolder, "data"), false, AutoSaveVodkaRdna),
            new("Gimzzy", CnfSavesIn(CnfGimzzyFolder), Path.Combine(CnfGimzzyFolder, "data"), false, AutoSaveGimzzy),
            new("VIctory - Bogdy", CnfSavesIn(BogdyPackage.Root), Path.Combine(BogdyPackage.Root, "data"), false, AutoSaveBogdy),
            new("MiniXS", CnfSavesIn(CnfMiniXsFolder), Path.Combine(CnfMiniXsFolder, "data"), false, AutoSaveMiniXs),
            new("Larp More Better", CnfSavesIn(CnfLmbFolder), Path.Combine(CnfLmbFolder, "data"), false, null),   // upstream v3.4.8
        };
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
        SaveBackupPanel.Children.Add(AutoBackupCard(best));
        SaveBackupPanel.Children.Add(SourcesCard(best));
        SaveBackupPanel.Children.Add(BackupsCard(backups));
        LocalizerScreen.ApplyAll();
    }

    private static Border SbCard(Control content, double bottom = 12) => new()
    {
        Background = Hex("#E0212838"), BorderBrush = Hex("#2E3A52"), BorderThickness = new Thickness(1),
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

    private static Button SbRowButton(string text, bool enabled, Func<Task> onClick, string? tip = null)
    {
        var b = new Button { Content = text, Theme = Dialogs.Theme("SecondaryButton"), IsEnabled = enabled, Padding = new Thickness(12, 5), Margin = new Thickness(6, 0, 0, 0) };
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

    private Control AutoBackupCard(ScannedSource? best)
    {
        var stack = new StackPanel { Margin = new Thickness(20, 18, 20, 18) };
        stack.Children.Add(SbTitle("Automatic backup"));
        stack.Children.Add(new TextBlock
        {
            Text = "Looks in every runner for the best save (the most story progress, or the newest: see Best save) and keeps it in one of "
                + SaveBackupStore.SlotCount + " backup slots. Runs when the launcher starts, every few minutes, and after a game closes. "
                + "An unchanged save is not backed up twice; when the slots are full, the oldest backup that is not locked makes room.",
            FontSize = 12.5, Foreground = Hex("#94A3B8"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 4, 0, 10),
        });

        var toggle = new CheckBox { IsChecked = _config.SaveBackupAuto, Content = "Automatic backup", Foreground = Hex("#F8FAFC") };
        toggle.IsCheckedChanged += async (_, _) =>
        {
            if ((toggle.IsChecked == true) == _config.SaveBackupAuto) return;
            _config.SaveBackupAuto = toggle.IsChecked == true;
            _configService.Save(_config);
            RestartSaveBackupTimer();
            if (_config.SaveBackupAuto) await AutoSaveBackupAsync("turned on");
            await RefreshSaveBackupPageAsync();
        };
        stack.Children.Add(toggle);

        var options = new WrapPanel { Margin = new Thickness(0, 10, 0, 0) };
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
        options.Children.Add(SbLabeled("Best save", pick));
        options.Children.Add(SbLabeled("Check", every));
        stack.Children.Add(options);

        var bestLine = new TextBlock { TextWrapping = TextWrapping.Wrap, FontSize = 13, Foreground = Hex("#CBD5E1") };
        if (best == null)
            bestLine.Text = "No saves found yet. Start a runner and save the game once, or add a folder below.";
        else
        {
            var s = best.Summary!;
            bestLine.Text = "Best save now: " + best.Source.Label + " · " + (string.IsNullOrEmpty(s.Title) ? "untitled" : s.Title)
                + " · " + SaveScanner.FormatProgress(s.Progress) + " · saved " + s.SavedAtUtc!.Value.ToLocalTime().ToString("g");
        }
        stack.Children.Add(bestLine);

        var buttons = new WrapPanel { Margin = new Thickness(0, 14, 0, 0) };
        var now = new Button { Content = "Back up best save now", Theme = Dialogs.Theme("PatriotBlueButton"), Padding = new Thickness(18, 8), Margin = new Thickness(0, 0, 10, 8), IsEnabled = best != null };
        now.Click += async (_, _) =>
        {
            if (best == null) return;
            await RunSaveBackupActionAsync("Backing up " + best.Source.Label + "...", () => BackupSourceCoreAsync(best.Source, manual: true));
        };
        var open = new Button { Content = "Open backups folder", Theme = Dialogs.Theme("SecondaryButton"), Padding = new Thickness(18, 8), Margin = new Thickness(0, 0, 10, 8) };
        open.Click += (_, _) => { Directory.CreateDirectory(SaveBackupRoot); OpenFolder(SaveBackupRoot); };
        buttons.Children.Add(now);
        buttons.Children.Add(open);
        stack.Children.Add(buttons);

        var status = _saveBackupStatus;
        if (string.IsNullOrEmpty(status) && _saveBackupLastCheck is { } last) status = "Last check: " + last.ToString("t");
        _saveBackupStatusText = new TextBlock { Text = status, FontSize = 12, Foreground = Hex("#94A3B8"), TextWrapping = TextWrapping.Wrap };
        stack.Children.Add(_saveBackupStatusText);
        return SbCard(stack);
    }

    private Control SourcesCard(ScannedSource? best)
    {
        var stack = new StackPanel();
        var head = new DockPanel { Margin = new Thickness(20, 18, 14, 12) };
        var add = new Button { Content = "Add folder", Theme = Dialogs.Theme("SecondaryButton"), Padding = new Thickness(12, 5) };
        ToolTip.SetTip(add, "Add a saves folder the launcher does not know, e.g. a copy on another drive");
        add.Click += async (_, _) => await AddSaveBackupFolderAsync();
        DockPanel.SetDock(add, Dock.Right);
        head.Children.Add(add);
        head.Children.Add(SbTitle("Saves found"));
        stack.Children.Add(head);

        foreach (var s in _saveBackupScanned.Where(s => s.Source.Saves != null || s.Source.Custom))
        {
            stack.Children.Add(SbDivider());
            stack.Children.Add(SourceRow(s, ReferenceEquals(s, best)));
        }

        var missing = _saveBackupScanned.Where(s => s.Source.Saves == null && !s.Source.Custom).Select(s => s.Source.Label).ToList();
        if (missing.Count > 0)
        {
            stack.Children.Add(SbDivider());
            var note = new TextBlock
            {
                Text = "No saves folder yet: " + string.Join(", ", missing) + ".",
                FontSize = 12, Foreground = Hex("#94A3B8"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(20, 12, 20, 14),
            };
            ToolTip.SetTip(note, "A runner makes its saves folder (data/TITLE_ID/saves) the first time it runs.");
            stack.Children.Add(note);
        }
        return SbCard(stack);
    }

    private Control SourceRow(ScannedSource s, bool isBest)
    {
        var grid = new Grid { Margin = new Thickness(20, 12, 14, 12), ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto") };
        var dotColor = s.HasSaves ? "#22C55E" : s.Source.Saves == null ? "#FBBF24" : "#64748B";
        grid.Children.Add(new Border
        {
            Width = 8, Height = 8, CornerRadius = new CornerRadius(4), Background = Hex(dotColor),
            Margin = new Thickness(0, 6, 14, 0), VerticalAlignment = VerticalAlignment.Top,
        });

        var text = new StackPanel();
        var line = new WrapPanel();
        line.Children.Add(new TextBlock { Text = s.Source.Label, FontSize = 14, FontWeight = FontWeight.SemiBold, Foreground = Hex("#F8FAFC") });
        if (isBest) line.Children.Add(SbPill("Best", "#1E3A8A", "#BFDBFE"));
        if (s.Source.Custom) line.Children.Add(SbPill("Added folder"));
        if (s.HasSaves)
        {
            line.Children.Add(SbPill(SaveScanner.FormatProgress(s.Summary!.Progress)));
            line.Children.Add(SbPill(s.Summary.SavedAtUtc!.Value.ToLocalTime().ToString("g")));
        }
        text.Children.Add(line);

        var detail = s.Error != null ? "Could not read: " + s.Error
            : s.Source.Saves == null ? "No saves folder found in " + s.Source.Hint
            : !s.HasSaves ? "No save slots in this folder yet."
            : "Last: " + (string.IsNullOrEmpty(s.Summary!.Title) ? "untitled" : s.Summary.Title) + " · " + s.Summary.Slots.Count + " save slot" + (s.Summary.Slots.Count == 1 ? "" : "s");
        text.Children.Add(new TextBlock
        {
            Text = detail, FontSize = 12, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 4, 0, 0),
            Foreground = Hex(s.Error != null || s.Source.Saves == null ? "#FBBF24" : "#CBD5E1"),
        });
        if (s.Source.Saves != null)
            text.Children.Add(new TextBlock { Text = s.Source.Saves, FontSize = 11.5, Foreground = Hex("#64748B"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 4, 0, 0) });
        Grid.SetColumn(text, 1);
        grid.Children.Add(text);

        var actions = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 0, 0, 0) };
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
            }, "Take this folder off the list. Nothing is deleted."));
        Grid.SetColumn(actions, 2);
        grid.Children.Add(actions);
        return grid;
    }

    private Control BackupsCard(List<SaveBackupStore.Entry> backups)
    {
        var stack = new StackPanel();
        var head = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(20, 18, 20, 12) };
        head.Children.Add(SbTitle("Backups"));
        head.Children.Add(SbPill(backups.Count + " of " + SaveBackupStore.SlotCount));
        stack.Children.Add(head);

        for (var i = 0; i < SaveBackupStore.SlotCount; i++)
        {
            stack.Children.Add(SbDivider());
            stack.Children.Add(i < backups.Count ? BackupRow(i + 1, backups[i]) : EmptySlotRow(i + 1));
        }
        // More than 10 can only be locked backups kept from before (or found again): they are listed too.
        for (var i = SaveBackupStore.SlotCount; i < backups.Count; i++)
        {
            stack.Children.Add(SbDivider());
            stack.Children.Add(BackupRow(i + 1, backups[i]));
        }
        return SbCard(stack, 0);
    }

    private static Control SlotNumber(int n, bool filled) => new TextBlock
    {
        Text = n.ToString(), Width = 26, FontSize = 13, FontWeight = FontWeight.SemiBold, VerticalAlignment = VerticalAlignment.Top,
        Margin = new Thickness(0, 1, 6, 0), Foreground = Hex(filled ? "#CBD5E1" : "#475569"),
    };

    private static Control EmptySlotRow(int n)
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(20, 10, 14, 10) };
        row.Children.Add(SlotNumber(n, false));
        row.Children.Add(new TextBlock { Text = "Empty slot", FontSize = 13, Foreground = Hex("#475569") });
        return row;
    }

    private Control BackupRow(int n, SaveBackupStore.Entry e)
    {
        var grid = new Grid { Margin = new Thickness(20, 12, 14, 12), ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto") };
        grid.Children.Add(SlotNumber(n, true));

        var text = new StackPanel();
        var line = new WrapPanel();
        line.Children.Add(new TextBlock { Text = string.IsNullOrEmpty(e.Title) ? "Untitled save" : e.Title, FontSize = 14, FontWeight = FontWeight.SemiBold, Foreground = Hex("#F8FAFC") });
        if (e.SlotsInSave > 0) line.Children.Add(SbPill(SaveScanner.FormatProgress(e.Progress)));
        line.Children.Add(SbPill(e.Source));
        line.Children.Add(SbPill(e.Manual ? "Manual" : "Auto"));
        if (e.Locked) line.Children.Add(SbPill("Locked", "#1E3A8A", "#BFDBFE"));
        text.Children.Add(line);

        var parts = new List<string>();
        if (e.SavedAtUtc is { } saved) parts.Add("Saved in game " + saved.ToLocalTime().ToString("g"));
        parts.Add("backed up " + e.CreatedUtc.ToLocalTime().ToString("g"));
        parts.Add(SbBytes(e.Bytes));
        if (!string.IsNullOrEmpty(e.Note)) parts.Add(e.Note);
        text.Children.Add(new TextBlock { Text = string.Join(" · ", parts), FontSize = 12, Foreground = Hex("#64748B"), Margin = new Thickness(0, 4, 0, 0), TextWrapping = TextWrapping.Wrap });
        Grid.SetColumn(text, 1);
        grid.Children.Add(text);

        var actions = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 0, 0, 0) };
        actions.Children.Add(SbRowButton("Restore", true, () => RestoreBackupAsync(e), "Put this save back into a runner's saves folder"));
        actions.Children.Add(SbRowButton(e.Locked ? "Unlock" : "Lock", true, async () =>
        {
            await Task.Run(() => BackupStore.SetLocked(e, !e.Locked));
            SetSaveBackupStatus(e.Locked ? "Locked: this backup is kept when the slots fill up." : "Unlocked: this backup can make room for newer ones.");
            await RefreshSaveBackupPageAsync();
        }, e.Locked ? "Let the rotation delete this backup when the slots are full" : "Keep this backup: the rotation never deletes a locked backup"));
        actions.Children.Add(SbRowButton("Delete", true, () => DeleteBackupAsync(e)));
        Grid.SetColumn(actions, 2);
        grid.Children.Add(actions);
        return grid;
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

        // Where to: every place that has a saves folder; the place the backup came from first.
        var targets = SaveBackupSources().Where(s => s.Saves != null && Directory.Exists(s.Saves)).ToList();
        if (targets.Count == 0)
        {
            await LocBox.Show("No runner has a saves folder yet. Start a runner once so its saves folder (data/TITLE_ID/saves) is created.", "Restore", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        targets = targets.OrderByDescending(s => string.Equals(s.Saves, e.SourcePath, StringComparison.OrdinalIgnoreCase) || s.Label == e.Source).ToList();
        var target = await PickRestoreTargetAsync(targets, e);
        if (target == null) return;

        if (await LocBox.Show(Localizer.T("Restore this save into " + target.Label + "?") + "\n\n"
                + Localizer.T("The current save there is backed up first, then replaced. The replaced folder is also kept as saves.replaced until the next restore or install."),
                "Restore", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return;

        await RunSaveBackupActionAsync("Restoring into " + target.Label + "...", async () =>
        {
            // The safety backup may rotate the backup being restored away: restore from a copy of it.
            var copy = Path.Combine(Path.GetTempPath(), "AmericasLauncher-restore-" + Guid.NewGuid().ToString("N")[..8] + ".zip");
            File.Copy(zip, copy, true);
            try
            {
                var safety = await BackupSourceCoreAsync(target, manual: true, note: "Before restore");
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

    private async Task<BackupSource?> PickRestoreTargetAsync(List<BackupSource> targets, SaveBackupStore.Entry e)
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
                Content = target.Label + (target.Label == e.Source ? "  (where it came from)" : ""),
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
