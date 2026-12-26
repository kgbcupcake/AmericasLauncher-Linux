// SPDX-License-Identifier: GPL-2.0-only
using System.IO.Compression;
using System.Net;
using System.Text;
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>Mods whose creator publishes only pre-releases can be installed; a source-code zip is named as such.</summary>
[Collection("Localizer")]   // the language is global: tests that switch it or read translated text run one at a time
public sealed class PortwatchReleaseTests
{
    private const string Digest = "sha256:" + "ab12ab12ab12ab12ab12ab12ab12ab12ab12ab12ab12ab12ab12ab12ab12ab12";

    private sealed class FakeGitHub(Dictionary<string, (HttpStatusCode Code, string Body)> answers) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
        {
            var (code, body) = answers.TryGetValue(request.RequestUri!.ToString(), out var a) ? a : (HttpStatusCode.NotFound, "{}");
            return Task.FromResult(new HttpResponseMessage(code) { Content = new StringContent(body, Encoding.UTF8, "application/json") });
        }
    }

    private static PortwatchMod Mod(string repo) =>
        new(repo == "pictoe/vice-living" ? "vice-living" : "m", "Meritline Achievement Native", repo, "github.com", "other", [], "", "", "", "", 0, 0, DateTimeOffset.Now, []);

    private static string Release(string tag, bool pre, string asset) =>
        $$"""{"tag_name":"{{tag}}","draft":false,"prerelease":{{(pre ? "true" : "false")}},"assets":[{"name":"{{asset}}","state":"uploaded","size":1234,"digest":"{{Digest}}"}]}""";

    [Fact]
    public async Task With_only_pre_releases_the_newest_one_is_offered_and_marked()
    {
        var http = new HttpClient(new FakeGitHub(new()
        {
            ["https://api.github.com/repos/iamdopamine/Meritline/releases/latest"] = (HttpStatusCode.NotFound, """{"message":"Not Found"}"""),
            ["https://api.github.com/repos/iamdopamine/Meritline/releases?per_page=10"] =
                (HttpStatusCode.OK, "[" + Release("v1.5.0", true, "Achievements.dll") + "," + Release("v1.4.0", true, "Achievements.dll") + "]"),
        }));

        var asset = Assert.Single(await new PortwatchClient(http).ReleasesAsync(Mod("iamdopamine/Meritline"), CancellationToken.None));

        Assert.Equal("v1.5.0", asset.Tag);
        Assert.Equal("Achievements.dll", asset.Name);
        Assert.True(asset.Prerelease);
    }

    [Fact]
    public async Task A_stable_release_is_still_preferred()
    {
        var http = new HttpClient(new FakeGitHub(new()
        {
            ["https://api.github.com/repos/a/b/releases/latest"] = (HttpStatusCode.OK, Release("v2.0.0", false, "Mod.asi")),
        }));

        var asset = Assert.Single(await new PortwatchClient(http).ReleasesAsync(Mod("a/b"), CancellationToken.None));

        Assert.Equal("v2.0.0", asset.Tag);
        Assert.False(asset.Prerelease);
    }

    [Fact]
    public async Task A_photo_heavy_release_file_is_offered_for_update()
    {
        const long packageSize = 203L * 1024 * 1024;
        var release = $$"""{"tag_name":"v1.15.1","draft":false,"prerelease":false,"assets":[{"name":"CharacterCreator.zip","state":"uploaded","size":967680,"digest":"{{Digest}}"},{"name":"ViceLiving-ReVIve-loader.zip","state":"uploaded","size":53555,"digest":"{{Digest}}"},{"name":"ViceLiving.zip","state":"uploaded","size":{{packageSize}},"digest":"{{Digest}}"}]}""";
        var http = new HttpClient(new FakeGitHub(new()
        {
            ["https://api.github.com/repos/pictoe/vice-living/releases/latest"] = (HttpStatusCode.OK, release),
        }));

        var assets = await new PortwatchClient(http).ReleasesAsync(Mod("pictoe/vice-living"), CancellationToken.None);

        var asset = Assert.Single(assets);
        Assert.Equal("ViceLiving.zip", asset.Name);
        Assert.Equal(packageSize, asset.Size);
    }

    [Fact]
    public async Task A_repository_with_no_release_at_all_still_says_not_found()
    {
        var http = new HttpClient(new FakeGitHub(new()
        {
            ["https://api.github.com/repos/a/b/releases?per_page=10"] = (HttpStatusCode.OK, "[]"),
        }));

        var ex = await Assert.ThrowsAsync<HttpRequestException>(() => new PortwatchClient(http).ReleasesAsync(Mod("a/b"), CancellationToken.None));
        Assert.Equal(HttpStatusCode.NotFound, ex.StatusCode);
    }

    [Fact]
    public void A_source_code_zip_says_it_is_source_code()
    {
        using var zip = new MemoryStream();
        using (var archive = new ZipArchive(zip, ZipArchiveMode.Create, leaveOpen: true))
            foreach (var name in new[] { "Meritline-1.5.0/.github/FUNDING.yml", "Meritline-1.5.0/Cargo.toml", "Meritline-1.5.0/src/lib.rs" })
                using (var w = new StreamWriter(archive.CreateEntry(name).Open())) w.Write("x");
        zip.Position = 0;
        var root = Directory.CreateTempSubdirectory("al-pwsrc-").FullName;
        try
        {
            File.WriteAllText(Path.Combine(root, "runner.exe"), "x");
            var runner = new PortwatchRunner("vodka", "VODKA", Path.Combine(root, "runner.exe"), Path.Combine(root, "mods"));

            var ex = Assert.Throws<InvalidDataException>(() => PortwatchPackage.Prepare(zip, "Meritline-1.5.0.zip", runner, CancellationToken.None));
            Assert.Equal(PortwatchPackage.SourceArchive, ex.Message);
        }
        finally { Directory.Delete(root, recursive: true); }
    }
}
