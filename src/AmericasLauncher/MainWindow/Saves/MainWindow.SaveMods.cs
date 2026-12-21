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
using System.Diagnostics;
using System.IO;
using AmericasLauncher.Services;

namespace AmericasLauncher;

// Save and Mods pages (Darner, and the Victory based runners): they only show a folder and open it. Nothing is changed.
public partial class MainWindow
{
    private const int MaxListedFiles = 500;

    /// <summary>The runner's home folder: VICTORY_HOME if set, else %LOCALAPPDATA%\victory.</summary>
    private static string VictoryHome()
    {
        var overrideHome = Environment.GetEnvironmentVariable("VICTORY_HOME");
        if (!string.IsNullOrWhiteSpace(overrideHome)) return overrideHome;
        return Path.Combine(Platforms.Current.RunnerLocalAppData, "darner");
    }

    /// <summary>The Victory based runners' home: %LOCALAPPDATA%\victory (their saves and mods live here).</summary>
    private static string VictoryBasedHome() =>
        Path.Combine(Platforms.Current.RunnerLocalAppData, "victory");

    /// <summary>
    /// The saves folder: data\&lt;TITLE_ID&gt;\saves inside the given data folder. The title ID differs per computer and there is
    /// normally just one, so the launcher looks for it (the newest one that has a saves folder).
    /// </summary>
    private static string? FindSavesFolderIn(string data)
    {
        try
        {
            if (!Directory.Exists(data)) return null;
            return Directory.EnumerateDirectories(data)
                .Select(d => Path.Combine(d, "saves"))
                .Where(Directory.Exists)
                .OrderByDescending(Directory.GetLastWriteTimeUtc)
                .FirstOrDefault();
        }
        catch { return null; }
    }

    private static string? FindDefaultSavesFolder()
    {
        var dataOverride = Environment.GetEnvironmentVariable("VICTORY_DATA_DIR");
        return FindSavesFolderIn(string.IsNullOrWhiteSpace(dataOverride) ? Path.Combine(VictoryHome(), "data") : dataOverride);
    }

    private string? FindSavesFolder()
    {
        try
        {
            return SaveProfilePaths.SelectedDataRoot(_config, "darner") is { } data
                ? FindSavesFolderIn(data) : FindDefaultSavesFolder();
        }
        catch (Exception ex) when (ex is InvalidDataException or IOException) { return null; }
    }

    private static string FileListText(string root, out int count, bool filesOnly)
    {
        var names = new List<string>();
        count = 0;
        try
        {
            foreach (var entry in Directory.EnumerateFileSystemEntries(root, "*", SearchOption.AllDirectories))
            {
                if (filesOnly && Directory.Exists(entry)) continue;
                count++;
                if (names.Count < MaxListedFiles)
                    names.Add(Path.GetRelativePath(root, entry) + (Directory.Exists(entry) ? "\\" : ""));
            }
        }
        catch { /* a folder that cannot be read is shown as empty */ }
        names.Sort(StringComparer.OrdinalIgnoreCase);
        if (count > names.Count) names.Add($"... and {count - names.Count} more");
        return string.Join(Environment.NewLine, names);
    }

    private static async void OpenFolder(string path)
    {
        try { Platforms.Current.OpenFolder(path); }
        catch (Exception ex) { await LocBox.Show("Could not open the folder: " + ex.Message, "Open folder", MessageBoxButton.OK, MessageBoxImage.Warning); }
    }

    private string? _savesFolder;

    private void RefreshSavePage()
    {
        if (SavePathBox == null) return;
        _savesFolder = FindSavesFolder();
        SaveOpenButton.IsEnabled = _savesFolder != null;
        if (_savesFolder == null)
        {
            SavePathBox.Text = Win(Path.Combine(VictoryHome(), "data", "<TITLE_ID>", "saves"));
            SaveInfoText.Text = "No save folder yet. Install the Darner runner and run the game once; the folder is created automatically.";
            SaveInfoText.IsVisible = true;
            return;
        }
        SavePathBox.Text = Win(_savesFolder);
        SaveInfoText.IsVisible = false;
    }

    internal void SaveRefresh_Click(object? sender, RoutedEventArgs e) => RefreshSavePage();

