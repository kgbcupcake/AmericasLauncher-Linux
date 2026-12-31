// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>
/// Mods that are only a folder (Brian's Marina's mods/BriansMarina/stream, sound replacements in mods/audio, VISE packages)
/// are listed on the Installed page, unless the folder belongs to a mod already listed.
/// </summary>
public sealed class PortwatchFolderModsTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("al-foldermods-").FullName;
    public void Dispose() => Directory.Delete(_root, recursive: true);

    private string Put(string relative)
    {
        var path = Path.Combine(_root, relative.Replace('/', Path.DirectorySeparatorChar));
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, "x");
        return path;
    }

    private PortwatchRunner Runner()
    {
        Put("vodka.exe");
        return new PortwatchRunner("vodka", "VODKA", Path.Combine(_root, "vodka.exe"), Path.Combine(_root, "mods"));
    }

    [Fact]
    public void Folder_mods_and_packages_are_found_but_not_folders_of_listed_mods()
    {
        var runner = Runner();
        Put("mods/BriansMarina/stream/phone/app.zmt");
        Put("mods/audio/sfx/core.weapons");
        Put("mods/homestead.dll");
        Put("mods/Homestead/listings.tsv");                 // Homestead's own folder: listed by its dll
        var recorded = Put("mods/catalog/buildings/a.png");  // VC Network's, in an install record
        Put("mods/catalog/buildings/b.png");
        Put("packages/my-package/vise.mod.json");
        Directory.CreateDirectory(Path.Combine(_root, "mods", "empty"));

        var claimed = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { Path.Combine(_root, "mods", "homestead.dll"), recorded };
        var found = PortwatchDetect.FindFolders(runner, claimed, ["Homestead"]);

        Assert.Equal(new[] { "BriansMarina", "audio", "my-package" }.Order(), found.Select(f => f.Mod.Name).Order());
        Assert.True(found.Single(f => f.Mod.Name == "my-package").Package);
        Assert.Single(found.Single(f => f.Mod.Name == "BriansMarina").Mod.Files);
    }

    [Fact]
    public void Removing_a_folder_mod_takes_its_empty_folders_but_not_the_mods_folder()
    {
        var runner = Runner();
        var file = Put("mods/BriansMarina/stream/phone/app.zmt");
        Put("mods/Other.asi");
        File.Delete(file);
        PortwatchDetect.RemoveEmptyFolders([file], runner);
        Assert.False(Directory.Exists(Path.Combine(_root, "mods", "BriansMarina")));
        Assert.True(Directory.Exists(Path.Combine(_root, "mods")));
    }
}
