// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Controls.Shapes;
using Avalonia.Media.Imaging;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>Home's session summary and the preflight results already used before launch.</summary>
public partial class MainWindow
{
    private void UpdateHomePlayTime()
    {
        if (HomeView is null) return;
        RefreshHomeUpdates();
        var all = Sessions.Sessions;
        var recent = all.Reverse().Take(3).ToList();
        RecentSessionsPanel.Children.Clear();
        RecentSessionsEmptyText.IsVisible = recent.Count == 0;
        for (var index = 0; index < recent.Count; index++)
        {
            var session = recent[index];
            var row = new Grid { ColumnDefinitions = new ColumnDefinitions("28,52,*,Auto"), Height = 74 };
            var track = new Panel();
            if (index < recent.Count - 1) track.Children.Add(new Border { Width = 1, Height = 74, Background = ThemeBrush("AccentBrush"), HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 37, 0, -37) });
            track.Children.Add(new Ellipse { Width = 11, Height = 11, StrokeThickness = 1.5, Stroke = ThemeBrush("AccentBrush"), Fill = index == 0 ? ThemeBrush("AccentBrush") : Dialogs.Hex("#102332"), VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center });
            row.Children.Add(track);
            Control icon = new Border { Width = 40, Height = 40, CornerRadius = new CornerRadius(8), Background = Dialogs.Hex("#1A3443"), BorderBrush = Dialogs.Hex("#476576"), BorderThickness = new Thickness(1), Child = new TextBlock { Text = session.Runner[..1].ToUpperInvariant(), FontSize = 23, FontWeight = FontWeight.Bold, Foreground = ThemeBrush("TextBrightBrush"), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center }, VerticalAlignment = VerticalAlignment.Center };
            if (session.Runner.Equals("VODKA", StringComparison.OrdinalIgnoreCase))
            {
                using var stream = Avalonia.Platform.AssetLoader.Open(new Uri("avares://AmericasLauncher/assets/launchers/vodka.png"));
                icon = new Image { Source = new Bitmap(stream), Width = 40, Height = 40, VerticalAlignment = VerticalAlignment.Center };
            }
            Grid.SetColumn(icon, 1); row.Children.Add(icon);
            var started = session.StartedUtc.ToLocalTime();
            var ended = started.AddSeconds(session.Seconds);
            var when = ended.Date == DateTime.Today ? "Ended at " + ended.ToString("h:mm tt")
                : ended.Date == DateTime.Today.AddDays(-1) ? "Ended yesterday at " + ended.ToString("h:mm tt")
                : "Ended " + ended.ToString("d MMM 'at' h:mm tt");
            var description = new StackPanel { Spacing = 4, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0, 12, 0) };
            description.Children.Add(new TextBlock { Text = session.Runner, FontSize = 14, FontWeight = FontWeight.SemiBold, Foreground = ThemeBrush("TextBrightBrush"), TextTrimming = TextTrimming.CharacterEllipsis });
            description.Children.Add(new TextBlock { Text = when, FontSize = 12, Foreground = ThemeBrush("TextDimBrush"), TextTrimming = TextTrimming.CharacterEllipsis });
            if (session.FramesText() is { } frames)
                description.Children.Add(new TextBlock { Text = frames, FontSize = 11.5, Foreground = ThemeBrush("AccentBrush"), TextTrimming = TextTrimming.CharacterEllipsis });
            Grid.SetColumn(description, 2); row.Children.Add(description);
            var length = new Border { BorderThickness = new Thickness(1, 0, 0, 0), BorderBrush = Dialogs.Hex("#365262"), Padding = new Thickness(18, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center, Child = new TextBlock { Text = Localizer.T(SessionStore.PlayedText(TimeSpan.FromSeconds(session.Seconds))), FontSize = 12, Foreground = ThemeBrush("TextBrush") } };
            Grid.SetColumn(length, 3); row.Children.Add(length);
            RecentSessionsPanel.Children.Add(row);
            if (index < recent.Count - 1) RecentSessionsPanel.Children.Add(new Border { Height = 1, Background = ThemeBrush("BorderBrush"), Margin = new Thickness(50, 0, 0, 0) });
        }

        var now = DateTime.Now;
        var monthStart = new DateTime(now.Year, now.Month, 1);
        var monthly = all.Where(s => s.StartedUtc.ToLocalTime() >= monthStart).ToList();
        var monthlySeconds = monthly.Sum(s => (long)s.Seconds);
        MonthlyPlayTimeText.Text = Localizer.T(SessionStore.PlayedText(TimeSpan.FromSeconds(monthlySeconds)));
        MonthlySessionsText.Text = monthly.Count.ToString(System.Globalization.CultureInfo.InvariantCulture);
        var lastSession = all.OrderByDescending(s => s.StartedUtc).FirstOrDefault();
        HomeView.LastSessionRunnerText.Text = lastSession?.Runner ?? "";
        if (lastSession is null)
            HomeView.LastSessionDetailsText.Text = "No sessions recorded yet.";
        else
        {
            var ended = lastSession.Ended switch
            {
                "error" => $"Ended with error code {lastSession.ExitCode?.ToString() ?? "unknown"}",
                "stopped" => "Stopped",
                _ => "Ended normally"
            };
            HomeView.LastSessionDetailsText.Text = $"{Localizer.T(SessionStore.PlayedText(TimeSpan.FromSeconds(lastSession.Seconds)))}  ·  {ended}" +
                (lastSession.FramesText() is { } frames ? "\n" + frames : "");
        }

