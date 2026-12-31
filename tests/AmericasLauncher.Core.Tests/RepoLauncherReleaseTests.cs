// SPDX-License-Identifier: GPL-2.0-only
using System.Net;
using System.Security.Cryptography;
using System.Text;
using AmericasLauncher.Models;
using AmericasLauncher.Services;
using Xunit;

namespace AmericasLauncher.Core.Tests;

/// <summary>
/// A launcher added from its GitHub repository (Play > Launchers > Add launcher): its release is installed only when the
/// file is the repository's own download, matches a SHA-256 its publisher put out, and was published by the account the
/// player accepted.
/// </summary>
public sealed class RepoLauncherReleaseTests
{
    private static readonly RepoAddress Repo = RepoAddress.GitHub("someone", "tool");
    private static readonly byte[] Content = Encoding.UTF8.GetBytes("the launcher zip");
    private static string Hash(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();

    private static string Asset(string name, string uploader, string? digest = null, string tag = "v1.0") =>
        $$"""{"name":"{{name}}","size":100,"uploader":{"login":"{{uploader}}"},{{(digest == null ? "" : $"\"digest\":\"sha256:{digest}\",")}}"browser_download_url":"https://github.com/someone/tool/releases/download/{{tag}}/{{name}}"}""";

    private static string Release(string tag, string author, bool pre, params string[] assets) =>
        $$"""{"tag_name":"{{tag}}","draft":false,"prerelease":{{(pre ? "true" : "false")}},"author":{"login":"{{author}}"},"assets":[{{string.Join(",", assets)}}]}""";

    [Fact]
    public void The_newest_stable_release_is_read_with_its_publisher_and_github_digest()
    {
        var json = "[" + Release("v2.0-rc", "someone", true, Asset("tool-win64.zip", "someone", Hash(Content), "v2.0-rc")) + ","
                   + Release("v1.0", "someone", false, Asset("tool-win64.zip", "someone", Hash(Content)), Asset("tool-linux.tar.gz", "someone")) + "]";
        var release = RepoLauncherRelease.Newest(json, Repo)!;
        Assert.Equal("v1.0", release.Tag);
        Assert.Equal("tool-win64.zip", release.Asset.Name);
        Assert.Equal(Hash(Content), release.Digest);
        Assert.Equal(["someone"], release.Publishers);
        Assert.True(RepoLauncherRelease.PublishedByOwner(release, Repo));
    }

    [Fact]
    public void A_release_by_an_account_that_was_not_accepted_is_refused()
    {
        var json = "[" + Release("v1.1", "newcomer", false, Asset("tool-win64.zip", "newcomer", Hash(Content), "v1.1")) + "]";
        var release = RepoLauncherRelease.Newest(json, Repo)!;
        Assert.Null(RepoLauncherRelease.PublisherProblem(release, []));   // first add: the player is asked
        Assert.Contains("newcomer", RepoLauncherRelease.PublisherProblem(release, ["someone"]));
        Assert.Null(RepoLauncherRelease.PublisherProblem(release, ["Newcomer"]));   // logins ignore case
    }

    [Fact]
    public void A_file_uploaded_by_someone_else_than_the_release_author_counts_as_a_publisher_too()
    {
        var json = "[" + Release("v1.0", "someone", false, Asset("tool-win64.zip", "intruder", Hash(Content))) + "]";
        var release = RepoLauncherRelease.Newest(json, Repo)!;
        Assert.Equal(["someone", "intruder"], release.Publishers);
        Assert.NotNull(RepoLauncherRelease.PublisherProblem(release, ["someone"]));
        Assert.False(RepoLauncherRelease.PublishedByOwner(release, Repo));
    }

    [Theory]
    [InlineData("https://github.com/someone/tool/releases/download/v1.0/tool-win64.zip", true)]
    [InlineData("https://github.com/other/tool/releases/download/v1.0/tool-win64.zip", false)]
    [InlineData("https://github.com/someone/tool/releases/download/v0.9/tool-win64.zip", false)]
    [InlineData("http://github.com/someone/tool/releases/download/v1.0/tool-win64.zip", false)]
    [InlineData("https://evil.example/someone/tool/releases/download/v1.0/tool-win64.zip", false)]
    public void Only_the_repositorys_own_release_download_is_accepted(string url, bool own) =>
        Assert.Equal(own, RepoLauncherRelease.IsOwnDownload(url, Repo, "v1.0"));

    private sealed class Sums(string text) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(text) });
    }

    [Fact]
    public async Task Without_a_digest_the_sums_file_counts_only_when_the_publisher_uploaded_it()
    {
        using var http = new HttpClient(new Sums($"{Hash(Content)}  tool-win64.zip\n"));
        var trusted = RepoLauncherRelease.Newest("[" + Release("v1.0", "someone", false,
            Asset("tool-win64.zip", "someone"), Asset("SHA256SUMS.txt", "someone")) + "]", Repo)!;
        Assert.Equal([Hash(Content)], await RepoLauncherRelease.ExpectedHashesAsync(http, trusted, Repo));

        var planted = RepoLauncherRelease.Newest("[" + Release("v1.0", "someone", false,
            Asset("tool-win64.zip", "someone"), Asset("SHA256SUMS.txt", "stranger")) + "]", Repo)!;
        Assert.Empty(await RepoLauncherRelease.ExpectedHashesAsync(http, planted, Repo));
    }

    [Fact]
    public async Task A_file_is_refused_when_it_does_not_match_or_nothing_was_published()
    {
        var file = Path.Combine(Path.GetTempPath(), "repo-launcher-" + Guid.NewGuid().ToString("N"));
        await File.WriteAllBytesAsync(file, Content);
        try
        {
            await RepoLauncherRelease.VerifyFileAsync(file, [Hash(Content)], "tool-win64.zip");   // matches: no throw
            var wrong = await Assert.ThrowsAsync<InvalidDataException>(() => RepoLauncherRelease.VerifyFileAsync(file, [new string('0', 64)], "tool-win64.zip"));
            Assert.Contains("does not match", wrong.Message);
            var none = await Assert.ThrowsAsync<InvalidDataException>(() => RepoLauncherRelease.VerifyFileAsync(file, [], "tool-win64.zip"));
            Assert.Contains("no SHA-256", none.Message);
        }
        finally { File.Delete(file); }
    }

    [Theory]
    [InlineData("someone/tool", true)]
    [InlineData("https://github.com/someone/tool", true)]
    [InlineData("https://git.gtahub.st/ClemEsBot1/vodka-continued", true)]
    [InlineData("git.gtahub.st/larp-more-better/larp-more-better", true)]
    [InlineData("http://git.gtahub.st/someone/tool", false)]
    [InlineData("rad:z2K8fticzSEZb5PF9YDFk2GHY3V3b", false)]
    public void Github_and_forgejo_repositories_can_be_added(string text, bool accepted) =>
        Assert.Equal(accepted, RepoLauncherRelease.ParseRepo(text) != null);

    private static readonly RepoAddress Gtahub = new("git.gtahub.st", "ClemEsBot1", "vodka-continued");

    /// <summary>A Forgejo release as git.gtahub.st sends it: the author, and files without an uploader or digest.</summary>
    private const string ForgejoRelease = """
        [{"tag_name":"vodka-continued-1.1.5","draft":false,"prerelease":false,"author":{"login":"ClemEsBot1"},"assets":[
          {"name":"SHA256SUMS.txt","size":196,"browser_download_url":"https://git.gtahub.st/ClemEsBot1/vodka-continued/releases/download/vodka-continued-1.1.5/SHA256SUMS.txt"},
          {"name":"vodka-continued-linux-x86_64.tar.gz","size":32175923,"browser_download_url":"https://git.gtahub.st/ClemEsBot1/vodka-continued/releases/download/vodka-continued-1.1.5/vodka-continued-linux-x86_64.tar.gz"},
          {"name":"vodka-continued-win64.zip","size":39701481,"browser_download_url":"https://git.gtahub.st/ClemEsBot1/vodka-continued/releases/download/vodka-continued-1.1.5/vodka-continued-win64.zip"}]}]
        """;

    [Fact]
    public async Task A_forgejo_release_is_checked_against_its_authors_sums_file()
    {
        Assert.Equal("https://git.gtahub.st/api/v1/repos/ClemEsBot1/vodka-continued/releases?limit=30", RepoLauncherRelease.ReleasesApi(Gtahub));
        var release = RepoLauncherRelease.Newest(ForgejoRelease, Gtahub)!;
        Assert.Equal("vodka-continued-win64.zip", release.Asset.Name);
        Assert.Equal(["ClemEsBot1"], release.Publishers);
        Assert.True(RepoLauncherRelease.PublishedByOwner(release, Gtahub));
        Assert.True(RepoLauncherRelease.IsOwnDownload(release.Asset.Url, Gtahub, release.Tag));
        Assert.False(RepoLauncherRelease.IsOwnDownload(release.Asset.Url.Replace("git.gtahub.st", "github.com"), Gtahub, release.Tag));
        using var http = new HttpClient(new Sums($"{Hash(Content)}  vodka-continued-win64.zip\n"));
        Assert.Equal([Hash(Content)], await RepoLauncherRelease.ExpectedHashesAsync(http, release, Gtahub));
        Assert.Equal("https://git.gtahub.st/ClemEsBot1/vodka-continued",
            RepoLauncherRelease.Profile(new CustomLauncher { Id = "x", Repo = Gtahub.ToString() }).GitUrl);
    }

    [Fact]
    public void The_program_opened_is_the_one_named_launcher_when_the_release_has_one()
    {
        var root = Path.Combine(Path.GetTempPath(), "repo-launcher-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            File.WriteAllText(Path.Combine(root, "tool.exe"), "x");
            Assert.Equal("tool.exe", RepoLauncherRelease.PickProgram(root, "tool.exe"));
            File.WriteAllText(Path.Combine(root, "tool-launcher.exe"), "x");
            Assert.Equal("tool-launcher.exe", RepoLauncherRelease.PickProgram(root, "tool.exe"));
        }
        finally { Directory.Delete(root, true); }
    }

    [Fact]
    public void A_launcher_installs_into_its_own_release_folder()
    {
        var launcher = new CustomLauncher { Id = "abc", Name = "Tool", Repo = "someone/tool" };
        var profile = RepoLauncherRelease.Profile(launcher);
        Assert.Equal("launcher-abc", profile.Id);
        Assert.Equal("https://github.com/someone/tool", profile.GitUrl);
        Assert.True(launcher.FromRepo);
    }
}
