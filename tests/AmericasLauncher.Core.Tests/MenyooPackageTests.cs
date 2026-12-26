// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>Menyoo DX12: which DLL of the package goes into a runner's mods folder, for each release layout.</summary>
public sealed class MenyooPackageTests : IDisposable
{
    private readonly string _dir = Directory.CreateTempSubdirectory("menyoo-tests-").FullName;

    public void Dispose()
    {
        try { Directory.Delete(_dir, recursive: true); } catch { /* temp folder */ }
    }

    private string Package(params string[] files)
    {
        var root = Path.Combine(_dir, Guid.NewGuid().ToString("N"));
        foreach (var rel in files)
        {
            var path = Path.Combine(root, rel.Replace('/', Path.DirectorySeparatorChar));
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, rel);
        }
        return root;
    }

    private static string? Rel(string root, string? path) =>
        path == null ? null : Path.GetRelativePath(root, path).Replace(Path.DirectorySeparatorChar, '/');

    // v4.3.1: the "both" dxgi.dll moved to the root; each mode has a single-role MenyooDX12.dll for mods folders.
    private static readonly string[] V431 =
    [
        "dxgi.dll", "bins/both/version.dll", "bins/both/MenyooDX12.dll",
        "bins/trainer/dxgi.dll", "bins/trainer/version.dll", "bins/trainer/MenyooDX12.dll",
        "bins/online/dxgi.dll", "bins/online/version.dll", "bins/online/MenyooDX12.dll",
    ];

    [Theory]
    [InlineData("both")]
    [InlineData("trainer")]
    [InlineData("online")]
    public void NewPackagesUseTheModsBuild(string mode)
    {
        var root = Package(V431);
        Assert.Equal($"bins/{mode}/MenyooDX12.dll", Rel(root, MenyooService.ModsDll(root, mode)));
    }

    [Fact]
    public void OlderPackagesUseTheirDxgiDll()
    {
        var old = Package("bins/both/dxgi.dll", "bins/trainer/dxgi.dll", "bins/online/dxgi.dll");
        Assert.Equal("bins/both/dxgi.dll", Rel(old, MenyooService.ModsDll(old, "both")));
        Assert.Equal("bins/online/dxgi.dll", Rel(old, MenyooService.ModsDll(old, "online")));
        var rootOnly = Package("dxgi.dll", "bins/trainer/dxgi.dll");
        Assert.Equal("dxgi.dll", Rel(rootOnly, MenyooService.ModsDll(rootOnly, "both")));
        Assert.Equal("dxgi.dll", Rel(rootOnly, MenyooService.ModsDll(rootOnly, "online")));
    }

    [Fact]
    public void NothingFitsGivesNull() => Assert.Null(MenyooService.ModsDll(Package("readme.txt"), "both"));
}
