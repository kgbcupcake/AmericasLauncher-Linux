// SPDX-License-Identifier: GPL-2.0-only
using System.IO.Compression;
using AmericasLauncher.Services;
using Xunit;

namespace AmericasLauncher.Core.Tests;

/// <summary>A mod zip with the creator's setup program beside its files (ExtendedShops): the files install, the setup is left out.</summary>
public sealed class PortwatchSetupExeTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("al-pwexe-").FullName;
    private static readonly byte[] Exe = "MZ program"u8.ToArray();

    public void Dispose() => Directory.Delete(_root, recursive: true);

    private PortwatchRunner Runner()
    {
        File.WriteAllText(Path.Combine(_root, "vodka.exe"), "x");
        // VISE (Leonida Exchange put it there): plugins and scripts go beside vodka.exe.
        foreach (var name in new[] { "vise.ini", "vise_core.dll", "plugins/vise-luau.asi" })
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.Combine(_root, name))!);
            File.WriteAllText(Path.Combine(_root, name), "x");
        }
        return new PortwatchRunner("vodka", "VODKA", Path.Combine(_root, "vodka.exe"), Path.Combine(_root, "mods"));
    }

    private static MemoryStream Zip(params (string Name, byte[] Data)[] entries)
    {
        var zip = new MemoryStream();
        using (var archive = new ZipArchive(zip, ZipArchiveMode.Create, leaveOpen: true))
            foreach (var (name, data) in entries)
                using (var s = archive.CreateEntry(name).Open()) s.Write(data);
        zip.Position = 0;
        return zip;
    }

    [Fact]
    public void Helper_names_its_mod()
    {
        string[] paths = ["bin/plugins/ExtendedShops.asi", "bin/plugins/ExtendedShops/converter/esconvert.exe"];
        Assert.True(PortwatchPackage.IsModHelper("plugins/ExtendedShops/converter/esconvert.exe", paths));
        Assert.False(PortwatchPackage.IsModHelper("plugins/Other/x.exe", paths));
        Assert.False(PortwatchPackage.IsModHelper("scripts/ExtendedShops/x.exe", paths));
    }

    [Fact]
    public void Helper_in_mods_named_after_a_plugin_prefix()
    {
        string[] paths = ["bin/plugins/mtx-radio-schafter.asi", "bin/mods/mtx-radio/MixSub++.exe"];
        Assert.True(PortwatchPackage.IsModHelper("mods/mtx-radio/MixSub++.exe", paths));
        Assert.False(PortwatchPackage.IsModHelper("mods/mtx/x.exe", ["plugins/mtxradio.asi"]));
        Assert.False(PortwatchPackage.IsModHelper("mods/other/x.exe", paths));
    }

    /// <summary>An AnyCPU (i386) IL assembly, as most of a bundled .NET runtime is.</summary>
    private static byte[] AnyCpuDll() => File.ReadAllBytes(typeof(FactAttribute).Assembly.Location);

    [Fact]
    public void Bin_mods_helper_with_its_runtime_installs()
    {
        File.WriteAllText(Path.Combine(_root, "vise.ini"), "x");
        var runner = Runner();
        Directory.CreateDirectory(Path.Combine(_root, "plugins"));
        var real = Environment.GetEnvironmentVariable("SUBWOOFER_ZIP");
        if (!string.IsNullOrEmpty(real) && File.Exists(real))
        {
            using var file = File.OpenRead(real);
            using var full = PortwatchPackage.Prepare(file, Path.GetFileName(real), runner, CancellationToken.None);
            var all = full.Paths.Select(t => Path.GetRelativePath(_root, t).Replace('\\', '/')).ToList();
            Assert.Contains("plugins/mtx-radio-schafter.asi", all);
            Assert.Contains("mods/mtx-radio/MixSub++.exe", all);
            Assert.Contains("scripts/mtx_caisson_30.luau", all);
            Assert.Contains(all, t => t.StartsWith("mods/stream/mtx_caisson_30/", StringComparison.Ordinal));
        }
        using var zip = Zip(("bin/plugins/mtx-radio-schafter.asi", AsiLoaderTests.Dll()), ("bin/scripts/mtx.luau", "print(1)"u8.ToArray()),
            ("bin/mods/mtx-radio/MixSub++.exe", Exe), ("bin/mods/mtx-radio/NAudio.dll", AnyCpuDll()),
            ("bin/mods/mtx-radio/MixSub++.runtimeconfig.json", "{}"u8.ToArray()),
            ("bin/mods/stream/mtx/mtx.zdr", "model"u8.ToArray()));
        using var package = PortwatchPackage.Prepare(zip, "Subwoofer.zip", runner, CancellationToken.None);
        var targets = package.Paths.Select(t => Path.GetRelativePath(_root, t).Replace('\\', '/')).Order().ToList();
        Assert.Equal(["mods/mtx-radio/MixSub++.exe", "mods/mtx-radio/MixSub++.runtimeconfig.json", "mods/mtx-radio/NAudio.dll",
            "mods/stream/mtx/mtx.zdr", "plugins/mtx-radio-schafter.asi", "scripts/mtx.luau"], targets);
    }

    [Fact]
    public void Bin_mods_needs_the_mods_folder_beside_the_exe()
    {
        Runner();
        var elsewhere = new PortwatchRunner("vodka", "VODKA", Path.Combine(_root, "vodka.exe"), Path.Combine(_root, "data", "mods"));
        using var zip = Zip(("bin/plugins/mtx-radio-schafter.asi", AsiLoaderTests.Dll()), ("bin/mods/mtx-radio/MixSub++.exe", Exe));
        var ex = Assert.Throws<InvalidDataException>(() => PortwatchPackage.Prepare(zip, "Subwoofer.zip", elsewhere, CancellationToken.None));
        Assert.Contains("bin/mods/", ex.Message);
    }

    [Fact]
    public void Only_a_setup_still_points_to_it()
    {
        using var zip = Zip(("Thing/Thing-Setup.exe", Exe), ("Thing/README.md", "x"u8.ToArray()));
        var ex = Assert.Throws<InvalidDataException>(() => PortwatchPackage.Prepare(zip, "Thing.zip", Runner(), CancellationToken.None));
        Assert.Contains("Thing-Setup.exe", ex.Message);
    }

    [Fact]
    public void A_stray_exe_is_not_installed()
    {
        using var zip = Zip(("M/bin/plugins/M.asi", Exe), ("M/bin/tools/tool.exe", Exe));
        Assert.ThrowsAny<Exception>(() => PortwatchPackage.Prepare(zip, "M.zip", Runner(), CancellationToken.None));
    }

    [Fact]
    public void Real_extended_shops_zip_installs_without_its_setup()
    {
        var real = Environment.GetEnvironmentVariable("EXTENDEDSHOPS_ZIP");
        if (string.IsNullOrEmpty(real) || !File.Exists(real)) return;   // only with the release downloaded
        using var file = File.OpenRead(real);
        using var package = PortwatchPackage.Prepare(file, Path.GetFileName(real), Runner(), CancellationToken.None);
        var targets = package.Paths.Select(t => Path.GetRelativePath(_root, t).Replace('\\', '/')).Order().ToList();
        Assert.Contains("plugins/ExtendedShops.asi", targets);
        Assert.Contains("plugins/ExtendedShops/converter/esconvert.exe", targets);
        Assert.DoesNotContain(targets, t => t.Contains("Setup"));
    }
}
