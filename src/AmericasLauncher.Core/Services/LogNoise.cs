// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Services;

/// <summary>
/// Lines every start through Proton prints that say nothing about the game: left out of the log boxes unless
/// "Show every line in the logs" is on (Settings > Linux). Only lines known to be harmless are listed here.
/// </summary>
public static class LogNoise
{
    public static bool IsNoise(string rawLine)
    {
        var line = TerminalText.StripControlSequences(rawLine).Trim();
        if (line.Length == 0) return false;
        // Proton looks for SteamVR at every start.
        if (line.StartsWith("Unable to read VR Path Registry", StringComparison.Ordinal)) return true;
        // umu's game fixes have nothing for a runner ("GAMEID=umu-0").
        if (line.StartsWith("ProtonFixes[", StringComparison.Ordinal) && line.Contains("WARN: Skipping", StringComparison.Ordinal)) return true;
        // GameMode's library inside Proton's container (a start with gamemoderun from outside the launcher).
        if (line.StartsWith("gamemodeauto:", StringComparison.Ordinal)) return true;
        return false;
    }
}
