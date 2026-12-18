// SPDX-License-Identifier: GPL-2.0-only
using System.Security.Cryptography;
using System.Text.Json;

namespace AmericasLauncher.Services;

/// <summary>
/// VIctory Suspect (git.victorybogdy.com/victory-bogdy/victory-suspect, victorybogdy.com/en/suspect): an NVIDIA-only
/// edition of VIctory - Bogdy with its own Windows launcher. That launcher does the rest itself (game folder, engine
/// download, NVIDIA's Streamline files, driver profile), so this launcher only fetches it: the newest "v" release's
/// VIctory-Suspect-Launcher.exe, checked against the release's SHA256SUMS.txt, kept in <see cref="Dir"/> with the tag it
/// came from. It is a single portable program, never re-hosted here. On Linux it runs in the runners' Wine prefix.
/// </summary>
public static class SuspectPackage
{
    public const string Repo = "victory-bogdy/victory-suspect";
    public const string Site = "https://git.victorybogdy.com";
    public const string PageUrl = Site + "/" + Repo;
    public const string ReleasesUrl = PageUrl + "/releases";
    public const string ReleasesApi = Site + "/api/v1/repos/" + Repo + "/releases?limit=20";
    public const string Website = "https://victorybogdy.com/en/suspect/releases";
    public const string Exe = "VIctory-Suspect-Launcher.exe";
    public const string SumsName = "SHA256SUMS.txt";
    public const string VersionFile = "installed-version.txt";

    public sealed record Release(string Tag, string ExeUrl, long Size, string SumsUrl);

    /// <summary>Where the launcher is kept: AmericasLauncher's own folder, suspect\.</summary>
    public static string Dir => Path.Combine(Paths.Root, "suspect");

    public static string ExePath => Path.Combine(Dir, Exe);

    /// <summary>The tag the kept launcher came from, or null when there is none.</summary>
    public static string? InstalledTag
    {
        get
        {
            try
            {
                if (!File.Exists(ExePath)) return null;
                var path = Path.Combine(Dir, VersionFile);
                var tag = File.Exists(path) ? File.ReadAllText(path).Trim() : "";
                return tag.Length == 0 ? null : tag;
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }
        }
    }

    /// <summary>
    /// The newest stable release of a Gitea release list that has the launcher and SHA256SUMS.txt, both on the project's
    /// own release page. Drafts, prereleases and tags that are not versions ("deps-v1") are left out.
    /// </summary>
    public static Release? Latest(JsonElement releases)
    {
        if (releases.ValueKind != JsonValueKind.Array) return null;
        foreach (var r in releases.EnumerateArray())
        {
            if (r.ValueKind != JsonValueKind.Object) continue;
            if (Flag(r, "draft") || Flag(r, "prerelease")) continue;
            var tag = Text(r, "tag_name");
            if (!BogdyPackage.IsGameTag(tag) || tag.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0) continue;
            if (!r.TryGetProperty("assets", out var assets) || assets.ValueKind != JsonValueKind.Array) continue;
            var exe = assets.EnumerateArray().FirstOrDefault(a => Text(a, "name").Equals(Exe, StringComparison.OrdinalIgnoreCase));
            var sums = assets.EnumerateArray().FirstOrDefault(a => Text(a, "name").Equals(SumsName, StringComparison.OrdinalIgnoreCase));
            if (exe.ValueKind != JsonValueKind.Object || sums.ValueKind != JsonValueKind.Object) continue;
            var url = Text(exe, "browser_download_url");
            var sumsUrl = Text(sums, "browser_download_url");
            // Only the project's own release downloads.
            var own = ReleasesUrl + "/download/";
            if (!url.StartsWith(own, StringComparison.Ordinal) || !sumsUrl.StartsWith(own, StringComparison.Ordinal)) continue;
            var size = exe.TryGetProperty("size", out var s) && s.TryGetInt64(out var n) ? n : 0;
            return new Release(tag, url, size, sumsUrl);
        }
        return null;
    }

    private static bool Flag(JsonElement e, string key) => e.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.True;

    private static string Text(JsonElement e, string key) =>
        e.ValueKind == JsonValueKind.Object && e.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";

    /// <summary>
    /// Downloads the release's launcher, checks it against SHA256SUMS.txt (one that does not match, or that the file does
    /// not name, is deleted and refused) and puts it in <see cref="Dir"/> with its tag. The launcher must not be running.
    /// </summary>
    public static async Task InstallAsync(HttpClient http, Release release, Action<string> log, Action<string>? progress, CancellationToken ct = default)
    {
        var expected = BogdyPackage.SumFor(await http.GetStringAsync(release.SumsUrl, ct), Exe);
        if (expected.Length == 0) throw new InvalidDataException($"The release's {SumsName} does not name {Exe}, so it was not downloaded.");
        Directory.CreateDirectory(Dir);
        var part = ExePath + ".part";
        log($"Downloading {Exe} {release.Tag} ({release.Size / (1024 * 1024)} MB) from {ReleasesUrl}...");
        await ReleaseDownload.DownloadAsync(http, release.ExeUrl, part,
            (done, total) => progress?.Invoke(total is > 0 ? $"{done * 100 / total}%" : $"{done / 1048576} MB"), ct);
        progress?.Invoke("Checking the download...");
        var actual = await Task.Run(() =>
        {
            using var fs = File.OpenRead(part);
            return Convert.ToHexString(SHA256.HashData(fs)).ToLowerInvariant();
        }, ct);
        if (actual != expected)
        {
            try { File.Delete(part); } catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
            throw new InvalidDataException($"The SHA-256 of {Exe} does not match its release's {SumsName}, so it was not used.");
        }
        File.Move(part, ExePath, overwrite: true);
        File.WriteAllText(Path.Combine(Dir, VersionFile), release.Tag);
        log($"{Exe} {release.Tag} SHA-256 matches its release: {expected}");
    }

    /// <summary>
    /// Where Suspect keeps its engine, settings and saves: %LOCALAPPDATA%\VIctorySuspect of the Windows user, or of the
    /// prefix's user on Linux (steamuser under Proton, else the first user that has it). Null when it is not there yet.
    /// </summary>
    public static string? DataFolder(string? prefix)
    {
        if (prefix == null)
        {
            var local = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VIctorySuspect");
            return Directory.Exists(local) ? local : null;
        }
        try
        {
            var users = Path.Combine(prefix, "drive_c", "users");
            if (!Directory.Exists(users)) return null;
            return new[] { Path.Combine(users, "steamuser") }.Concat(Directory.EnumerateDirectories(users))
                .Select(u => Path.Combine(u, "AppData", "Local", "VIctorySuspect"))
                .FirstOrDefault(Directory.Exists);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }
    }
}
