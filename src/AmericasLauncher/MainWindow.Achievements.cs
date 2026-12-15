// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using System.IO;
using AmericasLauncher.Controls;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Mods Installer: SumoNoir Achievements (Sumo1433/SumoNoir-Achievements), ported from upstream. The release's
/// Achievements.dll goes into the mods folder of each chosen runner, the same way as World Smith Trainer VI. The card is
/// built in code (ModsExtraPanel of the Mods page) the first time the page is shown.
/// </summary>
public partial class MainWindow
{
    private const string AchievementsApi = "https://api.github.com/repos/Sumo1433/SumoNoir-Achievements/releases/latest";
    private const string AchievementsReleasesApi = "https://api.github.com/repos/Sumo1433/SumoNoir-Achievements/releases?per_page=30";
    private const string AchievementsPage = "https://github.com/Sumo1433/SumoNoir-Achievements";
    private const string AchievementsFile = "Achievements.dll";
    private const string AchTitle = "SumoNoir Achievements";

    private const string AchKeyVodka = "Vodka";
    private const string AchKeyVodkaRdna = "Vodka-RDNA";
    private const string AchKeyCommunity = "Community";
    private const string AchKeyMiniXs = "MiniXS";
    private static readonly string[] AchKeys = [AchKeyVodka, AchKeyVodkaRdna, AchKeyCommunity, AchKeyMiniXs];

    private string? _achLatestTag;   // null until "Check for updates" (or Install) has read the release
    private string? _achLatestUrl;
    private bool _achBusy;
    private Button? _achInstallButton, _achCheckButton, _achDeleteButton;
    private TextBlock? _achStatusText, _achRunnersText;

    private static string AchievementsRunnerName(string key) => key switch
    {
        AchKeyVodka => "VODKA",
        AchKeyVodkaRdna => "Vodka-RDNA",
        AchKeyCommunity => "Larpcity (Community)",
        _ => "MiniXS"
    };

    private static string AchievementsModsFolder(string key) => key switch
    {
        AchKeyVodka => Path.Combine(CnfVodkaFolder, "mods"),
        AchKeyVodkaRdna => Path.Combine(CnfVodkaRdnaFolder, "mods"),
        AchKeyCommunity => Path.Combine(CnfCommunityFolder, "mods"),
        _ => Path.Combine(CnfMiniXsFolder, "mods")
    };

    private List<string> AchievementsInstalledRunners() => AchKeys.Where(_config.AchievementsInstalled.ContainsKey).ToList();

