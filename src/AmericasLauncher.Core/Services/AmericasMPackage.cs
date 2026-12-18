// SPDX-License-Identifier: GPL-2.0-only
using System.Security.Cryptography;
using System.Text.Json;

namespace AmericasLauncher.Services;

/// <summary>
/// AmericasM (github.com/Vonsek/AmericasM, americasm.tech; listed on Portwatch as "americasm"): an open-source multiplayer
/// mod with its own Windows setup and launcher. The setup asks for the game and the runner, puts americasm.asi into the
/// runner and installs itself as %LOCALAPPDATA%\AmericasM\AmericasM.app\AmericasM.exe (the Quick Play server browser),
/// which keeps itself up to date. This launcher never ships it: at the player's request it downloads AmericasM-Setup.exe
/// from the project's newest stable GitHub release, checks it against the release's SHA256SUMS.txt and opens it. On
/// Linux all of it runs in the runners' Wine prefix, so the setup finds the runners there.
/// </summary>
internal static class AmericasMPackage
{
    public const string Repo = "Vonsek/AmericasM";
    public const string PageUrl = "https://github.com/" + Repo;
    public const string ReleasesUrl = PageUrl + "/releases";
    public const string ReleasesApi = "https://api.github.com/repos/" + Repo + "/releases/latest";
    public const string Website = "https://americasm.tech/";
    public const string ServersUrl = "https://americasm.tech/servers.html";
    public const string Setup = "AmericasM-Setup.exe";
    public const string SumsName = "SHA256SUMS.txt";
    public const string Exe = "AmericasM.exe";

    public sealed record Release(string Tag, string SetupUrl, long Size, string SumsUrl);

    /// <summary>Where the setup is downloaded to (and removed from once it has installed AmericasM).</summary>
    public static string DownloadDir => Path.Combine(Paths.Root, "americasm");

    /// <summary>
    /// The setup and SHA256SUMS.txt of GitHub's "latest release" answer (prereleases are never "latest"), or null when
    /// either is missing or not on the project's own release page.
    /// </summary>
    public static Release? FromLatest(JsonElement release)
    {
        if (release.ValueKind != JsonValueKind.Object) return null;
        var tag = Text(release, "tag_name");
        if (tag.Length == 0 || tag.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0) return null;
        if (!release.TryGetProperty("assets", out var assets) || assets.ValueKind != JsonValueKind.Array) return null;
        var setup = assets.EnumerateArray().FirstOrDefault(a => Text(a, "name").Equals(Setup, StringComparison.OrdinalIgnoreCase));
        var sums = assets.EnumerateArray().FirstOrDefault(a => Text(a, "name").Equals(SumsName, StringComparison.OrdinalIgnoreCase));
        if (setup.ValueKind != JsonValueKind.Object || sums.ValueKind != JsonValueKind.Object) return null;
        var url = Text(setup, "browser_download_url");
        var sumsUrl = Text(sums, "browser_download_url");
        // Only the project's own release downloads.
        var own = ReleasesUrl + "/download/";
        if (!url.StartsWith(own, StringComparison.Ordinal) || !sumsUrl.StartsWith(own, StringComparison.Ordinal)) return null;
        var size = setup.TryGetProperty("size", out var s) && s.TryGetInt64(out var n) ? n : 0;
        return new Release(tag, url, size, sumsUrl);
    }

    private static string Text(JsonElement e, string key) =>
        e.ValueKind == JsonValueKind.Object && e.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";

