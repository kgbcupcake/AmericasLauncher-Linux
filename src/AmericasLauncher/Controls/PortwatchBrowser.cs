// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Styling;
using Avalonia.Media;
using Avalonia.Threading;
using System.ComponentModel;
using System.IO;
using System.Net;
using System.Net.Http;
using AmericasLauncher.Services;
using static AmericasLauncher.Services.Localizer;

namespace AmericasLauncher.Controls;

/// <summary>
/// Portwatch mod browser (ported from upstream's WPF control, built in code): the catalog of mods Portwatch lists, with
/// search, category, sort and runner filters; a mod's details and compatibility reports; and a review of exactly which
/// files an install would add before anything is written. Downloads are checked against the SHA-256 the release lists.
/// Mods with their own installer in the launcher are handed back to it through a callback without leaving the page.
/// </summary>
internal sealed class PortwatchBrowser : UserControl
{
    private sealed record Choice(string? Key, string Label)
    {
        public override string ToString() => Label;
    }

    private sealed record Row(PortwatchMod Item, bool Installed, bool Favourite = false, bool Update = false)
    {
        public string Subtitle => T(PortwatchCatalog.Categories[Item.Category]) + "  ·  " + Item.Author;
        public override string ToString() => Item.Name;
    }

    private static IBrush Hex(string hex) => Dialogs.Hex(hex);

    private readonly TaskCompletionSource _closed = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly Func<IReadOnlyList<PortwatchRunner>> _runners;
    private readonly Func<PortwatchRunner, Task<bool>>? _installVise;
    private readonly List<string> _favourites;
    private readonly Action _saveFavourites;
    private readonly Button _favourite = Btn("☆ Add to favourites", false);

    /// <summary>The category entry that lists the starred mods.</summary>
    private const string FavouritesKey = "favourites";
    /// <summary>The category entry that lists every mod found installed in any runner.</summary>
    private const string InstalledKey = "installed";

    private bool IsFavourite(PortwatchMod mod) => _favourites.Contains(mod.Id, StringComparer.OrdinalIgnoreCase);
    private (string ModId, string Build)? _pendingMod;

    internal void ShowMod(string modId, string build)
    {
        if (_catalog == null) { _pendingMod = (modId, build); return; }
        if (_catalog.Mods.FirstOrDefault(m => m.Id == modId) is not { } mod) return;
        _category.SelectedIndex = 0;
        _compatible.IsChecked = false;
        _runner.SelectedItem = _runner.Items.OfType<Choice>().FirstOrDefault(c => c.Key == build);
        _search.Text = mod.Name;
        Filter();
        ScrollToPageStart();
    }
    private readonly Func<string, PortwatchRunner?> _current;
    private readonly PortwatchClient _client;
    private PortwatchCatalog? _catalog;
    private CancellationTokenSource? _operation;
    private PortwatchPackage? _package;
    private PortwatchRunner? _destination;
    private PortwatchMod? _previewMod;
    private string _previewVersion = "";
    private List<PortwatchInstall> _installs = PortwatchInstalls.Load();
    private readonly Func<string, IReadOnlyList<string>> _builtInInstalled;
    private readonly Func<string, Task>? _builtInRemove;
    private readonly Func<string, Task>? _installBuiltIn;
    private bool _openingBuiltIn;
    private List<PortwatchFound> _found = new();
    private bool _closing, _filtering;

