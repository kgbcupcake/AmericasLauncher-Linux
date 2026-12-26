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

    public static string NewId() => Guid.NewGuid().ToString("N");
}