    /// <summary>Builds the card once; later calls only refresh it.</summary>
    private void EnsureAchievementsCard()
    {
        if (ModsExtraPanel == null) return;
        if (_achInstallButton == null)
        {
            var stack = new StackPanel();
            stack.Children.Add(new TextBlock { Text = AchTitle, FontSize = 14, FontWeight = Avalonia.Media.FontWeight.Bold, Foreground = Hex("#F8FAFC") });
            stack.Children.Add(new TextBlock
            {
                Text = "Achievements for the game, written by LarpCity. Install puts Achievements.dll into the mods folder of the runners you pick; update replaces the old one. Delete removes only that file; your progress and settings are kept.",
                FontSize = 12, Foreground = Hex("#94A3B8"), TextWrapping = Avalonia.Media.TextWrapping.Wrap, Margin = new Thickness(0, 4, 0, 10)
            });
            var row = new WrapPanel();
            _achInstallButton = new Button { Content = "Install ▾", Theme = Dialogs.Theme("PatriotBlueButton"), Margin = new Thickness(0, 0, 10, 0) };
            var menu = new Avalonia.Controls.Primitives.Popup { PlacementTarget = _achInstallButton, Placement = Avalonia.Controls.PlacementMode.Bottom, IsLightDismissEnabled = true };
            var install = new Button { Content = "Install", Theme = Dialogs.Theme("SecondaryButton"), Margin = new Thickness(0, 0, 0, 6) };
            var old = new Button { Content = "Install old", Theme = Dialogs.Theme("SecondaryButton") };
            ToolTip.SetTip(install, "Downloads the newest release.");
            ToolTip.SetTip(old, "Pick any release.");
            var menuStack = new StackPanel { MinWidth = 170 };
            menuStack.Children.Add(install);
            menuStack.Children.Add(old);
            menu.Child = new Border
            {
                Background = Hex("#1A2030"), BorderBrush = Hex("#2E3A52"), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(10),
                Padding = new Thickness(8), Margin = new Thickness(0, 4, 0, 0), Child = menuStack
            };
            _achInstallButton.Click += (_, _) => { if (!_achBusy) menu.IsOpen = true; };
            install.Click += async (_, _) => { menu.IsOpen = false; await AchievementsInstallLatestAsync(); };
            old.Click += async (_, _) => { menu.IsOpen = false; await AchievementsInstallOldAsync(); };
            _achCheckButton = new Button { Content = "Check for updates", Theme = Dialogs.Theme("SecondaryButton"), Margin = new Thickness(0, 0, 10, 0) };
            _achCheckButton.Click += async (_, _) => await AchievementsCheckAsync();
            var github = new Button { Content = "GitHub", Theme = Dialogs.Theme("SecondaryButton"), Margin = new Thickness(0, 0, 10, 0) };
            github.Click += (_, _) => ExternalLink.Open(AchievementsPage);
            _achDeleteButton = new Button { Content = "Delete", Theme = Dialogs.Theme("SecondaryButton") };
            _achDeleteButton.Click += async (_, _) => await AchievementsDeleteAsync();
            row.Children.Add(_achInstallButton);
            row.Children.Add(menu);
            row.Children.Add(_achCheckButton);
            row.Children.Add(github);
            row.Children.Add(_achDeleteButton);
            stack.Children.Add(row);
            _achStatusText = new TextBlock { FontSize = 12, Foreground = Hex("#94A3B8"), TextWrapping = Avalonia.Media.TextWrapping.Wrap, Margin = new Thickness(0, 10, 0, 0) };
            _achRunnersText = new TextBlock { FontSize = 12, Foreground = Hex("#E2E8F0"), TextWrapping = Avalonia.Media.TextWrapping.Wrap, Margin = new Thickness(0, 8, 0, 0) };
            stack.Children.Add(_achStatusText);
            stack.Children.Add(_achRunnersText);
            ModsExtraPanel.Children.Add(new Border
            {
                Background = Hex("#E0212838"), BorderBrush = Hex("#2E3A52"), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12),
                Padding = new Thickness(20, 16), Margin = new Thickness(0, 0, 0, 16), Child = stack
            });
        }
        RefreshAchievementsPanel();
    }

    private void RefreshAchievementsPanel()
    {
        if (_achInstallButton == null) return;
        // An Achievements.dll that was deleted by hand is no longer installed.
        foreach (var key in AchievementsInstalledRunners().Where(k => !File.Exists(Path.Combine(AchievementsModsFolder(k), AchievementsFile))).ToList())
            _config.AchievementsInstalled.Remove(key);
        var installed = AchievementsInstalledRunners();
        var hasUpdate = _achLatestTag != null && installed.Any(k =>
            !string.Equals(_config.AchievementsInstalled[k], _achLatestTag, StringComparison.OrdinalIgnoreCase));

        _achInstallButton.IsEnabled = !_achBusy;
        _achCheckButton!.IsEnabled = !_achBusy;
        _achDeleteButton!.IsEnabled = !_achBusy && installed.Count > 0;
        _achRunnersText!.Text = installed.Count == 0
            ? Localizer.T("Not installed for any runner.")
            : string.Format(Localizer.T("Installed for: {0}"),
                string.Join(", ", installed.Select(k => $"{AchievementsRunnerName(k)} ({_config.AchievementsInstalled[k]})")));
        _achStatusText!.Text = _achBusy ? Localizer.T("Working...")
            : _achLatestTag == null ? ""
            : hasUpdate ? string.Format(Localizer.T("Update available: {0}"), _achLatestTag)
            : installed.Count == 0 ? string.Format(Localizer.T("Latest version: {0}"), _achLatestTag)
            : string.Format(Localizer.T("Up to date ({0})."), _achLatestTag);
        _achStatusText.IsVisible = _achStatusText.Text.Length > 0;
    }

    /// <summary>Reads the tag and the Achievements.dll download URL of one release. The URL is empty when the release has no dll.</summary>
    private static (string Tag, string Url) AchievementsReadRelease(System.Text.Json.JsonElement release)
    {
        var tag = JsonText(release, "tag_name");
        if (release.ValueKind == System.Text.Json.JsonValueKind.Object && release.TryGetProperty("assets", out var assets) && assets.ValueKind == System.Text.Json.JsonValueKind.Array)
            foreach (var asset in assets.EnumerateArray())
                if (string.Equals(JsonText(asset, "name"), AchievementsFile, StringComparison.OrdinalIgnoreCase))
                    return (tag, JsonText(asset, "browser_download_url"));
        return (tag, "");
    }

    /// <summary>Reads the newest release. Returns false (with a message) when it cannot.</summary>
    private async Task<bool> AchievementsFetchLatestAsync()
    {
        try
        {
            var (tag, url) = AchievementsReadRelease(await GetJsonAsync(AchievementsApi));
            if (tag.Length == 0 || url.Length == 0) throw new InvalidOperationException("the newest release has no Achievements.dll.");
            _achLatestTag = tag;
            _achLatestUrl = url;
            return true;
        }
        catch (Exception ex)
        {
            _achLatestTag = null;
            _achLatestUrl = null;
            await LocBox.Show("Could not read the SumoNoir Achievements release page: " + ex.Message, AchTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }
    }

    private async Task AchievementsCheckAsync()
    {
        if (_achBusy) return;
        _achBusy = true;
        RefreshAchievementsPanel();
        try { await AchievementsFetchLatestAsync(); }
        finally { _achBusy = false; }
        RefreshAchievementsPanel();
    }

    /// <summary>Deletes only Achievements.dll from the runners it is installed for.</summary>
    private async Task AchievementsDeleteAsync()
    {
        if (_achBusy) return;
        var installed = AchievementsInstalledRunners();
        if (installed.Count == 0) return;
        if (await LocBox.Show("Delete Achievements.dll from: " + string.Join(", ", installed.Select(AchievementsRunnerName)) + "? Other mods are not touched. Your progress and settings are kept.",
                AchTitle, MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return;
        var errors = new List<string>();
        foreach (var key in installed)
        {
            try
            {
                ModPackage.Delete(AchievementsModsFolder(key), AchievementsFile);
                _config.AchievementsInstalled.Remove(key);
            }
            catch (Exception ex) { errors.Add(AchievementsRunnerName(key) + ": " + ex.Message); }
        }
        _configService.Save(_config);
        RefreshAchievementsPanel();
        if (errors.Count > 0)
            await LocBox.Show("Could not delete everything: " + string.Join("; ", errors), AchTitle, MessageBoxButton.OK, MessageBoxImage.Error);
    }

    /// <summary>Asks which runner(s) to install into. Installed runners start checked. Null when cancelled.</summary>
    private async Task<List<string>?> AchievementsAskRunnersAsync(List<string> preselected)
    {
        var boxes = AchKeys.Select(k => (Key: k, Box: new CheckBox
        {
            Content = AchievementsRunnerName(k), IsChecked = preselected.Contains(k),
            Margin = new Thickness(0, 0, 0, 8), FontSize = 13, Foreground = Hex("#E2E8F0")
        })).ToList();
        var ok = new Button { Content = "Install", Theme = Dialogs.Theme("PatriotBlueButton"), Padding = new Thickness(18, 8), IsDefault = true };
        var cancel = new Button { Content = "Cancel", Theme = Dialogs.Theme("SecondaryButton"), Padding = new Thickness(18, 8), IsCancel = true };
        var win = NewDialog(AchTitle, 460, 0);
        var picked = false;
        ok.Click += async (_, _) =>
        {
            if (boxes.All(b => b.Box.IsChecked != true))
            {
                await LocBox.Show(win, "Choose at least one runner.", AchTitle, MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            picked = true;
            win.Close();
        };
        var body = new List<Control> { Txt("Install Achievements.dll into:", 14, "#F8FAFC") };
        body.AddRange(boxes.Select(b => (Control)b.Box));
        win.Content = DialogLayout(body, ok, cancel);
        await Dialogs.ShowAsync(win, this);
        return picked ? boxes.Where(b => b.Box.IsChecked == true).Select(b => b.Key).ToList() : null;
    }

    /// <summary>Install: downloads the newest Achievements.dll.</summary>
    private async Task AchievementsInstallLatestAsync()
    {
        if (_achBusy) return;
        if (_achLatestTag == null || _achLatestUrl == null)
        {
            _achBusy = true;
            RefreshAchievementsPanel();
            try { await AchievementsFetchLatestAsync(); }
            finally { _achBusy = false; }
            RefreshAchievementsPanel();
            if (_achLatestTag == null || _achLatestUrl == null) return;
        }
        await AchievementsInstallAsync(_achLatestTag!, _achLatestUrl!);
    }

    /// <summary>Install old: the user picks an earlier release, then the runners, then that release's dll is downloaded.</summary>
    private async Task AchievementsInstallOldAsync()
    {
        if (_achBusy) return;
        _achBusy = true;
        RefreshAchievementsPanel();
        var releases = new List<(string Tag, string Url)>();
        try
        {
            var all = await GetJsonAsync(AchievementsReleasesApi);
            if (all.ValueKind == System.Text.Json.JsonValueKind.Array)
                foreach (var release in all.EnumerateArray())
                {
                    var (tag, url) = AchievementsReadRelease(release);
                    if (tag.Length > 0 && url.Length > 0) releases.Add((tag, url));
                }
        }
        catch (Exception ex)
        {
            await LocBox.Show("Could not read the SumoNoir Achievements releases: " + ex.Message, AchTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        finally
        {
            _achBusy = false;
            RefreshAchievementsPanel();
        }
        if (releases.Count == 0)
        {
            await LocBox.Show("No SumoNoir Achievements release with an Achievements.dll was found.", AchTitle, MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var win = NewDialog("Install an older SumoNoir Achievements", 520, 560);
        string? pickedTag = null, pickedUrl = null;
        var list = new StackPanel();
        foreach (var (tag, url) in releases)
        {
            var button = new Button
            {
                Content = tag + (string.Equals(tag, _achLatestTag, StringComparison.OrdinalIgnoreCase) ? "  (newest)" : ""),
                Theme = Dialogs.Theme("SecondaryButton"), HorizontalContentAlignment = HorizontalAlignment.Left,
                Padding = new Thickness(14, 8), Margin = new Thickness(0, 0, 0, 6)
            };
            button.Click += (_, _) => { pickedTag = tag; pickedUrl = url; win.Close(); };
            list.Children.Add(button);
        }
        var close = new Button { Content = "Close", Theme = Dialogs.Theme("SecondaryButton"), Padding = new Thickness(18, 8), IsCancel = true };
        win.Content = DialogLayout(new Control[]
        {
            Txt("Choose a SumoNoir Achievements version to download:", 14, "#F8FAFC"),
            new ScrollViewer { Content = list, Height = 410, VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto }
        }, close);
        await Dialogs.ShowAsync(win, this);
        if (pickedTag == null || pickedUrl == null) return;
        await AchievementsInstallAsync(pickedTag, pickedUrl);
    }

    /// <summary>Asks the runners, then downloads one release's Achievements.dll and copies it into each chosen runner.</summary>
    private async Task AchievementsInstallAsync(string tag, string url)
    {
        var chosen = await AchievementsAskRunnersAsync(AchievementsInstalledRunners());
        if (chosen == null || chosen.Count == 0) return;

        _achBusy = true;
        RefreshAchievementsPanel();
        var errors = new List<string>();
        try
        {
            using var dll = await ModPackage.DownloadAsync(NvidiaHttp, url);
            foreach (var key in chosen)
            {
                var folder = AchievementsModsFolder(key);
                try
                {
                    ModPackage.Install(dll, folder, AchievementsFile, folder);
                    _config.AchievementsInstalled[key] = tag;
                }
                catch (Exception ex) { errors.Add(AchievementsRunnerName(key) + ": " + ex.Message); }
            }
            _configService.Save(_config);
        }
        catch (Exception ex)
        {
            errors.Add(ex.Message);
        }
        finally { _achBusy = false; }
        RefreshAchievementsPanel();
        if (errors.Count > 0)
            await LocBox.Show("Could not install SumoNoir Achievements: " + string.Join("; ", errors), AchTitle, MessageBoxButton.OK, MessageBoxImage.Error);
    }
}
