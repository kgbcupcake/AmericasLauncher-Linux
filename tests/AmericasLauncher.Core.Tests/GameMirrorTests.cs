// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>The game's hard-link copy on the prefix's C: drive: the same files, kept matching the game, the game untouched.</summary>
public sealed class GameMirrorTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("al-mirror-").FullName;
    private string Game => Path.Combine(_root, "Games", "Grand Theft Auto VI", "game");
    private string Prefix => Path.Combine(_root, "prefix");

    public GameMirrorTests()
    {
        Directory.CreateDirectory(Path.Combine(Game, "data"));
        File.WriteAllText(Path.Combine(Game, "game_scarlett_master.exe"), "exe");
        File.WriteAllText(Path.Combine(Game, "data", "pack.rpf"), "pack");
    }

    public void Dispose() => Directory.Delete(_root, recursive: true);

    [Fact]
    public void The_copy_is_the_same_files_under_C_and_follows_the_game()
    {
        if (OperatingSystem.IsWindows()) return;
        var mirror = GameMirror.Sync(Prefix, Game);

        Assert.Equal(Path.Combine(Prefix, "drive_c", "Games", "Grand Theft Auto VI", "game"), mirror);
        // A hard link: writing through the game's name shows under the copy's name.
        File.AppendAllText(Path.Combine(Game, "data", "pack.rpf"), "+");
        Assert.Equal("pack+", File.ReadAllText(Path.Combine(mirror!, "data", "pack.rpf")));
        Assert.Null(new FileInfo(Path.Combine(mirror!, "game_scarlett_master.exe")).LinkTarget);

        // An update replaces the exe (a new file) and removes the pack: the copy follows, the game keeps its files.
        var exe = Path.Combine(Game, "game_scarlett_master.exe");
        File.Delete(exe);
        File.WriteAllText(exe, "new exe!");
        File.SetLastWriteTimeUtc(exe, DateTime.UtcNow.AddMinutes(1));
        File.Delete(Path.Combine(Game, "data", "pack.rpf"));
        Assert.Equal(mirror, GameMirror.Sync(Prefix, Game));
        Assert.Equal("new exe!", File.ReadAllText(Path.Combine(mirror!, "game_scarlett_master.exe")));
        Assert.False(File.Exists(Path.Combine(mirror!, "data", "pack.rpf")));
        Assert.False(Directory.Exists(Path.Combine(mirror!, "data")) && Directory.EnumerateFileSystemEntries(Path.Combine(mirror!, "data")).Any());
        Assert.True(File.Exists(exe));
    }

    [Fact]
    public void A_missing_game_has_no_copy() => Assert.Null(GameMirror.Sync(Prefix, Path.Combine(_root, "nothing")));
}
