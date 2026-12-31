// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Models;
using AmericasLauncher.Platform;
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>VODKA Linux on the Runners page: opt-in, Linux only, and never a second entry beside the user's own.</summary>
public sealed class ListedRunnersTests
{
    private static RunnerProfile Custom(string url, string? branch = null) => new()
    {
        Id = "custom-" + Guid.NewGuid().ToString("N"), Name = "My VODKA Linux", GitUrl = url, Branch = branch,
        BuildCommands = ["bash linux/fetch-release.sh"], Exe = "target/x86_64-pc-windows-msvc/release/vodka.exe", BasedOn = "vodka",
    };

    [Fact]
    public void Vodka_linux_is_offered_on_linux_only()
    {
        Assert.Contains(ListedRunners.VodkaLinux, ListedRunners.Offered([], linux: true));
        Assert.DoesNotContain(ListedRunners.VodkaLinux, ListedRunners.Offered([], linux: false));
    }

    [Theory]
    [InlineData("https://git.gtahub.st/googlebing/Vodka_Linux")]
    [InlineData("https://git.gtahub.st/googlebing/Vodka_Linux/")]
    [InlineData("https://git.gtahub.st/googlebing/Vodka_Linux.git")]
    [InlineData("https://git.gtahub.st/googlebing/Vodka_Linux.git/")]
    [InlineData(" https://GIT.gtahub.st/googlebing/vodka_linux ")]
    [InlineData("http://git.gtahub.st/googlebing/Vodka_Linux")]
    public void A_user_who_already_added_it_sees_no_second_entry(string url)
    {
        var mine = Custom(url);
        Assert.Same(mine, ListedRunners.Existing(ListedRunners.VodkaLinux, [mine]));
        Assert.DoesNotContain(ListedRunners.VodkaLinux, ListedRunners.Offered([mine], linux: true));
    }

    [Fact]
    public void Added_with_a_branch_it_is_still_the_one_entry()
    {
        Assert.DoesNotContain(ListedRunners.VodkaLinux, ListedRunners.Offered([Custom("https://git.gtahub.st/googlebing/Vodka_Linux", "test/v0.9.3")], linux: true));
    }

    [Fact]
    public void Other_repositories_and_built_in_runners_do_not_hide_it()
    {
        var others = new List<RunnerProfile>
        {
            Custom("https://git.gtahub.st/googlebing/Vodka"),
            Custom("https://git.gtahub.st/googlebing/Vodka_Linux2"),
            Custom("https://github.com/googlebing/Vodka_Linux"),
            Custom(""),
            // Not a custom runner: built-ins never count as the user's own entry.
            new() { Id = "vodka", GitUrl = "https://git.gtahub.st/googlebing/Vodka_Linux" },
        };
        Assert.Contains(ListedRunners.VodkaLinux, ListedRunners.Offered(others, linux: true));
    }

    [Fact]
    public void Checking_for_it_changes_nothing_of_the_users_runner()
    {
        var mine = Custom("https://git.gtahub.st/googlebing/Vodka_Linux.git/");
        var before = System.Text.Json.JsonSerializer.Serialize(mine);
        ListedRunners.Offered([mine], linux: true);
        ListedRunners.Existing(ListedRunners.VodkaLinux, [mine]);
        Assert.Equal(before, System.Text.Json.JsonSerializer.Serialize(mine));
    }

    [Fact]
    public void Adding_it_makes_a_vodka_based_custom_runner_that_installs_with_fetch_release()
    {
        var deps = new List<Dependency> { new() { Name = "Git", Check = "command:git" }, new() { Name = "Rust (rustup)", Check = "command:rustup" } };
        var p = ListedRunners.CreateProfile(ListedRunners.VodkaLinux, deps);

        Assert.True(p.IsCustom);
        Assert.StartsWith("custom-", p.Id);
        Assert.True(Guid.TryParseExact(p.Id[7..], "N", out _));   // what the launcher loads custom runners by
        Assert.Equal("VODKA Linux", p.Name);
        Assert.Equal("https://git.gtahub.st/googlebing/Vodka_Linux", p.GitUrl);
        Assert.Equal(["bash linux/fetch-release.sh"], p.BuildCommands);
        Assert.Equal("target/x86_64-pc-windows-msvc/release/vodka.exe", p.Exe);
        Assert.Equal("run \"{gameExe}\" --execute", p.LaunchArgs);
        Assert.Equal(CnfRunner.Vodka, RunnerBase.RunnerOf(p));
        Assert.Equal(["Git", "Rust (rustup)"], p.Dependencies.Select(d => d.Name));
        Assert.Null(p.Branch);
        // Its own command is kept as it is on Linux: it is already fetch-release.sh.
        Assert.Equal(["bash linux/fetch-release.sh"], LinuxPlatform.LinuxBuildCommands(p, Path.GetTempPath()));
        // Once added, it is no longer offered.
        Assert.DoesNotContain(ListedRunners.VodkaLinux, ListedRunners.Offered([p], linux: true));
        Assert.NotEqual(p.Id, ListedRunners.CreateProfile(ListedRunners.VodkaLinux, deps).Id);
    }

    [Fact]
    public void The_listed_description_is_shown_but_never_saved()
    {
        var mine = Custom("https://git.gtahub.st/googlebing/Vodka_Linux");
        mine.Notes = "Custom GitHub repository";
        var before = System.Text.Json.JsonSerializer.Serialize(mine);
        mine.ListedDescription = ListedRunners.VodkaLinux.Description;
        Assert.Equal(ListedRunners.VodkaLinux.Description, mine.CardNotes);
        Assert.Equal(before, System.Text.Json.JsonSerializer.Serialize(mine));
        mine.ListedDescription = null;
        Assert.Equal("Custom GitHub repository", mine.CardNotes);
    }

    [Fact]
    public void Vodka_continued_and_tequila_are_built_in_everywhere_and_install_their_release()
    {
        Assert.Equal([ListedRunners.VodkaContinued, ListedRunners.Tequila], ListedRunners.Offered([], linux: false));
        foreach (var listed in new[] { ListedRunners.VodkaContinued, ListedRunners.Tequila })
        {
            var p = ListedRunners.CreateProfile(listed, []);
            Assert.Equal(CnfRunner.Vodka, RunnerBase.RunnerOf(p));
            Assert.Equal("run \"{gameExe}\" --execute", p.LaunchArgs);
            Assert.DoesNotContain(listed, ListedRunners.Offered([p], linux: true));
        }
        Assert.Equal("vodka-continued.exe", Path.GetFileName(ListedRunners.VodkaContinued.Exe.Replace('\\', '/')));
        Assert.Equal("tequila.exe", Path.GetFileName(ListedRunners.Tequila.Exe.Replace('\\', '/')));
        // Their releases: the Windows zip is what Install takes, not the Linux archive or the checksums.
        Assert.Equal("vodka-continued-win64.zip", GitHubReleases.PickAsset(
        [
            new("SHA256SUMS.txt", "https://x/SHA256SUMS.txt", 196),
            new("vodka-continued-linux-x86_64.tar.gz", "https://x/l.tar.gz", 32175923),
            new("vodka-continued-win64.zip", "https://x/w.zip", 39701481),
        ], "vodka-continued")?.Name);
    }
}
