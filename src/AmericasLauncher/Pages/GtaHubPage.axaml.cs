// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using AmericasLauncher.Platform;
using AmericasLauncher.Services;

namespace AmericasLauncher.Pages;

public partial class GtaHubPage : UserControl
{
    private readonly GtaHubRepositories _repositories = new();
    private readonly DispatcherTimer _refreshTimer = new() { Interval = TimeSpan.FromMinutes(1) };
    private readonly DispatcherTimer _searchTimer = new() { Interval = TimeSpan.FromMilliseconds(350) };
    private CancellationTokenSource? _request;
    private bool _active;
    private int _page = 1;
    private bool _hasMore;
    private IReadOnlyList<GtaHubRepository> _shown = [];

    public GtaHubPage()
    {
        InitializeComponent();
        _refreshTimer.Tick += (_, _) => _ = LoadAsync();
        _searchTimer.Tick += (_, _) =>
        {
            _searchTimer.Stop();
            _ = LoadAsync(1, scrollTop: true);
        };
        PreviousButton.IsEnabled = false;
        NextButton.IsEnabled = false;
    }

    public void Activate()
    {
        if (_active) return;
        _active = true;
        _refreshTimer.Start();
        _ = LoadAsync();
    }

    public void Deactivate()
    {
        _active = false;
        _refreshTimer.Stop();
        _searchTimer.Stop();
        _request?.Cancel();
    }

