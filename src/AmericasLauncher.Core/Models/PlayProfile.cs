// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Models;

/// <summary>
/// A named way to start the game: a runner and the tools the game starts with. "Play" on a profile puts all of it in place and starts; "--profile NAME" does the same from a shortcut.
/// </summary>
public sealed class PlayProfile
{
    public string Name { get; set; } = "";
    /// <summary>The id of a runner of the Launch page.</summary>
    public string RunnerId { get; set; } = "";
    public bool UseGameMode { get; set; }
    public bool UseGamescope { get; set; }
    public string GamescopeArgs { get; set; } = "";
    /// <summary>The Proton of Settings > Linux when the profile was saved ("": the newest GE-Proton); null: not kept
    /// (a profile of an older version), the Proton in use stays.</summary>
    public string? ProtonVersion { get; set; }

    /// <summary>The switches of Settings > NVIDIA and Settings > Performance when the profile was saved; null: not
    /// kept (a profile of an older version), the switches stay as they are.</summary>
    public StartSwitches? Switches { get; set; }

    /// <summary>The profile with this name (upper and lower case are the same), or null.</summary>
    public static PlayProfile? Find(IEnumerable<PlayProfile> profiles, string? name) =>
        string.IsNullOrWhiteSpace(name) ? null
        : profiles.FirstOrDefault(p => string.Equals(p.Name, name.Trim(), StringComparison.OrdinalIgnoreCase));

    /// <summary>"--profile NAME" on the command line: NAME, or null.</summary>
    public static string? Argument(string[] args)
    {
        var i = Array.IndexOf(args, "--profile");
        return i >= 0 && i + 1 < args.Length && !args[i + 1].StartsWith("--", StringComparison.Ordinal) && args[i + 1].Trim().Length > 0
            ? args[i + 1].Trim() : null;
    }

    /// <summary>The tools of this profile for its line in the list: "gamescope, GameMode", or "".</summary>
    public string ToolsText()
    {
        var on = new List<string>();
        if (UseGamescope) on.Add($"gamescope {GamescopeArgs}".Trim());
        if (UseGameMode) on.Add("GameMode");
        if (!string.IsNullOrWhiteSpace(ProtonVersion)) on.Add(Path.GetFileName(ProtonVersion.TrimEnd('/')));
        if (Switches is { } s) on.AddRange(s.Names());
        return string.Join(", ", on);
    }
}
