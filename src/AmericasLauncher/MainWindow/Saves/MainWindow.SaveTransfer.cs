// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using System.IO;
using AmericasLauncher.Controls;
using AmericasLauncher.Services;

namespace AmericasLauncher;

// Export and Import of saves on this PC (ported from upstream). A local save is a zip in the launcher's data folder
// (~/.local/share/AmericasLauncher/saves on Linux) named saves.<name>.zip. It shows in the Auto Save list next to the
// GitHub saves, and Install takes it from there.
public partial class MainWindow
{
    private const string LocalSaveUrlPrefix = "file:";

    private static string LocalSavesRoot => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AmericasLauncher", "saves");

    /// <summary>The local saves as Auto Save list items. The name is the zip name without "saves." and ".zip".</summary>
    private static List<(string Name, string Url)> LocalSaveItems() =>
        SaveZip.LocalSaves(LocalSavesRoot).Select(s => (s.Name, new Uri(s.Path).AbsoluteUri)).ToList();

    private static string LocalSavePath(string url) => new Uri(url).LocalPath;

    internal void AutoSaveExportImport_Click(object? sender, RoutedEventArgs e) =>
        AutoSaveExportImportPanel.IsVisible = !AutoSaveExportImportPanel.IsVisible;

    /// <summary>Export: pick a runner that has a saves folder, then zip that folder into the local saves.</summary>
    internal async void AutoSaveExport_Click(object? sender, RoutedEventArgs e)
    {
        if (_autoSaveBusy) return;
        var labels = AutoSaveAllLabels.Where(l => AutoSaveSavesFolder(l) is { } s && Directory.Exists(s)).ToList();
        if (labels.Count == 0)
        {
            await LocBox.Show("No installed runner has a saves folder yet.", "Auto Save", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var picked = await PickAutoSaveRunners("Export Save", "Choose the runner whose save you want to export.", labels, offerAll: false);
        if (picked is not [var chosen]) return;

        var saves = AutoSaveSavesFolder(chosen)!;
        var zipPath = SaveZip.FreeExportPath(LocalSavesRoot, chosen + "." + DateTime.Now.ToString("dd.MM.yyyy-HH.mm"));

        _autoSaveBusy = true;
        UpdateAutoSaveButtons();
        try
        {
            await Task.Run(() =>
            {
                Directory.CreateDirectory(LocalSavesRoot);
                SaveZip.Write(saves, zipPath);
            });
            AutoSaveInfoText.Text = string.Format(Localizer.T("Exported {0}."), SaveZip.LocalName(zipPath));
        }
        catch (Exception ex)
        {
            await LocBox.Show(string.Format(Localizer.T("Export failed: {0}"), ex.Message), "Auto Save", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            _autoSaveBusy = false;
            RebuildAutoSaveList();
        }
    }

    /// <summary>Import: warns, asks for the saves folder itself, asks for a name, then stores it as a local save.</summary>
    internal async void AutoSaveImport_Click(object? sender, RoutedEventArgs e)
    {
        if (_autoSaveBusy) return;

        var proceed = false;
        var choose = Dialogs.NewButton("Choose folder", primary: true);
        choose.IsDefault = true;
        choose.Margin = new Thickness(0, 0, 8, 0);
        var cancel = Dialogs.NewButton("Cancel", primary: false);
        cancel.IsCancel = true;
        var win = Dialogs.NewWindow("Import Save", 460, 190);
        choose.Click += (_, _) => { proceed = true; win.Close(); };
        cancel.Click += (_, _) => win.Close();
        var warning = new TextBlock
        {
            Text = "Do not select a sub-folder or a parent folder of the saves folder. You must select the saves folder itself.",
            FontSize = 13, Foreground = Dialogs.Hex("#FACC15"), TextWrapping = Avalonia.Media.TextWrapping.Wrap
        };
        win.Content = Dialogs.Layout([warning], choose, cancel);
        await Dialogs.ShowAsync(win, this);
        if (!proceed) return;

        var picked = await Dialogs.PickFolderAsync(this, "Choose the saves folder");
        if (string.IsNullOrWhiteSpace(picked)) return;
        var folder = picked.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        if (!string.Equals(Path.GetFileName(folder), "saves", StringComparison.OrdinalIgnoreCase))
        {
            await LocBox.Show("The folder must be named \"saves\". Choose the saves folder itself.", "Auto Save", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var name = (await AskText("Name this save", "Give the save a name:", ""))?.Trim();
        if (string.IsNullOrEmpty(name)) return;
        if (!SaveZip.IsValidName(name))
        {
            await LocBox.Show("The name contains characters that are not allowed in a file name.", "Auto Save", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        var zipPath = SaveZip.LocalPath(LocalSavesRoot, name);
        if (File.Exists(zipPath))
        {
            await LocBox.Show("A save with this name already exists.", "Auto Save", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        _autoSaveBusy = true;
        UpdateAutoSaveButtons();
        try
        {
            await Task.Run(() =>
            {
                Directory.CreateDirectory(LocalSavesRoot);
                SaveZip.Write(folder, zipPath);
            });
            AutoSaveInfoText.Text = string.Format(Localizer.T("Imported {0}."), name);
        }
        catch (Exception ex)
        {
            await LocBox.Show(string.Format(Localizer.T("Import failed: {0}"), ex.Message), "Auto Save", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            _autoSaveBusy = false;
            RebuildAutoSaveList();
        }
    }
}
