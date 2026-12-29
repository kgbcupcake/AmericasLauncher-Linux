using System.IO;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Windows;

namespace AmericasLauncher.Services;

/// <summary>
/// Checks a release download against the SHA-256 its publisher lists before anything is unpacked or run: GitHub
/// states one for every release file, other sites may write it in the release notes. A file that does not match is
/// refused. A file with no published hash is installed only if the player says so.
/// A match shows that the file is the one the publisher released, not that the program is harmless.
/// </summary>
internal static class DownloadCheck
{
    /// <summary>Asks the player about a file that cannot be checked. Replaced in tests.</summary>
    internal static Func<string, string, bool> Confirm = AskPlayer;

    /// <summary>Returns when <paramref name="content"/> may be installed; throws when it may not. Addresses that are not
    /// a release download (save files, source archives) are left alone.</summary>
    public static async Task EnsureAsync(HttpClient http, string url, Stream content, CancellationToken ct = default)
    {
        if (!TryReleaseApi(url, out var api, out var file)) return;
        content.Position = 0;
        var actual = Convert.ToHexString(await SHA256.HashDataAsync(content, ct)).ToLowerInvariant();
        content.Position = 0;

        var published = await PublishedAsync(http, api, file, ct);
        // The release lookup is GitHub's API, which allows 60 requests an hour without a sign-in (update checks use it
        // too), or a server that lists no hash. The release's SHA256SUMS file next to the download is no API call.
        if (published.Length == 0) published = await SiblingSumsAsync(http, url, file, ct);
        if (published.Length > 0)
        {
            if (!published.Contains(actual))
                throw new InvalidDataException($"{file} does not match the SHA-256 its publisher lists, so it was not installed.");
            return;
        }
        if (!Confirm(file, actual))
            throw new InvalidDataException($"{file} was not installed: it could not be checked.");
    }

