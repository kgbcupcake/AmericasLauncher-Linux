// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Services;

/// <summary>
/// Whether the running launcher is so far behind that the player is warned in red (upstream v3.4.0's warning). This
/// port numbers its releases by patch (v2.2.6, v2.2.7 ...), so two releases behind is two patches back, and any newer
/// minor or major version counts too. One release behind only shows the usual update mark.
/// </summary>
public static class LauncherAge
{
    public static bool IsVeryOld(string? current, string? latest)
    {
        if (!TryRead(current, out var mine) || !TryRead(latest, out var newest)) return false;
        if (newest.Major != mine.Major) return newest.Major > mine.Major;
        if (newest.Minor != mine.Minor) return newest.Minor > mine.Minor;
        return Math.Max(newest.Build, 0) - Math.Max(mine.Build, 0) >= 2;
    }

    private static bool TryRead(string? tag, out Version version)
    {
        var text = (tag ?? "").Trim().TrimStart('v', 'V');
        var dash = text.IndexOfAny(['-', '+']);
        if (dash >= 0) text = text[..dash];
        return Version.TryParse(text, out version!);
    }
}
