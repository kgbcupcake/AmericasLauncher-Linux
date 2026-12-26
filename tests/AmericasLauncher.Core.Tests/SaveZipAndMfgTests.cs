// SPDX-License-Identifier: GPL-2.0-only
using System.IO.Compression;
using System.Text.Json;
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>Save page Auto Save (save zips, Export/Import) and the Mods page's MFG Unlocker, ported from upstream v2.5.0.</summary>
public sealed class SaveZipAndMfgTests : IDisposable
{
    private readonly string _dir = Directory.CreateTempSubdirectory("savezip-tests-").FullName;

    public void Dispose()
    {
        try { Directory.Delete(_dir, recursive: true); } catch { /* temp folder */ }
    }

    private string Saves(string name, params (string File, string Text)[] files)
    {
        var saves = Path.Combine(_dir, name, "saves");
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
            var entry = zip.CreateEntry(name);
            if (name.EndsWith('/')) continue;
            using var writer = new StreamWriter(entry.Open());
            writer.Write(text);
        }
        return path;
    }

    [Fact]
    public void Download_urls_have_the_file_name_percent_encoded()
    {
        Assert.Equal("https://raw.githubusercontent.com/o/r/main/saves/100%2525%20save.zip",
            SaveZip.DownloadUrl("100%25 save.zip", "https://raw.githubusercontent.com/o/r/main/saves/100%25 save.zip"));
        Assert.Equal("https://x.test/a/my%20save.zip?token=1", SaveZip.DownloadUrl("my save.zip", "https://x.test/a/my save.zip?token=1"));
        Assert.Equal("nonsense", SaveZip.DownloadUrl("a.zip", "nonsense"));
    }

    [Fact]
    public void An_export_round_trips_through_install()
    {
        var source = Saves("source", ("slot1.sav", "one"), ("sub/slot2.sav", "two"));
        var zip = Path.Combine(_dir, "saves.Darner.zip");
        SaveZip.Write(source, zip);
        using (var archive = ZipFile.OpenRead(zip))
            Assert.All(archive.Entries, e => Assert.StartsWith("saves/", e.FullName));

        var target = Saves("target", ("old.sav", "old"));
        SaveZip.ReplaceSavesFolder(zip, target);
        Assert.Equal("one", File.ReadAllText(Path.Combine(target, "slot1.sav")));
        Assert.Equal("two", File.ReadAllText(Path.Combine(target, "sub", "slot2.sav")));
        Assert.False(File.Exists(Path.Combine(target, "old.sav")));
        Assert.False(Directory.Exists(target + ".new"));
    }

    [Fact]
    public void An_empty_saves_folder_is_not_exported()
    {
        var empty = Saves("empty");
        Assert.Throws<InvalidDataException>(() => SaveZip.Write(empty, Path.Combine(_dir, "x.zip")));
        Assert.False(File.Exists(Path.Combine(_dir, "x.zip")));
    }

    [Fact]
    public void A_bad_zip_leaves_the_current_saves_as_they_were()
    {
        var target = Saves("keep", ("mine.sav", "mine"));
        Assert.Throws<InvalidDataException>(() => SaveZip.ReplaceSavesFolder(Zip(("other/file.sav", "x")), target));
        Assert.Throws<InvalidDataException>(() => SaveZip.ReplaceSavesFolder(Zip(("saves/../../evil.sav", "x")), target));
        Assert.Equal("mine", File.ReadAllText(Path.Combine(target, "mine.sav")));
        Assert.False(Directory.Exists(target + ".new"));
    }

    [Fact]
    public void A_zip_made_on_Windows_with_backslashes_installs()
    {
        var target = Saves("win");
        SaveZip.ReplaceSavesFolder(Zip(("saves\\sub\\a.sav", "a")), target);
        Assert.Equal("a", File.ReadAllText(Path.Combine(target, "sub", "a.sav")));
    }

    [Fact]
    public void The_backup_is_a_full_copy()
    {
        var saves = Saves("backup", ("a.sav", "a"), ("d/b.sav", "b"));
        var backup = Path.Combine(Path.GetDirectoryName(saves)!, "saves.old");
        SaveZip.CopyBackup(saves, backup);
        Assert.Equal("b", File.ReadAllText(Path.Combine(backup, "d", "b.sav")));
        Assert.False(Directory.Exists(backup + ".tmp"));
    }

    [Fact]
    public void Local_saves_are_listed_by_name_and_exports_never_overwrite()
    {
        var root = Path.Combine(_dir, "local");
        Directory.CreateDirectory(root);
        File.WriteAllText(SaveZip.LocalPath(root, "Darner.01.12.2026-10.00"), "");
        File.WriteAllText(Path.Combine(root, "saves..zip"), "");
        File.WriteAllText(Path.Combine(root, "other.zip"), "");
        Assert.Equal(["Darner.01.12.2026-10.00"], SaveZip.LocalSaves(root).Select(s => s.Name));
        Assert.Equal(SaveZip.LocalPath(root, "Darner.01.12.2026-10.00-2"), SaveZip.FreeExportPath(root, "Darner.01.12.2026-10.00"));
        Assert.Equal(SaveZip.LocalPath(root, "VIctory.x"), SaveZip.FreeExportPath(root, "VIctory.x"));
    }

    [Theory]
    [InlineData("My save", true)]
    [InlineData("100% done", true)]
    [InlineData("a/b", false)]
    [InlineData("a:b", false)]
    [InlineData("what?", false)]
    [InlineData("..", false)]
    [InlineData("  ", false)]
    public void Import_names_must_work_as_a_file_name_on_Windows_too(string name, bool valid) =>
        Assert.Equal(valid, SaveZip.IsValidName(name));

    private static JsonElement Json(string json)
    {
        using var doc = JsonDocument.Parse(json);
        return doc.RootElement.Clone();
    }

    [Fact]
    public void Mfg_takes_the_MFGUnlocker_zip_of_a_release()
    {
        var release = Json("""{"tag_name":"v1.3","assets":[{"name":"source.zip","browser_download_url":"https://x/source.zip"},{"name":"MFGUnlocker-v1.3.zip","browser_download_url":"https://x/MFGUnlocker-v1.3.zip"}]}""");
        Assert.Equal(("v1.3", "https://x/MFGUnlocker-v1.3.zip"), MfgUnlocker.ReadRelease(release));
        Assert.Equal(("v1", ""), MfgUnlocker.ReadRelease(Json("""{"tag_name":"v1","assets":[]}""")));

        var list = MfgUnlocker.ReadReleases(Json("[" + release.GetRawText() + """,{"tag_name":"v1.2","assets":[]},{"tag_name":"v1.1","draft":true,"assets":[{"name":"MFGUnlocker.zip","browser_download_url":"https://x/d.zip"}]}]"""));
        Assert.Equal(["v1.3"], list.Select(r => r.Tag));
        Assert.Empty(MfgUnlocker.ReadReleases(Json("""{"message":"rate limited"}""")));
    }

    [Fact]
    public void Mfg_finds_the_dll_at_any_depth()
    {
        var dll = Path.Combine(_dir, "out.dll");
        MfgUnlocker.ExtractDll(Zip(("MFGUnlocker/readme.txt", "r"), ("MFGUnlocker/x64/MFGUnlocker.dll", "dll")), dll);
        Assert.Equal("dll", File.ReadAllText(dll));
        Assert.Throws<InvalidDataException>(() => MfgUnlocker.ExtractDll(Zip(("readme.txt", "r")), dll));
    }
}
