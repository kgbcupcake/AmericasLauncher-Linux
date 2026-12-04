// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

public sealed class ProblemReportTests
{
    private static readonly DateTime Now = new(2026, 12, 4, 16, 30, 5);

    private static string Report(RunInfo? run, params string[] log) => ProblemReport.Compose(Now, run,
        [("OS", "Fedora Linux 44"), ("Prefix", "/home/someone/.local/share/AmericasLauncher/prefix")],
        [new PreflightCheck("dxc", "DXC shader compiler", CheckState.Problem, "Not installed.")],
        log, "/home/someone");

    [Fact]
    public void It_says_how_the_run_ended_and_which_build_it_was()
    {
        var run = new RunInfo("Darner", "/home/someone/Games/game/darner.exe", "marie-src-5", 3, Now.ToUniversalTime().AddMinutes(-12), new TimeSpan(0, 11, 48), false);
        var text = Report(run, "line one");
        Assert.Contains("Runner:   Darner\n", text);
        Assert.Contains("Exe:      ~/Games/game/darner.exe\n", text);
        Assert.Contains("Build:    marie-src-5\n", text);
        Assert.Contains("Ran for:  11 min 48 s\n", text);
        Assert.Contains("Ended:    by itself, with error code 3\n", text);
        Assert.Contains("[PROBLEM] DXC shader compiler: Not installed.\n", text);
        Assert.True(run.EndedBadly);
    }

    [Fact]
    public void A_stopped_or_running_game_did_not_end_badly()
    {
        var stopped = new RunInfo("XCL", "x.exe", null, null, Now, TimeSpan.FromSeconds(40), StoppedByUser: true);
        Assert.False(stopped.EndedBadly);
        Assert.Contains("Ended:    stopped from the launcher\n", Report(stopped));
        Assert.Contains("Ran for:  40 s\n", Report(stopped));
        var running = stopped with { StoppedByUser = false, StillRunning = true };
        Assert.Contains("still running when this was written", Report(running));
        Assert.Contains("No runner was started", Report(null));
    }

    [Fact]
    public void The_home_folder_and_terminal_colours_are_not_in_it()
    {
        var text = Report(null, "\u001b[31merror\u001b[0m in /home/someone/x", @"Z:\home\someone\Games\a.exe");
        Assert.DoesNotContain("someone", text);
        Assert.DoesNotContain('\u001b', text);
        Assert.Contains("error in ~/x\n", text);
        Assert.Contains(@"Z:~\Games\a.exe", text);
        Assert.Contains("== Log (last 2 lines) ==", text);
    }

    [Fact]
    public void Two_reports_in_the_same_second_are_two_files()
    {
        var dir = Path.Combine(Path.GetTempPath(), "al-reports-" + Guid.NewGuid().ToString("N"));
        try
        {
            var one = ProblemReport.Save(dir, "a\nb", Now);
            var two = ProblemReport.Save(dir, "c", Now);
            Assert.Equal("report-2026-12-04-163005.txt", Path.GetFileName(one));
            Assert.Equal("report-2026-12-04-163005-2.txt", Path.GetFileName(two));
            Assert.Equal("a" + Environment.NewLine + "b", File.ReadAllText(one));
        }
        finally { Directory.Delete(dir, true); }
    }
}
