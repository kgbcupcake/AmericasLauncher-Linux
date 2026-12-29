// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using System.IO;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Runners page: adding repository runners, removing runners, and restoring built-in ones.
/// Removing a runner leaves its downloaded files on disk.
/// </summary>
public partial class MainWindow
{
    /// <summary>Darner is one of the runners shown (not removed on the Runners page).</summary>
    private bool _darnerShown;

    private bool IsRunnerHidden(RunnerProfile p) =>
        p.IsCustom ? !IsCustomSlotUsed(p.Id) : _config.HiddenRunnerIds.Contains(p.Id, StringComparer.OrdinalIgnoreCase);

    /// <summary>A custom runner is shown once it was added or got a repository URL.</summary>
    private bool IsCustomSlotUsed(string id) =>
        _config.AddedCustomRunners.Contains(id, StringComparer.OrdinalIgnoreCase) || !string.IsNullOrWhiteSpace(CustomUrl(id));

    /// <summary>Builds the Launch list and the Runners page sections again from the config. Keeps the selection when it can.</summary>
    private void RefreshRunnerLists()
    {
        var selectedId = Selected?.Id ?? _config.SelectedRunnerId;
        var visible = _profiles.Where(p => !IsRunnerHidden(p)).ToList();

        _launchProfiles.Clear();
        _launchProfiles.AddRange(visible.Where(p => !IsNvidiaProfile(p)));
        RunnerBox.ItemsSource = null;
        RunnerBox.ItemsSource = _launchProfiles;
        RunnerBox.SelectedItem = _launchProfiles.FirstOrDefault(p => p.Id == selectedId) ?? _launchProfiles.FirstOrDefault();
        RenderPortwatchRunnerCards();

        var nvidiaShown = visible.Any(IsNvidiaProfile);
        _darnerShown = nvidiaShown;
        // No Darner entry in the sidebar: its page opens from its card on Launch (and the page's own links).
        NvidiaNavButton.IsVisible = false;
        if (!nvidiaShown && NvidiaNavButton.IsChecked == true) RunnersNavButton.IsChecked = true;   // its page was open

        RenderRunnersDirectory();
    }

    internal void RunnersSearchChanged() => RenderRunnersDirectory();

    internal void OpenLaunchFromRunners() => LaunchNavButton.IsChecked = true;

