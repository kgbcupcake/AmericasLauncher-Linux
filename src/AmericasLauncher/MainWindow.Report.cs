// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Interactivity;
using AmericasLauncher.Controls;
using AmericasLauncher.Platform;
using AmericasLauncher.Services;
using System.IO;

namespace AmericasLauncher;

/// <summary>
/// "Save report" on the Launch and Darner pages: a text file with the last run, the system, the checks and the end
/// of the page's log, for finding out (or asking someone) why a start went wrong.
/// </summary>
public partial class MainWindow
{
    private RunInfo? _lastRun;

    private static string ReportsDir => Path.Combine(Paths.Root, "reports");

    /// <summary>Remembers how a run ended; one that ended with an error says in its log where the report is.</summary>
    private void NoteRun(RunInfo run, Action<string> log, string? buildSha = null, bool preload = false, string? profile = null)
    {
        _lastRun = run;
        RecordSession(run, log, buildSha, preload, profile);
        if (run.EndedBadly)
            log($"{run.Runner} ended with error code {run.ExitCode}. \"Save report\" below writes what happened into a file.");
    }

    internal async void Report_Click(object? sender, RoutedEventArgs e)
    {
        var darner = ReferenceEquals(sender, NvReportButton);
        Action<string> log = darner ? NvidiaLog : Log;
        var box = darner ? NvidiaLogBox : LogBox;
        if (sender is not Avalonia.Controls.Button button) return;
        button.IsEnabled = false;
        try
        {
            // What is still waiting to be shown belongs in the report too.
            FlushLog(darner ? _nvidiaLogQueue : _logQueue, box);
            var lines = box.LastLines(ProblemReport.LogLines);
            var checks = await RefreshChecksAsync();
            var run = _lastRun;
            if (_nvidiaRunning || _launchCts != null)
                run = new RunInfo(_nvidiaRunning ? "Darner" : _launchProfile?.Name ?? "", _nvidiaRunning ? NvidiaExe : _config.GameExe,
                    _nvidiaRunning ? NvActiveBuild()?.Name : null, null, DateTime.UtcNow, TimeSpan.Zero, StoppedByUser: false, StillRunning: true);
            var now = DateTime.Now;
            var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            var text = ProblemReport.Compose(now, run, ProblemReport.SystemFacts(Linux), checks, lines, home);
            var file = await Task.Run(() => ProblemReport.Save(ReportsDir, text, now));
            log("Report saved: " + file);
            OpenFolder(ReportsDir);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            log("The report could not be saved: " + ex.Message);
        }
        finally
        {
            button.IsEnabled = true;
        }
    }
}
