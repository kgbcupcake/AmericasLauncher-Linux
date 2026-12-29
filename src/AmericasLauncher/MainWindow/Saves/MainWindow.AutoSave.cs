// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System.IO;
using AmericasLauncher.Controls;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Save page > Auto Save (ported from upstream): the save zips of the saves folder in isaac-btw/AmericasLauncher, plus
/// the saves exported or imported on this PC. Install puts a chosen save into the saves folder of the chosen runners
/// (data\TITLE_ID\saves). The first Install keeps the current saves folder as saves.old; Re-Save deletes the saves
/// folder and renames saves.old back to saves.
/// </summary>
public partial class MainWindow
{
    private const string AutoSaveListUrl = "https://api.github.com/repos/isaac-btw/AmericasLauncher/contents/saves";
    private const string AutoSaveDarner = "Darner";
    private const string AutoSaveVictory = "VIctory";
    private const string AutoSaveCnf = "CNF";
    private const string AutoSaveCommunity = "Community CNF-Larp";
    private const string AutoSaveVodka = "VODKA";
    private const string AutoSaveVodkaRdna = "Vodka-RDNA";
    private const string AutoSaveGimzzy = "Gimzzy";
    private const string AutoSaveBogdy = "VIctory - Bogdy";
    private const string AutoSaveMiniXs = "MiniXS";
    private const string AutoSaveLmb = "Larp More Better";
    private static readonly string[] AutoSaveAllLabels = [AutoSaveDarner, AutoSaveVictory, AutoSaveCnf, AutoSaveCommunity, AutoSaveVodka, AutoSaveVodkaRdna, AutoSaveMiniXs, AutoSaveGimzzy, AutoSaveBogdy, AutoSaveLmb];
    private IEnumerable<string> AutoSaveLabels => AutoSaveAllLabels.Concat(
        _launchProfiles.Where(p => _config.SelectedSaveProfiles.TryGetValue(p.Id, out var selected) &&
            _config.SaveProfiles.Any(s => s.RunnerId == p.Id && s.Id == selected)).Select(p => "Launch:" + p.Id));

    private string AutoSaveDisplayLabel(string label) => label.StartsWith("Launch:", StringComparison.Ordinal)
        ? (_launchProfiles.FirstOrDefault(p => p.Id == label[7..])?.Name ?? label[7..]) + " (Launch)" : label;

    /// <summary>The save-profile runner id behind an Auto Save label ("" for the shared Victory-based folder).</summary>
    private static string AutoSaveRunnerId(string label) => label switch
    {
        AutoSaveDarner => "darner", AutoSaveCnf => "cnf-original", AutoSaveCommunity => "cnf-community",
        AutoSaveVodka => "cnf-vodka", AutoSaveVodkaRdna => "cnf-vodka-rdna", AutoSaveMiniXs => "cnf-minixs",
        AutoSaveGimzzy => "cnf-gimzzy", AutoSaveBogdy => "cnf-victory-bogdy", AutoSaveLmb => "cnf-lmb",
        var launch when launch.StartsWith("Launch:", StringComparison.Ordinal) => launch[7..], _ => ""
    };

    /// <summary>The Auto Save label for a save-profile runner id (the reverse of <see cref="AutoSaveRunnerId"/>).</summary>
    private string? AutoSaveLabelForRunner(string runnerId) =>
        AutoSaveAllLabels.FirstOrDefault(l => AutoSaveRunnerId(l) == runnerId)
        ?? (_launchProfiles.Any(p => p.Id == runnerId) ? "Launch:" + runnerId : null);

    private string AutoSaveInstalledKey(string label)
    {
        var runner = AutoSaveRunnerId(label);
        return runner.Length > 0 && _config.SelectedSaveProfiles.TryGetValue(runner, out var id)
            ? label + "/" + id : label;
    }
    private const string AutoSaveBackupName = "saves.old";

    /// <summary>One row of the list: the save, and the runners it is installed in.</summary>
    public sealed record AutoSaveItem(string Name, string Url, string InstalledOn, Bitmap Artwork)
    {
        public override string ToString() => Name + InstalledOn;
    }

