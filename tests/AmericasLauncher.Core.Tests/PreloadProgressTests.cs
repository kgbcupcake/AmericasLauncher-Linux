// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>The lines are the ones darner.exe prints during a preload (and that its own preload window reads).</summary>
public sealed class PreloadProgressTests
{
    private static readonly DateTime T0 = new(2026, 12, 4, 12, 0, 0, DateTimeKind.Utc);

    private const string Known =
        "83559 pipelines known, 83559 to warm, named in 2.1 s (12 have no host pipeline here); 21000 made before by what is in them (marks, on RTX), 40 the same as another, 3 bad; 62500 to make, 10 processes";

    private static PreloadProgress After(params string[] lines)
    {
        var p = new PreloadProgress();
        foreach (var line in lines) p.Note(line, T0);
        return p;
    }

    [Fact]
    public void The_preloads_lines_are_read_as_steps_and_counts()
    {
        var p = After("25000 shaders in the cache, file 812 of 2410 (33 %, 41 % of bytes), 173 s");
        Assert.Equal((1, 812L, 2410L), (p.Step, p.Done, p.Total));
        p = After(Known);
        Assert.Equal((2, 0L, 62500L), (p.Step, p.Done, p.Total));
        p = After(Known, "3000 of 62500, 95 s");
        Assert.Equal((2, 3000L, 62500L), (p.Step, p.Done, p.Total));
        p = After(Known, "3000 of 62500, 95 s", "into the pipeline library: 5595 pipelines (loading and slow ones), 8 threads", "1000 of 5595 in the library, 12 s");
        Assert.Equal((3, 1000L, 5595L), (p.Step, p.Done, p.Total));
        Assert.False(p.Finished);
    }

    [Fact]
    public void Other_lines_change_nothing()
    {
        var p = After(Known, "pipeline 12 abc: the driver refused it", "every pipeline to make answered after 1 rounds",
            "Preloading shaders: every shader of the title is translated, then the pipelines the game",
            "INFO: Running 'GE-Proton11-16-x86_64' using runtime 'steamrt4'", "");
        Assert.Equal((2, 0L, 62500L), (p.Step, p.Done, p.Total));
    }

    [Fact]
    public void The_closing_line_ends_the_preload()
    {
        var p = After("500 of 3254 in the library, 46 s", "3253 of 3254 in the pipeline library in 232 s");
        Assert.True(p.Finished);
        Assert.Equal(100, p.Percent);
    }

    [Fact]
    public void Coloured_log_lines_are_read_without_their_colours()
    {
        var p = After("\u001b[2m2026-12-03T21:39:14Z\u001b[0m \u001b[32m INFO\u001b[0m shader translated stage=\"pixel\"", "\u001b[1m200 of 2758, 54 s\u001b[0m");
        Assert.Equal((2, 200L, 2758L), (p.Step, p.Done, p.Total));
    }

    [Fact]
    public void Each_step_is_a_third_of_the_bar()
    {
        Assert.Equal(0, After().Percent);
        Assert.Equal(50.0 / 3, After("1000 shaders in the cache, file 27 of 54 (50 %, 50 % of bytes), 6 s").Percent, 3);
        Assert.Equal(100.0 / 3 + 50.0 / 3, After("1379 of 2758, 170 s").Percent, 3);
        Assert.Equal(200.0 / 3, After("into the pipeline library: 5595 pipelines (loading and slow ones), 8 threads").Percent, 3);
    }

    [Fact]
    public void The_time_left_comes_from_the_steps_own_pace()
    {
        var p = new PreloadProgress();
        p.Note("200 of 2800, 54 s", T0);
        Assert.Null(p.SecondsLeft(T0.AddSeconds(5)));               // too early to say
        p.Note("700 of 2800, 104 s", T0.AddSeconds(50));
        Assert.Equal(150, p.SecondsLeft(T0.AddSeconds(50))!.Value, 3);   // 50 s for 700 so far: 2100 more
        Assert.Equal("700 of 2,800 pipelines · about 2 min left for this step", p.CountText(T0.AddSeconds(50)));
        // a new step starts its own clock
        p.Note("500 of 3254 in the library, 46 s", T0.AddSeconds(400));
        Assert.Null(p.SecondsLeft(T0.AddSeconds(401)));
        Assert.Equal("500 of 3,254 pipelines", p.CountText(T0.AddSeconds(401)));
    }
}
