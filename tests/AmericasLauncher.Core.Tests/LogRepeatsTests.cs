// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;
using Xunit;

namespace AmericasLauncher.Core.Tests;

public class LogRepeatsTests
{
    private static string Mfg(string time, string us) =>
        $"2026-12-14T21:51:{time}Z ERROR larp_gpu::streamline: Streamline: [16-51-08][streamline][error][tid:700][130s:{us}]rsync.cpp:660[setDynamicMFGParams] RSYNC: setDynamicMFGParams failed with status 1";

    [Fact]
    public void A_line_printed_at_every_frame_is_shown_once_and_counted()
    {
        var r = new LogRepeats();
        var shown = new List<string>();
        shown.AddRange(r.Feed(Mfg("08.447910", "583ms:003us")));
        shown.AddRange(r.Feed(Mfg("08.481879", "616ms:967us")));
        shown.AddRange(r.Feed(Mfg("08.514622", "649ms:716us")));
        shown.AddRange(r.Feed("game exited"));

        Assert.Equal(3, shown.Count);
        Assert.Contains("setDynamicMFGParams", shown[0]);
        Assert.Equal("[..] The line above came 2 more time(s).", shown[1]);
        Assert.Equal("game exited", shown[2]);
    }

    [Fact]
    public void Different_lines_pass_through()
    {
        var r = new LogRepeats();
        Assert.Equal(["a"], r.Feed("a"));
        Assert.Equal(["b"], r.Feed("b"));
        Assert.Equal(["a"], r.Feed("a"));
        Assert.Equal([""], r.Feed(""));
        Assert.Equal([""], r.Feed(""));
    }

    [Fact]
    public void A_long_run_is_counted_while_it_goes_on()
    {
        var r = new LogRepeats();
        var shown = Enumerable.Range(0, LogRepeats.ReportEvery + 1).SelectMany(i => r.Feed($"frame {i} failed")).ToList();
        Assert.Equal(2, shown.Count);
        Assert.Equal($"[..] The line above came {LogRepeats.ReportEvery} more time(s).", shown[1]);
    }
}
