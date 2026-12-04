// SPDX-License-Identifier: GPL-2.0-only
using System.Globalization;

namespace AmericasLauncher.Services;

/// <summary>
/// How far Darner's shader preload is, read from the lines it prints (the same lines its own preload window reads):
/// step 1 translates the shaders ("… shaders in the cache, file 45 of 54 …"), step 2 builds the pipelines of earlier
/// runs ("… pipelines known, … 2758 to make", then "200 of 2758, 54 s"), step 3 stores the ones the game loads at its
/// start ("500 of 3254 in the library, 46 s"). The last line is "3253 of 3254 in the pipeline library in 232 s".
/// </summary>
public sealed class PreloadProgress
{
    public const int Steps = 3;

    /// <summary>0 before the first line, then 1 to 3.</summary>
    public int Step { get; private set; }
    public long Done { get; private set; }
    public long Total { get; private set; }
    public bool Finished { get; private set; }

    // When the step's first count came, for the time left.
    private DateTime? _since;

    /// <summary>Takes one line of output. True when it changed the progress.</summary>
    public bool Note(string rawLine, DateTime now)
    {
        var line = TerminalText.StripControlSequences(rawLine).Trim();
        if (line.Length == 0) return false;

        var cache = line.IndexOf(" shaders in the cache, file ", StringComparison.Ordinal);
        if (cache >= 0)
            return CountOf(line[(cache + " shaders in the cache, file ".Length)..]) is var (file, files) && At(1, file, files, now);
        if (line.Contains(" pipelines known, ", StringComparison.Ordinal))
            return At(2, 0, NumberBefore(line, " to make") ?? 0, now);
        if (line.StartsWith("host pipeline library: making ", StringComparison.Ordinal) ||
            line.StartsWith("into the pipeline library: ", StringComparison.Ordinal))
            return At(3, 0, NumberBefore(line, " pipelines") ?? 0, now);
        if (CountOf(line) is not var (done, total)) return false;
        if (line.Contains(" in the pipeline library in ", StringComparison.Ordinal))
        {
            At(3, done, total, now);
            Finished = true;
            return true;
        }
        return At(line.Contains(" in the library", StringComparison.Ordinal) ? 3 : 2, done, total, now);
    }

    private bool At(int step, long done, long total, DateTime now)
    {
        if (Step != step) _since = null;
        if (_since == null && done > 0) _since = now;
        var changed = (Step, Done, Total) != (step, done, total);
        (Step, Done, Total) = (step, done, total);
        return changed;
    }

    /// <summary>The number the text starts with, and the one after " of ". Null when it does not start with a number.</summary>
    private static (long Done, long Total)? CountOf(string text)
    {
        var of = text.IndexOf(" of ", StringComparison.Ordinal);
        if (of <= 0) return null;
        var first = text[..of];
        if (!first.All(char.IsAsciiDigit)) return null;
        var rest = new string(text[(of + 4)..].TakeWhile(char.IsAsciiDigit).ToArray());
        return long.TryParse(first, NumberStyles.None, CultureInfo.InvariantCulture, out var done) &&
               long.TryParse(rest, NumberStyles.None, CultureInfo.InvariantCulture, out var total)
            ? (done, total)
            : null;
    }

    private static long? NumberBefore(string line, string word)
    {
        var at = line.IndexOf(word, StringComparison.Ordinal);
        if (at <= 0) return null;
        var end = at;
        while (end > 0 && line[end - 1] == ' ') end--;
        var start = end;
        while (start > 0 && char.IsAsciiDigit(line[start - 1])) start--;
        return long.TryParse(line[start..end], NumberStyles.None, CultureInfo.InvariantCulture, out var n) ? n : null;
    }

    /// <summary>0 to 100 over all three steps (each step a third).</summary>
    public double Percent
    {
        get
        {
            if (Finished) return 100;
            if (Step == 0) return 0;
            var inStep = Total > 0 ? Math.Clamp((double)Done / Total, 0, 1) : 0;
            return (Step - 1 + inStep) * 100 / Steps;
        }
    }

    public string StepText => Step switch
    {
        0 => "Starting the preload",
        1 => "Step 1 of 3: translating shaders",
        2 => "Step 2 of 3: building pipelines",
        _ => "Step 3 of 3: storing the pipelines the game loads first"
    };

    /// <summary>"1,200 of 2,758 · about 4 min left for this step" (the time only once there is enough to go by).</summary>
    public string CountText(DateTime now)
    {
        if (Finished) return "Done.";
        if (Step == 0 || Total == 0) return "";
        var unit = Step == 1 ? "files" : "pipelines";
        var text = $"{Done.ToString("N0", CultureInfo.InvariantCulture)} of {Total.ToString("N0", CultureInfo.InvariantCulture)} {unit}";
        return SecondsLeft(now) is { } left
            ? text + (left < 90 ? " · about a minute left for this step" : $" · about {Math.Round(left / 60)} min left for this step")
            : text;
    }

    /// <summary>The time left for this step at its own pace, in seconds; null before 8 seconds of counts.</summary>
    public double? SecondsLeft(DateTime now)
    {
        if (_since is not { } since || Done == 0 || Total <= Done) return null;
        var secs = (now - since).TotalSeconds;
        return secs < 8 ? null : secs * (Total - Done) / Done;
    }
}
