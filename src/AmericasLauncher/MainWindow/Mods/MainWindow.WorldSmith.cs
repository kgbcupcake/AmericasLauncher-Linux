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
/// Mods page > World Smith Trainer VI (ported from upstream): Install downloads worldsmith.dll from the newest release
/// of its git.gtahub.st repository, Install old lets the user pick an earlier one. The dll is copied into the mods
/// folder of the chosen runners. Update replaces the old worldsmith.dll. Delete removes only that dll.
/// </summary>
public partial class MainWindow
{
    private const string WorldSmithApi = "https://git.gtahub.st/api/v1/repos/WorldSmith/WorldSmithTrainerVI/releases/latest";
    private const string WorldSmithReleasesApi = "https://git.gtahub.st/api/v1/repos/WorldSmith/WorldSmithTrainerVI/releases?limit=30";
    private const string WorldSmithPage = "https://git.gtahub.st/WorldSmith/WorldSmithTrainerVI";
    private const string WorldSmithFile = "worldsmith.dll";
    private const string WsTitle = "World Smith Trainer VI";
    private const string WsKeyDarner = "darner";
    private const string WsKeyVictory = "victory";
    private const string WsKeyCommunity = "community";
    private const string WsKeyVodka = "vodka";
    private const string WsKeyVodkaRdna = "vodka-rdna";
    private const string WsKeyBogdy = "victory-bogdy";   // upstream v3.4.8
    private const string WsKeyLmb = "lmb";
    private static readonly string[] WsKeys = [WsKeyDarner, WsKeyVictory, WsKeyBogdy, WsKeyVodka, WsKeyVodkaRdna, WsKeyCommunity, WsKeyLmb];

    private string? _wsLatestTag;   // null until "Check for updates" (or Install) has read the release
    private string? _wsLatestUrl;
    private bool _wsBusy;

    private static string WsRunnerName(string key) => key switch
    {
        WsKeyDarner => "Darner",
        WsKeyVictory => "VIctory Based Runners",
        WsKeyVodka => "VODKA",
        WsKeyVodkaRdna => "Vodka-RDNA",
        WsKeyBogdy => "VIctory - Bogdy",
        WsKeyLmb => "Larp More Better",
        _ => "Larpcity (Community)"
    };

    private static string WsModsFolder(string key) => key switch
    {
        WsKeyDarner => Path.Combine(VictoryHome(), "mods"),
        WsKeyVictory => Path.Combine(VictoryBasedHome(), "mods"),
        // upstream v3.4.5: each VODKA-family runner's own mods folder
        WsKeyVodka => Path.Combine(CnfVodkaFolder, "mods"),
        WsKeyVodkaRdna => Path.Combine(CnfVodkaRdnaFolder, "mods"),
        WsKeyBogdy => Path.Combine(BogdyPackage.Root, "mods"),
        WsKeyLmb => Path.Combine(CnfLmbFolder, "mods"),
        _ => Path.Combine(CnfCommunityFolder, "mods")
    };


    /// <summary>The tag and worldsmith.dll URL of one release. The URL is empty when the release has no such file.</summary>
    private static (string Tag, string Url) WorldSmithReadRelease(System.Text.Json.JsonElement release)
    {
        var tag = JsonText(release, "tag_name");
        if (release.ValueKind == System.Text.Json.JsonValueKind.Object && release.TryGetProperty("assets", out var assets) && assets.ValueKind == System.Text.Json.JsonValueKind.Array)
            foreach (var asset in assets.EnumerateArray())
                if (string.Equals(JsonText(asset, "name"), WorldSmithFile, StringComparison.OrdinalIgnoreCase))
                    return (tag, JsonText(asset, "browser_download_url"));
        return (tag, "");
    }

    private static List<(string Tag, string Url)> WorldSmithReadReleases(System.Text.Json.JsonElement releases)
    {
        var list = new List<(string Tag, string Url)>();
        if (releases.ValueKind != System.Text.Json.JsonValueKind.Array) return list;
        foreach (var release in releases.EnumerateArray())
        {
            var (tag, url) = WorldSmithReadRelease(release);
            if (tag.Length > 0 && url.Length > 0) list.Add((tag, url));
        }
        return list;
    }

