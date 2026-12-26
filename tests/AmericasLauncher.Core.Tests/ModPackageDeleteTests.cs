// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;
using Xunit;

namespace AmericasLauncher.Core.Tests;

/// <summary>Delete of a mod file: the mods folder, and the plugins folder beside the exe (Modmee).</summary>
public sealed class ModPackageDeleteTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("al-moddel-").FullName;
    public void Dispose() => Directory.Delete(_root, recursive: true);

    [Theory]
    [InlineData("mods")]
    [InlineData("plugins")]
    public void Deletes_from_mods_and_plugins(string folder)
    {
        var dir = Path.Combine(_root, folder);
        Directory.CreateDirectory(dir);
        File.WriteAllText(Path.Combine(dir, "modmee.asi"), "x");
        ModPackage.Delete(dir, "modmee.asi");
        Assert.False(File.Exists(Path.Combine(dir, "modmee.asi")));
    }

    [Fact]
    public void Refuses_another_folder_or_a_path()
    {
        var other = Path.Combine(_root, "bin");
        Directory.CreateDirectory(other);
        File.WriteAllText(Path.Combine(other, "larp.exe"), "x");
        Assert.Throws<IOException>(() => ModPackage.Delete(other, "larp.exe"));
        Directory.CreateDirectory(Path.Combine(_root, "plugins"));
        Assert.Throws<IOException>(() => ModPackage.Delete(Path.Combine(_root, "plugins"), "../bin/larp.exe"));
        Assert.True(File.Exists(Path.Combine(other, "larp.exe")));
    }
}
