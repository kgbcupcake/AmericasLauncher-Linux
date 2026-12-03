// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

public sealed class GameLocatorTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "al-games-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_root)) Directory.Delete(_root, true);
    }

    private string MakeGame(string relative, string exe, string? configName = "MicrosoftGame.Config", string? configExe = null)
    {
        var dir = Path.Combine(_root, relative);
        Directory.CreateDirectory(dir);
        File.WriteAllText(Path.Combine(dir, exe), "");
        if (configName != null)
            File.WriteAllText(Path.Combine(dir, configName),
                $"<Game><ExecutableList><Executable Name=\"{configExe ?? exe}\" Id=\"X\" OverrideDisplayName=\"Grand Theft Auto VI\" /></ExecutableList></Game>");
        return dir;
    }

    [Fact]
    public void Finds_the_exe_the_config_names_whatever_the_capitalisation()
    {
        var dir = MakeGame("Games/Grand Theft Auto VI/game", "game_scarlett_master.exe", configExe: "Game_Scarlett_Master.EXE");
        var game = GameLocator.Inspect(dir);
        Assert.NotNull(game);
        Assert.Equal(Path.Combine(dir, "game_scarlett_master.exe"), game.Exe);
        Assert.Equal("Grand Theft Auto VI", game.Name);
    }

    [Fact]
    public void A_scarlett_exe_without_config_is_found_too()
    {
        var dir = MakeGame("Other/game", "game_scarlett_final.EXE", configName: null);
        Assert.Equal(Path.Combine(dir, "game_scarlett_final.EXE"), GameLocator.Inspect(dir)?.Exe);
        Assert.Equal("Other", GameLocator.Inspect(dir)?.Name);
    }

    [Fact]
    public void Search_finds_games_below_the_roots_and_skips_wine_folders()
    {
        var gta = MakeGame("media/Games/Grand Theft Auto VI/game", "game_scarlett_master.exe");
        MakeGame("prefix/drive_c/windows/system32", "game_scarlett_decoy.exe", configName: null);
        var found = GameLocator.Search([_root], 5, CancellationToken.None);
        Assert.Equal([gta], found.Select(g => g.Folder));
    }

    [Fact]
    public void FindIn_looks_a_little_below_the_chosen_folder()
    {
        var gta = MakeGame("Grand Theft Auto VI/game", "game_scarlett_master.exe");
        Assert.Equal(gta, GameLocator.FindIn(Path.Combine(_root, "Grand Theft Auto VI"))?.Folder);
    }

    [Fact]
    public void A_wine_prefix_is_recognised()
    {
        var prefix = Path.Combine(_root, "lutris-prefix");
        Directory.CreateDirectory(Path.Combine(prefix, "drive_c"));
        File.WriteAllText(Path.Combine(prefix, "system.reg"), "");
        Assert.True(GameLocator.IsWinePrefix(prefix));
        Assert.False(GameLocator.IsWinePrefix(_root));
    }
}
