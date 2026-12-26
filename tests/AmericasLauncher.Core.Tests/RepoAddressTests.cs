// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;
using Xunit;

namespace AmericasLauncher.Core.Tests;

[Collection("MultiplayerRepo")]
public class RepoAddressTests
{
    [Theory]
    [InlineData("https://github.com/PlaySixM/launcher", "github.com", "PlaySixM", "launcher")]
    [InlineData("https://github.com/PlaySixM/launcher/", "github.com", "PlaySixM", "launcher")]
    [InlineData("https://github.com/PlaySixM/launcher.git", "github.com", "PlaySixM", "launcher")]
    [InlineData("https://github.com/PlaySixM/launcher/releases/latest", "github.com", "PlaySixM", "launcher")]
    [InlineData("https://www.github.com/VI-MP/VI-MP", "github.com", "VI-MP", "VI-MP")]
    [InlineData("github.com/Vonsek/AmericasM", "github.com", "Vonsek", "AmericasM")]
    [InlineData("  Vonsek/AmericasM  ", "github.com", "Vonsek", "AmericasM")]
    [InlineData("https://git.gtahub.st/Vonsek/AmericasM", "git.gtahub.st", "Vonsek", "AmericasM")]
    [InlineData("https://git.gtahub.st/Vonsek/AmericasM/releases", "git.gtahub.st", "Vonsek", "AmericasM")]
    [InlineData("git.gtahub.st/Vonsek/AmericasM.git", "git.gtahub.st", "Vonsek", "AmericasM")]
    [InlineData("https://GIT.GTAHUB.ST/skuza/vodka", "git.gtahub.st", "skuza", "vodka")]
    public void Parses(string text, string host, string owner, string name) =>
        Assert.Equal(new RepoAddress(host, owner, name), RepoAddress.Parse(text));

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("PlaySixM")]
    [InlineData("http://github.com/PlaySixM/launcher")]
    [InlineData("https://git.gtahub.st/Vonsek")]
    [InlineData("git@github.com:PlaySixM/launcher.git")]
    [InlineData("https://user@git.gtahub.st/Vonsek/AmericasM")]
    [InlineData("https://git.gtahub.st:8443/Vonsek/AmericasM")]
    [InlineData("https://localhost/Vonsek/AmericasM")]
    [InlineData("-bad/launcher")]
    [InlineData("owner/..")]
    [InlineData("own er/launcher")]
    public void Rejects(string text) => Assert.Null(RepoAddress.Parse(text));

    [Fact]
    public void GitHubUsesItsApi()
    {
        var repo = RepoAddress.GitHub("PlaySixM", "launcher");
        Assert.Equal("https://github.com/PlaySixM/launcher/releases", repo.ReleasesUrl);
        Assert.Equal("https://api.github.com/repos/PlaySixM/launcher/releases/latest", repo.LatestApi);
        Assert.Equal("PlaySixM/launcher", repo.ToString());
    }

    [Fact]
    public void ForgejoUsesTheServersApi()
    {
        var repo = RepoAddress.Parse("https://git.gtahub.st/Vonsek/AmericasM")!;
        Assert.Equal("https://git.gtahub.st/Vonsek/AmericasM/releases", repo.ReleasesUrl);
        Assert.Equal("https://git.gtahub.st/api/v1/repos/Vonsek/AmericasM/releases/latest", repo.LatestApi);
        // What the settings keep reads back as the same repository.
        Assert.Equal(repo, RepoAddress.Parse(repo.ToString()));
    }

    [Fact]
    public void FallsBackToTheDefault()
    {
        var fallback = RepoAddress.GitHub("PlaySixM", "launcher");
        Assert.Equal(fallback, RepoAddress.OrDefault("", fallback));
        Assert.Equal(fallback, RepoAddress.OrDefault("not a repo", fallback));
        Assert.Equal(new RepoAddress("git.gtahub.st", "Vonsek", "AmericasM"), RepoAddress.OrDefault("git.gtahub.st/Vonsek/AmericasM", fallback));
    }

    [Fact]
    public void AForgejoReleaseIsAccepted()
    {
        // The shape git.gtahub.st/api/v1/repos/Vonsek/AmericasM/releases/latest returns (v5.1.1, trimmed).
        var saved = AmericasMPackage.Repo;
        try
        {
            AmericasMPackage.Repo = RepoAddress.Parse("https://git.gtahub.st/Vonsek/AmericasM")!;
            const string dl = "https://git.gtahub.st/Vonsek/AmericasM/releases/download/v5.1.1/";
            using var doc = System.Text.Json.JsonDocument.Parse($$"""
                {"tag_name":"v5.1.1","assets":[
                  {"name":"AmericasM-Setup.exe","size":9671168,"browser_download_url":"{{dl}}AmericasM-Setup.exe"},
                  {"name":"SHA256SUMS.txt","size":95,"browser_download_url":"{{dl}}SHA256SUMS.txt"}]}
                """);
            var release = AmericasMPackage.FromLatest(doc.RootElement);
            Assert.NotNull(release);
            Assert.Equal("v5.1.1", release!.Tag);
        }
        finally { AmericasMPackage.Repo = saved; }
    }

    [Fact]
    public void AmericasM_defaults_to_gtahub() =>
        Assert.Equal("https://git.gtahub.st/api/v1/repos/Vonsek/AmericasM/releases/latest", AmericasMPackage.DefaultRepo.LatestApi);
}