    // Share decoded artwork across cards and refreshes, matching the Ports page's asset loading.
    private static readonly Lazy<Bitmap[]> SaveCardArtwork = new(() =>
        new[] { "neon-skyline", "night-drive", "palms", "sunset-coast" }.Select(name =>
        {
            using var stream = AssetLoader.Open(new Uri($"avares://AmericasLauncher/assets/port-status/{name}.png"));
            return Bitmap.DecodeToWidth(stream, 440);
        }).ToArray());

    private bool _autoSaveBusy;

    /// <summary>Every step of Install and Re-Save, in ~/.local/share/AmericasLauncher/auto-save.log, so a save that did not arrive can be traced.</summary>
    private static void AutoSaveLog(string line)
    {
        try { File.AppendAllText(Path.Combine(Paths.Root, "auto-save.log"), $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {line}{Environment.NewLine}"); }
        catch { /* only a note */ }
    }
    private bool _autoSaveLoaded;
    private List<(string Name, string Url)> _autoSaveSaves = new();
    private sealed record CachedAutoSave(string Name, string Url);
    private static string AutoSaveListCachePath => Path.Combine(Paths.Root, "auto-save-list.json");

    /// <summary>The saves folder of a runner (its newest data\TITLE_ID\saves), or null when the game has not made one yet.</summary>
    private string? AutoSaveSavesFolder(string label)
    {
        var runner = AutoSaveRunnerId(label);
        var data = AutoSaveDefaultData(label);
        return runner.Length > 0 ? SaveProfileSaves(runner, data) : FindSavesFolderIn(data);
    }

    /// <summary>
    /// Where a save goes for a runner that is set up but has not saved yet (its data folder is there, its
    /// data\TITLE_ID\saves is not): the folder an install makes first. Null when it has saves, or is not set up.
    /// </summary>
    private string? AutoSaveSavesToCreate(string label)
    {
        if (AutoSaveSavesFolder(label) != null) return null;
        var runner = AutoSaveRunnerId(label);
        string? dataRoot;
        try { dataRoot = runner.Length > 0 ? SaveProfilePaths.SelectedDataRoot(_config, runner) ?? AutoSaveDefaultData(label) : AutoSaveDefaultData(label); }
        catch (Exception ex) when (ex is InvalidDataException or IOException) { return null; }
        return SaveFolders.SavesToCreate(dataRoot);
    }

    /// <summary>The runner's own data folder, used when its Default profile is selected.</summary>
    private string AutoSaveDefaultData(string label) => label switch
    {
        AutoSaveDarner => Environment.GetEnvironmentVariable("VICTORY_DATA_DIR") ?? Path.Combine(VictoryHome(), "data"),
        AutoSaveCnf => Path.Combine(CnfOriginalFolder, "data"),
        AutoSaveCommunity => Path.Combine(CnfCommunityFolder, "data"),
        AutoSaveVodka => Path.Combine(CnfVodkaFolder, "data"),
        AutoSaveVodkaRdna => Path.Combine(CnfVodkaRdnaFolder, "data"),
        AutoSaveGimzzy => Path.Combine(CnfGimzzyFolder, "data"),
        AutoSaveBogdy => Path.Combine(BogdyPackage.Root, "data"),
        AutoSaveMiniXs => Path.Combine(CnfMiniXsFolder, "data"),
        AutoSaveLmb => Path.Combine(CnfLmbFolder, "data"),
        _ => Path.Combine(VictoryBasedHome(), "data")
    };

    private static string AutoSaveBackupPath(string saves) =>
        Path.Combine(Path.GetDirectoryName(saves)!, AutoSaveBackupName);

    /// <summary>True when a runner's saves.old backup exists, so Re-Save has something to bring back.</summary>
    private bool AutoSaveHasBackup() =>
        AutoSaveLabels.Any(label => AutoSaveSavesFolder(label) is { } saves && Directory.Exists(AutoSaveBackupPath(saves)));

    /// <summary>Install and Export/Import are off while busy; Re-Save is off while busy or until a saves.old backup exists.</summary>
    private void UpdateAutoSaveButtons()
    {
        if (AutoSaveInstallButton == null) return;
        AutoSaveInstallButton.IsEnabled = !_autoSaveBusy;
        AutoSaveReSaveButton.IsEnabled = !_autoSaveBusy && AutoSaveHasBackup();
        AutoSaveExportImportButton.IsEnabled = !_autoSaveBusy;
    }

    /// <summary>The Save page was opened: the GitHub list is loaded once, the local saves every time.</summary>
    private void RefreshAutoSavePage()
    {
        if (AutoSaveListBox == null) return;
        if (!_autoSaveLoaded)
        {
            _autoSaveLoaded = true;
            _ = RefreshAutoSaveListAsync();
        }
        else RebuildAutoSaveList();
    }

    internal async void AutoSaveRefresh_Click(object? sender, RoutedEventArgs e)
    {
        _autoSaveLoaded = true;
        await RefreshAutoSaveListAsync();
    }

    /// <summary>Loads the list of save zips from the GitHub saves folder.</summary>
    private async Task RefreshAutoSaveListAsync()
    {
        if (AutoSaveListBox == null) return;
        AutoSaveInfoText.Text = "Loading saves...";
        try
        {
            using var resp = await NvidiaHttp.GetAsync(AutoSaveListUrl);
            resp.EnsureSuccessStatusCode();
            using var doc = System.Text.Json.JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
            var list = new List<(string Name, string Url)>();
            foreach (var entry in doc.RootElement.EnumerateArray())
            {
                var file = JsonText(entry, "name");
                var url = JsonText(entry, "download_url");
                if (JsonText(entry, "type") != "file" || url.Length == 0 || !file.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)) continue;
                list.Add((Path.GetFileNameWithoutExtension(file), SaveZip.DownloadUrl(file, url)));
            }
            _autoSaveSaves = list.OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase).ToList();
            Directory.CreateDirectory(Paths.Root);
            await File.WriteAllTextAsync(AutoSaveListCachePath, System.Text.Json.JsonSerializer.Serialize(
                _autoSaveSaves.Select(s => new CachedAutoSave(s.Name, s.Url))));
            AutoSaveInfoText.Text = _autoSaveSaves.Count == 0 ? "No saves in the list yet." : "";
        }
        catch (Exception ex)
        {
            if (_autoSaveSaves.Count == 0)
            {
                try
                {
                    var cached = System.Text.Json.JsonSerializer.Deserialize<List<CachedAutoSave>>(await File.ReadAllTextAsync(AutoSaveListCachePath));
                    if (cached != null) _autoSaveSaves = cached.Select(s => (s.Name, s.Url)).ToList();
                }
                catch (Exception cacheEx) when (cacheEx is IOException or UnauthorizedAccessException or System.Text.Json.JsonException) { }
            }
            // Keep the saves that were already loaded: a failed request must not look like "no saves".
            AutoSaveInfoText.Text = "Could not load the saves list: " + ex.Message
                + (_autoSaveSaves.Count > 0 ? " The last loaded list is still shown." : "");
        }
        RebuildAutoSaveList();
    }

