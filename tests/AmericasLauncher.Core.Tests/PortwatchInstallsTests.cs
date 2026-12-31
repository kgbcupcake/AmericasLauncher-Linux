// SPDX-License-Identifier: GPL-2.0-only
using System.IO.Compression;
using System.Text;
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>A Portwatch install is recorded with its files, shows as installed, and can be removed again.</summary>
public sealed class PortwatchInstallsTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("al-portwatch-").FullName;
    private string Bin => Path.Combine(_root, "runner");
    private string Record => Path.Combine(_root, "portwatch-installs.json");

    public PortwatchInstallsTests()
    {
        // A runner with VISE and its Luau plugin, so a script installs into scripts\.
        Directory.CreateDirectory(Path.Combine(Bin, "plugins"));
        File.WriteAllText(Path.Combine(Bin, "runner.exe"), "x");
        File.WriteAllText(Path.Combine(Bin, "vise.ini"), "x");
        File.WriteAllText(Path.Combine(Bin, "vise_core.dll"), "x");
        File.WriteAllText(Path.Combine(Bin, "plugins", "vise-luau.asi"), "x");
    }

    public void Dispose() => Directory.Delete(_root, recursive: true);

    private PortwatchInstall InstallZip(params (string Name, string Text)[] files)
    {
        var runner = new PortwatchRunner("vodka", "VODKA", Path.Combine(Bin, "runner.exe"), null);
        using var zip = new MemoryStream();
        using (var archive = new ZipArchive(zip, ZipArchiveMode.Create, leaveOpen: true))
            foreach (var (name, text) in files)
                using (var w = new StreamWriter(archive.CreateEntry(name).Open(), new UTF8Encoding(false)))
                    w.Write(text);
        zip.Position = 0;
        using var package = PortwatchPackage.Prepare(zip, "mod.zip", runner, CancellationToken.None);
        var folders = package.Install(() => runner, CancellationToken.None);
        var install = new PortwatchInstall("demo", "Demo", runner.Build, runner.Name, "v1", DateTimeOffset.Now, package.Files.ToList(), folders.ToList());
        PortwatchInstalls.Add(install, Record);
        return install;
    }

    [Fact]
    public void An_install_is_recorded_and_removal_deletes_its_files_and_the_folder_it_made()
    {
        var install = InstallZip(("scripts/demo.luau", "print('hi')"));
        var script = Path.Combine(Bin, "scripts", "demo.luau");

        Assert.True(File.Exists(script));
        var loaded = Assert.Single(PortwatchInstalls.Load(Record));
        Assert.Equal(script, Assert.Single(loaded.Files).Path);
        Assert.Contains(Path.Combine(Bin, "scripts"), loaded.Folders);

        Assert.Empty(PortwatchInstalls.Remove(loaded, Record));
        Assert.False(File.Exists(script));
        Assert.False(Directory.Exists(Path.Combine(Bin, "scripts")));
        Assert.Empty(PortwatchInstalls.Load(Record));
        Assert.True(File.Exists(Path.Combine(Bin, "runner.exe")));
    }

    [Fact]
    public void A_file_changed_since_the_install_is_kept_and_its_folder_stays()
    {
        var install = InstallZip(("scripts/a.luau", "print('a')"), ("scripts/b.luau", "print('b')"));
        var changed = Path.Combine(Bin, "scripts", "b.luau");
        File.WriteAllText(changed, "print('edited by the player')");

        var kept = PortwatchInstalls.Remove(install, Record);

        Assert.Equal(new[] { changed }, kept);
        Assert.False(File.Exists(Path.Combine(Bin, "scripts", "a.luau")));
        Assert.True(File.Exists(changed));
        Assert.Empty(PortwatchInstalls.Load(Record));
    }

    [Fact]
    public void An_install_whose_files_were_all_deleted_by_hand_is_forgotten()
    {
        var install = InstallZip(("scripts/demo.luau", "print('hi')"));
        File.Delete(Path.Combine(Bin, "scripts", "demo.luau"));

        Assert.Empty(PortwatchInstalls.Load(Record));
    }

    [Fact]
    public void A_pack_with_its_files_in_a_payload_folder_installs_them_and_leaves_its_installer_out()
    {
        var install = InstallZip(
            ("FruitBowl/install-fruitbowl.ps1", "Copy-Item ..."),
            ("FruitBowl/README.md", "# FruitBowl"),
            ("FruitBowl/portwatch.json", "{}"),
            ("FruitBowl/vodka-bridge/phone_companion.rs", "fn main() {}"),
            ("FruitBowl/payload/scripts/fruitbowl.luau", "print('fruit')"),
            ("FruitBowl/payload/scripts/fruitbowl_icons/ammu_icon.png", "png"));

        Assert.Equal(
            new[] { Path.Combine(Bin, "scripts", "fruitbowl.luau"), Path.Combine(Bin, "scripts", "fruitbowl_icons", "ammu_icon.png") }.Order(),
            install.Files.Select(f => f.Path).Order());
        Assert.False(Directory.Exists(Path.Combine(Bin, "FruitBowl")));
        Assert.False(File.Exists(Path.Combine(Bin, "scripts", "install-fruitbowl.ps1")));
    }

    [Fact]
    public void The_payload_folder_is_the_one_holding_every_code_file()
    {
        Assert.Equal("FruitBowl/payload/", PortwatchPackage.PayloadRoot(["FruitBowl/payload/plugins/a.asi", "FruitBowl/payload/scripts/b.luau", "FruitBowl/README.md"]));
        Assert.Null(PortwatchPackage.PayloadRoot(["plugins/a.asi", "scripts/b.luau"]));                     // already at the top
        Assert.Null(PortwatchPackage.PayloadRoot(["Pack/payload/plugins/a.asi", "Pack/tools/helper.dll"]));  // code outside it
        Assert.Null(PortwatchPackage.PayloadRoot(["Pack/README.md"]));
    }

    [Fact]
    public void A_release_installed_over_found_files_replaces_the_code_and_keeps_the_settings()
    {
        // A mod the launcher did not install (by hand, or bundled with another mod): its files are already there.
        var runner = new PortwatchRunner("vodka", "VODKA", Path.Combine(Bin, "runner.exe"), null);
        var script = Path.Combine(Bin, "scripts", "demo.luau");
        var settings = Path.Combine(Bin, "scripts", "demo.json");
        Directory.CreateDirectory(Path.GetDirectoryName(script)!);
        File.WriteAllText(script, "old code");
        File.WriteAllText(settings, "{\"mine\":true}");

        using var zip = new MemoryStream();
        using (var archive = new ZipArchive(zip, ZipArchiveMode.Create, leaveOpen: true))
            foreach (var (name, text) in new[] { ("scripts/demo.luau", "new code"), ("scripts/demo.json", "{}") })
                using (var w = new StreamWriter(archive.CreateEntry(name).Open(), new UTF8Encoding(false)))
                    w.Write(text);
        zip.Position = 0;
        // What the browser passes for found files: their original contents are unknown ("").
        var found = new Dictionary<string, string> { [script] = "", [settings] = "" };
        using var package = PortwatchPackage.Prepare(zip, "mod.zip", runner, CancellationToken.None, found);
        package.Install(() => runner, CancellationToken.None);

        Assert.Equal("new code", File.ReadAllText(script));
        Assert.Equal("{\"mine\":true}", File.ReadAllText(settings));
        Assert.Contains(settings, package.Kept);
    }
}