    private void RenderRunnersDirectory()
    {
        if (RunnersView is not { } page) return;
        var query = (page.RunnersSearchBox.Text ?? "").Trim();
        bool Matches(RunnerProfile p) => query.Length == 0 || p.Name.Contains(query, StringComparison.OrdinalIgnoreCase)
            || p.RepoLabel.Contains(query, StringComparison.OrdinalIgnoreCase);
        var visible = _profiles.Where(p => !IsRunnerHidden(p) && Matches(p)).ToList();
        // A custom runner for a listed repository (VODKA Linux) is shown with the built-in runners, with the listed
        // description. Display only: the runner, its id, folders and settings stay the user's own.
        foreach (var p in _profiles) p.ListedDescription = null;
        var listedOwn = new HashSet<RunnerProfile>();
        foreach (var r in ListedRunners.All.Where(r => !r.LinuxOnly || OperatingSystem.IsLinux()))
            if (ListedRunners.Existing(r, visible) is { } mine)
            {
                mine.ListedDescription = r.Description;
                listedOwn.Add(mine);
            }
        var builtIn = visible.Where(p => !p.IsCustom || listedOwn.Contains(p)).ToList();
        page.RunnersBuiltInList.ItemsSource = builtIn;
        page.BuiltInRunnersEmptyText.IsVisible = builtIn.Count == 0;
        page.BuiltInRunnersEmptyText.Text = query.Length > 0 ? "No built-in runners match this search." :
            "No built-in runners are active. Restore one below or add your own repository.";
        var own = visible.Where(p => p.IsCustom && !listedOwn.Contains(p)).ToList();
        page.RunnersCustomList.ItemsSource = own;
        var removed = _profiles.Where(p => !p.IsCustom && IsRunnerHidden(p) && Matches(p)).ToList();
        page.RunnersRemovedList.ItemsSource = removed;
        page.RunnersRemovedSection.IsVisible = removed.Count > 0;
        // Listed runners (VODKA Linux): offered until the user has a runner for that repository, which is then the one entry.
        var listed = ListedRunners.Offered(_profiles, OperatingSystem.IsLinux())
            .Where(r => query.Length == 0 || r.Name.Contains(query, StringComparison.OrdinalIgnoreCase)
                || r.RepoLabel.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();
        page.RunnersListedList.ItemsSource = listed;
        page.RunnersListedSection.IsVisible = listed.Count > 0;
        page.AddCustomRunnerButton.IsVisible = true;
        page.CustomRunnersEmptyText.IsVisible = own.Count == 0;
        page.CustomRunnersEmptyText.Text = query.Length > 0 ? "No custom runners match this search." :
            "No custom runners yet. Add a repository above to make it available in the launcher.";
        page.RunnersCountsText.Text = $"{visible.Count} runners shown";
    }

    private readonly Dictionary<string, Bitmap?> _runnerIconCache = new(StringComparer.Ordinal);

    internal async Task LoadRunnerIconAsync(Image image, RunnerProfile profile)
    {
        var candidates = new List<string>();
        if (!string.IsNullOrWhiteSpace(profile.IconUrl)) candidates.Add(profile.IconUrl);
        var repo = profile.GitUrl.TrimEnd('/');
        if (repo.EndsWith(".git", StringComparison.OrdinalIgnoreCase)) repo = repo[..^4];
        var catalogIcon = _launchCatalog.FirstOrDefault(b =>
            string.Equals(BuildLaunchRepoUrl(b.Repo)?.TrimEnd('/'), repo, StringComparison.OrdinalIgnoreCase))?.IconUrl ?? "";
        if (catalogIcon.Length > 0)
            candidates.Add(catalogIcon);
        var cacheKey = $"{profile.Id}|{profile.IconUrl}|{profile.GitUrl}|{catalogIcon}";
        if (_runnerIconCache.TryGetValue(cacheKey, out var cached))
        {
            if (cached != null) image.Source = cached;
            return;
        }
        if (Uri.TryCreate(profile.GitUrl, UriKind.Absolute, out var uri) && uri.Host.Equals("github.com", StringComparison.OrdinalIgnoreCase))
        {
            var parts = uri.AbsolutePath.Trim('/').Split('/');
            if (parts.Length >= 2)
            {
                var owner = Uri.EscapeDataString(parts[0]);
                var project = Uri.EscapeDataString(parts[1].EndsWith(".git", StringComparison.OrdinalIgnoreCase) ? parts[1][..^4] : parts[1]);
                foreach (var branch in new[] { "main", "master" })
                    foreach (var file in new[] { "icon.png", "assets/icon.png", "logo.png", "assets/logo.png" })
                        candidates.Add($"https://raw.githubusercontent.com/{owner}/{project}/{branch}/{file}");
            }
        }
        var fallback = image.Source;
        await LoadPortwatchImageAsync(image, candidates.ToArray());
        _runnerIconCache[cacheKey] = ReferenceEquals(image.Source, fallback) ? null : image.Source as Bitmap;
    }

    private void RenderYourRunnerCards()
    {
        if (LaunchView?.YourRunnerCards is not { } panel) return;
        panel.Children.Clear();
        // Your runners: what is installed on this PC, read from each runner's own folder (CNF-Vodka\vodka.exe and the
        // like), whatever PortWatch lists. Then the built-in profiles that are built, then the runners the player added.
        var installedCnf = Enum.GetValues<CnfRunner>().Where(CnfInstalledFor).ToList();
        var pengvinInstalled = PengvinService.Available && PengvinService.InstalledExe() != null;
        var installedProfiles = _launchProfiles.Where(p => !p.IsCustom && RunnerInstalled(p)).ToList();
        var custom = _launchProfiles.Where(p => p.IsCustom).ToList();
        LaunchView.YourRunnersSection.IsVisible =
            installedCnf.Count + (pengvinInstalled ? 1 : 0) + installedProfiles.Count + custom.Count > 0;
        // Each card its own picture from the Larp Based cover: the runner's portrait (as on its page and its Community card),
        // or, when another card already has that one (VODKA Linux beside VODKA), the next picture no card in the row uses.
        var usedArt = new HashSet<(double, double, double)>();
        IBrush? ArtFor((double, double, double)? preferred, string id)
        {
            if (CoverArt.Value is not { } coverArt) return null;
            var at = preferred is { } p && !usedArt.Contains(p) ? p : PortwatchArtFallbacks
                .Select((_, i) => PortwatchArtFallbacks[(i + (int)((uint)StringComparer.Ordinal.GetHashCode(id) % (uint)PortwatchArtFallbacks.Length)) % PortwatchArtFallbacks.Length])
                .FirstOrDefault(c => !usedArt.Contains(c), preferred ?? PortwatchArtFallbacks[0]);
            usedArt.Add(at);
            return HeroPortrait(coverArt, at);
        }
        if (pengvinInstalled)
            panel.Children.Add(BuildInstalledRunnerCard("PengVIn", "", "Open launcher", OpenPengvinLauncher, null,
                ArtFor(PortwatchArtCrops["pengvin"], "pengvin"), menu: CardMenu(("Open launcher", OpenPengvinLauncher), null, ("Uninstall runner", () => _ = UninstallPengvinAsync()))));
        foreach (var cnf in installedCnf)
        {
            var running = _cnfRunning && _cnfRunningRunner == cnf;
            panel.Children.Add(BuildInstalledRunnerCard(CnfDisplayName(cnf), CnfTagFor(cnf), running ? "Stop" : "Play",
                () =>
                {
                    if (_cnfRunning && _cnfRunningRunner == cnf) CnfStop_Click(null, new RoutedEventArgs());
                    else { CnfSelectRunner(cnf); CnfQuickPlay_Click(null, new RoutedEventArgs()); }
                },
                () => { CnfSelectRunner(cnf); CnfNavButton.IsChecked = true; }, ArtFor(Portraits[cnf], "cnf-" + cnf), running,
                CardMenu(
                    (running ? "Stop" : "Play", () =>
                    {
                        if (_cnfRunning && _cnfRunningRunner == cnf) CnfStop_Click(null, new RoutedEventArgs());
                        else { CnfSelectRunner(cnf); CnfQuickPlay_Click(null, new RoutedEventArgs()); }
                    }),
                    ("Update runner", () => { CnfSelectRunner(cnf); CnfInstallLast_Click(null, new RoutedEventArgs()); }),
                    ("Settings", () => { CnfSelectRunner(cnf); CnfNavButton.IsChecked = true; }),
                    null,
                    ("Uninstall runner", () => UninstallCnfRunner(cnf)))));
        }
        foreach (var profile in installedProfiles.Concat(custom))
        {
            // Its base runner's portrait when that is not taken (a VODKA fork), else a picture of its own; a repository icon
            // that loads goes over it.
            var art = ArtFor(RunnerBase.RunnerOf(profile) is { } based && Portraits.TryGetValue(based, out var basedAt) ? basedAt : null, profile.Id);
            var cover = new Grid { Height = 110, ClipToBounds = true, Background = art ?? ThemeBrush("AccentSubtleBrush") };
            var image = new Image
            {
                Source = art == null ? Pages.RunnersPage.FallbackFor(profile.Id) : null, Stretch = Stretch.UniformToFill, Opacity = 0.7
            };
            cover.Children.Add(image);
            _ = SetRunnerCardIconAsync(image, profile);
            cover.Children.Add(new Border { Background = Dialogs.Hex("#7608121C") });
            cover.Children.Add(new TextBlock
            {
                Text = profile.Name, FontSize = 18, FontWeight = FontWeight.Bold,
                Foreground = ThemeBrush("TextBrightBrush"), TextTrimming = TextTrimming.CharacterEllipsis,
                VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(12, 0, 12, 12)
            });
            var body = new StackPanel { Margin = new Thickness(12, 10, 12, 12), Spacing = 7 };
            body.Children.Add(new TextBlock
            {
                Text = profile.StatusLabel.ToUpperInvariant(), FontSize = 10, FontWeight = FontWeight.SemiBold,
                Foreground = ThemeBrush("AccentBrush")
            });
            // The repository is the link itself (no separate button that the card's width cut off).
            var repoLink = new TextBlock
            {
                Text = profile.RepoLabel + (profile.HasGitUrl ? "  ↗" : ""), FontSize = 11,
                Foreground = ThemeBrush(profile.HasGitUrl ? "AccentBrush" : "TextDimBrush"), TextTrimming = TextTrimming.CharacterEllipsis
            };
            if (profile.HasGitUrl)
            {
                repoLink.Cursor = new Cursor(StandardCursorType.Hand);
                ToolTip.SetTip(repoLink, "Open the repository");
                repoLink.PointerPressed += (_, _) => OpenRunnerGithub_Click(new Button { Tag = profile }, new RoutedEventArgs());
            }
            body.Children.Add(repoLink);
            if (!string.IsNullOrWhiteSpace(profile.Branch))
                body.Children.Add(new TextBlock
                {
                    Text = "Branch: " + profile.Branch, FontSize = 11, Foreground = ThemeBrush("TextDimBrush"),
                    TextTrimming = TextTrimming.CharacterEllipsis
                });
            // A fork of VODKA (or Vodka-RDNA) says so, and has that runner's settings page a click away.
            var baseRunner = RunnerBase.RunnerOf(profile);
            if (baseRunner is { } shownBase)
                body.Children.Add(new TextBlock
                {
                    Text = $"Based on {RunnerBase.NameOf(shownBase)} · uses its saves and mods", FontSize = 11,
                    Foreground = ThemeBrush("TextDimBrush"), TextTrimming = TextTrimming.CharacterEllipsis
                });
            // Edit, Settings (a based-on runner), then Update (when its repository has news) and Play on the right.
            var buttons = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,Auto,*,Auto,Auto") };
            var manage = new Button
            {
                Content = profile.IsCustom ? "Edit" : "Settings", Theme = Dialogs.Theme("SecondaryButton"), Padding = new Thickness(8, 5)
            };
            manage.Click += (_, _) =>
            {
                if (!profile.IsCustom) { OpenRunnerSettings_Click(new Button { Tag = profile }, new RoutedEventArgs()); return; }
                RunnersNavButton.IsChecked = true;
                EditRunner_Click(new Button { Tag = profile }, new RoutedEventArgs());
            };
            var installed = RunnerInstalled(profile);
            var primary = new Button
            {
                Content = installed ? "Play" : "Install", Theme = Dialogs.Theme(installed ? "PlayButton" : "PatriotBlueButton"),
                Padding = new Thickness(9, 5), Margin = new Thickness(6, 0, 0, 0)
            };
            primary.Click += (_, _) =>
            {
                RunnerBox.SelectedItem = profile;
                if (RunnerInstalled(profile)) Launch_Click(null, new RoutedEventArgs());
                else Install_Click(null, new RoutedEventArgs());
            };
            Grid.SetColumn(manage, 0); Grid.SetColumn(primary, 4);
            buttons.Children.Add(manage); buttons.Children.Add(primary);
            if (installed && profile.HealthState == RunnerHealthState.UpdateAvailable)
            {
                var update = new Button
                {
                    Content = "Update", Theme = Dialogs.Theme("PatriotBlueButton"),
                    Padding = new Thickness(8, 5), Margin = new Thickness(6, 0, 0, 0)
                };
                ToolTip.SetTip(update, $"Downloads {profile.Name}'s new commits and builds it again.");
                update.Click += (_, _) =>
                {
                    RunnerBox.SelectedItem = profile;
                    Install_Click(null, new RoutedEventArgs());
                };
                Grid.SetColumn(update, 3);
                buttons.Children.Add(update);
            }
            if (baseRunner != null)
            {
                var settings = new Button
                {
                    Content = "Settings", Theme = Dialogs.Theme("SecondaryButton"),
                    Padding = new Thickness(8, 5), Margin = new Thickness(6, 0, 0, 0)
                };
                ToolTip.SetTip(settings, $"{profile.Name}'s own page: Play, game options, performance, presets and resolution.");
                settings.Click += (_, _) => CnfSelectCustom(profile);
                Grid.SetColumn(settings, 1);
                buttons.Children.Add(settings);
            }
            body.Children.Add(buttons);
            var content = new StackPanel();
            content.Children.Add(cover); content.Children.Add(body);
            panel.Children.Add(new Border
            {
                Width = 286, Margin = new Thickness(0, 0, 12, 12),
                Background = ThemeBrush("CardBrush"), BorderBrush = ThemeBrush("CardBorderBrush"),
                BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12),
                ClipToBounds = true, Child = content, ContextMenu = ProfileCardMenu(profile)
            });
        }
    }

