// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Models;
using AmericasLauncher.Services;
using Xunit;

namespace AmericasLauncher.Core.Tests;

/// <summary>VI:MP and Sawgrass are suggested on MP until the player adds them; every suggestion is a GitHub repository the Add flow accepts.</summary>
public sealed class LauncherSuggestionsTests
{
    [Fact]
    public void Vimp_is_suggested_on_mp_only()
    {
        Assert.Contains(LauncherSuggestions.Offered([], multiplayer: true), s => s.Repo == "VI-MP/VI-MP");
        Assert.DoesNotContain(LauncherSuggestions.Offered([], multiplayer: false), s => s.Repo == "VI-MP/VI-MP");
    }

    [Fact]
    public void Sawgrass_is_suggested_on_mp_too() =>
        Assert.Contains(LauncherSuggestions.Offered([], multiplayer: true), s => s.Repo == "grass-mp/sawgrass");

    [Fact]
    public void Its_launcher_exe_is_installed_not_its_source_zip()
    {
        // Sawgrass v0.4.6: the source zip beside the launcher must not be taken for the program.
        GitHubReleases.Asset A(string n, long size) => new(n, "https://github.com/grass-mp/sawgrass/releases/download/v0.4.6/" + n, size);
        Assert.Equal("SawgrassLauncher.exe", GitHubReleases.PickAsset(
            [A("sawgrass-launcher-0.4.6-src.zip", 900_000), A("SawgrassLauncher.exe", 7_700_000), A("SHA256SUMS", 100)], "sawgrass")?.Name);
    }

    [Theory]
    [InlineData("VI-MP/VI-MP")]
    [InlineData("vi-mp/vi-mp")]   // added by hand in other letters: still the same repository
    public void Once_added_it_is_no_longer_suggested(string repo)
    {
        var mine = new CustomLauncher { Id = CustomLauncher.NewId(), Name = "VI:MP", Repo = repo, Multiplayer = true };
        Assert.DoesNotContain(LauncherSuggestions.Offered([mine], multiplayer: true), s => s.Repo == "VI-MP/VI-MP");
    }

    [Fact]
    public void Every_suggestion_is_a_repository_the_add_flow_takes()
    {
        foreach (var s in LauncherSuggestions.All)
        {
            var repo = RepoLauncherRelease.ParseRepo(s.Repo);
            Assert.NotNull(repo);
            Assert.Equal(s.Repo, repo!.ToString());
        }
    }

    [Fact]
    public void Projects_portwatch_dropped_are_not_suggested() =>
        Assert.DoesNotContain(LauncherSuggestions.All, s => s.Name is "SixM" or "AmericasM");

    [Fact]
    public void The_built_in_runners_launchers_are_on_launchers()
    {
        var offered = LauncherSuggestions.Offered([], multiplayer: false).Select(s => s.Repo).ToList();
        Assert.Equal(["git.gtahub.st/ClemEsBot1/vodka-continued", "recompdev/tequila", "git.gtahub.st/larp-more-better/larp-more-better"], offered);
        var mine = new CustomLauncher { Id = "a", Name = "VODKA Continued", Repo = "git.gtahub.st/ClemEsBot1/vodka-continued" };
        Assert.DoesNotContain("git.gtahub.st/ClemEsBot1/vodka-continued", LauncherSuggestions.Offered([mine], multiplayer: false).Select(s => s.Repo));
    }

    [Fact]
    public void Built_in_launchers_have_their_own_bundled_icon()
    {
        var assets = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "src", "AmericasLauncher", "assets", "launchers");
        foreach (var s in LauncherSuggestions.All.Where(s => s.Icon != null))
            Assert.True(File.Exists(Path.Combine(assets, s.Icon + ".png")), s.Icon);
        Assert.Equal("tequila", LauncherSuggestions.IconFor("RecompDev/Tequila"));   // a launcher added from it keeps it
        Assert.Null(LauncherSuggestions.IconFor("someone/else"));
    }
}
