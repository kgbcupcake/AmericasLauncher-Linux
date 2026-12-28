// SPDX-License-Identifier: GPL-2.0-only
using System.IO.Compression;
using AmericasLauncher.Services;
using Xunit;

namespace AmericasLauncher.Core.Tests;

/// <summary>
/// A mod zip with the creator's own install scripts beside its files (VICEHUSTLING 1.6.0: Install.bat, Uninstall.bat,
/// START HERE.txt and tools\install.ps1 with tools\ViseLoader.dll): the mod's files install, the scripts are left out.
/// </summary>
public sealed class PortwatchInstallerScriptTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("al-pwscript-").FullName;
    private static readonly byte[] X = "x"u8.ToArray();

    public void Dispose() => Directory.Delete(_root, recursive: true);

    private PortwatchRunner Runner()
    {
        File.WriteAllText(Path.Combine(_root, "vodka.exe"), "x");
        foreach (var name in new[] { "vise.ini", "vise_core.dll", "plugins/vise-luau.asi", "mods/ViceHook.dll" })
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.Combine(_root, name))!);
            File.WriteAllText(Path.Combine(_root, name), "x");
        }
        return new PortwatchRunner("vodka", "VODKA", Path.Combine(_root, "vodka.exe"), Path.Combine(_root, "mods"));
    }

    /// <summary>The smallest x64 DLL the package check accepts: DOS and PE headers, one section.</summary>
    private static byte[] Dll()
    {
        var b = new byte[0x400];
        b[0] = (byte)'M'; b[1] = (byte)'Z';
        BitConverter.GetBytes(0x40).CopyTo(b, 0x3C);                 // e_lfanew
        "PE\0\0"u8.ToArray().CopyTo(b, 0x40);
        BitConverter.GetBytes((ushort)0x8664).CopyTo(b, 0x44);       // AMD64
        BitConverter.GetBytes((ushort)1).CopyTo(b, 0x46);            // one section
        BitConverter.GetBytes((ushort)0xF0).CopyTo(b, 0x54);         // optional header size
        BitConverter.GetBytes((ushort)0x2022).CopyTo(b, 0x56);       // DLL, executable, large address aware
        BitConverter.GetBytes((ushort)0x20B).CopyTo(b, 0x58);        // PE32+
        BitConverter.GetBytes(0x200).CopyTo(b, 0x58 + 32);           // section alignment
        BitConverter.GetBytes(0x200).CopyTo(b, 0x58 + 36);           // file alignment
        BitConverter.GetBytes(16).CopyTo(b, 0x58 + 108);             // data directories
        var section = 0x58 + 0xF0;
        ".text"u8.ToArray().CopyTo(b, section);
        BitConverter.GetBytes(0x200).CopyTo(b, section + 16);        // raw size
        BitConverter.GetBytes(0x200).CopyTo(b, section + 20);        // raw pointer
        return b;
    }

    private static MemoryStream Zip(params string[] names)
    {
        var zip = new MemoryStream();
        using (var archive = new ZipArchive(zip, ZipArchiveMode.Create, leaveOpen: true))
            foreach (var name in names)
                using (var s = archive.CreateEntry(name).Open()) s.Write(Path.GetExtension(name) is ".asi" or ".dll" ? Dll() : X);
        zip.Position = 0;
        return zip;
    }

    [Fact]
    public void The_mod_installs_without_the_creators_install_scripts()
    {
        const string P = "VICEHUSTLING-1.6.0/";
        using var zip = Zip(
            P + "CHANGELOG.txt", P + "Install.bat", P + "LICENSE.txt", P + "README.txt", P + "START HERE.txt", P + "Uninstall.bat",
            P + "bin/plugins/drug-inv.asi",
            P + "bin/scripts/drug_dealer.luau", P + "bin/scripts/drug_icon_cook.png", P + "bin/scripts/drug_ring.wav",
            P + "bin/scripts/drug_sounds/call.wav", P + "bin/scripts/lib/drug_turf.luau",
            P + "docs/DETAILS.txt",
            P + "source/README-SOURCE.txt", P + "source/loader/ViseLoader.c", P + "source/plugin/build.bat", P + "source/plugin/gen_inputs.py",
            P + "tools/ViseLoader.dll", P + "tools/ViseLoader.source.c", P + "tools/install.ps1");

        using var package = PortwatchPackage.Prepare(zip, "VICEHUSTLING-1.6.0.zip", Runner(), CancellationToken.None);

        var installed = package.Paths.Select(p => Path.GetRelativePath(_root, p).Replace('\\', '/')).Order().ToList();
        Assert.Equal(new[]
        {
            "plugins/drug-inv.asi",
            "scripts/drug_dealer.luau", "scripts/drug_icon_cook.png", "scripts/drug_ring.wav",
            "scripts/drug_sounds/call.wav", "scripts/lib/drug_turf.luau",
        }, installed);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Marina_native_package_installs_with_optional_legacy_vise_icon(bool vise)
    {
        var runner = Runner();
        if (!vise)
        {
            File.Delete(Path.Combine(_root, "vise.ini"));
            File.Delete(Path.Combine(_root, "vise_core.dll"));
        }
        using var zip = Zip("mods/BriansMarina.dll", "mods/BriansMarina/nmvi_app_personal_vessel.png",
            "scripts/nmvi_app_personal_vessel.png");
        using var package = PortwatchPackage.Prepare(zip, "Marina.zip", runner, CancellationToken.None);
        package.Install(() => runner, CancellationToken.None);

        Assert.True(File.Exists(Path.Combine(_root, "mods/BriansMarina.dll")));
        Assert.True(File.Exists(Path.Combine(_root, "mods/BriansMarina/nmvi_app_personal_vessel.png")));
        Assert.Equal(vise, File.Exists(Path.Combine(_root, "scripts/nmvi_app_personal_vessel.png")));
    }

    [Theory]
    [InlineData("mods/Other.dll", "mods/BriansMarina/nmvi_app_personal_vessel.png", "scripts/nmvi_app_personal_vessel.png")]
    [InlineData("mods/BriansMarina.dll", "mods/BriansMarina/other.png", "scripts/nmvi_app_personal_vessel.png")]
    [InlineData("mods/BriansMarina.dll", "mods/BriansMarina/nmvi_app_personal_vessel.png", "scripts/other.png")]
    public void Unrelated_script_assets_still_require_an_entry_point(string plugin, string primary, string legacy)
    {
        using var zip = Zip(plugin, primary, legacy);
        Assert.Throws<InvalidDataException>(() => PortwatchPackage.Prepare(zip, "mod.zip", Runner(), CancellationToken.None));
    }

    [Fact]
    public void Vice_living_bank_link_source_is_left_for_the_creators_installer()
    {
        using var zip = Zip("Install.cmd", "README.md", "mods/ViceLiving.asi", "mods/ViceLiving/homes.txt",
            "plugins/ViceLivingLink.asi", "phone-apps/install.py", "link/leonida_account_link.luau", "link/LICENSE-VISE");

        using var package = PortwatchPackage.Prepare(zip, "ViceLiving.zip", Runner(), CancellationToken.None);

        Assert.True(package.NeedsCreatorFollowup);
        Assert.Equal(new[] { "mods/ViceLiving.asi", "mods/ViceLiving/homes.txt", "plugins/ViceLivingLink.asi" },
            package.Paths.Select(p => Path.GetRelativePath(_root, p).Replace('\\', '/')).Order());
    }

    [Fact]
    public void An_unknown_archive_with_a_link_script_still_requires_review()
    {
        using var zip = Zip("mods/Other.asi", "plugins/OtherLink.asi", "phone-apps/install.py", "link/leonida_account_link.luau");
        Assert.Throws<InvalidDataException>(() => PortwatchPackage.Prepare(zip, "Other.zip", Runner(), CancellationToken.None));
    }

    [Fact]
    public void A_script_inside_the_mods_own_folders_is_left_out()
    {
        // The creator's scripts are left out wherever they are (5d5bb53): the mod installs, the script never does.
        var installed = Installed("M.zip", "M/bin/plugins/M.asi", "M/bin/scripts/setup.ps1");
        Assert.DoesNotContain(installed, p => p.EndsWith(".ps1", StringComparison.OrdinalIgnoreCase));
        Assert.Contains(installed, p => p.EndsWith("M.asi", StringComparison.OrdinalIgnoreCase));
    }

    private List<string> Installed(string zipName, params string[] names)
    {
        using var zip = Zip(names);
        using var package = PortwatchPackage.Prepare(zip, zipName, Runner(), CancellationToken.None);
        return package.Paths.Select(p => Path.GetRelativePath(_root, p).Replace('\\', '/')).Order().ToList();
    }

    [Fact]
    public void Notes_inside_the_mods_folder_are_left_out()
    {
        // Leonida Map Tracker 1.25: a licence note (.md) among its data.
        const string P = "Leonida-Map-Tracker-1.25/";
        var installed = Installed("Leonida-Map-Tracker-1.25.zip",
            P + "CHANGELOG.md", P + "LICENSE", P + "README.md", P + "TRADUIRE.md", P + "licenses/GPL-3.0.txt",
            P + "mods/LeonidaNativeMap.asi", P + "mods/LeonidaMap/data/game_items.LICENSE.md", P + "mods/LeonidaMap/data/game_items.txt",
            P + "mods/LeonidaMap/data/mapgenie.json", P + "mods/LeonidaMap/icons/neon_atlas.png");
        Assert.Equal(new[] { "mods/LeonidaMap/data/game_items.txt", "mods/LeonidaMap/data/mapgenie.json", "mods/LeonidaMap/icons/neon_atlas.png", "mods/LeonidaNativeMap.asi" }, installed);
    }

    [Fact]
    public void A_mods_binary_data_goes_with_it()
    {
        // HeavyWeight 0.27.3: faces.bin beside its Kerosene add-on's settings; CREDITS.txt and LICENCES.txt at the top.
        var installed = Installed("HeavyWeight-0.27.3.zip",
            "mods/HeavyWeight.asi", "mods/Kerosene/addons/heavy-weight/faces.bin", "mods/Kerosene/addons/heavy-weight/garments.ini",
            "README.txt", "LICENSE.txt", "CREDITS.txt", "LICENCES.txt");
        Assert.Equal(new[] { "mods/HeavyWeight.asi", "mods/Kerosene/addons/heavy-weight/faces.bin", "mods/Kerosene/addons/heavy-weight/garments.ini" }, installed);
    }

    [Fact]
    public void A_vise_scripts_data_folder_and_voice_lines_go_with_it()
    {
        // Taxi Leonida 1.7.0: scripts/.data for its saved settings, .opus voice lines, voices.tsv at the top.
        var installed = Installed("Taxi-Leonida-v1.7.0.zip",
            "scripts/taxi-leonida-service.luau", "scripts/.data/taxi-leonida-service.json", "scripts/taxi_us/roger_arrival2.opus",
            "LICENSE", "README.md", "voices.tsv", "VISE-LICENSE.txt");
        Assert.Equal(new[] { "scripts/.data/taxi-leonida-service.json", "scripts/taxi_us/roger_arrival2.opus", "scripts/taxi-leonida-service.luau" }, installed);
    }

    [Fact]
    public void A_plugins_settings_in_the_mods_folder_go_with_it()
    {
        // ViceDealerships 1.0: plugins/ViceDealerships.asi reads mods/ViceDealerships_stands.ini; INSTALL.bat at the top.
        var installed = Installed("ViceDealerships-v1-0.zip",
            "files\\mods\\ViceDealerships_stands.ini", "files\\plugins\\ViceDealerships.asi", "INSTALL.bat", "README.txt");
        Assert.Equal(new[] { "mods/ViceDealerships_stands.ini", "plugins/ViceDealerships.asi" }, installed);
    }

    private static MemoryStream Dealerships(string readme)
    {
        var zip = new MemoryStream();
        using (var archive = new ZipArchive(zip, ZipArchiveMode.Create, leaveOpen: true))
        {
            using (var s = archive.CreateEntry("files\\plugins\\ViceDealerships.asi").Open()) s.Write(Dll());
            using (var s = archive.CreateEntry("files\\mods\\ViceDealerships_stands.ini").Open()) s.Write(X);
            using (var w = new StreamWriter(archive.CreateEntry("README.txt").Open())) w.Write(readme);
        }
        zip.Position = 0;
        return zip;
    }

    private const string AsksForOverlay = "REQUIREMENTS\r\n- VISE - VI Script Extender (v0.7.1+, enable_overlay = true)\r\n";

    [Fact]
    public void A_mod_that_needs_the_vise_overlay_switches_it_on()
    {
        var runner = Runner();
        var ini = Path.Combine(_root, "vise.ini");
        File.WriteAllText(ini, "[vise]\r\ntick_hz = 60\r\nenable_overlay = false ; off for frame gen\r\nlog_level = info\r\n");
        using var zip = Dealerships(AsksForOverlay);
        using var package = PortwatchPackage.Prepare(zip, "ViceDealerships-v1-0.zip", runner, CancellationToken.None);

        Assert.True(package.EnablesViseOverlay);
        Assert.Equal("[vise]\r\ntick_hz = 60\r\nenable_overlay = false ; off for frame gen\r\nlog_level = info\r\n", File.ReadAllText(ini));   // not before the install
        package.Install(() => runner, CancellationToken.None);

        Assert.Equal("[vise]\r\ntick_hz = 60\r\nenable_overlay = true ; off for frame gen\r\nlog_level = info\r\n", File.ReadAllText(ini));
        Assert.False(package.OverlayNotEnabled);
        Assert.Single(Directory.GetFiles(_root, "vise.ini*"));
    }

    [Fact]
    public void The_overlay_setting_is_left_alone_when_it_is_already_on_or_not_asked_for()
    {
        var runner = Runner();
        var ini = Path.Combine(_root, "vise.ini");
        File.WriteAllText(ini, "[vise]\nlog_level = info\n");   // on by default
        using (var zip = Dealerships(AsksForOverlay))
        using (var package = PortwatchPackage.Prepare(zip, "a.zip", runner, CancellationToken.None))
            Assert.False(package.EnablesViseOverlay);

        File.WriteAllText(ini, "[vise]\nenable_overlay = false\n");
        using (var zip = Dealerships("Buy cars at dealerships."))
        using (var package = PortwatchPackage.Prepare(zip, "b.zip", runner, CancellationToken.None))
        {
            Assert.False(package.EnablesViseOverlay);
            package.Install(() => runner, CancellationToken.None);
        }
        Assert.Equal("[vise]\nenable_overlay = false\n", File.ReadAllText(ini));
    }

    [Fact]
    public void Settings_of_no_plugin_in_the_mods_folder_are_still_refused()
    {
        using var zip = Zip("plugins/ViceDealerships.asi", "mods/OtherMod.ini");
        Assert.Throws<InvalidDataException>(() => PortwatchPackage.Prepare(zip, "x.zip", Runner(), CancellationToken.None));
    }

    [Fact]
    public void Other_hidden_folders_are_still_refused()
    {
        using var zip = Zip("scripts/a.luau", "scripts/.git/config");
        Assert.ThrowsAny<Exception>(() => PortwatchPackage.Prepare(zip, "a.zip", Runner(), CancellationToken.None));
    }
}
