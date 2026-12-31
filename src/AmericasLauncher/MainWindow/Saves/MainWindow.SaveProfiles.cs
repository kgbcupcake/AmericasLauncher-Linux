// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia;
using AmericasLauncher.Controls;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

public partial class MainWindow
{
    private sealed record SaveProfileChoice(string Id, string Name, string Detail);
    private bool _loadingSaveProfiles;
    private string? SaveProfileSaves(string runnerId, string defaultDataRoot)
    {
        try { return FindSavesFolderIn(SaveProfilePaths.SelectedDataRoot(_config, runnerId) ?? defaultDataRoot); }
        catch (Exception ex) when (ex is InvalidDataException or IOException) { return null; }
    }
    private string? CurrentSaveProfileRunner => (SaveProfilesView.SaveProfileRunnerBox.SelectedItem as ComboBoxItem)?.Tag as string;
    private string? CurrentSaveProfileId => (SaveProfilesView.SaveProfileBox.SelectedItem as SaveProfileChoice)?.Id;

    private void RefreshSaveProfilesPage()
    {
        if (SaveProfilesView == null) return;
        _config.SaveProfiles ??= new();
        _config.SelectedSaveProfiles ??= new();
        var box = SaveProfilesView.SaveProfileRunnerBox;
        var selected = CurrentSaveProfileRunner;
        _loadingSaveProfiles = true;
        box.Items.Clear();
        var all = _launchProfiles.Select(r => (Tag: r.Id, Name: r.Name + " (Launch)", Installed: RunnerInstalled(r))).ToList();
        foreach (var (id, name) in new[]
        {
            ("original", "Original CNF"), ("community", "Larpcity"), ("vodka", "VODKA"),
            ("vodka-rdna", "Vodka-RDNA"), ("minixs", "MiniXS"), ("gimzzy", "Gimzzy"),
            ("victory-bogdy", "VIctory - Bogdy"), ("lmb", "Larp More Better")
        })
            all.Add(("cnf-" + id, name + " (built-in)", LarpLaunchRunner(id) is { } cnf && CnfInstalledFor(cnf)));
        // Only installed runners. With none, a disabled placeholder says so (it has no Tag, so no runner is chosen).
        foreach (var r in all.Where(r => r.Installed))
            box.Items.Add(new ComboBoxItem { Content = r.Name, Tag = r.Tag });
        if (box.Items.Count == 0)
            box.Items.Add(new ComboBoxItem { Content = "No runners installed", IsEnabled = false });
        box.SelectedItem = box.Items.OfType<ComboBoxItem>().FirstOrDefault(i => (string?)i.Tag == selected) ?? box.Items[0];
        _loadingSaveProfiles = false;
        RefreshSaveProfileChoices();
    }

    internal void SaveProfileRunnerChanged()
    {
        if (!_loadingSaveProfiles) RefreshSaveProfileChoices();
    }

    private void RefreshSaveProfileChoices()
    {
        var runner = CurrentSaveProfileRunner;
        if (runner == null) { ShowNoSaveProfileRunner(); return; }
        var box = SaveProfilesView.SaveProfileBox;
        _loadingSaveProfiles = true;
        box.Items.Clear();
        box.Items.Add(new SaveProfileChoice("", "Default", "Uses the runner's existing data"));
        foreach (var p in _config.SaveProfiles.Where(p => string.Equals(p.RunnerId, runner, StringComparison.OrdinalIgnoreCase)))
            box.Items.Add(new SaveProfileChoice(p.Id, p.Name, "Private game data"));
        var chosen = _config.SelectedSaveProfiles.GetValueOrDefault(runner, "");
        box.SelectedItem = box.Items.OfType<SaveProfileChoice>().FirstOrDefault(i => i.Id == chosen) ?? box.Items[0];
        _loadingSaveProfiles = false;
        ShowSaveProfilePath();
    }

