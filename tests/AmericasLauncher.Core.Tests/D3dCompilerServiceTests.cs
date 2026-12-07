// SPDX-License-Identifier: GPL-2.0-only
using System.IO.Compression;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

public sealed class D3dCompilerServiceTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "al-d3dc-" + Guid.NewGuid().ToString("N"));

    public D3dCompilerServiceTests() => Directory.CreateDirectory(_root);

    public void Dispose() => Directory.Delete(_root, true);

    [Fact]
    public void A_file_is_told_by_its_sha256()
    {
        var path = Path.Combine(_root, "d3dcompiler_47.dll");
        File.WriteAllBytes(path, [1, 2, 3]);
        var sha = Convert.ToHexStringLower(SHA256.HashData(new byte[] { 1, 2, 3 }));
        Assert.True(D3dCompilerService.HasSha256(path, sha));
        Assert.False(D3dCompilerService.HasSha256(path, D3dCompilerService.Old2013Sha256));
        Assert.False(D3dCompilerService.IsOld2013(Path.Combine(_root, "missing.dll")));
    }

    [Fact]
    public void A_prefix_without_the_dll_or_with_wines_own_needs_it_and_microsofts_does_not()
    {
        var system32 = Path.Combine(_root, "drive_c", "windows", "system32");
        Directory.CreateDirectory(system32);
        var dll = Path.Combine(system32, "d3dcompiler_47.dll");
        Assert.True(D3dCompilerService.NeedsInstall(_root));
        File.WriteAllText(dll, "MZ Wine builtin DLL");
        Assert.True(D3dCompilerService.NeedsInstall(_root));
        File.WriteAllText(dll, "MZ Microsoft");
        Assert.False(D3dCompilerService.NeedsInstall(_root));
    }

    [Fact]
    public void Each_installed_file_is_pinned_by_its_hash()
    {
        Assert.All(D3dCompilerService.Files, f => Assert.Matches("^[0-9a-f]{64}$", f.Sha256));
        Assert.Equal(["system32", "syswow64"], D3dCompilerService.Files.Select(f => f.Folder));
    }

    [Fact]
    public void A_zip_entry_is_read_through_range_requests_without_the_whole_file()
    {
        var payload = RandomNumberGenerator.GetBytes(300_000);
        using var zipBytes = new MemoryStream();
        using (var zip = new ZipArchive(zipBytes, ZipArchiveMode.Create, leaveOpen: true))
        {
            var filler = zip.CreateEntry("filler.bin", CompressionLevel.NoCompression);
            using (var s = filler.Open()) s.Write(RandomNumberGenerator.GetBytes(3_000_000));
            var entry = zip.CreateEntry("c/Redist/D3D/x64/d3dcompiler_47.dll");
            using (var s = entry.Open()) s.Write(payload);
        }
        var handler = new RangeHandler(zipBytes.ToArray());
        using var http = new HttpClient(handler);
        using var remote = new D3dCompilerService.HttpRangeStream(http, "https://example.test/p.nupkg", CancellationToken.None);
        using var read = new ZipArchive(remote, ZipArchiveMode.Read);
        using var input = read.GetEntry("c/Redist/D3D/x64/d3dcompiler_47.dll")!.Open();
        using var copy = new MemoryStream();
        input.CopyTo(copy);

        Assert.Equal(payload, copy.ToArray());
        Assert.True(handler.Sent < zipBytes.Length, $"sent {handler.Sent} of {zipBytes.Length} bytes");
    }

    private sealed class RangeHandler(byte[] file) : HttpMessageHandler
    {
        public long Sent { get; private set; }

        protected override HttpResponseMessage Send(HttpRequestMessage request, CancellationToken ct)
        {
            if (request.Method == HttpMethod.Head)
                return new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(file) };
            var range = request.Headers.Range!.Ranges.Single();
            var from = (int)range.From!.Value;
            var to = (int)Math.Min(range.To!.Value, file.Length - 1);
            Sent += to - from + 1;
            return new HttpResponseMessage(HttpStatusCode.PartialContent) { Content = new ByteArrayContent(file[from..(to + 1)]) };
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct) =>
            Task.FromResult(Send(request, ct));
    }
}
