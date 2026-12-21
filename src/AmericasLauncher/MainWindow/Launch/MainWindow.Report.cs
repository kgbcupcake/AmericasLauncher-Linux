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

    /// <summary>
    /// "Save report" on the CNF page (Original CNF, Larpcity, VODKA, MiniXS): the system with its graphics card and driver,
    /// the runner and its version, the settings that are not at their default, which runtime files are there, the last run
    /// and the end of the runner's own play.log. The home folder's name is left out, so the file can be passed on.
    /// </summary>
    internal async void CnfReport_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is not Avalonia.Controls.Button button) return;
        button.IsEnabled = false;
        try
        {
            var folder = CnfFolderPath;
            var runner = new List<string>
            {
                $"Runner:   {CnfRunnerName}",
                $"Version:  {(string.IsNullOrEmpty(CnfActiveTag) ? "not noted" : CnfActiveTag)}",
                $"Folder:   {folder}",
                $"Exe:      {(File.Exists(CnfExePath) ? "there" : "MISSING")} ({Path.GetFileName(CnfExePath)})",
                $"Game:     {(string.IsNullOrWhiteSpace(_config.GameFolder) ? "not set" : _config.GameFolder)}",
            };
            if (CnfIsVodka || CnfIsMiniXs || CnfIsGimzzy) runner.Add($"Picture size: {CnfResolution}");
            if (CnfIsVodka && CnfVodkaChoices is { Count: > 0 } chosen)
                runner.Add("VODKA options: " + string.Join(", ", chosen.Select(c => $"{c.Key}={(c.Value ? "on" : "off")}")));
            else if (!CnfIsVodka && CnfPerformance != null && _config.VodkaOptions.GetValueOrDefault(CnfOptionsKey) is { Count: > 0 } tuned)
                runner.Add("Performance: " + string.Join(", ", tuned.Select(c => $"{c.Key}={(c.Value ? "on" : "off")}")));
            runner.Add($"Watchdog: {(CnfWatchdogOff ? "off (LARP_TITLE_WATCHDOG=0)" : "on (the runner's default)")}");
            var sections = new List<(string, IReadOnlyList<string>)> { ("Runner", runner) };

            var settings = await Task.Run(() =>
            {
                var data = Path.Combine(folder, "data");
                var ini = Directory.Exists(data) ? Directory.EnumerateFiles(data, "settings.ini", SearchOption.AllDirectories).FirstOrDefault() : null;
                return ini == null ? null : File.ReadAllText(ini);
            });
            var lines = new List<string>();
            if (settings == null) lines.Add("settings.ini does not exist yet: the game has not run.");
            else
            {
                var values = CnfService.ParseIniValues(settings);
                var set = values.Where(v => !string.Equals(v.Value, "default", StringComparison.OrdinalIgnoreCase)).Select(v => $"{v.Key} = {v.Value}").ToList();
                lines.Add(set.Count == 0 ? "Every option is at its default." : string.Join(", ", set));
                if (CnfIsVodka && CnfService.UpscalerProblem(values, rel => File.Exists(Path.Combine(folder, rel.Replace('\\', Path.DirectorySeparatorChar)))) is { } problem)
                    lines.Add("PROBLEM: " + problem);
            }
            sections.Add(("Game settings", lines));

            if (CnfIsVodka)
                sections.Add(("Runtime files", new[] { (@"D3D12\D3D12Core.dll"), @"dlss\nvngx_dlss.dll", @"streamline\sl.interposer.dll", @"mfg\MFGUnlocker.dll",
                    @"fsr\amd_fidelityfx_loader_dx12.dll", @"xess\libxess.dll", "SDL3.dll" }
                    .Select(f => $"{(File.Exists(Path.Combine(folder, f.Replace('\\', Path.DirectorySeparatorChar))) ? "there  " : "missing")}  {f}").ToList()));

            var mods = Path.Combine(folder, "mods");
            if (Directory.Exists(mods))
                sections.Add(("Mods", Directory.EnumerateFileSystemEntries(mods).Select(Path.GetFileName).OfType<string>().Order().ToList()));

            var play = Path.Combine(folder, "logs", "play.log");
            var log = File.Exists(play) ? await Task.Run(() => File.ReadLines(play).TakeLast(ProblemReport.LogLines).ToList()) : new List<string>();
            var now = DateTime.Now;
            var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            var run = _lastRun is { } last && last.Runner == CnfRunnerName ? last : null;
            var text = ProblemReport.Compose(now, run, ProblemReport.SystemFacts(Linux), [], log, home, sections);
            var file = await Task.Run(() => ProblemReport.Save(ReportsDir, text, now));
            CnfLog("Report saved: " + file);
            OpenFolder(ReportsDir);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            CnfLog("The report could not be saved: " + ex.Message);
        }
        finally
        {
            button.IsEnabled = true;
        }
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
