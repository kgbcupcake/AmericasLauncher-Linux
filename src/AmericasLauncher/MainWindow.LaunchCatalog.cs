// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using AmericasLauncher.Models;
using AmericasLauncher.Platform;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>PortWatch's ten currently tested builds, shown as cards on Launch.</summary>
public partial class MainWindow
{
    private sealed record LaunchCatalogEntry(PortwatchLeaderboardBuild Build, RunnerProfile? Profile, CnfRunner? Cnf)
    {
        public bool Supported => Profile != null || Cnf != null;
    }

    private IReadOnlyList<PortwatchLeaderboardBuild> _launchCatalog = [];
    private bool _launchCatalogLoading;
    private string _launchCatalogFilter = "all";

    internal void RefreshPortwatchLaunchCatalog() => _ = RefreshPortwatchLaunchCatalogAsync(force: true);
    internal void PortwatchLaunchSearchChanged() => RenderPortwatchRunnerCards();
    internal void PortwatchLaunchFilter_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: string filter })
        {
            _launchCatalogFilter = filter;
            RenderPortwatchRunnerCards();
        }
    }

    private async Task RefreshPortwatchLaunchCatalogAsync(bool force = false)
    {
        if (_launchCatalogLoading || (!force && _launchCatalog.Count > 0))
        {
            RenderPortwatchRunnerCards();
            return;
        }
        _launchCatalogLoading = true;
        RunnerCatalogStatus.Text = "Loading PortWatch's tested builds…";
        RunnerCatalogCount.Text = "";
        try
        {
            _launchCatalog = await new PortwatchClient().FetchLeaderboardAsync(CancellationToken.None);
            RunnerCatalogStatus.Text = "PortWatch Popular runners · Install and play are available where this launcher has a supported setup.";
        }
        catch (Exception ex) when (ex is IOException or HttpRequestException or InvalidDataException or System.Text.Json.JsonException)
        {
            RunnerCatalogStatus.Text = "PortWatch's leaderboard is unavailable. Check your connection and refresh to try again.";
            RunnerCatalogCount.Text = "";
            Log("[Launch] Could not load PortWatch's leaderboard: " + ex.Message);
        }
        finally
        {
            _launchCatalogLoading = false;
            RenderPortwatchRunnerCards();
            RenderYourRunnerCards();
        }
    }

    private void RenderPortwatchRunnerCards()
    {
        if (RunnerCatalogCards == null || RunnerCatalogFilters == null) return;
        RunnerCatalogCards.Children.Clear();
        var available = _launchCatalog.ToDictionary(b => b.Id, StringComparer.OrdinalIgnoreCase);
        var selectedIds = CurrentPortwatchLaunchIds();
        var entries = selectedIds.Distinct(StringComparer.OrdinalIgnoreCase).Where(available.ContainsKey)
            .Select(id => BuildLaunchCatalogEntry(available[id])).OrderBy(e => e.Build.Rank).ToList();
        var query = (RunnerCatalogSearch?.Text ?? "").Trim();
        var searchMatches = entries.Where(entry => query.Length == 0
            || entry.Build.Name.Contains(query, StringComparison.OrdinalIgnoreCase)
            || (entry.Build.Repo?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false)).ToList();
        var installed = entries.Where(IsLaunchCatalogInstalled).Select(e => e.Build.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);
        bool MatchesFilter(LaunchCatalogEntry entry, string filter) => filter switch
        {
            "supported" => entry.Supported,
            "installed" => installed.Contains(entry.Build.Id),
            "nvidia" => entry.Build.RunsOnNvidia,
            "amd" => entry.Build.RunsOnAmd,
            _ => true
        };
        var filtered = searchMatches.Where(e => MatchesFilter(e, _launchCatalogFilter)).ToList();

        RunnerCatalogFilters.Children.Clear();
        foreach (var (filter, label) in new[] { ("all", "All"), ("supported", "Supported"), ("installed", "Installed"), ("nvidia", "NVIDIA"), ("amd", "AMD") })
            AddLaunchCatalogFilter(filter, $"{label} · {searchMatches.Count(e => MatchesFilter(e, filter))}");

        foreach (var entry in filtered) RunnerCatalogCards.Children.Add(BuildLaunchCatalogCard(entry));
        RunnerCatalogCount.Text = _launchCatalog.Count == 0 ? "" : $"Showing {filtered.Count} of {entries.Count} runners";
        if (filtered.Count == 0 && entries.Count > 0)
            RunnerCatalogStatus.Text = query.Length > 0 ? "No builds match that search." : "No builds match this filter.";
        else if (entries.Count > 0)
            RunnerCatalogStatus.Text = "Popular runners from PortWatch. Use Manage runners to add or remove cards.";
        else if (_launchCatalog.Count > 0)
            RunnerCatalogStatus.Text = "No runners selected. Use Manage runners to add cards to Launch.";
        else if (!_launchCatalogLoading && string.IsNullOrEmpty(RunnerCatalogStatus.Text))
            RunnerCatalogStatus.Text = "Refresh to load PortWatch's current leaderboard.";
    }

    private static readonly string[] DefaultPortwatchLaunchIds =
    ["pengvin", "vodka", "victory-bogdy", "larp-more-better", "vodka-rdna", "darlinglucia", "larp-amd", "victoryx", "cnf", "kelvaroq"];

    // Distinct crops from the Larp Based cover, used when PortWatch has no runner icon.
    private static readonly Dictionary<string, (double X, double Y, double Side)> PortwatchArtCrops = new(StringComparer.OrdinalIgnoreCase)
    {
        ["pengvin"] = (990, 155, 300),
        ["vodka"] = Portraits[CnfRunner.Vodka],
        ["victory-bogdy"] = Portraits[CnfRunner.Bogdy],
        ["larp-more-better"] = Portraits[CnfRunner.Original],
        ["vodka-rdna"] = Portraits[CnfRunner.VodkaRdna],
        ["darlinglucia"] = Portraits[CnfRunner.Gimzzy],
        ["larp-amd"] = Portraits[CnfRunner.Community],
        ["victoryx"] = Portraits[CnfRunner.MiniXs],
        ["cnf"] = (1400, 205, 280),
        ["kelvaroq"] = (990, 710, 300),
    };
    private static readonly (double X, double Y, double Side)[] PortwatchArtFallbacks =
    [Portraits[CnfRunner.Vodka], Portraits[CnfRunner.Community], Portraits[CnfRunner.VodkaRdna],
     Portraits[CnfRunner.MiniXs], Portraits[CnfRunner.Gimzzy], Portraits[CnfRunner.Bogdy],
     Portraits[CnfRunner.Lmb], Portraits[CnfRunner.Original], (990, 155, 300), (1400, 205, 280), (990, 710, 300)];

    private IReadOnlyList<string> CurrentPortwatchLaunchIds()
    {
        if (_config.PortwatchLaunchCatalogCustomized)
            return _config.PortwatchLaunchRunnerIds;
        var available = _launchCatalog.ToDictionary(b => b.Id, StringComparer.OrdinalIgnoreCase);
        var selected = DefaultPortwatchLaunchIds.Where(available.ContainsKey).ToList();
        if (selected.Count == DefaultPortwatchLaunchIds.Length) return selected;
        // If PortWatch renames a default entry, fill the slot with the next fully tested runner.
        selected.AddRange(_launchCatalog.Where(b => b.FullyTested && b.Score > 0 && !selected.Contains(b.Id, StringComparer.OrdinalIgnoreCase))
            .Select(b => b.Id).Take(DefaultPortwatchLaunchIds.Length - selected.Count));
        return selected;
    }

    internal async void ManagePortwatchLaunchRunners()
    {
        if (_launchCatalog.Count == 0)
        {
            await RefreshPortwatchLaunchCatalogAsync(force: true);
            if (_launchCatalog.Count == 0) return;
        }

        var selected = new HashSet<string>(CurrentPortwatchLaunchIds(), StringComparer.OrdinalIgnoreCase);
        var filter = new TextBox { Watermark = "Search PortWatch runners", Margin = new Thickness(0, 0, 0, 8) };
        var list = new StackPanel { Spacing = 3 };
        var count = new TextBlock { Foreground = new SolidColorBrush(Color.Parse("#B7AFC1")), Margin = new Thickness(0, 0, 0, 8) };
        void RenderChoices()
        {
            list.Children.Clear();
            var query = filter.Text?.Trim() ?? "";
            var availableIds = _launchCatalog.Select(b => b.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);
            foreach (var id in selected.Where(id => !availableIds.Contains(id)).ToList())
            {
                list.Children.Add(new TextBlock { Text = $"Unavailable · {id} (will be removed when saved)", Padding = new Thickness(8, 5), Foreground = new SolidColorBrush(Color.Parse("#C49AA4")) });
            }
            var matches = _launchCatalog.Where(b => query.Length == 0 || b.Name.Contains(query, StringComparison.OrdinalIgnoreCase)
                || (b.Repo?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false)).ToList();
            foreach (var build in matches)
            {
                var check = new CheckBox
                {
                    Content = $"{build.Name}  ·  {build.Score:0.#}%  ·  {build.Testers} testers{(string.IsNullOrWhiteSpace(build.Repo) ? "  ·  no repository" : "")}",
                    IsChecked = selected.Contains(build.Id), Tag = build.Id, Padding = new Thickness(8, 5)
                };
                check.IsCheckedChanged += (_, _) =>
                {
                    if (check.IsChecked == true) selected.Add(build.Id); else selected.Remove(build.Id);
                    count.Text = $"{selected.Count} runners selected";
                };
                list.Children.Add(check);
            }
            count.Text = $"{selected.Count} runners selected · {matches.Count} available";
        }
        filter.TextChanged += (_, _) => RenderChoices();
        RenderChoices();

        var save = new Button { Content = "Save selection", Theme = Dialogs.Theme("PatriotBlueButton"), Padding = new Thickness(14, 7) };
        var cancel = new Button { Content = "Cancel", Theme = Dialogs.Theme("SecondaryButton"), Padding = new Thickness(14, 7), Margin = new Thickness(8, 0, 0, 0) };
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        buttons.Children.Add(cancel); buttons.Children.Add(save);
        var content = new DockPanel { Margin = new Thickness(18) };
        DockPanel.SetDock(buttons, Dock.Bottom); content.Children.Add(buttons);
        DockPanel.SetDock(count, Dock.Bottom); content.Children.Add(count);
        DockPanel.SetDock(filter, Dock.Top); content.Children.Add(filter);
        content.Children.Add(new ScrollViewer { Content = list, VerticalScrollBarVisibility = ScrollBarVisibility.Auto });
        var dialog = new Window
        {
            Title = "Manage Launch runners", Width = 700, Height = 650, MinWidth = 480, MinHeight = 420,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Background = new SolidColorBrush(Color.Parse("#17121D")), Content = content
        };
        cancel.Click += (_, _) => dialog.Close(false);
        save.Click += (_, _) => dialog.Close(true);
        if (await dialog.ShowDialog<bool>(this))
        {
            _config.PortwatchLaunchRunnerIds = _launchCatalog.Where(b => selected.Contains(b.Id)).Select(b => b.Id).ToList();
            _config.PortwatchLaunchCatalogCustomized = true;
            _configService.Save(_config);
            RenderPortwatchRunnerCards();
        }
    }

    private void AddLaunchCatalogFilter(string filter, string label)
    {
        var button = new Button
        {
            Content = label,
            Tag = filter,
            Theme = Dialogs.Theme(_launchCatalogFilter == filter ? "PatriotBlueButton" : "SecondaryButton"),
            Padding = new Thickness(13, 6),
            Margin = new Thickness(0, 0, 5, 0)
        };
        button.Click += PortwatchLaunchFilter_Click;
        RunnerCatalogFilters.Children.Add(button);
    }

    private LaunchCatalogEntry BuildLaunchCatalogEntry(PortwatchLeaderboardBuild build)
    {
        // PortWatch can omit the repository even when its stable build id is known. Keep this main-page
        // repository action useful after VIctory - Bogdy moved from GTAHub to its official Gitea.
        if (string.Equals(build.Id, "victory-bogdy", StringComparison.OrdinalIgnoreCase)
            && string.IsNullOrWhiteSpace(build.Repo))
            build = build with { Repo = BogdyPackage.PageUrl };
        var cnf = CnfRunnerFor(build);
        if (cnf is { } knownCnf) return new(build, null, knownCnf);
        var profile = _launchProfiles.FirstOrDefault(p => p.HasGitUrl && string.Equals(
            NormalizeRepo(p.GitUrl), NormalizeRepo(build.Repo), StringComparison.OrdinalIgnoreCase));
        return new(build, profile, null);
    }

    private static CnfRunner? CnfRunnerFor(PortwatchLeaderboardBuild build)
    {
        var id = build.Id.ToLowerInvariant();
        var repo = NormalizeRepo(build.Repo);
        if (id is "vodka" || repo == "github.com/skuza-oss/vodka") return CnfRunner.Vodka;
        if (id is "vodka-rdna" || repo == "github.com/vglalala/vodka-rdna") return CnfRunner.VodkaRdna;
        if (id is "victory-bogdy" || repo is "git.gtahub.st/bybogdy/victory-bogdy" or "git.victorybogdy.com/victory-bogdy/victory-bogdy") return CnfRunner.Bogdy;
        if (id is "larpcity" || repo == "git.larpcity.xyz/larpcity/larp") return CnfRunner.Community;
        if (id is "gimmzy" or "gimzzy") return CnfRunner.Gimzzy;
        if (id is "minixs" || repo == "github.com/androtim/minixs") return CnfRunner.MiniXs;
        if (repo == "github.com/larp-more-better/larp-more-better") return CnfRunner.Lmb;
        return null;
    }

    private static string NormalizeRepo(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return "";
        var repo = value.Trim().TrimEnd('/');
        if (Uri.TryCreate(repo, UriKind.Absolute, out var uri) && uri.Scheme is "https" or "http")
            repo = uri.Host + uri.AbsolutePath;
        if (repo.EndsWith(".git", StringComparison.OrdinalIgnoreCase)) repo = repo[..^4];
        repo = repo.Trim('/').ToLowerInvariant();
        return repo.Count(c => c == '/') == 1 ? "github.com/" + repo : repo;
    }

    private bool IsLaunchCatalogInstalled(LaunchCatalogEntry entry)
    {
        if (entry.Profile is { } profile) return RunnerInstalled(profile);
        if (entry.Cnf is not { } runner) return false;
        var previous = CnfActive;
        try { CnfActive = runner; return CnfInstalled; }
        finally { CnfActive = previous; }
    }

    private bool IsLaunchCatalogRunning(LaunchCatalogEntry entry) => entry.Profile is { } profile
        ? _launchProfile?.Id == profile.Id && _launchCts != null
        : entry.Cnf is { } cnf && _cnfRunning && _cnfRunningRunner == cnf;

    private Control BuildLaunchCatalogCard(LaunchCatalogEntry entry)
    {
        var build = entry.Build;
        var card = new StackPanel();
        var cover = new Grid { Height = 120, ClipToBounds = true, Background = PortwatchLarpBasedArt(build) ?? new SolidColorBrush(Color.Parse("#45203F")) };
        var imageUri = build.IconUrl;
        if (!string.IsNullOrWhiteSpace(imageUri))
        {
            var image = new Image { Stretch = Stretch.Uniform, Margin = new Thickness(28, 18) };
            cover.Children.Add(image);
            _ = LoadPortwatchImageAsync(image, imageUri);
        }
        cover.Children.Add(new Border { Background = new SolidColorBrush(Color.Parse("#970C0814")) });
        var rank = new Border
        {
            Background = new SolidColorBrush(Color.Parse("#D41A1422")), CornerRadius = new CornerRadius(99), Padding = new Thickness(9, 4),
            HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(10),
            Child = new TextBlock { Text = $"#{build.Rank}  PORTWATCH", FontSize = 9.5, FontWeight = FontWeight.Bold, Foreground = Brushes.White }
        };
        cover.Children.Add(rank);
        var score = new Border
        {
            Background = new SolidColorBrush(Color.Parse("#D4172420")), CornerRadius = new CornerRadius(99), Padding = new Thickness(9, 4),
            HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(10),
            Child = new TextBlock { Text = $"{build.Score:0.#}%", FontSize = 10.5, FontWeight = FontWeight.Bold, Foreground = new SolidColorBrush(Color.Parse("#8BE0BC")) }
        };
        cover.Children.Add(score);
        var title = new TextBlock
        {
            Text = build.Name, FontSize = 19, FontWeight = FontWeight.Bold, Foreground = Brushes.White,
            TextTrimming = TextTrimming.CharacterEllipsis, VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(12, 0, 48, 12)
        };
        cover.Children.Add(title);
        var dots = new Button
        {
            Content = "···", Tag = entry, Theme = Dialogs.Theme("CardIconButton"), Width = 32, Height = 30,
            HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(0, 0, 9, 9),
        };
        ToolTip.SetTip(dots, "Runner options");
        dots.ContextMenu = BuildLaunchCatalogMenu(entry);
        dots.Click += (_, _) => dots.ContextMenu?.Open(dots);
        cover.Children.Add(dots);
        card.Children.Add(cover);

        var body = new StackPanel { Margin = new Thickness(12, 10, 12, 11), Spacing = 5 };
        body.Children.Add(new TextBlock
        {
            Text = IsLaunchCatalogRunning(entry) ? "RUNNING" : entry.Supported ? "SUPPORTED BY THIS LAUNCHER" : build.Status.ToUpperInvariant(),
            FontSize = 9.5, FontWeight = FontWeight.Bold,
            Foreground = entry.Supported ? new SolidColorBrush(Color.Parse("#8BE0BC")) : new SolidColorBrush(Color.Parse("#C6B4CD"))
        });
        body.Children.Add(new TextBlock
        {
            Text = LaunchCreator(build),
            FontSize = 11, Foreground = new SolidColorBrush(Color.Parse("#AFA3BB")),
            TextTrimming = TextTrimming.CharacterEllipsis
        });
        ToolTip.SetTip(body.Children[^1], build.Repo ?? "Creator not listed");
        var stats = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 12, Margin = new Thickness(0, 3, 0, 5) };
        stats.Children.Add(new TextBlock { Text = $"♙ {build.Testers} testers", FontSize = 10.5, Foreground = new SolidColorBrush(Color.Parse("#C8C1D0")) });
        if (build.AverageFps is { } fps)
            stats.Children.Add(new TextBlock { Text = $"◷ {fps:0.#} FPS", FontSize = 10.5, Foreground = new SolidColorBrush(Color.Parse("#C8C1D0")) });
        body.Children.Add(stats);

        var buttons = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
        var sourceButton = new Button
        {
            Content = BuildLaunchRepoUrl(build.Repo) == null ? "Repository unavailable" : "View repository ↗",
            Theme = Dialogs.Theme("SecondaryButton"), Padding = new Thickness(9, 5), Tag = entry,
            IsEnabled = BuildLaunchRepoUrl(build.Repo) != null
        };
        sourceButton.Click += PortwatchLaunchRepository_Click;
        buttons.Children.Add(sourceButton);

        if (entry.Supported)
        {
            var primary = new Button
            {
                Content = IsLaunchCatalogRunning(entry) ? "Stop" : IsLaunchCatalogInstalled(entry) ? "Play" : "Install / Update",
                Theme = Dialogs.Theme(IsLaunchCatalogRunning(entry) ? "PatriotRedButton" : IsLaunchCatalogInstalled(entry) ? "PlayButton" : "PatriotBlueButton"),
                Padding = new Thickness(10, 5), Tag = entry, Margin = new Thickness(6, 0, 0, 0), IsEnabled = !_cnfBusy
            };
            primary.Click += IsLaunchCatalogInstalled(entry) ? PortwatchLaunchPlay_Click : PortwatchLaunchInstall_Click;
            Grid.SetColumn(primary, 1);
            buttons.Children.Add(primary);
        }
        body.Children.Add(buttons);
        card.Children.Add(body);
        var cardBorder = new Border
        {
            Width = 286, Margin = new Thickness(0, 0, 12, 12), Background = new SolidColorBrush(Color.Parse("#18131E")),
            BorderBrush = new SolidColorBrush(Color.Parse("#39253E")), BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(12), ClipToBounds = true, Child = card
        };
        if (entry.Supported)
        {
            cardBorder.Cursor = new Cursor(StandardCursorType.Hand);
            cardBorder.PointerPressed += (_, e) =>
            {
                if (!e.GetCurrentPoint(cardBorder).Properties.IsLeftButtonPressed) return;
                for (Control? source = e.Source as Control; source != null && source != cardBorder; source = source.Parent as Control)
                    if (source is Button) return; // Keep Play, repository and menu controls on their own actions.
                OpenLaunchRunnerSettings(entry);
                e.Handled = true;
            };
        }
        return cardBorder;
    }

    private ContextMenu BuildLaunchCatalogMenu(LaunchCatalogEntry entry)
    {
        var menu = new ContextMenu();
        void Add(string name, Action action)
        {
            var item = new MenuItem { Header = name };
            item.Click += (_, _) => action();
            menu.Items.Add(item);
        }

        if (IsLaunchCatalogInstalled(entry))
        {
            if (entry.Cnf is { } cnf)
                Add("Uninstall runner", () => { CnfSelectRunner(cnf); CnfUninstall_Click(null, new RoutedEventArgs()); });
            else if (entry.Profile is { } profile)
                Add("Uninstall runner", () => DeleteRunner_Click(new Button { Tag = profile }, new RoutedEventArgs()));
        }
        Add("Remove from Launch page", () => RemovePortwatchLaunchRunner(entry.Build.Id));
        return menu;
    }

    private void OpenLaunchRunnerSettings(LaunchCatalogEntry entry)
    {
        if (entry.Cnf is { } cnf)
        {
            CnfSelectRunner(cnf);
            CnfNavButton.IsChecked = true;
        }
        else if (entry.Profile is { } profile)
            OpenRunnerSettings_Click(new Button { Tag = profile }, new RoutedEventArgs());
    }

    private void RemovePortwatchLaunchRunner(string id)
    {
        var current = CurrentPortwatchLaunchIds().Where(x => !string.Equals(x, id, StringComparison.OrdinalIgnoreCase)).ToList();
        _config.PortwatchLaunchRunnerIds = current;
        _config.PortwatchLaunchCatalogCustomized = true;
        _configService.Save(_config);
        RenderPortwatchRunnerCards();
    }

    private IBrush? PortwatchLarpBasedArt(PortwatchLeaderboardBuild build)
    {
        var cover = CoverArt.Value;
        if (cover == null) return null;
        var at = PortwatchArtCrops.TryGetValue(build.Id, out var crop)
            ? crop
            : CnfRunnerFor(build) is { } runner && Portraits.TryGetValue(runner, out var portrait)
                ? portrait
                : PortwatchArtFallbacks[(int)((uint)StringComparer.OrdinalIgnoreCase.GetHashCode(build.Id) % (uint)PortwatchArtFallbacks.Length)];
        return HeroPortrait(cover, at);
    }

    internal void PortwatchLaunchInstall_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: LaunchCatalogEntry entry } || !entry.Supported) return;
        if (entry.Profile is { } profile)
        {
            RunnerBox.SelectedItem = profile;
            Install_Click(sender, e);
        }
        else if (entry.Cnf is { } cnf)
        {
            CnfSelectRunner(cnf);
            CnfInstallLast_Click(sender, e);
        }
    }

    internal void PortwatchLaunchPlay_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: LaunchCatalogEntry entry }) return;
        if (entry.Profile is { } profile)
        {
            RunnerBox.SelectedItem = profile;
            Launch_Click(sender, e);
        }
        else if (entry.Cnf is { } cnf)
        {
            if (_cnfRunning && _cnfRunningRunner == cnf) CnfStop_Click(sender, e);
            else
            {
                CnfSelectRunner(cnf);
                CnfQuickPlay_Click(sender, e);
            }
        }
    }

    private void PortwatchLaunchRepository_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: LaunchCatalogEntry { Build: { Repo: { } repo } } })
            if (BuildLaunchRepoUrl(repo) is { } url) Platforms.Current.OpenUrl(url);
    }

    private static string? BuildLaunchRepoUrl(string? repo)
    {
        if (string.IsNullOrWhiteSpace(repo)) return null;
        var value = repo.Trim();
        if (System.Text.RegularExpressions.Regex.IsMatch(value, @"\A[A-Za-z0-9_.-]+/[A-Za-z0-9_.-]+\z"))
            return "https://github.com/" + value;
        if (Uri.TryCreate(value, UriKind.Absolute, out var uri)
            && uri.Scheme == Uri.UriSchemeHttps
            && uri.Query.Length == 0 && uri.Fragment.Length == 0
            && System.Text.RegularExpressions.Regex.IsMatch(uri.Host, @"\A(?:github\.com|codefloe\.com|codeberg\.org|git\.gtahub\.st|git\.larpcity\.xyz|git\.victorybogdy\.com)\z", System.Text.RegularExpressions.RegexOptions.IgnoreCase)
            && System.Text.RegularExpressions.Regex.IsMatch(uri.AbsolutePath.TrimEnd('/'), @"\A/[A-Za-z0-9_.-]+/[A-Za-z0-9_.-]+\z"))
            return uri.GetLeftPart(UriPartial.Path).TrimEnd('/');
        if (System.Text.RegularExpressions.Regex.IsMatch(value, @"\A(?:github\.com|codefloe\.com|codeberg\.org|git\.gtahub\.st|git\.larpcity\.xyz|git\.victorybogdy\.com)/[A-Za-z0-9_.-]+/[A-Za-z0-9_.-]+\z", System.Text.RegularExpressions.RegexOptions.IgnoreCase))
            return "https://" + value;
        if (System.Text.RegularExpressions.Regex.IsMatch(value, @"\Arad:[z1-9A-HJ-NP-Za-km-z]{10,80}@iris\.radicle\.network\z", System.Text.RegularExpressions.RegexOptions.IgnoreCase))
            return "https://radicle.network/nodes/iris.radicle.network/" + value.Split('@')[0];
        return null;
    }

    private static string LaunchCreator(PortwatchLeaderboardBuild build)
    {
        if (build.Id.Equals("victory-bogdy", StringComparison.OrdinalIgnoreCase)) return "By Bogdy";
        if (string.IsNullOrWhiteSpace(build.Repo)) return "Creator not listed";
        var value = build.Repo.Trim().TrimEnd('/');
        if (Uri.TryCreate(value, UriKind.Absolute, out var uri) && uri.Scheme is "https" or "http")
            value = uri.AbsolutePath.Trim('/');
        var parts = value.Split('/', StringSplitOptions.RemoveEmptyEntries);
        var owner = parts.Length >= 3 && parts[0].Contains('.') ? parts[1] : parts.FirstOrDefault();
        return string.IsNullOrWhiteSpace(owner) ? "Creator not listed" : "By " + owner;
    }
}