    /// <summary>No runner is installed: nothing to pick, so the profile list and its buttons are emptied.</summary>
    private void ShowNoSaveProfileRunner()
    {
        var v = SaveProfilesView;
        v.SaveProfileBox.Items.Clear();
        v.SelectedSaveProfileNameText.Text = "No runners installed";
        v.SelectedSaveProfileDetailText.Text = "Install a runner first. Its save profiles show up here once it is installed.";
        v.SaveProfilePathText.Text = "";
        v.ProfileSaveTitleText.Text = "";
        v.ProfileSaveProgressText.Text = "";
        v.ProfileSaveDetailText.Text = "";
        v.StartingSaveText.Text = "";
        v.RenameButton.IsEnabled = v.RemoveButton.IsEnabled = v.OpenDataButton.IsEnabled = false;
        v.ChooseSaveButton.IsEnabled = v.LocalSavesButton.IsEnabled = false;
    }

    private void ShowSaveProfilePath()
    {
        var id = CurrentSaveProfileId;
        var runner = CurrentSaveProfileRunner;
        var profile = _config.SaveProfiles.FirstOrDefault(p => p.Id == id && p.RunnerId == runner);
        SaveProfilesView.SelectedSaveProfileNameText.Text = profile?.Name ?? "Default";
        SaveProfilesView.SelectedSaveProfileDetailText.Text = profile == null
            ? "The runner uses its existing data. Default cannot be renamed. Create a named profile for a separate playthrough."
            : "This runner uses a private data folder on its next Play. Renaming keeps the same folder.";
        string? data = null;
        try { if (profile != null) data = SaveProfilePaths.DataRoot(profile); }
        catch (Exception ex) when (ex is InvalidDataException or IOException)
        {
            SaveProfilesView.SaveProfilePathText.Text = ex.Message;
        }
        if (data != null || profile == null)
            SaveProfilesView.SaveProfilePathText.Text = data ?? "Existing runner data folder";
        SaveProfilesView.RenameButton.IsEnabled = profile != null;
        SaveProfilesView.RemoveButton.IsEnabled = profile != null;
        SaveProfilesView.OpenDataButton.IsEnabled = data != null;
        ShowStartingSave(runner);
    }

    private int _profileSaveScan;

    /// <summary>Reads the saves already in the selected profile (title, progress, slots, like Backups) and which Auto Save it started from.</summary>
    private async void ShowStartingSave(string? runner)
    {
        var view = SaveProfilesView;
        var label = runner == null ? null : AutoSaveLabelForRunner(runner);
        var started = label != null && _config.AutoSaveInstalled.TryGetValue(AutoSaveInstalledKey(label), out var n) ? n : null;
        view.StartingSaveText.Text = started == null ? "" : "Started from: " + started;
        view.StartingSaveText.IsVisible = started != null;
        view.ChooseSaveButton.IsEnabled = label != null && !_autoSaveBusy;
        view.LocalSavesButton.IsEnabled = label != null && !_autoSaveBusy;

        var scan = ++_profileSaveScan;
        var saves = label == null ? null : AutoSaveSavesFolder(label);
        view.ProfileSaveProgressHost.Content = null;
        view.ProfileSaveProgressText.Text = "";
        if (saves == null || !Directory.Exists(saves))
        {
            view.ProfileSaveTitleText.Text = label == null ? "Not available for this runner" : "No saves yet";
            view.ProfileSaveDetailText.Text = label == null ? "" : "Play once with this profile, or install a save below.";
            return;
        }
        view.ProfileSaveTitleText.Text = "Reading saves...";
        view.ProfileSaveDetailText.Text = "";
        SaveScanner.SaveSummary? summary = null;
        string? error = null;
        try { summary = await Task.Run(() => SaveScanner.Scan(saves)); }
        catch (Exception ex) { error = ex.Message; }
        if (scan != _profileSaveScan) return;   // another runner or profile was picked meanwhile
        ToolTip.SetTip(view.ProfileSaveTitleText, saves);
        if (summary is not { HasSaves: true })
        {
            view.ProfileSaveTitleText.Text = error != null ? "Could not read the saves" : "No save slots yet";
            view.ProfileSaveDetailText.Text = error ?? "Play once with this profile, or install a save below.";
            return;
        }
        view.ProfileSaveTitleText.Text = string.IsNullOrEmpty(summary.Title) ? "untitled" : summary.Title;
        view.ProfileSaveProgressText.Text = SaveScanner.FormatProgress(summary.Progress);
        view.ProfileSaveProgressHost.Content = SbProgressBar(summary.Progress, 4, new Thickness(0));
        view.ProfileSaveDetailText.Text = summary.Slots.Count + " save slot" + (summary.Slots.Count == 1 ? "" : "s")
            + (summary.SavedAtUtc is { } at ? " · last saved " + at.ToLocalTime().ToString("g") : "");
    }