    private void RebuildAutoSaveList()
    {
        if (AutoSaveListBox == null) return;
        UpdateAutoSaveButtons();
        var selected = (AutoSaveListBox.SelectedItem as AutoSaveItem)?.Url;
        var items = AutoSaveCardItems();
        AutoSaveListBox.ItemsSource = items;
        AutoSaveListBox.SelectedItem = items.FirstOrDefault(i => i.Url == selected);
    }

    /// <summary>The save cards (GitHub list plus local saves), each with the runners it is installed in.</summary>
    private List<AutoSaveItem> AutoSaveCardItems()
    {
        var installed = _config.AutoSaveInstalled;
        var artwork = SaveCardArtwork.Value;
        return _autoSaveSaves.Concat(LocalSaveItems()).OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase).Select((save, index) =>
        {
            var runners = AutoSaveLabels.Where(l => installed.TryGetValue(AutoSaveInstalledKey(l), out var n) && n == save.Name).ToList();
            return new AutoSaveItem(save.Name, save.Url, runners.Count == 0 ? "" : "   Installed: " + string.Join(", ", runners.Select(AutoSaveDisplayLabel)), artwork[index % artwork.Length]);
        }).ToList();
    }

    /// <summary>Saves folders are not changed while a game runs (it writes them) or another Auto Save is under way.</summary>
    private async Task<bool> CanModifyAutoSavesAsync(string title)
    {
        if (_autoSaveBusy) return false;
        if (!SaveBackupGameRunning) return true;
        await LocBox.Show("Close the game first: its saves folder cannot be changed while it runs.", title, MessageBoxButton.OK, MessageBoxImage.Information);
        return false;
    }

    internal async void AutoSaveInstall_Click(object? sender, RoutedEventArgs e)
    {
        if (!await CanModifyAutoSavesAsync("Auto Save")) return;
        if (AutoSaveListBox.SelectedItem is not AutoSaveItem save)
        {
            await LocBox.Show("Choose a save in the list first.", "Auto Save", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        AutoSaveLog($"Install \"{save.Name}\" pressed ({save.Url})");
        // Detect save destinations each time the picker opens; stale folders are checked again before installation.
        // A runner that is set up but has not saved yet is a destination too: its saves folder is made on install.
        var destinations = AutoSaveLabels.Select(label => (Label: label, Folder: AutoSaveSavesFolder(label), New: AutoSaveSavesToCreate(label)))
            .ToList();
        var readyCount = destinations.Count(d => d.Folder is { } folder && Directory.Exists(folder) || d.New != null);
        var boxes = destinations.Select(d =>
        {
            var ready = d.Folder is { } folder && Directory.Exists(folder);
            var usable = ready || d.New != null;
            var box = new CheckBox
            {
                Content = AutoSaveDisplayLabel(d.Label) + (ready ? " · Ready" : d.New != null ? " · No saves yet: its saves folder is made" : " · Not set up yet"),
                IsEnabled = usable,
                IsChecked = usable && readyCount == 1,
                Margin = new Thickness(0, 0, 0, 8), FontSize = 13
            };
            ToolTip.SetTip(box, ready ? Win(d.Folder!) : d.New != null ? Win(d.New) : "Install and start this runner once, then reopen this picker.");
            return (box, d.Label);
        }).ToArray();
        var ok = Dialogs.NewButton("Install", primary: true);
        ok.IsDefault = true;
        ok.Margin = new Thickness(0, 0, 8, 0);
        var cancel = Dialogs.NewButton("Cancel", primary: false);
        cancel.IsCancel = true;
        var win = Dialogs.NewWindow("Install save", 520, 560);
        ok.IsEnabled = readyCount > 0;
        var picked = false;
        ok.Click += async (_, _) =>
        {
            if (boxes.All(b => b.Item1.IsChecked != true))
            {
                await LocBox.Show(win, "Choose at least one runner.", "Auto Save", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            picked = true;
            win.Close();
        };
        cancel.Click += (_, _) => win.Close();
        var title = new TextBlock { Text = "Install \"" + save.Name + "\" into:", FontSize = 14, Margin = new Thickness(0, 0, 0, 12), TextWrapping = Avalonia.Media.TextWrapping.Wrap };
        var choices = new StackPanel();
        foreach (var (box, _) in boxes) choices.Children.Add(box);
        var detection = new TextBlock
        {
            Text = readyCount > 0 ? $"{readyCount} save destinations detected. Choose where to install."
                : "No runner is set up yet. Install and start a runner once, then try again.",
            TextWrapping = Avalonia.Media.TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 12)
        };
        win.Content = Dialogs.Layout([title, detection, new ScrollViewer { Content = choices, MaxHeight = 340 }], ok, cancel);
        await Dialogs.ShowAsync(win, this);
        if (!picked)
        {
            AutoSaveLog("  the runner window was closed without Install: nothing installed");
            AutoSaveInfoText.Text = "Nothing was installed: the runner window was closed without pressing Install.";
            return;
        }

        var targets = boxes.Where(b => b.Item1.IsChecked == true).Select(b => b.Item2).ToList();
        // Runners that have not saved yet: their saves folder is made now, as the Profiles page does.
        foreach (var label in targets)
            if (AutoSaveSavesToCreate(label) is { } made)
            {
                try
                {
                    Directory.CreateDirectory(made);
                    AutoSaveLog($"  made {made} for {label}: it had no saves yet");
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    AutoSaveLog($"  could not make {made}: {ex.Message}");
                }
            }
        var missing = targets.Where(t => AutoSaveSavesFolder(t) == null).ToList();
        AutoSaveLog($"  runners: {string.Join(", ", targets)}" + (missing.Count > 0 ? $"; no saves folder yet: {string.Join(", ", missing)}" : ""));
        if (missing.Count > 0)
        {
            await LocBox.Show("Start " + string.Join(" and ", missing) + " once first, so its saves folder (data\\<TITLE_ID>\\saves) is created. Nothing was installed there.",
                "Auto Save", MessageBoxButton.OK, MessageBoxImage.Information);
            targets = targets.Except(missing).ToList();
            if (targets.Count == 0) return;
        }

        await InstallAutoSaveAsync(save.Name, save.Url, targets);
    }

    /// <summary>Downloads (or copies) a save zip and puts its saves folder in place of each target runner's current one,
    /// keeping the first saves folder as saves.old. Returns the runners it was installed into.</summary>
    private async Task<List<string>> InstallAutoSaveAsync(string saveName, string saveUrl, List<string> targets)
    {
        // Download the zip (or take the local one) and put its saves folder in place of the current one.
        if (!await CanModifyAutoSavesAsync("Auto Save")) return [];
        _autoSaveBusy = true;
        UpdateAutoSaveButtons();
        var zipPath = Path.Combine(Path.GetTempPath(), "AmericasLauncher-save-" + Guid.NewGuid().ToString("N") + ".zip");
        var done = new List<string>();
        try
        {
            // Back up only the chosen destinations, after the picker is confirmed.
            foreach (var label in targets)
            {
                var saves = AutoSaveSavesFolder(label);
                if (saves == null || !Directory.Exists(saves)) continue;
                var backup = AutoSaveBackupPath(saves);
                if (!Directory.Exists(backup))
                {
                    await Task.Run(() => SaveZip.CopyBackup(saves, backup));
                    AutoSaveLog($"  backup made: {backup}");
                }
            }
            AutoSaveInfoText.Text = "Installing " + saveName + "...";
            if (saveUrl.StartsWith(LocalSaveUrlPrefix, StringComparison.OrdinalIgnoreCase))
            {
                File.Copy(LocalSavePath(saveUrl), zipPath, true);
            }
            else
            {
                using var resp = await NvidiaHttp.GetAsync(saveUrl, System.Net.Http.HttpCompletionOption.ResponseHeadersRead);
                resp.EnsureSuccessStatusCode();
                await using var file = File.Create(zipPath);
                await resp.Content.CopyToAsync(file);
            }
            AutoSaveLog($"  zip ready: {new FileInfo(zipPath).Length} bytes");
            if (SaveBackupGameRunning)
            {
                AutoSaveInfoText.Text = "Install cancelled.";
                await LocBox.Show("Install cancelled: a game was started while the save was downloading.", "Auto Save", MessageBoxButton.OK, MessageBoxImage.Information);
                return done;
            }
            var disappeared = new List<string>();
            foreach (var label in targets)
            {
                var saves = AutoSaveSavesFolder(label);
                if (saves == null || !Directory.Exists(saves))
                {
                    disappeared.Add(label);
                    continue;
                }
                await Task.Run(() => SaveZip.ReplaceSavesFolder(zipPath, saves));
                _config.AutoSaveInstalled[AutoSaveInstalledKey(label)] = saveName;
                done.Add(label);
                AutoSaveLog($"  installed into {saves}: {Directory.EnumerateFiles(saves, "*", SearchOption.AllDirectories).Count()} files");
            }
            if (disappeared.Count > 0)
                await LocBox.Show("Skipped " + string.Join(", ", disappeared) + ": its saves folder is not there any more.", "Auto Save", MessageBoxButton.OK, MessageBoxImage.Warning);
            if (done.Count == 0)
            {
                AutoSaveInfoText.Text = "No saves were installed.";
                return done;
            }
            if (!saveUrl.StartsWith(LocalSaveUrlPrefix, StringComparison.OrdinalIgnoreCase))
            {
                var cachedName = "GitHub." + string.Concat(saveName.Select(c => char.IsLetterOrDigit(c) || c is '.' or '-' or '_' ? c : '_'));
                var cachedPath = SaveZip.FreeExportPath(LocalSavesRoot, cachedName);
                Directory.CreateDirectory(LocalSavesRoot);
                File.Copy(zipPath, cachedPath);
            }
            AutoSaveInfoText.Text = "Installed " + saveName + " into " + string.Join(", ", done.Select(AutoSaveDisplayLabel)) + ".";
            _configService.Save(_config);
            await LocBox.Show("Installed \"" + saveName + "\" into " + string.Join(", ", done.Select(AutoSaveDisplayLabel)) + ".\n\nStart the game with that runner and load the save from the game's menu.",
                "Auto Save", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            AutoSaveLog("  install failed: " + ex);
            AutoSaveInfoText.Text = "";
            await LocBox.Show("Install failed: " + ex.Message, "Auto Save", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            try { File.Delete(zipPath); } catch { /* a temp file */ }
            if (done.Count > 0) _configService.Save(_config);
            _autoSaveBusy = false;
            RebuildAutoSaveList();
            RefreshSavePage();
            RefreshVictorySavePage();
            RefreshCnfPaths();
            if (SaveProfilesView != null && CurrentSaveProfileRunner != null) ShowSaveProfilePath();
        }
        return done;
    }

    /// <summary>Asks which runners to pick from <paramref name="labels"/>: one button per runner, plus All when there are several.</summary>
    private async Task<List<string>?> PickAutoSaveRunners(string title, string question, List<string> labels, bool offerAll)
    {
        List<string>? result = null;
        var win = Dialogs.NewWindow(title, 420, 140 + 46 * (labels.Count + (offerAll && labels.Count > 1 ? 1 : 0)));
        var stack = new StackPanel();
        stack.Children.Add(new TextBlock { Text = question, FontSize = 14, Margin = new Thickness(0, 0, 0, 12), TextWrapping = Avalonia.Media.TextWrapping.Wrap });
        void Add(string text, List<string> chosen)
        {
            var button = Dialogs.NewButton(text, primary: false);
            button.HorizontalAlignment = HorizontalAlignment.Stretch;
            button.HorizontalContentAlignment = HorizontalAlignment.Left;
            button.Margin = new Thickness(0, 0, 0, 6);
            button.Click += (_, _) => { result = chosen; win.Close(); };
            stack.Children.Add(button);
        }
        foreach (var label in labels) Add(label, [label]);
        if (offerAll && labels.Count > 1) Add("All (" + string.Join(", ", labels) + ")", new List<string>(labels));
        var cancel = Dialogs.NewButton("Cancel", primary: false);
        cancel.IsCancel = true;
        cancel.Click += (_, _) => win.Close();
        win.Content = Dialogs.Layout([stack], cancel);
        await Dialogs.ShowAsync(win, this);
        return result;
    }

    internal async void AutoSaveReSave_Click(object? sender, RoutedEventArgs e)
    {
        if (!await CanModifyAutoSavesAsync("Re-Save")) return;
        var backups = new List<(string Label, string Saves, string Backup)>();
        foreach (var label in AutoSaveLabels)
        {
            var saves = AutoSaveSavesFolder(label);
            if (saves == null) continue;
            var backup = AutoSaveBackupPath(saves);
            if (Directory.Exists(backup)) backups.Add((label, saves, backup));
        }
        if (backups.Count == 0)
        {
            UpdateAutoSaveButtons();
            await LocBox.Show("There is no saves.old backup to bring back yet. A backup is made the first time you press Install.",
                "Re-Save", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (backups.Count > 1)
        {
            var picked = await PickAutoSaveRunners("Re-Save", "Which runner's saves do you want to bring back?", backups.Select(b => b.Label).ToList(), offerAll: true);
            if (picked == null) return;
            backups = backups.Where(b => picked.Contains(b.Label)).ToList();
        }
        var names = string.Join(", ", backups.Select(b => b.Label));
        if (await LocBox.Show("Re-Save brings back the saves from before Install for: " + names + ". The current saves folder is deleted. Continue?",
                "Re-Save", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes
            || !await CanModifyAutoSavesAsync("Re-Save"))
            return;

        _autoSaveBusy = true;
        UpdateAutoSaveButtons();
        // Each runner is recorded as soon as its saves are back, so a failure part way leaves the config right.
        var done = new List<string>();
        try
        {
            foreach (var b in backups)
            {
                await Task.Run(() =>
                {
                    if (Directory.Exists(b.Saves)) Directory.Delete(b.Saves, true);
                    Directory.Move(b.Backup, b.Saves);
                });
                _config.AutoSaveInstalled.Remove(AutoSaveInstalledKey(b.Label));
                done.Add(b.Label);
            }
            AutoSaveInfoText.Text = "Re-Saved: " + string.Join(", ", done) + ".";
            AutoSaveLog("Re-Save: put saves.old back for " + string.Join(", ", done));
        }
        catch (Exception ex)
        {
            await LocBox.Show("Re-Save failed: " + ex.Message, "Re-Save", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            if (done.Count > 0) _configService.Save(_config);
            _autoSaveBusy = false;
            RebuildAutoSaveList();
        }
    }
}
