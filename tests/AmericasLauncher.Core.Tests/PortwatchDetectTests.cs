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
        new(id, name, repo, "github.com", category, [], "", "", "", "", 0, 0, DateTimeOffset.Now, []);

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

    [Fact]
    public void Unlisted_manual_mods_are_found_without_a_catalog_and_can_be_switched()
    {
        var manual = Path.Combine(Mods, "OStimGTA.asi");
        var disabled = PortwatchModSwitches.DisabledPath(manual);
        File.WriteAllText(manual, "x");
        File.WriteAllText(Path.Combine(Mods, "ViceHook.dll"), "x");

        var found = Assert.Single(PortwatchDetect.FindUnlisted(Runner, new HashSet<string>()));
        Assert.Equal("OStimGTA", found.Name);
        Assert.Equal(manual, Assert.Single(found.Files));

        PortwatchModSwitches.SetEnabled(found.Files, Runner, false);
        Assert.True(File.Exists(disabled));
        Assert.Equal(disabled, Assert.Single(Assert.Single(PortwatchDetect.FindUnlisted(Runner, new HashSet<string>())).Files));
        Assert.Empty(PortwatchDetect.FindUnlisted(Runner, new HashSet<string> { manual }));
    }

    [Fact]
    public void Unlisted_scan_does_not_repeat_catalog_or_recorded_files()
    {
        var listed = Path.Combine(Mods, "NativeFirstPerson.asi");
        var manual = Path.Combine(Mods, "OtherMod.dll");
        File.WriteAllText(listed, "x");
        File.WriteAllText(manual, "x");
        var claimed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var entry in PortwatchDetect.Find(Catalog, [Runner]))
            foreach (var file in entry.Files) claimed.Add(file);

        Assert.Equal("OtherMod", Assert.Single(PortwatchDetect.FindUnlisted(Runner, claimed)).Name);
    }

    [Fact]
    public void Separate_installer_folder_is_scanned_without_claiming_it_is_the_runner_folder()
    {
        var external = Path.Combine(_root, "AppData", "Local", "VODKA", "mods");
        Directory.CreateDirectory(external);
        var file = Path.Combine(external, "OStimGTA.asi");
        File.WriteAllText(file, "x");

        Assert.Empty(PortwatchDetect.FindUnlisted(Runner, new HashSet<string>()));
        var found = Assert.Single(PortwatchDetect.FindUnlistedInModsFolder(external, new HashSet<string>()));
        Assert.Equal("OStimGTA", found.Name);
        Assert.Equal(file, Assert.Single(found.Files));
    }

    [Fact]
    public void Removing_a_manual_mod_deletes_only_its_detected_loader_file()
    {
        var file = Path.Combine(Mods, "OStimGTA.asi");
        var data = Path.Combine(Mods, "OStimGTA");
        File.WriteAllText(file, "x");
        Directory.CreateDirectory(data);
        File.WriteAllText(Path.Combine(data, "settings.json"), "{}");
        var found = Assert.Single(PortwatchDetect.FindUnlisted(Runner, new HashSet<string>()));

        Assert.Empty(PortwatchDetect.Remove(new PortwatchFound("local:OStimGTA", Runner.Build, Runner.Name, found.Files)));
        Assert.False(File.Exists(file));
        Assert.True(File.Exists(Path.Combine(data, "settings.json")));
    }
}
