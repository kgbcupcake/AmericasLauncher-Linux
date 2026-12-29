// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;
using Xunit;

namespace AmericasLauncher.Core.Tests;

/// <summary>
/// Tequila on Play > Launchers: installed from its release (tequila.exe, tequila-launcher.exe and shader-replace\ in
/// tequila-win64.zip), and its card opens tequila-launcher.exe, whichever exe the release installer recorded.
/// </summary>
[Collection("RunnersRoot")]
public sealed class TequilaLauncherTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("al-tequila-launcher-").FullName;
    private readonly string _previousRoot = RunnerService.CustomRunnersRoot;

    public TequilaLauncherTests() => RunnerService.CustomRunnersRoot = _root;

    public void Dispose()
    {
        RunnerService.CustomRunnersRoot = _previousRoot;
        Directory.Delete(_root, recursive: true);
    }

    private static void Installed(string recordedExe, params string[] files)
    {
        Directory.CreateDirectory(TequilaLauncher.Folder);
        foreach (var file in files) File.WriteAllText(Path.Combine(TequilaLauncher.Folder, file), "x");
        File.WriteAllLines(Path.Combine(TequilaLauncher.Folder, ".al-release.txt"),
            ["tag=v0.8.2", "exe=" + recordedExe, "asset=tequila-win64.zip", "prerelease=0", "active=1", "url=" + TequilaLauncher.RepoUrl]);
    }

    [Fact]
    public void Not_installed_until_its_release_is()
    {
        Assert.Null(TequilaLauncher.InstalledExe());
        Assert.Equal("", TequilaLauncher.InstalledVersion);
        Assert.Equal(Path.Combine(_root, "releases", "tequila-launcher"), TequilaLauncher.Folder);
    }

    [Theory]
    [InlineData("tequila-launcher.exe")]
    [InlineData("tequila.exe")]   // the installer picked the runtime: the launcher beside it is still the one opened
    public void Its_card_opens_tequila_launcher_exe(string recorded)
    {
        Installed(recorded, "tequila.exe", "tequila-launcher.exe");
        Assert.Equal(Path.Combine(TequilaLauncher.Folder, "tequila-launcher.exe"), TequilaLauncher.InstalledExe());
        Assert.Equal("v0.8.2", TequilaLauncher.InstalledVersion);
    }

    [Fact]
    public void A_release_without_its_launcher_is_not_installed()
    {
        Installed("tequila.exe", "tequila.exe");
        Assert.Null(TequilaLauncher.InstalledExe());
    }

    [Fact]
    public void It_installs_from_releases_not_as_one_of_the_runners()
    {
        // Not a custom runner: it never shows under Your runners, and VODKA's release channel does not apply.
        Assert.False(TequilaLauncher.Profile.IsCustom);
        Assert.False(RunnerService.IsChannelRunner(TequilaLauncher.Profile));
        Assert.Equal("https://api.github.com/repos/recompdev/tequila/releases?per_page=50", GitHubReleases.ApiUrl(TequilaLauncher.Profile.GitUrl));
    }
}
