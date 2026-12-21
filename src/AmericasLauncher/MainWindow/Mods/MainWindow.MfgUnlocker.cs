// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using System.IO;
using AmericasLauncher.Controls;
using AmericasLauncher.Platform;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Mods page > MFG Unlocker for Nvidia (ported from upstream): Install downloads the MFGUnlocker zip of the newest
/// release, Install old lets the user pick an earlier one. The zip's MFGUnlocker.dll is copied into the mods folder of
/// the chosen runners as winmm.dll. Delete removes only that winmm.dll. Nvidia only.
/// </summary>
public partial class MainWindow
{
    private const string MfgTitle = "MFG Unlocker for Nvidia";
    private const string MfgKeyDarner = "darner";
    private const string MfgKeyVictory = "victory";
    private const string MfgKeyCommunity = "community";
    private static readonly string[] MfgKeys = [MfgKeyDarner, MfgKeyVictory, MfgKeyCommunity];

    private string? _mfgLatestTag;   // null until "Check for updates" (or Install) has read the release
    private string? _mfgLatestUrl;
    private bool _mfgBusy;

    private static string MfgRunnerName(string key) => key switch
    {
        MfgKeyDarner => "Darner",
        MfgKeyVictory => "VIctory Based Runners",
        _ => "Larpcity (Community)"
    };

    private static string MfgModsFolder(string key) => key switch
    {
        MfgKeyDarner => Path.Combine(VictoryHome(), "mods"),
        MfgKeyVictory => Path.Combine(VictoryBasedHome(), "mods"),
        _ => Path.Combine(CnfCommunityFolder, "mods")
    };

    private List<string> MfgInstalledRunners() => MfgKeys.Where(_config.MfgUnlockerInstalled.ContainsKey).ToList();

    private void RefreshMfgPanel()
    {
        if (MfgInstallButton == null) return;
        // A winmm.dll that was deleted by hand is no longer installed.
        foreach (var key in MfgInstalledRunners().Where(k => !File.Exists(Path.Combine(MfgModsFolder(k), MfgUnlocker.FileName))).ToList())
        {
            _config.MfgUnlockerInstalled.Remove(key);
            _configService.Save(_config);
        }
        var installed = MfgInstalledRunners();
        var hasUpdate = _mfgLatestTag != null && installed.Any(k =>
            !string.Equals(_config.MfgUnlockerInstalled[k], _mfgLatestTag, StringComparison.OrdinalIgnoreCase));

        MfgInstallButton.IsEnabled = !_mfgBusy;
        MfgCheckButton.IsEnabled = !_mfgBusy;
        MfgDeleteButton.IsEnabled = !_mfgBusy && installed.Count > 0;

        MfgRunnersText.Text = installed.Count == 0
            ? Localizer.T("Not installed for any runner.")
            : string.Format(Localizer.T("Installed for: {0}"),
                string.Join(", ", installed.Select(k => $"{MfgRunnerName(k)} ({_config.MfgUnlockerInstalled[k]})")));

        MfgStatusText.Text = _mfgBusy ? Localizer.T("Working...")
            : _mfgLatestTag == null ? ""
            : hasUpdate ? string.Format(Localizer.T("Update available: {0}"), _mfgLatestTag)
            : installed.Count == 0 ? string.Format(Localizer.T("Latest version: {0}"), _mfgLatestTag)
            : string.Format(Localizer.T("Up to date ({0})."), _mfgLatestTag);
        MfgStatusText.IsVisible = MfgStatusText.Text.Length > 0;
    }

