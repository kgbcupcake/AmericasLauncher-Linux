// SPDX-License-Identifier: GPL-2.0-only
using System.Net;
using System.Text;
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>A renamed repository (VI-MP): GitHub's API redirects to its new id, and only an API redirect is followed.</summary>
public sealed class PortwatchRedirectTests
{
    private const string Digest = "sha256:" + "ab12ab12ab12ab12ab12ab12ab12ab12ab12ab12ab12ab12ab12ab12ab12ab12";

    private sealed class Fake(Dictionary<string, HttpResponseMessage> answers) : HttpMessageHandler
    {
        public List<string> Asked { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
        {
            Asked.Add(request.RequestUri!.ToString());
            return Task.FromResult(answers.TryGetValue(request.RequestUri!.ToString(), out var a) ? a : new HttpResponseMessage(HttpStatusCode.NotFound));
        }
    }

    private static HttpResponseMessage Moved(string to)
    {
        var r = new HttpResponseMessage(HttpStatusCode.MovedPermanently);
        r.Headers.Location = new Uri(to);
        return r;
    }

    private static HttpResponseMessage Json(string body) => new(HttpStatusCode.OK) { Content = new StringContent(body, Encoding.UTF8, "application/json") };

    private static PortwatchMod Mod(string repo) => new("vi-mp", "VI-MP", repo, "github.com", "multiplayer", [], "", "", "", "", 0, 0, DateTimeOffset.Now, []);

    [Fact]
    public async Task A_renamed_repositorys_releases_are_read_from_where_it_moved()
    {
        var fake = new Fake(new()
        {
            ["https://api.github.com/repos/old/VI-MP/releases/latest"] = Moved("https://api.github.com/repositories/12345/releases/latest"),
            ["https://api.github.com/repositories/12345/releases/latest"] =
                Json($$"""{"tag_name":"v1.0","draft":false,"prerelease":false,"assets":[{"name":"vimp.asi","state":"uploaded","size":10,"digest":"{{Digest}}"}]}"""),
        });

        var asset = Assert.Single(await new PortwatchClient(new HttpClient(fake)).ReleasesAsync(Mod("old/VI-MP"), CancellationToken.None));

        Assert.Equal("vimp.asi", asset.Name);
    }

    [Fact]
    public async Task A_redirect_away_from_the_api_is_not_followed()
    {
        var fake = new Fake(new()
        {
            ["https://api.github.com/repos/old/VI-MP/releases/latest"] = Moved("https://example.com/releases/latest"),
        });

        await Assert.ThrowsAsync<HttpRequestException>(() => new PortwatchClient(new HttpClient(fake)).ReleasesAsync(Mod("old/VI-MP"), CancellationToken.None));
        Assert.DoesNotContain(fake.Asked, u => u.Contains("example.com"));
    }
}