    /// <summary>
    /// Downloads the release's setup into <see cref="DownloadDir"/> and checks it against SHA256SUMS.txt (a setup that
    /// does not match, or that the file does not name, is deleted and refused). Returns the setup's path.
    /// </summary>
    public static async Task<string> DownloadAsync(HttpClient http, Release release, Action<string> log, Action<string>? progress, CancellationToken ct = default)
    {
        var expected = BogdyPackage.SumFor(await http.GetStringAsync(release.SumsUrl, ct), Setup);
        if (expected.Length == 0) throw new InvalidDataException($"The release's {SumsName} does not name {Setup}, so it was not downloaded.");
        Directory.CreateDirectory(DownloadDir);
        var file = Path.Combine(DownloadDir, Setup);
        if (File.Exists(file) && await HashAsync(file, ct) == expected)
        {
            log($"{Setup} {release.Tag} is already downloaded and matches its SHA-256.");
            return file;
        }
        var part = file + ".part";
        log($"Downloading {Setup} {release.Tag} ({release.Size / (1024 * 1024)} MB) from {ReleasesUrl}...");
        await ReleaseDownload.DownloadAsync(http, release.SetupUrl, part,
            (done, total) => progress?.Invoke(total is > 0 ? $"{done * 100 / total}%" : $"{done / 1048576} MB"), ct);
        progress?.Invoke("Checking the download...");
        if (await HashAsync(part, ct) != expected)
        {
            try { File.Delete(part); } catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
            throw new InvalidDataException($"The SHA-256 of {Setup} does not match its release's {SumsName}, so it was not used.");
        }
        File.Move(part, file, overwrite: true);
        log($"{Setup} {release.Tag} SHA-256 matches its release: {expected}");
        return file;
    }

    private static Task<string> HashAsync(string file, CancellationToken ct) => Task.Run(() =>
    {
        using var fs = File.OpenRead(file);
        return Convert.ToHexString(SHA256.HashData(fs)).ToLowerInvariant();
    }, ct);

    /// <summary>Removes the downloaded setup (AmericasM updates itself once installed).</summary>
    public static void DeleteDownloads()
    {
        try
        {
            var file = Path.Combine(DownloadDir, Setup);
            if (File.Exists(file)) File.Delete(file);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* removed another time */ }
    }

    /// <summary>
    /// AmericasM's own folder (%LOCALAPPDATA%\AmericasM: its settings, caches and install_path.txt) of the Windows
    /// user, or of the prefix's user in a Wine prefix (steamuser under Proton, else the first user that has it), or null.
    /// </summary>
    public static string? DataFolder(string? prefix)
    {
        if (prefix == null)
        {
            var local = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AmericasM");
            return Directory.Exists(local) ? local : null;
        }
        try
        {
            var users = Path.Combine(prefix, "drive_c", "users");
            if (!Directory.Exists(users)) return null;
            return new[] { Path.Combine(users, "steamuser") }.Concat(Directory.EnumerateDirectories(users))
                .Select(u => Path.Combine(u, "AppData", "Local", "AmericasM")).FirstOrDefault(Directory.Exists);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }
    }

    /// <summary>
    /// The installed AmericasM.exe, or null. Its setup puts it in the runner's folder it was installed for and writes
    /// that folder to AmericasM\install_path.txt (C:\users\steamuser\AppData\Local\CNF-Vodka); its single-exe layout
    /// keeps it in AmericasM\AmericasM.app. In a Wine prefix the Windows path is read inside the prefix.
    /// </summary>
    public static string? InstalledExe(string? prefix)
    {
        if (DataFolder(prefix) is not { } data) return null;
        try
        {
            var pointer = Path.Combine(data, "install_path.txt");
            if (File.Exists(pointer) && HostPath(File.ReadAllText(pointer).Trim(), prefix) is { } folder
                && Path.Combine(folder, Exe) is var exe && File.Exists(exe))
                return exe;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
        var app = Path.Combine(data, "AmericasM.app", Exe);
        return File.Exists(app) ? app : null;
    }

    /// <summary>
    /// A Windows path as this system opens it: itself on Windows; in a Wine prefix C:\ is the prefix's drive_c and Z:\ the
    /// Linux root. Null for any other drive or a path that is not absolute.
    /// </summary>
    public static string? HostPath(string windows, string? prefix)
    {
        if (prefix == null) return Path.IsPathFullyQualified(windows) ? windows : null;
        if (windows.Length < 3 || windows[1] != ':' || windows[2] is not ('\\' or '/')) return null;
        var rest = windows[3..].Replace('\\', '/');
        if (rest.Split('/').Any(s => s == "..")) return null;
        return char.ToUpperInvariant(windows[0]) switch
        {
            'C' => Path.Combine(prefix, "drive_c", rest),
            'Z' => "/" + rest,
            _ => null,
        };
    }
}
