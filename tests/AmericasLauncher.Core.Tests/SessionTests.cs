using AmericasLauncher.Models;
using AmericasLauncher.Services;
using AmericasLauncher.Platform;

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
        // 198 frames at 60 and two at 20: 200 frames in 3.4 s; the slowest hundredth (two frames) ran at 20.
        var stats = FrameLog.Parse(Log(Enumerable.Repeat(60.0, 198).Concat([20.0, 20.0])))!;
        Assert.Equal(200, stats.Samples);
        Assert.Equal(200 / 3.4, stats.AverageFps, 3);
        Assert.Equal(20, stats.Low1Fps, 3);
        Assert.Equal(20, stats.Low01Fps!.Value, 3);
        // 50 ms is three times the usual 16.7 ms: both are stutters.
        Assert.Equal(2, stats.Stutters);
    }

    [Fact]
    public void A_line_the_game_was_cut_off_in_is_left_out()
    {
        var lines = Log(Enumerable.Repeat(90.0, 60));
        lines.Add("");
        lines.Add("abc,1");
        lines.Add("9");   // cut off after the frame rate: its frame time is missing, so it does not count
        Assert.Equal(60, FrameLog.Parse(lines)!.Samples);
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
        Assert.Equal("read_cfg,output_folder=/data/frame-logs,autostart_log=1,log_interval=0", FrameLog.MangoHudConfig("/data/frame-logs", null));
        Assert.Equal("fps_limit=60,no_display,output_folder=/d,autostart_log=1,log_interval=0", FrameLog.MangoHudConfig("/d", "fps_limit=60,no_display,"));
        // Every run is logged; the overlay is shown only when MangoHud is turned on.
        Assert.Equal("read_cfg,output_folder=/d,autostart_log=1,log_interval=0,no_display", FrameLog.MangoHudConfig("/d", null, overlay: false));
        Assert.Null(FrameLog.MangoHudConfig("/home/a,b/x", null));
    }

    [Fact]
    public void Steady_frames_have_no_stutters_and_one_slow_frame_is_one()
    {
        Assert.Equal(0, FrameLog.Parse(Log(Enumerable.Repeat(60.0, 600)))!.Stutters);
        // At 144 fps a 20 ms frame is three times the usual, but under 25 ms it is not felt as a stutter; 40 ms is.
        Assert.Equal(1, FrameLog.Parse(Log(Enumerable.Repeat(144.0, 600).Concat([50.0, 25.0])))!.Stutters);
    }

    [Fact]
    public void MangoHud_is_never_loaded_into_a_Proton_start()
    {
        // MangoHud 0.8.2 crashes Proton's Python start script as it is unloaded there, so no game started.
        string? Found(string tool) => "/usr/bin/" + tool;
        Assert.Empty(LinuxPlatform.MangoHudEnvironment(new AppConfig(), Found, "/d", null));
        Assert.Empty(LinuxPlatform.MangoHudEnvironment(new AppConfig { UseMangoHud = true }, Found, "/d", null));
        Assert.Empty(LinuxPlatform.MangoHudEnvironment(new AppConfig { RecordFrames = false }, Found, "/d", null));
        Assert.Empty(LinuxPlatform.MangoHudEnvironment(new AppConfig(), _ => null, "/d", null));   // not installed
        Assert.Empty(LinuxPlatform.MangoHudEnvironment(new AppConfig(), Found, "/a,b", null));     // a path MangoHud cannot take
    }

    [Fact]
    public void A_session_keeps_its_lows_and_stutters()
    {
        var run = new RunInfo("VODKA Linux", "/g/vodka.exe", null, 0, DateTime.UtcNow, TimeSpan.FromMinutes(10), false);
        var session = SessionStore.From(run, null, null, false, new FrameStats(58.4, 41.2, 36000, 30.1, 3))!;
        Assert.Equal("58 fps average · 1% low 41 · 0.1% low 30 · 3 stutters", session.FramesText());
        Assert.Null(SessionStore.From(run, null, null, false, null)!.FramesText());
    }

    [Fact]
    public void VODKA_Linux_frame_log_is_read_like_MangoHuds()
    {
        // overlay/framelog.rs: two system lines, "fps,frametime", then a frame per line.
        var lines = new List<string> { "os,cpu,gpu", "VODKA 0.9.0-rc.4,,", "fps,frametime" };
        lines.AddRange(Enumerable.Repeat("62.5,16.000", 99).Append("20.0,50.000"));
        var stats = FrameLog.Parse(lines)!;
        Assert.Equal(100, stats.Samples);
        Assert.Equal(20, stats.Low1Fps, 3);
        Assert.Equal(1, stats.Stutters);
    }

    [Fact]
    public void A_runner_that_names_LARP_FRAME_LOG_writes_frames_and_one_that_does_not_is_left_alone()
    {
        Directory.CreateDirectory(_root);
        var fork = Path.Combine(_root, "fork.exe");
        // The name straddles the 1 MiB blocks the file is read in.
        var bytes = new byte[(1 << 20) + 64];
        var name = System.Text.Encoding.ASCII.GetBytes(FrameLog.Variable);
        name.CopyTo(bytes, (1 << 20) - 5);
        File.WriteAllBytes(fork, bytes);
        var upstream = Path.Combine(_root, "vodka.exe");
        File.WriteAllBytes(upstream, new byte[3 << 20]);
        Assert.True(FrameLog.RunnerWrites(fork));
        Assert.False(FrameLog.RunnerWrites(upstream));
        Assert.False(FrameLog.RunnerWrites(Path.Combine(_root, "missing.exe")));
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
