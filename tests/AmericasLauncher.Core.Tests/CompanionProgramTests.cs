// SPDX-License-Identifier: GPL-2.0-only
using System.Formats.Tar;
using System.IO.Compression;
using AmericasLauncher.Services;
using Xunit;

namespace AmericasLauncher.Core.Tests;

/// <summary>
/// A mod with a companion program beside its in-game part (GTA VI Rich Presence: a Discord bridge beside its VISE script):
/// the program, its runtime and its data go to companion-NAME beside the runner's exe; its installer scripts stay out.
/// </summary>
[Collection("Localizer")]   // CompanionText reads translated text; the language is global
public sealed class CompanionProgramTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("al-companion-").FullName;
    private static readonly byte[] Exe = "MZ program"u8.ToArray();
    private static readonly byte[] Script = "-- luau\nprint('hi')"u8.ToArray();

    public void Dispose() => Directory.Delete(_root, recursive: true);

    private PortwatchRunner Runner()
    {
        File.WriteAllText(Path.Combine(_root, "vodka.exe"), "x");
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

    private static MemoryStream Tarball(params (string Name, byte[] Data)[] entries)
    {
        var output = new MemoryStream();
        using (var gz = new GZipStream(output, CompressionLevel.Fastest, leaveOpen: true))
        using (var tar = new TarWriter(gz, TarEntryFormat.Pax, leaveOpen: true))
        {
            tar.WriteEntry(new PaxTarEntry(TarEntryType.Directory, "./"));
            foreach (var (name, data) in entries)
                tar.WriteEntry(new PaxTarEntry(TarEntryType.RegularFile, "./" + name) { DataStream = new MemoryStream(data) });
        }
        output.Position = 0;
        return output;
    }

    private List<string> Targets(PortwatchPackage package) =>
        package.Paths.Select(t => Path.GetRelativePath(_root, t).Replace('\\', '/')).Order().ToList();

    [Fact]
    public void Windows_bridge_installs_beside_the_runner_with_its_runtime()
    {
        using var zip = Zip(("scripts/discord_rpc.luau", Script), ("gta6_rpc.exe", Exe),
            ("_internal/base_library.zip", "x"u8.ToArray()), ("_internal/api-ms-win-core-console-l1-1-0.dll", "not checked"u8.ToArray()),
            ("config.json", "{}"u8.ToArray()), ("places.json", "{}"u8.ToArray()),
            ("install.cmd", "x"u8.ToArray()), ("uninstall.cmd", "x"u8.ToArray()), ("README.md", "x"u8.ToArray()), ("LICENSE", "x"u8.ToArray()));
        using var package = PortwatchPackage.Prepare(zip, "gta6-discord-rpc-windows-x64.zip", Runner(), CancellationToken.None);
        Assert.Equal([
            "companion-gta6_rpc/_internal/api-ms-win-core-console-l1-1-0.dll",
            "companion-gta6_rpc/_internal/base_library.zip",
            "companion-gta6_rpc/config.json",
            "companion-gta6_rpc/gta6_rpc.exe",
            "companion-gta6_rpc/places.json",
            "scripts/discord_rpc.luau"], Targets(package));
        Assert.Equal(Path.Combine(_root, "companion-gta6_rpc", "gta6_rpc.exe"), package.CompanionProgram);
        Assert.Contains("gta6_rpc.exe", package.CompanionText);
    }

    [Fact]
    public void Linux_bridge_installs_from_its_tarball()
    {
        if (OperatingSystem.IsWindows()) return;   // a Python bridge is only a companion on Linux
        using var tgz = Tarball(("scripts/discord_rpc.luau", Script), ("gta6_rpc.py", "#!/usr/bin/env python3\n"u8.ToArray()),
            ("config.json", "{}"u8.ToArray()), ("install.sh", "x"u8.ToArray()), ("README.md", "x"u8.ToArray()));
        using var package = PortwatchPackage.Prepare(tgz, "gta6-discord-rpc-linux.tar.gz", Runner(), CancellationToken.None);
        Assert.Equal(["companion-gta6_rpc/config.json", "companion-gta6_rpc/gta6_rpc.py", "scripts/discord_rpc.luau"], Targets(package));
        Assert.Contains("Python", package.CompanionText);
    }

    [Fact]
    public void A_link_in_a_tarball_stops_the_install()
    {
        var output = new MemoryStream();
        using (var gz = new GZipStream(output, CompressionLevel.Fastest, leaveOpen: true))
        using (var tar = new TarWriter(gz, TarEntryFormat.Pax, leaveOpen: true))
            tar.WriteEntry(new PaxTarEntry(TarEntryType.SymbolicLink, "scripts/x.luau") { LinkName = "/etc/passwd" });
        output.Position = 0;
        var ex = Assert.Throws<InvalidDataException>(() => PortwatchPackage.Prepare(output, "m-linux.tar.gz", Runner(), CancellationToken.None));
        Assert.Contains("link", ex.Message);
    }

    [Fact]
    public void A_setup_program_is_never_a_companion()
    {
        Assert.Null(PortwatchPackage.CompanionEntry(["plugins/M.asi", "M-Setup-1.2.exe"]));
        Assert.Null(PortwatchPackage.CompanionEntry(["plugins/M.asi", "install.exe"]));
        Assert.Null(PortwatchPackage.CompanionEntry(["gta6_rpc.exe", "_internal/x.dll"]));   // no in-game part
        Assert.Null(PortwatchPackage.CompanionEntry(["plugins/M.asi", "a.exe", "b.exe"]));   // which one?
        Assert.Equal("bridge.exe", PortwatchPackage.CompanionEntry(["plugins/M.asi", "bridge.exe"]));
    }

    [Fact]
    public void Companions_follow_their_runner_and_its_switch()
    {
        var runner = Runner();
        var dir = Path.Combine(_root, "companion-gta6_rpc");
        Directory.CreateDirectory(dir);
        var program = Path.Combine(dir, "gta6_rpc.exe");
        File.WriteAllBytes(program, Exe);
        File.WriteAllText(Path.Combine(dir, "config.json"), "{}");
        PortwatchInstall Install(bool enabled) => new("gta-vi-rich-presence", "GTA VI Rich Presence", "vodka", "VODKA", "v1.1.1",
            DateTimeOffset.Now, [new(program, "x"), new(Path.Combine(dir, "config.json"), "x")], [dir], Enabled: enabled);

        Assert.Equal([program], CompanionPrograms.For(runner.Exe, [Install(true)]));
        Assert.Empty(CompanionPrograms.For(runner.Exe, [Install(false)]));
        Assert.Empty(CompanionPrograms.For(Path.Combine(Path.GetTempPath(), "other", "larp.exe"), [Install(true)]));
    }

    [Fact]
    public void Linux_builds_are_offered_on_linux_only()
    {
        Assert.True(PortwatchClient.SupportedName("gta6-discord-rpc-linux.tar.gz", linux: true));
        Assert.False(PortwatchClient.SupportedName("gta6-discord-rpc-linux.tar.gz", linux: false));
        Assert.False(PortwatchClient.SupportedName("thing-linux.dll", linux: true));
        Assert.True(PortwatchClient.SupportedName("gta6-discord-rpc-windows-x64.zip", linux: true));
        Assert.False(PortwatchClient.SupportedName("Thing-installer.zip", linux: true));

        PortwatchAsset A(string name) => new("o/r", "v1", name, 1, new string('0', 64));
        var both = PortwatchClient.ForPlatform([A("gta6-discord-rpc-linux.tar.gz"), A("gta6-discord-rpc-windows-x64.zip")], linux: true);
        Assert.Equal(["gta6-discord-rpc-linux.tar.gz"], both.Select(a => a.Name));
        var windowsOnly = PortwatchClient.ForPlatform([A("mod-windows.zip")], linux: true);
        Assert.Single(windowsOnly);
    }

    [Fact]
    public void Real_rich_presence_releases_install()
    {
        // Only with the releases downloaded: RICH_PRESENCE_DIR holding both files of v1.1.1.
        var dir = Environment.GetEnvironmentVariable("RICH_PRESENCE_DIR");
        if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return;
        using (var file = File.OpenRead(Path.Combine(dir, "gta6-discord-rpc-windows-x64.zip")))
        using (var package = PortwatchPackage.Prepare(file, "gta6-discord-rpc-windows-x64.zip", Runner(), CancellationToken.None))
        {
            var targets = Targets(package);
            Assert.Contains("scripts/discord_rpc.luau", targets);
            Assert.Contains("companion-gta6_rpc/gta6_rpc.exe", targets);
            Assert.Contains("companion-gta6_rpc/_internal/api-ms-win-core-console-l1-1-0.dll", targets);
            Assert.DoesNotContain(targets, t => t.EndsWith("install.cmd") || t.EndsWith("README.md"));
        }
        if (OperatingSystem.IsWindows()) return;
        using (var file = File.OpenRead(Path.Combine(dir, "gta6-discord-rpc-linux.tar.gz")))
        using (var package = PortwatchPackage.Prepare(file, "gta6-discord-rpc-linux.tar.gz", Runner(), CancellationToken.None))
        {
            var targets = Targets(package);
            Assert.Contains("scripts/discord_rpc.luau", targets);
            Assert.Contains("companion-gta6_rpc/gta6_rpc.py", targets);
            Assert.DoesNotContain(targets, t => t.EndsWith("install.sh"));
        }
    }
}
