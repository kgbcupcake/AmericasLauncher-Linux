// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;
using Xunit;

namespace AmericasLauncher.Core.Tests;

/// <summary>Uninstall runner for PengVIn: what goes, what stays, and a data folder linked to another drive.</summary>
public sealed class PengvinUninstallTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("al-pengvin-").FullName;
    private string Home => Path.Combine(_root, "home");
    private string Elsewhere => Path.Combine(_root, "storage", "PengVIn");

    public void Dispose() => Directory.Delete(_root, recursive: true);

    private static string? NoEnv(string _) => null;

    private void Touch(string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, "x");
    }

    /// <summary>PengVIn as its installer leaves it, its data folder a link to another drive (as on the developer's PC).</summary>
    private void InstallPengvin()
    {
        foreach (var f in new[] { "versions/abc/pengvin", "src/a.rs", "staging/target/x", "deps/d", "saves/7952987A/s.bin", "mods/m.asi" })
            Touch(Path.Combine(Elsewhere, f));
        Directory.CreateSymbolicLink(Path.Combine(Elsewhere, "current"), "versions/abc");
        Directory.CreateDirectory(Path.Combine(Home, ".local", "share"));
        Directory.CreateSymbolicLink(Path.Combine(Home, ".local", "share", "PengVIn"), Elsewhere);
        Touch(Path.Combine(Home, ".local", "share", "applications", "pengvin.desktop"));
        Touch(Path.Combine(Home, ".local", "share", "applications", "other.desktop"));
        Touch(Path.Combine(Home, ".local", "share", "icons", "hicolor", "256x256", "apps", "pengvin.png"));
        Touch(Path.Combine(Home, ".config", "PengVIn", "config.toml"));
        Touch(Path.Combine(Home, ".cache", "PengVIn", "shader.bin"));
    }

    [Fact]
    public void Keeping_player_data_leaves_saves_mods_and_settings()
    {
        InstallPengvin();
        var failed = PengvinService.Uninstall(PengvinService.UninstallTargets(NoEnv, Home, keepPlayerData: true), Home);
        Assert.Empty(failed);
        Assert.True(File.Exists(Path.Combine(Elsewhere, "saves", "7952987A", "s.bin")));
        Assert.True(File.Exists(Path.Combine(Elsewhere, "mods", "m.asi")));
        Assert.True(File.Exists(Path.Combine(Home, ".config", "PengVIn", "config.toml")));
        Assert.False(Directory.Exists(Path.Combine(Elsewhere, "versions")));
        Assert.False(Directory.Exists(Path.Combine(Elsewhere, "src")));
        Assert.False(File.Exists(Path.Combine(Elsewhere, "current")) || Directory.Exists(Path.Combine(Elsewhere, "current")));
        Assert.False(Directory.Exists(Path.Combine(Home, ".cache", "PengVIn")));
        Assert.False(File.Exists(Path.Combine(Home, ".local", "share", "applications", "pengvin.desktop")));
        Assert.True(File.Exists(Path.Combine(Home, ".local", "share", "applications", "other.desktop")));
        Assert.False(File.Exists(Path.Combine(Home, ".local", "share", "icons", "hicolor", "256x256", "apps", "pengvin.png")));
        Assert.Null(PengvinService.ExePath(NoEnv, Home) is var exe && File.Exists(exe) ? exe : null);
    }

    [Fact]
    public void Removing_everything_takes_the_linked_folder_and_the_link()
    {
        InstallPengvin();
        var failed = PengvinService.Uninstall(PengvinService.UninstallTargets(NoEnv, Home, keepPlayerData: false), Home);
        Assert.Empty(failed);
        Assert.False(Directory.Exists(Elsewhere));
        Assert.True(Directory.Exists(Path.GetDirectoryName(Elsewhere)));   // the drive's folder it was in stays
        Assert.False(Path.Exists(Path.Combine(Home, ".local", "share", "PengVIn")));
        Assert.False(Directory.Exists(Path.Combine(Home, ".config", "PengVIn")));
    }

    [Fact]
    public void Nothing_installed_is_nothing_to_remove() =>
        Assert.Empty(PengvinService.UninstallTargets(NoEnv, Home, keepPlayerData: false));

    [Fact]
    public void A_link_to_the_home_folder_or_a_top_folder_is_never_followed()
    {
        Assert.False(PengvinService.SafeToRemove("/", Home));
        Assert.False(PengvinService.SafeToRemove("/mnt", Home));
        Assert.False(PengvinService.SafeToRemove(Home, Home));
        Assert.False(PengvinService.SafeToRemove(Path.GetDirectoryName(Home)!, Home));
        Assert.True(PengvinService.SafeToRemove(Elsewhere, Home));
    }
}