    internal void SaveOpen_Click(object? sender, RoutedEventArgs e)
    {
        if (_savesFolder != null && Directory.Exists(_savesFolder)) OpenFolder(_savesFolder);
    }

    private string? _modsFolder;

    private void RefreshModsPage()
    {
        if (ModsPathBox == null) return;
        _modsFolder = Path.Combine(VictoryHome(), "mods");
        try { Directory.CreateDirectory(_modsFolder); }
        catch (Exception ex)
        {
            ModsOpenButton.IsEnabled = false;
            ModsPathBox.Text = Win(_modsFolder);
            ModsInfoText.Text = "The mods folder could not be created: " + ex.Message;
            ModsListBox.Text = "";
            ((Control)ModsListBox.Parent!).IsVisible = false;
            return;
        }
        ModsOpenButton.IsEnabled = true;
        ModsPathBox.Text = Win(_modsFolder);
        var text = FileListText(_modsFolder, out var count, filesOnly: false);
        ModsInfoText.Text = count == 0 ? "No mods are installed." : $"Installed in the mods folder: {count}";
        ModsListBox.Text = count == 0 ? "No mods are installed." : text;
        ((Control)ModsListBox.Parent!).IsVisible = count > 0;   // the line above says when there are none
    }

    internal void ModsRefresh_Click(object? sender, RoutedEventArgs e) => RefreshModsPage();

    internal void ModsOpen_Click(object? sender, RoutedEventArgs e)
    {
        if (_modsFolder != null && Directory.Exists(_modsFolder)) OpenFolder(_modsFolder);
    }

    // ---- Victory based runners: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves and %LOCALAPPDATA%\victory\mods ----

    private string? _vicSavesFolder;

    private void RefreshVictorySavePage()
    {
        if (SaveVicPathBox == null) return;
        var data = Path.Combine(VictoryBasedHome(), "data");
        _vicSavesFolder = FindSavesFolderIn(data);
        SaveVicOpenButton.IsEnabled = _vicSavesFolder != null;
        if (_vicSavesFolder == null)
        {
            SaveVicPathBox.Text = Win(Path.Combine(data, "<TITLE_ID>", "saves"));
            SaveVicInfoText.Text = "No save folder yet. Run a Victory-based runner once; the folder is created automatically.";
            SaveVicInfoText.IsVisible = true;
            return;
        }
        SaveVicPathBox.Text = Win(_vicSavesFolder);
        SaveVicInfoText.IsVisible = false;
    }

    internal void SaveVicRefresh_Click(object? sender, RoutedEventArgs e) => RefreshVictorySavePage();

    internal void SaveVicOpen_Click(object? sender, RoutedEventArgs e)
    {
        if (_vicSavesFolder != null && Directory.Exists(_vicSavesFolder)) OpenFolder(_vicSavesFolder);
    }

    private string? _vicModsFolder;

    private void RefreshVictoryModsPage()
    {
        if (ModsVicPathBox == null) return;
        _vicModsFolder = Path.Combine(VictoryBasedHome(), "mods");
        try { Directory.CreateDirectory(_vicModsFolder); }
        catch (Exception ex)
        {
            ModsVicOpenButton.IsEnabled = false;
            ModsVicPathBox.Text = Win(_vicModsFolder);
            ModsVicInfoText.Text = "The mods folder could not be created: " + ex.Message;
            ModsVicListBox.Text = "";
            ((Control)ModsVicListBox.Parent!).IsVisible = false;
            return;
        }
        ModsVicOpenButton.IsEnabled = true;
        ModsVicPathBox.Text = Win(_vicModsFolder);
        var text = FileListText(_vicModsFolder, out var count, filesOnly: false);
        ModsVicInfoText.Text = count == 0 ? "No mods are installed." : $"Installed in the mods folder: {count}";
        ModsVicListBox.Text = count == 0 ? "No mods are installed." : text;
        ((Control)ModsVicListBox.Parent!).IsVisible = count > 0;   // the line above says when there are none
    }

    internal void ModsVicRefresh_Click(object? sender, RoutedEventArgs e) => RefreshVictoryModsPage();

    internal void ModsVicOpen_Click(object? sender, RoutedEventArgs e)
    {
        if (_vicModsFolder != null && Directory.Exists(_vicModsFolder)) OpenFolder(_vicModsFolder);
    }
}
