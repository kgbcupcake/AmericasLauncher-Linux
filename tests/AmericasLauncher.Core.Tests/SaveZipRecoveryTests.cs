// SPDX-License-Identifier: GPL-2.0-only
using System.IO.Compression;
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>
/// SaveZip.ReplaceSavesFolder never leaves the player without saves: a failure while the new folder is moved in puts the
/// old one back, and a failure of that too leaves the old one aside under the name the error gives. Temporary folders only.
/// </summary>
public sealed class SaveZipRecoveryTests : IDisposable
{
    private readonly string _dir = Directory.CreateTempSubdirectory("savezip-recovery-tests-").FullName;

    public void Dispose()
    {
        FolderSwap.AfterMovedAside.Value = null;
        try { Directory.Delete(_dir, recursive: true); } catch { /* temp folder */ }
    }

    private string Saves(params (string File, string Text)[] files)
    {
        var saves = Path.Combine(_dir, "data", "TITLE", "saves");
        Directory.CreateDirectory(saves);
        foreach (var (file, text) in files)
        {
            var path = Path.Combine(saves, file);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, text);
        }
        return saves;
    }

    private string Zip(params (string Name, string Text)[] entries)
    {
        var path = Path.Combine(_dir, Guid.NewGuid().ToString("N") + ".zip");
        using var zip = ZipFile.Open(path, ZipArchiveMode.Create);
        foreach (var (name, text) in entries)
        {
            using var writer = new StreamWriter(zip.CreateEntry(name).Open());
            writer.Write(text);
        }
        return path;
    }

    private static string[] Siblings(string saves) =>
        Directory.GetFileSystemEntries(Path.GetDirectoryName(saves)!).Select(Path.GetFileName).OrderBy(n => n).ToArray()!;

    [Fact]
    public void A_successful_restore_leaves_only_the_new_saves()
    {
        var saves = Saves(("old.sav", "old"), ("sub/keep.sav", "k"));

        SaveZip.ReplaceSavesFolder(Zip(("saves/slot1.sav", "new")), saves);

        Assert.Equal("new", File.ReadAllText(Path.Combine(saves, "slot1.sav")));
        Assert.False(File.Exists(Path.Combine(saves, "old.sav")));
        Assert.Equal(["saves"], Siblings(saves));
    }

    [Fact]
    public void A_missing_saves_folder_is_created()
    {
        var saves = Path.Combine(_dir, "data", "TITLE", "saves");
        Directory.CreateDirectory(Path.GetDirectoryName(saves)!);

        SaveZip.ReplaceSavesFolder(Zip(("saves/slot1.sav", "new")), saves);

        Assert.Equal("new", File.ReadAllText(Path.Combine(saves, "slot1.sav")));
        Assert.Equal(["saves"], Siblings(saves));
    }

    [Fact]
    public void When_the_new_saves_cannot_be_moved_in_the_old_ones_are_put_back()
    {
        var saves = Saves(("mine.sav", "mine"), ("sub/two.sav", "two"));
        // A file in use, a permission change, a full disk: the step after the old folder was moved aside fails.
        FolderSwap.AfterMovedAside.Value = _ => throw new IOException("simulated: the folder is in use");

        var error = Assert.Throws<IOException>(() => SaveZip.ReplaceSavesFolder(Zip(("saves/slot1.sav", "new")), saves));

        Assert.Equal("simulated: the folder is in use", error.Message);
        Assert.Equal("mine", File.ReadAllText(Path.Combine(saves, "mine.sav")));
        Assert.Equal("two", File.ReadAllText(Path.Combine(saves, "sub", "two.sav")));
        Assert.False(File.Exists(Path.Combine(saves, "slot1.sav")));
        Assert.Equal(["saves"], Siblings(saves));   // no staging or aside folder is left
    }

    [Fact]
    public void When_putting_the_old_saves_back_fails_they_stay_aside_and_the_error_says_where()
    {
        var saves = Saves(("mine.sav", "mine"), ("sub/two.sav", "two"));
        // Something takes the saves folder's place while it is free (the game writing a new saves file, say): the new
        // folder cannot be moved in, and the old one cannot be moved back either.
        FolderSwap.AfterMovedAside.Value = target => File.WriteAllText(target, "in the way");

        var error = Assert.Throws<IOException>(() => SaveZip.ReplaceSavesFolder(Zip(("saves/slot1.sav", "new")), saves));

        var aside = Directory.GetDirectories(Path.GetDirectoryName(saves)!, "saves.replacing.*").Single();
        Assert.Contains(aside, error.Message);
        Assert.Equal("mine", File.ReadAllText(Path.Combine(aside, "mine.sav")));
        Assert.Equal("two", File.ReadAllText(Path.Combine(aside, "sub", "two.sav")));
        Assert.Empty(Directory.GetDirectories(Path.GetDirectoryName(saves)!, "saves.new.*"));
    }

    [Fact]
    public void A_bad_zip_does_not_touch_the_current_saves()
    {
        var saves = Saves(("mine.sav", "mine"));
        var called = false;
        FolderSwap.AfterMovedAside.Value = _ => called = true;

        Assert.Throws<InvalidDataException>(() => SaveZip.ReplaceSavesFolder(Zip(("other/x.sav", "x")), saves));

        Assert.False(called);
        Assert.Equal("mine", File.ReadAllText(Path.Combine(saves, "mine.sav")));
        Assert.Equal(["saves"], Siblings(saves));
    }
}
