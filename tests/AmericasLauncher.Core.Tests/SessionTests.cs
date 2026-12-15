using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

public class SessionTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "al-sessions-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_root)) Directory.Delete(_root, recursive: true);
    }

    // ---- MangoHud's log

    private static List<string> Log(IEnumerable<double> fps)
    {
        var lines = new List<string>
        {
            "os,cpu,gpu,ram,kernel,driver,cpuscheduler",
            "Fedora Linux 44,12th Gen Intel Core i7-12700KF,NVIDIA GeForce RTX 3080,65634216,7.3.4,,performance",
            "fps,frametime,cpu_load,cpu_power,gpu_load,cpu_temp,gpu_temp,elapsed",
        };
        lines.AddRange(fps.Select(f => FormattableString.Invariant($"{f},{1000 / f},28.7,0,58,77,0,100916432")));
        return lines;
    }

    [Fact]
    public void The_average_and_the_slowest_hundredth_are_read_from_the_log()
    {
        // 198 samples at 60 and two at 20: the slowest hundredth (two samples) is 20.
        var stats = FrameLog.Parse(Log(Enumerable.Repeat(60.0, 198).Concat([20.0, 20.0])))!;
        Assert.Equal(200, stats.Samples);
        Assert.Equal(59.6, stats.AverageFps, 3);
        Assert.Equal(20, stats.Low1Fps, 3);
    }

    [Fact]
    public void A_line_the_game_was_cut_off_in_is_left_out()
    {
        var lines = Log(Enumerable.Repeat(90.0, 60));
        lines.Add("");
        lines.Add("abc,1");
        lines.Add("9");   // cut off after the frame rate: the frame rate is whole, so it counts
        Assert.Equal(61, FrameLog.Parse(lines)!.Samples);
    }

    [Fact]
    public void Too_few_samples_say_nothing() => Assert.Null(FrameLog.Parse(Log(Enumerable.Repeat(60.0, 49))));

    [Fact]
    public void A_file_that_is_not_a_frame_log_says_nothing() => Assert.Null(FrameLog.Parse(["hello", "1,2,3"]));

    [Fact]
    public void The_log_of_this_run_is_read_and_older_ones_are_not()
    {
        Directory.CreateDirectory(_root);
        var old = Path.Combine(_root, "wine_old.csv");
        File.WriteAllLines(old, Log(Enumerable.Repeat(30.0, 500)));
        File.SetLastWriteTimeUtc(old, DateTime.UtcNow.AddHours(-2));
        File.WriteAllLines(Path.Combine(_root, "wine_new.csv"), Log(Enumerable.Repeat(75.0, 100)));
        File.WriteAllLines(Path.Combine(_root, "wine_new_summary.csv"), Log(Enumerable.Repeat(1.0, 900)));
        Assert.Equal(75, FrameLog.ReadSince(_root, DateTime.UtcNow.AddMinutes(-1))!.AverageFps, 3);
        FrameLog.Clear(_root);
        Assert.Empty(Directory.GetFiles(_root));
    }

    [Fact]
    public void MangoHud_is_asked_for_a_log_beside_the_users_own_settings()
    {
        Assert.Equal("read_cfg,output_folder=/data/frame-logs,autostart_log=1,log_interval=100", FrameLog.MangoHudConfig("/data/frame-logs", null));
        Assert.Equal("fps_limit=60,no_display,output_folder=/d,autostart_log=1,log_interval=100", FrameLog.MangoHudConfig("/d", "fps_limit=60,no_display,"));
        Assert.Null(FrameLog.MangoHudConfig("/home/a,b/x", null));
    }

    // ---- sessions

    private static RunInfo Run(int? code, bool stopped = false, int seconds = 600, string? build = "b1") =>
        new("Darner", "/g/darner.exe", build, code, new DateTime(2026, 12, 4, 10, 0, 0, DateTimeKind.Utc), TimeSpan.FromSeconds(seconds), stopped);

    [Fact]
    public void A_run_that_never_started_is_no_session()
    {
        Assert.Null(SessionStore.From(Run(null), "sha", null, false, null));
        Assert.Null(SessionStore.From(Run(0) with { StillRunning = true }, "sha", null, false, null));
    }

    [Theory]
    [InlineData(0, false, "ok")]
    [InlineData(3, false, "error")]
    [InlineData(null, true, "stopped")]
    [InlineData(137, true, "stopped")]
    public void How_a_session_ended(int? code, bool stopped, string ended) =>
        Assert.Equal(ended, SessionStore.From(Run(code, stopped), "sha", "p", false, null)!.Ended);

    [Fact]
    public void Sessions_are_kept_in_a_file()
    {
        var store = new SessionStore(_root);
        store.Add(SessionStore.From(Run(0), "sha", "Evening", false, new FrameStats(88.4, 61.2, 6000))!);
        var again = new SessionStore(_root).Sessions.Single();
        Assert.Equal(("Darner", "b1", "sha", "Evening", 600, "ok"), (again.Runner, again.Build, again.BuildSha, again.Profile, again.Seconds, again.Ended));
        Assert.Equal(88.4, again.AverageFps);
        Assert.True(again.Measured);
    }

    [Fact]
    public void Builds_are_compared_by_their_measured_sessions_weighed_by_their_length()
    {
        GameSession S(string sha, string name, int seconds, double? fps, string ended = "ok", bool preload = false, int hour = 10) => new()
        {
            Runner = "Darner", Build = name, BuildSha = sha, Seconds = seconds, AverageFps = fps, Low1Fps = fps / 2, Ended = ended, Preload = preload,
            StartedUtc = new DateTime(2026, 12, 4, hour, 0, 0, DateTimeKind.Utc)
        };
        var sessions = new[]
        {
            S("a", "old name", 600, 60), S("a", "src-4", 1800, 100, hour: 11),
            S("a", "src-4", 60, 5),                    // too short to count
            S("a", "src-4", 900, 10, preload: true),   // preloaded first
            S("a", "src-4", 300, null, "error"),       // no MangoHud
            S("b", "src-5", 1200, 90, hour: 12),
            new GameSession { Runner = "XCL", Seconds = 100, StartedUtc = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc) },
        };
        var all = SessionStore.Summarize(sessions, sha => sha == "b" ? "src-5 renamed" : null);
        Assert.Equal(["b", "a", "runner:XCL"], all.Select(s => s.Key));
        var a = all[1];
        Assert.Equal(("src-4", 5, 2, 1), (a.Name, a.Sessions, a.MeasuredSessions, a.Errors));
        Assert.Equal(TimeSpan.FromSeconds(3660), a.Played);
        Assert.Equal(90, a.AverageFps!.Value, 3);   // (600*60 + 1800*100) / 2400
        Assert.Equal(45, a.Low1Fps!.Value, 3);
        Assert.Equal("src-5 renamed", all[0].Name);
        Assert.Equal(("XCL", (double?)null), (all[2].Name, all[2].AverageFps));
    }

    [Theory]
    [InlineData(20, "under a minute")]
    [InlineData(42 * 60, "42 min")]
    [InlineData(3 * 3600 + 12 * 60, "3 h 12 min")]
    public void Played_time_as_text(int seconds, string text) => Assert.Equal(text, SessionStore.PlayedText(TimeSpan.FromSeconds(seconds)));

    [Theory]
    [InlineData(87.4, "87")]
    [InlineData(13.56, "13.6")]
    public void Frame_rate_as_text(double fps, string text) => Assert.Equal(text, SessionStore.FpsText(fps));

    // ---- profiles

    [Fact]
    public void A_profile_is_found_by_its_name_whatever_the_case()
    {
        var profiles = new[] { new PlayProfile { Name = "Evening" }, new PlayProfile { Name = "Bench 1440p" } };
        Assert.Same(profiles[1], PlayProfile.Find(profiles, " bench 1440P "));
        Assert.Null(PlayProfile.Find(profiles, "none"));
        Assert.Null(PlayProfile.Find(profiles, null));
    }

    [Theory]
    [InlineData(new[] { "al", "--profile", "Bench 1440p" }, "Bench 1440p")]
    [InlineData(new[] { "al", "--profile" }, null)]
    [InlineData(new[] { "al", "--profile", "--launch" }, null)]
    [InlineData(new[] { "al", "--launch", "darner" }, null)]
    public void The_profile_named_on_the_command_line(string[] args, string? name) => Assert.Equal(name, PlayProfile.Argument(args));

    [Fact]
    public void A_profiles_tools_as_text()
    {
        Assert.Equal("gamescope -f -r 120, MangoHud, GameMode",
            new PlayProfile { UseGamescope = true, GamescopeArgs = "-f -r 120", UseMangoHud = true, UseGameMode = true }.ToolsText());
        Assert.Equal("", new PlayProfile().ToolsText());
    }

    // ---- preload queue

    [Fact]
    public void Builds_wait_for_their_preload_in_order_each_once()
    {
        var queue = new PreloadQueue();
        Assert.True(queue.Add("a"));
        Assert.True(queue.Add("b"));
        Assert.False(queue.Add("a"));
        Assert.False(queue.Add(""));
        Assert.True(queue.Add("c"));
        Assert.Equal(3, queue.Count);
        Assert.Equal("b", queue.Next(sha => sha != "a"));   // a was preloaded in the meantime: dropped
        Assert.True(queue.Contains("c"));
        Assert.True(queue.Remove("c"));
        Assert.Null(queue.Next(_ => true));
    }
}

public sealed class PlayTimeByRunnerTests
{
    [Fact]
    public void Each_runners_sessions_are_added_up_the_one_played_last_first()
    {
        var t = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);
        var rows = AmericasLauncher.Services.SessionStore.PlayTimeByRunner(new[]
        {
            new AmericasLauncher.Services.GameSession { Runner = "VODKA", StartedUtc = t, Seconds = 600 },
            new AmericasLauncher.Services.GameSession { Runner = "Darner", StartedUtc = t.AddDays(2), Seconds = 60 },
            new AmericasLauncher.Services.GameSession { Runner = "VODKA", StartedUtc = t.AddDays(1), Seconds = 1200 },
            new AmericasLauncher.Services.GameSession { Runner = "", StartedUtc = t.AddDays(3), Seconds = 5 },
        });
        Assert.Equal(new[] { "Darner", "VODKA" }, rows.Select(r => r.Runner).ToArray());
        Assert.Equal(TimeSpan.FromMinutes(30), rows[1].Played);
        Assert.Equal(t.AddDays(1), rows[1].LastUtc);
    }
}
