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

// Save and Mods pages (the Victory based runners): they only show a folder and open it. Nothing is changed.
public partial class MainWindow
{
    private const int MaxListedFiles = 500;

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
            ModsVicInfoText.IsVisible = true;
            ModsVicListBox.Text = "";
            ModsVicCountBadge.IsVisible = false;
            return;
        }
        ModsVicOpenButton.IsEnabled = true;
        ModsVicPathBox.Text = Win(_vicModsFolder);
        var text = FileListText(_vicModsFolder, out var count, filesOnly: false);
        ModsVicInfoText.IsVisible = false;
        SetFolderCount(ModsVicCountBadge, ModsVicCountText, ModsVicListBox, count, text);
    }

    internal void ModsVicRefresh_Click(object? sender, RoutedEventArgs e) => RefreshVictoryModsPage();

    internal void ModsVicOpen_Click(object? sender, RoutedEventArgs e)
    {
        if (_vicModsFolder != null && Directory.Exists(_vicModsFolder)) OpenFolder(_vicModsFolder);
    }
}
