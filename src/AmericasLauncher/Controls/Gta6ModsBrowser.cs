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
    private readonly TextBox _search = new() { Watermark = "Search mods or creators", MaxLength = 120, Height = 34 };
    private readonly ComboBox _category = new() { Height = 34, MinWidth = 170 };
    private readonly ComboBox _sort = new() { Height = 34, MinWidth = 130 };
    private readonly WrapPanel _categoryTabs = new();
    private readonly DispatcherTimer _searchTimer = new() { Interval = TimeSpan.FromMilliseconds(150) };
    private readonly Dictionary<int, int> _categoryCounts = new();
    private readonly ComboBox _runner = new() { Height = 34 };
    private readonly CheckBox _compatible = new() { Content = "Only reported working", IsEnabled = false };
    private readonly WrapPanel _cards = new();
    private readonly TextBlock _count = new() { FontSize = 11, Foreground = Hex("#CBD5E1") };
    private readonly TextBlock _status = new() { FontSize = 12, Foreground = Hex("#FBBF24"), TextWrapping = TextWrapping.Wrap };
    private readonly TextBlock _pageText = new() { FontSize = 12, Foreground = Hex("#CBD5E1"), VerticalAlignment = VerticalAlignment.Center };
    private readonly Button _previous = Btn("Previous", false);
    private readonly Button _next = Btn("Next", false);
    private readonly Button _refresh = Btn("Refresh", false);
    private readonly StackPanel _detailsContent = new() { Spacing = 8 };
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
        _category.Items.Add(new Choice(null, "All Mods"));
        foreach (var category in Gta6ModsCategory.All) _category.Items.Add(new Choice(category.Id, category.Name));
        _category.SelectedIndex = 0;
        _sort.Items.Add("Most rated");
        _sort.Items.Add("Most liked");
        _sort.Items.Add("Newest");
        _sort.Items.Add("Name");
        _sort.SelectedIndex = 2;
        RefreshRunners();
        _detailsContent.Children.Add(new TextBlock
        {
            Text = "Select a mod to see its details.", Foreground = Hex("#94A3B8"),
            TextWrapping = TextWrapping.Wrap
        });
        _detailsCard = Panel(new ScrollViewer { Content = _detailsContent, VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto }, new Thickness(16));
        Content = BuildLayout();

        _searchTimer.Tick += (_, _) => { _searchTimer.Stop(); _page = 1; _ = ReloadAsync(); };
        _search.TextChanged += (_, _) => { if (_initialized) { _searchTimer.Stop(); _searchTimer.Start(); } };
        _search.KeyDown += (_, e) => { if (e.Key == Key.Enter) { _searchTimer.Stop(); _page = 1; _ = ReloadAsync(); } };
        _category.SelectionChanged += (_, _) => { BuildCategoryTabs(); if (_initialized) { _page = 1; _ = ReloadAsync(); } };
        _sort.SelectionChanged += (_, _) => { if (_initialized) { _page = 1; _ = ReloadAsync(); } };
        _refresh.Click += (_, _) => _ = RefreshSnapshotAsync();
        _runner.SelectionChanged += (_, _) => { if (_selected is { } mod && !_refreshingRunners) ShowDetails(mod); };
        _previous.Click += (_, _) => { if (_page > 1) { _page--; _ = ReloadAsync(); } };
        _next.Click += (_, _) => { if (_page * 24 < _total) { _page++; _ = ReloadAsync(); } };
        BuildCategoryTabs();
        UpdatePager();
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
        var root = new Grid { RowDefinitions = new RowDefinitions("Auto,*,Auto,Auto") };
        var header = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto"), Margin = new Thickness(0, 0, 0, 14) };
        var title = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10, VerticalAlignment = VerticalAlignment.Center };
        title.Children.Add(new TextBlock { Text = "GTA6 Mods catalog", FontSize = 18, FontWeight = FontWeight.Bold, Foreground = Hex("#F8FAFC") });
        title.Children.Add(new Border { Background = Hex("#2A3550"), CornerRadius = new CornerRadius(6), Padding = new Thickness(7, 2), Child = _count });
        header.Children.Add(title);
        var actions = new StackPanel { Orientation = Orientation.Horizontal };
        var website = Btn("GTA6 Mods ↗", false);
        website.Click += (_, _) => Platforms.Current.OpenUrl("https://gta6-mods.fr/en/mods/");
        actions.Children.Add(website);
        actions.Children.Add(_refresh);
        Grid.SetColumn(actions, 1);
        header.Children.Add(actions);
        root.Children.Add(header);

        var body = new Grid { ColumnDefinitions = new ColumnDefinitions("1.55*,14,0.85*") };
        _list.Content = _cards;
        body.Children.Add(Panel(_list, new Thickness(4)));
        var side = new Grid { RowDefinitions = new RowDefinitions("1.15*,12,*") };
        side.Children.Add(_detailsCard);
        var filters = new StackPanel { Spacing = 8 };
        var filterHeading = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, VerticalAlignment = VerticalAlignment.Center };
        filterHeading.Children.Add(new TextBlock { Text = "⌕", FontSize = 18, Foreground = Hex("#FB3C8D"), VerticalAlignment = VerticalAlignment.Center });
        filterHeading.Children.Add(new TextBlock { Text = "Find your mod", FontSize = 15, FontWeight = FontWeight.SemiBold, Foreground = Hex("#F8FAFC"), VerticalAlignment = VerticalAlignment.Center });
        filters.Children.Add(filterHeading);
        filters.Children.Add(_search);
        var sortRow = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,8,*"), VerticalAlignment = VerticalAlignment.Center };
        sortRow.Children.Add(new TextBlock { Text = "Sort by", FontSize = 11, FontWeight = FontWeight.SemiBold, Foreground = Hex("#94A3B8") });
        Grid.SetColumn(_sort, 2);
        _sort.Height = 32;
        sortRow.Children.Add(_sort);
        filters.Children.Add(sortRow);
        filters.Children.Add(new Border { Height = 1, Background = Hex("#2E3A52"), Margin = new Thickness(0, 1) });
        filters.Children.Add(new TextBlock { Text = "Categories", FontSize = 11, FontWeight = FontWeight.SemiBold, Foreground = Hex("#94A3B8") });
        filters.Children.Add(new ScrollViewer { Content = _categoryTabs, MaxHeight = 118,
            VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto });
        filters.Children.Add(new Border { Height = 1, Background = Hex("#2E3A52"), Margin = new Thickness(0, 1) });
        filters.Children.Add(new TextBlock { Text = "RUNNER", FontSize = 10, FontWeight = FontWeight.Bold,
            Foreground = Hex("#94A3B8"), Margin = new Thickness(0, 0, 0, 4) });
        ToolTip.SetTip(_runner, "Choose the installed runner where this mod should be installed. GTA6 Mods does not publish runner compatibility reports.");
        filters.Children.Add(_runner);
        filters.Children.Add(_compatible);
        var filtersCard = Panel(filters, new Thickness(14, 12));
        Grid.SetRow(filtersCard, 2);
        side.Children.Add(filtersCard);
        Grid.SetColumn(side, 2);
        body.Children.Add(side);
        Grid.SetRow(body, 1);
        root.Children.Add(body);

        var pager = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4, Margin = new Thickness(8, 10, 0, 0) };
        pager.Children.Add(_previous);
        pager.Children.Add(_next);
        pager.Children.Add(_pageText);
        Grid.SetRow(pager, 2);
        root.Children.Add(pager);
        _status.Margin = new Thickness(8, 3, 0, 0);
        Grid.SetRow(_status, 3);
        root.Children.Add(_status);
        return root;
    }

    private void BuildCategoryTabs()
    {
        _categoryTabs.Children.Clear();
        foreach (var choice in _category.Items.OfType<Choice>())
        {
            var selected = choice.Equals(_category.SelectedItem as Choice);
            int count = choice.Id is { } id ? _categoryCounts.GetValueOrDefault(id) : _allTotal;
            var button = Btn($"{choice.Name}  {count}", selected);
            button.Padding = new Thickness(12, 6);
            button.Click += (_, _) => _category.SelectedItem = choice;
            _categoryTabs.Children.Add(button);
        }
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
        var result = Gta6ModsCatalog.Query(snapshot, _page, (_category.SelectedItem as Choice)?.Id, _search.Text ?? "", sort);
        _total = result.Total;
        _allTotal = snapshot.Mods.Count;
        _categoryCounts.Clear();
        foreach (var pair in Gta6ModsCatalog.CategoryCounts(snapshot)) _categoryCounts[pair.Key] = pair.Value;
        _cards.Children.Clear();
        foreach (var mod in result.Mods) _cards.Children.Add(ModCard(mod));
        _list.Offset = default;
        _count.Text = $"{_total} mods";
        if (snapshot.Stats.Count == 0 && sort is Gta6ModsSort.MostRated or Gta6ModsSort.MostLiked) _ = EnsureStatsAsync();
        BuildCategoryTabs();
        if (_request == null)
            _status.Text = result.Mods.Count == 0 ? "No mods found for these filters." : "Select a mod to download and install it.";
        UpdatePager();
        return Task.CompletedTask;
    }

    private Control ModCard(Gta6ModsItem mod)
    {
        var cover = new Grid { Height = 112, ClipToBounds = true, Background = Hex("#44203F") };
        if (mod.ImageUrl.Length > 0)
        {
            var image = new Image { Stretch = Stretch.UniformToFill };
            cover.Children.Add(image);
            _ = MainWindow.Current?.LoadPortwatchImageAsync(image, mod.ImageUrl);
        }
        cover.Children.Add(new Border { Background = Hex("#990D0814") });
        cover.Children.Add(new Border
        {
            Background = Hex("#D91A1422"), CornerRadius = new CornerRadius(12), Padding = new Thickness(8, 3),
            HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(10),
            Child = new TextBlock { Text = mod.Category, FontSize = 10, FontWeight = FontWeight.SemiBold, Foreground = Hex("#F8FAFC") }
        });
        var body = new StackPanel { Margin = new Thickness(11, 9, 11, 10), Spacing = 5 };
        body.Children.Add(new TextBlock { Text = mod.Name, FontSize = 14, FontWeight = FontWeight.SemiBold,
            Foreground = Hex("#F8FAFC"), TextTrimming = TextTrimming.CharacterEllipsis });
        body.Children.Add(new TextBlock { Text = "by " + mod.Author, FontSize = 11, Foreground = Hex("#AFA3BB"),
            TextTrimming = TextTrimming.CharacterEllipsis });
        body.Children.Add(new TextBlock { Text = mod.Published == default ? "GTA6 Mods" : "Published " + mod.Published.ToString("d"),
            FontSize = 11.5, Foreground = Hex("#C8C1D0") });
        var content = new StackPanel();
        content.Children.Add(cover);
        content.Children.Add(body);
        var card = new Border { Width = 286, Margin = new Thickness(4), Background = Hex("#18131E"),
            BorderBrush = Hex("#39253E"), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12),
            ClipToBounds = true, Child = content, Cursor = new Cursor(StandardCursorType.Hand) };
        ToolTip.SetTip(card, "Select to view this mod.");
        card.PointerPressed += (_, e) => { if (e.GetCurrentPoint(card).Properties.IsLeftButtonPressed) ShowDetails(mod); };
        return card;
    }

    private void ShowDetails(Gta6ModsItem mod)
    {
        RefreshRunners();
        _selected = mod;
        _detailsContent.Children.Clear();
        if (mod.ImageUrl.Length > 0)
        {
            var image = new Image { Height = 150, Stretch = Stretch.UniformToFill };
            _detailsContent.Children.Add(image);
            _ = MainWindow.Current?.LoadPortwatchImageAsync(image, mod.ImageUrl);
        }
        _detailsContent.Children.Add(new TextBlock { Text = mod.Category, FontSize = 11, Foreground = Hex("#BFDBFE") });
        _detailsContent.Children.Add(new TextBlock { Text = mod.Name, FontSize = 18, FontWeight = FontWeight.SemiBold,
            Foreground = Hex("#F8FAFC"), TextWrapping = TextWrapping.Wrap });
        _detailsContent.Children.Add(new TextBlock { Text = "by " + mod.Author, FontSize = 12, Foreground = Hex("#94A3B8") });
        bool installed = _runner.SelectedItem is RunnerChoice chosen && IsInstalled(mod, chosen.Build);
        _detailsContent.Children.Add(new TextBlock
        {
            Text = installed
                ? "Installed for the selected runner. Manage it in Library → Mods → Installed."
                : "Install opens this mod's download page in your browser. Finish the site's check there; the launcher picks the file up from your Downloads folder and installs it into the selected runner.",
            FontSize = 12, Foreground = Hex(installed ? "#86EFAC" : "#CBD5E1"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 10, 0, 5)
        });
        var buttons = new WrapPanel();
        var install = Btn(installed ? "Installed" : "Install", true);
        install.IsEnabled = !installed && _runner.SelectedItem is RunnerChoice && _waiting == null;
        install.Click += async (_, _) => await DownloadAndInstallAsync(mod, install);
        buttons.Children.Add(install);
        var open = Btn("Mod page ↗", false);
        ToolTip.SetTip(open, "Read the creator's requirements and installation notes.");
        open.Click += (_, _) => Platforms.Current.OpenUrl(mod.PageUrl);
        buttons.Children.Add(open);
        _detailsContent.Children.Add(buttons);
        var manual = Btn("Install downloaded file…", false);
        manual.HorizontalAlignment = HorizontalAlignment.Left;
        manual.IsEnabled = !installed && _runner.SelectedItem is RunnerChoice;
        manual.Click += async (_, _) =>
        {
            if (_runner.SelectedItem is not RunnerChoice runner || TopLevel.GetTopLevel(this) is not { } top) return;
            var path = await Dialogs.PickFileAsync(top, "Choose the downloaded mod file", "Mod files",
                ["*.zip", "*.dll", "*.asi", "*.luau"], DownloadsFolder());
            if (path == null) return;
            manual.IsEnabled = false;
            try { await _installFile(mod, runner.Build, path); }
            finally { manual.IsEnabled = true; if (_selected == mod) ShowDetails(mod); }
        };
        _detailsContent.Children.Add(manual);
        _detailsContent.Children.Add(_waitText);
        _waitText.IsVisible = _waiting != null;
        if (_waiting is { } waiting)
        {
            var stop = Btn("Stop waiting", false);
            stop.HorizontalAlignment = HorizontalAlignment.Left;
            stop.Click += (_, _) => { try { waiting.Cancel(); } catch (ObjectDisposedException) { } };
            _detailsContent.Children.Add(stop);
        }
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
