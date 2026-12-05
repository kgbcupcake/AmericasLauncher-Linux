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
            if (SessionStore.From(run, buildSha, profile, preload, frames) is not { } session) return;
            Sessions.Add(session);
            var length = SessionStore.PlayedText(TimeSpan.FromSeconds(session.Seconds));
            log(session is { AverageFps: { } average, Low1Fps: { } low }
                ? $"Session: {length}. Average {SessionStore.FpsText(average)} fps, 1% low {SessionStore.FpsText(low)} fps."
                : $"Session: {length}.");
            if (NvComparePanel.IsVisible) RefreshNvCompare();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            log("The session could not be written down: " + ex.Message);
        }
    }

    private void NvCompare_Click(object? sender, RoutedEventArgs e)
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
}