    /// <summary>
    /// The right-click menu of one of Your runners: Play or Install, Update, its settings, Uninstall (its files) and Remove
    /// (off the launcher; a built-in runner comes back from the Runners page).
    /// </summary>
    private ContextMenu ProfileCardMenu(RunnerProfile profile)
    {
        var installed = RunnerInstalled(profile);
        void Select() => RunnerBox.SelectedItem = profile;
        return CardMenu(
            (installed ? "Play" : "Install runner", () => { Select(); if (RunnerInstalled(profile)) Launch_Click(null, new RoutedEventArgs()); else Install_Click(null, new RoutedEventArgs()); }),
            installed ? ("Update runner", () => { Select(); Install_Click(null, new RoutedEventArgs()); }) : null,
            (profile.IsCustom ? "Edit" : "Settings", () =>
            {
                if (!profile.IsCustom) { OpenRunnerSettings_Click(new Button { Tag = profile }, new RoutedEventArgs()); return; }
                RunnersNavButton.IsChecked = true;
                EditRunner_Click(new Button { Tag = profile }, new RoutedEventArgs());
            }),
            null,
            installed ? ("Uninstall runner", () => _ = UninstallProfileRunnerAsync(profile)) : null,
            (profile.IsCustom ? "Remove from my runners" : "Remove from the launcher", () => RemoveRunner_Click(new Button { Tag = profile }, new RoutedEventArgs())));
    }

