// SPDX-License-Identifier: GPL-2.0-only
using System.Net;
using System.Net.Http;
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>A release download that is cut off or meets a passing server error is tried again; a refusal is not.</summary>
public sealed class ReleaseDownloadRetryTests : IDisposable
{
    private readonly string _dir = Directory.CreateTempSubdirectory("release-download-tests-").FullName;

    public ReleaseDownloadRetryTests() => ReleaseDownload.RetryDelay = TimeSpan.Zero;

    public void Dispose()
    {
        try { Directory.Delete(_dir, recursive: true); } catch { /* temp folder */ }
    }

    /// <summary>Answers each request with the next response of the list; the last one repeats.</summary>
    private sealed class Answers(params Func<HttpResponseMessage>[] answers) : HttpMessageHandler
    {
        public int Calls { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            var answer = answers[Math.Min(Calls, answers.Length - 1)];
            Calls++;
            return Task.FromResult(answer());
        }
    }

    private static HttpResponseMessage Ok(string body) => new(HttpStatusCode.OK) { Content = new StringContent(body) };

    /// <summary>A response that says it is longer than what it sends: a download cut off half way.</summary>
    private static HttpResponseMessage CutOff()
    {
        var content = new ByteArrayContent("half"u8.ToArray());
        content.Headers.ContentLength = 100;
        return new HttpResponseMessage(HttpStatusCode.OK) { Content = content };
    }

    private static HttpResponseMessage Status(HttpStatusCode code) => new(code) { Content = new StringContent("") };

    [Fact]
    public async Task A_cut_off_download_is_tried_again()
    {
        var handler = new Answers(CutOff, () => Ok("whole file"));
        var file = Path.Combine(_dir, "runner.zip");

        await ReleaseDownload.DownloadAsync(new HttpClient(handler), "https://example.test/runner.zip", file);

        Assert.Equal(2, handler.Calls);
        Assert.Equal("whole file", File.ReadAllText(file));
        Assert.False(File.Exists(file + ".part"));
    }

    [Fact]
    public async Task A_passing_server_error_is_tried_again()
    {
        var handler = new Answers(() => Status(HttpStatusCode.BadGateway), () => Status(HttpStatusCode.ServiceUnavailable), () => Ok("ok"));
        var file = Path.Combine(_dir, "runner.zip");

        await ReleaseDownload.DownloadAsync(new HttpClient(handler), "https://example.test/runner.zip", file);

        Assert.Equal(3, handler.Calls);
        Assert.Equal("ok", File.ReadAllText(file));
    }

    [Fact]
    public async Task It_gives_up_after_three_tries_and_leaves_no_file()
    {
        var handler = new Answers(CutOff);
        var file = Path.Combine(_dir, "runner.zip");

        await Assert.ThrowsAsync<IOException>(() => ReleaseDownload.DownloadAsync(new HttpClient(handler), "https://example.test/runner.zip", file));

        Assert.Equal(ReleaseDownload.Attempts, handler.Calls);
        Assert.False(File.Exists(file));
        Assert.False(File.Exists(file + ".part"));
    }

    [Theory]
    [InlineData(HttpStatusCode.NotFound)]
    [InlineData(HttpStatusCode.Forbidden)]
    [InlineData(HttpStatusCode.UnavailableForLegalReasons)]
    public async Task A_refusal_is_not_tried_again(HttpStatusCode code)
    {
        var handler = new Answers(() => Status(code));

        await Assert.ThrowsAsync<HttpRequestException>(() =>
            ReleaseDownload.DownloadAsync(new HttpClient(handler), "https://example.test/runner.zip", Path.Combine(_dir, "runner.zip")));

        Assert.Equal(1, handler.Calls);
    }

    [Fact]
    public async Task A_cancel_is_not_tried_again()
    {
        using var cancel = new CancellationTokenSource();
        var handler = new Answers(() => { cancel.Cancel(); return CutOff(); });

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            ReleaseDownload.DownloadAsync(new HttpClient(handler), "https://example.test/runner.zip", Path.Combine(_dir, "runner.zip"), ct: cancel.Token));

        Assert.Equal(1, handler.Calls);
    }
}
