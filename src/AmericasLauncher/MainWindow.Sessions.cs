// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using System.Globalization;
using System.IO;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// What each run leaves behind: how long it was, how it ended and, when the game started with MangoHud, its frame
/// rate (<see cref="FrameLog"/>). The Darner page compares the builds by it; the files are in <see cref="SessionStore"/>.
/// </summary>
public partial class MainWindow
{
    private SessionStore? _sessionStore;
    private SessionStore Sessions => _sessionStore ??= new SessionStore(Paths.Root);

    // The profile "Play" was pressed on: the start that follows takes it, for its session.
    private string? _sessionProfile;

    /// <summary>Before a start: what an earlier run (or another program) left in the frame log folder is not this run's.</summary>
    private static void ClearFrameLogs()
    {
        if (!OperatingSystem.IsLinux()) return;
        FrameLog.Clear(FrameLog.Dir);
        // MangoHud writes its log into the folder but does not make it.
        try { Directory.CreateDirectory(FrameLog.Dir); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* then there is no frame rate for this run */ }
    }

    private void RecordSession(RunInfo run, Action<string> log, string? buildSha, bool preload, string? profile)
    {
        try
        {
            FrameStats? frames = null;
            if (OperatingSystem.IsLinux())
            {
                if (_config.UseMangoHud) frames = FrameLog.ReadSince(FrameLog.Dir, run.StartedUtc.AddSeconds(-5));
                FrameLog.Clear(FrameLog.Dir);
            }
            SaveBackupAfterGame();   // the game has closed: its last save is backed up shortly
            if (SessionStore.From(run, buildSha, profile, preload, frames) is not { } session) return;
            Sessions.Add(session);
            UpdateHomePlayTime();
            var length = SessionStore.PlayedText(TimeSpan.FromSeconds(session.Seconds));
            log(session is { AverageFps: { } average, Low1Fps: { } low }
                ? $"Session: {length}. Average {SessionStore.FpsText(average)} fps, 1% low {SessionStore.FpsText(low)} fps."
                : $"Session: {length}.");
            if (session.Measured && SessionStore.FindRegression(Sessions.Sessions, session.BuildSha, sha => NvBuilds.Find(sha)?.Name) is { } slower)
            {
                log("[!] " + slower.Text() + " The Sessions page offers to go back.");
                if (!IsActive) Notify("This build runs slower", slower.Text());
            }
            if (NvComparePanel.IsVisible) RefreshNvCompare();
            if (SessionsView.IsVisible) RefreshSessionsPage();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            log("The session could not be written down: " + ex.Message);
        }
    }

    internal void NvCompare_Click(object? sender, RoutedEventArgs e)
    {
        NvComparePanel.IsVisible = !NvComparePanel.IsVisible;
        NvCompareButton.Content = NvComparePanel.IsVisible ? "Hide the comparison" : "Compare builds";
        if (NvComparePanel.IsVisible) RefreshNvCompare();
    }

