// SPDX-License-Identifier: GPL-2.0-only
using System.IO.Compression;
using System.Text.Json;
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>VIctory - Bogdy: which releases are the game, how its zip parts are joined and checked, and where mods go.</summary>
public sealed class BogdyPackageTests : IDisposable
{
    private readonly string _dir = Directory.CreateTempSubdirectory("bogdy-tests-").FullName;

    public void Dispose()
    {
        try { Directory.Delete(_dir, recursive: true); } catch { /* temp folder */ }
    }

    // Shaped like git.gtahub.st's release list of ByBogdy/victory-bogdy.
    private const string Releases = """
        [
          { "tag_name": "launcher-v1.8.0", "draft": false, "prerelease": false,
            "assets": [ { "name": "VIctory-Bogdy-Launcher.exe", "size": 1, "browser_download_url": "https://x/l.exe" } ] },
          { "tag_name": "engine-catalog", "draft": false, "assets": [ { "name": "catalog.json", "size": 1, "browser_download_url": "https://x/c" } ] },
          { "tag_name": "v2.5.0", "draft": false, "prerelease": false,
            "assets": [
              { "name": "SHA256SUMS.txt", "size": 195, "browser_download_url": "https://x/sums" },
              { "name": "victory-amd.exe", "size": 30106624, "browser_download_url": "https://x/exe" },
              { "name": "victory-bogdy-v2.5.0-windows-x64.zip.002", "size": 2, "browser_download_url": "https://x/2" },
              { "name": "victory-bogdy-v2.5.0-windows-x64.zip.001", "size": 1, "browser_download_url": "https://x/1" },
              { "name": "victory-bogdy-v2.5.0-windows-x64.zip.003", "size": 3, "browser_download_url": "https://x/3" } ] },
          { "tag_name": "v2.4.1", "draft": true, "assets": [ { "name": "a.zip", "size": 1, "browser_download_url": "https://x/a" } ] },
          { "tag_name": "v2.4.0", "draft": false, "prerelease": true,
            "assets": [ { "name": "victory-bogdy-v2.4.0.zip", "size": 1, "browser_download_url": "https://x/one" } ] },
          { "tag_name": "v2.3.0", "draft": false,
            "assets": [ { "name": "p.zip.001", "size": 1, "browser_download_url": "https://x/p1" }, { "name": "p.zip.003", "size": 1, "browser_download_url": "https://x/p3" } ] }
        ]
        """;

    [Fact]
    public void OnlyTheGamesReleasesWithAWholeZipAreListed()
    {
        var list = BogdyPackage.Parse(JsonDocument.Parse(Releases).RootElement);
        Assert.Equal(["v2.5.0", "v2.4.0"], list.Select(r => r.Tag));   // not launcher/catalog tags, drafts, or a zip missing a part
        var newest = list[0];
        Assert.Equal("victory-bogdy-v2.5.0-windows-x64.zip", newest.ZipName);
        Assert.Equal(["https://x/1", "https://x/2", "https://x/3"], newest.Parts.Select(p => p.Url));
        Assert.Equal("https://x/sums", newest.SumsUrl);
        Assert.False(newest.Prerelease);
        Assert.True(list[1].Prerelease);
        Assert.Single(list[1].Parts);
        Assert.Null(list[1].SumsUrl);
    }

    [Theory]
    [InlineData("v2.5.0", true)]
    [InlineData("v1", true)]
    [InlineData("launcher-v1.8.0", false)]
    [InlineData("deps-v1", false)]
    [InlineData("vnext", false)]
    [InlineData("", false)]
    public void GameTags(string tag, bool game) => Assert.Equal(game, BogdyPackage.IsGameTag(tag));

