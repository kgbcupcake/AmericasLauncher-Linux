// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Models;

/// <summary>
/// A launcher the player added to Play > Launchers: any program they want a card for (a runner's own launcher, a
/// tool, a script). How it starts follows from the file (Services/CustomLaunchers.cs).
/// </summary>
public sealed class CustomLauncher
{
    /// <summary>Stays the same when the launcher is renamed.</summary>
    public string Id { get; set; } = "";

    /// <summary>The name on its card.</summary>
    public string Name { get; set; } = "";

    /// <summary>The program: a Windows .exe (through Proton on Linux), a script, an AppImage or any other program.</summary>
    public string Path { get; set; } = "";

    /// <summary>What is passed to it, split as a command line ("--flag \"two words\"").</summary>
    public string Arguments { get; set; } = "";

    /// <summary>
    /// "owner/name" on GitHub for a launcher installed from its repository's releases (Services/RepoLauncherRelease.cs);
    /// empty for a program the player picked on this PC.
    /// </summary>
    public string Repo { get; set; } = "";

    /// <summary>
    /// The GitHub accounts that published the release the player accepted when adding it. Updates published by anyone
    /// else are refused.
    /// </summary>
    public List<string> Publishers { get; set; } = new();

    public bool FromRepo => Repo.Length > 0;

    /// <summary>A multiplayer launcher: its card is on Play > MP instead of Play > Launchers.</summary>
    public bool Multiplayer { get; set; }

    public static string NewId() => Guid.NewGuid().ToString("N");
}
