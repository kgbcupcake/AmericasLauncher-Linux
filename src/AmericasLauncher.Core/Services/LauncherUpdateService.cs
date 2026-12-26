// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.Formats.Tar;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;

namespace AmericasLauncher.Services;

public sealed record LauncherUpdateResult(
    bool HasRelease,
    bool IsUpdateAvailable,
    string? LatestVersion,
    string? ReleaseUrl,
    string? DownloadUrl,
    string? ReleaseNotes,
    string Message,
    long AssetSize = 0,
    string? Sha256 = null,
    string? AssetName = null,
    string? ManifestUrl = null,
    string? SignatureUrl = null);

/// <summary>
/// Self-update from the GitHub releases of <see cref="Repository"/>: on Windows the win-x64 zip release.yml publishes
/// (AmericasLauncher.exe plus Data\), on Linux the linux-x64 .tar.gz (AmericasLauncher plus Data/; a tar keeps the
/// executable bit).
/// A running exe can't be overwritten but it can be renamed, so the files are swapped in place: each old file
/// becomes *.update-old and the new one is copied next to it (rolled back if a copy fails half way). The new
/// version is then started with "--wait-pid &lt;pid&gt;"; once this process has exited it deletes the *.update-old files.
/// Portable installs also keep their settings next to the launcher. Updates leave that folder and its marker alone.
/// </summary>
public sealed class LauncherUpdateService
{
    /// <summary>
    /// Version of the running launcher. It is read from the assembly, which gets it from
    /// &lt;Version&gt; in the .csproj (the release workflow sets it from the git tag),
    /// so it can never get out of sync with the release.
    /// </summary>
    public static readonly string CurrentVersionString = GetCurrentVersion();

    private static string GetCurrentVersion()
    {
        var assembly = typeof(LauncherUpdateService).Assembly;
        return CurrentVersionFrom(assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion,
            assembly.GetName().Version);
    }

    /// <summary>
    /// The version a build calls itself. The assembly version has no room for "-rc.1" (2.2.18-rc.1 builds as
    /// 2.2.18.0), so the informational version, which keeps it, comes first; its "+commit" part is dropped.
    /// </summary>
    internal static string CurrentVersionFrom(string? informational, Version? assembly)
    {
        if (LauncherVersion.TryParse(informational, out var parsed)) return parsed.ToString();
        return assembly == null ? "0.0.0" : $"{assembly.Major}.{assembly.Minor}.{Math.Max(assembly.Build, 0)}";
    }

    /// <summary>
    /// "owner/name" of the GitHub repository the releases come from: set at build time (UpdateRepository in
    /// src/Directory.Build.props; the release workflow passes the repository that builds the release).
    /// </summary>
    public static readonly string Repository =
        typeof(LauncherUpdateService).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
            .FirstOrDefault(a => a.Key == "UpdateRepository")?.Value is { Length: > 0 } repo ? repo : "isaac-btw/AmericasLauncher";

    /// <summary>The repository's page on GitHub.</summary>
    public static string RepositoryUrl => $"https://github.com/{Repository}";

    private static string LatestReleaseApi => $"https://api.github.com/repos/{Repository}/releases/latest";

    /// <summary>The newest releases, prereleases included (GitHub lists them newest first; drafts only for its owners).</summary>
    private static string ReleaseListApi => $"https://api.github.com/repos/{Repository}/releases?per_page=100";
    private static readonly string ExeName = OperatingSystem.IsWindows() ? "AmericasLauncher.exe" : "AmericasLauncher";

    /// <summary>
    /// The web page redirects to /releases/tag/&lt;tag&gt; of the newest release. github.com pages are not counted
    /// against the API's rate limit, so this is the fallback when the API answers 403/429.
    /// </summary>
    private static string LatestReleasePage => $"https://github.com/{Repository}/releases/latest";
    private const string OldSuffix = ".update-old";
    private const string StageSuffix = ".new";

    private static void TryDelete(string path)
    {
        try { if (File.Exists(path)) File.Delete(path); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
    }

    /// <summary>"--wait-pid &lt;pid&gt;": the updated launcher waits for the old one to exit, then cleans up.</summary>
    public const string WaitPidArg = "--wait-pid";

    private static readonly HttpClient Http = CreateClient();

    private static HttpClient CreateClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromMinutes(10) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd($"AmericasLauncher/{CurrentVersionString}");
        client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
        return client;
    }

