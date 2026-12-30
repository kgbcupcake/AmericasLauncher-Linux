// SPDX-License-Identifier: GPL-2.0-only
using System.IO.Compression;
using System.Text;
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>
/// A lone .asi on a runner with both VISE and ViceHook (VODKA with VISE beside vodka.exe and ViceHook in mods): a VISE
/// plugin goes to plugins, a ViceHook script and a standalone .asi to mods, as the file itself says.
/// </summary>
public sealed class AsiLoaderTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("al-asi-").FullName;

    public void Dispose() => Directory.Delete(_root, recursive: true);

    /// <summary>An x64 DLL with one section at RVA 0x1000 holding an export of <paramref name="export"/> or an import of <paramref name="import"/>.</summary>
    internal static byte[] Dll(string? export = null, string? import = null)
    {
        var b = new byte[0x400];
        void U16(int at, int v) => BitConverter.GetBytes((ushort)v).CopyTo(b, at);
        void U32(int at, int v) => BitConverter.GetBytes(v).CopyTo(b, at);
        b[0] = (byte)'M'; b[1] = (byte)'Z';
        U32(0x3C, 0x40);
        "PE\0\0"u8.ToArray().CopyTo(b, 0x40);
        U16(0x44, 0x8664); U16(0x46, 1); U16(0x54, 0xF0); U16(0x56, 0x2022);
        const int opt = 0x58;
        U16(opt, 0x20B);
        U32(opt + 32, 0x1000); U32(opt + 36, 0x200);           // section and file alignment
        U32(opt + 56, 0x2000); U32(opt + 60, 0x200);           // image and headers size
        U32(opt + 108, 16);                                    // data directories
        const int section = opt + 0xF0;
        ".text"u8.ToArray().CopyTo(b, section);
        U32(section + 8, 0x200); U32(section + 12, 0x1000);    // virtual size and address
        U32(section + 16, 0x200); U32(section + 20, 0x200);    // raw size and pointer
        const int raw = 0x200, rva = 0x1000;                   // file offset and RVA of the section's start
        if (export != null)
        {
            U32(opt + 112, rva); U32(opt + 116, 0x40);         // export directory
            U32(raw + 24, 1);                                  // NumberOfNames
            U32(raw + 32, rva + 0x40);                         // AddressOfNames
            U32(raw + 0x40, rva + 0x50);                       // the one name
            Encoding.ASCII.GetBytes(export).CopyTo(b, raw + 0x50);
        }
        if (import != null)
        {
            U32(opt + 120, rva + 0x100); U32(opt + 124, 40);   // import directory: one descriptor and the end
            U32(raw + 0x100 + 12, rva + 0x180);                // its DLL name
            Encoding.ASCII.GetBytes(import).CopyTo(b, raw + 0x180);
        }
        return b;
    }

    [Fact]
    public void The_loader_is_read_from_the_file()
    {
        Assert.Equal(AsiLoaderKind.Vise, AsiLoader.Detect(new MemoryStream(Dll(export: "vise_plugin_init"))));
        Assert.Equal(AsiLoaderKind.ViceHook, AsiLoader.Detect(new MemoryStream(Dll(import: "ViceHook.dll"))));
        Assert.Equal(AsiLoaderKind.Standalone, AsiLoader.Detect(new MemoryStream(Dll(import: "KERNEL32.dll"))));
        Assert.Equal(AsiLoaderKind.Standalone, AsiLoader.Detect(new MemoryStream("not a dll"u8.ToArray())));
    }

    private string _runnerDir = "";

    private PortwatchRunner Runner(bool vise, bool viceHook)
    {
        // Each runner in its own folder, so one test can compare runners.
        _runnerDir = Directory.CreateDirectory(Path.Combine(_root, Path.GetRandomFileName())).FullName;
        var root = _runnerDir;
        File.WriteAllText(Path.Combine(root, "vodka.exe"), "x");
        var files = new List<string>();
        if (vise) files.AddRange(["vise.ini", "vise_core.dll", "plugins/vise-luau.asi"]);
        if (viceHook) files.Add("mods/ViceHook.dll");
        Directory.CreateDirectory(Path.Combine(root, "mods"));
        foreach (var name in files)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.Combine(root, name))!);
            File.WriteAllText(Path.Combine(root, name), "x");
        }
        return new PortwatchRunner("vodka", "VODKA", Path.Combine(root, "vodka.exe"), Path.Combine(root, "mods"));
    }

    private string Placed(PortwatchRunner runner, byte[] asi, string name = "mod.asi")
    {
        using var file = new MemoryStream(asi);
        using var package = PortwatchPackage.Prepare(file, name, runner, CancellationToken.None);
        return Path.GetRelativePath(_runnerDir, Assert.Single(package.Paths)).Replace('\\', '/');
    }

    [Fact]
    public void With_both_loaders_each_asi_goes_where_its_loader_looks()
    {
        var runner = Runner(vise: true, viceHook: true);
        Assert.Equal("plugins/show-me-the-logos.asi", Placed(runner, Dll(export: "vise_plugin_init"), "show-me-the-logos.asi"));
        Assert.Equal("mods/ViceNativeELS.asi", Placed(runner, Dll(import: "ViceHook.dll"), "ViceNativeELS.asi"));
        Assert.Equal("mods/vi_radio.asi", Placed(runner, Dll(import: "KERNEL32.dll"), "vi_radio.asi"));
    }

    [Fact]
    public void A_mod_for_a_loader_the_runner_lacks_says_so()
    {
        Assert.Throws<ViseMissingException>(() => Placed(Runner(vise: false, viceHook: true), Dll(export: "vise_plugin_init")));
        var ex = Assert.Throws<InvalidDataException>(() => Placed(Runner(vise: true, viceHook: false), Dll(import: "ViceHook.dll")));
        Assert.Contains("ViceHook", ex.Message);
    }

    [Fact]
    public void A_lone_asi_in_a_zip_is_read_too()
    {
        var runner = Runner(vise: true, viceHook: true);
        var zip = new MemoryStream();
        using (var archive = new ZipArchive(zip, ZipArchiveMode.Create, leaveOpen: true))
        {
            using (var s = archive.CreateEntry("show-me-the-logos.asi").Open()) s.Write(Dll(export: "vise_plugin_init"));
            using (var s = archive.CreateEntry("README.md").Open()) s.Write("x"u8);
        }
        zip.Position = 0;
        using var package = PortwatchPackage.Prepare(zip, "Logos-1.0.zip", runner, CancellationToken.None);
        Assert.Equal("plugins/show-me-the-logos.asi", Path.GetRelativePath(_runnerDir, Assert.Single(package.Paths)).Replace('\\', '/'));
    }
    [Fact]
    public void A_lone_asi_in_a_wrapper_folder_installs()
    {
        // GoreVI+BrutalFistfights-FeedbackPatch.zip: the plugin, its settings and a readme in one folder.
        var runner = Runner(vise: true, viceHook: true);
        var zip = new MemoryStream();
        using (var archive = new ZipArchive(zip, ZipArchiveMode.Create, leaveOpen: true))
        {
            using (var s = archive.CreateEntry("GoreVI+BrutalFistfights-FeedbackPatch/BrutalFistfightsVI.asi").Open()) s.Write(Dll(import: "KERNEL32.dll"));
            using (var s = archive.CreateEntry("GoreVI+BrutalFistfights-FeedbackPatch/BrutalFistfightsVI.ini").Open()) s.Write("[x]"u8);
            using (var s = archive.CreateEntry("GoreVI+BrutalFistfights-FeedbackPatch/README.txt").Open()) s.Write("x"u8);
        }
        zip.Position = 0;
        var path = Environment.GetEnvironmentVariable("GORE_VI_ZIP");
        using var file = path != null ? File.OpenRead(path) : (Stream)zip;
        using var package = PortwatchPackage.Prepare(file, "GoreVI+BrutalFistfights-FeedbackPatch.zip", runner, CancellationToken.None);
        var placed = package.Paths.Select(p => Path.GetRelativePath(_runnerDir, p).Replace('\\', '/')).Order().ToList();
        if (path == null) Assert.Equal(["mods/BrutalFistfightsVI.asi", "mods/BrutalFistfightsVI.ini"], placed);
        else Assert.Equal(4, placed.Count);
    }

    [Fact]
    public void A_loose_ini_goes_beside_its_plugin()
    {
        // NativeQuit-v0.1.2.zip: NativeQuit.asi and NativeQuit.ini at the top of the zip.
        var runner = Runner(vise: true, viceHook: true);
        var zip = new MemoryStream();
        using (var archive = new ZipArchive(zip, ZipArchiveMode.Create, leaveOpen: true))
        {
            using (var s = archive.CreateEntry("NativeQuit.ini").Open()) s.Write("[NativeQuit]"u8);
            using (var s = archive.CreateEntry("NativeQuit.asi").Open()) s.Write(Dll(export: "vise_plugin_init"));
        }
        zip.Position = 0;
        using var package = PortwatchPackage.Prepare(zip, "NativeQuit-v0.1.2.zip", runner, CancellationToken.None);
        Assert.Equal(["plugins/NativeQuit.asi", "plugins/NativeQuit.ini"],
            package.Paths.Select(p => Path.GetRelativePath(_runnerDir, p).Replace('\\', '/')).Order());
        package.Install(() => runner, CancellationToken.None);
        Assert.True(File.Exists(Path.Combine(_runnerDir, "plugins", "NativeQuit.ini")));
    }

    [Fact]
    public void A_loose_ini_with_no_plugin_of_its_own_goes_where_all_the_plugins_go()
    {
        var runner = Runner(vise: true, viceHook: true);
        var zip = new MemoryStream();
        using (var archive = new ZipArchive(zip, ZipArchiveMode.Create, leaveOpen: true))
        {
            using (var s = archive.CreateEntry("other.ini").Open()) s.Write("x"u8);
            using (var s = archive.CreateEntry("a.asi").Open()) s.Write(Dll(export: "vise_plugin_init"));
            using (var s = archive.CreateEntry("b.asi").Open()) s.Write(Dll(export: "vise_plugin_init"));
        }
        zip.Position = 0;
        // Both plugins go to plugins/, so the .ini goes there with them (larp-bot's rule); it is data, never run.
        using var package = PortwatchPackage.Prepare(zip, "x.zip", runner, CancellationToken.None);
        var ini = Assert.Single(package.Paths, p => p.EndsWith("other.ini", StringComparison.Ordinal));
        Assert.Equal(Path.GetDirectoryName(package.Paths.First(p => p.EndsWith("a.asi", StringComparison.Ordinal))), Path.GetDirectoryName(ini));
    }
    [Fact]
    public void An_asset_heavy_pack_installs()
    {
        // PersistentCars-v1.0.0.zip: mods/PersistentCars.asi and 2,189 pictures and sounds in mods/PersistentCars.
        var runner = Runner(vise: true, viceHook: true);
        var zip = new MemoryStream();
        using (var archive = new ZipArchive(zip, ZipArchiveMode.Create, leaveOpen: true))
        {
            using (var s = archive.CreateEntry("mods/PersistentCars.asi").Open()) s.Write(Dll(import: "ViceHook.dll"));
            for (int n = 0; n < 2189; n++)
                using (var s = archive.CreateEntry($"mods/PersistentCars/{(n < 1860 ? "ui" : "cars")}/{n}.png").Open()) s.Write("x"u8);
            using (var s = archive.CreateEntry("README.md").Open()) s.Write("x"u8);
        }
        zip.Position = 0;
        var path = Environment.GetEnvironmentVariable("PERSISTENT_CARS_ZIP");
        using var file = path != null ? File.OpenRead(path) : (Stream)zip;
        using var package = PortwatchPackage.Prepare(file, "PersistentCars-v1.0.0.zip", runner, CancellationToken.None);
        Assert.Equal(path != null ? 2187 : 2190, package.Paths.Count());
        Assert.Contains(Path.Combine(_runnerDir, "mods", "PersistentCars.asi"), package.Paths);
    }
    [Fact]
    public void A_script_pack_with_a_phone_app_installs()
    {
        // real-garages-vi-0.8.0.zip, with Windows separators: scripts, a phone app page and a third-party licence.
        var runner = Runner(vise: true, viceHook: true);
        var path = Environment.GetEnvironmentVariable("REAL_GARAGES_ZIP");
        var zip = new MemoryStream();
        using (var archive = new ZipArchive(zip, ZipArchiveMode.Create, leaveOpen: true))
            foreach (var name in new[] { "LICENSE", "README.md", @"scripts\real_garages.luau", @"scripts\lib\real_garages_core.luau",
                         @"scripts\phone_kit\apps\sunshine\app.json", @"scripts\phone_kit\apps\sunshine\index.html",
                         @"scripts\phone_kit\apps\sunshine\icon.png", @"third_party\LICENSE-Kerosene.txt" })
                using (var s = archive.CreateEntry(name).Open()) s.Write("return {}"u8);
        zip.Position = 0;
        using var file = path != null ? File.OpenRead(path) : (Stream)zip;
        using var package = PortwatchPackage.Prepare(file, "real-garages-vi-0.8.0.zip", runner, CancellationToken.None);
        var placed = package.Paths.Select(p => Path.GetRelativePath(_runnerDir, p).Replace('\\', '/')).ToList();
        Assert.Contains("scripts/phone_kit/apps/sunshine/index.html", placed);
        Assert.Contains("scripts/real_garages.luau", placed);
        Assert.DoesNotContain(placed, p => p.Contains("LICENSE", StringComparison.OrdinalIgnoreCase));
        Assert.Equal(path != null ? 15 : 5, placed.Count);
    }
}
