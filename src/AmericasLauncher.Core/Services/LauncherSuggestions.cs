// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Models;

namespace AmericasLauncher.Services;

/// <summary>A project offered on Play > MP or Play > Launchers until the player adds it.</summary>
/// <param name="Repo">Its official GitHub repository, owner/name: what Add fills in.</param>
/// <param name="Description">The card's text: what it is, in a sentence or two.</param>
public sealed record LauncherSuggestion(string Name, string Repo, string Description, bool Multiplayer);

/// <summary>
/// Suggestions on the empty-looking MP and Launchers pages, so a new player sees what can go there. Nothing of a
/// project is built in: Add runs the same From a repository flow as Add MP launcher (MainWindow.RepoLaunchers.cs) with
/// the repository filled in, so its release, publisher and SHA-256 are checked and the player confirms as always.
/// Only projects still listed on PortWatch belong here (SixM and AmericasM were taken off when PortWatch dropped them).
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
    ];

    /// <summary>The suggestions for one page (MP or Launchers) the player has not added yet.</summary>
    public static IReadOnlyList<LauncherSuggestion> Offered(IEnumerable<CustomLauncher> mine, bool multiplayer)
    {
        var added = mine.Where(l => !string.IsNullOrWhiteSpace(l.Repo)).Select(l => l.Repo!).ToList();
        return All.Where(s => s.Multiplayer == multiplayer && !added.Contains(s.Repo, StringComparer.OrdinalIgnoreCase)).ToList();
    }
}