    // The page
    private readonly TextBox _search = new() { Watermark = "Search mods or creators", MaxLength = 150, Height = 36 };
    private readonly ComboBox _category = new() { Height = 36, HorizontalAlignment = HorizontalAlignment.Stretch };
    private readonly ComboBox _sort = new() { Height = 36, HorizontalAlignment = HorizontalAlignment.Stretch };
    private readonly WrapPanel _categoryTabs = new() { Orientation = Orientation.Horizontal };
    private readonly ComboBox _runner = new() { Height = 36, Width = 230, IsEnabled = false };
    private readonly CheckBox _compatible = new() { Content = "Only reported working", IsEnabled = false, Margin = new Thickness(16, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center };
    private readonly ItemsControl _results = new();
    private readonly ScrollViewer _resultsScroll = new()
    {
        VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto,
        HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled
    };
    private Row? _selectedRow;
    private const int ModsPerPage = 16;
    private int _pageIndex;
    private (string Search, string? Category, string? Build, int Sort)? _pageFilter;
    private readonly Button _previousPage = Btn("Previous 16", false);
    private sealed record NextPage;
    private bool _hasNextPage;
    private readonly TextBlock _pageStatus = new()
    {
        FontSize = 12, Foreground = Hex("#CBD5E1"), VerticalAlignment = VerticalAlignment.Center,
        Margin = new Thickness(0, 0, 12, 0)
    };
    private readonly TextBlock _empty = new() { TextAlignment = TextAlignment.Center, Margin = new Thickness(18), Foreground = Hex("#94A3B8"), TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center };
    private readonly TextBlock _count = new() { FontSize = 11, FontWeight = FontWeight.SemiBold, Foreground = Hex("#CBD5E1"), VerticalAlignment = VerticalAlignment.Center };
    private readonly TextBlock _status = new() { FontSize = 12.5, Foreground = Hex("#FBBF24"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 10, 0, 0), IsVisible = false };
    private readonly StackPanel _toolbar = new() { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
    private readonly Button _refresh = Btn("Refresh", false);
    private readonly Button _checkUpdates = Btn("Check for updates", false);
    private readonly Button _updateAll = Btn("Update all", true);
    private readonly Button _updatesCancel = Btn("Cancel", false);
    private readonly TextBlock _updatesStatus = new()
    {
        Text = "Check installed Portwatch mods for newer releases.", FontSize = 12,
        Foreground = Hex("#CBD5E1"), TextWrapping = TextWrapping.Wrap
    };
    /// <summary>Each installed mod's newest release files, by mod id, from the last update check.</summary>
    private readonly Dictionary<string, IReadOnlyList<PortwatchAsset>> _latest = new(StringComparer.OrdinalIgnoreCase);
    /// <summary>For an update's review: the installed version it replaces. Null for a new install.</summary>
    private PortwatchInstall? _previewReplaces;
    /// <summary>The release file the reviewed install comes from, recorded so an update can pick the same file again.</summary>
    private string? _previewAsset;
    private readonly TextBlock _filesHeading = new() { Text = "Files to add", FontSize = 16, FontWeight = FontWeight.SemiBold, Foreground = Hex("#F8FAFC") };
    private readonly TextBlock _filesNote = new() { Text = "Existing files will not be replaced.", FontSize = 12, Foreground = Hex("#94A3B8"), TextWrapping = TextWrapping.Wrap };
    private readonly DockPanel _busy = new() { IsVisible = false, MaxWidth = 420, HorizontalAlignment = HorizontalAlignment.Right };
    private readonly TextBlock _busyLabel = new() { FontSize = 12, Foreground = Hex("#94A3B8"), TextTrimming = TextTrimming.CharacterEllipsis };
    private readonly ProgressBar _progress = new() { Height = 4, Minimum = 0, Maximum = 1, Margin = new Thickness(0, 6, 0, 0) };
    // Details of the selected mod
    private readonly Grid _catalogView = new();
    private readonly ScrollViewer _details = new() { VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto, IsVisible = false };
    private readonly StackPanel _actions = new() { Margin = new Thickness(0, 10, 0, 0), IsVisible = false };
    private readonly TextBlock _badge = new() { FontSize = 11, FontWeight = FontWeight.SemiBold, Foreground = Hex("#BFDBFE"), TextWrapping = TextWrapping.Wrap };
    private readonly TextBlock _modName = new() { FontSize = 18, FontWeight = FontWeight.SemiBold, Foreground = Hex("#F8FAFC"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 8, 0, 3) };
    private readonly TextBlock _repo = new() { FontSize = 12, Foreground = Hex("#94A3B8") };
    private readonly TextBlock _summary = new() { FontSize = 13, Foreground = Hex("#CBD5E1"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 10, 0, 6) };
    private readonly WrapPanel _reports = new();
    private readonly TextBlock _reportNote = new() { FontSize = 12, Foreground = Hex("#94A3B8"), Margin = new Thickness(0, 3, 0, 0) };
    private readonly ComboBox _files = new() { IsVisible = false, HorizontalAlignment = HorizontalAlignment.Stretch, Margin = new Thickness(0, 0, 0, 8) };
    private readonly StackPanel _installed = new() { Margin = new Thickness(0, 0, 0, 10), Spacing = 6 };
    private readonly TextBlock _runnerNote = new() { FontSize = 12, Foreground = Hex("#94A3B8"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 9) };
    private readonly Button _review = Btn("Review install", true);
    private readonly Button _fromFile = Btn("Install from file…", false);
    private readonly Button _build = Btn("Build from source", false);
    /// <summary>Mods whose GitHub repository has no release file to install, so building from source is offered.</summary>
    private readonly HashSet<string> _noRelease = new();
    // The review of an install
    private readonly Border _preview = new() { IsVisible = false, Background = Hex("#E0212838"), BorderBrush = Hex("#2E3A52"), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(20, 16) };
    private readonly TextBlock _previewName = new() { FontSize = 18, FontWeight = FontWeight.SemiBold, Foreground = Hex("#F8FAFC"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 10, 0, 5) };
    private readonly TextBlock _previewSource = new() { FontSize = 12, Foreground = Hex("#94A3B8"), TextWrapping = TextWrapping.Wrap };
    private readonly TextBlock _previewCompat = new() { FontSize = 12, Foreground = Hex("#FCA5A5"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 6, 0, 0) };
    private readonly StackPanel _installPaths = new() { Margin = new Thickness(0, 6, 0, 0) };
    private readonly TextBlock _previewDigest = new() { FontSize = 12, Foreground = Hex("#94A3B8"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 10, 0, 0) };
    private readonly Button _install = Btn("Install", true);

    internal bool IsBusy => _operation != null || _openingBuiltIn;
    internal Task Completion => _closed.Task;
    internal event Action<bool>? InstallingChanged;
    internal event Action? InstalledChanged;
    private PortwatchMod? Selected => _selectedRow?.Item;
    private string? Build => (_runner.SelectedItem as Choice)?.Key;

    private static Button Btn(string text, bool primary) => new()
    {
        Content = text, Theme = Dialogs.Theme(primary ? "PatriotBlueButton" : "SecondaryButton"), Padding = new Thickness(14, 6), Margin = new Thickness(0, 0, 8, 0)
    };

    private static Border Card(Control child, Thickness? padding = null) => new()
    {
        Background = Hex("#E0212838"), BorderBrush = Hex("#2E3A52"), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12),
        Padding = padding ?? new Thickness(8), Child = child
    };

    internal PortwatchBrowser(Func<IReadOnlyList<PortwatchRunner>> runners, Func<string, PortwatchRunner?> current,
        Func<string, IReadOnlyList<string>>? builtInInstalled = null, Func<string, Task>? builtInRemove = null, PortwatchClient? client = null,
        Func<PortwatchRunner, Task<bool>>? installVise = null, List<string>? favourites = null, Action? saveFavourites = null,
        string? initialSearch = null, Func<string, Task>? installBuiltIn = null)
    {
        _installBuiltIn = installBuiltIn;
        _installVise = installVise;
        _favourites = favourites ?? [];
        _saveFavourites = saveFavourites ?? (() => { });
        _runners = runners;
        _current = current;
        _builtInInstalled = builtInInstalled ?? (_ => []);
        _builtInRemove = builtInRemove;
        _client = client ?? new PortwatchClient();
        _search.Text = initialSearch ?? "";

        _category.Items.Add(new Choice(null, T("All categories")));
        _category.Items.Add(new Choice(FavouritesKey, "★ " + T("Favourites")));
        _category.Items.Add(new Choice(InstalledKey, "✓ " + T("Installed")));
        foreach (var pair in PortwatchCatalog.Categories) _category.Items.Add(new Choice(pair.Key, T(pair.Value)));
        _category.SelectedIndex = 0;
        foreach (var s in new[] { T("Most liked"), T("Newest"), T("Name") }) _sort.Items.Add(s);
        _sort.SelectedIndex = 0;

        _search.TextChanged += (_, _) => { if (!_filtering && _catalog != null) Filter(); };
        _category.SelectionChanged += (_, _) => { if (!_filtering && _catalog != null) Filter(); };
        _sort.SelectionChanged += (_, _) => { if (!_filtering && _catalog != null) Filter(); };
        _compatible.IsCheckedChanged += (_, _) => { if (!_filtering && _catalog != null) Filter(); };
        _runner.SelectionChanged += (_, _) =>
        {
            if (_filtering) return;
            _compatible.IsEnabled = Build != null;
            if (Build == null) _compatible.IsChecked = false;
            if (_catalog != null) Filter();
        };
        _results.ItemTemplate = new FuncDataTemplate<object>((item, _) => item is Row row ? RowView(row) : NextPageView(), false);
        _results.ItemsPanel = new FuncTemplate<Panel?>(() => new WrapPanel());
        _previousPage.Click += (_, _) => { if (_pageIndex > 0) { _pageIndex--; Filter(); ScrollToPageStart(); } };
        _files.SelectionChanged += (_, _) => { if (_files.IsVisible) _review.IsEnabled = _files.SelectedItem != null; };
        _review.Click += async (_, _) => await ReviewAsync();
        _fromFile.Click += async (_, _) => await ReviewFileAsync();
        _build.Click += async (_, _) => await BuildFromSourceAsync();
        _favourite.Click += (_, _) => ToggleFavourite();
        ToolTip.SetTip(_build, "Downloads the creator’s source code and builds the DLL on this PC with Rust (plain Rust libraries only).");
        _install.Click += async (_, _) => await InstallAsync();
        _refresh.Click += async (_, _) => await ReloadAsync();
        _checkUpdates.Click += async (_, _) => await CheckUpdatesAsync();
        _updateAll.Click += async (_, _) => await UpdateAllAsync();
        _updateAll.IsVisible = false;
        ToolTip.SetTip(_checkUpdates, "Looks for a newer release of every mod the launcher installed from Portwatch.");

        Content = BuildLayout();
        KeyDown += (_, e) =>
        {
            if (e.Key == Key.Escape && !_sort.IsDropDownOpen && !_runner.IsDropDownOpen && !_files.IsDropDownOpen)
            {
                GoBack();
                e.Handled = true;
            }
        };
    }

    private Control RowView(Row row)
    {
        var cover = new Grid { Height = 112, ClipToBounds = true };
        if (row.Item.ImageUrl.Length > 0 || row.Item.AvatarUrl.Length > 0)
        {
            var image = new Image { Stretch = Stretch.UniformToFill };
            cover.Children.Add(image);
            _ = MainWindow.Current?.LoadPortwatchImageAsync(image, row.Item.ImageUrl, row.Item.AvatarUrl);
        }
        else cover.Background = Hex("#44203F");
        cover.Children.Add(new Border { Background = Hex("#990D0814") });
        var category = new Border
        {
            Background = Hex("#D91A1422"), CornerRadius = new CornerRadius(12), Padding = new Thickness(8, 3),
            HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(10),
            Child = new TextBlock { Text = T(PortwatchCatalog.Categories[row.Item.Category]), FontSize = 10, FontWeight = FontWeight.SemiBold, Foreground = Hex("#F8FAFC") }
        };
        cover.Children.Add(category);
        var metrics = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 7, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(10) };
        metrics.Children.Add(new Border { Background = Hex("#D91A1422"), CornerRadius = new CornerRadius(12), Padding = new Thickness(7, 3), Child = new TextBlock { Text = $"♥ {row.Item.Likes}", FontSize = 10, Foreground = Hex("#F8FAFC") } });
        if (row.Item.Version.Length > 0)
            metrics.Children.Add(new Border { Background = Hex("#D91A1422"), CornerRadius = new CornerRadius(12), Padding = new Thickness(7, 3), Child = new TextBlock { Text = row.Item.Version, FontSize = 10, Foreground = Hex("#F8FAFC") } });
        cover.Children.Add(metrics);

        var body = new StackPanel { Margin = new Thickness(11, 9, 11, 10), Spacing = 5 };
        var titleRow = new DockPanel();
        if (row.Favourite)
        {
            var star = new TextBlock { Text = "★", FontSize = 14, Foreground = Hex("#F9A8D4"), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0, 0, 0) };
            DockPanel.SetDock(star, Dock.Right);
            titleRow.Children.Add(star);
        }
        if (row.Update)
        {
            // A small Update button on the card itself: it downloads the newer release and shows the usual review.
            var update = new Button
            {
                Content = "⟳ " + T("Update"), FontSize = 10, FontWeight = FontWeight.SemiBold, Padding = new Thickness(8, 1, 8, 2),
                MinHeight = 0, Margin = new Thickness(8, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center,
                Background = Hex("#4A3410"), Foreground = Hex("#FCD34D"), BorderBrush = Hex("#8A6420"), BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(5), Cursor = new Cursor(StandardCursorType.Hand)
            };
            var due = _installs.Where(i => i.ModId == row.Item.Id && HasUpdate(i)).ToList();
            ToolTip.SetTip(update, string.Join("\n", due.Select(i => $"{i.RunnerName}: {i.Version} → {_latest[i.ModId][0].Tag}")));
            update.Click += async (_, e) =>
            {
                e.Handled = true;
                _selectedRow = row;
                ShowDetails();
                // One runner at a time, as the review shows one install: the runner picked in the browser first.
                var pick = due.FirstOrDefault(i => i.Build == Build) ?? due.FirstOrDefault();
                if (pick != null) await UpdateAsync(pick);
            };
            DockPanel.SetDock(update, Dock.Right);
            titleRow.Children.Add(update);
        }
        else if (row.Installed)
        {
            var tag = new Border
            {
                Background = Hex(row.Update ? "#4A3410" : "#14532D"), CornerRadius = new CornerRadius(5), Padding = new Thickness(7, 1, 7, 2),
                Margin = new Thickness(8, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center,
                Child = new TextBlock { Text = T(row.Update ? "Update" : "Installed"), FontSize = 10, FontWeight = FontWeight.SemiBold, Foreground = Hex(row.Update ? "#FCD34D" : "#86EFAC") }
            };
            DockPanel.SetDock(tag, Dock.Right);
            titleRow.Children.Add(tag);
        }
        titleRow.Children.Add(new TextBlock { Text = row.Item.Name, FontSize = 14, FontWeight = FontWeight.SemiBold, Foreground = Hex("#F8FAFC"), TextTrimming = TextTrimming.CharacterEllipsis, VerticalAlignment = VerticalAlignment.Center });
        body.Children.Add(titleRow);
        body.Children.Add(new TextBlock { Text = "by " + row.Item.Author, FontSize = 11, Foreground = Hex("#AFA3BB"), TextTrimming = TextTrimming.CharacterEllipsis });
        var description = new TextBlock
        {
            Text = row.Item.Description.Length > 0 ? row.Item.Description : T("See the creator’s page for details."),
            FontSize = 11.5, Foreground = Hex("#C8C1D0"), TextWrapping = TextWrapping.Wrap, MaxLines = 2, MinHeight = 31, Margin = new Thickness(0, 2, 0, 3)
        };
        ToolTip.SetTip(description, row.Item.Description);
        body.Children.Add(description);
        var reports = row.Item.Reports.Take(3).Select(report => new Border
        {
            Background = Hex(report.Positive ? "#18352C" : "#322832"), BorderBrush = Hex(report.Positive ? "#27644E" : "#4A3A4C"),
            BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(10), Padding = new Thickness(7, 2), Margin = new Thickness(0, 0, 5, 0),
            Child = new TextBlock { Text = report.Label, FontSize = 9.5, Foreground = Hex(report.Positive ? "#8BE0BC" : "#C8BACA") }
        });
        if (reports.Any())
        {
            var reportPanel = new WrapPanel();
            foreach (var report in reports) reportPanel.Children.Add(report);
            body.Children.Add(reportPanel);
        }
        var content = new StackPanel();
        content.Children.Add(cover);
        content.Children.Add(body);
        var card = new Border
        {
            Width = 286, Margin = new Thickness(4), Background = Hex("#18131E"), BorderBrush = Hex("#39253E"),
            BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), ClipToBounds = true, Child = content
        };
        ToolTip.SetTip(card, "Select to see compatibility and install options.");
        card.Cursor = new Cursor(StandardCursorType.Hand);
        card.PointerPressed += (_, e) =>
        {
            if (e.GetCurrentPoint(card).Properties.IsLeftButtonPressed)
            {
                _selectedRow = row;
                ShowDetails();
            }
        };
        return card;
    }