    private List<string> WsInstalledRunners() => WsKeys.Where(_config.WorldSmithInstalled.ContainsKey).ToList();

    private void RefreshWsPanel()
    {
        if (WsInstallButton == null) return;
        // A worldsmith.dll that was deleted by hand is no longer installed.
        foreach (var key in WsInstalledRunners().Where(k => !File.Exists(Path.Combine(WsModsFolder(k), WorldSmithFile))).ToList())
        {
            _config.WorldSmithInstalled.Remove(key);
            _configService.Save(_config);
        }
        var installed = WsInstalledRunners();
        var hasUpdate = _wsLatestTag != null && installed.Any(k =>
            !string.Equals(_config.WorldSmithInstalled[k], _wsLatestTag, StringComparison.OrdinalIgnoreCase));

        WsInstallButton.IsEnabled = !_wsBusy;
        WsCheckButton.IsEnabled = !_wsBusy;
        WsDeleteButton.IsEnabled = !_wsBusy && installed.Count > 0;

        WsRunnersText.Text = installed.Count == 0
            ? Localizer.T("Not installed for any runner.")
            : string.Format(Localizer.T("Installed for: {0}"),
                string.Join(", ", installed.Select(k => $"{WsRunnerName(k)} ({_config.WorldSmithInstalled[k]})")));

        WsStatusText.Text = _wsBusy ? Localizer.T("Working...")
            : _wsLatestTag == null ? ""
            : hasUpdate ? string.Format(Localizer.T("Update available: {0}"), _wsLatestTag)
            : installed.Count == 0 ? string.Format(Localizer.T("Latest version: {0}"), _wsLatestTag)
            : string.Format(Localizer.T("Up to date ({0})."), _wsLatestTag);
        WsStatusText.IsVisible = WsStatusText.Text.Length > 0;
    }

