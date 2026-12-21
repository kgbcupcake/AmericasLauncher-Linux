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
        var selected = CurrentSaveProfileRunner ?? "darner";
        _loadingSaveProfiles = true;
        box.Items.Clear();
        box.Items.Add(new ComboBoxItem { Content = "Darner", Tag = "darner" });
        foreach (var runner in _launchProfiles)
            box.Items.Add(new ComboBoxItem { Content = runner.Name + " (Launch)", Tag = runner.Id });
        foreach (var (id, name) in new[]
        {
            ("original", "Original CNF"), ("community", "Larpcity"), ("vodka", "VODKA"),
            ("vodka-rdna", "Vodka-RDNA"), ("minixs", "MiniXS"), ("gimzzy", "Gimzzy"),
            ("victory-bogdy", "VIctory - Bogdy"), ("lmb", "Larp More Better")
        })
            box.Items.Add(new ComboBoxItem { Content = name + " (Larp Based)", Tag = "cnf-" + id });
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
        if (runner == null) return;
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
}
