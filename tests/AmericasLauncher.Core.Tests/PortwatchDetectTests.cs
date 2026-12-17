// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>A Portwatch mod shows as installed from the files in the runner, however it was installed.</summary>
public sealed class PortwatchDetectTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("al-pwdetect-").FullName;
    private string Bin => Path.Combine(_root, "runner");
    private string Mods => Path.Combine(_root, "runner", "mods");
    private PortwatchRunner Runner => new("vodka", "VODKA", Path.Combine(Bin, "runner.exe"), Mods);

    public PortwatchDetectTests()
    {
        Directory.CreateDirectory(Mods);
        Directory.CreateDirectory(Path.Combine(Bin, "plugins"));
        Directory.CreateDirectory(Path.Combine(Bin, "scripts"));
        File.WriteAllText(Path.Combine(Bin, "runner.exe"), "x");
    }

    public void Dispose() => Directory.Delete(_root, recursive: true);

    private static PortwatchMod Mod(string id, string name, string repo, string category = "fun") =>
        new(id, name, repo, "github.com", category, [], "", "", 0, 0, DateTimeOffset.Now, []);

    private static readonly PortwatchMod[] Catalog =
    [
        Mod("fp", "Native First Person", "0xAuro/NativeFirstPerson"),
        Mod("peds", "Vice Peds", "FrosttysBots/VicePeds"),
        Mod("ez", "EZ Kerosene", "HexAbyss/ez-kerosene"),
        Mod("skate", "vise-skate", "xdyujx/vise-skate"),
        Mod("launcher", "Lyox Launcher", "LyoxYT/lyox-launcher", "launchers"),
    ];

    [Fact]
    public void Files_named_after_a_mod_or_its_repository_are_found_wherever_mods_load_from()
    {
        File.WriteAllText(Path.Combine(Mods, "NativeFirstPerson.asi"), "x");      // repository name
        File.WriteAllText(Path.Combine(Mods, "vice_peds.dll"), "x");              // mod name, other punctuation
        File.WriteAllText(Path.Combine(Bin, "scripts", "vise-skate.luau"), "x");
        File.WriteAllText(Path.Combine(Mods, "NativeFirstPerson.log"), "x");      // not a mod file

        var found = PortwatchDetect.Find(Catalog, [Runner]);

        Assert.Equal(new[] { "fp", "peds", "skate" }, found.Select(f => f.ModId).Order().ToArray());
        Assert.All(found, f => Assert.Equal("VODKA", f.RunnerName));
        Assert.Equal(Path.Combine(Mods, "NativeFirstPerson.asi"), Assert.Single(found.Single(f => f.ModId == "fp").Files));
    }

    [Fact]
    public void A_file_that_only_shares_part_of_a_name_is_not_a_match()
    {
        File.WriteAllText(Path.Combine(Mods, "Kerosene.asi"), "x");   // Kerosene itself, not EZ Kerosene
        File.WriteAllText(Path.Combine(Mods, "ViceHook.dll"), "x");
        File.WriteAllText(Path.Combine(Mods, "LyoxLauncher.dll"), "x"); // launchers are not mods

        Assert.Empty(PortwatchDetect.Find(Catalog, [Runner]));
    }

    [Fact]
    public void Files_the_install_record_has_are_not_counted_again_and_removal_deletes_the_found_files()
    {
        var recorded = Path.Combine(Mods, "NativeFirstPerson.asi");
        var other = Path.Combine(Mods, "VicePeds.dll");
        File.WriteAllText(recorded, "x");
        File.WriteAllText(other, "x");

        var found = Assert.Single(PortwatchDetect.Find(Catalog, [Runner], new HashSet<string> { recorded }));
        Assert.Equal("peds", found.ModId);

        Assert.Empty(PortwatchDetect.Remove(found));
        Assert.False(File.Exists(other));
        Assert.True(File.Exists(recorded));
    }
}
