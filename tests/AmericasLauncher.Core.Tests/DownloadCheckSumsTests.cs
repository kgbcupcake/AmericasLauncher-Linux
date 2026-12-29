// SPDX-License-Identifier: GPL-2.0-only
using System.Net;
using System.Security.Cryptography;
using System.Text;
using AmericasLauncher.Services;
using Xunit;

namespace AmericasLauncher.Core.Tests;

/// <summary>
/// A runner's release install (tequila from its repository) refused tequila-win64.zip ("could not be checked") when GitHub's API, which allows 60 requests an
/// hour without a sign-in, did not answer: the release's SHA256SUMS.txt beside the download checks it without the API.
/// </summary>
public sealed class DownloadCheckSumsTests
{
    private const string Zip = "https://github.com/recompdev/tequila/releases/download/v0.8.2/tequila-win64.zip";
    private static readonly byte[] Content = Encoding.UTF8.GetBytes("the release zip");
    private static string Hash(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();

    /// <summary>The API refuses (rate limit); the sums file next to the zip answers with <paramref name="sums"/>, or is missing.</summary>
    private sealed class Server(string? sums) : HttpMessageHandler
    {
        public readonly List<string> Asked = new();
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            var url = request.RequestUri!.ToString();
            Asked.Add(url);
            if (url.StartsWith("https://api.github.com/", StringComparison.Ordinal))
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.Forbidden) { Content = new StringContent("""{"message":"API rate limit exceeded"}""") });
            if (url.EndsWith("/v0.8.2/SHA256SUMS.txt", StringComparison.Ordinal) && sums != null)
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(sums) });
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));
        }
    }

    [Fact]
    public async Task Without_the_api_the_sums_file_beside_the_download_checks_it()
    {
        var server = new Server($"{Hash(Content)}  tequila-win64.zip\n");
        using var http = new HttpClient(server);
        await DownloadCheck.EnsureAsync(http, Zip, new MemoryStream(Content));   // does not throw: checked
        Assert.Contains("https://github.com/recompdev/tequila/releases/download/v0.8.2/SHA256SUMS.txt", server.Asked);
    }

    [Fact]
    public async Task A_file_that_does_not_match_the_sums_file_is_refused()
    {
        using var http = new HttpClient(new Server($"{new string('0', 64)}  tequila-win64.zip\n"));
        var e = await Assert.ThrowsAsync<InvalidDataException>(() => DownloadCheck.EnsureAsync(http, Zip, new MemoryStream(Content)));
        Assert.Contains("does not match", e.Message);
    }

    [Fact]
    public async Task With_neither_it_is_still_refused_as_unchecked()
    {
        using var http = new HttpClient(new Server(null));
        var e = await Assert.ThrowsAsync<InvalidDataException>(() => DownloadCheck.EnsureAsync(http, Zip, new MemoryStream(Content)));
        Assert.Contains("could not be checked", e.Message);
    }

    [Fact]
    public void The_sums_files_looked_for_are_in_the_same_release()
    {
        Assert.Equal(
            ["https://git.gtahub.st/googlebing/Vodka_Linux/releases/download/v0.9.2-linux.5/SHA256SUMS.txt",
             "https://git.gtahub.st/googlebing/Vodka_Linux/releases/download/v0.9.2-linux.5/SHA256SUMS",
             "https://git.gtahub.st/googlebing/Vodka_Linux/releases/download/v0.9.2-linux.5/sha256sums.txt"],
            DownloadCheck.SiblingSumsUrls("https://git.gtahub.st/googlebing/Vodka_Linux/releases/download/v0.9.2-linux.5/vodka-win64.zip").Select(u => u.ToString()));
        Assert.Empty(DownloadCheck.SiblingSumsUrls("https://example.test/some/file.zip"));   // not a release download
    }

    [Fact]
    public void Download_progress_is_not_folded_but_the_same_line_again_is()
    {
        var log = new LogRepeats();
        var shown = new[] { "    10 %  (6.93 MB of 69.28 MB)", "    20 %  (13.86 MB of 69.28 MB)", "    30 %  (20.79 MB of 69.28 MB)" }
            .SelectMany(log.Feed).ToList();
        Assert.Equal(3, shown.Count);
        var spam = new[] { "setDynamicMFGParams failed 1", "setDynamicMFGParams failed 2", "setDynamicMFGParams failed 3" }
            .SelectMany(new LogRepeats().Feed).ToList();
        Assert.Single(spam);
    }
}
