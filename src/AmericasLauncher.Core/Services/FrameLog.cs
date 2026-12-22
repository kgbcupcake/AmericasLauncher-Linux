// SPDX-License-Identifier: GPL-2.0-only
using System.Globalization;
using System.IO;

namespace AmericasLauncher.Services;

/// <summary>
/// What a session's frame log says: the average frame rate, the rate the slowest 1 % and 0.1 % of frames ran at, and
/// the stutters (single frames that took at least twice the usual time and 25 ms or more). <paramref name="Samples"/>:
/// the frames counted.
/// </summary>
public sealed record FrameStats(double AverageFps, double Low1Fps, int Samples, double? Low01Fps = null, int? Stutters = null)
{
    /// <summary>"58 fps average · 1% low 41 · 0.1% low 30 · 3 stutters".</summary>
    public string Text()
    {
        var parts = new List<string> { $"{SessionStore.FpsText(AverageFps)} fps average", $"1% low {SessionStore.FpsText(Low1Fps)}" };
        if (Low01Fps is { } low01) parts.Add($"0.1% low {SessionStore.FpsText(low01)}");
        if (Stutters is { } stutters) parts.Add(stutters == 1 ? "1 stutter" : $"{stutters.ToString(CultureInfo.InvariantCulture)} stutters");
        return string.Join(" · ", parts);
    }
}

/// <summary>
/// The frame rate of a session, from a log of every frame in MangoHud's CSV format. VODKA Linux writes it itself when
/// <see cref="Variable"/> names a file (loading MangoHud into a Proton start crashed Proton's start script). It is kept
/// in <see cref="Dir"/>; the file is written as the game runs, so a game that crashed still leaves what it had. After a
/// run the file is read and deleted.
/// </summary>
public static class FrameLog
{
    public static string Dir => Path.Combine(Paths.Root, "frame-logs");

    /// <summary>MangoHud's log interval: 0 is a line for every frame, so a single slow frame (a stutter) is seen. An
    /// hour at 60 fps is about 20 MB, deleted once read.</summary>
    public const int IntervalMs = 0;

    /// <summary>A frame that takes this many times the usual (median) frame time, and at least <see cref="StutterMinMs"/>, is a stutter.</summary>
    public const double StutterFactor = 2.0;
    public const double StutterMinMs = 25.0;

    /// <summary>
    /// MANGOHUD_CONFIG for a start that is logged, or null when the folder's path cannot be written into it (a comma
    /// ends an option). "read_cfg" keeps the user's own MangoHud.conf in use; their own MANGOHUD_CONFIG goes first.
    /// <paramref name="overlay"/> false: MangoHud only logs, and shows nothing over the game.
    /// </summary>
    public static string? MangoHudConfig(string dir, string? own, bool overlay = true)
    {
        if (dir.Contains(',') || dir.Contains('\n')) return null;
        var ours = $"output_folder={dir},autostart_log=1,log_interval={IntervalMs.ToString(CultureInfo.InvariantCulture)}";
        if (!overlay) ours += ",no_display";
        return string.IsNullOrWhiteSpace(own) ? "read_cfg," + ours : own.Trim().TrimEnd(',') + "," + ours;
    }