    /// <summary>A right-click menu of a card; a null item is a separator (two in a row, or one at an end, are left out).</summary>
    private ContextMenu CardMenu(params (string Name, Action Action)?[] items)
    {
        var menu = new ContextMenu();
        foreach (var item in items)
        {
            if (item is not { } entry)
            {
                if (menu.Items.Count > 0 && menu.Items[^1] is not Separator) menu.Items.Add(new Separator());
                continue;
            }
            var menuItem = new MenuItem { Header = entry.Name };
            menuItem.Click += (_, _) => entry.Action();
            menu.Items.Add(menuItem);
        }
        if (menu.Items.Count > 0 && menu.Items[^1] is Separator) menu.Items.RemoveAt(menu.Items.Count - 1);
        return menu;
    }

    /// <summary>A card in Your runners for a runner found installed in its folder: its name, Settings (its page) and Play.</summary>
    private Control BuildInstalledRunnerCard(string name, string version, string playLabel, Action play, Action? settings, IBrush? art,
        bool running = false, ContextMenu? menu = null)
    {
        var cover = new Grid { Height = 110, ClipToBounds = true, Background = art ?? ThemeBrush("AccentSubtleBrush") };
        if (art == null) cover.Children.Add(new Image { Source = Pages.RunnersPage.FallbackFor(name), Stretch = Stretch.UniformToFill, Opacity = 0.7 });
        cover.Children.Add(new Border { Background = Dialogs.Hex("#7608121C") });
        cover.Children.Add(new TextBlock
        {
            Text = name, FontSize = 18, FontWeight = FontWeight.Bold, Foreground = ThemeBrush("TextBrightBrush"),
            TextTrimming = TextTrimming.CharacterEllipsis, VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(12, 0, 12, 12)
        });
        var body = new StackPanel { Margin = new Thickness(12, 10, 12, 12), Spacing = 7 };
        body.Children.Add(new TextBlock
        {
            Text = (running ? "RUNNING" : "INSTALLED") + (version.Length > 0 ? " · " + version : ""), FontSize = 10, FontWeight = FontWeight.SemiBold, Foreground = ThemeBrush("AccentBrush")
        });
        var buttons = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto") };
        if (settings != null)
        {
            var settingsButton = new Button { Content = "Settings", Theme = Dialogs.Theme("SecondaryButton"), Padding = new Thickness(8, 5) };
            settingsButton.Click += (_, _) => settings();
            buttons.Children.Add(settingsButton);
        }
        var primary = new Button
        {
            Content = playLabel, Theme = Dialogs.Theme(running ? "PatriotRedButton" : "PlayButton"),
            Padding = new Thickness(9, 5), Margin = new Thickness(6, 0, 0, 0), IsEnabled = !_cnfBusy
        };
        primary.Click += (_, _) => play();
        Grid.SetColumn(primary, 2);
        buttons.Children.Add(primary);
        body.Children.Add(buttons);
        var content = new StackPanel();
        content.Children.Add(cover); content.Children.Add(body);
        return new Border
        {
            Width = 286, Margin = new Thickness(0, 0, 12, 12),
            Background = ThemeBrush("CardBrush"), BorderBrush = ThemeBrush("CardBorderBrush"),
            BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), ClipToBounds = true, Child = content,
            ContextMenu = menu
        };
    }

    private async Task SetRunnerCardIconAsync(Image image, RunnerProfile profile)
    {
        try { await LoadRunnerIconAsync(image, profile); }
        catch (OperationCanceledException) { /* keep the bundled fallback */ }
    }

    internal async void RemoveRunner_Click(object? sender, RoutedEventArgs e)
    {
        e.Handled = true;   // not a click on the card
        if (sender is not Button { Tag: RunnerProfile profile }) return;

        if (profile.IsCustom)
        {
            var question = profile.Id.StartsWith("custom-", StringComparison.OrdinalIgnoreCase)
                ? $"Remove \"{profile.Name}\" from the launcher? Its downloaded and built files stay on disk."
                : string.Format(Localizer.T("Remove the Custom Runner \"{0}\"? Its GitHub URL and name are cleared and the slot is free again. Files it downloaded or built stay on disk."), profile.Name);
            if (await LocBox.Show(question, "Runners", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
            _config.AddedCustomRunners.RemoveAll(id => string.Equals(id, profile.Id, StringComparison.OrdinalIgnoreCase));
            _config.CustomRunnerNames.Remove(profile.Id);
            if (profile.Id.StartsWith("custom-", StringComparison.OrdinalIgnoreCase))
            {
                _config.CustomRunners.RemoveAll(p => p.Id.Equals(profile.Id, StringComparison.OrdinalIgnoreCase));
                _profiles.Remove(profile);
                // Its run folder (a copy of its exe and links into its base runner's folder) goes with it.
                try { ForkRunFolder.Remove(CustomRunFolder(profile)); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { Log("Could not remove its run folder: " + ex.Message); }
            }
            else
            {
                SetCustomUrl(profile.Id, "");
                profile.GitUrl = "";
                profile.Name = DefaultCustomName(profile.Id);
                var (box, status) = CustomUi(profile.Id);
                if (box != null) box.Text = "";
                if (status != null) status.Text = "";
            }
        }
        else
        {
            var question = string.Format(Localizer.T("Remove \"{0}\" from the launcher? It leaves the Launch list. Files it downloaded or built stay on disk, and you can restore it on this page."), profile.Name);
            if (await LocBox.Show(question, "Runners", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
            if (!_config.HiddenRunnerIds.Contains(profile.Id, StringComparer.OrdinalIgnoreCase))
                _config.HiddenRunnerIds.Add(profile.Id);
        }
        _configService.Save(_config);
        RefreshRunnerLists();
        UpdateOneClickState();
    }

    internal void RestoreRunner_Click(object? sender, RoutedEventArgs e)
    {
        e.Handled = true;
        if (sender is not Button { Tag: RunnerProfile profile }) return;
        _config.HiddenRunnerIds.RemoveAll(id => string.Equals(id, profile.Id, StringComparison.OrdinalIgnoreCase));
        _configService.Save(_config);
        RefreshRunnerLists();
        UpdateOneClickState();
    }

    internal async void AddCustomRunner_Click(object? sender, RoutedEventArgs e) => await AddCustomRunnerAsync();

    /// <summary>Add runner, filled in with a community runner's name and repository when one is given.</summary>
    private async Task AddCustomRunnerAsync(string name = "", string url = "")
    {
        var template = _profiles.FirstOrDefault(p => p.Id == "custom");
        if (template == null) return;
        var answer = await AskCustomRunner(null, template, name, url);
        if (answer is not { } details) return;
        var profile = new RunnerProfile
        {
            Id = "custom-" + Guid.NewGuid().ToString("N"),
            Name = details.Name, GitUrl = details.Url, IconUrl = details.IconUrl,
            Dependencies = template.Dependencies.ToList(), BuildCommands = details.BuildCommands,
            Exe = details.Exe, LaunchArgs = details.LaunchArgs, BasedOn = details.BasedOn, Branch = details.Branch,
            Notes = "Custom GitHub repository"
        };
        _config.CustomRunners.Add(profile);
        _profiles.Add(profile);
        _configService.Save(_config);
        RefreshRunnerLists();
        UpdateOneClickState();
    }

    /// <summary>
    /// Install on a community runner card that is not one of the player's runners yet: after one question, the runner is
    /// added with the default setup (as Add runner fills it in) and installed straight away: its newest published
    /// release when the repository has one (nothing is compiled), else its source, built.
    /// </summary>
    internal async Task AddAndInstallRunnerAsync(string name, string url)
    {
        var template = _profiles.FirstOrDefault(p => p.Id == "custom");
        if (template == null || string.IsNullOrWhiteSpace(url)) return;
        var question = $"Add {name} to Your runners and install it?\n\n{url}\n\n" +
                       "The launcher installs its newest published release. If the repository publishes none, it downloads the source and builds it, which takes a while. " +
                       "Runners are made by their own developers: only install the ones you trust.";
        if (await LocBox.Show(question, "Runners", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        var profile = new RunnerProfile
        {
            Id = "custom-" + Guid.NewGuid().ToString("N"),
            Name = name, GitUrl = url.Trim().TrimEnd('/'),
            Dependencies = template.Dependencies.ToList(), BuildCommands = template.BuildCommands.ToList(),
            Exe = template.Exe, LaunchArgs = template.LaunchArgs,
            BasedOn = RunnerBase.Suggest(template.Exe), Notes = "Custom GitHub repository"
        };
        _config.CustomRunners.Add(profile);
        _profiles.Add(profile);
        _configService.Save(_config);
        Log($"[Runners] Added {name} ({url}). Installing it…");
        RefreshRunnerLists();
        UpdateOneClickState();
        RunnerBox.SelectedItem = profile;
        if (Selected?.Id == profile.Id) Install_Click(null, new RoutedEventArgs());
    }

    /// <summary>
    /// Adds a listed runner (VODKA Linux) as a custom runner, only when the user asks. It is not selected, installed or
    /// built here: it shows under Your runners, Not installed, and the selected runner stays as it was.
    /// </summary>
    internal async void AddListedRunner_Click(object? sender, RoutedEventArgs e)
    {
        e.Handled = true;
        if (sender is not Button { Tag: ListedRunner listed }) return;
        if (ListedRunners.Existing(listed, _profiles) is { } existing)
        {
            Log($"[Runners] {listed.Name} is already one of your runners: \"{existing.Name}\".");
            RefreshRunnerLists();
            return;
        }
        var question = $"Add {listed.Name} to Your runners?\n\n{listed.Description}\n\nIt uses VODKA's saves, mods and settings page. " +
                       "Nothing is downloaded until you click Install, and your selected runner stays as it is.";
        if (await LocBox.Show(question, "Runners", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        var template = _profiles.FirstOrDefault(p => p.Id == "custom");
        var profile = ListedRunners.CreateProfile(listed, template?.Dependencies ?? []);
        _config.CustomRunners.Add(profile);
        _profiles.Add(profile);
        _configService.Save(_config);
        Log($"[Runners] Added {listed.Name} ({listed.RepoLabel}). Install it from Launch or its card when you want it.");
        RefreshRunnerLists();
        UpdateOneClickState();
    }

    internal void OpenListedRunnerRepo_Click(object? sender, RoutedEventArgs e)
    {
        e.Handled = true;
        if (sender is Button { Tag: ListedRunner listed })
            OpenRunnerGithub_Click(new Button { Tag = new RunnerProfile { GitUrl = listed.GitUrl } }, e);
    }

    internal async void EditRunner_Click(object? sender, RoutedEventArgs e)
    {
        e.Handled = true;
        if (sender is not Button { Tag: RunnerProfile profile }) return;
        if (!profile.Id.StartsWith("custom-", StringComparison.OrdinalIgnoreCase))
        {
            OpenRunnerSettings_Click(new Button { Tag = profile }, new RoutedEventArgs());
            return;
        }
        var answer = await AskCustomRunner(profile, profile);
        if (answer is not { } details) return;
        profile.Name = details.Name;
        _config.CustomRunnerNames[profile.Id] = details.Name;
        profile.GitUrl = details.Url;
        profile.IconUrl = details.IconUrl;
        profile.BuildCommands = details.BuildCommands;
        profile.Exe = details.Exe;
        profile.LaunchArgs = details.LaunchArgs;
        profile.BasedOn = details.BasedOn;
        profile.Branch = details.Branch;
        _configService.Save(_config);
        RefreshRunnerLists();
        UpdateOneClickState();
    }

    private static string DefaultCustomName(string id) => id.ToLowerInvariant() switch
    {
        "custom2" => "Custom Runner 2",
        "custom3" => "Custom Runner 3",
        _ => "Custom Runner 1"
    };

    private sealed record CustomRunnerDetails(string Name, string Url, string IconUrl, List<string> BuildCommands, string Exe, string LaunchArgs, string BasedOn, string? Branch);

    private async Task<CustomRunnerDetails?> AskCustomRunner(RunnerProfile? existing, RunnerProfile template, string name = "", string url = "")
    {
        TextBox Box(string value, string watermark, int max) => new()
        {
            Text = value, Watermark = watermark, MaxLength = max, Background = Hex("#131823"), Foreground = Hex("#F8FAFC"),
            CaretBrush = Hex("#F8FAFC"), BorderBrush = Hex("#2E3A52"), Padding = new Thickness(10, 8), FontSize = 13,
            Margin = new Thickness(0, 0, 0, 10)
        };
        var nameBox = Box(existing?.Name ?? name, "Runner name", 60);
        var urlBox = Box(existing?.GitUrl ?? url, "https://github.com/owner/repository", 400);
        var branchBox = Box(existing?.Branch ?? "", "Optional: a branch, such as test/v0.9.0-rc.4 (empty: the default branch)", 200);
        var iconBox = Box(existing?.IconUrl ?? "", "Optional direct image URL", 500);
        var commandsBox = Box(string.Join(Environment.NewLine, existing?.BuildCommands ?? template.BuildCommands), "One build command per line", 4000);
        commandsBox.AcceptsReturn = true;
        commandsBox.Height = 86;
        var exeBox = Box(existing?.Exe ?? template.Exe, "Relative path to built executable", 300);
        var argsBox = Box(existing?.LaunchArgs ?? template.LaunchArgs, "Arguments; {gameExe} is replaced", 500);
        // Based on: a fork of VODKA (or Vodka-RDNA) starts with that runner's settings, saves, mods and upscalers.
        var shownBase = existing != null ? RunnerBase.RunnerOf(existing) : RunnerBase.RunnerFor(RunnerBase.Suggest(exeBox.Text));
        var shownKey = shownBase is { } known ? RunnerBase.KeyOf(known) : RunnerBase.None;
        var baseBox = new ComboBox
        {
            ItemsSource = RunnerBase.Choices.Select(c => c.Name).ToList(), HorizontalAlignment = HorizontalAlignment.Stretch,
            SelectedIndex = Math.Max(0, Array.FindIndex(RunnerBase.Choices, c => c.Key == shownKey)),
            Margin = new Thickness(0, 0, 0, 4)
        };
        var baseNote = Txt("A fork of that runner starts with its settings page, saves, mods, DLSS, FSR and Streamline. Only the exe is this runner's own.", 11.5, "#94A3B8");
        baseNote.Margin = new Thickness(0, 0, 0, 10);
        var error = Txt("", 12, "#F87171");
        error.IsVisible = false;
        var advanced = new StackPanel();
        advanced.Children.Add(Txt("Build commands (one per line)")); advanced.Children.Add(commandsBox);
        advanced.Children.Add(Txt("Executable path inside repository")); advanced.Children.Add(exeBox);
        advanced.Children.Add(Txt("Launch arguments")); advanced.Children.Add(argsBox);
        var details = new Avalonia.Controls.Expander
        {
            Header = "Build and launch setup", IsExpanded = existing != null,
            Content = advanced, Margin = new Thickness(0, 5, 0, 10)
        };
        var body = new StackPanel();
        body.Children.Add(Txt("Add a repository to the launcher. Compatible Rust runners can use the default setup; open Build and launch setup for others."));
        body.Children.Add(Txt("Name")); body.Children.Add(nameBox);
        body.Children.Add(Txt("Repository URL")); body.Children.Add(urlBox);
        body.Children.Add(Txt("Branch (optional)")); body.Children.Add(branchBox);
        body.Children.Add(Txt("Icon URL (optional; a repository icon is tried automatically)")); body.Children.Add(iconBox);
        body.Children.Add(Txt("Based on")); body.Children.Add(baseBox); body.Children.Add(baseNote);
        body.Children.Add(details); body.Children.Add(error);
        CustomRunnerDetails? result = null;
        var win = NewDialog(existing == null ? "Add runner" : "Edit runner", 560, 720);
        var save = new Button { Content = existing == null ? "Add runner" : "Save changes", Theme = Dialogs.Theme("PatriotBlueButton"), Padding = new Thickness(18, 8), IsDefault = true };
        var cancel = new Button { Content = "Cancel", Theme = Dialogs.Theme("SecondaryButton"), Padding = new Thickness(18, 8), IsCancel = true, Margin = new Thickness(8, 0, 0, 0) };
        save.Click += (_, _) =>
        {
            var name = (nameBox.Text ?? "").Trim();
            var url = (urlBox.Text ?? "").Trim().TrimEnd('/');
            var icon = (iconBox.Text ?? "").Trim();
            var exe = (exeBox.Text ?? "").Trim();
            if (name.Length == 0 || !Uri.TryCreate(url, UriKind.Absolute, out var repository) ||
                repository.Scheme != Uri.UriSchemeHttps || repository.UserInfo.Length > 0 ||
                (icon.Length > 0 && !PortwatchImageUri(icon, out _)) ||
                exe.Length == 0 || Path.IsPathRooted(exe) || exe.Replace('\\', '/').Split('/').Contains(".."))
            {
                error.Text = "Enter a name, an HTTPS repository URL, and a relative executable path. Icon URLs must be direct images on supported hosts.";
                error.IsVisible = true;
                return;
            }
            var branch = (branchBox.Text ?? "").Trim();
            if (branch.Length > 0 && !GitBranch.IsValidName(branch))
            {
                error.Text = "That isn't a branch name: use letters, digits and . _ - / only, not starting with - or /.";
                error.IsVisible = true;
                return;
            }
            // The same repository can be added again for another branch (a test build beside the stable one).
            if (_profiles.Any(p => p != existing && p.IsCustom && string.Equals(p.GitUrl.TrimEnd('/'), url, StringComparison.OrdinalIgnoreCase)
                    && string.Equals(p.Branch ?? "", branch, StringComparison.Ordinal)))
            {
                error.Text = branch.Length > 0 ? "This repository is already added with this branch." : "This repository is already added.";
                error.IsVisible = true;
                return;
            }
            var commands = (commandsBox.Text ?? "").Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
            var based = RunnerBase.Choices[Math.Clamp(baseBox.SelectedIndex, 0, RunnerBase.Choices.Length - 1)].Key;
            result = new CustomRunnerDetails(name, url, icon, commands, exe, (argsBox.Text ?? "").Trim(), based, branch.Length > 0 ? branch : null);
            win.Close();
        };
        cancel.Click += (_, _) => win.Close();
        var layout = new Grid { RowDefinitions = new RowDefinitions("*,Auto"), Margin = new Thickness(20) };
        layout.Children.Add(new ScrollViewer { Content = body, VerticalScrollBarVisibility = ScrollBarVisibility.Auto });
        var actions = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 12, 0, 0) };
        actions.Children.Add(save); actions.Children.Add(cancel);
        Grid.SetRow(actions, 1); layout.Children.Add(actions);
        win.Content = layout;
        win.Opened += (_, _) => nameBox.Focus();
        await Dialogs.ShowAsync(win, this);
        return result;
    }
}
