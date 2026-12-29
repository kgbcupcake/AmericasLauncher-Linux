// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Models;
using AmericasLauncher.Services;
using Xunit;
using static AmericasLauncher.Services.GitHubReleases;
using static AmericasLauncher.Services.RunnerService;

namespace AmericasLauncher.Core.Tests;

/// <summary>
/// Install / Update of a runner added from a repository (tequila: tequila-win64.zip on every release) installs its newest
/// release instead of compiling it, and compiles only when the repository publishes nothing it can use.
/// </summary>
public sealed class RunnerReleaseChoiceTests
{
    private static Release Rel(string tag, bool usable = true, bool pre = false) =>
        new(tag, pre, usable ? new Asset("tequila-win64.zip", "https://github.com/recompdev/tequila/releases/download/" + tag + "/tequila-win64.zip", 70_000_000) : null);

    private static ReleaseState Installed(string tag, bool active = true) =>
        new(tag, "tequila.exe", "tequila-win64.zip", false, active, "https://github.com/recompdev/tequila");

    [Fact]
    public void A_runner_with_a_release_zip_downloads_it()
    {
        var (choice, release) = ChooseRelease([Rel("v0.8.2"), Rel("v0.8.1")], installed: null, installedExeExists: false);
        Assert.Equal(ReleaseChoice.Install, choice);
        Assert.Equal("v0.8.2", release!.Tag);
    }

    [Fact]
    public void Without_releases_or_usable_files_it_is_built()
    {
        Assert.Equal(ReleaseChoice.Build, ChooseRelease([], null, false).Choice);
        Assert.Equal(ReleaseChoice.Build, ChooseRelease([Rel("v1", usable: false)], null, false).Choice);
    }

    [Fact]
    public void The_newest_release_already_in_use_is_not_downloaded_again()
    {
        Assert.Equal(ReleaseChoice.AlreadyInstalled, ChooseRelease([Rel("v0.8.2")], Installed("v0.8.2"), true).Choice);
    }

    [Theory]
    [InlineData("v0.8.1", true, true)]    // an older release: the update
    [InlineData("v0.8.2", false, true)]   // the build from source is in use: back to the release
    [InlineData("v0.8.2", true, false)]   // its exe is gone
    public void Otherwise_the_newest_release_is_installed(string tag, bool active, bool exeExists)
    {
        var (choice, release) = ChooseRelease([Rel("v0.8.2"), Rel("v0.8.1")], Installed(tag, active), exeExists);
        Assert.Equal(ReleaseChoice.Install, choice);
        Assert.Equal("v0.8.2", release!.Tag);
    }

    [Fact]
    public void A_pre_release_is_not_taken_over_a_stable_one()
    {
        var (_, release) = ChooseRelease([Rel("v0.9.0-rc.1", pre: true), Rel("v0.8.2")], null, false);
        Assert.Equal("v0.8.2", release!.Tag);
    }

    [Fact]
    public async Task Runners_with_release_channels_of_their_own_or_no_repository_do_not_look()
    {
        // VODKA (its own release channel) and a Custom Runner without a URL are never asked about: null means "as before".
        var builtIn = new RunnerProfile { Id = "vodka", Name = "VODKA", GitUrl = "https://github.com/skuza-oss/vodka.git" };
        var noUrl = new RunnerProfile { Id = "custom", Name = "Custom Runner 1", GitUrl = "" };
        using var http = new HttpClient(new NoNetwork());
        Assert.Null(await new RunnerService().InstallLatestReleaseAsync(builtIn, http, _ => { }));
        Assert.Null(await new RunnerService().InstallLatestReleaseAsync(noUrl, http, _ => { }));
    }

    private sealed class NoNetwork : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct) =>
            throw new InvalidOperationException("No network in this test.");
    }
}