    /// <summary>Reads the newest release. Returns false (with a message) when it cannot.</summary>
    private async Task<bool> MfgFetchLatestAsync()
    {
        try
        {
            using var resp = await NvidiaHttp.GetAsync(MfgUnlocker.LatestApi);
            resp.EnsureSuccessStatusCode();
            using var doc = System.Text.Json.JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
            var (tag, url) = MfgUnlocker.ReadRelease(doc.RootElement);
            if (tag.Length == 0 || url.Length == 0) throw new InvalidOperationException(Localizer.T("The newest release has no MFGUnlocker zip."));
            _mfgLatestTag = tag;
            _mfgLatestUrl = url;
            return true;
        }
        catch (Exception ex)
        {
            _mfgLatestTag = null;
            _mfgLatestUrl = null;
            await LocBox.Show(string.Format(Localizer.T("Could not read the MFG Unlocker release page: {0}"), ex.Message), MfgTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }
    }

    internal async void MfgCheck_Click(object? sender, RoutedEventArgs e)
    {
        if (_mfgBusy) return;
        _mfgBusy = true;
        RefreshMfgPanel();
        try { await MfgFetchLatestAsync(); }
        finally { _mfgBusy = false; }
        RefreshMfgPanel();
    }

    internal void MfgGitHub_Click(object? sender, RoutedEventArgs e) => Platforms.Current.OpenUrl(MfgUnlocker.Page);

    /// <summary>Deletes only the winmm.dll this mod placed, from the runners it is installed for.</summary>
    internal async void MfgDelete_Click(object? sender, RoutedEventArgs e)
    {
        if (_mfgBusy) return;
        var installed = MfgInstalledRunners();
        if (installed.Count == 0) return;
        if (await LocBox.Show(string.Format(Localizer.T("Delete winmm.dll from: {0}? Other mods are not touched."),
                string.Join(", ", installed.Select(MfgRunnerName))),
                MfgTitle, MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return;
        var errors = new List<string>();
        foreach (var key in installed)
        {
            try
            {
                var dll = Path.Combine(MfgModsFolder(key), MfgUnlocker.FileName);
                if (File.Exists(dll)) File.Delete(dll);
                _config.MfgUnlockerInstalled.Remove(key);
            }
            catch (Exception ex) { errors.Add(MfgRunnerName(key) + ": " + ex.Message); }
        }
        _configService.Save(_config);
        RefreshMfgPanel();
        RefreshModsPage();
        RefreshVictoryModsPage();
        if (errors.Count > 0)
            await LocBox.Show(string.Format(Localizer.T("Could not delete everything: {0}"), string.Join("; ", errors)), MfgTitle, MessageBoxButton.OK, MessageBoxImage.Error);
    }

    /// <summary>Asks which runner(s) to install into. Installed runners start checked. Null when cancelled.</summary>
    private async Task<List<string>?> MfgAskRunners(List<string> preselected)
    {
        var boxes = MfgKeys.Select(key => (Key: key, Box: new CheckBox
        {
            Content = MfgRunnerName(key), IsChecked = preselected.Count == 0 ? key == MfgKeyDarner : preselected.Contains(key),
            Margin = new Thickness(0, 0, 0, 8), FontSize = 13
        })).ToList();
        var ok = Dialogs.NewButton("Install", primary: true);
        ok.IsDefault = true;
        ok.Margin = new Thickness(0, 0, 8, 0);
        var cancel = Dialogs.NewButton("Cancel", primary: false);
        cancel.IsCancel = true;
        var win = Dialogs.NewWindow(MfgTitle, 460, 300);
        var picked = false;
        ok.Click += async (_, _) =>
        {
            if (boxes.All(b => b.Box.IsChecked != true))
            {
                await LocBox.Show(win, "Choose at least one runner.", MfgTitle, MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            picked = true;
            win.Close();
        };
        cancel.Click += (_, _) => win.Close();
        var body = new List<Control> { new TextBlock { Text = "Install MFG Unlocker into:", FontSize = 14, Margin = new Thickness(0, 0, 0, 12) } };
        body.AddRange(boxes.Select(b => (Control)b.Box));
        win.Content = Dialogs.Layout(body, ok, cancel);
        await Dialogs.ShowAsync(win, this);
        return picked ? boxes.Where(b => b.Box.IsChecked == true).Select(b => b.Key).ToList() : null;
    }

    internal void MfgInstallMenu_Click(object? sender, RoutedEventArgs e)
    {
        if (_mfgBusy) return;
        MfgInstallMenu.IsOpen = true;
    }

    /// <summary>Install: downloads the newest MFGUnlocker zip.</summary>
    internal async void MfgInstallLatest_Click(object? sender, RoutedEventArgs e) => await MfgInstallLatestAsync();

    private async Task MfgInstallLatestAsync()
    {
        MfgInstallMenu.IsOpen = false;
        if (_mfgBusy) return;
        if (_mfgLatestTag == null || _mfgLatestUrl == null)
        {
            _mfgBusy = true;
            RefreshMfgPanel();
            try { await MfgFetchLatestAsync(); }
            finally { _mfgBusy = false; }
            RefreshMfgPanel();
            if (_mfgLatestTag == null || _mfgLatestUrl == null) return;
        }
        await MfgInstallAsync(_mfgLatestTag, _mfgLatestUrl);
    }

    /// <summary>Install old: the user picks an earlier release, then the runners, then that release is installed.</summary>
    internal async void MfgInstallOld_Click(object? sender, RoutedEventArgs e)
    {
        MfgInstallMenu.IsOpen = false;
        if (_mfgBusy) return;

        _mfgBusy = true;
        RefreshMfgPanel();
        List<(string Tag, string Url)> releases;
        try
        {
            using var resp = await NvidiaHttp.GetAsync(MfgUnlocker.ReleasesApi);
            resp.EnsureSuccessStatusCode();
            using var doc = System.Text.Json.JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
            releases = MfgUnlocker.ReadReleases(doc.RootElement);
        }
        catch (Exception ex)
        {
            _mfgBusy = false;
            RefreshMfgPanel();
            await LocBox.Show(string.Format(Localizer.T("Could not read the MFG Unlocker releases: {0}"), ex.Message), MfgTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        _mfgBusy = false;
        RefreshMfgPanel();
        if (releases.Count == 0)
        {
            await LocBox.Show("No MFG Unlocker release with a zip was found.", MfgTitle, MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var win = Dialogs.NewWindow("Install an older MFG Unlocker", 520, 560);
        (string Tag, string Url)? picked = null;
        var stack = new StackPanel();
        foreach (var release in releases)
        {
            var button = Dialogs.NewButton(release.Tag + (string.Equals(release.Tag, _mfgLatestTag, StringComparison.OrdinalIgnoreCase) ? "  " + Localizer.T("(newest)") : ""), primary: false);
            button.HorizontalAlignment = HorizontalAlignment.Stretch;
            button.HorizontalContentAlignment = HorizontalAlignment.Left;
            button.Margin = new Thickness(0, 0, 0, 6);
            button.Click += (_, _) => { picked = release; win.Close(); };
            stack.Children.Add(button);
        }
        var close = Dialogs.NewButton("Close", primary: false);
        close.IsCancel = true;
        close.Click += (_, _) => win.Close();
        var scroll = new ScrollViewer { Content = stack, Height = 410, VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto };
        win.Content = Dialogs.Layout([new TextBlock { Text = "Choose an MFG Unlocker version to download:", FontSize = 14, Margin = new Thickness(0, 0, 0, 10) }, scroll], close);
        await Dialogs.ShowAsync(win, this);
        if (picked is { } chosen) await MfgInstallAsync(chosen.Tag, chosen.Url);
    }

    /// <summary>Downloads one release's zip, takes its MFGUnlocker.dll as winmm.dll, and copies it into each chosen runner.</summary>
    private async Task MfgInstallAsync(string tag, string url)
    {
        var chosen = await MfgAskRunners(MfgInstalledRunners());
        if (chosen == null || chosen.Count == 0) return;
        // Its own folder that only this user can open (the temp folder is shared on Linux).
        var temp = Directory.CreateTempSubdirectory("AmericasLauncher-mfg-").FullName;
        var zipPath = Path.Combine(temp, "MFGUnlocker.zip");
        var dllPath = Path.Combine(temp, MfgUnlocker.DllInZip);

        _mfgBusy = true;
        RefreshMfgPanel();
        var errors = new List<string>();
        try
        {
            using (var resp = await NvidiaHttp.GetAsync(url, System.Net.Http.HttpCompletionOption.ResponseHeadersRead))
            {
                resp.EnsureSuccessStatusCode();
                await using var fs = File.Create(zipPath);
                await resp.Content.CopyToAsync(fs);
            }
            await Task.Run(() => MfgUnlocker.ExtractDll(zipPath, dllPath));
            foreach (var key in chosen)
            {
                try
                {
                    var mods = MfgModsFolder(key);
                    Directory.CreateDirectory(mods);
                    File.Copy(dllPath, Path.Combine(mods, MfgUnlocker.FileName), overwrite: true);
                    _config.MfgUnlockerInstalled[key] = tag;
                }
                catch (Exception ex) { errors.Add(MfgRunnerName(key) + ": " + ex.Message); }
            }
            _configService.Save(_config);
        }
        catch (Exception ex)
        {
            errors.Add(ex.Message);
        }
        finally
        {
            _mfgBusy = false;
            try { Directory.Delete(temp, recursive: true); } catch { /* a temp folder */ }
        }
        RefreshMfgPanel();
        RefreshModsPage();
        RefreshVictoryModsPage();
        if (errors.Count > 0)
            await LocBox.Show(string.Format(Localizer.T("Could not install MFG Unlocker: {0}"), string.Join("; ", errors)), MfgTitle, MessageBoxButton.OK, MessageBoxImage.Error);
    }
}