    [Fact]
    public void SumIsFoundByFileName()
    {
        var hash = new string('a', 64);
        var sums = $"{new string('b', 64)}  victory-amd.exe\r\n{hash.ToUpperInvariant()} *victory-bogdy-v2.5.0.zip\n";
        Assert.Equal(hash, BogdyPackage.SumFor(sums, "victory-bogdy-v2.5.0.zip"));
        Assert.Equal("", BogdyPackage.SumFor(sums, "other.zip"));
        Assert.Equal("", BogdyPackage.SumFor("nothash  victory-bogdy-v2.5.0.zip", "victory-bogdy-v2.5.0.zip"));
    }

    [Fact]
    public void PlayShIsGivenTheConsoleAndTheGameFolder()
    {
        var args = BogdyPackage.PlayArguments("/games/GTA VI", seriesS: true);
        Assert.Equal([BogdyPackage.PlayScript, "--console", "series-s", "/games/GTA VI"], args);
        Assert.Contains("--intro", BogdyPackage.PlayArguments("/g", false, intro: true));
        var env = BogdyPackage.PlayEnvironment();
        Assert.Equal(BogdyPackage.Root, env["VICTORY_LINUX_DATA"]);
        Assert.EndsWith(Path.Combine("amd-preload-v1", "logs"), env["VICTORY_LINUX_LOGS"]);
    }

    [Fact]
    public void AnUpdateKeepsThePlayersDataAndMods()
    {
        var package = Path.Combine(_dir, "package");
        var target = Path.Combine(_dir, "VIctoryBogdy");
        void Write(string root, string rel, string text)
        {
            var path = Path.Combine(root, rel);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, text);
        }
        Write(package, BogdyPackage.Exe, "new exe");
        Write(package, Path.Combine("data", "7952987A", "settings.ini"), "package default");
        Write(package, Path.Combine("mods", "readme.txt"), "package");
        Write(package, Path.Combine("data", "new.txt"), "new data file");
        Write(target, BogdyPackage.Exe, "old exe");
        Write(target, Path.Combine("data", "7952987A", "settings.ini"), "player's");
        Write(target, Path.Combine("mods", "readme.txt"), "player's");
        Write(target, BogdyPackage.GameFolderFile, "/games/g");

