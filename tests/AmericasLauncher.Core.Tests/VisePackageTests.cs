// SPDX-License-Identifier: GPL-2.0-only
using System.IO.Compression;
using System.Text;
using AmericasLauncher.Services;
using Xunit;

namespace AmericasLauncher.Core.Tests;

/// <summary>
/// A VISE package (Better ATMs 1.2.2: packages/atm_mod/vise.mod.json beside its own plugins/ and scripts/) installs as
/// one folder in the runner's packages/, never spread over the runner's shared plugins and scripts.
/// </summary>
public sealed class VisePackageTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("al-visepkg-").FullName;
    private const string Manifest = """{ "schema": "vise.mod.v1", "id": "atm_mod", "name": "Better ATMs", "version": "1.2.2", "entry": "scripts/main.luau", "plugins": ["plugins/atm-mod.asi"] }""";

    public void Dispose() => Directory.Delete(_root, recursive: true);

    private PortwatchRunner Runner(bool vise = true, bool packages = true)
    {
        File.WriteAllText(Path.Combine(_root, "vodka.exe"), "x");
        Directory.CreateDirectory(Path.Combine(_root, "mods"));
        if (vise)
        {
            File.WriteAllText(Path.Combine(_root, "vise.ini"), "x");
            File.WriteAllText(Path.Combine(_root, "vise_core.dll"), "x");
            File.WriteAllText(Path.Combine(_root, "vise-bundle.json"),
                $$"""{ "schema": "vise.bundle_manifest.v1", "version": "1.2.0", "features": [{{(packages ? "\"packages\"" : "")}}] }""");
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

    private static MemoryStream Zip(string manifest, params string[] names)
    {
        var zip = new MemoryStream();
        using (var archive = new ZipArchive(zip, ZipArchiveMode.Create, leaveOpen: true))
            foreach (var name in names)
                using (var s = archive.CreateEntry(name).Open())
                    s.Write(name.EndsWith("vise.mod.json") ? Encoding.UTF8.GetBytes(manifest)
                        : name.EndsWith(".asi") || name.EndsWith(".dll") ? Dll()
                        : name.EndsWith(".luau") ? "return {}"u8.ToArray() : "x"u8.ToArray());
        zip.Position = 0;
        return zip;
    }

    private static readonly string[] BetterAtms =
    [
        "packages/atm_mod/vise.mod.json", "packages/atm_mod/plugins/atm-mod.asi", "packages/atm_mod/scripts/main.luau",
        "packages/atm_mod/scripts/lib/atm_bank.luau", "packages/atm_mod/README.md", "packages/atm_mod/LICENSE",
    ];

    private List<string> Installed(PortwatchPackage package) =>
        package.Paths.Select(p => Path.GetRelativePath(_root, p).Replace('\\', '/')).Order().ToList();

    [Fact]
    public void Better_atms_installs_as_one_folder_in_packages()
    {
        var runner = Runner();
        using var zip = Zip(Manifest, BetterAtms);
        using var package = PortwatchPackage.Prepare(zip, "Better-ATMs-1-2-2.zip", runner, CancellationToken.None);

        Assert.Equal(new[]
        {
            "packages/atm_mod/LICENSE", "packages/atm_mod/plugins/atm-mod.asi", "packages/atm_mod/README.md",
            "packages/atm_mod/scripts/lib/atm_bank.luau", "packages/atm_mod/scripts/main.luau", "packages/atm_mod/vise.mod.json",
        }, Installed(package));
        package.Install(() => runner, CancellationToken.None);
        Assert.True(File.Exists(Path.Combine(_root, "packages/atm_mod/scripts/main.luau")));
        Assert.False(Directory.Exists(Path.Combine(_root, "scripts")));
        Assert.False(Directory.Exists(Path.Combine(_root, "plugins")));
    }

    [Fact]
    public void A_manifest_at_the_top_installs_under_its_id_without_the_creators_notes()
    {
        using var zip = Zip(Manifest, "vise.mod.json", "plugins/atm-mod.asi", "scripts/main.luau");
        using var package = PortwatchPackage.Prepare(zip, "atm.zip", Runner(), CancellationToken.None);
        Assert.Equal(new[] { "packages/atm_mod/plugins/atm-mod.asi", "packages/atm_mod/scripts/main.luau", "packages/atm_mod/vise.mod.json" },
            Installed(package));

        using var wrapped = Zip(Manifest, ["Better ATMs/INSTALL.txt", .. BetterAtms.Select(n => "Better ATMs/" + n)]);
        using var again = PortwatchPackage.Prepare(wrapped, "atm.zip", Runner(), CancellationToken.None);
        Assert.DoesNotContain(Installed(again), p => p.EndsWith("INSTALL.txt"));
    }

    [Fact]
    public void A_runner_without_vise_asks_for_it()
    {
        using var zip = Zip(Manifest, BetterAtms);
        Assert.Throws<ViseMissingException>(() => PortwatchPackage.Prepare(zip, "atm.zip", Runner(vise: false), CancellationToken.None));
    }

    [Fact]
    public void A_vise_without_package_support_is_told_to_update()
    {
        using var zip = Zip(Manifest, BetterAtms);
        var e = Assert.Throws<InvalidDataException>(() => PortwatchPackage.Prepare(zip, "atm.zip", Runner(packages: false), CancellationToken.None));
        Assert.Contains("Update VISE", e.Message);
    }

    [Theory]
    // Not a vise.mod.v1 manifest.
    [InlineData("""{ "schema": "vise.mod.v2", "id": "atm_mod" }""", "packages/atm_mod/vise.mod.json")]
    // An id that is no folder name.
    [InlineData("""{ "schema": "vise.mod.v1", "id": "../atm" }""", "packages/atm_mod/vise.mod.json")]
    // The folder in packages/ is another package's.
    [InlineData("""{ "schema": "vise.mod.v1", "id": "other" }""", "packages/atm_mod/vise.mod.json")]
    // A plugin the manifest names is not in the package.
    [InlineData("""{ "schema": "vise.mod.v1", "id": "atm_mod", "plugins": ["plugins/missing.asi"] }""", "packages/atm_mod/plugins/missing.asi")]
    public void A_broken_manifest_needs_the_creators_instructions(string manifest, string path)
    {
        using var zip = Zip(manifest, BetterAtms);
        var e = Assert.Throws<InvalidDataException>(() => PortwatchPackage.Prepare(zip, "atm.zip", Runner(), CancellationToken.None));
        Assert.EndsWith(path, e.Message);
    }

    [Fact]
    public void Mod_files_outside_the_package_still_stop_the_install()
    {
        using var zip = Zip(Manifest, [.. BetterAtms, "scripts/extra.luau"]);
        var e = Assert.Throws<InvalidDataException>(() => PortwatchPackage.Prepare(zip, "atm.zip", Runner(), CancellationToken.None));
        Assert.EndsWith("scripts/extra.luau", e.Message);
    }
}