    private static string DataDir => Paths.Root;

    /// <summary>The *.update-old files the last update left behind, deleted on the next start.</summary>
    private static string CleanupListPath => Path.Combine(DataDir, "update-cleanup.txt");

    /// <summary>
    /// The folder of the real exe on disk. Environment.ProcessPath is correct for single-file publish too,
    /// where AppContext.BaseDirectory can point to a temp extraction folder.
    /// </summary>
    public static string InstallDir
    {
        get
        {
            var exe = Environment.ProcessPath;
            if (string.IsNullOrEmpty(exe) || !File.Exists(exe)) exe = Path.Combine(AppContext.BaseDirectory, ExeName);
            return Path.GetDirectoryName(exe)!;
        }
    }

    /// <summary>
    /// The AppImage file this launcher was started from, or null. The AppImage runtime puts its file in APPIMAGE and
    /// the folder it is mounted at in APPDIR; both are passed on to every program started from it, so they only
    /// count when this exe really lies in that folder (a launcher started from another AppImage's terminal is not one).
    /// </summary>
    public static string? AppImagePath => AppImageOf(
        Environment.GetEnvironmentVariable("APPIMAGE"), Environment.GetEnvironmentVariable("APPDIR"), Environment.ProcessPath);

    internal static string? AppImageOf(string? appImage, string? appDir, string? exe)
    {
        if (string.IsNullOrWhiteSpace(appImage) || string.IsNullOrWhiteSpace(appDir) || string.IsNullOrEmpty(exe)) return null;
        var dir = appDir.TrimEnd('/') + "/";
        return exe.StartsWith(dir, StringComparison.Ordinal) && Path.IsPathRooted(appImage) ? appImage : null;
    }

    /// <summary>
    /// False when running from the source tree (dotnet run / bin\Debug): installing there would overwrite the build
    /// output, so the update opens the release page instead. Also false when the install folder cannot be written
    /// (e.g. a system-wide install on Linux, which the package manager updates).
    /// </summary>
    public static bool CanSelfUpdate
    {
        get
        {
            for (var dir = new DirectoryInfo(InstallDir); dir != null; dir = dir.Parent)
                if (File.Exists(Path.Combine(dir.FullName, "AmericasLauncher.csproj"))) return false;
            try
            {
                // An AppImage is replaced as one file: the folder it lies in has to be writable, not the one inside it.
                var folder = AppImagePath is { } image ? Path.GetDirectoryName(image)! : InstallDir;
                var probe = Path.Combine(folder, ".update-probe");
                File.WriteAllText(probe, "");
                File.Delete(probe);
                return true;
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return false; }
        }
    }

