// SPDX-License-Identifier: GPL-2.0-only
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>
/// Whether a runner installed from a release (Darner, FoxHound, the CNF runners) is behind the newest release: what
/// the update badges in the sidebar and the update notifications go by.
/// </summary>
public static partial class ReleaseTags
{
    /// <summary>
    /// True for a tag that came from a release. Empty (not installed, or the version is unknown), a zip from this PC
    /// ("from larp.zip"), an old note ("community v1.2.3") or a folder added by hand ("manual") cannot be compared.
    /// </summary>
    public static bool CanCompare(string? installed) =>
        !string.IsNullOrWhiteSpace(installed) && !installed.Contains(' ') && installed != "manual" && Numbers(installed).Length > 0;

    /// <summary>
    /// True when <paramref name="latest"/> is a newer version than <paramref name="installed"/>. Versions are compared by
    /// the numbers before the first "-" (v1.10 &gt; v1.9, v2026.12.06 &gt; v2026.12.05): a build of the same version
    /// for another platform or a test ("v1.2.3-linux.1" for "v1.2.3") is not an update. Tags that cannot be compared
    /// are never an update.
    /// </summary>
    public static bool IsNewer(string? installed, string? latest)
    {
        if (!CanCompare(installed) || !CanCompare(latest)) return false;
        var x = Numbers(latest!);
        var y = Numbers(installed!);
        for (var i = 0; i < Math.Max(x.Length, y.Length); i++)
        {
            var a = i < x.Length ? x[i] : 0;
            var b = i < y.Length ? y[i] : 0;
            if (a != b) return a > b;
        }
        return false;
    }

    private static long[] Numbers(string tag)
    {
        var dash = tag.IndexOf('-');
        var version = dash > 0 ? tag[..dash] : tag;
        return Digits().Matches(version).Select(m => long.TryParse(m.Value, out var n) ? n : long.MaxValue).ToArray();
    }

    [GeneratedRegex(@"\d+")]
    private static partial Regex Digits();
}