    private Control NextPageView()
    {
        var next = Btn("Load next 16", true);
        next.HorizontalAlignment = HorizontalAlignment.Center;
        next.Margin = new Thickness(0);
        next.Click += (_, _) =>
        {
            if (!_hasNextPage) return;
            _pageIndex++;
            Filter();
            ScrollToPageStart();
        };
        var content = new StackPanel
        {
            VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center,
            Spacing = 12
        };
        content.Children.Add(new TextBlock
        {
            Text = "More mods", FontSize = 18, FontWeight = FontWeight.SemiBold,
            Foreground = Hex("#F8FAFC"), HorizontalAlignment = HorizontalAlignment.Center
        });
        content.Children.Add(next);
        return new Border
        {
            Width = 286, MinHeight = 236, Margin = new Thickness(4), Padding = new Thickness(18),
            Background = Hex("#18131E"), BorderBrush = Hex("#39253E"), BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(12), Child = content
        };
    }

    internal Control BuildUpdateControls()
    {
        var buttons = new WrapPanel();
        buttons.Children.Add(_checkUpdates);
        buttons.Children.Add(_updateAll);
        _updatesCancel.IsVisible = false;
        _updatesCancel.Click += (_, _) => _operation?.Cancel();
        buttons.Children.Add(_updatesCancel);
        var panel = new StackPanel { Spacing = 6 };
        panel.Children.Add(buttons);
        panel.Children.Add(_updatesStatus);
        return panel;
    }

