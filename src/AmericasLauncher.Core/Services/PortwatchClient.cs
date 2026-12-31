// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using static AmericasLauncher.Services.PortwatchCatalog;

namespace AmericasLauncher.Services;

internal sealed record PortwatchAsset(string Repo, string Tag, string Name, long Size, string Sha256, bool Prerelease = false)
{
    public string Label => (Prerelease ? Localizer.T("pre-release") + "  ·  " : "") + Name + "  ·  " + (Size < 1024 ? $"{Size} B"
        : Size < 1048576 ? $"{Size / 1024d:0.#} KB" : $"{Size / 1048576d:0.##} MB");
    public override string ToString() => Label;
}

internal sealed class PortwatchClient
{
    // Vice Living's photo-heavy release is already over 200 MB. Keep a bounded download while
    // allowing that package through release discovery and the verified download path.
    /// <summary>The largest mod file the launcher takes: a release download, or a file the player installs.</summary>
    internal const long MaxBytes = 512L * 1024 * 1024;
    // The outer handler answers a release check from GitHub's release pages when the API's request limit is used up.
    private static readonly HttpClient Shared = new(new GitHubRateLimitHandler(new HttpClientHandler { AllowAutoRedirect = false, UseCookies = false }));
    private readonly HttpClient _http;
    internal PortwatchClient(HttpClient? http = null) => _http = http ?? Shared;

    internal async Task<PortwatchCatalog> FetchAsync(CancellationToken token)
    {
        var file = CatalogFeedAsync("https://portwatch-vi.xyz/data/mods.json", token);
        var live = CatalogFeedAsync("https://portwatch-vi.xyz/api/lab/mods", token);
        await Task.WhenAll(file, live).ConfigureAwait(false);
        token.ThrowIfCancellationRequested();
        return Parse(await file, await live);
    }

    /// <summary>Fetches PortWatch's public, tested build leaderboard for the Launch page.</summary>
    internal async Task<IReadOnlyList<PortwatchLeaderboardBuild>> FetchLeaderboardAsync(CancellationToken token)
    {
        var feed = await JsonAsync("https://portwatch-vi.xyz/data/community.json", token).ConfigureAwait(false);
        return PortwatchLeaderboard.Parse(feed, 500);
    }

    private async Task<JsonElement> CatalogFeedAsync(string url, CancellationToken token)
    {
        // One retry: a single dropped connection or slow response should not leave the Mods page without a catalog.
        for (int attempt = 0; ; attempt++)
        {
            try
            {
                var feed = await JsonAsync(url, token).ConfigureAwait(false);
                SaveFeed(url, feed);
                return feed;
            }
            catch (Exception ex) when (!token.IsCancellationRequested &&
                ex is HttpRequestException or IOException or InvalidDataException or JsonException or OperationCanceledException)
            {
                if (attempt == 0) { await Task.Delay(1000, token).ConfigureAwait(false); continue; }
                // The last copy that came in: with the site down or blocked (a DNS filter answered with the router's
                // address), every installed mod was shown as a "local mod" without its name, category or picture.
                return LoadFeed(url); // Either feed can stand on its own during an outage.
            }
        }
    }

    /// <summary>Where the last copy of a catalog feed is kept ("mods.json", "mods" for the live feed).</summary>
    internal static string FeedFile(string url) =>
        Path.Combine(Paths.Root, "portwatch-cache", Path.GetFileNameWithoutExtension(new Uri(url).AbsolutePath) + ".json");

    private static void SaveFeed(string url, JsonElement feed)
    {
        try
        {
            var file = FeedFile(url);
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            File.WriteAllText(file + ".part", feed.GetRawText());
            File.Move(file + ".part", file, overwrite: true);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* only a copy for the next outage */ }
    }

    internal static JsonElement LoadFeed(string url)
    {
        try
        {
            var file = FeedFile(url);
            if (!File.Exists(file)) return default;
            using var doc = JsonDocument.Parse(File.ReadAllText(file));
            return doc.RootElement.Clone();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException) { return default; }
    }