    private async Task LoadAsync(int? requestedPage = null, bool scrollTop = false)
    {
        if (!_active) return;
        _request?.Cancel();
        var request = new CancellationTokenSource();
        _request = request;
        var page = requestedPage ?? _page;
        RefreshButton.IsEnabled = false;
        PreviousButton.IsEnabled = false;
        NextButton.IsEnabled = false;
        StatusText.Text = page != _page ? $"Loading page {page}…"
            : _shown.Count == 0 ? "Loading GTAHub repositories…" : "Refreshing GTAHub repositories…";
        try
        {
            var mode = (FilterBox.SelectedItem as ComboBoxItem)?.Tag as string ?? "all";
            var sort = (SortBox.SelectedItem as ComboBoxItem)?.Tag as string ?? "stars";
            var result = await _repositories.SearchAsync(SearchBox.Text ?? "", mode, sort, page, request.Token);
            if (!_active || request != _request) return;
            _page = page;
            _shown = result.Repositories;
            Render(result.HasMore);
            if (scrollTop)
            {
                RepositoryScroll.Offset = new Vector(0, 0);
                Dispatcher.UIThread.Post(() => RepositoryScroll.Offset = new Vector(0, 0), DispatcherPriority.Background);
            }
            UpdatedText.Text = $"Updated {DateTime.Now:t} · refreshes every minute";
            StatusText.Text = _shown.Count == 0 ? "No repositories match this search or filter." : $"Showing {_shown.Count} live repositories";
        }
        catch (OperationCanceledException) when (request.IsCancellationRequested) { }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or InvalidDataException or System.Text.Json.JsonException)
        {
            if (_active && request == _request)
                StatusText.Text = page != _page
                    ? $"Could not load page {page}. Press Next to retry."
                    : _shown.Count == 0
                    ? "GTAHub is unavailable. Check your connection and press Refresh."
                    : "Could not refresh GTAHub. Showing the last loaded results.";
        }
        finally
        {
            if (request == _request)
            {
                // Clear before disposing: a later Cancel() on a disposed source throws
                // ObjectDisposedException, which silently killed Next/Refresh/search.
                _request = null;
                RefreshButton.IsEnabled = true;
                PreviousButton.IsEnabled = _page > 1;
                NextButton.IsEnabled = _hasMore;
            }
            request.Dispose();
        }
    }

    private void Render(bool hasMore)
    {
        _hasMore = hasMore;
        RepositoryGrid.Children.Clear();
        RepositoryGrid.RowDefinitions.Clear();
        for (var index = 0; index < _shown.Count; index++)
        {
            if (index % 2 == 0) RepositoryGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            var card = MakeCard(_shown[index]);
            Grid.SetColumn(card, index % 2);
            Grid.SetRow(card, index / 2);
            RepositoryGrid.Children.Add(card);
        }
        PageText.Text = $"Page {_page}";
        PreviousButton.IsEnabled = _page > 1;
        NextButton.IsEnabled = hasMore;
    }

    private static Control MakeCard(GtaHubRepository repo)
    {
        var title = new TextBlock
        {
            Text = repo.FullName.Replace("/", "  /  "), FontSize = 15, FontWeight = FontWeight.SemiBold,
            Foreground = Brush("#FF5A91"), TextTrimming = TextTrimming.CharacterEllipsis,
            VerticalAlignment = VerticalAlignment.Center
        };
        var metrics = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10, VerticalAlignment = VerticalAlignment.Center };
        if (!string.IsNullOrWhiteSpace(repo.Language))
        {
            metrics.Children.Add(new Ellipse
            {
                Width = 9, Height = 9, Fill = Brush(repo.Language.Equals("Rust", StringComparison.OrdinalIgnoreCase) ? "#E9AF90" : "#A1D35B"),
                VerticalAlignment = VerticalAlignment.Center
            });
            metrics.Children.Add(new TextBlock { Text = repo.Language, FontSize = 11, Foreground = Brush("#B5AFD3"), VerticalAlignment = VerticalAlignment.Center });
        }
        metrics.Children.Add(new TextBlock { Text = $"☆ {repo.Stars}", FontSize = 11, Foreground = Brush("#B5AFD3") });
        metrics.Children.Add(new TextBlock { Text = $"⑂ {repo.Forks}", FontSize = 11, Foreground = Brush("#B5AFD3") });
        var top = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
        top.Children.Add(title);
        Grid.SetColumn(metrics, 1);
        top.Children.Add(metrics);

        var body = new StackPanel { Spacing = 9 };
        body.Children.Add(top);
        body.Children.Add(new TextBlock
        {
            Text = string.IsNullOrWhiteSpace(repo.Description) ? "No description provided." : repo.Description,
            FontSize = 12, Foreground = Brush("#B5AFD3"), TextWrapping = TextWrapping.Wrap,
            TextTrimming = TextTrimming.CharacterEllipsis, MaxLines = 3, MinHeight = 32
        });
        body.Children.Add(new TextBlock
        {
            Text = $"Updated {RelativeTime(repo.UpdatedAt)}{(repo.Mirror ? "  ·  mirror" : "")}",
            FontSize = 11, Foreground = Brush("#9791BA")
        });
        var card = new Button
        {
            Content = body, Theme = Dialogs.Theme("SecondaryButton"),
            HorizontalContentAlignment = HorizontalAlignment.Stretch,
            HorizontalAlignment = HorizontalAlignment.Stretch, VerticalAlignment = VerticalAlignment.Stretch,
            Padding = new Thickness(17, 14), Margin = new Thickness(0, 0, 12, 12), MinHeight = 134,
            Background = Brush("#191827"), BorderBrush = Brush("#3B3958"), BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(7)
        };
        ToolTip.SetTip(card, $"Open {repo.FullName} on GTAHub");
        card.Click += (_, _) => Platforms.Current.OpenUrl(repo.Url);
        return card;
    }

    private static IBrush Brush(string color) => SolidColorBrush.Parse(color);

    private static string RelativeTime(DateTimeOffset updated)
    {
        if (updated == default) return "recently";
        var age = DateTimeOffset.UtcNow - updated;
        if (age < TimeSpan.FromMinutes(1)) return "just now";
        if (age < TimeSpan.FromHours(1)) return $"{Math.Max(1, (int)age.TotalMinutes)} minutes ago";
        if (age < TimeSpan.FromDays(1)) return $"{(int)age.TotalHours} hours ago";
        if (age < TimeSpan.FromDays(2)) return "yesterday";
        if (age < TimeSpan.FromDays(7)) return $"{(int)age.TotalDays} days ago";
        return updated.ToLocalTime().ToString("d");
    }

    private void Search_Changed(object? sender, TextChangedEventArgs e)
    {
        if (!_active) return;
        _searchTimer.Stop();
        _searchTimer.Start();
    }

    private void Filter_Changed(object? sender, SelectionChangedEventArgs e)
    {
        if (!_active) return;
        _ = LoadAsync(1, scrollTop: true);
    }

    private void Refresh_Click(object? sender, RoutedEventArgs e) => _ = LoadAsync();
    private void Previous_Click(object? sender, RoutedEventArgs e) { if (_page > 1) _ = LoadAsync(_page - 1, scrollTop: true); }
    private void Next_Click(object? sender, RoutedEventArgs e) { if (_hasMore) _ = LoadAsync(_page + 1, scrollTop: true); }
    private void OpenSite_Click(object? sender, RoutedEventArgs e) =>
        Platforms.Current.OpenUrl("https://git.gtahub.st/explore/repos?q=&only_show_relevant=false&sort=moststars");
}
