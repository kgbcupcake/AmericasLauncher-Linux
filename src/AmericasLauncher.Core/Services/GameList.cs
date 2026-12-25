// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Models;

namespace AmericasLauncher.Services;

/// <summary>The games the player added (AppConfig.Games).</summary>
internal static class GameList
{
    /// <summary>
    /// Settings from before the game list had one game: its folder and exe. That game becomes the first entry, named
    /// from its own files, with no runner yet: the player picks one (or changes it) later. Runs at startup until the
    /// list has a game, and changes nothing once it does. True when the settings changed and need saving.
    /// </summary>
    internal static bool AddConfiguredGame(AppConfig config, Func<string, string, GameInfo>? detect = null)
    {
        config.Games ??= new();
        if (config.Games.Count > 0 || string.IsNullOrWhiteSpace(config.GameExe)) return false;
        var info = (detect ?? GameIdentity.Detect)(config.GameExe, config.GameFolder);
        config.Games.Add(new GameEntry
        {
            Id = GameEntry.NewId(),
            Name = info.Name,
            Folder = config.GameFolder,
            Exe = config.GameExe,
        });
        return true;
    }

    /// <summary>The same game again, for another runner: the copy has no runner until one is picked.</summary>
    internal static GameEntry Copy(GameEntry game) => new()
    {
        Id = GameEntry.NewId(), Name = game.Name, NameSetByPlayer = game.NameSetByPlayer, Folder = game.Folder, Exe = game.Exe,
    };

    /// <summary>
    /// Takes the entry off the list (nothing on disk is touched). Returns the entry to select next, or null when the list is empty.
    /// </summary>
    internal static GameEntry? Remove(AppConfig config, GameEntry game)
    {
        var index = config.Games.IndexOf(game);
        if (index < 0) return config.Games.FirstOrDefault();
        config.Games.RemoveAt(index);
        return config.Games.Count == 0 ? null : config.Games[Math.Min(index, config.Games.Count - 1)];
    }
}