    private Control BuildLayout()
    {
        var root = new Grid { RowDefinitions = new RowDefinitions("Auto,*,Auto") };

        // Title bar: back, title, count; toolbar or progress on the right.
        var head = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*"), Margin = new Thickness(0, 0, 0, 16), Height = 38 };
        var title = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        title.Children.Add(new TextBlock { Text = "Portwatch catalog", FontSize = 18, FontWeight = FontWeight.Bold, Foreground = Hex("#F8FAFC"), VerticalAlignment = VerticalAlignment.Center });
        title.Children.Add(new Border { Background = Hex("#2A3550"), CornerRadius = new CornerRadius(6), Padding = new Thickness(7, 1, 7, 2), Margin = new Thickness(10, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center, Child = _count });
        head.Children.Add(title);
        var site = Btn("Portwatch", false);
        site.Click += (_, _) => Open("https://portwatch-vi.xyz/mods/");
        _toolbar.Children.Add(site);
        _toolbar.Children.Add(_refresh);
        var cancel = Btn("Cancel", false);
        cancel.Click += (_, _) => _operation?.Cancel();
        DockPanel.SetDock(cancel, Dock.Right);
        var bar = new StackPanel { VerticalAlignment = VerticalAlignment.Center, MinWidth = 120 };
        bar.Children.Add(_busyLabel);
        bar.Children.Add(_progress);
        _busy.Children.Add(cancel);
        _busy.Children.Add(bar);
        var right = new Grid();
        right.Children.Add(_toolbar);
        right.Children.Add(_busy);
        Grid.SetColumn(right, 1);
        head.Children.Add(right);
        root.Children.Add(head);

        // Catalog: category tabs, search and runner filters, an image-card grid, and the selected mod's details.
        _catalogView.RowDefinitions = new RowDefinitions("*");

        var body = new Grid { ColumnDefinitions = new ColumnDefinitions("1.55*,14,0.85*") };
        var list = new Grid { RowDefinitions = new RowDefinitions("*,Auto") };
        _resultsScroll.Content = _results;
        list.Children.Add(_resultsScroll);
        list.Children.Add(_empty);
        var pager = new WrapPanel { Margin = new Thickness(8, 10, 0, 8) };
        pager.Children.Add(_previousPage);
        pager.Children.Add(_pageStatus);
        Grid.SetRow(pager, 1);
        list.Children.Add(pager);
        body.Children.Add(Card(list, new Thickness(4)));
        var side = new Grid { RowDefinitions = new RowDefinitions("1.15*,12,*") };
        var d = new StackPanel { Margin = new Thickness(0, 0, 4, 0), Spacing = 2 };
        d.Children.Add(new Border { Background = Hex("#1E3A8A"), CornerRadius = new CornerRadius(4), Padding = new Thickness(8, 2), HorizontalAlignment = HorizontalAlignment.Left, Child = _badge });
        d.Children.Add(_modName);
        d.Children.Add(_repo);
        d.Children.Add(_summary);
        var links = new WrapPanel();
        var project = Btn("Portwatch", false);
        project.Click += (_, _) => Open(Selected?.ProjectUrl);
        var source = Btn("Creator’s page ↗", false);
        source.Click += (_, _) => Open(Selected?.RepoUrl);
        links.Children.Add(project);
        links.Children.Add(source);
        d.Children.Add(links);
        d.Children.Add(new Border { Height = 1, Background = Hex("#2E3A52"), Margin = new Thickness(0, 10, 0, 12) });
        d.Children.Add(new TextBlock { Text = "Compatibility", FontSize = 14, FontWeight = FontWeight.SemiBold, Foreground = Hex("#F8FAFC") });
        d.Children.Add(new TextBlock { Text = "Positive reports / total reports", FontSize = 12, Foreground = Hex("#94A3B8"), Margin = new Thickness(0, 4, 0, 8) });
        d.Children.Add(_reports);
        d.Children.Add(_reportNote);
        _details.Content = d;
        _actions.Children.Add(_installed);
        _actions.Children.Add(_files);
        _actions.Children.Add(_runnerNote);
        var buttonRow = new WrapPanel();
        buttonRow.Children.Add(_review);
        buttonRow.Children.Add(_fromFile);
        buttonRow.Children.Add(_build);
        buttonRow.Children.Add(_favourite);
        _actions.Children.Add(buttonRow);
        Grid.SetRow(_actions, 1);
        d.Children.Add(_actions);
        var detailsCard = Card(_details, new Thickness(14, 12));
        side.Children.Add(detailsCard);

        var filterPanel = new StackPanel { Spacing = 8 };
        var filterHeading = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, VerticalAlignment = VerticalAlignment.Center };
        filterHeading.Children.Add(new TextBlock { Text = "⌕", FontSize = 18, Foreground = Hex("#FB3C8D"), VerticalAlignment = VerticalAlignment.Center });
        filterHeading.Children.Add(new TextBlock { Text = "Find your mod", FontSize = 15, FontWeight = FontWeight.SemiBold, Foreground = Hex("#F8FAFC"), VerticalAlignment = VerticalAlignment.Center });
        filterPanel.Children.Add(filterHeading);
        _search.Height = 34;
        filterPanel.Children.Add(_search);
        var sortLabel = new TextBlock { Text = "Sort by", FontSize = 11, FontWeight = FontWeight.SemiBold, Foreground = Hex("#94A3B8") };
        var sortRow = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,8,*"), VerticalAlignment = VerticalAlignment.Center };
        sortRow.Children.Add(sortLabel);
        Grid.SetColumn(_sort, 2);
        _sort.Height = 32;
        sortRow.Children.Add(_sort);
        filterPanel.Children.Add(sortRow);
        filterPanel.Children.Add(new Border { Height = 1, Background = Hex("#2E3A52"), Margin = new Thickness(0, 1) });
        filterPanel.Children.Add(new TextBlock { Text = "Categories", FontSize = 11, FontWeight = FontWeight.SemiBold, Foreground = Hex("#94A3B8") });
        var categoryScroll = new ScrollViewer
        {
            Content = _categoryTabs, MaxHeight = 118, HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled,
            VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto
        };
        filterPanel.Children.Add(categoryScroll);
        filterPanel.Children.Add(new Border { Height = 1, Background = Hex("#2E3A52"), Margin = new Thickness(0, 1) });
        var runnerTitle = new TextBlock { Text = "RUNNER", FontSize = 10, FontWeight = FontWeight.Bold, Foreground = Hex("#94A3B8"), Margin = new Thickness(0, 0, 0, 4) };
        filterPanel.Children.Add(runnerTitle);
        _runner.Height = 34;
        _runner.Width = double.NaN;
        _runner.HorizontalAlignment = HorizontalAlignment.Stretch;
        filterPanel.Children.Add(_runner);
        _compatible.Margin = new Thickness(0, 2, 0, 0);
        filterPanel.Children.Add(_compatible);
        var filtersCard = Card(filterPanel, new Thickness(14, 12));
        Grid.SetRow(filtersCard, 2);
        side.Children.Add(filtersCard);

        var sideCard = side;
        Grid.SetColumn(sideCard, 2);
        body.Children.Add(sideCard);
        Grid.SetRow(body, 0);
        _catalogView.Children.Add(body);
        Grid.SetRow(_catalogView, 1);
        root.Children.Add(_catalogView);

        // Review of an install.
        var review = new DockPanel();
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 14, 0, 0) };
        var cancelReview = Btn("Cancel", false);
        cancelReview.Click += (_, _) => LeavePreview();
        buttons.Children.Add(cancelReview);
        buttons.Children.Add(_install);
        DockPanel.SetDock(buttons, Dock.Bottom);
        review.Children.Add(buttons);
        var rs = new StackPanel { Margin = new Thickness(0, 0, 10, 0) };
        rs.Children.Add(new TextBlock { Text = "Review installation", FontSize = 16, FontWeight = FontWeight.SemiBold, Foreground = Hex("#F8FAFC") });
        rs.Children.Add(_previewName);
        rs.Children.Add(_previewSource);
        var warn = new StackPanel();
        warn.Children.Add(new TextBlock { Text = "Only install mods from creators you trust. Mods can run code when you start the runner.", TextWrapping = TextWrapping.Wrap, FontWeight = FontWeight.SemiBold, FontSize = 13, Foreground = Hex("#FCA5A5") });
        warn.Children.Add(_previewCompat);
        rs.Children.Add(new Border { Background = Hex("#3B1D24"), CornerRadius = new CornerRadius(10), Margin = new Thickness(0, 12, 0, 10), Padding = new Thickness(14, 12), Child = warn });
        rs.Children.Add(_filesHeading);
        rs.Children.Add(_installPaths);
        rs.Children.Add(_filesNote);
        rs.Children.Add(_previewDigest);
        review.Children.Add(new ScrollViewer { Content = rs, VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto });
        _preview.Child = review;
        Grid.SetRow(_preview, 1);
        root.Children.Add(_preview);

        Grid.SetRow(_status, 2);
        root.Children.Add(_status);
        return root;
    }

    // ---- Lifetime ---------------------------------------------------------------------------------------------------

    internal Task InitializeAsync() => ReloadAsync();

    internal void Close()
    {
        _closing = true;
        if (_operation != null)
        {
            // Wait for staging or rollback to finish before releasing the runner settings.
            _operation.Cancel();
            return;
        }
        if (_openingBuiltIn) return;
        _package?.Dispose();
        _closed.TrySetResult();
    }

    internal void GoBack()
    {
        if (_operation != null) _operation.Cancel();
        else if (_package != null) LeavePreview();
    }

    // ---- Catalog ----------------------------------------------------------------------------------------------------

    private Task ReloadAsync() => RunAsync("Loading Portwatch mods…", LoadCatalogAsync, refreshing: true);

    private async Task LoadCatalogAsync(CancellationToken token)
    {
        // Keep the current results and the user's live filter choices until a replacement is ready.
        var fresh = await _client.FetchAsync(token);
        token.ThrowIfCancellationRequested();
        RefreshRunnerChoices();

        var refreshing = _catalog != null;
        _catalog = fresh;
        RescanRunners();
        Filter(refreshing);
        if (_pendingMod is { } pending)
        {
            _pendingMod = null;
            ShowMod(pending.ModId, pending.Build);
        }
        Notify(fresh.SnapshotOnly ? "Live reports are unavailable. Showing Portwatch’s published catalog." : "");
    }

    private void RefreshRunnerChoices()
    {
        var runners = _runners();
        var previous = Build;
        var onlyWorking = _compatible.IsChecked == true;
        _filtering = true;
        try
        {
            _runner.Items.Clear();
            _runner.Items.Add(new Choice(null, T(runners.Count == 0 ? "No eligible runners" : "Choose a runner")));
            foreach (var runner in runners) _runner.Items.Add(new Choice(runner.Build, runner.Name));
            // Pick a runner up front so Install works straight away; the player can still switch it.
            var keep = runners.ToList().FindIndex(r => r.Build == previous);
            _runner.SelectedIndex = keep >= 0 ? keep + 1 : runners.Count > 0 ? 1 : 0;
            _runner.IsEnabled = runners.Count > 0;
            _compatible.IsEnabled = Build != null;
            _compatible.IsChecked = onlyWorking && Build != null;
        }
        finally { _filtering = false; }

    }

    private void Filter(bool refreshing = false)
    {
        if (_catalog == null) return;
        BuildCategoryTabs();
        var previous = Selected?.Id;
        var search = (_search.Text ?? "").Trim();
        var category = (_category.SelectedItem as Choice)?.Key;
        var build = _compatible.IsChecked == true ? Build : null;
        var favourites = category == FavouritesKey;
        var installed = category == InstalledKey;
        var matches = _catalog.Mods.Where(m => m.Matches(search, favourites || installed ? null : category, build)
            && (!favourites || IsFavourite(m)) && (!installed || IsInstalled(m)));
        var sorted = _sort.SelectedIndex switch
        {
            1 => matches.OrderByDescending(m => m.Listed),
            2 => matches.OrderBy(m => m.Name, StringComparer.CurrentCultureIgnoreCase),
            _ => matches.OrderByDescending(m => m.Likes).ThenByDescending(m => m.Stars)
        };
        var criteria = (search, category, build, _sort.SelectedIndex);
        if (_pageFilter != criteria)
        {
            _pageIndex = 0;
            _pageFilter = criteria;
        }
        var matchesOnPages = sorted.ToList();
        var total = matchesOnPages.Count;
        _pageIndex = Math.Clamp(_pageIndex, 0, Math.Max(0, (total - 1) / ModsPerPage));
        var offset = _pageIndex * ModsPerPage;
        var rows = matchesOnPages.Skip(offset).Take(ModsPerPage)
            .Select(m => new Row(m, IsInstalled(m), IsFavourite(m), _installs.Any(i => i.ModId == m.Id && HasUpdate(i)))).ToList();
        _previousPage.IsEnabled = _pageIndex > 0;
        _hasNextPage = offset + rows.Count < total;
        _pageStatus.Text = total == 0 ? "0 / 0" : $"{offset + 1}–{offset + rows.Count} / {total}";
        _filtering = true;
        try
        {
            _selectedRow = rows.Find(r => r.Item.Id == previous)
                ?? rows.FirstOrDefault(r => r.Item.Category != "launchers") ?? rows.FirstOrDefault();
            _results.ItemsSource = _hasNextPage ? rows.Cast<object>().Append(new NextPage()).ToList() : rows.Cast<object>().ToList();
        }
        finally { _filtering = false; }
        ShowDetails();
        _count.Text = $"{rows.Count} / {_catalog.Mods.Count}";
        _empty.Text = rows.Count > 0 ? "" : favourites && _favourites.Count == 0
            ? T("No favourites yet. Pick a mod and press Add to favourites.")
            : installed && search.Length == 0 && build == null
            ? T("No Portwatch mods are installed in your runners yet.")
            : T("No matching mods. Try a different search or filter.");
        _empty.IsVisible = rows.Count == 0;
    }

    private void ScrollToPageStart()
    {
        // The page replaces the card controls, so reset the pane after the new page has been laid out.
        Dispatcher.UIThread.Post(() => _resultsScroll.ScrollToHome(), DispatcherPriority.Loaded);
    }

    private void BuildCategoryTabs()
    {
        _categoryTabs.Children.Clear();
        var selected = (_category.SelectedItem as Choice)?.Key;
        var choices = new List<Choice> { new(null, T("All Mods")) };
        foreach (var key in new[] { "launchers", "menus", "multiplayer", "hooks", "graphics", "fixes", "fun", "other" })
            choices.Add(new Choice(key, T(PortwatchCatalog.Categories[key])));
        choices.Add(new Choice(FavouritesKey, "★ " + T("Favourites")));
        choices.Add(new Choice(InstalledKey, "✓ " + T("Installed")));

        foreach (var choice in choices)
        {
            int count = choice.Key switch
            {
                null => _catalog?.Mods.Count ?? 0,
                FavouritesKey => _catalog?.Mods.Count(IsFavourite) ?? 0,
                InstalledKey => _catalog?.Mods.Count(IsInstalled) ?? 0,
                _ => _catalog?.Mods.Count(m => m.Category == choice.Key || m.Also.Contains(choice.Key)) ?? 0
            };
            var button = Btn($"{choice.Label}  {count}", choice.Key == selected);
            button.Padding = new Thickness(12, 6);
            button.Click += (_, _) =>
            {
                _category.SelectedItem = _category.Items.OfType<Choice>().FirstOrDefault(item => item.Key == choice.Key);
                Filter();
            };
            _categoryTabs.Children.Add(button);
        }
    }

    private void ShowDetails()
    {
        if (_operation == null) Notify("");
        _files.IsVisible = false;
        _files.ItemsSource = null;
        var mod = Selected;
        _actions.IsVisible = _details.IsVisible = mod != null;
        if (mod == null) return;
        _details.ScrollToHome();
        _badge.Text = T(PortwatchCatalog.Categories[mod.Category]) + (mod.Version.Length > 0 ? "  ·  " + mod.Version : "");
        _modName.Text = mod.Name;
        _repo.Text = mod.Host + "/" + mod.Repo;
        _summary.Text = mod.Description.Length > 0 ? mod.Description : T("See the creator’s page for details.");
        _reports.Children.Clear();
        foreach (var r in mod.Reports)
            _reports.Children.Add(new Border
            {
                Background = Hex("#0F131C"), CornerRadius = new CornerRadius(6), Padding = new Thickness(9, 5), Margin = new Thickness(0, 0, 6, 6),
                Child = new TextBlock { Text = r.Label, FontSize = 12, Foreground = Hex("#CBD5E1"), TextWrapping = TextWrapping.Wrap, MaxWidth = 250 }
            });
        _reportNote.Text = mod.Reports.Count == 0 ? T("No compatibility reports yet.") : "";
        _runnerNote.Text = mod.BuiltIn != null ? T("Choose a runner in the built-in installer.")
            : !mod.CanInstallFile ? T("Follow the creator’s setup instructions for this project.")
            : Build == null ? T(_runner.Items.Count == 1 ? "Install a supported runner, then refresh." : "Choose a runner to review the install.")
            : (mod.CanCheckRelease ? "" : string.Format(T(PortwatchClient.CanBuildFrom(mod) ? "The launcher cannot download a release from {0}. Use Build from source, or get the mod file from the creator’s page and use Install from file." : "The launcher cannot download from {0}. Get the mod file from the creator’s page, then use Install from file."), mod.Host) + "\n")
              + T("Installs to") + " " + (_runner.SelectedItem as Choice)?.Label + "\n" + Compatibility(mod);
        _review.Content = T(mod.BuiltIn != null ? "Open installer" : mod.CanCheckRelease ? "Install…" : "Creator’s page ↗");
        _review.IsEnabled = !mod.CanCheckRelease || Build != null;
        _fromFile.IsVisible = mod.CanInstallFile;
        _fromFile.IsEnabled = Build != null;
        _build.IsVisible = PortwatchClient.CanBuildFrom(mod) && (!mod.CanCheckRelease || _noRelease.Contains(mod.Id));
        _build.IsEnabled = Build != null;
        _favourite.Content = T(IsFavourite(mod) ? "★ Remove from favourites" : "☆ Add to favourites");
        ShowInstalled(mod);
    }

    /// <summary>Stars or unstars the selected mod. It is saved at once; the list shows the star (and, on Favourites, drops an unstarred mod).</summary>
    private void ToggleFavourite()
    {
        if (Selected is not { } mod) return;
        var known = _favourites.FindIndex(id => id.Equals(mod.Id, StringComparison.OrdinalIgnoreCase));
        if (known >= 0) _favourites.RemoveAt(known);
        else _favourites.Add(mod.Id);
        _saveFavourites();
        Filter();
    }

    private bool IsInstalled(PortwatchMod mod) =>
        _installs.Any(i => i.ModId == mod.Id) || _found.Any(f => f.ModId == mod.Id)
        || mod.BuiltIn is { } name && _builtInInstalled(name).Count > 0;

    /// <summary>Looks in every runner for mod files, so a mod shows as installed however it got there.</summary>
    private void RescanRunners()
    {
        if (_catalog == null) return;
        var recorded = new HashSet<string>(_installs.SelectMany(i => i.Files.SelectMany(f => new[]
        {
            f.Path, PortwatchModSwitches.DisabledPath(f.Path)
        })), StringComparer.OrdinalIgnoreCase);
        try { _found = PortwatchDetect.Find(_catalog.Mods, _runners(), recorded); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { _found = new(); }
    }

    private async Task RemoveFoundAsync(PortwatchFound found, PortwatchMod mod)
    {
        if (_operation != null) return;
        var question = string.Format(T("Remove {0} from {1}? These files are deleted:"), mod.Name, found.RunnerName)
            + "\n\n" + string.Join("\n", found.Files);
        if (await LocBox.Show(TopLevel.GetTopLevel(this) as Window, question, "Portwatch Mods", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        await RunAsync("Removing…", async token =>
        {
            if (_runners().Any(r => r.Build == found.Build) && _current(found.Build) == null)
                throw new IOException("The runner is running or the launcher is busy. Close it and try again.");
            var kept = await Task.Run(() => PortwatchDetect.Remove(found), token);
            RescanRunners();
            Filter();
            Notify(kept.Count == 0 ? T("Removed") + "  ·  " + mod.Name + "  ←  " + found.RunnerName
                : T("Removed, except these files, which are in use:") + "\n" + string.Join("\n", kept));
        });
    }

    /// <summary>Looks at what is installed again (after a mod's own card installed or removed it) and redraws.</summary>
    internal void RefreshInstalled()
    {
        if (_operation != null || _package != null || _catalog == null) return;
        RefreshRunnerChoices();
        _installs = PortwatchInstalls.Load();
        RescanRunners();
        Filter();
    }

    private Control InstalledLine(string text, Func<Task> remove, string tip)
    {
        var button = Btn("Remove", false);
        button.Margin = new Thickness(10, 0, 0, 0);
        button.Click += async (_, _) => await remove();
        ToolTip.SetTip(button, tip);
        var label = new TextBlock { Text = text, FontSize = 12.5, FontWeight = FontWeight.SemiBold, Foreground = Hex("#86EFAC"), TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center };
        var row = new DockPanel();
        DockPanel.SetDock(button, Dock.Right);
        row.Children.Add(button);
        row.Children.Add(label);
        return new Border { Background = Hex("#0F2A1A"), BorderBrush = Hex("#166534"), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8), Padding = new Thickness(12, 7), Child = row };
    }

    /// <summary>One line per runner the mod is installed in, each with its own Remove button.</summary>
    private void ShowInstalled(PortwatchMod mod)
    {
        _installed.Children.Clear();
        var mine = _installs.Where(i => i.ModId == mod.Id).ToList();
        var builtIn = mod.BuiltIn is { } name ? _builtInInstalled(name) : [];
        _installed.IsVisible = mine.Count > 0 || builtIn.Count > 0;
        if (builtIn.Count > 0)
        {
            // Its own card removes it, from every runner it is in, as the card's Delete does.
            _installed.Children.Add(InstalledLine("✓ " + T("Installed on") + " " + string.Join(", ", builtIn), async () =>
            {
                if (_builtInRemove == null || _operation != null) return;
                await _builtInRemove(mod.BuiltIn!);
                RefreshInstalled();
            }, T("Uses the Delete of this mod’s card on the Mods page.")));
        }
        var detected = _found.Where(f => f.ModId == mod.Id && !mine.Any(i => i.Build == f.Build)).ToList();
        _installed.IsVisible |= detected.Count > 0;
        foreach (var f in detected)
            _installed.Children.Add(InstalledLine(
                "✓ " + T("Installed on") + " " + f.RunnerName + "  ·  " + string.Join(", ", f.Files.Select(Path.GetFileName)),
                () => RemoveFoundAsync(f, mod), string.Join("\n", f.Files)));
        foreach (var install in mine)
            _installed.Children.Add(InstalledLine(
                "✓ " + T("Installed on") + " " + install.RunnerName + "  ·  " + install.Version + "  ·  " + install.Installed.LocalDateTime.ToString("d"),
                () => RemoveAsync(install), string.Join("\n", install.Files.Select(f => f.Path))));
        // The files are already there for this runner: installing again would only stop at the first existing file.
        if (Build != null && (mine.Any(i => i.Build == Build) || detected.Any(f => f.Build == Build)))
        {
            _review.IsVisible = !mod.CanCheckRelease;
            _fromFile.IsVisible = false;
            _build.IsVisible = false;
            _runnerNote.Text = T("Remove it first to install another version in this runner.");
        }
        else _review.IsVisible = true;
    }

    private async Task RemoveAsync(PortwatchInstall install)
    {
        if (_operation != null) return;
        var question = string.Format(T("Remove {0} from {1}? These files are deleted:"), install.ModName, install.RunnerName)
            + "\n\n" + string.Join("\n", install.Files.Select(f => f.Path));
        if (await LocBox.Show(TopLevel.GetTopLevel(this) as Window, question, "Portwatch Mods", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        await RunAsync("Removing…", async token =>
        {
            // A runner that is running or busy may hold the files open; one that is gone no longer needs checking.
            if (_runners().Any(r => r.Build == install.Build) && _current(install.Build) == null)
                throw new IOException("The runner is running or the launcher is busy. Close it and try again.");
            var kept = await Task.Run(() => PortwatchInstalls.Remove(install), token);
            _installs = PortwatchInstalls.Load();
            RescanRunners();
            Filter();
            Notify(kept.Count == 0 ? T("Removed") + "  ·  " + install.ModName + "  ←  " + install.RunnerName
                : T("Removed, except these files, which changed since the install or are in use:") + "\n" + string.Join("\n", kept));
        });
    }

    // ---- Updates ----------------------------------------------------------------------------------------------------

    /// <summary>
    /// Installed from a GitHub release (its tag recorded), so a newer release can replace it. Installs from a file or a
    /// build recorded "from file" or "built from …" in place of a tag.
    /// </summary>
    private static bool FromRelease(PortwatchInstall install) => install.Asset != null
        || install.Version.Length > 0 && !install.Version.Contains(' ') && install.Version != T("from file")
           && !install.Version.StartsWith(T("built from"), StringComparison.Ordinal);

    private bool HasUpdate(PortwatchInstall install) => FromRelease(install)
        && _latest.TryGetValue(install.ModId, out var files) && files.Count > 0
        && (files[0].Tag != install.Version || install.ModId.Equals("vice-living", StringComparison.OrdinalIgnoreCase)
            && !ViceLivingSetup.IsPackage(install.Asset));

    /// <summary>
    /// The new release's file for this install: the one with the same name as before (once the version is taken out of
    /// both names), or the only one there is. Null when the player has to choose.
    /// </summary>
    internal static PortwatchAsset? UpdateFile(IReadOnlyList<PortwatchAsset> files, string? previous, string oldTag)
    {
        if (files.Count == 1) return files[0];
        // Vice Living publishes the installable mod package beside its other release files. Older
        // launcher records may not have an asset name, but this unversioned package is unambiguous.
        if (previous == null && files.Count(f => f.Name.Equals("ViceLiving.zip", StringComparison.OrdinalIgnoreCase)) == 1)
            return files.First(f => f.Name.Equals("ViceLiving.zip", StringComparison.OrdinalIgnoreCase));
        if (previous == null) return null;
        if (files.FirstOrDefault(f => f.Name.Equals(previous, StringComparison.OrdinalIgnoreCase)) is { } same) return same;
        static string Plain(string name, string tag) => System.Text.RegularExpressions.Regex.Replace(
            name.Replace(tag, "", StringComparison.OrdinalIgnoreCase).Replace(tag.TrimStart('v', 'V'), "", StringComparison.OrdinalIgnoreCase),
            @"[0-9]+(\.[0-9]+)*", "").ToLowerInvariant();
        var wanted = Plain(previous, oldTag);
        var matches = files.Where(f => Plain(f.Name, f.Tag) == wanted).ToList();
        return matches.Count == 1 ? matches[0] : null;
    }

    /// <summary>Looks up the newest release of every mod the launcher installed from Portwatch.</summary>
    private async Task CheckUpdatesAsync()
    {
        // A failed first load (network blip, timeout) leaves no catalog: load it now instead of doing nothing.
        if (_catalog == null) await ReloadAsync();
        if (_catalog == null) return;   // still unavailable: ReloadAsync has already said why
        _installs = PortwatchInstalls.Load();
        var mods = _installs.Where(FromRelease).Select(i => i.ModId).Distinct(StringComparer.OrdinalIgnoreCase)
            .Select(id => _catalog.Mods.FirstOrDefault(m => m.Id == id)).OfType<PortwatchMod>().Where(m => m.CanCheckRelease).ToList();
        if (mods.Count == 0)
        {
            Notify("No mods installed from Portwatch releases to update.");
            return;
        }
        await RunAsync("Checking for updates…", async token =>
        {
            int done = 0, failed = 0;
            using var gate = new SemaphoreSlim(4);
            await Task.WhenAll(mods.Select(async mod =>
            {
                await gate.WaitAsync(token);
                try { _latest[mod.Id] = await _client.ReleasesAsync(mod, token); }
                catch (Exception e) when (e is HttpRequestException or IOException or InvalidDataException or System.Text.Json.JsonException) { failed++; }
                finally
                {
                    gate.Release();
                    _busyLabel.Text = T("Checking for updates…") + $"  {++done} / {mods.Count}";
                }
            }));
            Filter();
            var count = _installs.Count(HasUpdate);
            ShowUpdateAll();
            Notify((count == 0 ? T("Every installed mod is up to date.") : string.Format(T("Updates available: {0}"), count))
                + (failed > 0 ? "  ·  " + string.Format(T("{0} could not be checked (GitHub may be limiting requests)."), failed) : ""));
        });
    }

    private void ShowUpdateAll()
    {
        var count = _installs.Count(HasUpdate);
        _updateAll.IsVisible = count > 0;
        _updateAll.Content = T("Update all") + $" ({count})";
    }

    /// <summary>Downloads the newer release of one install and shows the usual review, as an update of the installed files.</summary>
    private async Task UpdateAsync(PortwatchInstall install)
    {
        if (_operation != null || _catalog?.Mods.FirstOrDefault(m => m.Id == install.ModId) is not { } mod) return;
        if (ViceLivingSetup.IsMod(mod))
        {
            await UpdateInstallsAsync([install], $"Install the complete Vice Living {_latest[install.ModId][0].Tag} release for {install.RunnerName}? This updates its mod files, phone apps and phone-kit fixes.");
            return;
        }
        await RunAsync("Downloading the update…", async token =>
        {
            var runner = _current(install.Build) ?? throw new IOException("The runner is running or the launcher is busy. Close it and try again.");
            var asset = UpdateFile(_latest[install.ModId], install.Asset, install.Version)
                ?? throw new InvalidDataException(T("The new release has several files and the launcher cannot tell which one you use. Remove the mod and install the file for your runner."));
            var ready = await DownloadUpdateAsync(install, mod, asset, runner, token);
            try
            {
                token.ThrowIfCancellationRequested();
                ShowPreview(mod, asset.Tag, runner, ready, $"{mod.Name}  {install.Version}  →  {asset.Tag}   ·   {runner.Name}",
                    $"{mod.RepoUrl}  ·  {asset.Label}", "SHA-256  " + asset.Sha256);
                _previewReplaces = install;
                _previewAsset = asset.Name;
            }
            catch { ready.Dispose(); throw; }
        });
    }

    private async Task<PortwatchPackage> DownloadUpdateAsync(PortwatchInstall install, PortwatchMod mod, PortwatchAsset asset, PortwatchRunner runner, CancellationToken token)
    {
        if (asset.Repo != mod.Repo) throw new InvalidDataException("The selection changed. Try again.");
        _progress.IsIndeterminate = false;
        _progress.Value = 0;
        _busyLabel.Text = T("Downloading and checking files…") + "  " + asset.Name;
        var progress = new Progress<long>(bytes => { if (_operation?.Token == token) _progress.Value = (double)bytes / asset.Size; });
        using var file = await _client.DownloadAsync(asset, progress, token);
        var replacing = install.Files.GroupBy(f => f.Path, StringComparer.OrdinalIgnoreCase).ToDictionary(g => g.Key, g => g.First().Sha256, StringComparer.OrdinalIgnoreCase);
        return await PrepareAsync(file, asset.Name, runner, install.Build, token, replacing);
    }

    private async Task InstallViceLivingAsync(PortwatchMod mod, PortwatchAsset asset, PortwatchRunner runner,
        PortwatchInstall? previous, CancellationToken token)
    {
        if (!ViceLivingSetup.IsMod(mod) || !ViceLivingSetup.IsPackage(asset.Name)
            || !asset.Repo.Equals(mod.Repo, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Choose ViceLiving.zip for Vice Living.");
        _progress.IsIndeterminate = false;
        _progress.Value = 0;
        _busyLabel.Text = T("Downloading and checking files…") + "  " + asset.Name;
        using var file = await _client.DownloadAsync(asset,
            new Progress<long>(bytes => { if (_operation?.Token == token) _progress.Value = (double)bytes / asset.Size; }), token);
        if (_current(runner.Build) == null) throw new IOException("Close the game and try again.");
        _busyLabel.Text = "Installing Vice Living and its phone apps…";
        var installed = await ViceLivingSetup.InstallAsync(file, runner,
            line => Dispatcher.UIThread.Post(() => _busyLabel.Text = line), token);
        if (installed.Files.Count == 0) throw new InvalidDataException("Vice Living's installer produced no files.");
        bool enabled = previous?.Enabled ?? true;
        if (!enabled)
            PortwatchModSwitches.SetEnabled(installed.Files.Select(f => f.Path), runner, enabled: false);
        if (previous != null)
            await Task.Run(() => PortwatchInstalls.RemoveLeftovers(previous, installed.Files.Select(f => f.Path)));
        PortwatchInstalls.Add(new(mod.Id, mod.Name, runner.Build, runner.Name, asset.Tag, DateTimeOffset.Now,
            installed.Files, installed.Folders, asset.Name, enabled));
    }

    /// <summary>Updates every install with a newer release, one after another, after one confirmation. A failure skips that mod.</summary>
    private async Task UpdateAllAsync()
    {
        if (_operation != null || _catalog == null) return;
        var due = _installs.Where(HasUpdate).ToList();
        if (due.Count == 0) return;
        var question = string.Format(T("Update {0} mods? Each new release is downloaded and checked against its SHA-256, then replaces the installed files. Settings you changed are kept."), due.Count)
            + "\n\n" + string.Join("\n", due.Select(i => $"{i.ModName}  {i.Version} → {_latest[i.ModId][0].Tag}  ·  {i.RunnerName}"));
        await UpdateInstallsAsync(due, question);
    }

    /// <summary>The newer release tag for one runner's install of a mod, once updates were checked; null when it is current.</summary>
    internal string? UpdateTag(string modId, string build) =>
        _installs.FirstOrDefault(i => i.ModId.Equals(modId, StringComparison.OrdinalIgnoreCase) && i.Build == build) is { } install
        && HasUpdate(install) ? _latest[install.ModId][0].Tag : null;

    /// <summary>Updates just one runner's install of a mod (an installed mod card's Update), after its own confirmation.</summary>
    internal async Task UpdateOneAsync(string modId, string build)
    {
        if (_operation != null || _catalog == null) return;
        var install = _installs.FirstOrDefault(i => i.ModId.Equals(modId, StringComparison.OrdinalIgnoreCase) && i.Build == build);
        if (install == null || !HasUpdate(install)) return;
        var question = string.Format(T("Update {0} from {1} to {2} for {3}? The new release is downloaded and checked against its SHA-256, then replaces the installed files. Settings you changed are kept."),
            install.ModName, install.Version, _latest[install.ModId][0].Tag, install.RunnerName);
        await UpdateInstallsAsync([install], question);
    }

    private async Task UpdateInstallsAsync(List<PortwatchInstall> due, string question)
    {
        if (await LocBox.Show(TopLevel.GetTopLevel(this) as Window, question, "Portwatch Mods", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        var results = new List<string>();
        await RunAsync("Updating…", async token =>
        {
            InstallingChanged?.Invoke(true);
            try
            {
                foreach (var install in due)
                {
                    token.ThrowIfCancellationRequested();
                    var name = $"{install.ModName} → {install.RunnerName}";
                    try
                    {
                        var mod = _catalog.Mods.First(m => m.Id == install.ModId);
                        var runner = _current(install.Build) ?? throw new IOException(T("The runner is running or the launcher is busy."));
                        var asset = UpdateFile(_latest[install.ModId], install.Asset, install.Version)
                            ?? throw new InvalidDataException(T("several release files: update it on its own page"));
                        if (ViceLivingSetup.IsMod(mod))
                        {
                            await InstallViceLivingAsync(mod, asset, runner, install, token);
                            results.Add("✓ " + name + "  " + asset.Tag + "  (phone apps and phone-kit updated)\nRestart " + runner.Name
                                + ". On the phone home screen, press D-pad Down from the bottom row to turn to the next page.");
                            continue;
                        }
                        using var package = await DownloadUpdateAsync(install, mod, asset, runner, token);
                        var folders = await Task.Run(() => package.Install(() => Dispatcher.UIThread.Invoke(() => _current(install.Build)), token), token);
                        var leftovers = await Task.Run(() => PortwatchInstalls.RemoveLeftovers(install, package.Files.Select(f => f.Path)));
                        bool enabled = install.Enabled;
                        if (!enabled)
                        {
                            try { PortwatchModSwitches.SetEnabled(package.Files.Select(f => f.Path), runner, enabled: false); }
                            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
                            {
                                enabled = true;
                                results.Add("! " + name + ": the update completed, but the mod could not be switched off.");
                            }
                        }
                        PortwatchInstalls.Add(new(mod.Id, mod.Name, install.Build, install.RunnerName, asset.Tag, DateTimeOffset.Now, package.Files.ToList(),
                            folders.Concat(install.Folders).Distinct(StringComparer.OrdinalIgnoreCase).ToList(), asset.Name, enabled));
                        results.Add("✓ " + name + "  " + asset.Tag + (leftovers.Count > 0 ? "  (" + string.Format(T("{0} old files left in place"), leftovers.Count) + ")" : "")
                            + (package.NeedsCreatorFollowup ? "\n! " + PortwatchPackage.CreatorFollowupText : "")
                            + (package.OverlayResult != "" ? "\n! " + T(package.OverlayResult) : ""));
                    }
                    catch (OperationCanceledException) { throw; }
                    catch (Exception e) { results.Add("✗ " + name + ": " + T(e.Message.Split('\n')[0])); }
                }
            }
            finally
            {
                InstallingChanged?.Invoke(false);
                _installs = PortwatchInstalls.Load();
                RescanRunners();
                Filter();
                ShowUpdateAll();
                Notify(string.Join("\n", results));
            }
        });
    }

    private string Compatibility(PortwatchMod mod)
    {
        var report = mod.Reports.FirstOrDefault(w => w.Build == Build);
        return report == null ? T("No reports for this runner. Check compatibility with the creator.")
            : report.Label + "  ·  " + T(report.Positive ? "Reported working" : "Compatibility is uncertain. Check the creator’s instructions.");
    }

    // ---- Review and install -----------------------------------------------------------------------------------------

    private async Task ReviewAsync()
    {
        if (_operation != null || Selected is not { } mod) return;
        if (mod.BuiltIn != null)
        {
            if (_installBuiltIn == null || IsBusy || _closing) return;
            _openingBuiltIn = true;
            IsEnabled = false;
            try { await _installBuiltIn(mod.BuiltIn); }
            finally
            {
                _openingBuiltIn = false;
                IsEnabled = true;
                RefreshInstalled();
                if (_closing) Close();
            }
            return;
        }
        if (!mod.CanCheckRelease) { Open(mod.RepoUrl); return; }
        if (Build is not { } build) return;
        await RunAsync("Checking the latest release…", async token =>
        {
            var runner = _current(build);
            if (runner == null) throw new IOException("The runner changed or is busy. Check the selection and try again.");
            if (_files.SelectedItem is not PortwatchAsset asset)
            {
                IReadOnlyList<PortwatchAsset> choices;
                try { choices = await _client.ReleasesAsync(mod, token); }
                catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound) { choices = []; }
                token.ThrowIfCancellationRequested();
                if (choices.Count == 0)
                {
                    _noRelease.Add(mod.Id);
                    _build.IsVisible = PortwatchClient.CanBuildFrom(mod);
                    Notify(_build.IsVisible ? "This mod has no release file to install. Use Build from source, or Install from file with a file you built."
                        : "No supported release file with a SHA-256 was found. Open the creator’s page.");
                    return;
                }
                if (choices.Count > 1)
                {
                    _files.ItemsSource = choices;
                    _files.IsVisible = true;
                    _review.IsEnabled = false;
                    Notify("Choose the release file for your runner.");
                    return;
                }
                asset = choices[0];
            }
            if (asset.Repo != mod.Repo) throw new InvalidDataException("The selection changed. Try again.");
            if (ViceLivingSetup.IsMod(mod))
            {
                if (await LocBox.Show(TopLevel.GetTopLevel(this) as Window,
                        $"Install Vice Living {asset.Tag} for {runner.Name}? The launcher will run the creator's installer for the mod, seven phone apps and phone-kit fixes.",
                        "Vice Living", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
                InstallingChanged?.Invoke(true);
                try
                {
                    await InstallViceLivingAsync(mod, asset, runner,
                        _installs.FirstOrDefault(i => i.ModId == mod.Id && i.Build == build), token);
                    _installs = PortwatchInstalls.Load();
                    RescanRunners();
                    Filter();
                    Notify($"Vice Living {asset.Tag} installed for {runner.Name}, including its phone apps and phone-kit fixes. Restart {runner.Name}; on the phone home screen, press D-pad Down from the bottom row to turn to the next page.");
                }
                finally { InstallingChanged?.Invoke(false); }
                return;
            }
            _progress.IsIndeterminate = false;
            _progress.Value = 0;
            _busyLabel.Text = T("Downloading and checking files…") + "  " + asset.Name;
            var progress = new Progress<long>(bytes =>
            {
                if (_operation?.Token == token) _progress.Value = (double)bytes / asset.Size;
            });
            using var file = await _client.DownloadAsync(asset, progress, token);
            var ready = await PrepareAsync(file, asset.Name, runner, build, token);
            try
            {
                token.ThrowIfCancellationRequested();
                if (mod != Selected || Build != build || _current(build) != runner)
                    throw new IOException("The runner changed or is busy. Check the selection and try again.");
                ShowPreview(mod, asset.Tag, runner, ready, $"{mod.Name}  {asset.Tag}   →   {runner.Name}", $"{mod.RepoUrl}  ·  {asset.Label}", "SHA-256  " + asset.Sha256);
                _previewAsset = asset.Name;
            }
            catch { ready.Dispose(); throw; }
        });
        if (!_closing && _files.IsVisible && _files.SelectedItem == null)
        {
            _files.Focus();
            _files.IsDropDownOpen = true;
        }
    }

    /// <summary>
    /// Installs a mod file the player downloaded themselves (for mods hosted where no release SHA-256 is listed, or
    /// with no release files). The same checks and review apply; the SHA-256 shown is the file's own.
    /// </summary>
    private async Task ReviewFileAsync()
    {
        if (_operation != null || Selected is not { CanInstallFile: true } mod || Build is not { } build) return;
        if (TopLevel.GetTopLevel(this) is not { } top) return;
        var path = await Dialogs.PickFileAsync(top, "Choose the mod file", "Mod files", ["*.zip", "*.dll", "*.asi", "*.luau"],
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) is { Length: > 0 } home && Directory.Exists(Path.Combine(home, "Downloads")) ? Path.Combine(home, "Downloads") : null);
        if (path == null) return;
        await RunAsync("Checking the file…", async token =>
        {
            var runner = _current(build) ?? throw new IOException("The runner changed or is busy. Check the selection and try again.");
            var name = Path.GetFileName(path);
            if (Path.GetExtension(name).ToLowerInvariant() is not (".zip" or ".dll" or ".asi" or ".luau"))
                throw new InvalidDataException(T("Choose a .zip, .dll, .asi or .luau file."));
            await using var file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, FileOptions.Asynchronous);
            if (file.Length is <= 0 or > 128L * 1024 * 1024) throw new InvalidDataException(T("The file is empty or too large."));
            var hash = Convert.ToHexString(await System.Security.Cryptography.SHA256.HashDataAsync(file, token));
            file.Position = 0;
            var ready = await PrepareAsync(file, name, runner, build, token);
            try
            {
                token.ThrowIfCancellationRequested();
                if (mod != Selected || Build != build || _current(build) != runner)
                    throw new IOException("The runner changed or is busy. Check the selection and try again.");
                var size = file.Length < 1048576 ? $"{file.Length / 1024d:0.#} KB" : $"{file.Length / 1048576d:0.##} MB";
                ShowPreview(mod, T("from file"), runner, ready, $"{mod.Name}   →   {runner.Name}", $"{path}  ·  {size}",
                    "SHA-256  " + hash + "\n" + T("This file was not checked against a published SHA-256. Make sure it came from the creator’s page."));
            }
            catch { ready.Dispose(); throw; }
        });
    }

    /// <summary>
    /// Downloads the creator's source (newest release tag, else newest tag, else the default branch), checks it is a plain
    /// Rust library, builds it with the Rust toolchain on this PC and shows the DLL in the usual review.
    /// </summary>
    private async Task BuildFromSourceAsync()
    {
        if (_operation != null || Selected is not { } mod || !PortwatchClient.CanBuildFrom(mod) || Build is not { } build) return;
        var owner = TopLevel.GetTopLevel(this) as Window;
        var tools = await Task.Run(PortwatchSource.FindToolchain);
        if (!tools.Ready)
        {
            await LocBox.Show(owner, T("To build mods from source, install first:") + "\n\n• " + string.Join("\n• ", tools.Missing)
                + "\n\n" + T("Then try again."), "Build from source", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var ask = string.Format(T("Build {0} from {1}?"), mod.Name, mod.RepoUrl) + "\n\n"
            + T("The launcher downloads the creator’s source code and compiles it on this PC with Rust. Only plain Rust libraries are built, so nothing from the project runs while it builds. The DLL it makes runs in the game like any mod: only build mods from creators you trust.");
        if (await LocBox.Show(owner, ask, "Build from source", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;

        await RunAsync("Downloading the source code…", async token =>
        {
            var runner = _current(build) ?? throw new IOException("The runner changed or is busy. Check the selection and try again.");
            var (reference, isTag) = await _client.SourceRefAsync(mod, token);
            var work = Directory.CreateTempSubdirectory("al-build-").FullName;
            try
            {
                await using (var archive = await _client.DownloadSourceAsync(mod, reference, null, token))
                    await Task.Run(() => PortwatchSource.Extract(archive, Path.Combine(work, "src"), token), token);
                var project = PortwatchSource.FindProject(Path.Combine(work, "src"));
                var crate = PortwatchSource.Check(project);
                _busyLabel.Text = T("Building…") + "  " + mod.Name + "  " + reference;
                var dll = await PortwatchSource.BuildAsync(project, crate, tools, Path.Combine(work, "target"), token);
                await using var file = new FileStream(dll, FileMode.Open, FileAccess.Read, FileShare.Read);
                var hash = Convert.ToHexString(await System.Security.Cryptography.SHA256.HashDataAsync(file, token));
                file.Position = 0;
                var name = crate + ".dll";
                var ready = await PrepareAsync(file, name, runner, build, token);
                try
                {
                    token.ThrowIfCancellationRequested();
                    if (mod != Selected || Build != build || _current(build) != runner)
                        throw new IOException("The runner changed or is busy. Check the selection and try again.");
                    var what = (isTag ? "" : T("branch") + " ") + reference;
                    ShowPreview(mod, T("built from") + " " + what, runner, ready, $"{mod.Name}  {what}   →   {runner.Name}",
                        $"{mod.RepoUrl}  ·  {T("built from source on this PC")}  ·  {name}",
                        "SHA-256  " + hash + "\n" + T("Built on this PC from the creator’s source code: there is no published SHA-256 to compare."));
                }
                catch { ready.Dispose(); throw; }
            }
            finally
            {
                try { Directory.Delete(work, recursive: true); }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* a temporary folder */ }
            }
        });
    }

    /// <summary>
    /// Checks the mod for the runner. A mod that needs VISE on a runner without it asks to install VISE there (the
    /// official release, by VISE's own installer), then is checked again.
    /// </summary>
    private async Task<PortwatchPackage> PrepareAsync(Stream file, string name, PortwatchRunner runner, string build, CancellationToken token,
        IReadOnlyDictionary<string, string>? replacing = null)
    {
        try { return await Task.Run(() => PortwatchPackage.Prepare(file, name, runner, token, replacing), token); }
        catch (ViseMissingException) when (_installVise != null && file.CanSeek)
        {
            var owner = TopLevel.GetTopLevel(this) as Window;
            var ask = string.Format(T("This mod runs on VISE, which {0} does not have yet. Install VISE into {0} now?"), runner.Name) + "\n\n"
                + T("The launcher downloads the official VISE release, checks its SHA-256 and runs VISE's own installer. It backs up every file it replaces (another loader's xinput1_4.dll too), and Kerosene keeps working.");
            if (await LocBox.Show(owner, ask, "VISE", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) throw;
            _busyLabel.Text = T("Installing VISE…") + "  " + runner.Name;
            if (!await _installVise(runner)) throw new IOException(T("VISE was not installed. The launcher log says why."));
            var fresh = _current(build) ?? throw new IOException("The runner changed or is busy. Check the selection and try again.");
            file.Position = 0;
            return await Task.Run(() => PortwatchPackage.Prepare(file, name, fresh, token, replacing), token);
        }
    }

    /// <summary>
    /// The paths an install adds, for the review. A folder with many files (PersistentCars' 1,860 UI pictures) is one
    /// line with its count rather than a line per file.
    /// </summary>
    internal static IEnumerable<string> ReviewLines(IReadOnlyList<string> paths)
    {
        const int many = 8;
        var counts = paths.GroupBy(p => Path.GetDirectoryName(p) ?? "").ToDictionary(g => g.Key, g => g.Count());
        var shown = new HashSet<string>();
        foreach (var path in paths)
        {
            var dir = Path.GetDirectoryName(path) ?? "";
            if (counts[dir] <= many) yield return path;
            else if (shown.Add(dir)) yield return dir + Path.DirectorySeparatorChar + "  " + string.Format(T("({0} files)"), counts[dir]);
        }
    }

    private void ShowPreview(PortwatchMod mod, string version, PortwatchRunner runner, PortwatchPackage ready, string name, string source, string digest)
    {
        _previewName.Text = name;
        _previewSource.Text = source;
        _previewDigest.Text = digest;
        _previewCompat.Text = Compatibility(mod);
        if (runner.Build is "revictory" or "victory-bogdy" or "victory-sandbar" && ready.UsesModsFolder)
            _previewCompat.Text += "\n" + T("VIctory runners share their mods folder.");
        _previewReplaces = null;
        _previewAsset = null;
        _filesHeading.Text = T(ready.IsUpdate ? "Files to update" : "Files to add");
        _filesNote.Text = T(ready.IsUpdate
            ? "The installed version’s files are replaced, and those the new version no longer has are removed. Settings you changed are kept."
            : "Existing files will not be replaced.")
            + (ready.Kept.Count > 0 ? "\n" + T("Kept as you changed them:") + "\n" + string.Join("\n", ready.Kept) : "")
            + (ready.NeedsCreatorFollowup ? "\n" + PortwatchPackage.CreatorFollowupText : "")
            + (ready.EnablesViseOverlay ? "\n" + T(PortwatchPackage.ViseOverlayText) : "")
            + (ready.CompanionText.Length > 0 ? "\n" + ready.CompanionText : "");
        _install.Content = T(ready.IsUpdate ? "Update" : "Install");
        _installPaths.Children.Clear();
        foreach (var path in ReviewLines(ready.Paths.ToList()))
            _installPaths.Children.Add(new TextBlock { Text = path, TextWrapping = TextWrapping.Wrap, Foreground = Hex("#F8FAFC"), FontFamily = new FontFamily("Cascadia Mono,Consolas,DejaVu Sans Mono,monospace"), Margin = new Thickness(0, 0, 0, 7), FontSize = 12.5 });
        _package = ready;
        _destination = runner;
        _previewMod = mod;
        _previewVersion = version;
        _catalogView.IsVisible = false;
        _preview.IsVisible = true;
        _refresh.IsVisible = false;
        Notify("");
    }

    private async Task InstallAsync()
    {
        if (_package is not { } package || _destination is not { } runner || _operation != null) return;
        await RunAsync("Installing…", async token =>
        {
            InstallingChanged?.Invoke(true);
            try
            {
                string? warning = null;
                var folders = await Task.Run(() => package.Install(() => Dispatcher.UIThread.Invoke(() => _current(runner.Build)), token), token);
                var old = _previewReplaces;
                if (_previewMod is { } mod)
                {
                    try
                    {
                        var leftovers = old == null ? [] : await Task.Run(() => PortwatchInstalls.RemoveLeftovers(old, package.Files.Select(f => f.Path)));
                        bool enabled = old?.Enabled ?? true;
                        if (!enabled)
                        {
                            try { PortwatchModSwitches.SetEnabled(package.Files.Select(f => f.Path), runner, enabled: false); }
                            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
                            {
                                enabled = true;
                                warning = T("Updated, but the mod could not be switched off, so it is enabled.");
                            }
                        }
                        PortwatchInstalls.Add(new(mod.Id, mod.Name, runner.Build, runner.Name, _previewVersion, DateTimeOffset.Now, package.Files.ToList(),
                            folders.Concat(old?.Folders ?? []).Distinct(StringComparer.OrdinalIgnoreCase).ToList(), _previewAsset, enabled));
                        if (leftovers.Count > 0)
                            warning = T("Updated. These files of the old version were left in place because they changed or are in use:") + "\n" + string.Join("\n", leftovers);
                    }
                    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                    {
                        warning = T("Installed, but the launcher could not record it, so it cannot remove it later.") + "\n" + ex.Message;
                    }
                    _installs = PortwatchInstalls.Load();
                    RescanRunners();
                }
                var result = warning ?? T(old != null ? "Updated" : "Installed") + "  ·  " + _previewMod?.Name + "  " + (old != null ? _previewVersion + "  " : "") + "→  " + runner.Name;
                Notify(result + (package.NeedsCreatorFollowup ? "\n" + PortwatchPackage.CreatorFollowupText : "")
                    + (package.OverlayResult != "" ? "\n" + T(package.OverlayResult) : ""));
            }
            finally
            {
                InstallingChanged?.Invoke(false);
                LeavePreview();
                Filter();
            }
        });
    }

    private void LeavePreview()
    {
        _package?.Dispose();
        _package = null;
        _destination = null;
        _previewMod = null;
        _previewReplaces = null;
        _previewAsset = null;
        _installPaths.Children.Clear();
        _preview.IsVisible = false;
        _catalogView.IsVisible = _refresh.IsVisible = true;
    }

    private async Task RunAsync(string message, Func<CancellationToken, Task> action, bool refreshing = false)
    {
        if (_operation != null || _closing) return;
        using var cancellation = _operation = new CancellationTokenSource();
        // Browsing remains available on refresh. Only a release review locks its input choices.
        _catalogView.IsEnabled = refreshing;
        _actions.IsEnabled = _preview.IsEnabled = _refresh.IsEnabled = false;
        _progress.IsIndeterminate = true;
        _toolbar.IsVisible = false;
        _busy.IsVisible = true;
        _busyLabel.Text = T(message);
        _checkUpdates.IsEnabled = _updateAll.IsEnabled = false;
        _updatesCancel.IsVisible = true;
        Notify("");
        _updatesStatus.Text = T(message);
        try { await action(cancellation.Token); }
        catch (OperationCanceledException) { Notify(cancellation.IsCancellationRequested ? "Cancelled." : "The request timed out. Try again."); }
        catch (HttpRequestException ex) when (ex.StatusCode is HttpStatusCode.Forbidden or HttpStatusCode.TooManyRequests)
        { Notify("GitHub is limiting requests. Try again later or open the creator’s page."); }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        { Notify("No published release was found. Open the creator’s page."); }
        catch (Exception ex) { Notify(ex.Message); }
        finally
        {
            _operation = null;
            _checkUpdates.IsEnabled = _updateAll.IsEnabled = true;
            _updatesCancel.IsVisible = false;
            if (string.IsNullOrEmpty(_status.Text)) _updatesStatus.Text = T("Ready to check for mod updates.");
            InstalledChanged?.Invoke();
            _busy.IsVisible = false;
            _toolbar.IsVisible = true;
            _catalogView.IsEnabled = _actions.IsEnabled = _preview.IsEnabled = _refresh.IsEnabled = true;
            if (_closing) Close();
        }
    }

    private void Notify(string message)
    {
        _status.IsVisible = message.Length > 0;
        _status.Text = T(message);
        if (message.Length > 0) _updatesStatus.Text = T(message);
    }

    private void Open(string? url)
    {
        if (url == null) return;
        try { ExternalLink.Open(url); }
        catch (Win32Exception ex) { Notify(ex.Message); }
    }
}
