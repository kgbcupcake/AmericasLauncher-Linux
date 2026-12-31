// SPDX-License-Identifier: GPL-2.0-only
using System.IO.Compression;
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>
/// A mod that brings its creator's installer and files only that installer can use (Real Car Logos 2.3: logos.pak, built
/// into patches from the player's own game files): the launcher offers to run the installer instead of stopping.
/// </summary>
public sealed class CreatorSetupTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("al-creator-setup-").FullName;

    public void Dispose() => Directory.Delete(_root, recursive: true);

    private static MemoryStream Zip(params string[] names)
    {
        var bytes = new MemoryStream();
        using (var zip = new ZipArchive(bytes, ZipArchiveMode.Create, leaveOpen: true))
            foreach (var name in names)
                using (var writer = new StreamWriter(zip.CreateEntry(name).Open())) writer.Write("MZ " + name);
        bytes.Position = 0;
        return bytes;
    }

    /// <summary>Real Car Logos 2.3's release, file for file.</summary>
    private static readonly string[] CarLogos =
    [
        "Vrais-Logos-Voitures-2.3/carswap.dll", "Vrais-Logos-Voitures-2.3/logos.pak", "Vrais-Logos-Voitures-2.3/logos-installer.exe",
        "Vrais-Logos-Voitures-2.3/Install.bat", "Vrais-Logos-Voitures-2.3/Uninstall.bat",
        "Vrais-Logos-Voitures-2.3/README.txt", "Vrais-Logos-Voitures-2.3/CREDITS.txt",
    ];

    private PortwatchRunner Runner()
    {
        var bin = Path.Combine(_root, "vodka");
        Directory.CreateDirectory(Path.Combine(bin, "mods"));
        File.WriteAllText(Path.Combine(bin, "vodka.exe"), "MZ");
        return new PortwatchRunner("vodka", "VODKA", Path.Combine(bin, "vodka.exe"), Path.Combine(bin, "mods"));
    }

    [Fact]
    public void The_installer_is_the_program_at_the_top_or_the_one_named_so()
    {
        Assert.Equal("Vrais-Logos-Voitures-2.3/logos-installer.exe", CreatorSetup.Installer(CarLogos));
        Assert.Equal("Setup.exe", CreatorSetup.Installer(["Setup.exe", "tool.exe", "mods/x.dll"]));
        Assert.Null(CreatorSetup.Installer(["a.exe", "b.exe"]));                         // which one?
        Assert.Null(CreatorSetup.Installer(["plugins/Mod/converter/esconvert.exe"]));    // a mod's own helper, deep inside
        Assert.Null(CreatorSetup.Installer(["unins000.exe"]));
        Assert.Null(CreatorSetup.Installer(["mods/x.dll"]));
    }

    [Fact]
    public void A_mod_that_needs_its_installer_says_so_and_names_it()
    {
        using var zip = Zip(CarLogos);
        var error = Assert.Throws<InvalidDataException>(() => PortwatchPackage.Prepare(zip, "Vrais-Logos-Voitures-2.3.zip", Runner(), CancellationToken.None));
        Assert.Equal("Vrais-Logos-Voitures-2.3/logos-installer.exe", CreatorSetup.InstallerOf(error));
        Assert.Contains("logos-installer.exe", error.Message);
    }

    [Fact]
    public void A_package_without_an_installer_still_needs_a_custom_setup()
    {
        using var zip = Zip("Folder/logos.pak", "Folder/carswap.dll");
        var error = Assert.Throws<InvalidDataException>(() => PortwatchPackage.Prepare(zip, "x.zip", Runner(), CancellationToken.None));
        Assert.Null(CreatorSetup.InstallerOf(error));
        Assert.Contains("custom setup", error.Message);
    }

    [Fact]
    public void The_release_is_unpacked_whole_and_its_installer_found()
    {
        using var zip = Zip(CarLogos);
        var folder = Path.Combine(_root, "setup");
        var exe = CreatorSetup.Unpack(zip, "Vrais-Logos-Voitures-2.3/logos-installer.exe", folder, CancellationToken.None);
        Assert.Equal(Path.Combine(folder, "Vrais-Logos-Voitures-2.3", "logos-installer.exe"), exe);
        Assert.True(File.Exists(Path.Combine(folder, "Vrais-Logos-Voitures-2.3", "logos.pak")));
        Assert.True(File.Exists(Path.Combine(folder, "Vrais-Logos-Voitures-2.3", "Uninstall.bat")));
    }

    [Theory]
    [InlineData("../escape.exe")]
    [InlineData("a/../../escape.exe")]
    [InlineData("C:/Windows/x.exe")]
    public void A_name_that_leaves_the_folder_is_refused(string name)
    {
        using var zip = Zip("Mod/setup.exe", name);
        Assert.Throws<InvalidDataException>(() =>
            CreatorSetup.Unpack(zip, "Mod/setup.exe", Path.Combine(_root, "unsafe"), CancellationToken.None));
        Assert.False(File.Exists(Path.Combine(_root, "escape.exe")));
    }
}