        Assert.Equal(2, BogdyPackage.Merge(package, target));   // the exe and the new data file
        Assert.Equal("new exe", File.ReadAllText(Path.Combine(target, BogdyPackage.Exe)));
        Assert.Equal("player's", File.ReadAllText(Path.Combine(target, "data", "7952987A", "settings.ini")));
        Assert.Equal("player's", File.ReadAllText(Path.Combine(target, "mods", "readme.txt")));
        Assert.Equal("new data file", File.ReadAllText(Path.Combine(target, "data", "new.txt")));
        Assert.Equal(0, BogdyPackage.Merge(package, target));   // nothing changed: nothing copied
    }

    private string Installed()
    {
        var root = Path.Combine(_dir, "VIctoryBogdy");
        Directory.CreateDirectory(root);
        File.WriteAllText(Path.Combine(root, BogdyPackage.Exe), "exe");
        return root;
    }

    private string Zip(params (string Name, string Text)[] entries)
    {
        var path = Path.Combine(_dir, Guid.NewGuid().ToString("N") + ".zip");
        using var zip = ZipFile.Open(path, ZipArchiveMode.Create);
        foreach (var (name, text) in entries)
        {
            using var w = new StreamWriter(zip.CreateEntry(name).Open());
            w.Write(text);
        }
        return path;
    }

    [Fact]
    public void AZipKeepsItsLayoutButNeverWritesData()
    {
        var root = Installed();
        var zip = Zip(("mods/trainer.dll", "t"), ("plugin.asi", "p"), ("data/7952987A/saves/save1", "x"));
        var written = BogdyMods.Install(zip, root);
        Assert.Equal(["mods/trainer.dll", "plugin.asi"], written);
        Assert.True(File.Exists(Path.Combine(root, "mods", "trainer.dll")));
        Assert.True(File.Exists(Path.Combine(root, "plugin.asi")));
        Assert.False(Directory.Exists(Path.Combine(root, "data")));
    }

    [Fact]
    public void LooseFilesArePlacedByKind()
    {
        var root = Installed();
        var asi = Path.Combine(_dir, "Thing.ASI");
        var dll = Path.Combine(_dir, "mod.dll");
        File.WriteAllText(asi, "a");
        File.WriteAllText(dll, "d");
        Assert.Equal(["Thing.ASI"], BogdyMods.Install(asi, root));
        Assert.Equal(["mods/mod.dll"], BogdyMods.Install(dll, root));
        Assert.True(File.Exists(Path.Combine(root, "mods", "mod.dll")));
        var txt = Path.Combine(_dir, "notes.txt");
        File.WriteAllText(txt, "n");
        Assert.Throws<IOException>(() => BogdyMods.Install(txt, root));
    }

    [Fact]
    public void AZipThatLeavesTheFolderIsRefused()
    {
        var root = Installed();
        var zip = Zip(("../escape.dll", "x"));
        Assert.Throws<IOException>(() => BogdyMods.Install(zip, root));
        Assert.False(File.Exists(Path.Combine(_dir, "escape.dll")));
    }

    [Fact]
    public void ModsNeedTheGameInstalled()
    {
        var dll = Path.Combine(_dir, "mod.dll");
        File.WriteAllText(dll, "d");
        Assert.Throws<IOException>(() => BogdyMods.Install(dll, Path.Combine(_dir, "empty")));
    }

    [Fact]
    public void UninstallRemovesOnlyThePackagesFiles()
    {
        var package = Path.Combine(_dir, "package");
        var root = Path.Combine(_dir, "VIctoryBogdy");
        void Write(string at, string rel)
        {
            var path = Path.Combine(at, rel);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, rel);
        }
        foreach (var rel in new[] { BogdyPackage.Exe, Path.Combine("linux", "play.sh"), Path.Combine("scripts", "a.ps1"), Path.Combine("data", "x.ini") })
            Write(package, rel);
        BogdyPackage.Merge(package, root);
        BogdyPackage.WriteManifest(package, root);
        File.WriteAllText(Path.Combine(root, BogdyPackage.VersionFile), "v2.5.0");
        // The player's and the start's own files: saves, mods, the Proton prefix, Bogdy's own launcher.
        Write(root, Path.Combine("data", "7952987A", "saves", "s1"));
        Write(root, Path.Combine("mods", "m.dll"));
        Write(root, Path.Combine("proton", "pfx", "system.reg"));
        Write(root, Path.Combine("launcher", "config.json"));
        Write(root, Path.Combine("scripts", "mine.ps1"));

        Assert.Equal(3, BogdyPackage.Uninstall(root));
        Assert.False(File.Exists(Path.Combine(root, BogdyPackage.Exe)));
        Assert.False(Directory.Exists(Path.Combine(root, "linux")));
        Assert.True(File.Exists(Path.Combine(root, "scripts", "mine.ps1")));
        Assert.True(File.Exists(Path.Combine(root, "data", "x.ini")));
        Assert.True(File.Exists(Path.Combine(root, "data", "7952987A", "saves", "s1")));
        Assert.True(File.Exists(Path.Combine(root, "mods", "m.dll")));
        Assert.True(File.Exists(Path.Combine(root, "proton", "pfx", "system.reg")));
        Assert.True(File.Exists(Path.Combine(root, "launcher", "config.json")));
        Assert.False(File.Exists(Path.Combine(root, BogdyPackage.VersionFile)));
        Assert.False(File.Exists(Path.Combine(root, BogdyPackage.ManifestFile)));
    }

    [Fact]
    public void AListThatLeavesTheFolderIsIgnored()
    {
        var root = Path.Combine(_dir, "VIctoryBogdy");
        Directory.CreateDirectory(root);
        var outside = Path.Combine(_dir, "keep.txt");
        File.WriteAllText(outside, "x");
        File.WriteAllLines(Path.Combine(root, BogdyPackage.ManifestFile), ["../keep.txt", outside]);
        Assert.Equal(0, BogdyPackage.Uninstall(root));
        Assert.True(File.Exists(outside));
    }
}
