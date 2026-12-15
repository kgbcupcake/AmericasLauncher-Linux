// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>Home > Play time (upstream v3.4.0): each runner's time from the sessions, the one played last first.</summary>
public partial class MainWindow
{
    private void UpdateHomePlayTime()
    {
        if (HomeView?.PlayTimePanel is not { } panel) return;
        var rows = SessionStore.PlayTimeByRunner(Sessions.Sessions);
        panel.Children.Clear();
        foreach (var (runner, played, last) in rows.Take(6))
        {
            var row = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
            row.Children.Add(new TextBlock { Text = runner, FontSize = 13, FontWeight = Avalonia.Media.FontWeight.SemiBold, Foreground = ThemeBrush("TextBrightBrush"), VerticalAlignment = VerticalAlignment.Center });
            var right = new TextBlock
            {
                Text = Localizer.T(SessionStore.PlayedText(played)) + "  ·  " + Localizer.T("Last played") + " " + last.ToLocalTime().ToString("d MMM yyyy"),
                FontSize = 12, Foreground = ThemeBrush("TextDimBrush"), VerticalAlignment = VerticalAlignment.Center,
            };
            Grid.SetColumn(right, 1);
            row.Children.Add(right);
            panel.Children.Add(row);
        }
        HomeView.PlayTimeEmptyText.IsVisible = rows.Count == 0;
        var total = TimeSpan.FromSeconds(rows.Sum(r => r.Played.TotalSeconds));
        HomeView.PlayTimeTotalText.Text = rows.Count == 0 ? "" : Localizer.T("In all:") + " " + Localizer.T(SessionStore.PlayedText(total));
    }
}