    /// <summary>
    /// Looks for a newer launcher. Stable (the default) asks GitHub for its latest release, which is never a draft or a
    /// prerelease. <paramref name="releaseCandidates"/> also offers release candidates (vX.Y.Z-rc.N): the whole release
    /// list is read and the highest eligible version is chosen by version order, not by list position. Both channels go
    /// through the same signature and hash checks when the update is installed.
    /// </summary>
    public async Task<LauncherUpdateResult> CheckForUpdateAsync(CancellationToken ct = default, bool releaseCandidates = false)
    {
        using var resp = await Http.GetAsync(releaseCandidates ? ReleaseListApi : LatestReleaseApi, ct);
        if (resp.StatusCode == HttpStatusCode.NotFound) return NoRelease();

        if (resp.StatusCode is HttpStatusCode.Forbidden or HttpStatusCode.TooManyRequests)
        {
            var reset = RateLimitResetNote(resp);
            LogProblem($"update check: the GitHub API answered {(int)resp.StatusCode}{reset}, using the release page instead");
            try
            {
                // The page only names the latest stable release, so the fallback never offers a release candidate.
                var stable = await CheckViaReleasePageAsync(ct);
                return releaseCandidates && stable.HasRelease
                    ? stable with { Message = stable.Message + " Release candidates could not be checked: GitHub's request limit was reached." }
                    : stable;
            }
            catch (Exception ex) when ((ex is HttpRequestException or TaskCanceledException) && !ct.IsCancellationRequested)
            {
                LogProblem("update check: the release page fallback failed: " + ex.Message);
                throw new HttpRequestException(
                    $"GitHub's request limit for this network was reached{reset}. Please try again later.", ex, resp.StatusCode);
            }
        }

        resp.EnsureSuccessStatusCode();
        using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync(ct));
        if (releaseCandidates)
        {
            if (doc.RootElement.ValueKind != JsonValueKind.Array) throw new JsonException("GitHub's release list is not a list.");
            return PickRelease(doc.RootElement, releaseCandidates: true) is { } picked ? FromRelease(picked) : NoRelease();
        }
        // /releases/latest is never a draft or a prerelease; checked again so a stable launcher cannot take one.
        return PickRelease(doc.RootElement, releaseCandidates: false) is { } latest ? FromRelease(latest) : NoRelease();
    }

    /// <summary>
    /// The release a channel takes from one release (/releases/latest) or a list (/releases): never a draft; Stable only
    /// stable versions the host does not mark as prereleases; Release Candidate also vX.Y.Z-rc.N tags. A prerelease
    /// with a stable-looking tag, or a tag of another kind (beta, alpha, ...), is not taken by either. The newest by
    /// version order wins.
    /// </summary>
    internal static JsonElement? PickRelease(JsonElement releases, bool releaseCandidates)
    {
        var list = releases.ValueKind == JsonValueKind.Array ? releases.EnumerateArray().ToArray() : [releases];
        JsonElement? best = null;
        LauncherVersion bestVersion = default;
        foreach (var release in list)
        {
            if (release.ValueKind != JsonValueKind.Object || Flag(release, "draft")) continue;
            if (!LauncherVersion.TryParse(Str(release, "tag_name"), out var version)) continue;
            var prerelease = Flag(release, "prerelease");
            var eligible = version.IsReleaseCandidate ? releaseCandidates : !prerelease;
            if (!eligible) continue;
            if (best == null || version > bestVersion) (best, bestVersion) = (release, version);
        }
        return best;
    }

    /// <summary>
    /// Every launcher version the repository offers for this system, newest first: stable releases and release
    /// candidates, never drafts or other prereleases. For Settings > Launcher version, where any of them can be installed
    /// (an update, a release candidate to test, or an older version to go back to). Installing one goes through
    /// <see cref="DownloadAndApplyUpdateAsync"/> with the same signature and hash checks as any update.
    /// </summary>
    public async Task<IReadOnlyList<LauncherUpdateResult>> ListVersionsAsync(CancellationToken ct = default)
    {
        using var resp = await Http.GetAsync(ReleaseListApi, ct);
        if (resp.StatusCode == HttpStatusCode.NotFound) return [];
        if (resp.StatusCode is HttpStatusCode.Forbidden or HttpStatusCode.TooManyRequests)
            throw new HttpRequestException($"GitHub's request limit for this network was reached{RateLimitResetNote(resp)}. Please try again later.",
                null, resp.StatusCode);
        resp.EnsureSuccessStatusCode();
        using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync(ct));
        if (doc.RootElement.ValueKind != JsonValueKind.Array) throw new JsonException("GitHub's release list is not a list.");
        return InstallableReleases(doc.RootElement).Select(FromRelease).ToList();
    }

    /// <summary>The releases <see cref="ListVersionsAsync"/> offers, newest version first (not list order).</summary>
    internal static IEnumerable<JsonElement> InstallableReleases(JsonElement releases)
    {
        var found = new List<(JsonElement Release, LauncherVersion Version)>();
        foreach (var release in releases.EnumerateArray())
        {
            if (release.ValueKind != JsonValueKind.Object || Flag(release, "draft")) continue;
            if (!LauncherVersion.TryParse(Str(release, "tag_name"), out var version)) continue;
            // A release candidate, or a stable release the host does not mark as a prerelease. Nothing else.
            if (!version.IsReleaseCandidate && Flag(release, "prerelease")) continue;
            if (found.Any(f => f.Version.CompareTo(version) == 0)) continue;
            found.Add((release, version));
        }
        return found.OrderByDescending(f => f.Version).Select(f => f.Release);
    }

    private static bool Flag(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.True;

    /// <summary>The update details of one release from the API: this system's download, its digest, the signed metadata.</summary>
    private static LauncherUpdateResult FromRelease(JsonElement root)
    {
        var tag = Str(root, "tag_name")?.Trim() ?? "";
        var url = Str(root, "html_url");
        var notes = Str(root, "body");
        var asset = FindAsset(root, OperatingSystem.IsWindows(), AppImagePath != null);
        var downloadUrl = asset is { } a ? Str(a, "browser_download_url") : null;
        long size = asset is { } s && s.TryGetProperty("size", out var sizeEl) && sizeEl.TryGetInt64(out var n) ? n : 0;
        // GitHub adds "digest": "sha256:<hex>" to every asset; the download is checked against it.
        var digest = asset is { } d ? Str(d, "digest") : null;
        var sha256 = digest != null && digest.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase)
            ? digest[7..].ToLowerInvariant()
            : null;

        string? ReleaseAssetUrl(string name) => root.TryGetProperty("assets", out var assets) && assets.ValueKind == JsonValueKind.Array
            ? assets.EnumerateArray().Where(a => Str(a, "name") == name).Select(a => Str(a, "browser_download_url")).FirstOrDefault()
            : null;

        return Compare(tag, url, downloadUrl, notes, size, sha256, asset is { } chosen ? Str(chosen, "name") : null,
            ReleaseAssetUrl(LauncherReleaseSignature.ManifestName), ReleaseAssetUrl(LauncherReleaseSignature.SignatureName));
    }

    /// <summary>
    /// The same check without the API: the tag comes from where the release page redirects to, and the download is the
    /// one release.yml uploads for this system (see AssetName). A HEAD request tells whether it is there
    /// yet and its size. Signed releases also fetch the manifest and signature by their fixed asset names;
    /// the API's asset digest is not available through this fallback.
    /// </summary>
    private static async Task<LauncherUpdateResult> CheckViaReleasePageAsync(CancellationToken ct)
    {
        Uri? page;
        using (var req = HeadRequest(LatestReleasePage, "text/html"))
        using (var resp = await Http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct))
        {
            if (resp.StatusCode == HttpStatusCode.NotFound) return NoRelease();
            resp.EnsureSuccessStatusCode();
            page = resp.RequestMessage?.RequestUri;
        }

        // Without any release, GitHub redirects to /releases instead of /releases/tag/<tag>.
        const string marker = "/releases/tag/";
        var path = page?.AbsolutePath ?? "";
        var at = path.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
        if (page == null || at < 0) return NoRelease();
        var tag = Uri.UnescapeDataString(path[(at + marker.Length)..].Trim('/'));
        if (tag.Length == 0) return NoRelease();

        var escapedTag = Uri.EscapeDataString(tag);
        var zipUrl = $"https://github.com/{Repository}/releases/download/{escapedTag}/{AssetName(escapedTag, OperatingSystem.IsWindows(), AppImagePath != null)}";
        string? downloadUrl = null;
        long size = 0;
        using (var req = HeadRequest(zipUrl, "*/*"))
        using (var resp = await Http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct))
        {
            // Not there yet (the release workflow is still uploading it): reported like a release without its zip.
            if (resp.IsSuccessStatusCode)
            {
                downloadUrl = zipUrl;
                size = resp.Content.Headers.ContentLength ?? 0;
            }
        }

        var assetName = AssetName(escapedTag, OperatingSystem.IsWindows(), AppImagePath != null);
        var releaseBase = $"https://github.com/{Repository}/releases/download/{escapedTag}/";
        return Compare(tag, page.GetLeftPart(UriPartial.Path), downloadUrl, null, size, null, assetName,
            LauncherReleaseSignature.RequiresSignature(tag) ? releaseBase + LauncherReleaseSignature.ManifestName : null,
            LauncherReleaseSignature.RequiresSignature(tag) ? releaseBase + LauncherReleaseSignature.SignatureName : null);
    }

    /// <summary>
    /// The file name release.yml gives this system's download, the same one <see cref="FindAsset"/> picks from the
    /// API: the AppImage, the linux-x64 .tar.gz, or (Windows) the win-x64 zip.
    /// </summary>
    internal static string AssetName(string tag, bool windows, bool appImage) =>
        appImage ? $"AmericasLauncher-{tag}-x86_64.AppImage"
        : windows ? $"AmericasLauncher-{tag}-win-x64.zip"
        : $"AmericasLauncher-{tag}-linux-x64.tar.gz";

    /// <summary>
    /// A HEAD request to github.com. It sets its own Accept header: the client's default (the API's JSON type)
    /// makes some github.com pages answer 406.
    /// </summary>
    private static HttpRequestMessage HeadRequest(string url, string accept)
    {
        var req = new HttpRequestMessage(HttpMethod.Head, url);
        req.Headers.Accept.ParseAdd(accept);
        return req;
    }

    private static LauncherUpdateResult NoRelease() => new(
        HasRelease: false,
        IsUpdateAvailable: false,
        LatestVersion: null,
        ReleaseUrl: null,
        DownloadUrl: null,
        ReleaseNotes: null,
        Message: $"No releases published yet (current: v{CurrentVersionString}).");

    private static LauncherUpdateResult Compare(string tag, string? url, string? downloadUrl, string? notes, long size, string? sha256,
        string? assetName, string? manifestUrl, string? signatureUrl)
    {
        LauncherUpdateResult Result(bool available, string message) =>
            new(true, available, tag, url, downloadUrl, notes, message, size, sha256, assetName, manifestUrl, signatureUrl);

        return Result(IsNewer(tag, CurrentVersionString) is { } newer && newer, Describe(tag, CurrentVersionString));
    }

    /// <summary>Whether <paramref name="tag"/> is newer than <paramref name="current"/>; null when either is not a launcher version.</summary>
    internal static bool? IsNewer(string? tag, string? current) =>
        LauncherVersion.TryParse(tag, out var remote) && LauncherVersion.TryParse(current, out var mine) ? remote > mine : null;

    /// <summary>
    /// The status line. Never an offer to go back: a release candidate newer than the newest stable release stays
    /// installed (after a switch back to Stable) until a stable release passes it.
    /// </summary>
    internal static string Describe(string tag, string current) => IsNewer(tag, current) switch
    {
        true => $"Update available: {tag} (current: v{current}).",
        false when LauncherVersion.TryParse(current, out var mine) && mine.IsReleaseCandidate
                   && LauncherVersion.TryParse(tag, out var remote) && remote < mine
            => $"You are on release candidate v{current}, newer than {tag}. It stays until a newer release comes out.",
        false => $"You are up to date (v{current}).",
        null => $"Latest release: {tag} (current: v{current}).",
    };

    /// <summary>" (resets at 14:05)" from the X-RateLimit-Reset header (Unix seconds), or "" when it is missing.</summary>
    private static string RateLimitResetNote(HttpResponseMessage resp)
    {
        if (resp.Headers.TryGetValues("X-RateLimit-Reset", out var values) &&
            long.TryParse(values.FirstOrDefault(), out var unix))
            return $" (resets at {DateTimeOffset.FromUnixTimeSeconds(unix).ToLocalTime():HH:mm})";
        return "";
    }

    /// <summary>
    /// The download for this system. Windows: the win-x64 zip, or any zip (pre-v1.7.0 single-asset releases).
    /// Linux: only the linux-x64 .tar.gz (a release without one has no Linux build: never the Windows zip).
    /// </summary>
    /// <remarks>A launcher that runs as an AppImage takes the release's .AppImage, and nothing else.</remarks>
    internal static JsonElement? FindAsset(JsonElement release, bool windows, bool appImage = false)
    {
        if (!release.TryGetProperty("assets", out var assets) || assets.ValueKind != JsonValueKind.Array) return null;
        JsonElement? anyZip = null;
        foreach (var asset in assets.EnumerateArray())
        {
            var name = Str(asset, "name") ?? "";
            if (Str(asset, "browser_download_url") == null) continue;
            if (appImage)
            {
                if (name.EndsWith(".AppImage", StringComparison.OrdinalIgnoreCase)) return asset;
                continue;
            }
            if (!windows)
            {
                if (name.Contains("linux-x64", StringComparison.OrdinalIgnoreCase) && name.EndsWith(".tar.gz", StringComparison.OrdinalIgnoreCase))
                    return asset;
                continue;
            }
            if (!name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)) continue;
            if (name.Contains("win-x64", StringComparison.OrdinalIgnoreCase)) return asset;
            anyZip ??= asset;
        }
        return anyZip;
    }

    private static string? Str(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;


    /// <summary>Writes an update problem to %LocalAppData%\AmericasLauncher\update.log. Never throws.</summary>
    public static void LogProblem(string text)
    {
        try
        {
            Directory.CreateDirectory(DataDir);
            File.AppendAllText(Path.Combine(DataDir, "update.log"), $"[{DateTime.Now}] v{CurrentVersionString}: {text}{Environment.NewLine}");
        }
        catch { /* logging must never break the launcher */ }
    }

    /// <summary>
    /// Downloads the release package, verifies its signature (for signed releases), size, and SHA-256,
    /// then swaps the files in place and starts the new version.
    /// The caller shuts the launcher down when this returns. On any failure the old version stays as it was.
    /// </summary>
    /// <param name="beforeInstall">
    /// Awaited once the download is checked and unpacked, before any file of the install is touched. The caller waits
    /// in it until the launcher can be closed, because the launcher restarts right after the files are swapped.
    /// </param>
    public async Task DownloadAndApplyUpdateAsync(LauncherUpdateResult release, Action<string> onStatus,
        CancellationToken ct = default, Func<Task>? beforeInstall = null)
    {
        if (string.IsNullOrWhiteSpace(release.DownloadUrl))
            throw new InvalidOperationException("This release has no download yet.");

        // A new folder only this user can open (the temp folder is shared on Linux): nobody else can put files
        // into what is about to be installed.
        var work = Directory.CreateTempSubdirectory("AmericasLauncherUpdate-").FullName;
        try
        {
            await DownloadAndApplyAsync(release, work, onStatus, ct, beforeInstall);
        }
        finally
        {
            try { Directory.Delete(work, recursive: true); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* %TEMP%, harmless */ }
        }
    }

    private static async Task DownloadAndApplyAsync(LauncherUpdateResult release, string work, Action<string> onStatus, CancellationToken ct, Func<Task>? beforeInstall = null)
    {
        var zip = Path.Combine(work, OperatingSystem.IsWindows() ? "update.zip" : "update.tar.gz");
        string? signedHash = null;
        if (LauncherReleaseSignature.RequiresSignature(release.LatestVersion) ||
            release.ManifestUrl != null || release.SignatureUrl != null)
        {
            if (string.IsNullOrWhiteSpace(release.ManifestUrl) || string.IsNullOrWhiteSpace(release.SignatureUrl) ||
                string.IsNullOrWhiteSpace(release.AssetName) || string.IsNullOrWhiteSpace(release.LatestVersion))
                throw new InvalidDataException("This release is missing its signed manifest or signature.");
            onStatus("Verifying signed release...");
            var manifest = await DownloadSmallAssetAsync(release.ManifestUrl, 64 * 1024, ct);
            var signature = await DownloadSmallAssetAsync(release.SignatureUrl, 64, ct);
            signedHash = LauncherReleaseSignature.Verify(manifest, signature, release.LatestVersion,
                LauncherReleaseSignature.Platform(OperatingSystem.IsWindows(), AppImagePath != null), release.AssetName);
        }

        onStatus("Downloading update...");
        using (var resp = await Http.GetAsync(release.DownloadUrl, HttpCompletionOption.ResponseHeadersRead, ct))
        {
            resp.EnsureSuccessStatusCode();
            var total = resp.Content.Headers.ContentLength ?? release.AssetSize;
            await using var source = await resp.Content.ReadAsStreamAsync(ct);
            await using var file = File.Create(zip);
            var buffer = new byte[81920];
            long done = 0;
            var lastPercent = -1;
            int read;
            while ((read = await source.ReadAsync(buffer, ct)) > 0)
            {
                await file.WriteAsync(buffer.AsMemory(0, read), ct);
                done += read;
                var percent = total > 0 ? (int)(done * 100 / total) : -1;
                if (percent >= 0 && percent != lastPercent)
                {
                    lastPercent = percent;
                    onStatus($"Downloading update... {percent}%");
                }
            }
        }

        onStatus("Checking the download...");
        if (release.AssetSize > 0 && new FileInfo(zip).Length != release.AssetSize)
            throw new InvalidDataException("The download is incomplete.");
        if (release.Sha256 != null)
        {
            await using var file = File.OpenRead(zip);
            var hash = Convert.ToHexString(await SHA256.HashDataAsync(file, ct)).ToLowerInvariant();
            if (hash != release.Sha256) throw new InvalidDataException("The download does not match the release checksum.");
        }
        if (signedHash != null) await LauncherReleaseSignature.CheckPackageHashAsync(zip, signedHash, ct);

        if (AppImagePath is { } image)
        {
            // The new file takes the old one's place; the launcher that runs keeps the old one open until it closes.
            onStatus("Installing update...");
            await Task.Run(() =>
            {
                var part = image + ".part";
                File.Copy(zip, part, overwrite: true);
                if (!OperatingSystem.IsWindows()) MakeExecutable(part);
                File.Move(part, image, overwrite: true);
            }, ct);
            onStatus("Restarting launcher...");
            var start = new ProcessStartInfo(image, $"{WaitPidArg} {Environment.ProcessId}") { UseShellExecute = false };
            // The new launcher finds its own place: not the old one's, which is gone when this one closes.
            foreach (var name in new[] { "APPIMAGE", "APPDIR", "ARGV0", "OWD" }) start.Environment.Remove(name);
            Process.Start(start);
            return;
        }

        onStatus("Extracting update...");
        var staging = Path.Combine(work, "files");
        await Task.Run(() => Extract(zip, staging), ct);
        var newRoot = FindAppRoot(staging) ?? throw new InvalidDataException(
            $"{ExeName} was not found in the download. The wrong platform's build may have been downloaded. Please update manually.");

        if (beforeInstall != null) await beforeInstall();

        onStatus("Installing update...");
        var installDir = InstallDir;
        await Task.Run(() => Apply(newRoot, installDir), ct);
        if (!OperatingSystem.IsWindows()) MakeExecutable(Path.Combine(installDir, ExeName));

        onStatus("Restarting launcher...");
        Process.Start(new ProcessStartInfo(Path.Combine(installDir, ExeName), $"{WaitPidArg} {Environment.ProcessId}")
        {
            UseShellExecute = false,
            WorkingDirectory = installDir,
        });
    }

    private static async Task<byte[]> DownloadSmallAssetAsync(string url, int limit, CancellationToken ct)
    {
        using var response = await Http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct);
        response.EnsureSuccessStatusCode();
        if (response.Content.Headers.ContentLength > limit)
            throw new InvalidDataException("The signed release metadata is too large.");
        await using var source = await response.Content.ReadAsStreamAsync(ct);
        using var output = new MemoryStream();
        var buffer = new byte[8192];
        int count;
        while ((count = await source.ReadAsync(buffer, ct)) > 0)
        {
            if (output.Length + count > limit) throw new InvalidDataException("The signed release metadata is too large.");
            output.Write(buffer, 0, count);
        }
        return output.ToArray();
    }

    /// <summary>Unpacks a release download: a .tar.gz (Linux, keeps the file modes) or a zip (Windows).</summary>
    internal static void Extract(string package, string staging)
    {
        Directory.CreateDirectory(staging);
        if (package.EndsWith(".tar.gz", StringComparison.OrdinalIgnoreCase))
        {
            using var file = File.OpenRead(package);
            using var gzip = new GZipStream(file, CompressionMode.Decompress);
            TarFile.ExtractToDirectory(gzip, staging, overwriteFiles: true);
        }
        else
        {
            ZipFile.ExtractToDirectory(package, staging);
        }
    }

    // File.Copy keeps the mode, but an exe from an older install or an odd archive must still start.
    [System.Runtime.Versioning.UnsupportedOSPlatform("windows")]
    private static void MakeExecutable(string exe)
    {
        if (!File.Exists(exe)) return;
        File.SetUnixFileMode(exe, File.GetUnixFileMode(exe) | UnixFileMode.UserExecute | UnixFileMode.GroupExecute | UnixFileMode.OtherExecute);
    }

    /// <summary>The download has the files at its root; tolerate one wrapping folder.</summary>
    internal static string? FindAppRoot(string staging)
    {
        if (File.Exists(Path.Combine(staging, ExeName))) return staging;
        var dirs = Directory.GetDirectories(staging);
        return dirs.Length == 1 && File.Exists(Path.Combine(dirs[0], ExeName)) ? dirs[0] : null;
    }

    /// <summary>
    /// Copies the new files over the install folder. A file that exists (the running exe too) is renamed to
    /// *.update-old first; if any step fails, everything done so far is put back and the error is rethrown.
    /// </summary>
    internal static void Apply(string newRoot, string installDir)
    {
        var sources = Directory.EnumerateFiles(newRoot, "*", SearchOption.AllDirectories).Where(source =>
        {
            var relative = Path.GetRelativePath(newRoot, source);
            return !relative.Equals(Paths.PortableMarker, StringComparison.OrdinalIgnoreCase)
                && !relative.StartsWith(Paths.PortableFolder + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);
        }).ToList();

        var incomingList = Path.Combine(newRoot, "Data", "runners.json");
        if (File.Exists(incomingList))
        {
            if (ConfigService.ParseRunners(File.ReadAllText(incomingList)) == null)
                throw new InvalidDataException("The update contains an invalid runner list.");
            // The new exe compares its own embedded copy with .shipped at startup and backs up edits only
            // if the list changed. Swapping this file now would discard edits even on an unrelated update.
            if (File.Exists(Path.Combine(installDir, "Data", "runners.json")))
                sources.RemoveAll(p => p.Equals(incomingList, StringComparison.OrdinalIgnoreCase));
        }

        // Phase 1: copy every new file to "<target>.new" next to its target. The installed files are not touched here,
        // so a crash in this phase leaves a working install (only stray .new files, removed below on the next run).
        var staged = new List<string>();
        try
        {
            foreach (var source in sources)
            {
                var target = Path.Combine(installDir, Path.GetRelativePath(newRoot, source));
                Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                var stage = target + StageSuffix;
                File.Copy(source, stage, overwrite: true);
                staged.Add(stage);
                if (new FileInfo(source).Length != new FileInfo(stage).Length)
                    throw new IOException($"The copy of {Path.GetFileName(source)} is incomplete.");
            }
        }
        catch
        {
            foreach (var stage in staged) TryDelete(stage);
            throw;
        }

        // Phase 2: swap them in. Each old file becomes *.update-old, so it can be put back if something fails.
        var done = new List<(string Target, string? Old)>();
        try
        {
            foreach (var source in sources)
            {
                var target = Path.Combine(installDir, Path.GetRelativePath(newRoot, source));
                string? old = null;
                if (File.Exists(target))
                {
                    old = target + OldSuffix;
                    if (File.Exists(old)) File.Delete(old);
                    File.Move(target, old);   // works for the running exe too
                }
                done.Add((target, old));
                File.Move(target + StageSuffix, target);
            }

        }
        catch
        {
            foreach (var stage in staged) TryDelete(stage);
            for (var i = done.Count - 1; i >= 0; i--)
            {
                var (target, old) = done[i];
                try
                {
                    if (File.Exists(target)) File.Delete(target);
                    if (old != null) File.Move(old, target);
                }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
            }
            throw;
        }

        // remembered so the next start deletes them (only these: the install folder may be a shared one)
        try
        {
            Directory.CreateDirectory(DataDir);
            File.AppendAllLines(CleanupListPath, done.Where(d => d.Old != null).Select(d => d.Old!));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* only leaves *.update-old files */ }
    }

    /// <summary>
    /// After a self-update: waits for the old process ("--wait-pid &lt;pid&gt;") to exit, so the settings it saves
    /// while closing are the ones this one loads, then deletes the *.update-old files it left (in the background).
    /// Never throws; a file still in use is tried again on the next start.
    /// </summary>
    public static void FinishUpdate(string[] args)
    {
        var i = Array.IndexOf(args, WaitPidArg);
        if (i >= 0 && i + 1 < args.Length && int.TryParse(args[i + 1], out var pid))
        {
            try
            {
                using var old = Process.GetProcessById(pid);
                old.WaitForExit(10000);
            }
            catch (Exception e) when (e is ArgumentException or InvalidOperationException) { /* already gone */ }
        }
        if (!File.Exists(CleanupListPath)) return;

        _ = Task.Run(() =>
        {
            try
            {

                var left = new List<string>();
                foreach (var file in File.ReadAllLines(CleanupListPath).Where(l => l.EndsWith(OldSuffix, StringComparison.OrdinalIgnoreCase)).Distinct())
                {
                    // A portable launcher may now be on a different drive or next to a different installation.
                    if (!Path.IsPathFullyQualified(file) || !Path.GetFullPath(file).StartsWith(
                            Path.TrimEndingDirectorySeparator(InstallDir) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)) continue;
                    try { if (File.Exists(file)) File.Delete(file); }
                    catch (Exception e) when (e is IOException or UnauthorizedAccessException) { left.Add(file); }
                }
                if (left.Count == 0) File.Delete(CleanupListPath);
                else File.WriteAllLines(CleanupListPath, left);
            }
            catch (Exception e) { LogProblem("update cleanup failed: " + e.Message); }
        });
    }
}
