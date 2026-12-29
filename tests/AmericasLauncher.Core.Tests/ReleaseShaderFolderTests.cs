// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Models;
using AmericasLauncher.Services;
using Xunit;

namespace AmericasLauncher.Core.Tests;

/// <summary>
/// A VODKA-based runner installed from its release (tequila-win64.zip: shader-replace\ beside tequila.exe) runs with that
/// release's replacement shaders, not only with those of a build from source.
/// </summary>
[Collection("RunnersRoot")]
public sealed class ReleaseShaderFolderTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("al-tequila-").FullName;
    private readonly string _previousRoot = RunnerService.CustomRunnersRoot;

    public ReleaseShaderFolderTests() => RunnerService.CustomRunnersRoot = _root;

    public void Dispose()
    {
        RunnerService.CustomRunnersRoot = _previousRoot;
        Directory.Delete(_root, recursive: true);
    }

    [Fact]
    public void A_release_install_uses_the_shaders_beside_its_exe()
    {
        var p = new RunnerProfile { Id = "custom-" + Guid.NewGuid().ToString("N"), Name = "Tequila", GitUrl = "https://github.com/recompdev/tequila", Exe = @"target\release\tequila.exe", BasedOn = RunnerBase.Vodka };
        Assert.Null(RunnerService.ShaderFolder(p));   // nothing installed yet

        var release = RunnerService.ReleaseDir(p);
        Directory.CreateDirectory(Path.Combine(release, ForkRunFolder.ShaderFolder));
        File.WriteAllText(Path.Combine(release, "tequila.exe"), "x");
        File.WriteAllLines(Path.Combine(release, ".al-release.txt"),
            ["tag=v0.8.2", "exe=tequila.exe", "asset=tequila-win64.zip", "prerelease=0", "active=1", "url=" + p.GitUrl]);
        Assert.Equal(Path.Combine(release, ForkRunFolder.ShaderFolder), RunnerService.ShaderFolder(p));

        // A build from source in use instead (the release switched off): the build's own shaders.
        File.WriteAllLines(Path.Combine(release, ".al-release.txt"),
            ["tag=v0.8.2", "exe=tequila.exe", "asset=tequila-win64.zip", "prerelease=0", "active=0", "url=" + p.GitUrl]);
        var built = Path.Combine(RunnerService.SourceDir(p), "target", ForkRunFolder.ShaderFolder);
        Directory.CreateDirectory(built);
        Assert.Equal(built, RunnerService.ShaderFolder(p));
    }
}
