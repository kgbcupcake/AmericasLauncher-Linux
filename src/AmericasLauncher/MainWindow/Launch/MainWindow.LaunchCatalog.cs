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
    /// <param name="Pengvin">PengVIn's card: installed by its own signed installer and opened in its own launcher.</param>
    private sealed record LaunchCatalogEntry(PortwatchLeaderboardBuild Build, RunnerProfile? Profile, CnfRunner? Cnf, bool Pengvin = false)
    {
        public bool Supported => Profile != null || Cnf != null || Pengvin;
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
        }
    }

    private void RenderPortwatchRunnerCards()
    {
        RenderYourRunnerCards();   // an install or uninstall changes what Your runners lists too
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
        // NVIDIA and AMD put the runners recommended for that card first, in upstream's order (v3.5.3 Home).
        if (RecommendedFor(_launchCatalogFilter) is { } recommended)
            filtered = filtered.OrderBy(e => Array.FindIndex(recommended, id => id.Equals(e.Build.Id, StringComparison.OrdinalIgnoreCase)) is var i and >= 0 ? i : int.MaxValue)
                .ThenBy(e => e.Build.Rank).ToList();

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

    /// <summary>Upstream v3.5.3's recommended runners: NVIDIA Larp More Better, Vodka, Larpcity; AMD VIctory - Bogdy, Vodka-RDNA, Larp-AMD, Larpcity.</summary>
    private static readonly string[] RecommendedNvidia = ["larp-more-better", "vodka", "larpcity"];
    private static readonly string[] RecommendedAmd = ["victory-bogdy", "vodka-rdna", "larp-amd", "larpcity"];

    private static string[]? RecommendedFor(string filter) => filter switch { "nvidia" => RecommendedNvidia, "amd" => RecommendedAmd, _ => null };

    /// <summary>"RECOMMENDED FOR NVIDIA · " when the NVIDIA or AMD filter is on and the runner is one it recommends.</summary>
    private string RecommendedPrefix(PortwatchLeaderboardBuild build) =>
        RecommendedFor(_launchCatalogFilter) is { } ids && ids.Contains(build.Id, StringComparer.OrdinalIgnoreCase)
            ? $"RECOMMENDED FOR {_launchCatalogFilter.ToUpperInvariant()}  ·  " : "";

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
        var knownIds = _launchCatalog.Select(b => b.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var filter = new TextBox { Watermark = "Search runners or repositories", Height = 38, MaxLength = 120 };
        var tabs = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 7 };
        var cards = new WrapPanel { ItemWidth = 300 };
        var count = new TextBlock { FontSize = 12, Foreground = Dialogs.Hex("#94A3B8"), VerticalAlignment = VerticalAlignment.Center };
        var visibleCount = new TextBlock { FontSize = 11.5, Foreground = Dialogs.Hex("#94A3B8"), VerticalAlignment = VerticalAlignment.Center };
        var activeFilter = "all";

        void UpdateCount() => count.Text = $"{selected.Count(knownIds.Contains)} of {_launchCatalog.Count} runners on Launch";
        void RenderChoices()
        {
            tabs.Children.Clear();
            foreach (var (key, label, total) in new[]
            {
                ("all", "All", _launchCatalog.Count),
                ("selected", "On Launch", _launchCatalog.Count(b => selected.Contains(b.Id))),
                ("supported", "Supported", _launchCatalog.Count(b => BuildLaunchCatalogEntry(b).Supported))
            })
            {
                var tab = new Button
                {
                    Content = $"{label} · {total}", Tag = key,
                    Theme = Dialogs.Theme(activeFilter == key ? "PatriotBlueButton" : "SecondaryButton"),
                    Padding = new Thickness(13, 6)
                };
                tab.Click += (_, _) => { activeFilter = key; RenderChoices(); };
                tabs.Children.Add(tab);
            }

            cards.Children.Clear();
            var query = filter.Text?.Trim() ?? "";
            var matches = _launchCatalog.Where(b =>
                (query.Length == 0 || b.Name.Contains(query, StringComparison.OrdinalIgnoreCase)
                    || (b.Repo?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false))
                && (activeFilter == "all" || activeFilter == "selected" && selected.Contains(b.Id)
                    || activeFilter == "supported" && BuildLaunchCatalogEntry(b).Supported)).ToList();
            foreach (var build in matches)
            {
                var cover = new Grid { Height = 112, Background = PortwatchLarpBasedArt(build) ?? Dialogs.Hex("#45203F"), ClipToBounds = true };
                if (!string.IsNullOrWhiteSpace(build.IconUrl))
                {
                    var image = new Image { Stretch = Stretch.Uniform, Margin = new Thickness(40, 12) };
                    cover.Children.Add(image);
                    _ = LoadPortwatchImageAsync(image, build.IconUrl);
                }
                cover.Children.Add(new Border { Background = Dialogs.Hex("#970C0814") });
                cover.Children.Add(new TextBlock
                {
                    Text = $"#{build.Rank} PORTWATCH", FontSize = 10, FontWeight = FontWeight.Bold,
                    Foreground = Brushes.White, Margin = new Thickness(12), VerticalAlignment = VerticalAlignment.Top
                });
                cover.Children.Add(new TextBlock
                {
                    Text = $"{build.Score:0.#}%", FontSize = 11, FontWeight = FontWeight.Bold,
                    Foreground = Dialogs.Hex("#8BE0BC"), Margin = new Thickness(12),
                    HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top
                });
                cover.Children.Add(new TextBlock
                {
                    Text = build.Name, FontSize = 19, FontWeight = FontWeight.Bold, Foreground = Brushes.White,
                    TextTrimming = TextTrimming.CharacterEllipsis, Margin = new Thickness(12, 0, 12, 10),
                    VerticalAlignment = VerticalAlignment.Bottom
                });
                var body = new StackPanel { Margin = new Thickness(12, 10, 12, 12), Spacing = 6 };
                var entry = BuildLaunchCatalogEntry(build);
                body.Children.Add(new TextBlock
                {
                    Text = entry.Supported ? "SUPPORTED BY THIS LAUNCHER" : build.Status.ToUpperInvariant(),
                    FontSize = 10, FontWeight = FontWeight.Bold,
                    Foreground = Dialogs.Hex(entry.Supported ? "#8BE0BC" : "#C6B4CD")
                });
                body.Children.Add(new TextBlock
                {
                    Text = $"{LaunchCreator(build)}  ·  {build.Testers} testers{(string.IsNullOrWhiteSpace(build.Repo) ? "  ·  no repository" : "")}", FontSize = 11,
                    Foreground = Dialogs.Hex("#AFA3BB"), TextTrimming = TextTrimming.CharacterEllipsis
                });
                ToolTip.SetTip(body.Children[^1], build.Repo ?? "No repository available");
                var check = new CheckBox
                {
                    Content = "Show on Launch", IsChecked = selected.Contains(build.Id),
                    HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 4, 0, 0)
                };
                check.IsCheckedChanged += (_, _) =>
                {
                    if (check.IsChecked == true) selected.Add(build.Id); else selected.Remove(build.Id);
                    UpdateCount();
                    if (activeFilter == "selected" && check.IsChecked != true) RenderChoices();
                    else if (tabs.Children.OfType<Button>().FirstOrDefault(tab => Equals(tab.Tag, "selected")) is { } selectedTab)
                        selectedTab.Content = $"On Launch · {_launchCatalog.Count(b => selected.Contains(b.Id))}";
                };
                body.Children.Add(check);
                var contents = new StackPanel();
                contents.Children.Add(cover);
                contents.Children.Add(body);
                cards.Children.Add(new Border
                {
                    Width = 286, Margin = new Thickness(0, 0, 12, 12), Background = Dialogs.Hex("#E0212838"),
                    BorderBrush = Dialogs.Hex("#2E3A52"), BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(12), ClipToBounds = true, Child = contents
                });
            }
            visibleCount.Text = $"Showing {matches.Count} runners";
            if (matches.Count == 0)
                cards.Children.Add(new TextBlock { Text = "No runners match this search or filter.", Foreground = Dialogs.Hex("#94A3B8"), Margin = new Thickness(8, 18) });
            UpdateCount();
        }
        filter.TextChanged += (_, _) => RenderChoices();

        var save = new Button { Content = "Save selection", Theme = Dialogs.Theme("PatriotBlueButton"), Padding = new Thickness(14, 7) };
        var cancel = new Button { Content = "Cancel", Theme = Dialogs.Theme("SecondaryButton"), Padding = new Thickness(14, 7) };
        var header = new StackPanel { Spacing = 3 };
        header.Children.Add(new TextBlock { Text = "Manage Launch runners", FontSize = 24, FontWeight = FontWeight.Bold, Foreground = Dialogs.Hex("#F8FAFC") });
        header.Children.Add(new TextBlock { Text = "Choose which PortWatch runners appear on the Launch page.", FontSize = 12.5, Foreground = Dialogs.Hex("#94A3B8") });
        var searchRow = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto"), Margin = new Thickness(0, 0, 0, 4) };
        searchRow.Children.Add(filter);
        Grid.SetColumn(visibleCount, 1);
        visibleCount.Margin = new Thickness(14, 0, 0, 0);
        searchRow.Children.Add(visibleCount);
        var toolbar = new StackPanel { Spacing = 12 };
        toolbar.Children.Add(header);
        toolbar.Children.Add(tabs);
        toolbar.Children.Add(searchRow);
        var footer = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto,Auto"), Margin = new Thickness(0, 12, 0, 0) };
        footer.Children.Add(count);
        Grid.SetColumn(cancel, 1); cancel.Margin = new Thickness(0, 0, 8, 0); footer.Children.Add(cancel);
        Grid.SetColumn(save, 2); footer.Children.Add(save);
        var content = new Grid { RowDefinitions = new RowDefinitions("Auto,*,Auto"), Margin = new Thickness(20) };
        content.Children.Add(toolbar);
        var scroll = new ScrollViewer { Content = cards, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        Grid.SetRow(scroll, 1); content.Children.Add(scroll);
        Grid.SetRow(footer, 2); content.Children.Add(footer);
        var dialog = Dialogs.NewWindow("Manage Launch runners", 1000, 740);
        dialog.MinWidth = 650;
        dialog.MinHeight = 480;
        dialog.Content = content;
        RenderChoices();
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
        // A repository the player set with Update repository wins over PortWatch's.
        if (LaunchRepoOverride(build.Id) is { } custom)
            build = build with { Repo = custom };
        // PortWatch can omit the repository even when its stable build id is known. Keep this main-page
        // repository action useful after VIctory - Bogdy moved from GTAHub to its official Gitea.
        if (string.Equals(build.Id, "victory-bogdy", StringComparison.OrdinalIgnoreCase)
            && string.IsNullOrWhiteSpace(build.Repo))
            build = build with { Repo = BogdyPackage.PageUrl };
        if (PengvinService.Available && PengvinService.IsPengvin(build.Id, build.Repo)) return new(build, null, null, Pengvin: true);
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
        if (id is "vodka" || repo is "github.com/skuza-oss/vodka" or "git.gtahub.st/skuza/vodka") return CnfRunner.Vodka;
        if (id is "vodka-rdna" || repo is "github.com/vglalala/vodka-rdna" or "git.gtahub.st/github/vglalala--vodka-rdna") return CnfRunner.VodkaRdna;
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
        if (entry.Pengvin) return PengvinService.InstalledExe() != null;
        if (entry.Profile is { } profile) return RunnerInstalled(profile);
        if (entry.Cnf is not { } runner) return false;
        var previous = CnfActive;
        try { CnfActive = runner; return CnfInstalled; }
        finally { CnfActive = previous; }
    }

    private bool IsLaunchCatalogRunning(LaunchCatalogEntry entry) => !entry.Pengvin && entry.Profile is { } profile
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
            Text = IsLaunchCatalogRunning(entry) ? "RUNNING" : RecommendedPrefix(build) + (entry.Supported ? "SUPPORTED BY THIS LAUNCHER" : build.Status.ToUpperInvariant()),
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

        var buttons = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto"), RowDefinitions = new RowDefinitions("Auto,Auto") };
        var sourceButton = new Button
        {
            Content = LaunchCardRepoUrl(build) == null ? "Repository unavailable" : "View repository ↗",
            Theme = Dialogs.Theme("SecondaryButton"), Padding = new Thickness(9, 5), Tag = entry,
            IsEnabled = LaunchCardRepoUrl(build) != null
        };
        sourceButton.Click += PortwatchLaunchRepository_Click;
        buttons.Children.Add(sourceButton);

        if (entry.Supported)
        {
            var installing = entry.Pengvin ? _pengvinStage : null;
            var primary = new Button
            {
                Content = installing ?? (IsLaunchCatalogRunning(entry) ? "Stop" : IsLaunchCatalogInstalled(entry) ? "Play" : "Install / Update"),
                Theme = Dialogs.Theme(IsLaunchCatalogRunning(entry) ? "PatriotRedButton" : IsLaunchCatalogInstalled(entry) ? "PlayButton" : "PatriotBlueButton"),
                Padding = new Thickness(10, 5), Tag = entry, Margin = new Thickness(6, 0, 0, 0),
                IsEnabled = entry.Pengvin ? installing == null : !_cnfBusy
            };
            if (entry.Pengvin)
                ToolTip.SetTip(primary, IsLaunchCatalogInstalled(entry)
                    ? "Opens PengVIn's own launcher. It keeps PengVIn up to date."
                    : "Installs PengVIn with its signed installer. It builds from source, which takes a while.");
            if (IsInstallingRunner(entry.Profile))
            {
                // Its Install / Update is running: the button stops it (the download, or the build).
                primary.Content = "Stop install";
                primary.Theme = Dialogs.Theme("PatriotRedButton");
                primary.IsEnabled = true;
                ToolTip.SetTip(primary, "Stops the download or the build. Install / Update starts again where it stopped.");
                primary.Click += (_, _) => StopRunnerInstall();
            }
            else primary.Click += IsLaunchCatalogInstalled(entry) ? PortwatchLaunchPlay_Click : PortwatchLaunchInstall_Click;
            Grid.SetColumn(primary, 1);
            buttons.Children.Add(primary);
        }
        else if (LaunchCardRepoUrl(build) is { } repoUrl)
        {
            // Not one of the player's runners yet: Install adds it and installs it (its release, else a build).
            var install = new Button
            {
                Content = "Install", Theme = Dialogs.Theme("PatriotBlueButton"), Padding = new Thickness(10, 5),
                Margin = new Thickness(6, 0, 0, 0), IsEnabled = _installCts == null && !_cnfBusy
            };
            ToolTip.SetTip(install, "Adds this runner to Your runners and installs it: its newest published release, or a build from its source when it publishes none.");
            install.Click += (_, _) => _ = AddAndInstallRunnerAsync(build.Name, repoUrl);
            Grid.SetColumn(install, 1);
            buttons.Children.Add(install);
        }
        var updateRepo = new Button
        {
            Content = "Update repository", Theme = Dialogs.Theme("SecondaryButton"), Padding = new Thickness(9, 4),
            Tag = entry, Margin = new Thickness(0, 6, 0, 0), HorizontalAlignment = HorizontalAlignment.Stretch,
            HorizontalContentAlignment = HorizontalAlignment.Center, FontSize = 11.5
        };
        ToolTip.SetTip(updateRepo, LaunchRepoOverride(build.Id) != null
            ? "This card uses a repository you set. Change it or go back to PortWatch's."
            : "Point this card at a different repository");
        updateRepo.Click += (_, _) => UpdateLaunchRepository(entry);
        Grid.SetRow(updateRepo, 1);
        Grid.SetColumnSpan(updateRepo, 2);
        buttons.Children.Add(updateRepo);
        body.Children.Add(buttons);
        card.Children.Add(body);
        var cardBorder = new Border
        {
            Width = 286, Margin = new Thickness(0, 0, 12, 12), Background = new SolidColorBrush(Color.Parse("#18131E")),
            BorderBrush = new SolidColorBrush(Color.Parse("#39253E")), BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(12), ClipToBounds = true, Child = card
        };
        // Right-click anywhere on the card: the same menu as ···, so the player installs, updates or removes it themselves.
        // A plain click on the card does nothing: it used to open the runner's settings, which for a runner from a
        // repository is the launcher's own Settings page. Settings stays in the menu.
        cardBorder.ContextMenu = BuildLaunchCatalogMenu(entry);
        return cardBorder;
    }

    /// <summary>
    /// The menu of a community card (its ··· and a right-click): Install, or Play / Update / Settings / Uninstall once it is
    /// installed; a runner this launcher does not know yet can be added to Your runners from its repository.
    /// </summary>
    private ContextMenu BuildLaunchCatalogMenu(LaunchCatalogEntry entry)
    {
        var menu = new ContextMenu();
        void Add(string name, Action action)
        {
            var item = new MenuItem { Header = name, IsEnabled = !_cnfBusy || entry.Pengvin };
            item.Click += (_, _) => action();
            menu.Items.Add(item);
        }
        var asButton = new Button { Tag = entry };

        if (entry.Pengvin)
        {
            if (IsLaunchCatalogInstalled(entry))
            {
                Add("Open launcher", OpenPengvinLauncher);
                Add("Uninstall runner", () => _ = UninstallPengvinAsync());
            }
            else Add("Install runner", () => PortwatchLaunchInstall_Click(asButton, new RoutedEventArgs()));
        }
        else if (entry.Supported)
        {
            if (IsLaunchCatalogInstalled(entry))
            {
                Add(IsLaunchCatalogRunning(entry) ? "Stop" : "Play", () => PortwatchLaunchPlay_Click(asButton, new RoutedEventArgs()));
                Add("Update runner", () => PortwatchLaunchInstall_Click(asButton, new RoutedEventArgs()));
                Add("Settings", () => OpenLaunchRunnerSettings(entry));
                if (entry.Cnf is { } cnf)
                    Add("Uninstall runner", () => UninstallCnfRunner(cnf));
                else if (entry.Profile is { } profile)
                    Add("Uninstall runner", () => _ = UninstallProfileRunnerAsync(profile));
            }
            else Add("Install runner", () => PortwatchLaunchInstall_Click(asButton, new RoutedEventArgs()));
        }
        else if (LaunchCardRepoUrl(entry.Build) is { } repoUrl)
        {
            Add("Install runner", () => _ = AddAndInstallRunnerAsync(entry.Build.Name, repoUrl));
            Add("Add to my runners…", () => _ = AddCustomRunnerAsync(entry.Build.Name, repoUrl));
        }

        if (menu.Items.Count > 0) menu.Items.Add(new Separator());
        Add("Update repository…", () => UpdateLaunchRepository(entry));
        Add("Remove from Launch page", () => RemovePortwatchLaunchRunner(entry.Build.Id));
        return menu;
    }

    /// <summary>Uninstalls a Larp Based runner (its page asks first and keeps saves, settings and mods).</summary>
    private void UninstallCnfRunner(CnfRunner cnf)
    {
        CnfSelectRunner(cnf);
        CnfUninstall_Click(null, new RoutedEventArgs());
    }

    /// <summary>Deletes a runner's downloaded and built files after asking; it stays listed and can be installed again.</summary>
    private async Task UninstallProfileRunnerAsync(RunnerProfile profile)
    {
        if (_launchProfile?.Id == profile.Id && _launchCts != null)
        {
            await LocBox.Show($"{profile.Name} is running. Stop it first.", "Runners", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var answer = await LocBox.Show(
            $"Uninstall {profile.Name}? Its downloaded and built files are deleted:\n\n{Win(RunnerService.SourceDir(profile))}\n\n" +
            "It stays on the Launch page, so you can install it again at any time.",
            "Uninstall this runner", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (answer != MessageBoxResult.Yes) return;
        DeleteRunner_Click(new Button { Tag = profile }, new RoutedEventArgs());
    }

    private void OpenLaunchRunnerSettings(LaunchCatalogEntry entry)
    {
        if (entry.Pengvin)
        {
            if (PengvinService.InstalledExe() != null) OpenPengvinLauncher();
        }
        else if (entry.Cnf is { } cnf)
        {
            CnfSelectRunner(cnf);
            CnfNavButton.IsChecked = true;
        }
        else if (entry.Profile is { } profile)
            OpenRunnerSettings_Click(new Button { Tag = profile }, new RoutedEventArgs());
    }

    private string? LaunchRepoOverride(string buildId) =>
        _config.PortwatchLaunchRepoOverrides.TryGetValue(buildId.ToLowerInvariant(), out var repo) && !string.IsNullOrWhiteSpace(repo) ? repo : null;

    /// <summary>Update repository: sets (or clears) the repository a Launch card links to and matches runners by.</summary>
    private async void UpdateLaunchRepository(LaunchCatalogEntry entry)
    {
        var id = entry.Build.Id;
        var portwatchRepo = _launchCatalog.FirstOrDefault(b => b.Id.Equals(id, StringComparison.OrdinalIgnoreCase))?.Repo;
        var custom = LaunchRepoOverride(id);
        var box = new TextBox
        {
            Text = custom ?? entry.Build.Repo ?? "", Watermark = "owner/name or https://github.com/owner/name",
            MaxLength = 300, Height = 38, Margin = new Thickness(0, 10, 0, 6)
        };
        var error = new TextBlock { FontSize = 12, Foreground = Dialogs.Hex("#F87171"), TextWrapping = TextWrapping.Wrap, IsVisible = false };
        var body = new List<Control>
        {
            new TextBlock { Text = $"Update repository · {entry.Build.Name}", FontSize = 20, FontWeight = FontWeight.Bold },
            new TextBlock
            {
                Text = "The repository this card links to and matches your runners by. " +
                       "GitHub, Codeberg, Codefloe, GTAHub, LarpCity, VIctory - Bogdy and Radicle (rad:…@iris.radicle.network) repositories are accepted.",
                FontSize = 12.5, Foreground = Dialogs.Hex("#94A3B8"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 6, 0, 0)
            },
            box,
            error,
            new TextBlock
            {
                Text = "PortWatch lists: " + (string.IsNullOrWhiteSpace(portwatchRepo) ? "no repository" : portwatchRepo),
                FontSize = 11.5, Foreground = Dialogs.Hex("#94A3B8"), TextWrapping = TextWrapping.Wrap
            }
        };
        var save = Dialogs.NewButton("Save", true);
        var reset = Dialogs.NewButton("Use PortWatch's", false);
        reset.Margin = new Thickness(0, 0, 8, 0);
        reset.IsEnabled = custom != null;
        var cancel = Dialogs.NewButton("Cancel", false);
        cancel.Margin = new Thickness(0, 0, 8, 0);
        var dialog = Dialogs.NewWindow("Update repository", 560, 0);
        dialog.SizeToContent = SizeToContent.Height;
        dialog.Content = Dialogs.Layout(body, reset, cancel, save);

        string? result = null; // null = cancelled, "" = back to PortWatch's, otherwise the new repository
        void Save()
        {
            var value = (box.Text ?? "").Trim();
            if (UserLaunchRepoUrl(value) is not { } url)
            {
                error.Text = "That isn't a link this launcher can open. Use owner/name, a website like git.example.com/owner/name, or an https:// link.";
                error.IsVisible = true;
                return;
            }
            // owner/name and Radicle ids stay as typed; any other address is kept as its full https link.
            result = BuildLaunchRepoUrl(value) != null ? value : url;
            dialog.Close();
        }
        save.Click += (_, _) => Save();
        reset.Click += (_, _) => { result = ""; dialog.Close(); };
        cancel.Click += (_, _) => dialog.Close();
        box.KeyDown += (_, e) => { if (e.Key == Key.Enter) { e.Handled = true; Save(); } };
        dialog.Opened += (_, _) => { box.Focus(); box.SelectAll(); };
        await Dialogs.ShowAsync(dialog, this);
        if (result == null) return;

        var key = id.ToLowerInvariant();
        if (result.Length == 0 || NormalizeRepo(result) == NormalizeRepo(portwatchRepo))
        {
            _config.PortwatchLaunchRepoOverrides.Remove(key);
            Log($"[Launch] {entry.Build.Name}: back to PortWatch's repository.");
        }
        else
        {
            _config.PortwatchLaunchRepoOverrides[key] = result;
            Log($"[Launch] {entry.Build.Name}: repository set to {result}.");
        }
        _configService.Save(_config);
        RenderPortwatchRunnerCards();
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
        if (entry.Pengvin)
        {
            _ = InstallPengvinAsync();
            return;
        }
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
        if (entry.Pengvin)
        {
            OpenPengvinLauncher();
            return;
        }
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
        if (sender is Button { Tag: LaunchCatalogEntry { Build: var build } } && LaunchCardRepoUrl(build) is { } url)
            Platforms.Current.OpenUrl(url);
    }

    /// <summary>The page View repository opens: a repository the player set may be on any https website
    /// (some runners host their own); PortWatch's own entries stay limited to the known code hosts.</summary>
    private string? LaunchCardRepoUrl(PortwatchLeaderboardBuild build) =>
        LaunchRepoOverride(build.Id) != null ? UserLaunchRepoUrl(build.Repo) : BuildLaunchRepoUrl(build.Repo);

    /// <summary>A repository typed by the player: anything BuildLaunchRepoUrl knows, or any https website
    /// ("git.example.com/owner/name" gets https:// added). Plain http, logins in the link and local addresses are refused.</summary>
    private static string? UserLaunchRepoUrl(string? repo)
    {
        if (BuildLaunchRepoUrl(repo) is { } known) return known;
        if (string.IsNullOrWhiteSpace(repo)) return null;
        var value = repo.Trim();
        if (!value.Contains("://", StringComparison.Ordinal)) value = "https://" + value;
        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps
            || uri.UserInfo.Length > 0 || uri.HostNameType != UriHostNameType.Dns || !uri.Host.Contains('.')
            || uri.Host.EndsWith(".local", StringComparison.OrdinalIgnoreCase) || uri.Host.EndsWith(".localhost", StringComparison.OrdinalIgnoreCase))
            return null;
        return uri.GetLeftPart(UriPartial.Path).TrimEnd('/');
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
        {
            value = uri.AbsolutePath.Trim('/');
            if (value.Length == 0) return "From " + uri.Host; // a runner's own website
        }
        var parts = value.Split('/', StringSplitOptions.RemoveEmptyEntries);
        var owner = parts.Length >= 3 && parts[0].Contains('.') ? parts[1] : parts.FirstOrDefault();
        return string.IsNullOrWhiteSpace(owner) ? "Creator not listed" : "By " + owner;
    }
}
