// SPDX-License-Identifier: GPL-2.0-only
using System.IO.Compression;
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>
/// ReleaseDownload.UnpackInto with wrapped and unwrapped release zips, files and folders at the payload's top, and the
/// player's files carried over from the old copy. Everything happens in a temporary folder.
/// </summary>
public sealed class ReleaseDownloadUnpackTests : IDisposable
{
    private readonly string _dir = Directory.CreateTempSubdirectory("release-unpack-tests-").FullName;

    public void Dispose()
    {
        try { Directory.Delete(_dir, recursive: true); } catch { /* temp folder */ }
    }

    private string Zip(params (string Name, string Text)[] entries)
    {
        var path = Path.Combine(_dir, Guid.NewGuid().ToString("N") + ".zip");
        using var zip = ZipFile.Open(path, ZipArchiveMode.Create);
        foreach (var (name, text) in entries)
        {
            var entry = zip.CreateEntry(name);
            if (name.EndsWith('/')) continue;
            using var writer = new StreamWriter(entry.Open());
            writer.Write(text);
        }
        return path;
    }

    private string Root(params (string File, string Text)[] files)
    {
        var root = Path.Combine(_dir, "install", "runner");
        Directory.CreateDirectory(root);
        foreach (var (file, text) in files)
        {
            var path = Path.Combine(root, file);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, text);
        }
        return root;
    }

    private static string Read(string root, string relative) => File.ReadAllText(Path.Combine(root, relative));

    /// <summary>No sibling folders (root.new.*, root.old.*) are left once the install finished or failed.</summary>
    private static void AssertNoLeftovers(string root)
    {
        var parent = Path.GetDirectoryName(root)!;
        var name = Path.GetFileName(root);
        Assert.Equal([name], Directory.GetFileSystemEntries(parent).Select(Path.GetFileName));
    }

    // The two isRoot rules the launcher uses: RunnerService (a zip that holds only one folder is unpacked one level down)
    // and VI:MP (the folder with vimp.exe).
    private static bool NotSingleFolder(string dir) => !(Directory.GetFileSystemEntries(dir) is [var only] && Directory.Exists(only));
    private static bool HasExe(string dir) => File.Exists(Path.Combine(dir, "game.exe"));

    [Fact]
    public void An_unwrapped_zip_installs_its_files_and_folders()
    {
        var root = Path.Combine(_dir, "install", "runner");
        Directory.CreateDirectory(Path.GetDirectoryName(root)!);
        var zip = Zip(("game.exe", "exe"), ("readme.txt", "hi"), ("data/a.bin", "a"));

        ReleaseDownload.UnpackInto(zip, root, NotSingleFolder, "not found");

        Assert.Equal("exe", Read(root, "game.exe"));
        Assert.Equal("hi", Read(root, "readme.txt"));
        Assert.Equal("a", Read(root, "data/a.bin"));
        AssertNoLeftovers(root);
    }

    [Fact]
    public void A_wrapped_zip_with_files_at_its_top_is_unpacked_one_level_down()
    {
        var root = Root(("old.txt", "old"));
        var zip = Zip(("Larp/game.exe", "exe"), ("Larp/settings.ini", "new"), ("Larp/data/a.bin", "a"), ("Larp/empty/", ""));

        ReleaseDownload.UnpackInto(zip, root, NotSingleFolder, "not found");

        Assert.Equal("exe", Read(root, "game.exe"));
        Assert.Equal("new", Read(root, "settings.ini"));
        Assert.Equal("a", Read(root, "data/a.bin"));
        Assert.True(Directory.Exists(Path.Combine(root, "empty")));
        Assert.False(Directory.Exists(Path.Combine(root, "Larp")));
        Assert.False(File.Exists(Path.Combine(root, "old.txt")));   // not asked to be kept
        AssertNoLeftovers(root);
    }

    [Fact]
    public void A_wrapped_zip_whose_folder_holds_an_entry_of_its_own_name_installs()
    {
        var root = Path.Combine(_dir, "install", "runner");
        Directory.CreateDirectory(Path.GetDirectoryName(root)!);
        var zip = Zip(("Larp/game.exe", "exe"), ("Larp/Larp/inner.txt", "inner"));

        ReleaseDownload.UnpackInto(zip, root, NotSingleFolder, "not found");

        Assert.Equal("exe", Read(root, "game.exe"));
        Assert.Equal("inner", Read(root, "Larp/inner.txt"));
        AssertNoLeftovers(root);
    }

    [Fact]
    public void A_payload_folder_beside_other_top_entries_wins_over_a_clash()
    {
        var root = Path.Combine(_dir, "install", "vimp");
        Directory.CreateDirectory(Path.GetDirectoryName(root)!);
        // A mixed layout: a readme at the top and the program one folder down, which has a readme of its own.
        var zip = Zip(("README.txt", "outer"), ("LICENSE", "gpl"), ("vimp-1.2/game.exe", "exe"), ("vimp-1.2/README.txt", "inner"));

        ReleaseDownload.UnpackInto(zip, root, HasExe, "no exe");

        Assert.Equal("exe", Read(root, "game.exe"));
        Assert.Equal("inner", Read(root, "README.txt"));
        Assert.Equal("gpl", Read(root, "LICENSE"));
        Assert.False(Directory.Exists(Path.Combine(root, "vimp-1.2")));
        AssertNoLeftovers(root);
    }

    [Fact]
    public void Old_top_level_files_and_folders_are_kept_when_the_zip_lacks_them()
    {
        var root = Root(("game.exe", "old exe"), ("settings.ini", "mine"), ("saves/slot1.sav", "slot"), ("shared.cfg", "old"));
        var zip = Zip(("Larp/game.exe", "new exe"), ("Larp/shared.cfg", "new"));

        ReleaseDownload.UnpackInto(zip, root, NotSingleFolder, "not found",
            keepFromOld: name => !name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase));

        Assert.Equal("new exe", Read(root, "game.exe"));        // programs come only from the release
        Assert.Equal("mine", Read(root, "settings.ini"));       // a file is carried over
        Assert.Equal("slot", Read(root, "saves/slot1.sav"));    // a folder is carried over
        Assert.Equal("new", Read(root, "shared.cfg"));          // the release's copy wins over the old one
        AssertNoLeftovers(root);
    }

    [Fact]
    public void In_a_folder_the_release_also_has_the_players_files_are_kept()
    {
        // Tequila: native\render.pack and native\tequila.exe are made from the player's game beside the release's native\.
        var root = Root(("tequila.exe", "old"), ("native/tequila-native.exe", "old native"), ("native/render.pack", "baked"),
            ("native/tequila.exe", "made here"), ("native/cache/a.bin", "cache"), ("scripts/my_mod.luau", "mine"),
            ("scripts/get-runtimes.ps1", "old script"));
        var zip = Zip(("tequila.exe", "new"), ("native/tequila-native.exe", "new native"), ("scripts/get-runtimes.ps1", "new script"));

        ReleaseDownload.UnpackInto(zip, root, NotSingleFolder, "not found",
            keepFromOld: name => !name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase));

        Assert.Equal("new", Read(root, "tequila.exe"));
        Assert.Equal("new native", Read(root, "native/tequila-native.exe"));   // the release's own file wins
        Assert.Equal("baked", Read(root, "native/render.pack"));
        Assert.Equal("made here", Read(root, "native/tequila.exe"));           // the filter is for the top only
        Assert.Equal("cache", Read(root, "native/cache/a.bin"));               // a folder inside is kept whole
        Assert.Equal("mine", Read(root, "scripts/my_mod.luau"));
        Assert.Equal("new script", Read(root, "scripts/get-runtimes.ps1"));
        AssertNoLeftovers(root);
    }

    [Fact]
    [System.Runtime.Versioning.UnsupportedOSPlatform("windows")]
    public void A_linked_folder_is_not_merged_into()
    {
        if (OperatingSystem.IsWindows()) return;
        var elsewhere = Path.Combine(_dir, "elsewhere");
        Directory.CreateDirectory(elsewhere);
        File.WriteAllText(Path.Combine(elsewhere, "theirs.txt"), "not ours");
        var root = Root(("game.exe", "old"));
        Directory.CreateSymbolicLink(Path.Combine(root, "data"), elsewhere);
        var zip = Zip(("game.exe", "new"), ("data/x.txt", "x"));

        ReleaseDownload.UnpackInto(zip, root, NotSingleFolder, "not found", keepFromOld: _ => true);

        Assert.True(File.Exists(Path.Combine(elsewhere, "theirs.txt")));   // nothing was moved out of the link's folder
        Assert.False(File.Exists(Path.Combine(root, "data", "theirs.txt")));
    }

    [Fact]
    public void A_zip_without_the_program_leaves_the_old_copy_and_the_players_files()
    {
        var root = Root(("game.exe", "old exe"), ("settings.ini", "mine"), ("saves/slot1.sav", "slot"));
        var zip = Zip(("docs/readme.txt", "hi"), ("other/x.txt", "x"));

        var error = Assert.Throws<InvalidOperationException>(() =>
            ReleaseDownload.UnpackInto(zip, root, HasExe, "no exe", keepFromOld: _ => true));

        Assert.Equal("no exe", error.Message);
        Assert.Equal("old exe", Read(root, "game.exe"));
        Assert.Equal("mine", Read(root, "settings.ini"));
        Assert.Equal("slot", Read(root, "saves/slot1.sav"));
        AssertNoLeftovers(root);
    }

    [Fact]
    public void A_broken_zip_leaves_the_old_copy_as_it_was()
    {
        var root = Root(("game.exe", "old exe"), ("settings.ini", "mine"));
        var zip = Path.Combine(_dir, "broken.zip");
        File.WriteAllText(zip, "this is not a zip");

        Assert.ThrowsAny<InvalidDataException>(() =>
            ReleaseDownload.UnpackInto(zip, root, NotSingleFolder, "not found", keepFromOld: _ => true));

        Assert.Equal("old exe", Read(root, "game.exe"));
        Assert.Equal("mine", Read(root, "settings.ini"));
        AssertNoLeftovers(root);
    }

    [Fact]
    [System.Runtime.Versioning.UnsupportedOSPlatform("windows")]
    public void When_the_swap_fails_carried_files_and_folders_go_back_to_the_old_copy()
    {
        // Unix only: the install folder's parent is made read-only after unpacking, so the old copy cannot be moved
        // aside. Moving the player's files to the new copy and back still works (it needs the two folders, not the parent).
        if (OperatingSystem.IsWindows() || Environment.UserName == "root") return;
        var root = Root(("game.exe", "old exe"), ("settings.ini", "mine"), ("saves/slot1.sav", "slot"), ("native/render.pack", "baked"));
        var parent = Path.GetDirectoryName(root)!;
        var zip = Zip(("game.exe", "new exe"), ("native/tool.exe", "tool"));
        var mode = File.GetUnixFileMode(parent);
        try
        {
            Assert.ThrowsAny<Exception>(() => ReleaseDownload.UnpackInto(zip, root, dir =>
            {
                File.SetUnixFileMode(parent, UnixFileMode.UserRead | UnixFileMode.UserExecute);
                return true;
            }, "not found", keepFromOld: name => name != "game.exe"));
        }
        finally
        {
            File.SetUnixFileMode(parent, mode);
        }

        Assert.Equal("old exe", Read(root, "game.exe"));
        Assert.Equal("mine", Read(root, "settings.ini"));
        Assert.Equal("slot", Read(root, "saves/slot1.sav"));
        Assert.Equal("baked", Read(root, "native/render.pack"));   // a file kept from inside a folder goes back too
    }
}
