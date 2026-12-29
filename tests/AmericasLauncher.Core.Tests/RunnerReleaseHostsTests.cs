// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;
using Xunit;

namespace AmericasLauncher.Core.Tests;

/// <summary>
/// Runner releases are read from GitHub and from Forgejo/Gitea servers (VODKA Linux on git.gtahub.st: vodka-win64.zip
/// beside SHA256SUMS.txt), and a SHA256SUMS file in the release checks the download where the server lists no digest.
/// </summary>
public sealed class RunnerReleaseHostsTests
{
    [Theory]
    [InlineData("https://github.com/recompdev/tequila", "https://api.github.com/repos/recompdev/tequila/releases?per_page=50")]
    [InlineData("https://github.com/recompdev/tequila.git", "https://api.github.com/repos/recompdev/tequila/releases?per_page=50")]
    [InlineData("https://git.gtahub.st/googlebing/Vodka_Linux", "https://git.gtahub.st/api/v1/repos/googlebing/Vodka_Linux/releases?limit=50")]
    [InlineData("https://codefloe.com/TrustNo1/Darner.git", "https://codefloe.com/api/v1/repos/TrustNo1/Darner/releases?limit=50")]
    public void Releases_are_asked_from_the_repositorys_own_server(string url, string api) =>
        Assert.Equal(api, GitHubReleases.ApiUrl(url));

    [Theory]
    [InlineData("")]
    [InlineData("http://git.example.com/a/b")]   // HTTPS only
    [InlineData("not a repository")]
    public void No_repository_no_releases(string url) => Assert.Null(GitHubReleases.ApiUrl(url));

    private const string GiteaList = """
        [{"tag_name":"v0.9.2-linux.5","draft":false,"prerelease":false,"assets":[
            {"name":"SHA256SUMS.txt","size":82,"browser_download_url":"https://git.gtahub.st/googlebing/Vodka_Linux/releases/download/v0.9.2-linux.5/SHA256SUMS.txt"},
            {"name":"vodka-win64.zip","size":20145609,"browser_download_url":"https://git.gtahub.st/googlebing/Vodka_Linux/releases/download/v0.9.2-linux.5/vodka-win64.zip"}]},
         {"tag_name":"v0.9.3-draft","draft":true,"prerelease":false,"assets":[]}]
        """;

    [Fact]
    public void A_gitea_release_list_gives_its_windows_zip()
    {
        var releases = GitHubReleases.Parse(GiteaList, "Vodka_Linux");
        var release = Assert.Single(releases);   // the draft is left out
        Assert.Equal("v0.9.2-linux.5", release.Tag);
        Assert.Equal("vodka-win64.zip", release.Usable!.Name);
    }

    [Fact]
    public void The_sha256sums_file_of_the_release_is_found()
    {
        const string one = """{"tag_name":"v0.9.2-linux.5","assets":[{"name":"vodka-win64.zip","browser_download_url":"https://git.gtahub.st/googlebing/Vodka_Linux/releases/download/v0.9.2-linux.5/vodka-win64.zip"},{"name":"SHA256SUMS.txt","browser_download_url":"https://git.gtahub.st/googlebing/Vodka_Linux/releases/download/v0.9.2-linux.5/SHA256SUMS.txt"}]}""";
        Assert.EndsWith("/SHA256SUMS.txt", DownloadCheck.SumsAsset(one));
        Assert.Null(DownloadCheck.SumsAsset("""{"assets":[{"name":"vodka-win64.zip","browser_download_url":"https://x.test/a"}]}"""));
    }

    [Fact]
    public void A_sha256sum_list_gives_the_files_hash()
    {
        const string hash = "a6a51bb868955b1396715c78db2cfdd16b9f0d3a48d21a710cd6b1e1aed8c2af";
        var sums = $"{hash.ToUpperInvariant()}  vodka-win64.zip\n{new string('0', 64)} *other.zip\n";
        Assert.Equal([hash], DownloadCheck.HashesFromSums(sums, "vodka-win64.zip"));
        Assert.Equal([hash], DownloadCheck.HashesFromSums($"{hash} *./vodka-win64.zip\r\n", "vodka-win64.zip"));
        // Another file's line, or a name that only starts the same, is not this file's hash.
        Assert.Empty(DownloadCheck.HashesFromSums($"{hash}  vodka-win64.zip.old\n", "vodka-win64.zip"));
        Assert.Empty(DownloadCheck.HashesFromSums($"{hash}  other.zip\n", "vodka-win64.zip"));
    }
}
