// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;

namespace AmericasLauncher.Services;

/// <summary>
/// Microsoft's d3dcompiler_47.dll for a Wine prefix. The runners compile their own overlay and present shaders
/// with it (larp / CNF: <c>vs_5_1</c>, <c>cs_5_1</c>). The one winetricks installs is the Windows 8.1 SDK's of
/// 2013, which does not know shader model 5.1: "error X3506: unrecognized compiler target 'vs_5_1'", no pipeline
/// draws the picture and the screen stays black while the game runs. The current one is the redistributable of
/// the Windows SDK (Microsoft.Windows.SDK.CPP on nuget.org, c/Redist/D3D). That package is 160 MB: only the two
/// DLLs are read out of it, with range requests, and each is installed only if its SHA-256 is the expected one.
/// </summary>
public static class D3dCompilerService
{
    private const string PackageVersion = "10.0.28000.3231";

    public static readonly string PackageUrl =
        $"https://api.nuget.org/v3-flatcontainer/microsoft.windows.sdk.cpp/{PackageVersion}/microsoft.windows.sdk.cpp.{PackageVersion}.nupkg";

    /// <summary>SHA-256 of the 64-bit d3dcompiler_47.dll that winetricks installs (Windows 8.1 SDK, 2013).</summary>
    public const string Old2013Sha256 = "e994847e01a6f1e4cbdc5a864616ac262f67ee4f14db194984661a8d927ab7f4";

    /// <summary>The package's file, where it goes in the prefix, and its SHA-256.</summary>
    internal static readonly (string Entry, string Folder, string Sha256)[] Files =
    [
        ("c/Redist/D3D/x64/d3dcompiler_47.dll", "system32", "cd0ff80bb27c1fce1285fc25221ce88eae1d546d97af2b84a16e2b689dd3b738"),
        ("c/Redist/D3D/x86/d3dcompiler_47.dll", "syswow64", "3851f18bfc3109bd5dd0d6d52a9ca2079e25801e7825f25badc11f56c28d892d"),
    ];

    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromMinutes(5) };

    /// <summary>True for the 2013 build winetricks installs, which the runners' shaders do not compile with.</summary>
    public static bool IsOld2013(string dll) => HasSha256(dll, Old2013Sha256);

    internal static bool HasSha256(string file, string sha256)
    {
        try
        {
            using var stream = File.OpenRead(file);
            return Convert.ToHexStringLower(SHA256.HashData(stream)) == sha256;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return false; }
    }

    /// <summary>True when the prefix's 64-bit d3dcompiler_47.dll is missing, Wine's own, or the 2013 build.</summary>
    public static bool NeedsInstall(string prefix)
    {
        var dll = Path.Combine(prefix, "drive_c", "windows", "system32", "d3dcompiler_47.dll");
        return !File.Exists(dll) || LinuxPreflight.IsWineBuiltin(dll) || IsOld2013(dll);
    }

    /// <summary>
    /// Downloads the two DLLs and puts them in the prefix's system32 (64-bit) and syswow64 (32-bit). Throws when the
    /// download fails or a file is not the expected one; nothing is written then.
    /// </summary>
    public static async Task InstallAsync(string prefix, Action<string> log, CancellationToken ct = default)
    {
        var windows = Path.Combine(prefix, "drive_c", "windows");
        var data = await Task.Run(() => Download(PackageUrl, ct), ct);
        foreach (var (entry, folder, _) in Files)
        {
            var target = Path.Combine(windows, folder);
            if (!Directory.Exists(target)) continue;   // a 64-bit-only prefix has no syswow64
            var path = Path.Combine(target, "d3dcompiler_47.dll");
            await File.WriteAllBytesAsync(path + ".new", data[entry], ct);
            File.Move(path + ".new", path, overwrite: true);
            log($"[ok] d3dcompiler_47.dll ({folder}) installed.");
        }
    }

    private static Dictionary<string, byte[]> Download(string url, CancellationToken ct)
    {
        using var remote = new HttpRangeStream(Http, url, ct);
        using var zip = new ZipArchive(remote, ZipArchiveMode.Read);
        var found = new Dictionary<string, byte[]>();
        foreach (var (name, _, sha) in Files)
        {
            var entry = zip.GetEntry(name) ?? throw new InvalidDataException($"{name} is not in the package.");
            using var input = entry.Open();
            using var buffer = new MemoryStream();
            input.CopyTo(buffer);
            var bytes = buffer.ToArray();
            if (Convert.ToHexStringLower(SHA256.HashData(bytes)) != sha)
                throw new InvalidDataException($"{name} is not the expected file (SHA-256).");
            found[name] = bytes;
        }
        return found;
    }

    /// <summary>
    /// A read-only, seekable view of a file on a server that answers range requests: a zip is read from its end
    /// (the central directory) and then at each entry, so only those parts are downloaded.
    /// </summary>
    internal sealed class HttpRangeStream : Stream
    {
        private const int Chunk = 1 << 20;
        private readonly HttpClient _http;
        private readonly string _url;
        private readonly CancellationToken _ct;
        private readonly long _length;
        private long _position;
        private long _bufferStart = -1;
        private byte[] _buffer = [];

        public HttpRangeStream(HttpClient http, string url, CancellationToken ct)
        {
            _http = http;
            _url = url;
            _ct = ct;
            using var head = _http.Send(new HttpRequestMessage(HttpMethod.Head, url), ct);
            head.EnsureSuccessStatusCode();
            _length = head.Content.Headers.ContentLength ?? throw new IOException("the server does not give the file's size.");
        }

        public override bool CanRead => true;
        public override bool CanSeek => true;
        public override bool CanWrite => false;
        public override long Length => _length;

        public override long Position
        {
            get => _position;
            set => _position = Math.Clamp(value, 0, _length);
        }

        public override int Read(byte[] buffer, int offset, int count)
        {
            if (_position >= _length || count == 0) return 0;
            if (_bufferStart < 0 || _position < _bufferStart || _position >= _bufferStart + _buffer.Length) Fill(_position, count);
            var at = (int)(_position - _bufferStart);
            var n = Math.Min(count, _buffer.Length - at);
            Array.Copy(_buffer, at, buffer, offset, n);
            _position += n;
            return n;
        }

        private void Fill(long start, int wanted)
        {
            var end = Math.Min(_length, start + Math.Max(Chunk, wanted)) - 1;
            using var request = new HttpRequestMessage(HttpMethod.Get, _url);
            request.Headers.Range = new RangeHeaderValue(start, end);
            using var response = _http.Send(request, _ct);
            response.EnsureSuccessStatusCode();
            if (response.StatusCode != System.Net.HttpStatusCode.PartialContent)
                throw new IOException("the server does not answer range requests.");
            using var body = response.Content.ReadAsStream(_ct);
            using var copy = new MemoryStream();
            body.CopyTo(copy);
            _buffer = copy.ToArray();
            _bufferStart = start;
            if (_buffer.Length == 0) throw new IOException("the server sent no data.");
        }

        public override long Seek(long offset, SeekOrigin origin)
        {
            Position = origin switch
            {
                SeekOrigin.Begin => offset,
                SeekOrigin.Current => _position + offset,
                _ => _length + offset,
            };
            return _position;
        }

        public override void Flush() { }
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    }
}