    /// <summary>
    /// Reads MangoHud's log: two lines about the system, a line with the column names (fps, frametime, …), then one
    /// line per frame. Frame times are in milliseconds. Null with fewer than 50 frames: too little to say anything.
    /// </summary>
    public static FrameStats? Parse(IEnumerable<string> lines)
    {
        var column = -1;
        var fpsColumn = -1;
        var times = new List<double>();
        foreach (var line in lines)
        {
            var cells = line.Split(',');
            if (column < 0)
            {
                fpsColumn = Array.FindIndex(cells, c => c.Trim() == "fps");
                if (fpsColumn >= 0) column = Array.FindIndex(cells, c => c.Trim() == "frametime");
                continue;
            }
            if (cells.Length <= Math.Max(column, fpsColumn)) continue;   // the line the game was cut off in
            // A frame's line has a number for its rate too: anything else in the file is not a frame.
            if (double.TryParse(cells[fpsColumn], NumberStyles.Float, CultureInfo.InvariantCulture, out _) &&
                double.TryParse(cells[column], NumberStyles.Float, CultureInfo.InvariantCulture, out var ms) && ms > 0 && ms < 60000)
                times.Add(ms);
        }
        if (times.Count < 50) return null;
        // The average is frames over time, so a slow frame weighs as long as it lasted.
        var average = times.Count * 1000 / times.Sum();
        var sorted = times.OrderByDescending(t => t).ToList();
        double Low(int share) => 1000 / sorted.Take(Math.Max(1, sorted.Count / share)).Average();
        var median = sorted[sorted.Count / 2];
        var stutter = Math.Max(median * StutterFactor, StutterMinMs);
        return new FrameStats(average, Low(100), times.Count, Low(1000), times.Count(t => t >= stutter));
    }

    /// <summary>The stats of the log written since <paramref name="sinceUtc"/> (the longest one, if there are several), or null.</summary>
    public static FrameStats? ReadSince(string dir, DateTime sinceUtc)
    {
        try
        {
            if (!Directory.Exists(dir)) return null;
            var file = new DirectoryInfo(dir).EnumerateFiles("*.csv")
                .Where(f => !f.Name.EndsWith("_summary.csv", StringComparison.OrdinalIgnoreCase) && f.LastWriteTimeUtc >= sinceUtc)
                .OrderByDescending(f => f.Length).FirstOrDefault();
            return file == null ? null : Parse(File.ReadLines(file.FullName));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }
    }

    /// <summary>The runner's own frame log (VODKA Linux): the file it writes every frame's time to, in MangoHud's format.</summary>
    public const string Variable = "LARP_FRAME_LOG";

    private static readonly System.Collections.Concurrent.ConcurrentDictionary<(string, long, DateTime), bool> Writers = new();

    /// <summary>
    /// Whether <paramref name="exe"/> writes a frame log when <see cref="Variable"/> is set: its file names the variable.
    /// Checked once per build of the exe (its size and time).
    /// </summary>
    public static bool RunnerWrites(string exe)
    {
        try
        {
            var info = new FileInfo(exe);
            if (!info.Exists) return false;
            return Writers.GetOrAdd((info.FullName, info.Length, info.LastWriteTimeUtc), _ => FileNames(info.FullName, Variable));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return false; }
    }

    /// <summary>Whether the file holds <paramref name="text"/> (ASCII), read in blocks.</summary>
    internal static bool FileNames(string path, string text)
    {
        var needle = System.Text.Encoding.ASCII.GetBytes(text);
        using var stream = File.OpenRead(path);
        var buffer = new byte[1 << 20];
        var kept = 0;   // the end of the last block, so a name across two blocks is found
        int read;
        while ((read = stream.Read(buffer, kept, buffer.Length - kept)) > 0)
        {
            var span = buffer.AsSpan(0, kept + read);
            if (span.IndexOf(needle) >= 0) return true;
            kept = Math.Min(needle.Length - 1, span.Length);
            span[^kept..].CopyTo(buffer);
        }
        return false;
    }

    /// <summary>A new frame log file in <see cref="Dir"/> for a run, or null when the folder cannot be made.</summary>
    public static string? NewFile()
    {
        try
        {
            Directory.CreateDirectory(Dir);
            return Path.Combine(Dir, $"vodka_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.csv");
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }
    }

    /// <summary>Deletes the logs: each run starts with an empty folder.</summary>
    public static void Clear(string dir)
    {
        try
        {
            if (!Directory.Exists(dir)) return;
            foreach (var file in Directory.EnumerateFiles(dir, "*.csv")) File.Delete(file);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* read again next time, by its time */ }
    }
}
