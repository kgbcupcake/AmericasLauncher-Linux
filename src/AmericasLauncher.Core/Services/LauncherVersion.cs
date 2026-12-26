// SPDX-License-Identifier: GPL-2.0-only
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>
/// A launcher release number: 2.2.18, or a release candidate of it, 2.2.18-rc.1. Release candidates of a version come
/// before the version itself and are ordered by their number (rc.2 before rc.10). Build metadata after '+' is ignored.
/// Any other suffix (beta, alpha, ...) is not a launcher release this updater knows, and does not parse.
/// </summary>
public readonly record struct LauncherVersion(Version Number, int? ReleaseCandidate) : IComparable<LauncherVersion>
{
    private static readonly Regex Pattern = new(@"^v?(?<n>\d+(?:\.\d+){1,3})(?:-rc\.(?<rc>\d+))?$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    public bool IsReleaseCandidate => ReleaseCandidate != null;

    public static bool TryParse(string? text, out LauncherVersion version)
    {
        version = default;
        var value = (text ?? "").Trim();
        var plus = value.IndexOf('+');
        if (plus >= 0) value = value[..plus];
        var match = Pattern.Match(value);
        if (!match.Success || !Version.TryParse(match.Groups["n"].Value, out var number)) return false;
        int? rc = null;
        if (match.Groups["rc"].Success)
        {
            if (!int.TryParse(match.Groups["rc"].Value, out var n)) return false;
            rc = n;
        }
        // Assembly versions carry a 4th part and tags don't: compare major.minor.patch only.
        version = new LauncherVersion(new Version(number.Major, number.Minor, Math.Max(number.Build, 0)), rc);
        return true;
    }

    public int CompareTo(LauncherVersion other)
    {
        var c = Number.CompareTo(other.Number);
        if (c != 0) return c;
        // The final release comes after every one of its release candidates.
        if (ReleaseCandidate == other.ReleaseCandidate) return 0;
        if (ReleaseCandidate == null) return 1;
        if (other.ReleaseCandidate == null) return -1;
        return ReleaseCandidate.Value.CompareTo(other.ReleaseCandidate.Value);
    }

    public static bool operator >(LauncherVersion a, LauncherVersion b) => a.CompareTo(b) > 0;
    public static bool operator <(LauncherVersion a, LauncherVersion b) => a.CompareTo(b) < 0;

    public override string ToString() => ReleaseCandidate is { } rc ? $"{Number}-rc.{rc}" : Number.ToString();
}

/// <summary>Which launcher releases an update check offers. Kept apart from the runners' own release-candidate choice.</summary>
public static class LauncherUpdateChannel
{
    public const string Stable = "stable";
    public const string ReleaseCandidate = "rc";

    /// <summary>Only the exact value "rc" opts in; anything else (missing, old, mistyped) is Stable.</summary>
    public static bool WantsReleaseCandidates(string? channel) =>
        string.Equals(channel?.Trim(), ReleaseCandidate, StringComparison.OrdinalIgnoreCase);
}