    /// <summary>Reads the newest release. Returns false (with a message) when it cannot.</summary>
    private async Task<bool> WsFetchLatestAsync()
    {
        try
        {
            using var resp = await NvidiaHttp.GetAsync(WorldSmithApi);
            resp.EnsureSuccessStatusCode();
            using var doc = System.Text.Json.JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
            var (tag, url) = WorldSmithReadRelease(doc.RootElement);
            if (tag.Length == 0 || url.Length == 0) throw new InvalidOperationException(Localizer.T("The newest release has no worldsmith.dll."));
            _wsLatestTag = tag;
            _wsLatestUrl = url;
            return true;
        }
        catch (Exception ex)
        {
            _wsLatestTag = null;
            _wsLatestUrl = null;
            await LocBox.Show(string.Format(Localizer.T("Could not read the World Smith Trainer VI release page: {0}"), ex.Message), WsTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }
    }

    internal async void WsCheck_Click(object? sender, RoutedEventArgs e)
    {
        if (_wsBusy) return;
        _wsBusy = true;
        RefreshWsPanel();
        try { await WsFetchLatestAsync(); }
        finally { _wsBusy = false; }
        RefreshWsPanel();
    }

    internal void WsGitHub_Click(object? sender, RoutedEventArgs e) => Platforms.Current.OpenUrl(WorldSmithPage);

    /// <summary>Deletes only the worldsmith.dll this mod placed, from the runners it is installed for.</summary>
    internal async void WsDelete_Click(object? sender, RoutedEventArgs e)
    {
        if (_wsBusy) return;
        var installed = WsInstalledRunners();
        if (installed.Count == 0) return;
        if (await LocBox.Show(string.Format(Localizer.T("Delete worldsmith.dll from: {0}? Other mods are not touched."),
                string.Join(", ", installed.Select(WsRunnerName))),
                WsTitle, MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return;
        var errors = new List<string>();
        foreach (var key in installed)
        {
            try
            {
                var dll = Path.Combine(WsModsFolder(key), WorldSmithFile);
                if (File.Exists(dll)) File.Delete(dll);
                _config.WorldSmithInstalled.Remove(key);
            }
            catch (Exception ex) { errors.Add(WsRunnerName(key) + ": " + ex.Message); }
        }
        _configService.Save(_config);
        RefreshWsPanel();
        RefreshModsPage();
        RefreshVictoryModsPage();
        if (errors.Count > 0)
            await LocBox.Show(string.Format(Localizer.T("Could not delete everything: {0}"), string.Join("; ", errors)), WsTitle, MessageBoxButton.OK, MessageBoxImage.Error);
    }

    /// <summary>Asks which runner(s) to install into. Installed runners start checked. Null when cancelled.</summary>
    private async Task<List<string>?> WsAskRunners(List<string> preselected)
    {
        var available = WsKeys.Where(key => key switch
        {
            WsKeyLmb => File.Exists(CnfExeFor(CnfRunner.Lmb)),
            WsKeyCommunity => File.Exists(CnfExeFor(CnfRunner.Community)),
            WsKeyVodka => File.Exists(CnfExeFor(CnfRunner.Vodka)),
            WsKeyVodkaRdna => File.Exists(CnfExeFor(CnfRunner.VodkaRdna)),
            WsKeyBogdy => File.Exists(BogdyPackage.ExePath),
            WsKeyDarner => File.Exists(Path.Combine(_config.NvidiaFolder, "darner.exe")),
            _ => _profiles.Any(p => !p.IsPageRunner && RunnerInstalled(p) &&
                Path.GetFileName(RunnerService.ExePath(p)).Equals("victory.exe", StringComparison.OrdinalIgnoreCase))
        }).ToList();
        if (available.Count == 0)
        {
            await LocBox.Show("No supported runner is installed. Install a runner first.", WsTitle, MessageBoxButton.OK, MessageBoxImage.Information);
            return null;
        }
        var boxes = available.Select(key => (Key: key, Box: new CheckBox
        {
            Content = WsRunnerName(key), IsChecked = preselected.Count == 0 ? key == WsKeyDarner : preselected.Contains(key),
            Margin = new Thickness(0, 0, 0, 8), FontSize = 13
        })).ToList();
        var ok = Dialogs.NewButton("Install", primary: true);
        ok.IsDefault = true;
        ok.Margin = new Thickness(0, 0, 8, 0);
        var cancel = Dialogs.NewButton("Cancel", primary: false);
        cancel.IsCancel = true;
        var win = Dialogs.NewWindow(WsTitle, 460, 370);
        var picked = false;
        ok.Click += async (_, _) =>
        {
            if (boxes.All(b => b.Box.IsChecked != true))
            {
                await LocBox.Show(win, "Choose at least one runner.", WsTitle, MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            picked = true;
            win.Close();
        };
        cancel.Click += (_, _) => win.Close();
        var body = new List<Control> { new TextBlock { Text = "Install worldsmith.dll into:", FontSize = 14, Margin = new Thickness(0, 0, 0, 12) } };
        body.AddRange(boxes.Select(b => (Control)b.Box));
        win.Content = Dialogs.Layout(body, ok, cancel);
        await Dialogs.ShowAsync(win, this);
        return picked ? boxes.Where(b => b.Box.IsChecked == true).Select(b => b.Key).ToList() : null;
    }

    internal void WsInstallMenu_Click(object? sender, RoutedEventArgs e)
    {
        if (_wsBusy) return;
        WsInstallMenu.IsOpen = true;
    }

    /// <summary>Install: downloads the newest worldsmith.dll.</summary>
    internal async void WsInstallLatest_Click(object? sender, RoutedEventArgs e) => await WsInstallLatestAsync();

    private async Task WsInstallLatestAsync()
    {
        WsInstallMenu.IsOpen = false;
        if (_wsBusy) return;
        if (_wsLatestTag == null || _wsLatestUrl == null)
        {
            _wsBusy = true;
            RefreshWsPanel();
            try { await WsFetchLatestAsync(); }
            finally { _wsBusy = false; }
            RefreshWsPanel();
            if (_wsLatestTag == null || _wsLatestUrl == null) return;
        }
        await WsInstallAsync(_wsLatestTag, _wsLatestUrl);
    }

    /// <summary>Install old: the user picks an earlier release, then the runners, then that release is installed.</summary>
    internal async void WsInstallOld_Click(object? sender, RoutedEventArgs e)
    {
        WsInstallMenu.IsOpen = false;
        if (_wsBusy) return;

        _wsBusy = true;
        RefreshWsPanel();
        List<(string Tag, string Url)> releases;
        try
        {
            using var resp = await NvidiaHttp.GetAsync(WorldSmithReleasesApi);
            resp.EnsureSuccessStatusCode();
            using var doc = System.Text.Json.JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
            releases = WorldSmithReadReleases(doc.RootElement);
        }
        catch (Exception ex)
        {
            _wsBusy = false;
            RefreshWsPanel();
            await LocBox.Show(string.Format(Localizer.T("Could not read the World Smith Trainer VI releases: {0}"), ex.Message), WsTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        _wsBusy = false;
        RefreshWsPanel();
        if (releases.Count == 0)
        {
            await LocBox.Show("No World Smith Trainer VI release with a worldsmith.dll was found.", WsTitle, MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var win = Dialogs.NewWindow("Install an older World Smith Trainer VI", 520, 560);
        (string Tag, string Url)? picked = null;
        var stack = new StackPanel();
        foreach (var release in releases)
        {
            var button = Dialogs.NewButton(release.Tag + (string.Equals(release.Tag, _wsLatestTag, StringComparison.OrdinalIgnoreCase) ? "  " + Localizer.T("(newest)") : ""), primary: false);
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
        win.Content = Dialogs.Layout([new TextBlock { Text = "Choose a World Smith Trainer VI version to download:", FontSize = 14, Margin = new Thickness(0, 0, 0, 10) }, scroll], close);
        await Dialogs.ShowAsync(win, this);
        if (picked is { } chosen) await WsInstallAsync(chosen.Tag, chosen.Url);
    }

    /// <summary>Downloads one release's worldsmith.dll and copies it into each chosen runner.</summary>
    /// <summary>Installs a release for <paramref name="runners"/>, or for the runners the player picks when none are given.</summary>
    private async Task WsInstallAsync(string tag, string url, List<string>? runners = null)
    {
        var chosen = runners ?? await WsAskRunners(WsInstalledRunners());
        if (chosen == null || chosen.Count == 0) return;
        // Its own folder that only this user can open (the temp folder is shared on Linux).
        var temp = Directory.CreateTempSubdirectory("AmericasLauncher-worldsmith-").FullName;
        var dllPath = Path.Combine(temp, WorldSmithFile);

        _wsBusy = true;
        RefreshWsPanel();
        var errors = new List<string>();
        try
        {
            using (var resp = await NvidiaHttp.GetAsync(url, System.Net.Http.HttpCompletionOption.ResponseHeadersRead))
            {
                resp.EnsureSuccessStatusCode();
                await using var fs = File.Create(dllPath);
                await resp.Content.CopyToAsync(fs);
            }
            foreach (var key in chosen)
            {
                try
                {
                    // Update: the old worldsmith.dll goes first, then the new one is placed.
                    var mods = WsModsFolder(key);
                    Directory.CreateDirectory(mods);
                    var target = Path.Combine(mods, WorldSmithFile);
                    if (File.Exists(target)) File.Delete(target);
                    File.Copy(dllPath, target, overwrite: true);
                    _config.WorldSmithInstalled[key] = tag;
                }
                catch (Exception ex) { errors.Add(WsRunnerName(key) + ": " + ex.Message); }
            }
            _configService.Save(_config);
        }
        catch (Exception ex)
        {
            errors.Add(ex.Message);
        }
        finally
        {
            _wsBusy = false;
            try { Directory.Delete(temp, recursive: true); } catch { /* a temp folder */ }
        }
        RefreshWsPanel();
        RefreshModsPage();
        RefreshVictoryModsPage();
        if (errors.Count > 0)
            await LocBox.Show(string.Format(Localizer.T("Could not install World Smith Trainer VI: {0}"), string.Join("; ", errors)), WsTitle, MessageBoxButton.OK, MessageBoxImage.Error);
    }
}
