// SPDX-License-Identifier: GPL-2.0-only
using System.Globalization;
using System.IO;
using System.Text.Json;

namespace AmericasLauncher.Services;

/// <summary>One run of a runner from this launcher: how long, how it ended and, with MangoHud, how fast.</summary>
public sealed class GameSession
{
    public string Runner { get; set; } = "";
    /// <summary>Darner: the build's name when it ran, and its SHA-256 (what the build is known by after a rename).</summary>
    public string Build { get; set; } = "";
    public string BuildSha { get; set; } = "";
    /// <summary>The profile it was started from ("" when started from a page).</summary>
    public string Profile { get; set; } = "";
    public DateTime StartedUtc { get; set; }
    public int Seconds { get; set; }
    /// <summary>"ok" (ended by itself, code 0), "error" (by itself, another code) or "stopped" (from the launcher).</summary>
    public string Ended { get; set; } = "ok";
    public int? ExitCode { get; set; }
    /// <summary>The run began with a shader preload: its frame rate says nothing about the build.</summary>
    public bool Preload { get; set; }
    public double? AverageFps { get; set; }
    public double? Low1Fps { get; set; }
    /// <summary>The rate the slowest 0.1 % of frames ran at, and the single slow frames (FrameStats); null for older sessions.</summary>
    public double? Low01Fps { get; set; }
    public int? Stutters { get; set; }

    /// <summary>Its frame stats as one line, or null when it was not measured.</summary>
    public string? FramesText() => AverageFps is { } average && Low1Fps is { } low
        ? new FrameStats(average, low, 0, Low01Fps, Stutters).Text() : null;

    /// <summary>Its frame rate counts when two builds are compared: measured, no preload, at least two minutes long.</summary>
    public bool Measured => AverageFps != null && !Preload && Seconds >= SessionStore.MeasuredSeconds;
}

/// <summary>The sessions of one build (or of one runner that has no builds), added up.</summary>
public sealed record SessionSummary(string Key, string Name, int Sessions, TimeSpan Played, int MeasuredSessions,
    double? AverageFps, double? Low1Fps, int Errors, DateTime LastUtc);

/// <summary>A build that runs slower than the one measured before it: both builds' frame rates and the share each dropped by.</summary>
public sealed record BuildRegression(string Sha, string Name, string PreviousSha, string PreviousName,
    double? AverageBefore, double? AverageNow, double? LowBefore, double? LowNow, double AverageDrop, double LowDrop)
{
    /// <summary>"marie-src-5 runs slower than marie-src-4: average 52 fps, was 61 (-15%); 1% low 31 fps, was 40 (-23%)."</summary>
    public string Text()
    {
        var parts = new List<string>();
        if (AverageDrop >= SessionStore.RegressionShare && AverageBefore is { } a0 && AverageNow is { } a1)
            parts.Add($"average {SessionStore.FpsText(a1)} fps, was {SessionStore.FpsText(a0)} (-{Math.Round(AverageDrop * 100):0}%)");
        if (LowDrop >= SessionStore.RegressionShare && LowBefore is { } l0 && LowNow is { } l1)
            parts.Add($"1% low {SessionStore.FpsText(l1)} fps, was {SessionStore.FpsText(l0)} (-{Math.Round(LowDrop * 100):0}%)");
        return $"{Name} runs slower than {PreviousName}: {string.Join("; ", parts)}.";
    }
}

/// <summary>The sessions, newest last, in sessions.json in the launcher's data folder (the newest 2000 are kept).</summary>
public sealed class SessionStore
{
    public const int MeasuredSeconds = 120;
    private const int Kept = 2000;
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    private readonly string _file;
    private List<GameSession> _sessions;

    public SessionStore(string dir)
    {
        _file = Path.Combine(dir, "sessions.json");
        _sessions = Load();
    }

    public IReadOnlyList<GameSession> Sessions => _sessions;

    private List<GameSession> Load()
    {
        try
        {
            if (File.Exists(_file)) return JsonSerializer.Deserialize<List<GameSession>>(File.ReadAllText(_file)) ?? new();
        }
        catch (Exception e) when (e is JsonException or IOException or UnauthorizedAccessException) { /* start with none */ }
        return new();
    }

    public void Add(GameSession session)
    {
        _sessions.Add(session);
        if (_sessions.Count > Kept) _sessions.RemoveRange(0, _sessions.Count - Kept);
        Directory.CreateDirectory(Path.GetDirectoryName(_file)!);
        var part = _file + ".part";
        File.WriteAllText(part, JsonSerializer.Serialize(_sessions, Options));
        File.Move(part, _file, overwrite: true);
    }

    /// <summary>
    /// From how a run ended, or null for one that never started. <paramref name="frames"/> is left out of a run
    /// that preloaded.
    /// </summary>
    public static GameSession? From(RunInfo run, string? buildSha, string? profile, bool preload, FrameStats? frames)
    {
        if (run.StillRunning || (run.ExitCode == null && !run.StoppedByUser)) return null;
        return new GameSession
        {
            Runner = run.Runner, Build = run.Build ?? "", BuildSha = buildSha ?? "", Profile = profile ?? "",
            StartedUtc = run.StartedUtc, Seconds = Math.Max(0, (int)Math.Round(run.Length.TotalSeconds)),
            Ended = run.StoppedByUser ? "stopped" : run.ExitCode == 0 ? "ok" : "error",
            ExitCode = run.StoppedByUser ? null : run.ExitCode, Preload = preload,
            AverageFps = frames?.AverageFps, Low1Fps = frames?.Low1Fps, Low01Fps = frames?.Low01Fps, Stutters = frames?.Stutters,
        };
    }

