// SPDX-License-Identifier: GPL-2.0-only
using System.IO.Compression;
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>CNF / VODKA updates: unpacked beside the folder first, moved in file by file, finished after an interruption.</summary>
public sealed class CnfInstallZipTests : IDisposable
{
    private readonly string _dir = Directory.CreateTempSubdirectory("cnf-install-tests-").FullName;
    private string Target => Path.Combine(_dir, "CNF-Vodka");

    public void Dispose()
    {
        try { Directory.Delete(_dir, recursive: true); } catch { /* temp folder */ }
    }

    private string MakeZip(params (string Name, string Text)[] entries)
    {
        var path = Path.Combine(_dir, Guid.NewGuid().ToString("N") + ".zip");
        using (var zip = ZipFile.Open(path, ZipArchiveMode.Create))
            foreach (var (name, text) in entries)
            {
                var entry = zip.CreateEntry(name);
                if (name.EndsWith('/')) continue;
                using var writer = new StreamWriter(entry.Open());
                writer.Write(text);
            }
        return path;
    }

    private void Live(string relative, string text)
    {
        var path = Path.Combine(Target, relative);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, text);
    }

    private string Read(string relative) => File.ReadAllText(Path.Combine(Target, relative));

    [Fact]
    public void An_update_replaces_the_program_and_keeps_the_players_files()
    {
        Live("vodka.exe", "old");
        Live("data/saves/slot1.sav", "my save");
        Live("game-dir.txt", "Z:\\games\\vi");

        var moved = CnfService.InstallZip(MakeZip(("vodka.exe", "new"), ("data/saves/slot1.sav", "empty"), ("shaders/a.dxil", "a"), ("empty/", "")), Target);

        Assert.Equal(2, moved);
        Assert.Equal("new", Read("vodka.exe"));
        Assert.Equal("my save", Read("data/saves/slot1.sav"));
        Assert.Equal("Z:\\games\\vi", Read("game-dir.txt"));
        Assert.Equal("a", Read("shaders/a.dxil"));
        Assert.True(Directory.Exists(Path.Combine(Target, "empty")));
        Assert.False(Directory.Exists(CnfService.UpdateStagingFolder(Target)));
        Assert.False(Directory.Exists(CnfService.UpdateBackupFolder(Target)));
    }

    [Fact]
    public void A_broken_zip_changes_nothing()
    {
        Live("vodka.exe", "old");
        var zip = Path.Combine(_dir, "broken.zip");
        File.WriteAllBytes(zip, [0x50, 0x4b, 0x03, 0x04, 1, 2, 3]);

        Assert.ThrowsAny<Exception>(() => CnfService.InstallZip(zip, Target));

        Assert.Equal("old", Read("vodka.exe"));
        Assert.False(Directory.Exists(CnfService.UpdateStagingFolder(Target)));
    }

    [Fact]
    public void A_zip_with_an_unsafe_path_changes_nothing()
    {
        Live("vodka.exe", "old");

        Assert.Throws<InvalidDataException>(() => CnfService.InstallZip(MakeZip(("vodka.exe", "new"), ("../outside.txt", "x")), Target));

        Assert.Equal("old", Read("vodka.exe"));
        Assert.False(File.Exists(Path.Combine(_dir, "outside.txt")));
    }

    [Fact]
    public void Files_spelled_in_another_case_replace_the_ones_there()
    {
        if (OperatingSystem.IsWindows()) return;
        Live("bin/larp.exe", "old");

        CnfService.InstallZip(MakeZip(("Bin/LARP.exe", "new")), Target);

        Assert.Equal("new", Read("bin/larp.exe"));
        Assert.Single(Directory.GetDirectories(Target));
        Assert.Single(Directory.GetFiles(Path.Combine(Target, "bin")));
    }

    [Fact]
    public void An_update_stopped_while_moving_is_finished_next_time()
    {
        // The state a stopped update leaves: a.dll already moved in (its old copy aside), vodka.exe set aside but the new
        // one not moved yet, b.dll not touched.
        Live("a.dll", "new a");
        Live("b.dll", "old b");
        Live("data/saves/slot1.sav", "my save");
        var staging = CnfService.UpdateStagingFolder(Target);
        var backup = CnfService.UpdateBackupFolder(Target);
        Directory.CreateDirectory(Path.Combine(staging, "data", "saves"));
        File.WriteAllText(Path.Combine(staging, "vodka.exe"), "new exe");
        File.WriteAllText(Path.Combine(staging, "b.dll"), "new b");
        File.WriteAllText(Path.Combine(staging, "data", "saves", "slot1.sav"), "empty");
        File.WriteAllText(Path.Combine(staging, ".al-update-ready"), "");
        Directory.CreateDirectory(backup);
        File.WriteAllText(Path.Combine(backup, "a.dll"), "old a");
        File.WriteAllText(Path.Combine(backup, "vodka.exe"), "old exe");

        Assert.True(CnfService.FinishInterruptedUpdate(Target));

        Assert.Equal("new exe", Read("vodka.exe"));
        Assert.Equal("new a", Read("a.dll"));
        Assert.Equal("new b", Read("b.dll"));
        Assert.Equal("my save", Read("data/saves/slot1.sav"));
        Assert.False(File.Exists(Path.Combine(Target, ".al-update-ready")));
        Assert.False(Directory.Exists(staging));
        Assert.False(Directory.Exists(backup));
    }

    [Fact]
    public void An_update_stopped_while_unpacking_is_dropped()
    {
        Live("vodka.exe", "old");
        var staging = CnfService.UpdateStagingFolder(Target);
        Directory.CreateDirectory(staging);
        File.WriteAllText(Path.Combine(staging, "vodka.exe"), "half");

        Assert.False(CnfService.FinishInterruptedUpdate(Target));

        Assert.Equal("old", Read("vodka.exe"));
        Assert.False(Directory.Exists(staging));
    }

    [Fact]
    public void The_next_install_finishes_a_stopped_update_before_its_own()
    {
        Live("vodka.exe", "old");
        var staging = CnfService.UpdateStagingFolder(Target);
        Directory.CreateDirectory(staging);
        File.WriteAllText(Path.Combine(staging, "only-in-v1.dll"), "v1");
        File.WriteAllText(Path.Combine(staging, ".al-update-ready"), "");

        CnfService.InstallZip(MakeZip(("vodka.exe", "v2")), Target);

        Assert.Equal("v2", Read("vodka.exe"));
        Assert.Equal("v1", Read("only-in-v1.dll"));
        Assert.False(Directory.Exists(staging));
    }
}
