// SPDX-License-Identifier: GPL-2.0-only
using System.Globalization;
using System.IO;

namespace AmericasLauncher.Services;

/// <summary>What a session's frame log says: the average frame rate, and the rate the slowest 1 % of it stayed above.</summary>
public sealed record FrameStats(double AverageFps, double Low1Fps, int Samples);

/// <summary>
/// The frame rate of a session, from the log MangoHud writes while the game runs. The launcher asks MangoHud for it
/// (a line every 100 ms into <see cref="Dir"/>) whenever the game starts with MangoHud; the file is written as the
/// game runs, so a game that crashed still leaves what it had. After a run the file is read and deleted.
/// </summary>
public static class FrameLog
{
    public static string Dir => Path.Combine(Paths.Root, "frame-logs");

    /// <summary>A sample every this many milliseconds: an hour of play is about 3 MB.</summary>
    public const int IntervalMs = 100;

    /// <summary>
    /// MANGOHUD_CONFIG for a start that is logged, or null when the folder's path cannot be written into it (a comma
    /// ends an option). "read_cfg" keeps the user's own MangoHud.conf in use; their own MANGOHUD_CONFIG goes first.
    /// </summary>
    public static string? MangoHudConfig(string dir, string? own)
    {
        if (dir.Contains(',') || dir.Contains('\n')) return null;
        var ours = $"output_folder={dir},autostart_log=1,log_interval={IntervalMs.ToString(CultureInfo.InvariantCulture)}";
        return string.IsNullOrWhiteSpace(own) ? "read_cfg," + ours : own.Trim().TrimEnd(',') + "," + ours;
    }

    /// <summary>
    /// Reads MangoHud's log: two lines about the system, a line with the column names (fps, frametime, …), then one
    /// line per sample. Null with fewer than 50 samples (five seconds): too little to say anything.
    /// </summary>
    public static FrameStats? Parse(IEnumerable<string> lines)
    {
        var fpsColumn = -1;
        var fps = new List<double>();
        foreach (var line in lines)
        {
            var cells = line.Split(',');
            if (fpsColumn < 0)
            {
                var at = Array.FindIndex(cells, c => c.Trim() == "fps");
                if (at >= 0 && cells.Any(c => c.Trim() == "frametime")) fpsColumn = at;
                continue;
            }
            if (cells.Length <= fpsColumn) continue;   // the line the game was cut off in
            if (double.TryParse(cells[fpsColumn], NumberStyles.Float, CultureInfo.InvariantCulture, out var value) &&
                value > 0 && value < 100000)
                fps.Add(value);
        }
        if (fps.Count < 50) return null;
        var average = fps.Average();
        fps.Sort();
        // The slowest hundredth of the samples: their average (at least one sample).
        var slowest = Math.Max(1, fps.Count / 100);
        return new FrameStats(average, fps.Take(slowest).Average(), fps.Count);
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
