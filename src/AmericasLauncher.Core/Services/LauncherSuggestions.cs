// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Models;

namespace AmericasLauncher.Services;

/// <summary>A project offered on Play > MP or Play > Launchers until the player adds it.</summary>
/// <param name="Repo">Its official repository: owner/name on GitHub, host/owner/name elsewhere (git.gtahub.st/owner/name).</param>
/// <param name="Description">The card's text: what it is, in a sentence or two.</param>
/// <param name="Icon">Its own icon, bundled in assets/launchers (the file name without .png), or null.</param>
public sealed record LauncherSuggestion(string Name, string Repo, string Description, bool Multiplayer, string? Icon = null);

/// <summary>
/// Suggestions on the empty-looking MP and Launchers pages, so a new player sees what can go there. Nothing of a
/// project is built in: Add runs the same From a repository flow as Add MP launcher (MainWindow.RepoLaunchers.cs) with
/// the repository filled in, so its release, publisher and SHA-256 are checked and the player confirms as always.
/// Multiplayer ones only while PortWatch still lists them (SixM and AmericasM were taken off when PortWatch dropped them).
/// The runner launchers are the ones of the built-in runners (ListedRunners: VODKA Continued, Tequila) and Larp More Better.
/// </summary>
public static class LauncherSuggestions
{
    public static readonly IReadOnlyList<LauncherSuggestion> All =
    [
        new("VI:MP", "VI-MP/VI-MP",
            "Open-source multiplayer for larp and its forks, with its own server browser. Its releases are published by " +
            "GitHub Actions rather than the project's own account.",
            Multiplayer: true),
        new("Sawgrass", "grass-mp/sawgrass",
            "A multiplayer platform: run your own server, build your own game modes, and join with one launcher. " +
            "Open source (AGPL-3.0); an unofficial fan project.",
            Multiplayer: true),
        new("VODKA Continued", "git.gtahub.st/ClemEsBot1/vodka-continued",
            "VODKA Continued's own launcher (vodka-continued-launcher.exe): its graphics settings, saves, mods and benchmark. " +
            "Runs through Proton.",
            Multiplayer: false, Icon: "vodka-continued"),
        new("Tequila", "recompdev/tequila",
            "Tequila's own launcher (tequila-launcher.exe): its settings, mod manager, benchmark and runtimes. Runs through Proton.",
            Multiplayer: false, Icon: "tequila"),
        new("Larp More Better", "git.gtahub.st/larp-more-better/larp-more-better",
            "Its launcher (larp-launcher.exe) converts the game files you own into a native PC version and bakes its " +
            "texture packs: about 65 GB free space for the first bake, and a DirectX 12 card with Shader Model 6.6. Runs through Proton.",
            Multiplayer: false, Icon: "larp-more-better"),
    ];

    /// <summary>The bundled icon of the project at <paramref name="repo"/> (a launcher added from it keeps it), or null.</summary>
    public static string? IconFor(string? repo) =>
        string.IsNullOrWhiteSpace(repo) ? null
            : All.FirstOrDefault(s => string.Equals(s.Repo, repo, StringComparison.OrdinalIgnoreCase))?.Icon;

    /// <summary>The suggestions for one page (MP or Launchers) the player has not added yet.</summary>
    public static IReadOnlyList<LauncherSuggestion> Offered(IEnumerable<CustomLauncher> mine, bool multiplayer)
    {
        var added = mine.Where(l => !string.IsNullOrWhiteSpace(l.Repo)).Select(l => l.Repo!).ToList();
        return All.Where(s => s.Multiplayer == multiplayer && !added.Contains(s.Repo, StringComparer.OrdinalIgnoreCase)).ToList();
    }
}