        var chart = HomeView.MonthlyActivityChart;
        chart.Children.Clear();
        var totals = Enumerable.Range(0, 6).Select(i => monthly.Where(s => Math.Min(5, (s.StartedUtc.ToLocalTime().Day - 1) / 6) == i).Sum(s => (double)s.Seconds)).ToArray();
        var maximum = Math.Max(1, totals.Max());
        var points = totals.Select((value, i) => new Point(8 + i * 56, 54 - value / maximum * 46)).ToArray();
        var area = new Polygon { Points = new Points(new[] { new Point(8, 64) }.Concat(points).Append(new Point(288, 64))), Fill = new LinearGradientBrush { StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative), EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative), GradientStops = new GradientStops { new GradientStop(Color.Parse("#6654CFC5"), 0), new GradientStop(Color.Parse("#0054CFC5"), 1) } } };
        chart.Children.Add(area);
        chart.Children.Add(new Polyline { Points = new Points(points), Stroke = ThemeBrush("AccentBrush"), StrokeThickness = 2 });
        foreach (var point in points)
        {
            var dot = new Ellipse { Width = 6, Height = 6, Fill = ThemeBrush("AccentBrush") };
            Canvas.SetLeft(dot, point.X - 3); Canvas.SetTop(dot, point.Y - 3); chart.Children.Add(dot);
        }
        ToolTip.SetTip(chart, "Play time by six-day period this month");
        HomeHealthPanel.Children.Clear();
        var issues = _checks.Count(c => c.State == CheckState.Problem);
        var warnings = _checks.Count(c => c.State == CheckState.Warning);
        HomeHealthSummaryText.Text = _checks.Count == 0 ? "Checks have not run yet"
            : issues > 0 ? $"{issues} issue{(issues == 1 ? "" : "s")} found"
            : warnings > 0 ? $"{warnings} item{(warnings == 1 ? "" : "s")} to review"
            : "All systems ready";
        var overallColor = issues > 0 ? "#F87171" : warnings > 0 ? "#FBBF24" : "#2EE6C5";
        HomeView.HomeHealthMark.BorderBrush = Dialogs.Hex(overallColor);
        HomeView.HomeHealthGlyph.Foreground = Dialogs.Hex(overallColor);
        HomeView.HomeHealthGlyph.Text = issues > 0 || warnings > 0 ? "!" : "✓";
        foreach (var check in _checks.OrderBy(c => c.State == CheckState.Problem ? 0 : c.State == CheckState.Warning ? 1 : 2).Take(4))
        {
            var color = check.State switch
            {
                CheckState.Problem => "#F87171",
                CheckState.Warning => "#FBBF24",
                _ => "#2EE6C5"
            };
            var row = new Grid { ColumnDefinitions = new ColumnDefinitions("30,*,Auto"), Margin = new Thickness(0, 7) };
            row.Children.Add(new TextBlock { Text = check.State == CheckState.Ok ? "✓" : "!", FontSize = 19, Foreground = Dialogs.Hex(color), VerticalAlignment = VerticalAlignment.Center });
            var title = new TextBlock { Text = check.Title, FontSize = 13, FontWeight = FontWeight.SemiBold, Foreground = ThemeBrush("TextBrush"), VerticalAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(4, 0, 10, 0) };
            Grid.SetColumn(title, 1); row.Children.Add(title);
            var state = new TextBlock
            {
                Text = check.State switch { CheckState.Problem => "Problem", CheckState.Warning => "Review", _ => "Ready" },
                FontSize = 11.5, Foreground = Dialogs.Hex(color), VerticalAlignment = VerticalAlignment.Center
            };
            var badge = new Border { Background = Dialogs.Hex("#263C8273"), CornerRadius = new CornerRadius(12), Padding = new Thickness(12, 3), Child = state, VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(badge, 2);
            row.Children.Add(badge);
            HomeHealthPanel.Children.Add(new Border { Height = 1, Background = ThemeBrush("BorderBrush") });
            HomeHealthPanel.Children.Add(row);
        }
    }

    private async Task RefreshHomeChecksAsync()
    {
        await RefreshChecksAsync();
        UpdateHomePlayTime();
    }
}