    /// <summary>Profiles > Starting save: pick a save from the Auto Save list and install it into this runner's selected profile.</summary>
    internal async void SaveProfileChooseSave_Click()
    {
        if (CurrentSaveProfileRunner is not { } runner || AutoSaveLabelForRunner(runner) is not { } label) return;
        if (GameRunningHere || _cnfRunning || !await CanModifyAutoSavesAsync("Starting save")) return;
        var profileName = SaveProfilesView.SelectedSaveProfileNameText.Text ?? "this profile";

        if (!_autoSaveLoaded)
        {
            _autoSaveLoaded = true;
            await RefreshAutoSaveListAsync();
        }
        var saves = AutoSaveCardItems();
        if (saves.Count == 0)
        {
            await LocBox.Show("No saves are available. Check the connection, or import a save on the Save page.", "Starting save", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        _config.AutoSaveInstalled.TryGetValue(AutoSaveInstalledKey(label), out var current);
        var list = new ListBox
        {
            ItemsSource = saves, Height = 430, Background = Avalonia.Media.Brushes.Transparent, BorderThickness = new Thickness(0),
            SelectionMode = SelectionMode.Single,
            ItemsPanel = new Avalonia.Controls.Templates.FuncTemplate<Panel?>(() => new WrapPanel()),
            ItemTemplate = (Avalonia.Controls.Templates.IDataTemplate)this.FindResource("SaveCardTemplate")!,
            ItemContainerTheme = (Avalonia.Styling.ControlTheme)this.FindResource("SaveCardItemStyle")!
        };
        list.SelectedItem = saves.FirstOrDefault(s => s.Name == current);
        var ok = Dialogs.NewButton("Install", primary: true);
        ok.IsDefault = true;
        ok.Margin = new Thickness(0, 0, 8, 0);
        ok.IsEnabled = list.SelectedItem != null;
        list.SelectionChanged += (_, _) => ok.IsEnabled = list.SelectedItem != null;
        var cancel = Dialogs.NewButton("Cancel", primary: false);
        cancel.IsCancel = true;
        var win = Dialogs.NewWindow("Starting save", 760, 600);
        var picked = false;
        ok.Click += (_, _) => { if (list.SelectedItem != null) { picked = true; win.Close(); } };
        cancel.Click += (_, _) => win.Close();
        list.DoubleTapped += (_, _) => { if (list.SelectedItem != null) { picked = true; win.Close(); } };
        var title = new TextBlock
        {
            Text = "Install a save into \"" + profileName + "\" (" + AutoSaveDisplayLabel(label) + "):",
            FontSize = 14, Margin = new Thickness(0, 0, 0, 12), TextWrapping = Avalonia.Media.TextWrapping.Wrap
        };
        win.Content = Dialogs.Layout([title, list], ok, cancel);
        await Dialogs.ShowAsync(win, this);
        if (!picked || list.SelectedItem is not AutoSaveItem save) return;

        if (await EnsureProfileSavesFolderAsync(runner, label, null) == null) return;
        AutoSaveLog($"Starting save \"{save.Name}\" for {runner} / {profileName} ({save.Url})");
        await InstallAutoSaveAsync(save.Name, save.Url, [label]);
        ShowSaveProfilePath();
    }

    /// <summary>The selected profile's saves folder. A new profile has no data\TITLE_ID\saves until its first Play, so it is made
    /// with the runner's own TITLE_ID (or <paramref name="titleHint"/>'s when the runner has never been started).</summary>
    private async Task<string?> EnsureProfileSavesFolderAsync(string runner, string label, string? titleHint)
    {
        if (AutoSaveSavesFolder(label) is { } existing) return existing;
        string? dataRoot;
        try { dataRoot = SaveProfilePaths.SelectedDataRoot(_config, runner); }
        catch (Exception ex) when (ex is InvalidDataException or IOException)
        {
            await LocBox.Show(ex.Message, "Profiles", MessageBoxButton.OK, MessageBoxImage.Warning);
            return null;
        }
        var titleSaves = FindSavesFolderIn(AutoSaveDefaultData(label)) ?? titleHint;
        if (dataRoot == null || titleSaves == null)
        {
            await LocBox.Show("Start " + AutoSaveDisplayLabel(label) + " once first, so the game creates its save folder (data\\<TITLE_ID>\\saves). Then try again.",
                "Profiles", MessageBoxButton.OK, MessageBoxImage.Information);
            return null;
        }
        var saves = Path.Combine(dataRoot, Path.GetFileName(Path.GetDirectoryName(titleSaves)!), "saves");
        try { Directory.CreateDirectory(saves); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            await LocBox.Show("Could not create the profile's save folder: " + ex.Message, "Profiles", MessageBoxButton.OK, MessageBoxImage.Warning);
            return null;
        }
        AutoSaveLog($"Profiles: made {saves} for {runner}");
        return saves;
    }

    /// <summary>Every saves folder on this PC with save slots: each runner's Default and named profiles.</summary>
    private List<(string Runner, string Profile, string Saves)> LocalSaveFolders()
    {
        var result = new List<(string, string, string)>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var label in AutoSaveAllLabels.Concat(_launchProfiles.Select(p => "Launch:" + p.Id)))
        {
            var runner = AutoSaveRunnerId(label);
            void Add(string profile, string? saves)
            {
                if (saves != null && Directory.Exists(saves) && seen.Add(Path.GetFullPath(saves)))
                    result.Add((AutoSaveDisplayLabel(label), profile, saves));
            }
            Add("Default", FindSavesFolderIn(AutoSaveDefaultData(label)));
            if (runner.Length == 0) continue;
            foreach (var p in _config.SaveProfiles.Where(p => string.Equals(p.RunnerId, runner, StringComparison.OrdinalIgnoreCase)))
            {
                try { Add(p.Name, FindSavesFolderIn(SaveProfilePaths.DataRoot(p))); }
                catch (Exception ex) when (ex is InvalidDataException or IOException) { }
            }
        }
        return result;
    }

    /// <summary>Profiles > Local saves: copy the saves already being played in another profile or runner into this profile.</summary>
    internal async void SaveProfileLocalSaves_Click()
    {
        if (CurrentSaveProfileRunner is not { } runner || AutoSaveLabelForRunner(runner) is not { } label) return;
        if (GameRunningHere || _cnfRunning || !await CanModifyAutoSavesAsync("Local saves")) return;
        var profileName = SaveProfilesView.SelectedSaveProfileNameText.Text ?? "this profile";
        var current = AutoSaveSavesFolder(label) is { } c ? Path.GetFullPath(c) : null;

        var folders = LocalSaveFolders().Where(f => Path.GetFullPath(f.Saves) != current).ToList();
        var scanned = await Task.Run(() => folders.Select(f =>
        {
            try { return (f.Runner, f.Profile, f.Saves, Summary: (SaveScanner.SaveSummary?)SaveScanner.Scan(f.Saves)); }
            catch { return (f.Runner, f.Profile, f.Saves, Summary: (SaveScanner.SaveSummary?)null); }
        }).Where(f => f.Summary is { HasSaves: true }).OrderByDescending(f => f.Summary!.SavedAtUtc).ToList());
        if (scanned.Count == 0)
        {
            await LocBox.Show("No other profile or runner on this PC has save slots yet.", "Local saves", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var artwork = SaveCardArtwork.Value;
        var cards = scanned.Select((f, i) => new AutoSaveItem(
            (string.IsNullOrEmpty(f.Summary!.Title) ? "untitled" : f.Summary.Title) + " · " + SaveScanner.FormatProgress(f.Summary.Progress),
            f.Saves,
            "   " + f.Runner + " · " + f.Profile + " · " + f.Summary.Slots.Count + " slot" + (f.Summary.Slots.Count == 1 ? "" : "s"),
            artwork[i % artwork.Length])).ToList();

        var list = new ListBox
        {
            ItemsSource = cards, Height = 430, Background = Avalonia.Media.Brushes.Transparent, BorderThickness = new Thickness(0),
            SelectionMode = SelectionMode.Single,
            ItemsPanel = new Avalonia.Controls.Templates.FuncTemplate<Panel?>(() => new WrapPanel()),
            ItemTemplate = (Avalonia.Controls.Templates.IDataTemplate)this.FindResource("SaveCardTemplate")!,
            ItemContainerTheme = (Avalonia.Styling.ControlTheme)this.FindResource("SaveCardItemStyle")!
        };
        var ok = Dialogs.NewButton("Copy into profile", primary: true);
        ok.IsDefault = true;
        ok.IsEnabled = false;
        ok.Margin = new Thickness(0, 0, 8, 0);
        list.SelectionChanged += (_, _) => ok.IsEnabled = list.SelectedItem != null;
        var cancel = Dialogs.NewButton("Cancel", primary: false);
        cancel.IsCancel = true;
        var win = Dialogs.NewWindow("Local saves", 760, 600);
        var picked = false;
        ok.Click += (_, _) => { if (list.SelectedItem != null) { picked = true; win.Close(); } };
        cancel.Click += (_, _) => win.Close();
        list.DoubleTapped += (_, _) => { if (list.SelectedItem != null) { picked = true; win.Close(); } };
        var title = new TextBlock
        {
            Text = "Copy saves on this PC into \"" + profileName + "\" (" + AutoSaveDisplayLabel(label) + "). The source is not changed.",
            FontSize = 14, Margin = new Thickness(0, 0, 0, 12), TextWrapping = Avalonia.Media.TextWrapping.Wrap
        };
        win.Content = Dialogs.Layout([title, list], ok, cancel);
        await Dialogs.ShowAsync(win, this);
        if (!picked || list.SelectedItem is not AutoSaveItem card) return;
        var source = scanned[cards.IndexOf(card)];

        if (!await CanModifyAutoSavesAsync("Local saves")) return;
        var target = await EnsureProfileSavesFolderAsync(runner, label, source.Saves);
        if (target == null) return;
        if (Path.GetFullPath(target) == Path.GetFullPath(source.Saves)) return;
        var from = source.Runner + " · " + source.Profile;
        AutoSaveLog($"Local saves: copy {source.Saves} into {target} ({runner} / {profileName})");
        _autoSaveBusy = true;
        UpdateAutoSaveButtons();
        ShowStartingSave(runner);
        try
        {
            await Task.Run(() =>
            {
                var backup = AutoSaveBackupPath(target);
                if (!Directory.Exists(backup) && Directory.EnumerateFileSystemEntries(target).Any())
                    SaveZip.CopyBackup(target, backup);
                var staging = target + ".copy";
                if (Directory.Exists(staging)) Directory.Delete(staging, true);
                SaveZip.CopyBackup(source.Saves, staging);
                Directory.Delete(target, true);
                Directory.Move(staging, target);
            });
            _config.AutoSaveInstalled[AutoSaveInstalledKey(label)] = "copy of " + from + " (" + source.Summary!.Title + ")";
            _configService.Save(_config);
            await LocBox.Show("Copied the saves from " + from + " into \"" + profileName + "\".\n\nStart the game with this profile and load the save from the game's menu.",
                "Local saves", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            AutoSaveLog("  local copy failed: " + ex);
            await LocBox.Show("Could not copy the saves: " + ex.Message, "Local saves", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            _autoSaveBusy = false;
            UpdateAutoSaveButtons();
            RebuildAutoSaveList();
            ShowSaveProfilePath();
        }
    }

    internal void SaveProfileChanged()
    {
        if (_loadingSaveProfiles || CurrentSaveProfileRunner is not { } runner || CurrentSaveProfileId is not { } id) return;
        if (GameRunningHere || _cnfRunning || _autoSaveBusy)
        {
            RefreshSaveProfileChoices();
            return;
        }
        if (id.Length == 0) _config.SelectedSaveProfiles.Remove(runner);
        else _config.SelectedSaveProfiles[runner] = id;
        _configService.Save(_config);
        ShowSaveProfilePath();
    }

    internal async void SaveProfileNew_Click()
    {
        if (CurrentSaveProfileRunner is not { } runner || GameRunningHere || _cnfRunning || _autoSaveBusy) return;
        var name = (await AskText("New save profile", "Name:", ""))?.Trim();
        if (string.IsNullOrWhiteSpace(name)) return;
        if (_config.SaveProfiles.Any(p => p.RunnerId == runner && string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase)))
        {
            await LocBox.Show("This runner already has a save profile with that name.", "Profiles", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var profile = new SaveProfile { RunnerId = runner, Name = name };
        try { _ = SaveProfilePaths.DataRoot(profile); }
        catch (Exception ex) when (ex is InvalidDataException or IOException)
        {
            await LocBox.Show(ex.Message, "Profiles", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        _config.SaveProfiles.Add(profile);
        _config.SelectedSaveProfiles[runner] = profile.Id;
        _configService.Save(_config);
        RefreshSaveProfileChoices();
    }

    internal async void SaveProfileRename_Click()
    {
        if (GameRunningHere || _cnfRunning || _autoSaveBusy) return;
        var profile = _config.SaveProfiles.FirstOrDefault(p => p.Id == CurrentSaveProfileId && p.RunnerId == CurrentSaveProfileRunner);
        if (profile == null)
        {
            await LocBox.Show("Default is the runner's existing data folder and cannot be renamed. Select a named profile first.",
                "Profiles", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var name = (await AskText("Rename save profile", "Name:", profile.Name))?.Trim();
        if (string.IsNullOrWhiteSpace(name)) return;
        if (_config.SaveProfiles.Any(p => p != profile && p.RunnerId == profile.RunnerId && string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase)))
        {
            await LocBox.Show("This runner already has a save profile with that name.", "Profiles", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        try
        {
            var data = SaveProfilePaths.DataRoot(profile);
            BackupStore.RenameSourceUnder(data, profile.RunnerId + " / " + name);
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException)
        {
            await LocBox.Show("Could not update this profile's backup history: " + ex.Message,
                "Profiles", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        profile.Name = name;
        _configService.Save(_config);
        RefreshSaveProfileChoices();
    }

    internal async void SaveProfileOpen_Click()
    {
        var profile = _config.SaveProfiles.FirstOrDefault(p => p.Id == CurrentSaveProfileId && p.RunnerId == CurrentSaveProfileRunner);
        if (profile == null) return;
        try
        {
            var path = SaveProfilePaths.DataRoot(profile);
            Directory.CreateDirectory(path);
            OpenFolder(path);
        }
        catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException)
        {
            await LocBox.Show("Could not open the save profile folder: " + ex.Message,
                "Profiles", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    internal async void SaveProfileRemove_Click()
    {
        if (GameRunningHere || _cnfRunning || _autoSaveBusy) return;
        var profile = _config.SaveProfiles.FirstOrDefault(p => p.Id == CurrentSaveProfileId && p.RunnerId == CurrentSaveProfileRunner);
        if (profile == null) return;
        if (await LocBox.Show($"Remove \"{profile.Name}\"? Its save files will stay on disk.",
                "Remove profile", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;

        _config.SaveProfiles.Remove(profile);
        if (_config.SelectedSaveProfiles.GetValueOrDefault(profile.RunnerId) == profile.Id)
            _config.SelectedSaveProfiles.Remove(profile.RunnerId);
        _configService.Save(_config);
        RefreshSaveProfileChoices();
    }

    // ---- Runner page > Profile pill ------------------------------------------------------------------------------

    private const string ManageSaveProfilesTag = "__manage";
    private bool _cnfSaveProfileLoading;

    /// <summary>Fills the runner page's Profile pill with Default, this runner's save profiles and "Manage profiles…".</summary>
    private void RefreshCnfSaveProfileBox()
    {
        if (CnfSaveProfileBox is not { } box) return;
        _config.SaveProfiles ??= new();
        _config.SelectedSaveProfiles ??= new();
        var runner = CnfSaveProfileKey;
        _cnfSaveProfileLoading = true;
        try
        {
            box.Items.Clear();
            box.Items.Add(new ComboBoxItem { Content = "Default", Tag = "" });
            foreach (var p in _config.SaveProfiles.Where(p => string.Equals(p.RunnerId, runner, StringComparison.OrdinalIgnoreCase)))
                box.Items.Add(new ComboBoxItem { Content = p.Name, Tag = p.Id });
            box.Items.Add(new ComboBoxItem { Content = "Manage profiles…", Tag = ManageSaveProfilesTag, FontStyle = Avalonia.Media.FontStyle.Italic });
            var chosen = _config.SelectedSaveProfiles.GetValueOrDefault(runner, "");
            box.SelectedItem = box.Items.OfType<ComboBoxItem>().FirstOrDefault(i => (string?)i.Tag == chosen) ?? box.Items[0];
            box.IsEnabled = !(GameRunningHere || _cnfRunning || _autoSaveBusy);
        }
        finally { _cnfSaveProfileLoading = false; }
    }

    internal void CnfSaveProfile_Changed()
    {
        if (_cnfSaveProfileLoading || CnfSaveProfileBox?.SelectedItem is not ComboBoxItem { Tag: string id }) return;
        var runner = CnfSaveProfileKey;
        if (id == ManageSaveProfilesTag)
        {
            // Not inside the pill's own selection change: close it, put it back on the profile in use, then leave.
            var box = CnfSaveProfileBox;
            box.IsDropDownOpen = false;
            Avalonia.Threading.Dispatcher.UIThread.Post(() =>
            {
                var chosen = _config.SelectedSaveProfiles.GetValueOrDefault(runner, "");
                _cnfSaveProfileLoading = true;
                try { box.SelectedItem = box.Items.OfType<ComboBoxItem>().FirstOrDefault(i => (string?)i.Tag == chosen) ?? box.Items[0]; }
                finally { _cnfSaveProfileLoading = false; }
                OpenSaveProfilesFor(runner);
            });
            return;
        }
        if (GameRunningHere || _cnfRunning || _autoSaveBusy)
        {
            RefreshCnfSaveProfileBox();
            return;
        }
        if (id.Length == 0) _config.SelectedSaveProfiles.Remove(runner);
        else _config.SelectedSaveProfiles[runner] = id;
        _configService.Save(_config);
        var name = (CnfSaveProfileBox.SelectedItem as ComboBoxItem)?.Content as string ?? "Default";
        CnfLog($"{CnfRunnerName}: the next Play uses the \"{name}\" save profile.");
        UpdateCnfState();   // the Folder line names the profile's data
        LoadCnfSettings();  // Game settings now show that profile's settings.ini, the one Play passes
    }

    /// <summary>Opens the Profiles page with this runner chosen.</summary>
    private void OpenSaveProfilesFor(string runner)
    {
        var box = SaveProfilesView.SaveProfileRunnerBox;
        if (box.Items.OfType<ComboBoxItem>().FirstOrDefault(i => (string?)i.Tag == runner) is { } item)
            box.SelectedItem = item;
        else
        {
            // The page has not been built yet: add the runner so RefreshSaveProfilesPage keeps it selected.
            var tmp = new ComboBoxItem { Tag = runner };
            box.Items.Add(tmp);
            box.SelectedItem = tmp;
        }
        if (SaveProfilesNavButton.IsChecked == true) RefreshSaveProfilesPage();
        else SaveProfilesNavButton.IsChecked = true;
    }
}