    /// <summary>The table of the builds' sessions: one line per build, the one played last on top.</summary>
    private void RefreshNvCompare()
    {
        NvComparePanel.Children.Clear();
        var rows = SessionStore.Summarize(Sessions.Sessions.Where(s => s.BuildSha.Length > 0), sha => NvBuilds.Find(sha)?.Name);
        if (rows.Count == 0)
        {
            NvComparePanel.Children.Add(new TextBlock
            {
                Text = "No sessions yet. Each run with Darner is written down from now on.",
                FontSize = 12.5, Foreground = Dialogs.Hex("#94A3B8"), TextWrapping = TextWrapping.Wrap
            });
        }
        else
        {
            var active = NvidiaInstalled ? NvBuilds.ActiveFor(NvidiaExe)?.Sha256 : null;
            var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("2*,Auto,Auto,Auto,Auto,Auto,Auto") };
            void Cell(int row, int column, string text, string color, bool bold = false)
            {
                var cell = new TextBlock
                {
                    Text = text, FontSize = 12.5, Foreground = Dialogs.Hex(color), FontWeight = bold ? FontWeight.SemiBold : FontWeight.Normal,
                    Margin = new Thickness(column == 0 ? 0 : 18, 4, 0, 4), TextTrimming = TextTrimming.CharacterEllipsis,
                    HorizontalAlignment = column == 0 ? HorizontalAlignment.Left : HorizontalAlignment.Right
                };
                Grid.SetRow(cell, row);
                Grid.SetColumn(cell, column);
                grid.Children.Add(cell);
            }
            grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            var heads = new[] { "Darner build", "Sessions", "Played", "Average fps", "1% low", "Ended with an error", "Last played" };
            for (var c = 0; c < heads.Length; c++) Cell(0, c, heads[c], "#94A3B8", bold: true);
            // The best measured average is green: what the comparison is for.
            var best = rows.Where(r => r.AverageFps != null).Select(r => r.AverageFps!.Value).DefaultIfEmpty(0).Max();
            var measured = rows.Count(r => r.AverageFps != null);
            for (var i = 0; i < rows.Count; i++)
            {
                var r = rows[i];
                grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
                Cell(i + 1, 0, r.Name, r.Key == active ? "#86EFAC" : "#F8FAFC", bold: true);
                Cell(i + 1, 1, r.Sessions.ToString(CultureInfo.InvariantCulture), "#CBD5E1");
                Cell(i + 1, 2, SessionStore.PlayedText(r.Played), "#CBD5E1");
                Cell(i + 1, 3, r.AverageFps is { } average ? SessionStore.FpsText(average) : "–",
                    measured > 1 && r.AverageFps == best ? "#86EFAC" : "#CBD5E1", bold: r.AverageFps != null);
                Cell(i + 1, 4, r.Low1Fps is { } low ? SessionStore.FpsText(low) : "–", "#CBD5E1");
                Cell(i + 1, 5, r.Errors.ToString(CultureInfo.InvariantCulture), r.Errors > 0 ? "#FBBF24" : "#CBD5E1");
                Cell(i + 1, 6, NvDay(r.LastUtc), "#CBD5E1");
            }
            NvComparePanel.Children.Add(grid);
        }
        NvComparePanel.Children.Add(new TextBlock
        {
            Text = OperatingSystem.IsLinux()
                ? "The frame rates are measured by MangoHud: turn it on in Settings > Linux. Runs shorter than 2 minutes and runs that preloaded are left out of them. The build in use is green."
                : "Frame rates are measured on Linux only (by MangoHud). The build in use is green.",
            FontSize = 11.5, Foreground = Dialogs.Hex("#94A3B8"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 8, 0, 0)
        });
    }

    /// <summary>
    /// The warning on top of the Sessions page while the Darner build in use runs noticeably slower than the build
    /// measured before it (<see cref="SessionStore.FindRegression"/>), with a button that goes back to that build
    /// when it is still kept. Null when there is nothing to say.
    /// </summary>
    private Control? RegressionBanner()
    {
        var active = NvidiaInstalled ? NvBuilds.ActiveFor(NvidiaExe)?.Sha256 : null;
        if (active == null ||
            SessionStore.FindRegression(Sessions.Sessions, active, sha => NvBuilds.Find(sha)?.Name) is not { } slower) return null;
        var panel = new StackPanel();
        panel.Children.Add(new TextBlock
        {
            Text = slower.Text(), FontSize = 13, FontWeight = FontWeight.SemiBold, Foreground = Dialogs.Hex("#FBBF24"), TextWrapping = TextWrapping.Wrap
        });
        panel.Children.Add(new TextBlock
        {
            Text = "Measured by MangoHud over the sessions of each build. Other Game Settings or another place in the game change the frame rate too.",
            FontSize = 11.5, Foreground = Dialogs.Hex("#94A3B8"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 4, 0, 0)
        });
        if (NvBuilds.Find(slower.PreviousSha) is { } previous)
        {
            var back = new Button
            {
                Content = $"Go back to {previous.Name}", Theme = Dialogs.Theme("SecondaryButton"), Padding = new Thickness(14, 6, 14, 6),
                Margin = new Thickness(0, 10, 0, 0), HorizontalAlignment = HorizontalAlignment.Left,
                [ToolTip.TipProperty] = "Puts the build that ran faster in the game folder as darner.exe. The slower build stays kept."
            };
            back.Click += async (_, _) =>
            {
                await NvUseBuildAsync(previous);
                RefreshSessionsPage();
            };
            panel.Children.Add(back);
        }
        return new Border
        {
            Background = Dialogs.Hex("#2A2110"), BorderBrush = Dialogs.Hex("#92670E"), BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(8), Padding = new Thickness(14, 10), Margin = new Thickness(0, 0, 0, 12), Child = panel
        };
    }

    /// <summary>The most sessions the page lists (the file keeps more).</summary>
    private const int SessionsShown = 200;

    /// <summary>Sessions page: one line per run, the newest on top.</summary>
    private void RefreshSessionsPage()
    {
        SessionsPanel.Children.Clear();
        var all = Sessions.Sessions;
        if (all.Count == 0)
        {
            SessionsSummaryText.Text = "No sessions yet. Each run is written down from now on.";
            SessionsNoteText.Text = "";
            return;
        }
        var played = SessionStore.PlayedText(TimeSpan.FromSeconds(all.Sum(s => (long)s.Seconds)));
        SessionsSummaryText.Text = all.Count == 1 ? $"1 session, {played} played" : $"{all.Count} sessions, {played} played";

        if (RegressionBanner() is { } banner) SessionsPanel.Children.Add(banner);

        var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,Auto,*,Auto,Auto,Auto,Auto,Auto") };
        void Cell(int row, int column, string text, string color, bool bold = false)
        {
            var right = column is 4 or 5 or 6;
            var cell = new TextBlock
            {
                Text = text, FontSize = 12.5, Foreground = Dialogs.Hex(color), FontWeight = bold ? FontWeight.SemiBold : FontWeight.Normal,
                Margin = new Thickness(column == 0 ? 0 : 18, 4, 0, 4), TextTrimming = TextTrimming.CharacterEllipsis,
                HorizontalAlignment = right ? HorizontalAlignment.Right : HorizontalAlignment.Left
            };
            Grid.SetRow(cell, row);
            Grid.SetColumn(cell, column);
            grid.Children.Add(cell);
        }
        grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        var heads = new[] { "Started", "Runner", "Darner build", "Profile", "Length", "Average fps", "1% low", "How it ended" };
        for (var c = 0; c < heads.Length; c++) Cell(0, c, heads[c], "#94A3B8", bold: true);
        var row = 1;
        foreach (var s in all.Reverse().Take(SessionsShown))
        {
            grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            Cell(row, 0, s.StartedUtc.ToLocalTime().ToString("d MMM HH:mm", CultureInfo.InvariantCulture), "#CBD5E1");
            Cell(row, 1, s.Runner, "#F8FAFC", bold: true);
            Cell(row, 2, s.BuildSha.Length > 0 ? NvBuilds.Find(s.BuildSha)?.Name ?? s.Build : "–", "#CBD5E1");
            Cell(row, 3, s.Profile.Length > 0 ? s.Profile : "–", "#CBD5E1");
            Cell(row, 4, SessionStore.PlayedText(TimeSpan.FromSeconds(s.Seconds)), "#CBD5E1");
            Cell(row, 5, s.AverageFps is { } average ? SessionStore.FpsText(average) : "–", "#CBD5E1", bold: s.AverageFps != null);
            Cell(row, 6, s.Low1Fps is { } low ? SessionStore.FpsText(low) : "–", "#CBD5E1");
            var (ended, color) = s.Ended switch
            {
                "error" => ($"Error code {s.ExitCode?.ToString(CultureInfo.InvariantCulture) ?? "?"}", "#FBBF24"),
                "stopped" => ("Stopped", "#CBD5E1"),
                _ => ("Ended well", "#86EFAC"),
            };
            Cell(row, 7, s.Preload ? $"{ended} · with a preload" : ended, color);
            row++;
        }
        SessionsPanel.Children.Add(grid);
        SessionsNoteText.Text = (all.Count > SessionsShown ? $"The newest {SessionsShown} are shown.\n" : "") +
            (OperatingSystem.IsLinux()
                ? "The frame rates are measured by MangoHud: turn it on in Settings > Linux."
                : "Frame rates are measured on Linux only (by MangoHud).");
    }
}
