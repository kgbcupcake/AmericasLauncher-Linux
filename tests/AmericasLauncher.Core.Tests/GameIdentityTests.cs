// SPDX-License-Identifier: GPL-2.0-only
using System.Text.Json;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>The Games list: a game named from its own files (GameIdentity) and the list kept in the settings (GameList).</summary>
public sealed class GameIdentityTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "AmericasLauncher-GameIdentity-" + Guid.NewGuid().ToString("N"));

    public GameIdentityTests() => Directory.CreateDirectory(_root);

    public void Dispose()
    {
        try { Directory.Delete(_root, recursive: true); } catch (IOException) { } catch (UnauthorizedAccessException) { }
    }

    private string Game(string name, string sub, string exe)
    {
        var dir = Path.Combine(_root, name, sub);
        Directory.CreateDirectory(dir);
        var path = Path.Combine(dir, exe);
        File.WriteAllBytes(path, []);
        return path;
    }

    private string GdkGame()
    {
        var gdk = Game("Sample Racer", "game", "racer_master.exe");
        File.WriteAllText(Path.Combine(Path.GetDirectoryName(gdk)!, "MicrosoftGame.Config"), """
            <?xml version="1.0" encoding="utf-8"?>
            <Game configVersion="1">
              <Identity Name="SampleStudio.SampleRacer" Publisher="CN=0000" Version="2.4.0.1"/>
              <ExecutableList><Executable Name="racer_master.exe" TargetDeviceFamily="Scarlett" Id="Game"/></ExecutableList>
              <ShellVisuals DefaultDisplayName="Sample Racer Deluxe" PublisherDisplayName="Sample Studio"
                            Square150x150Logo="missing_150.png" Square44x44Logo="logo_44.png" SplashScreenImage="C:\Windows\splash.png"/>
            </Game>
            """);
        File.WriteAllBytes(Path.Combine(Path.GetDirectoryName(gdk)!, "logo_44.png"), []);
        return gdk;
    }

    [Fact]
    public void GdkManifestGivesEveryValue()
    {
        var gdk = GdkGame();
        var info = GameIdentity.Detect(gdk);
        Assert.Equal(Path.Combine(Path.GetDirectoryName(gdk)!, "logo_44.png"), info.Logo);
        Assert.Equal("", info.Splash);   // a rooted name is not followed out of the game
        Assert.Equal("Sample Racer Deluxe", info.Name);
        Assert.Equal(GameIdentity.FromGameConfig, info.NameSource);
        Assert.Equal("Sample Studio", info.Publisher);
        Assert.Equal("2.4.0.1", info.Version);
        Assert.Equal("SampleStudio.SampleRacer", info.StoreId);
        Assert.Equal(["racer_master.exe"], info.Executables);
    }

    [Fact]
    public void ManifestAndImageNamesMatchWithoutCase()
    {
        // Games ship "MicrosoftGame.config"; their images are named with Windows separators and any case.
        var exe = Game("Sample Boats", "", "boats.exe");
        var dir = Path.GetDirectoryName(exe)!;
        File.WriteAllText(Path.Combine(dir, "MicrosoftGame.config"), """
            <Game><ShellVisuals DefaultDisplayName="Sample Boats" SplashScreenImage="Art\Splash.PNG"/></Game>
            """);
        Directory.CreateDirectory(Path.Combine(dir, "art"));
        File.WriteAllBytes(Path.Combine(dir, "art", "splash.png"), []);
        var info = GameIdentity.Detect(exe);
        Assert.Equal("Sample Boats", info.Name);
        Assert.Equal(GameIdentity.FromGameConfig, info.NameSource);
        Assert.Equal(Path.Combine(dir, "art", "splash.png"), info.Splash);
    }

    [Fact]
    public void ImageOutsideTheGameIsRefused()
    {
        var dir = Path.Combine(_root, "Outside", "game");
        Directory.CreateDirectory(dir);
        File.WriteAllBytes(Path.Combine(_root, "Outside", "secret.png"), []);
        Assert.Null(GameIdentity.FileUnder(dir, "..\\secret.png"));
        Assert.Null(GameIdentity.FileUnder(dir, "/etc/hostname"));
        Assert.Null(GameIdentity.FileUnder(dir, "C:\\secret.png"));
    }

    [Fact]
    public void NamespacedAppxManifestOneFolderUp()
    {
        var appx = Game("Sample Farm", "bin", "farm.exe");
        File.WriteAllText(Path.Combine(_root, "Sample Farm", "appxmanifest.xml"), """
            <?xml version="1.0" encoding="utf-8"?>
            <Package xmlns="http://schemas.microsoft.com/appx/manifest/foundation/windows10"
                     xmlns:uap="http://schemas.microsoft.com/appx/manifest/uap/windows10">
              <Identity Name="SampleFarm.Game" Publisher="CN=1111" Version="1.2.3.0"/>
              <Properties><DisplayName>Sample Farm Story</DisplayName><PublisherDisplayName>Farm Folk</PublisherDisplayName></Properties>
              <Applications><Application Id="App" Executable="bin\farm.exe"><uap:VisualElements DisplayName="Farm">
                <uap:SplashScreen Image="art\splash.png"/></uap:VisualElements></Application></Applications>
            </Package>
            """);
        Directory.CreateDirectory(Path.Combine(_root, "Sample Farm", "art"));
        File.WriteAllBytes(Path.Combine(_root, "Sample Farm", "art", "splash.png"), []);
        var info = GameIdentity.Detect(appx);
        Assert.Equal(Path.Combine(_root, "Sample Farm", "art", "splash.png"), info.Splash);
        Assert.Equal("Sample Farm Story", info.Name);
        Assert.Equal(GameIdentity.FromAppxManifest, info.NameSource);
        Assert.Equal("Farm Folk", info.Publisher);
        Assert.Equal("1.2.3.0", info.Version);
    }

    [Fact]
    public void ResourceReferenceIsNotAName()
    {
        var resource = Game("Sample Caves", Path.Combine("bin", "x64"), "caves.exe");
        File.WriteAllText(Path.Combine(Path.GetDirectoryName(resource)!, "MicrosoftGame.Config"), """
            <Game><Identity Name="SampleCaves" Version="0.9"/><ShellVisuals DefaultDisplayName="ms-resource:AppName"/></Game>
            """);
        var info = GameIdentity.Detect(resource);
        Assert.Equal("Sample Caves", info.Name);   // the folder, past "bin" and "x64"
        Assert.Equal(GameIdentity.FromFolder, info.NameSource);
        Assert.Equal("0.9", info.Version);
    }

    [Fact]
    public void BrokenManifestAndDtdAreNotRead()
    {
        var broken = Game("Sample Broken", "", "broken.exe");
        File.WriteAllText(Path.Combine(Path.GetDirectoryName(broken)!, "MicrosoftGame.Config"), "<Game><ShellVisuals");
        File.WriteAllText(Path.Combine(Path.GetDirectoryName(broken)!, "appxmanifest.xml"), """
            <?xml version="1.0"?>
            <!DOCTYPE Package [<!ENTITY e "Entity Name">]>
            <Package><Properties><DisplayName>&e;</DisplayName></Properties></Package>
            """);
        var info = GameIdentity.Detect(broken);
        Assert.Equal("Sample Broken", info.Name);
        Assert.Equal(GameIdentity.FromFolder, info.NameSource);
    }

    [Fact]
    public void VersionInfoOfAnAssembly()
    {
        var info = GameIdentity.Detect(typeof(GameIdentity).Assembly.Location);
        Assert.Equal(GameIdentity.FromVersionInfo, info.NameSource);
        Assert.NotEqual("", info.Name);
    }

    [Fact]
    public void ExeNameWhenNothingElseTells()
    {
        var plain = Path.Combine(Path.GetPathRoot(_root)!, "bin", "nothing-" + Guid.NewGuid().ToString("N") + ".exe");
        var info = GameIdentity.Detect(plain);
        Assert.Equal(Path.GetFileNameWithoutExtension(plain), info.Name);
        Assert.Equal(GameIdentity.FromExeName, info.NameSource);
    }

    [Fact]
    public void ConfiguredGameBecomesTheFirstEntryOnce()
    {
        var gdk = GdkGame();
        var config = new AppConfig { GameFolder = Path.GetDirectoryName(gdk)!, GameExe = gdk };
        Assert.True(GameList.AddConfiguredGame(config));
        var entry = Assert.Single(config.Games);
        Assert.Equal("Sample Racer Deluxe", entry.Name);
        Assert.Equal(gdk, entry.Exe);
        Assert.Equal(config.GameFolder, entry.Folder);
        Assert.Equal("", entry.RunnerId);
        Assert.False(entry.NameSetByPlayer);
        Assert.Equal(32, entry.Id.Length);

        entry.Name = "My Racer";
        entry.NameSetByPlayer = true;
        entry.RunnerId = "cnf:Vodka";
        config.GameExe = Game("Other", "", "other.exe");
        Assert.False(GameList.AddConfiguredGame(config));   // a list with a game is left alone
        Assert.Same(entry, Assert.Single(config.Games));
        Assert.Equal("My Racer", entry.Name);

        Assert.False(GameList.AddConfiguredGame(new AppConfig { GameFolder = _root }));   // no exe, no entry
    }

    [Fact]
    public void RemoveSelectsTheNext()
    {
        var config = new AppConfig();
        var a = new GameEntry { Id = "a" }; var b = new GameEntry { Id = "b" }; var c = new GameEntry { Id = "c" };
        config.Games.AddRange([a, b, c]);
        Assert.Same(c, GameList.Remove(config, b));
        Assert.Same(a, GameList.Remove(config, c));
        Assert.Null(GameList.Remove(config, a));

        var copy = GameList.Copy(new GameEntry { Id = "x", Name = "N", NameSetByPlayer = true, Folder = "/f", Exe = "/f/g.exe", RunnerId = "sandbar" });
        Assert.NotEqual("x", copy.Id);
        Assert.Equal(("N", true, "/f", "/f/g.exe", ""), (copy.Name, copy.NameSetByPlayer, copy.Folder, copy.Exe, copy.RunnerId));
    }

    [Fact]
    public void ListSurvivesSaveAndLoad()
    {
        var config = new AppConfig();
        config.Games.Add(new GameEntry { Id = "g1", Name = "Mine", NameSetByPlayer = true, RunnerId = "cnf:Vodka" });
        var loaded = JsonSerializer.Deserialize<AppConfig>(JsonSerializer.Serialize(config))!;
        var game = Assert.Single(loaded.Games);
        Assert.Equal(("g1", "Mine", true, "cnf:Vodka"), (game.Id, game.Name, game.NameSetByPlayer, game.RunnerId));
        Assert.Empty(JsonSerializer.Deserialize<AppConfig>("""{"GameExe":"C:\\x.exe"}""")!.Games);   // older settings
    }
}