    private async Task<JsonElement> JsonAsync(string url, CancellationToken token)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
        timeout.CancelAfter(TimeSpan.FromSeconds(15));
        var response = await GetAsync(new Uri(url), timeout.Token).ConfigureAwait(false);
        // A repository that was renamed or moved (VI-MP): GitHub's API answers with a redirect to the repository's new
        // id. Only that is followed, once; the shared client follows no redirects by itself.
        if (response.StatusCode is HttpStatusCode.MovedPermanently or HttpStatusCode.Found or HttpStatusCode.TemporaryRedirect
                or HttpStatusCode.PermanentRedirect && response.Headers.Location is { IsAbsoluteUri: true } moved
            && moved.Scheme == "https" && moved.IsDefaultPort && moved.UserInfo.Length == 0
            && moved.Host == "api.github.com" && new Uri(url).Host == "api.github.com")
        {
            response.Dispose();
            response = await GetAsync(moved, timeout.Token).ConfigureAwait(false);
        }
        using var _ = response;
        response.EnsureSuccessStatusCode();
        using var bytes = new MemoryStream();
        await CopyAsync(response, bytes, 5 * 1024 * 1024, null, timeout.Token).ConfigureAwait(false);
        using var doc = JsonDocument.Parse(bytes.GetBuffer().AsMemory(0, (int)bytes.Length));
        return doc.RootElement.Clone();
    }

    private async Task<HttpResponseMessage> GetAsync(Uri url, CancellationToken token)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.UserAgent.ParseAdd("AmericasLauncher");
        return await _http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, token).ConfigureAwait(false);
    }

    // Only the creator's own GitHub release can supply a package: the latest stable one, or, when the creator publishes
    // only pre-releases (GitHub then has no "latest"), the newest of those. Never follow a URL from a mod description.
    internal async Task<IReadOnlyList<PortwatchAsset>> ReleasesAsync(PortwatchMod mod, CancellationToken token)
    {
        if (!mod.CanCheckRelease || !Repository.IsMatch(mod.Repo)) return [];
        // FasterMP's GitHub repository is blocked: its client comes from its own site, checked against its SHA256SUMS.txt.
        if (FasterMpSource.IsFasterMp(mod.Id, mod.Repo)) return await FasterMpSource.ReleasesAsync(_http, mod.Repo, token).ConfigureAwait(false);
        JsonElement release;
        try
        {
            release = await JsonAsync($"https://api.github.com/repos/{mod.Repo}/releases/latest", token).ConfigureAwait(false);
            if (Flag(release, "draft") || Flag(release, "prerelease")) return [];
        }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            var list = await JsonAsync($"https://api.github.com/repos/{mod.Repo}/releases?per_page=10", token).ConfigureAwait(false);
            if (list.ValueKind != JsonValueKind.Array) return [];
            var newest = list.EnumerateArray().FirstOrDefault(r => r.ValueKind == JsonValueKind.Object && !Flag(r, "draft"));
            if (newest.ValueKind != JsonValueKind.Object) throw;   // no release at all: "No published release was found"
            release = newest;
        }
        var tag = Text(release, "tag_name", 128);
        var pre = Flag(release, "prerelease");
        if (!SafeSegment(tag)) return [];
        var result = new List<PortwatchAsset>();
        foreach (var asset in ArrayField(release, "assets"))
        {
            string name = Text(asset, "name", 180), digest = Text(asset, "digest");
            // This repository publishes a separate Character Creator and a ReVIve-only loader.
            // Neither is an install of the Vice Living mod listed by Portwatch.
            if (mod.Id.Equals("vice-living", StringComparison.OrdinalIgnoreCase)
                && mod.Repo.Equals("pictoe/vice-living", StringComparison.OrdinalIgnoreCase)
                && !name.Equals("ViceLiving.zip", StringComparison.OrdinalIgnoreCase)) continue;
            if (Text(asset, "state") != "uploaded" || !SupportedName(name) || !ValidDigest(digest) ||
                Field(asset, "size") is not { ValueKind: JsonValueKind.Number } size ||
                !size.TryGetInt64(out long length) || length is <= 0 or > MaxBytes) continue;
            result.Add(new(mod.Repo, tag, name, length, digest[7..], pre));
        }
        return ForPlatform(result, OperatingSystem.IsLinux());
    }

    /// <summary>
    /// A release with a Linux build (GTA VI Rich Presence: a native Discord bridge in a .tar.gz) and a Windows one: on
    /// Linux only the Linux build is offered, because the Windows bridge, inside Proton, cannot reach Discord on the desktop.
    /// </summary>
    internal static List<PortwatchAsset> ForPlatform(List<PortwatchAsset> assets, bool linux)
    {
        if (linux && assets.Any(a => LinuxBuild.IsMatch(a.Name)))
            assets.RemoveAll(a => WindowsBuild.IsMatch(a.Name));
        return assets;
    }

    // ---- Source code --------------------------------------------------------------------------------------------

    internal static bool CanBuildFrom(PortwatchMod mod) => mod.CanInstallFile && Repository.IsMatch(mod.Repo)
        && mod.Host is "github.com" or "codeberg.org" or "codefloe.com" or "gitlab.com";

    /// <summary>
    /// What to build: the tag of the creator's newest release (pre-releases too), else the newest tag, else the default
    /// branch. Returns the ref and whether it is a tag.
    /// </summary>
    internal async Task<(string Ref, bool Tag)> SourceRefAsync(PortwatchMod mod, CancellationToken token)
    {
        if (!CanBuildFrom(mod)) throw new InvalidDataException("The launcher cannot fetch source code from this site.");
        string api = mod.Host switch
        {
            "github.com" => $"https://api.github.com/repos/{mod.Repo}",
            "gitlab.com" => $"https://gitlab.com/api/v4/projects/{Uri.EscapeDataString(mod.Repo)}",
            _ => $"https://{mod.Host}/api/v1/repos/{mod.Repo}"
        };
        async Task<JsonElement?> TryJson(string url)
        {
            try { return await JsonAsync(url, token).ConfigureAwait(false); }
            catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound) { return null; }
        }
        var releases = await TryJson(mod.Host == "gitlab.com" ? api + "/releases?per_page=10" : api + "/releases?per_page=10").ConfigureAwait(false);
        if (releases is { ValueKind: JsonValueKind.Array } list)
            foreach (var r in list.EnumerateArray())
                if (r.ValueKind == JsonValueKind.Object && !Flag(r, "draft") && Text(r, "tag_name", 128) is { } t && SafeSegment(t)) return (t, true);
        var tags = await TryJson(mod.Host == "gitlab.com" ? api + "/repository/tags?per_page=1" : api + "/tags?per_page=1").ConfigureAwait(false);
        if (tags is { ValueKind: JsonValueKind.Array } tagList && tagList.GetArrayLength() > 0 && Text(tagList[0], "name", 128) is { } tag && SafeSegment(tag))
            return (tag, true);
        var repo = await JsonAsync(api, token).ConfigureAwait(false);
        var branch = Text(repo, "default_branch", 128);
        if (!SafeSegment(branch)) throw new InvalidDataException("The repository’s default branch cannot be read.");
        return (branch, false);
    }

    /// <summary>The source archive of <paramref name="reference"/>, as a temporary file deleted when closed.</summary>
    internal async Task<FileStream> DownloadSourceAsync(PortwatchMod mod, string reference, IProgress<long>? progress, CancellationToken token)
    {
        if (!CanBuildFrom(mod) || !SafeSegment(reference)) throw new InvalidDataException("Invalid source reference.");
        var r = Uri.EscapeDataString(reference);
        var url = new Uri(mod.Host switch
        {
            "github.com" => $"https://codeload.github.com/{mod.Repo}/zip/{r}",
            "gitlab.com" => $"https://gitlab.com/api/v4/projects/{Uri.EscapeDataString(mod.Repo)}/repository/archive.zip?sha={r}",
            _ => $"https://{mod.Host}/{mod.Repo}/archive/{r}.zip"
        });
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
        timeout.CancelAfter(TimeSpan.FromMinutes(3));
        using var response = await GetAsync(url, timeout.Token).ConfigureAwait(false);
        // No redirects: each site serves its archives from the address above.
        if ((int)response.StatusCode is >= 300 and < 400) throw new InvalidDataException("The site moved the source archive. Open the creator’s page.");
        response.EnsureSuccessStatusCode();
        var file = new FileStream(Path.Combine(Path.GetTempPath(), Path.GetRandomFileName()), FileMode.CreateNew,
            FileAccess.ReadWrite, FileShare.None, 81920, FileOptions.Asynchronous | FileOptions.DeleteOnClose);
        try
        {
            await CopyAsync(response, file, PortwatchSource.ArchiveLimit, progress, timeout.Token).ConfigureAwait(false);
            file.Position = 0;
            return file;
        }
        catch { file.Dispose(); throw; }
    }

    private static bool ValidDigest(string text) => text.Length == 71 && text.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase)
        && text[7..].All(Uri.IsHexDigit);
    private static bool SafeSegment(string s) => s.Length > 0 && s is not ("." or "..") &&
        s.All(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '-' or '.' or '+');
    private static bool SupportedName(string name) => SupportedName(name, OperatingSystem.IsLinux());

    /// <summary>A release file the launcher can install: a mod file or archive, and on Linux also a Linux build (.tar.gz).</summary>
    internal static bool SupportedName(string name, bool linux)
    {
        if (!SafeSegment(name) || NotAMod.IsMatch(name)) return false;
        bool tarball = PortwatchPackage.IsTarball(name);
        string ext = Path.GetExtension(name).ToLowerInvariant();
        // A Linux build (or any .tar.gz) installs only on Linux, and only as an archive.
        if (tarball || LinuxBuild.IsMatch(name)) return linux && (tarball || ext == ".zip");
        return ext is ".zip" or ".dll" or ".asi" or ".luau";
    }

    private static readonly Regex NotAMod = new(@"(?:^|[-_.])(sdk|macos|android|ps5|arm64|win32|x86|source|sources|src|symbols|debug|developer|installer)(?:[-_.]|$)",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    private static readonly Regex LinuxBuild = new(@"(?:^|[-_.])(linux|steamos|steamdeck)(?:[-_.]|$)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    private static readonly Regex WindowsBuild = new(@"(?:^|[-_.])(windows|win64|win)(?:[-_.]|$)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    internal async Task<FileStream> DownloadAsync(PortwatchAsset asset, IProgress<long>? progress, CancellationToken token)
    {
        if (!Repository.IsMatch(asset.Repo) || !SafeSegment(asset.Tag) || !SupportedName(asset.Name) ||
            asset.Size is <= 0 or > MaxBytes || !ValidDigest("sha256:" + asset.Sha256))
            throw new InvalidDataException("Invalid release file.");
        // FasterMP's client file comes from fastermp.app (FasterMpSource), never from a link in a mod description.
        var url = FasterMpSource.IsFasterMp(null, asset.Repo)
            ? FasterMpSource.DownloadUrl(asset.Name) ?? throw new InvalidDataException("Invalid release file.")
            : new Uri($"https://github.com/{asset.Repo}/releases/download/{Uri.EscapeDataString(asset.Tag)}/{Uri.EscapeDataString(asset.Name)}");
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
        timeout.CancelAfter(TimeSpan.FromMinutes(10));
        using var response = await AssetResponseAsync(url, timeout.Token).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        if (response.Content.Headers.ContentLength is long length && length != asset.Size)
            throw new InvalidDataException("The download size does not match the release.");
        var file = new FileStream(Path.Combine(Path.GetTempPath(), Path.GetRandomFileName()), FileMode.CreateNew,
            FileAccess.ReadWrite, FileShare.None, 81920, FileOptions.Asynchronous | FileOptions.DeleteOnClose);
        try
        {
            await CopyAsync(response, file, asset.Size, progress, timeout.Token).ConfigureAwait(false);
            file.Position = 0;
            var hash = await SHA256.HashDataAsync(file, timeout.Token).ConfigureAwait(false);
            if (file.Length != asset.Size || !Convert.ToHexString(hash).Equals(asset.Sha256, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException(FasterMpSource.IsFasterMp(null, asset.Repo)
                    ? "The download does not match the SHA-256 in fastermp.app's SHA256SUMS.txt. No files were installed."
                    : "The download does not match GitHub’s SHA-256. No files were installed.");
            file.Position = 0;
            return file;
        }
        catch { file.Dispose(); throw; }
    }

    private async Task<HttpResponseMessage> AssetResponseAsync(Uri url, CancellationToken token)
    {
        var first = await GetAsync(url, token).ConfigureAwait(false);
        if (first.IsSuccessStatusCode) return first;
        // A renamed repository (VI-MP): github.com first sends the download to the release file under the new name.
        // That one hop is followed when it is the same kind of link; the file itself still comes from GitHub's servers.
        if (first.StatusCode is HttpStatusCode.MovedPermanently or HttpStatusCode.Found or HttpStatusCode.TemporaryRedirect or HttpStatusCode.PermanentRedirect
            && first.Headers.Location is { IsAbsoluteUri: true } renamed && renamed.Scheme == "https" && renamed.IsDefaultPort
            && renamed.UserInfo.Length == 0 && renamed.Host == "github.com" && url.Host == "github.com"
            && renamed.AbsolutePath.Contains("/releases/download/", StringComparison.Ordinal)
            && renamed.AbsolutePath.EndsWith("/" + url.Segments[^1], StringComparison.Ordinal))
        {
            first.Dispose();
            first = await GetAsync(renamed, token).ConfigureAwait(false);
            if (first.IsSuccessStatusCode) return first;
        }
        using var response = first;
        var location = response.Headers.Location;
        if (response.StatusCode is not (HttpStatusCode.Redirect or HttpStatusCode.TemporaryRedirect) ||
            location == null || !location.IsAbsoluteUri || location.Scheme != "https" || !location.IsDefaultPort ||
            location.UserInfo.Length != 0 || location.Host is not ("release-assets.githubusercontent.com" or "objects.githubusercontent.com"))
        {
            if ((int)response.StatusCode >= 400) response.EnsureSuccessStatusCode();
            throw new InvalidDataException("Expected a GitHub release download.");
        }
        return await GetAsync(location, token).ConfigureAwait(false);
    }

    private static async Task CopyAsync(HttpResponseMessage response, Stream output, long limit, IProgress<long>? progress, CancellationToken token)
    {
        if (response.Content.Headers.ContentLength > limit) throw new InvalidDataException("The download is too large.");
        using var input = await response.Content.ReadAsStreamAsync(token).ConfigureAwait(false);
        var buffer = new byte[81920];
        int n;
        while ((n = await input.ReadAsync(buffer, token).ConfigureAwait(false)) > 0)
        {
            if (n > limit - output.Position) throw new InvalidDataException("The download is too large.");
            await output.WriteAsync(buffer.AsMemory(0, n), token).ConfigureAwait(false);
            progress?.Report(output.Position);
        }
        if (response.Content.Headers.ContentLength is long length && output.Position != length)
            throw new InvalidDataException("The download was incomplete.");
    }
}
