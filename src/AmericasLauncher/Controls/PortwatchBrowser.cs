// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Layout;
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
/// Mods with their own installer in the launcher are handed back to it through <see cref="BuiltIn"/>.
/// </summary>
internal sealed class PortwatchBrowser : UserControl
{
    private sealed record Choice(string? Key, string Label)
    {
        public override string ToString() => Label;
    }

    private sealed record Row(PortwatchMod Item, bool Installed, bool Favourite = false)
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

    private bool IsFavourite(PortwatchMod mod) => _favourites.Contains(mod.Id, StringComparer.OrdinalIgnoreCase);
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
    private List<PortwatchFound> _found = new();
    private bool _closing, _filtering;

    // The page
    private readonly TextBox _search = new() { Watermark = "Search mods or creators", MaxLength = 150, Height = 36 };
    private readonly ComboBox _category = new() { Height = 36, HorizontalAlignment = HorizontalAlignment.Stretch };
    private readonly ComboBox _sort = new() { Height = 36, HorizontalAlignment = HorizontalAlignment.Stretch };
    private readonly ComboBox _runner = new() { Height = 36, Width = 230, IsEnabled = false };
    private readonly CheckBox _compatible = new() { Content = "Only reported working", IsEnabled = false, Margin = new Thickness(16, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center };
    private readonly ListBox _results = new() { Background = Brushes.Transparent };
    private readonly TextBlock _empty = new() { TextAlignment = TextAlignment.Center, Margin = new Thickness(18), Foreground = Hex("#94A3B8"), TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center };
    private readonly TextBlock _count = new() { FontSize = 11, FontWeight = FontWeight.SemiBold, Foreground = Hex("#CBD5E1"), VerticalAlignment = VerticalAlignment.Center };
    private readonly TextBlock _status = new() { FontSize = 12.5, Foreground = Hex("#FBBF24"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 10, 0, 0), IsVisible = false };
    private readonly StackPanel _toolbar = new() { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
    private readonly Button _refresh = Btn("Refresh", false);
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

    internal bool IsBusy => _operation != null;
    internal event Action<bool>? InstallingChanged;
    /// <summary>The name of a mod that the launcher installs with its own installer, when the player chose it; else null.</summary>
    internal string? BuiltIn { get; private set; }
    private PortwatchMod? Selected => (_results.SelectedItem as Row)?.Item;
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
        Func<PortwatchRunner, Task<bool>>? installVise = null, List<string>? favourites = null, Action? saveFavourites = null)
    {
        _installVise = installVise;
        _favourites = favourites ?? [];
        _saveFavourites = saveFavourites ?? (() => { });
        _runners = runners;
        _current = current;
        _builtInInstalled = builtInInstalled ?? (_ => []);
        _builtInRemove = builtInRemove;
        _client = client ?? new PortwatchClient();

        _category.Items.Add(new Choice(null, T("All categories")));
        _category.Items.Add(new Choice(FavouritesKey, "★ " + T("Favourites")));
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
        _results.ItemTemplate = new FuncDataTemplate<Row>((row, _) => RowView(row), true);
        _results.SelectionChanged += (_, _) => { if (!_filtering) ShowDetails(); };
        _files.SelectionChanged += (_, _) => { if (_files.IsVisible) _review.IsEnabled = _files.SelectedItem != null; };
        _review.Click += async (_, _) => await ReviewAsync();
        _fromFile.Click += async (_, _) => await ReviewFileAsync();
        _build.Click += async (_, _) => await BuildFromSourceAsync();
        _favourite.Click += (_, _) => ToggleFavourite();
        ToolTip.SetTip(_build, "Downloads the creator’s source code and builds the DLL on this PC with Rust (plain Rust libraries only).");
        _install.Click += async (_, _) => await InstallAsync();
        _refresh.Click += async (_, _) => await ReloadAsync();

        Content = BuildLayout();
        KeyDown += (_, e) =>
        {
            if (e.Key == Key.Escape && !_category.IsDropDownOpen && !_sort.IsDropDownOpen && !_runner.IsDropDownOpen && !_files.IsDropDownOpen)
            {
                GoBack();
                e.Handled = true;
            }
        };
    }

    private static Control RowView(Row row)
    {
        var icon = new Border
        {
            Background = Hex("#0F131C"), CornerRadius = new CornerRadius(9), Width = 36, Height = 36, Margin = new Thickness(0, 0, 11, 0), VerticalAlignment = VerticalAlignment.Center,
            Child = new TextBlock { Text = row.Item.Name.Length > 0 ? row.Item.Name[..1].ToUpperInvariant() : "?", FontSize = 16, FontWeight = FontWeight.Bold, Foreground = Hex("#93C5FD"), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center }
        };
        var likes = new TextBlock { Text = (row.Favourite ? "★  " : "") + "♥ " + row.Item.Likes, FontSize = 12, Foreground = Hex("#94A3B8"), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0, 0, 0) };
        var text = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        text.Children.Add(new TextBlock { Text = row.Item.Name, FontSize = 14, FontWeight = FontWeight.SemiBold, Foreground = Hex("#F8FAFC"), TextTrimming = TextTrimming.CharacterEllipsis });
        text.Children.Add(new TextBlock { Text = row.Subtitle, FontSize = 12, Foreground = Hex("#94A3B8"), TextTrimming = TextTrimming.CharacterEllipsis, Margin = new Thickness(0, 3, 0, 0) });
        var dock = new DockPanel { Margin = new Thickness(2, 3) };
        DockPanel.SetDock(likes, Dock.Right);
        DockPanel.SetDock(icon, Dock.Left);
        dock.Children.Add(likes);
        if (row.Installed)
        {
            var tag = new Border
            {
                Background = Hex("#14532D"), CornerRadius = new CornerRadius(5), Padding = new Thickness(7, 1, 7, 2), Margin = new Thickness(8, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center,
                Child = new TextBlock { Text = T("Installed"), FontSize = 11, FontWeight = FontWeight.SemiBold, Foreground = Hex("#86EFAC") }
            };
            DockPanel.SetDock(tag, Dock.Right);
            dock.Children.Add(tag);
        }
        dock.Children.Add(icon);
        dock.Children.Add(text);
        return dock;
    }

    private Control BuildLayout()
    {
        var root = new Grid { RowDefinitions = new RowDefinitions("Auto,*,Auto") };

        // Title bar: back, title, count; toolbar or progress on the right.
        var head = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*"), Margin = new Thickness(0, 0, 0, 16), Height = 38 };
        var back = Btn("←", false);
        back.Click += (_, _) => GoBack();
        ToolTip.SetTip(back, "Mods");
        var title = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        title.Children.Add(back);
        title.Children.Add(new TextBlock { Text = "Portwatch Mods", FontSize = 22, FontWeight = FontWeight.Bold, Foreground = Hex("#F8FAFC"), VerticalAlignment = VerticalAlignment.Center });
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

        // Catalog: filters, results, details.
        _catalogView.RowDefinitions = new RowDefinitions("Auto,Auto,*");
        var filters = new Grid { ColumnDefinitions = new ColumnDefinitions("0.95*,16,0.64*,10,0.64*") };
        Grid.SetColumn(_category, 2);
        Grid.SetColumn(_sort, 4);
        filters.Children.Add(_search);
        filters.Children.Add(_category);
        filters.Children.Add(_sort);
        _catalogView.Children.Add(filters);
        var runnerRow = new DockPanel { Margin = new Thickness(0, 10, 0, 14) };
        runnerRow.Children.Add(new TextBlock { Text = "Runner", FontSize = 12, Foreground = Hex("#94A3B8"), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) });
        runnerRow.Children.Add(_runner);
        runnerRow.Children.Add(_compatible);
        Grid.SetRow(runnerRow, 1);
        _catalogView.Children.Add(runnerRow);

        var body = new Grid { ColumnDefinitions = new ColumnDefinitions("0.95*,16,1.28*") };
        var list = new Grid();
        list.Children.Add(_results);
        list.Children.Add(_empty);
        body.Children.Add(Card(list));
        var side = new Grid { RowDefinitions = new RowDefinitions("*,Auto") };
        var d = new StackPanel { Margin = new Thickness(0, 0, 8, 0) };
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
        side.Children.Add(_details);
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
        side.Children.Add(_actions);
        var sideCard = Card(side, new Thickness(18, 16));
        Grid.SetColumn(sideCard, 2);
        body.Children.Add(sideCard);
        Grid.SetRow(body, 2);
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
        rs.Children.Add(new TextBlock { Text = "Files to add", FontSize = 16, FontWeight = FontWeight.SemiBold, Foreground = Hex("#F8FAFC") });
        rs.Children.Add(_installPaths);
        rs.Children.Add(new TextBlock { Text = "Existing files will not be replaced.", FontSize = 12, Foreground = Hex("#94A3B8") });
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

    internal async Task BrowseAsync()
    {
        await ReloadAsync();
        await _closed.Task;
    }

    internal void Close()
    {
        _closing = true;
        if (_operation != null)
        {
            // Wait for staging or rollback to finish before releasing the runner settings.
            _operation.Cancel();
            return;
        }
        _package?.Dispose();
        _closed.TrySetResult();
    }

    internal void GoBack()
    {
        if (_operation != null) _operation.Cancel();
        else if (_package != null) LeavePreview();
        else Close();
    }

    // ---- Catalog ----------------------------------------------------------------------------------------------------

    private Task ReloadAsync() => RunAsync("Loading Portwatch mods…", LoadCatalogAsync, refreshing: true);

    private async Task LoadCatalogAsync(CancellationToken token)
    {
        // Keep the current results and the user's live filter choices until a replacement is ready.
        var fresh = await _client.FetchAsync(token);
        token.ThrowIfCancellationRequested();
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

        var refreshing = _catalog != null;
        _catalog = fresh;
        RescanRunners();
        Filter(refreshing);
        Notify(fresh.SnapshotOnly ? "Live reports are unavailable. Showing Portwatch’s published catalog." : "");
    }

    private void Filter(bool refreshing = false)
    {
        if (_catalog == null) return;
        var previous = Selected?.Id;
        var search = (_search.Text ?? "").Trim();
        var category = (_category.SelectedItem as Choice)?.Key;
        var build = _compatible.IsChecked == true ? Build : null;
        var favourites = category == FavouritesKey;
        var matches = _catalog.Mods.Where(m => m.Matches(search, favourites ? null : category, build) && (!favourites || IsFavourite(m)));
        var sorted = _sort.SelectedIndex switch
        {
            1 => matches.OrderByDescending(m => m.Listed),
            2 => matches.OrderBy(m => m.Name, StringComparer.CurrentCultureIgnoreCase),
            _ => matches.OrderByDescending(m => m.Likes).ThenByDescending(m => m.Stars)
        };
        var rows = sorted.Select(m => new Row(m, IsInstalled(m), IsFavourite(m))).ToList();
        _filtering = true;
        try
        {
            _results.ItemsSource = rows;
            _results.SelectedItem = rows.Find(r => r.Item.Id == previous)
                ?? rows.FirstOrDefault(r => r.Item.Category != "launchers") ?? rows.FirstOrDefault();
        }
        finally { _filtering = false; }
        ShowDetails();
        _count.Text = $"{rows.Count} / {_catalog.Mods.Count}";
        _empty.Text = rows.Count > 0 ? "" : favourites && _favourites.Count == 0
            ? T("No favourites yet. Pick a mod and press Add to favourites.")
            : T("No matching mods. Try a different search or filter.");
        _empty.IsVisible = rows.Count == 0;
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
        var recorded = new HashSet<string>(_installs.SelectMany(i => i.Files.Select(f => f.Path)), StringComparer.OrdinalIgnoreCase);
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
        if (mod.BuiltIn != null) { BuiltIn = mod.BuiltIn; Close(); return; }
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
    private async Task<PortwatchPackage> PrepareAsync(Stream file, string name, PortwatchRunner runner, string build, CancellationToken token)
    {
        try { return await Task.Run(() => PortwatchPackage.Prepare(file, name, runner, token), token); }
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
            return await Task.Run(() => PortwatchPackage.Prepare(file, name, fresh, token), token);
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
        _installPaths.Children.Clear();
        foreach (var path in ready.Paths)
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
                if (_previewMod is { } mod)
                {
                    try
                    {
                        PortwatchInstalls.Add(new(mod.Id, mod.Name, runner.Build, runner.Name, _previewVersion, DateTimeOffset.Now, package.Files.ToList(), folders.ToList()));
                    }
                    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                    {
                        warning = T("Installed, but the launcher could not record it, so it cannot remove it later.") + "\n" + ex.Message;
                    }
                    _installs = PortwatchInstalls.Load();
                    RescanRunners();
                }
                Notify(warning ?? T("Installed") + "  ·  " + _previewMod?.Name + "  →  " + runner.Name);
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
        Notify("");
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
    }

    private void Open(string? url)
    {
        if (url == null) return;
        try { ExternalLink.Open(url); }
        catch (Win32Exception ex) { Notify(ex.Message); }
    }
}