    /// <summary>As <see cref="EnsureAsync"/> for a downloaded file, which is deleted when it is refused.</summary>
    public static async Task EnsureFileAsync(HttpClient http, string url, string path, CancellationToken ct = default)
    {
        try
        {
            await using var content = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            await EnsureAsync(http, url, content, ct);
        }
        catch (InvalidDataException)
        {
            try { File.Delete(path); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
            throw;
        }
    }

    /// <summary>The release behind a ".../owner/repo/releases/download/tag/file" address on GitHub or a Gitea site.</summary>
    internal static bool TryReleaseApi(string url, out string api, out string file)
    {
        api = file = "";
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri)) return false;
        var parts = uri.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
        var at = Array.IndexOf(parts, "releases");
        if (at < 2 || parts.Length != at + 4 || parts[at + 1] != "download") return false;
        var repo = string.Join('/', parts[..at]);
        var root = uri.Host.Equals("github.com", StringComparison.OrdinalIgnoreCase)
            ? "https://api.github.com/repos/" : $"{uri.Scheme}://{uri.Authority}/api/v1/repos/";
        api = $"{root}{repo}/releases/tags/{parts[at + 2]}";
        file = Uri.UnescapeDataString(parts[at + 3]);
        return true;
    }

    /// <summary>The asset's own digest, else the hashes the release notes give for this file (more than one when it was
    /// uploaded again); empty when there is neither.</summary>
    internal static string[] PublishedHashes(string releaseJson, string file)
    {
        using var doc = JsonDocument.Parse(releaseJson);
        var root = doc.RootElement;
        if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty("assets", out var assets)) return [];
        foreach (var asset in assets.EnumerateArray())
        {
            if (!asset.TryGetProperty("name", out var name) || name.GetString() != file) continue;
            if (asset.TryGetProperty("digest", out var digest) && digest.ValueKind == JsonValueKind.String
                && digest.GetString() is { } d && d.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase))
                return [d[7..].ToLowerInvariant()];
        }
        var notes = root.TryGetProperty("body", out var body) && body.ValueKind == JsonValueKind.String ? body.GetString()! : "";
        const string Hex = "(?<![0-9a-fA-F])([0-9a-fA-F]{64})(?![0-9a-fA-F])";
        var n = Regex.Escape(file);
        // Only wording that ties the hash to this file: "name: hash", "| name | hash |", "name inside it <new line> hash",
        // or a sha256sum line "hash  name". A hash that merely shares a sentence with the name is not used.
        var named = Regex.Matches(notes, $@"(?<![\w.\-]){n}[`*\s|:=]*(?:\([^)\r\n]*\)|inside it)?[`*\s|:=]*{Hex}", RegexOptions.IgnoreCase)
            .Concat(Regex.Matches(notes, $@"^[ \t`]*{Hex}[` \t]+\*?{n}[` \t\r]*$", RegexOptions.IgnoreCase | RegexOptions.Multiline))
            .Select(m => m.Groups[1].Value.ToLowerInvariant()).Distinct().ToArray();
        if (named.Length > 0) return named;
        var all = Regex.Matches(notes, Hex);
        return all.Count == 1 && assets.GetArrayLength() == 1 ? [all[0].Value.ToLowerInvariant()] : [];
    }

    /// <summary>The download address of the release's checksum file (SHA256SUMS, SHA256SUMS.txt, sha256sums.txt); null when it has none.</summary>
    internal static string? SumsAsset(string releaseJson)
    {
        using var doc = JsonDocument.Parse(releaseJson);
        if (doc.RootElement.ValueKind != JsonValueKind.Object || !doc.RootElement.TryGetProperty("assets", out var assets)
            || assets.ValueKind != JsonValueKind.Array) return null;
        foreach (var asset in assets.EnumerateArray())
        {
            var name = asset.TryGetProperty("name", out var n) ? n.GetString() ?? "" : "";
            if (name.ToLowerInvariant() is "sha256sums" or "sha256sums.txt"
                && asset.TryGetProperty("browser_download_url", out var url) && url.GetString() is { Length: > 0 } u)
                return u;
        }
        return null;
    }

    /// <summary>The hashes a sha256sum list gives for <paramref name="file"/> ("hash  name" or "hash *name"), lower case.</summary>
    internal static string[] HashesFromSums(string sums, string file) =>
        Regex.Matches(sums, $@"^[ \t]*([0-9a-fA-F]{{64}})[ \t]+\*?(?:\./)?{Regex.Escape(file)}[ \t\r]*$", RegexOptions.Multiline)
            .Select(m => m.Groups[1].Value.ToLowerInvariant()).Distinct().ToArray();

    /// <summary>
    /// The hashes the release's checksum file gives for <paramref name="file"/>, read from beside the download itself
    /// (.../releases/download/TAG/SHA256SUMS.txt, or SHA256SUMS): the same release, no API. Empty when it has none.
    /// </summary>
    internal static async Task<string[]> SiblingSumsAsync(HttpClient http, string url, string file, CancellationToken ct)
    {
        foreach (var sums in SiblingSumsUrls(url))
        {
            var hashes = await SumsAsync(http, sums, file, ct);
            if (hashes.Length > 0) return hashes;
        }
        return [];
    }

    /// <summary>The checksum files a release may have beside the release file at <paramref name="url"/>.</summary>
    internal static IEnumerable<Uri> SiblingSumsUrls(string url)
    {
        if (!TryReleaseApi(url, out _, out _) || !Uri.TryCreate(url, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps)
            yield break;
        var folder = uri.GetLeftPart(UriPartial.Path);
        folder = folder[..(folder.LastIndexOf('/') + 1)];
        foreach (var name in new[] { "SHA256SUMS.txt", "SHA256SUMS", "sha256sums.txt" })
            yield return new Uri(folder + name);
    }

    /// <summary>A small checksum file's hashes for <paramref name="file"/>; empty when it is missing, too big or unreadable.</summary>
    private static async Task<string[]> SumsAsync(HttpClient http, Uri sums, string file, CancellationToken ct)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, sums);
            request.Headers.UserAgent.ParseAdd("AmericasLauncher");
            using var response = await http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct);
            if (!response.IsSuccessStatusCode || response.Content.Headers.ContentLength > 64 * 1024) return [];
            var text = await response.Content.ReadAsStringAsync(ct);
            return text.Length > 64 * 1024 ? [] : HashesFromSums(text, file);
        }
        catch (Exception ex) when (ex is HttpRequestException or IOException) { return []; }
    }

    private static async Task<string[]> PublishedAsync(HttpClient http, string api, string file, CancellationToken ct)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, api);
            request.Headers.UserAgent.ParseAdd("AmericasLauncher");
            using var response = await http.SendAsync(request, ct);
            if (!response.IsSuccessStatusCode) return [];
            var json = await response.Content.ReadAsStringAsync(ct);
            var hashes = PublishedHashes(json, file);
            if (hashes.Length > 0 || SumsAsset(json) is not { } sums) return hashes;
            // A SHA256SUMS file beside it in the same release (tequila, VODKA Linux on git.gtahub.st, whose server
            // lists no digest of its own). Only from the release's own address, and small.
            if (!Uri.TryCreate(sums, UriKind.Absolute, out var sumsUri) || !Uri.TryCreate(api, UriKind.Absolute, out var apiUri)
                || !string.Equals(sumsUri.Host, apiUri.Host.Replace("api.github.com", "github.com"), StringComparison.OrdinalIgnoreCase)
                    && !sumsUri.Host.EndsWith("githubusercontent.com", StringComparison.OrdinalIgnoreCase)
                || sumsUri.Scheme != Uri.UriSchemeHttps)
                return [];
            return await SumsAsync(http, sumsUri, file, ct);
        }
        // Offline, rate limited or an unreadable answer: the file counts as unchecked, never as passed.
        catch (Exception ex) when (ex is HttpRequestException or JsonException or IOException) { return []; }
    }

    /// <summary>
    /// Without a window to ask in, an unchecked download is refused. The launcher sets <see cref="Confirm"/> to a dialog
    /// (MainWindow), which this default stands in for in tests and on the command line.
    /// </summary>
    private static bool AskPlayer(string file, string sha256) => false;
}
