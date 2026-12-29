// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Services;

/// <summary>
/// Folds a line that comes again and again into one count, for a log box. A runner can print the same line at every
/// frame (Streamline's "setDynamicMFGParams failed" when a frame generation setting does not take): dozens a second
/// push everything else out of the box. The first one is shown, the rest are counted, and the count is shown when a
/// different line comes, or every <see cref="ReportEvery"/> lines while it goes on. Lines count as the same when
/// they differ only in their digits (time stamps, counters, thread ids), but not when a percentage differs (progress).
/// </summary>
public sealed partial class LogRepeats
{
    public const int ReportEvery = 1000;

    private string? _lastKey;
    private int _hidden;

    /// <summary>The lines to show for one line from the process: none, the line, or a count and then the line.</summary>
    public IEnumerable<string> Feed(string line)
    {
        var key = Key(line);
        if (key.Length > 0 && key == _lastKey)
        {
            if (++_hidden >= ReportEvery) yield return Count();
            yield break;
        }
        if (_hidden > 0) yield return Count();
        _lastKey = key;
        yield return line;
    }

    private string Count()
    {
        var text = $"[..] The line above came {_hidden} more time(s).";
        _hidden = 0;
        return text;
    }

    private static string Key(string line)
    {
        var text = TerminalText.StripControlSequences(line).Trim();
        // A percentage keeps its number (spelled with letters, so the digit filter below leaves it): progress such as
        // "10 %", "20 %" of a download is not one line coming again. The same percentage again still folds.
        text = Percent().Replace(text, m => "%" + string.Concat(m.Groups[1].Value.Select(c => char.IsAsciiDigit(c) ? (char)('a' + c - '0') : c)));
        return string.Concat(text.Where(c => !char.IsAsciiDigit(c)));
    }

    [System.Text.RegularExpressions.GeneratedRegex(@"(\d+(?:[.,]\d+)?)\s*%")]
    private static partial System.Text.RegularExpressions.Regex Percent();
}
