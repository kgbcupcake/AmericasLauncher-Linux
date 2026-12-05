// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;

namespace AmericasLauncher.Services;

/// <summary>A GE-Proton release that can be downloaded: its name, its .tar.gz and what the download must hash to.</summary>
public sealed record ProtonRelease(string Tag, string Url, long Size, string? Sha256, string? Sha512Url);

/// <summary>
/// Settings > Linux > Manage Proton: lists the GE-Proton releases, downloads one into the folder Steam and umu-run
/// keep theirs in (~/.local/share/Steam/compatibilitytools.d), and deletes one from there.
/// </summary>
public static class ProtonManager
{
    public const string ReleasesApi = "https://api.github.com/repos/GloriousEggroll/proton-ge-custom/releases?per_page=12";

    /// <summary>Where a download goes: the first folder the launcher also looks for Proton builds in.</summary>
    public static string InstallRoot => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".local", "share", "Steam", "compatibilitytools.d");

    /// <summary>The releases in GitHub's answer that have a .tar.gz, newest first as GitHub lists them.</summary>
    internal static List<ProtonRelease> ParseReleases(string json)
    {
        var found = new List<ProtonRelease>();
        using var doc = JsonDocument.Parse(json);
        if (doc.RootElement.ValueKind != JsonValueKind.Array) return found;
        foreach (var release in doc.RootElement.EnumerateArray())
        {
            var tag = release.TryGetProperty("tag_name", out var t) ? t.GetString() ?? "" : "";
            // The tag becomes a folder name: nothing that could lead out of the folder.
            if (tag.Length == 0 || tag.Any(c => !(char.IsAsciiLetterOrDigit(c) || c is '-' or '.' or '_'))) continue;
            if (!release.TryGetProperty("assets", out var assets) || assets.ValueKind != JsonValueKind.Array) continue;
            string? url = null, sha256 = null, sha512Url = null;
            long size = 0;
            foreach (var asset in assets.EnumerateArray())
            {
                var name = asset.TryGetProperty("name", out var n) ? n.GetString() ?? "" : "";
                var link = asset.TryGetProperty("browser_download_url", out var u) ? u.GetString() : null;
                if (name.EndsWith(".tar.gz", StringComparison.OrdinalIgnoreCase))
                {
                    url = link;
                    size = asset.TryGetProperty("size", out var s) && s.TryGetInt64(out var bytes) ? bytes : 0;
                    var digest = asset.TryGetProperty("digest", out var d) && d.ValueKind == JsonValueKind.String ? d.GetString() : null;
                    if (digest != null && digest.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase)) sha256 = digest["sha256:".Length..];
                }
                else if (name.EndsWith(".sha512sum", StringComparison.OrdinalIgnoreCase)) sha512Url = link;
            }
            if (url != null) found.Add(new ProtonRelease(tag, url, size, sha256, sha512Url));
        }
        return found;
    }

    /// <summary>The hash in a .sha512sum file ("HASH  GE-Proton10-4.tar.gz"), or null.</summary>
    internal static string? ParseSha512(string text)
    {
        var first = text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
        return first is { Length: 128 } && first.All(Uri.IsHexDigit) ? first : null;
    }

    public static async Task<List<ProtonRelease>> ListAsync(HttpClient http, CancellationToken ct = default) =>
        ParseReleases(await http.GetStringAsync(ReleasesApi, ct));

    /// <summary>
    /// Downloads <paramref name="release"/>, checks it against the checksum its release lists, and unpacks it into
    /// <paramref name="root"/> (default: <see cref="InstallRoot"/>) with tar. Returns the build's folder.
    /// A download without a checksum to check it against is not installed.
    /// </summary>
    public static async Task<string> InstallAsync(HttpClient http, ProtonRelease release, Action<string> progress,
        CancellationToken ct = default, string? root = null)
    {
        root ??= InstallRoot;
        var target = Path.Combine(root, release.Tag);
        if (File.Exists(Path.Combine(target, "proton"))) return target;
        Directory.CreateDirectory(root);
        var work = Path.Combine(root, ".americas-launcher-" + release.Tag);
        if (Directory.Exists(work)) Directory.Delete(work, recursive: true);
        Directory.CreateDirectory(work);
        try
        {
            var archive = Path.Combine(work, "download.tar.gz");
            using (var response = await http.GetAsync(release.Url, HttpCompletionOption.ResponseHeadersRead, ct))
            {
                response.EnsureSuccessStatusCode();
                var total = response.Content.Headers.ContentLength ?? release.Size;
                await using var body = await response.Content.ReadAsStreamAsync(ct);
                await using var file = File.Create(archive);
                var buffer = new byte[1 << 20];
                long done = 0;
                var shown = -1;
                int read;
                while ((read = await body.ReadAsync(buffer, ct)) > 0)
                {
                    await file.WriteAsync(buffer.AsMemory(0, read), ct);
                    done += read;
                    var percent = total > 0 ? (int)(done * 100 / total) : 0;
                    if (percent == shown) continue;
                    shown = percent;
                    progress(total > 0 ? $"Downloading {release.Tag}: {percent}%" : $"Downloading {release.Tag}...");
                }
            }

            progress($"Checking {release.Tag}...");
            string expected, actual;
            await using (var check = File.OpenRead(archive))
            {
                if (release.Sha256 is { } sha256)
                {
                    expected = sha256;
                    actual = Convert.ToHexString(await SHA256.HashDataAsync(check, ct));
                }
                else if (release.Sha512Url is { } sumUrl && ParseSha512(await http.GetStringAsync(sumUrl, ct)) is { } sha512)
                {
                    expected = sha512;
                    actual = Convert.ToHexString(await SHA512.HashDataAsync(check, ct));
                }
                else throw new InvalidOperationException("The release lists no checksum to check the download against.");
            }
            if (!string.Equals(expected, actual, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("The download does not match the checksum its release lists.");

            progress($"Unpacking {release.Tag}...");
            var unpacked = Path.Combine(work, "unpacked");
            Directory.CreateDirectory(unpacked);
            var code = await ProcessRunner.RunAsync("tar", $"-xzf \"{archive}\" -C \"{unpacked}\"", null, _ => { }, ct);
            if (code != 0) throw new InvalidOperationException($"tar ended with exit code {code}.");
            // The archive has one folder at its top, the build.
            var top = Directory.GetDirectories(unpacked).FirstOrDefault(d => File.Exists(Path.Combine(d, "proton")))
                ?? throw new InvalidOperationException("The download has no Proton build in it.");
            if (Directory.Exists(target)) Directory.Delete(target, recursive: true);
            Directory.Move(top, target);
            return target;
        }
        finally
        {
            try { Directory.Delete(work, recursive: true); } catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* left behind */ }
        }
    }

    /// <summary>True for a Proton build the launcher may delete: a folder right inside <paramref name="root"/> (default: <see cref="InstallRoot"/>). Steam's own (steamapps/common) and the system's are left to their owners.</summary>
    public static bool CanDelete(string dir, string? root = null)
    {
        root = Path.GetFullPath(root ?? InstallRoot).TrimEnd('/');
        var full = Path.GetFullPath(dir).TrimEnd('/');
        return Path.GetDirectoryName(full) == root && File.Exists(Path.Combine(full, "proton"));
    }

    public static void Delete(string dir, string? root = null)
    {
        if (!CanDelete(dir, root)) throw new InvalidOperationException("This Proton build is not one the launcher may delete.");
        Directory.Delete(dir, recursive: true);
    }

    /// <summary>"512 MB".</summary>
    public static string SizeText(long bytes) => bytes <= 0 ? "" : $"{Math.Round(bytes / 1048576.0):0} MB";
}
