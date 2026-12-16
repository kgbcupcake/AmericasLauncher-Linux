// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Services;

/// <summary>When a mod installed for a runner is behind its newest release (Mods page > Check for updates).</summary>
public static class ModUpdates
{
    /// <summary>The installed version, as shown: "?" when the launcher does not know it.</summary>
    public static string Shown(string? installed) => Known(installed) ? installed!.Trim() : "?";

    private static bool Known(string? installed) => !string.IsNullOrWhiteSpace(installed) && installed.Trim() != "?";

    private static string Bare(string tag) => tag.Trim().TrimStart('v', 'V');

    /// <summary>
    /// True when <paramref name="latest"/> should replace <paramref name="installed"/>: a newer version, or, when the installed
    /// version is unknown or cannot be compared, any other tag (updating then also notes the version). The same tag, with
    /// or without its "v", is never an update; nor is anything when the newest release is not known.
    /// </summary>
    public static bool Behind(string? installed, string? latest)
    {
        if (string.IsNullOrWhiteSpace(latest)) return false;
        if (!Known(installed)) return true;
        if (string.Equals(Bare(installed!), Bare(latest), StringComparison.OrdinalIgnoreCase)) return false;
        if (ReleaseTags.CanCompare(installed) && ReleaseTags.CanCompare(latest)) return ReleaseTags.IsNewer(installed, latest);
        return true;
    }
}