    /// <summary>
    /// The sessions per build (per runner where there is no build), the one played last first. The frame rates are
    /// those of the measured sessions, each weighing as long as it ran. <paramref name="nameOf"/> gives a build's
    /// name of today (null: the name it had at its last session).
    /// </summary>
    public static List<SessionSummary> Summarize(IEnumerable<GameSession> sessions, Func<string, string?>? nameOf = null)
    {
        return sessions
            .GroupBy(s => s.BuildSha.Length > 0 ? s.BuildSha : "runner:" + s.Runner)
            .Select(g =>
            {
                var last = g.OrderBy(s => s.StartedUtc).Last();
                var measured = g.Where(s => s.Measured).ToList();
                double weight = measured.Sum(s => (double)s.Seconds);
                double? Weighted(Func<GameSession, double?> value) =>
                    weight > 0 ? measured.Sum(s => (value(s) ?? 0) * s.Seconds) / weight : null;
                var name = last.BuildSha.Length > 0 ? nameOf?.Invoke(last.BuildSha) ?? last.Build : last.Runner;
                return new SessionSummary(g.Key, name, g.Count(), TimeSpan.FromSeconds(g.Sum(s => (long)s.Seconds)), measured.Count,
                    Weighted(s => s.AverageFps), Weighted(s => s.Low1Fps), g.Count(s => s.Ended == "error"), last.StartedUtc);
            })
            .OrderByDescending(s => s.LastUtc)
            .ToList();
    }

    /// <summary>A drop of this share of the frame rate (10%) against the build before is said.</summary>
    public const double RegressionShare = 0.10;

    /// <summary>
    /// Whether the build <paramref name="buildSha"/> runs noticeably slower than the build measured before it:
    /// its average or its 1% low (of its measured sessions, see <see cref="GameSession.Measured"/>) is at least
    /// <see cref="RegressionShare"/> under that build's. The build before is the other build with the newest
    /// measured session that started before this build's newest one. Null when there is nothing to say.
    /// </summary>
    public static BuildRegression? FindRegression(IEnumerable<GameSession> sessions, string buildSha, Func<string, string?>? nameOf = null)
    {
        if (string.IsNullOrEmpty(buildSha)) return null;
        var measured = sessions.Where(s => s.Measured && s.BuildSha.Length > 0).ToList();
        var mine = measured.Where(s => s.BuildSha == buildSha).ToList();
        if (mine.Count == 0) return null;
        var newest = mine.Max(s => s.StartedUtc);
        var before = measured.Where(s => s.BuildSha != buildSha && s.StartedUtc < newest)
            .OrderByDescending(s => s.StartedUtc).FirstOrDefault();
        if (before == null) return null;
        var summaries = Summarize(measured, nameOf);
        var now = summaries.First(s => s.Key == buildSha);
        var then = summaries.First(s => s.Key == before.BuildSha);
        static double Drop(double? was, double? isNow) => was is > 0 && isNow != null ? (was.Value - isNow.Value) / was.Value : 0;
        var average = Drop(then.AverageFps, now.AverageFps);
        var low = Drop(then.Low1Fps, now.Low1Fps);
        return average >= RegressionShare || low >= RegressionShare
            ? new BuildRegression(buildSha, now.Name, then.Key, then.Name, then.AverageFps, now.AverageFps, then.Low1Fps, now.Low1Fps, average, low)
            : null;
    }

    /// <summary>"3 h 12 min", "42 min", "under a minute".</summary>
    /// <summary>Play time per runner for Home: each runner's sessions added up, the one played last first.</summary>
    public static List<(string Runner, TimeSpan Played, DateTime LastUtc)> PlayTimeByRunner(IEnumerable<GameSession> sessions) =>
        sessions.Where(s => s.Runner.Length > 0)
            .GroupBy(s => s.Runner)
            .Select(g => (g.Key, TimeSpan.FromSeconds(g.Sum(s => (long)s.Seconds)), g.Max(s => s.StartedUtc)))
            .OrderByDescending(r => r.Item3)
            .ToList();

    public static string PlayedText(TimeSpan played)
    {
        var minutes = (int)Math.Round(played.TotalMinutes);
        if (minutes < 1) return "under a minute";
        return minutes < 60
            ? $"{minutes.ToString(CultureInfo.InvariantCulture)} min"
            : $"{(minutes / 60).ToString(CultureInfo.InvariantCulture)} h {(minutes % 60).ToString(CultureInfo.InvariantCulture)} min";
    }

    /// <summary>"87" or "9.4": one decimal under 20 frames a second, where it matters.</summary>
    public static string FpsText(double fps) =>
        fps < 20 ? fps.ToString("0.0", CultureInfo.InvariantCulture) : Math.Round(fps).ToString(CultureInfo.InvariantCulture);
}
