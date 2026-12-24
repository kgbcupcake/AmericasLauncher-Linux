// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using AmericasLauncher.Platform;
using AmericasLauncher.Services;

namespace AmericasLauncher.Controls;

/// <summary>A Portwatch-style browser for GTA6 Mods' public catalog, with links to the site's mod details.</summary>
internal sealed class Gta6ModsBrowser : UserControl
{
    private sealed record RunnerChoice(string Build, string Name)
    {
        public override string ToString() => Name;
    }
    private sealed record Choice(int? Id, string Name)
    {
        public override string ToString() => Name;
    }

    private readonly Gta6ModsCatalog _catalog = new();
    private readonly Func<IReadOnlyList<PortwatchRunner>> _runners;
    private readonly Func<Gta6ModsItem, string, string, Task> _installFile;
    // The search text comes from the Mods page's header (SetSearch); this box is not shown.
    private readonly TextBox _search = new() { MaxLength = 120 };
    private readonly ComboBox _category = ModCatalogKit.Dropdown(150);
    private readonly ComboBox _compat = ModCatalogKit.Dropdown(150);
    private readonly ComboBox _state = ModCatalogKit.Dropdown(150);
    private readonly ComboBox _sort = ModCatalogKit.Dropdown(150);
    private readonly DispatcherTimer _searchTimer = new() { Interval = TimeSpan.FromMilliseconds(150) };
    private readonly Dictionary<int, int> _categoryCounts = new();
    private readonly ComboBox _runner = ModCatalogKit.Dropdown(160);
    private readonly StackPanel _cards = new();
    private readonly StackPanel _moreFilters = new() { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 10, 0, 0), IsVisible = false };
    private readonly StackPanel _actions = new() { Margin = new Thickness(18, 0, 18, 18) };
    private readonly TextBlock _count = new() { FontSize = 11, Foreground = Hex("#CBD5E1") };
    private readonly TextBlock _status = new() { FontSize = 12, Foreground = Hex("#FBBF24"), TextWrapping = TextWrapping.Wrap };
    private readonly TextBlock _pageText = new() { FontSize = 12, Foreground = Hex("#CBD5E1"), VerticalAlignment = VerticalAlignment.Center };
    private readonly Button _previous = Btn("Previous", false);
    private readonly Button _next = Btn("Next", false);
    private readonly Button _refresh = ModCatalogKit.Link("Refresh");
    private readonly StackPanel _detailsContent = new();
    private readonly Border _detailsCard;
    private CancellationTokenSource? _request;
    private CancellationTokenSource? _waiting;
    private Gta6ModsItem? _selected;
    private readonly TextBlock _waitText = new() { FontSize = 12, Foreground = Hex("#FBBF24"), TextWrapping = TextWrapping.Wrap, IsVisible = false };
    private int _page = 1;
    private int _total;
    private int _allTotal;
    private bool _initialized;

    private static IBrush Hex(string value) => Dialogs.Hex(value);
    private static Button Btn(string label, bool primary) => new()
    {
        Content = label, Theme = Dialogs.Theme(primary ? "PatriotBlueButton" : "SecondaryButton"),
        Padding = new Thickness(12, 6), Margin = new Thickness(0, 0, 8, 0)
    };
    private static Border Panel(Control child, Thickness padding) => new()
    {
        Background = Hex("#E0212838"), BorderBrush = Hex("#2E3A52"), BorderThickness = new Thickness(1),
        CornerRadius = new CornerRadius(12), Padding = padding, Child = child
    };

    internal Gta6ModsBrowser(Func<IReadOnlyList<PortwatchRunner>> runners,
        Func<Gta6ModsItem, string, string, Task> installFile)
    {
        _runners = runners;
        _installFile = installFile;
        _category.Items.Add(new Choice(null, "All categories"));
        foreach (var category in Gta6ModsCategory.All) _category.Items.Add(new Choice(category.Id, category.Name));
        _category.SelectedIndex = 0;
        // GTA6 Mods publishes no runner reports, so there is nothing to filter by; the box stays for a matching bar.
        _compat.Items.Add("All compatibility");
        _compat.SelectedIndex = 0;
        _compat.IsEnabled = false;
        ToolTip.SetTip(_compat, "GTA6 Mods does not publish runner compatibility reports.");
        _state.Items.Add("All install status");
        _state.Items.Add("Installed");
        _state.Items.Add("Not installed");
        _state.SelectedIndex = 0;
        foreach (var sort in new[] { "Most rated", "Most liked", "Newest", "Name" }) _sort.Items.Add("Sort: " + sort);
        _sort.SelectedIndex = 2;
        _runner.Margin = new Thickness(0);
        _sort.Margin = new Thickness(0);
        ToolTip.SetTip(_runner, "The runner Install puts the mod into.");
        RefreshRunners();
        _detailsContent.Children.Add(new TextBlock
        {
            Text = "Select a mod to see its details.", Foreground = ModCatalogKit.Dim, Margin = new Thickness(22),
            TextWrapping = TextWrapping.Wrap
        });
        var side = new Grid { RowDefinitions = new RowDefinitions("*,Auto") };
        side.Children.Add(new ScrollViewer { Content = _detailsContent, VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto });
        Grid.SetRow(_actions, 1);
        side.Children.Add(_actions);
        _detailsCard = ModCatalogKit.Card(side, new Thickness(0));
        Content = BuildLayout();

        _searchTimer.Tick += (_, _) => { _searchTimer.Stop(); _page = 1; _ = ReloadAsync(); };
        _search.TextChanged += (_, _) => { if (_initialized) { _searchTimer.Stop(); _searchTimer.Start(); } };
        _search.KeyDown += (_, e) => { if (e.Key == Key.Enter) { _searchTimer.Stop(); _page = 1; _ = ReloadAsync(); } };
        _category.SelectionChanged += (_, _) => { if (_initialized) { _page = 1; _ = ReloadAsync(); } };
        _state.SelectionChanged += (_, _) => { if (_initialized) { _page = 1; _ = ReloadAsync(); } };
        _sort.SelectionChanged += (_, _) => { if (_initialized) { _page = 1; _ = ReloadAsync(); } };
        _refresh.Click += (_, _) => _ = RefreshSnapshotAsync();
        _runner.SelectionChanged += (_, _) => { if (_selected is { } mod && !_refreshingRunners) ShowDetails(mod); };
        _previous.Click += (_, _) => { if (_page > 1) { _page--; _ = ReloadAsync(); } };
        _next.Click += (_, _) => { if (_page * 24 < _total) { _page++; _ = ReloadAsync(); } };
        UpdatePager();
    }

    /// <summary>The Mods page's search box.</summary>
    internal void SetSearch(string text)
    {
        if ((_search.Text ?? "") != text) _search.Text = text;
    }

    internal Task InitializeAsync()
    {
        if (_initialized) return Task.CompletedTask;
        _initialized = true;
        _snapshot = Gta6ModsCatalog.LoadCache();
        _ = ReloadAsync();
        _ = EnsureStatsAsync();
        if (_snapshot == null || DateTimeOffset.UtcNow - _snapshot.Saved > TimeSpan.FromMinutes(30))
            _ = RefreshSnapshotAsync();
        return Task.CompletedTask;
    }

    private bool _refreshingRunners;

    private void RefreshRunners()
    {
        _refreshingRunners = true;
        try { FillRunners(); }
        finally { _refreshingRunners = false; }
    }

    private void FillRunners()
    {
        var previous = (_runner.SelectedItem as RunnerChoice)?.Build;
        _runner.Items.Clear();
        foreach (var runner in _runners()) _runner.Items.Add(new RunnerChoice(runner.Build, runner.Name));
        _runner.SelectedItem = _runner.Items.OfType<RunnerChoice>().FirstOrDefault(r => r.Build == previous)
            ?? _runner.Items.OfType<RunnerChoice>().FirstOrDefault();
        _runner.IsEnabled = _runner.Items.Count > 0;
    }

    private Control BuildLayout()
    {
        var root = new Grid { RowDefinitions = new RowDefinitions("*,Auto") };

        // Filter bar, as on the Portwatch catalog.
        var filterGrid = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto") };
        var filterLabel = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 9, Margin = new Thickness(6, 0, 18, 0), VerticalAlignment = VerticalAlignment.Center };
        filterLabel.Children.Add(ModCatalogKit.Icon(ModCatalogKit.Filter, 14, ModCatalogKit.Bright));
        filterLabel.Children.Add(new TextBlock { Text = "Filters", FontSize = 14, FontWeight = FontWeight.Bold, Foreground = ModCatalogKit.Bright, VerticalAlignment = VerticalAlignment.Center });
        filterGrid.Children.Add(filterLabel);
        var dropdowns = new WrapPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        dropdowns.Children.Add(_category);
        dropdowns.Children.Add(_compat);
        dropdowns.Children.Add(_state);
        Grid.SetColumn(dropdowns, 1);
        filterGrid.Children.Add(dropdowns);
        var expand = ModCatalogKit.Square(ModCatalogKit.ChevronDown, 32);
        expand.BorderBrush = Brushes.Transparent;
        ToolTip.SetTip(expand, "More: the GTA6 Mods site and Refresh.");
        expand.Click += (_, _) =>
        {
            _moreFilters.IsVisible = !_moreFilters.IsVisible;
            expand.Content = ModCatalogKit.Icon(_moreFilters.IsVisible ? ModCatalogKit.ChevronUp : ModCatalogKit.ChevronDown, 13, ModCatalogKit.Text);
        };
        Grid.SetColumn(expand, 2);
        filterGrid.Children.Add(expand);
        var website = ModCatalogKit.Link("GTA6 Mods website");
        website.Click += (_, _) => ExternalLink.Open("https://gta6-mods.fr/en/mods/");
        _moreFilters.Children.Add(website);
        _moreFilters.Children.Add(_refresh);
        var filterStack = new StackPanel();
        filterStack.Children.Add(filterGrid);
        filterStack.Children.Add(_moreFilters);

        var listHead = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto"), Margin = new Thickness(4, 0, 0, 14) };
        var heading = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        heading.Children.Add(new TextBlock { Text = "GTA6 Mods catalog", FontSize = 19, FontWeight = FontWeight.Bold, Foreground = ModCatalogKit.Bright, VerticalAlignment = VerticalAlignment.Center });
        heading.Children.Add(ModCatalogKit.CountPill(_count));
        listHead.Children.Add(heading);
        Grid.SetColumn(_sort, 2);
        listHead.Children.Add(_sort);
        var list = new Grid { RowDefinitions = new RowDefinitions("Auto,*,Auto") };
        list.Children.Add(listHead);
        _list.Content = _cards;
        _list.HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled;
        Grid.SetRow(_list, 1);
        list.Children.Add(_list);
        var pager = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4, Margin = new Thickness(4, 10, 0, 0) };
        pager.Children.Add(_previous);
        pager.Children.Add(_next);
        pager.Children.Add(_pageText);
        Grid.SetRow(pager, 2);
        list.Children.Add(pager);

        var left = new Grid { RowDefinitions = new RowDefinitions("Auto,14,*") };
        left.Children.Add(ModCatalogKit.Card(filterStack, new Thickness(12, 10)));
        var listCard = ModCatalogKit.Card(list, new Thickness(12, 16, 12, 12));
        Grid.SetRow(listCard, 2);
        left.Children.Add(listCard);

        var body = new Grid { ColumnDefinitions = new ColumnDefinitions("1.3*,18,*") };
        body.Children.Add(left);
        Grid.SetColumn(_detailsCard, 2);
        body.Children.Add(_detailsCard);
        root.Children.Add(body);
        _status.Margin = new Thickness(8, 8, 0, 0);
        Grid.SetRow(_status, 1);
        root.Children.Add(_status);
        return root;
    }

    private Gta6ModsCatalog.Snapshot? _snapshot;
    private readonly ScrollViewer _list = new() { VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto };
    private bool _statsLoading;

    /// <summary>Fetches only ratings/likes when the saved catalog has none, then re-sorts.</summary>
    private async Task EnsureStatsAsync()
    {
        if (_statsLoading || _snapshot is not { Stats.Count: 0 } snapshot) return;
        _statsLoading = true;
        try
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(2));
            var updated = await _catalog.RefreshStatsAsync(snapshot, timeout.Token);
            if (_snapshot == snapshot) { _snapshot = updated; _ = ReloadAsync(); }
        }
        catch (OperationCanceledException) { }
        finally { _statsLoading = false; }
    }

    /// <summary>Re-downloads the whole catalog in the background; the saved copy stays on screen meanwhile.</summary>
    private async Task RefreshSnapshotAsync()
    {
        if (_request != null) return;
        var request = new CancellationTokenSource(TimeSpan.FromMinutes(5));
        _request = request;
        _refresh.IsEnabled = false;
        _status.Text = _snapshot == null
            ? "Loading GTA6 Mods… the site is slow, this can take a minute the first time."
            : "Checking GTA6 Mods for new mods…";
        try
        {
            _snapshot = await _catalog.FetchSnapshotAsync(_snapshot, request.Token);
            _ = ReloadAsync();
            _ = EnsureStatsAsync();
        }
        catch (Exception ex) when (ex is HttpRequestException or IOException or System.Text.Json.JsonException or InvalidDataException or OperationCanceledException)
        {
            _status.Text = _snapshot == null
                ? "Could not load GTA6 Mods (the site is not responding). Try Refresh in a moment."
                : $"Showing the saved catalog from {_snapshot.Saved.ToLocalTime():g}; GTA6 Mods did not respond.";
        }
        finally
        {
            _request = null;
            _refresh.IsEnabled = true;
            request.Dispose();
        }
    }

    /// <summary>Filters, sorts and pages the saved catalog. Instant: no network.</summary>
    private Task ReloadAsync()
    {
        if (_snapshot is not { } snapshot) return Task.CompletedTask;
        var sort = _sort.SelectedIndex switch
        {
            0 => Gta6ModsSort.MostRated,
            1 => Gta6ModsSort.MostLiked,
            3 => Gta6ModsSort.Name,
            _ => Gta6ModsSort.Newest
        };
        // The install-status filter narrows the saved catalog before it is searched, sorted and paged.
        var installed = InstalledIds();
        var shown = _state.SelectedIndex switch
        {
            1 => snapshot with { Mods = snapshot.Mods.Where(m => installed.Contains(m.Id)).ToList() },
            2 => snapshot with { Mods = snapshot.Mods.Where(m => !installed.Contains(m.Id)).ToList() },
            _ => snapshot
        };
        var result = Gta6ModsCatalog.Query(shown, _page, (_category.SelectedItem as Choice)?.Id, _search.Text ?? "", sort);
        _total = result.Total;
        _allTotal = snapshot.Mods.Count;
        _categoryCounts.Clear();
        foreach (var pair in Gta6ModsCatalog.CategoryCounts(snapshot)) _categoryCounts[pair.Key] = pair.Value;
        _cards.Children.Clear();
        _shown = result.Mods;
        // The first mod is shown until the player picks one, highlighted like a picked row.
        var pickFirst = _selected == null && result.Mods.Count > 0;
        if (pickFirst) _selected = result.Mods[0];
        foreach (var mod in result.Mods) _cards.Children.Add(ModRow(mod, installed.Contains(mod.Id)));
        _list.Offset = default;
        _count.Text = $"{_total} mods";
        if (pickFirst) ShowDetails(result.Mods[0]);
        if (snapshot.Stats.Count == 0 && sort is Gta6ModsSort.MostRated or Gta6ModsSort.MostLiked) _ = EnsureStatsAsync();
        if (_request == null)
            _status.Text = result.Mods.Count == 0 ? "No mods found for these filters." : "Select a mod to download and install it.";
        UpdatePager();
        return Task.CompletedTask;
    }

    private IReadOnlyList<Gta6ModsItem> _shown = [];

    /// <summary>The GTA6 Mods ids installed in any runner.</summary>
    private static HashSet<int> InstalledIds() =>
        PortwatchInstalls.Load().Where(i => i.ModId.StartsWith("gta6-mods:", StringComparison.Ordinal))
            .Select(i => int.TryParse(i.ModId["gta6-mods:".Length..], out var id) ? id : -1).ToHashSet();

    private double Stat(Gta6ModsItem mod, int index) =>
        _snapshot?.Stats.TryGetValue(mod.Id, out var v) == true && v.Length > index ? v[index] : 0;

    private static string CategoryGlyph(string category) => category switch
    {
        "Scripts" => ModCatalogKit.Code,
        "Vehicles" or "Paint jobs" => ModCatalogKit.Rocket,
        "Maps" => ModCatalogKit.Layers,
        "Graphics" => ModCatalogKit.Image,
        "Weapons" or "Tools" => ModCatalogKit.Wrench,
        "Player" or "Peds" => ModCatalogKit.Users,
        _ => ModCatalogKit.Cube
    };

    /// <summary>One row of the list: picture, name, category, its rating and likes, and the install state.</summary>
    private Control ModRow(Gta6ModsItem mod, bool installed)
    {
        var (frame, image) = ModCatalogKit.Thumbnail(62, 46, 8);
        if (mod.ImageUrl.Length > 0) _ = MainWindow.Current?.LoadPortwatchImageAsync(image, mod.ImageUrl);
        var chips = new List<Control>();
        if (Stat(mod, 1) > 0) chips.Add(ModCatalogKit.ReportChip($"★ {Stat(mod, 0):0.0} ({Stat(mod, 1):0})", Stat(mod, 0) >= 3.5));
        if (Stat(mod, 2) > 0) chips.Add(ModCatalogKit.ReportChip($"♥ {Stat(mod, 2):0}", true));
        if (chips.Count == 0 && mod.Published != default) chips.Add(ModCatalogKit.ReportChip(mod.Published.ToString("d"), false));
        var menu = ModCatalogKit.MenuButton([("Open on GTA6 Mods", () => ExternalLink.Open(mod.PageUrl))], 30);
        return ModCatalogKit.Row(image, frame, mod.Name, mod.Author, ModCatalogKit.CategoryChip(CategoryGlyph(mod.Category), mod.Category),
            chips, ModCatalogKit.StatusPill(installed ? "Installed" : "Not installed"), menu, _selected?.Id == mod.Id,
            () => { ShowDetails(mod); RedrawRows(); });
    }

    /// <summary>Draws the current page again so the selected row is highlighted.</summary>
    private void RedrawRows()
    {
        var installed = InstalledIds();
        _cards.Children.Clear();
        foreach (var mod in _shown) _cards.Children.Add(ModRow(mod, installed.Contains(mod.Id)));
    }

    private void ShowDetails(Gta6ModsItem mod)
    {
        RefreshRunners();
        _selected = mod;
        _detailsContent.Children.Clear();
        _actions.Children.Clear();
        if (mod.ImageUrl.Length > 0)
        {
            var banner = ModCatalogKit.Thumbnail(double.NaN, 150, 0);
            _detailsContent.Children.Add(banner.Frame);
            _ = MainWindow.Current?.LoadPortwatchImageAsync(banner.Image, mod.ImageUrl);
        }
        var inner = new StackPanel { Margin = new Thickness(22, 18, 22, 18) };
        var installs = PortwatchInstalls.Load().Where(i => i.ModId == "gta6-mods:" + mod.Id).ToList();
        var header = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto") };
        var icon = ModCatalogKit.Thumbnail(84, 84, 10, ModCatalogKit.Accent);
        if (mod.ImageUrl.Length > 0) _ = MainWindow.Current?.LoadPortwatchImageAsync(icon.Image, mod.ImageUrl);
        header.Children.Add(icon.Frame);
        var titles = new StackPanel { Margin = new Thickness(18, 2, 10, 0), VerticalAlignment = VerticalAlignment.Center, Spacing = 4 };
        titles.Children.Add(new TextBlock { Text = mod.Name, FontSize = 26, FontWeight = FontWeight.Bold, Foreground = ModCatalogKit.Bright, TextWrapping = TextWrapping.Wrap });
        var by = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 5 };
        by.Children.Add(new TextBlock { Text = "by", FontSize = 13, Foreground = ModCatalogKit.Text });
        by.Children.Add(new TextBlock { Text = mod.Author, FontSize = 13, FontWeight = FontWeight.SemiBold, Foreground = ModCatalogKit.Accent });
        titles.Children.Add(by);
        Grid.SetColumn(titles, 1);
        header.Children.Add(titles);
        var corner = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 6, 0, 0) };
        if (installs.Count > 0)
            corner.Children.Add(new Border
            {
                Background = ModCatalogKit.GoodFill, BorderBrush = ModCatalogKit.GoodBorder, BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8), Height = 36, Padding = new Thickness(14, 0),
                Child = ModCatalogKit.IconText(ModCatalogKit.Check, "Installed", 12.5, ModCatalogKit.GoodText, ModCatalogKit.Bright)
            });
        corner.Children.Add(ModCatalogKit.MenuButton([("Open on GTA6 Mods", () => ExternalLink.Open(mod.PageUrl))]));
        Grid.SetColumn(corner, 2);
        header.Children.Add(corner);
        inner.Children.Add(header);

        var textColumn = new StackPanel { Margin = new Thickness(102, 0, 0, 0) };
        var facts = mod.Category + (mod.Published == default ? "" : "  ·  published " + mod.Published.ToString("d"));
        textColumn.Children.Add(new TextBlock { Text = facts, FontSize = 13, Foreground = ModCatalogKit.Text, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 12, 0, 12) });
        var links = new StackPanel { Orientation = Orientation.Horizontal };
        var site = ModCatalogKit.Link("GTA6 Mods");
        ToolTip.SetTip(site, "Read the creator's requirements and installation notes.");
        site.Click += (_, _) => ExternalLink.Open(mod.PageUrl);
        links.Children.Add(site);
        textColumn.Children.Add(links);
        inner.Children.Add(textColumn);
        inner.Children.Add(new Border { Height = 1, Background = ModCatalogKit.PanelBorder, Margin = new Thickness(0, 20, 0, 16) });
        inner.Children.Add(ModCatalogKit.SectionHeading(ModCatalogKit.Layers, "Compatibility", "Rating out of 5"));
        if (Stat(mod, 1) > 0)
            inner.Children.Add(ModCatalogKit.CompatibilityRow("Rating", (int)Math.Round(Stat(mod, 0) * 10), 50));
        inner.Children.Add(new TextBlock
        {
            Text = (Stat(mod, 2) > 0 ? $"♥ {Stat(mod, 2):0} likes. " : "") +
                   "GTA6 Mods does not publish runner reports; check the mod page for which runners it needs.",
            FontSize = 12, Foreground = ModCatalogKit.Dim, TextWrapping = TextWrapping.Wrap
        });
        _detailsContent.Children.Add(inner);

        // Actions at the bottom: where it is installed, the runner to install to, Install and the manual file.
        foreach (var record in installs)
            _actions.Children.Add(ModCatalogKit.InstalledBox("Installed on " + record.RunnerName,
                "Manage or remove it in Library → Mods → Installed.\n" + string.Join("\n", record.Files.Select(f => f.Path)), null));
        var runnerRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10, Margin = new Thickness(0, 0, 0, 8) };
        runnerRow.Children.Add(new TextBlock { Text = "Install to", FontSize = 12.5, FontWeight = FontWeight.SemiBold, Foreground = ModCatalogKit.Text, VerticalAlignment = VerticalAlignment.Center });
        if (_runner.Parent is Panel oldParent) oldParent.Children.Remove(_runner);
        runnerRow.Children.Add(_runner);
        _actions.Children.Add(runnerRow);
        bool installed = _runner.SelectedItem is RunnerChoice chosen && IsInstalled(mod, chosen.Build);
        _actions.Children.Add(new TextBlock
        {
            Text = installed
                ? "Installed for this runner. Manage it in Library → Mods → Installed."
                : "Install opens this mod's download page in your browser. Finish the site's check there; the launcher picks the file up from your Downloads folder and installs it into this runner.",
            FontSize = 12, Foreground = ModCatalogKit.Dim, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 10)
        });
        _waitText.Margin = new Thickness(0, 0, 0, 10);
        if (_waitText.Parent is Panel waitParent) waitParent.Children.Remove(_waitText);
        _actions.Children.Add(_waitText);
        _waitText.IsVisible = _waiting != null;
        var buttons = new Grid { ColumnDefinitions = new ColumnDefinitions("*,12,*") };
        var install = ModCatalogKit.Primary(ModCatalogKit.Download, installed ? "Installed" : "Install");
        install.IsEnabled = !installed && _runner.SelectedItem is RunnerChoice && _waiting == null;
        install.Click += async (_, _) => await DownloadAndInstallAsync(mod, install);
        buttons.Children.Add(install);
        Button second;
        if (_waiting is { } waiting)
        {
            second = ModCatalogKit.Outline("", "Stop waiting");
            second.Click += (_, _) => { try { waiting.Cancel(); } catch (ObjectDisposedException) { } };
        }
        else
        {
            second = ModCatalogKit.Outline(ModCatalogKit.Upload, "Install downloaded file…");
            second.IsEnabled = !installed && _runner.SelectedItem is RunnerChoice;
            second.Click += async (_, _) =>
            {
                if (_runner.SelectedItem is not RunnerChoice runner || TopLevel.GetTopLevel(this) is not { } top) return;
                var path = await Dialogs.PickFileAsync(top, "Choose the downloaded mod file", "Mod files",
                    ["*.zip", "*.dll", "*.asi", "*.luau"], DownloadsFolder());
                if (path == null) return;
                second.IsEnabled = false;
                try { await _installFile(mod, runner.Build, path); }
                finally { second.IsEnabled = true; if (_selected == mod) { ShowDetails(mod); RedrawRows(); } }
            };
        }
        Grid.SetColumn(second, 2);
        buttons.Children.Add(second);
        _actions.Children.Add(buttons);
    }

    private static bool IsInstalled(Gta6ModsItem mod, string build) =>
        PortwatchInstalls.Load().Any(i => i.ModId == "gta6-mods:" + mod.Id && i.Build == build);

    private static readonly string[] Installable = [".zip", ".dll", ".asi", ".luau"];
    private static readonly string[] Partial = [".part", ".crdownload", ".download", ".tmp", ".partial"];

    /// <summary>
    /// Opens the mod's download page in the browser (the site requires a human check, which the player does there), then
    /// waits for a new finished file in the Downloads folder and installs it into the chosen runner.
    /// </summary>
    private async Task DownloadAndInstallAsync(Gta6ModsItem mod, Button install)
    {
        if (_runner.SelectedItem is not RunnerChoice runner || _waiting != null) return;
        var folder = DownloadsFolder();
        if (!Directory.Exists(folder))
        {
            _status.Text = $"Your Downloads folder ({folder}) was not found. Download the mod and use “Install downloaded file…”.";
            return;
        }
        var waiting = new CancellationTokenSource(TimeSpan.FromMinutes(15));
        _waiting = waiting;
        install.IsEnabled = false;
        _waitText.IsVisible = true;
        if (_selected == mod) ShowDetails(mod);
        try
        {
            _waitText.Text = "Finding the download…";
            string url;
            try { url = await _catalog.FindDownloadPageAsync(mod, waiting.Token); }
            catch (Exception ex) when (ex is HttpRequestException or IOException or OperationCanceledException) { url = mod.PageUrl; }
            var before = Snapshot(folder);
            var started = DateTime.UtcNow.AddSeconds(-2);
            Platforms.Current.OpenUrl(url);
            _waitText.Text = $"Waiting for the download in {folder}… Finish the download in your browser.";
            _status.Text = $"Downloading {mod.Name} — finish the download in your browser.";
            var file = await WaitForDownloadAsync(folder, before, started, waiting.Token);
            if (file == null) return;
            if (!Installable.Contains(Path.GetExtension(file).ToLowerInvariant()))
            {
                _status.Text = $"{Path.GetFileName(file)} is not a .zip, .dll, .asi or .luau file. Extract it and use “Install downloaded file…”.";
                return;
            }
            _waitText.Text = $"Installing {Path.GetFileName(file)}…";
            await _installFile(mod, runner.Build, file);
            _status.Text = IsInstalled(mod, runner.Build) ? $"{mod.Name} is installed for {runner.Name}." : $"{mod.Name} was not installed.";
        }
        catch (OperationCanceledException)
        {
            _status.Text = "Stopped waiting for the download. Use “Install downloaded file…” once it has finished.";
        }
        finally
        {
            if (_waiting == waiting) _waiting = null;
            waiting.Dispose();
            _waitText.IsVisible = false;
            if (_selected == mod) ShowDetails(mod);
        }
    }

    private static Dictionary<string, (long Size, DateTime Written)> Snapshot(string folder)
    {
        var files = new Dictionary<string, (long, DateTime)>(StringComparer.Ordinal);
        try
        {
            foreach (var info in new DirectoryInfo(folder).EnumerateFiles())
                files[info.FullName] = (info.Length, info.LastWriteTimeUtc);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        return files;
    }

    private static async Task<string?> WaitForDownloadAsync(string folder, Dictionary<string, (long Size, DateTime Written)> before,
        DateTime started, CancellationToken token)
    {
        var lastSize = new Dictionary<string, long>(StringComparer.Ordinal);
        while (true)
        {
            await Task.Delay(1000, token);
            var now = Snapshot(folder);
            foreach (var (path, (size, written)) in now.OrderByDescending(f => f.Value.Written))
            {
                var name = Path.GetFileName(path);
                if (name.StartsWith('.') || Partial.Any(p => name.EndsWith(p, StringComparison.OrdinalIgnoreCase))) continue;
                if (before.TryGetValue(path, out var old) && old == (size, written)) continue;
                if (written < started || size <= 0) continue;
                // Firefox keeps an empty placeholder beside its .part file; Chromium renames .crdownload when done.
                if (Partial.Any(p => now.ContainsKey(path + p))) continue;
                if (lastSize.TryGetValue(path, out var seen) && seen == size)
                {
                    try { using (File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read)) return path; }
                    catch (IOException) { /* still being written */ }
                }
                lastSize[path] = size;
            }
        }
    }

    /// <summary>The XDG download folder on Linux (user-dirs.dirs), otherwise ~/Downloads.</summary>
    private static string DownloadsFolder()
    {
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        try
        {
            var config = Environment.GetEnvironmentVariable("XDG_CONFIG_HOME") is { Length: > 0 } c ? c : Path.Combine(home, ".config");
            var dirs = Path.Combine(config, "user-dirs.dirs");
            if (OperatingSystem.IsLinux() && File.Exists(dirs))
                foreach (var line in File.ReadLines(dirs))
                {
                    if (!line.StartsWith("XDG_DOWNLOAD_DIR=", StringComparison.Ordinal)) continue;
                    var value = line["XDG_DOWNLOAD_DIR=".Length..].Trim().Trim('"').Replace("$HOME", home);
                    if (Path.IsPathRooted(value) && Directory.Exists(value)) return value;
                }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        return Path.Combine(home, "Downloads");
    }

    private void UpdatePager()
    {
        _previous.IsEnabled = _page > 1;
        _next.IsEnabled = _page * 24 < _total;
        _pageText.Text = $"Page {_page} of {Math.Max(1, (_total + 23) / 24)}";
    }
}
