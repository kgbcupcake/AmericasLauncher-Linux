// SPDX-License-Identifier: GPL-2.0-only
using System.Security.Cryptography;
using System.Text.Json;

namespace AmericasLauncher.Services;

/// <summary>
/// AmericasM (git.gtahub.st/Vonsek/AmericasM, before that github.com/Vonsek/AmericasM, which GitHub now blocks; americasm.tech; listed on Portwatch as "americasm"): an open-source multiplayer
/// mod with its own Windows setup and launcher. The setup asks for the game and the runner, puts americasm.asi into the
/// runner and installs itself as %LOCALAPPDATA%\AmericasM\AmericasM.app\AmericasM.exe (the Quick Play server browser),
/// which keeps itself up to date. This launcher never ships it: at the player's request it downloads AmericasM-Setup.exe
/// from the project's newest stable release (GitHub, or a Forgejo server such as git.gtahub.st), checks it against its
/// signature (AmericasM-Setup.exe.sig.json, AmericasMSignature) or else the release's SHA256SUMS.txt, and opens it. On
/// Linux all of it runs in the runners' Wine prefix, so the setup finds the runners there.
/// </summary>
internal static class AmericasMPackage
{
    public static readonly RepoAddress DefaultRepo = new("git.gtahub.st", "Vonsek", "AmericasM");
    /// <summary>The repository AmericasM comes from: <see cref="DefaultRepo"/>, or the one the player set (Edit repository): GitHub or a Forgejo server.</summary>
    public static RepoAddress Repo { get; set; } = DefaultRepo;
    public static string PageUrl => Repo.PageUrl;
    public static string ReleasesUrl => Repo.ReleasesUrl;
    public static string ReleasesApi => Repo.LatestApi;
    public const string Website = "https://americasm.tech/";
    public const string ServersUrl = "https://americasm.tech/servers.html";
    public const string Setup = "AmericasM-Setup.exe";
    public const string SumsName = "SHA256SUMS.txt";
    public const string SigName = Setup + ".sig.json";
    public const string Exe = "AmericasM.exe";

    /// <summary>A release's setup with what checks it: its signature (preferred) and/or SHA256SUMS.txt.</summary>
    public sealed record Release(string Tag, string SetupUrl, long Size, string? SumsUrl, string? SigUrl = null);

    /// <summary>Where the setup is downloaded to (and removed from once it has installed AmericasM).</summary>
    public static string DownloadDir => Path.Combine(Paths.Root, "americasm");

    /// <summary>
    /// The setup of the "latest release" answer (prereleases are never "latest") with its signature or SHA256SUMS.txt,
    /// or null when the setup or both checks are missing, or any of them is not on the project's own release page.
    /// </summary>
    public static Release? FromLatest(JsonElement release)
    {
        if (release.ValueKind != JsonValueKind.Object) return null;
        var tag = Text(release, "tag_name");
        if (tag.Length == 0 || tag.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0) return null;
        if (!release.TryGetProperty("assets", out var assets) || assets.ValueKind != JsonValueKind.Array) return null;
        var setup = assets.EnumerateArray().FirstOrDefault(a => Text(a, "name").Equals(Setup, StringComparison.OrdinalIgnoreCase));
        string? UrlOf(string name) =>
            assets.EnumerateArray().FirstOrDefault(a => Text(a, "name").Equals(name, StringComparison.OrdinalIgnoreCase)) is { ValueKind: JsonValueKind.Object } a
                ? Text(a, "browser_download_url") : null;
        if (setup.ValueKind != JsonValueKind.Object) return null;
        var url = Text(setup, "browser_download_url");
        var sumsUrl = UrlOf(SumsName);
        var sigUrl = UrlOf(SigName);
        // Only the project's own release downloads.
        var own = ReleasesUrl + "/download/";
        bool Own(string? u) => u == null || u.StartsWith(own, StringComparison.Ordinal);
        if (!url.StartsWith(own, StringComparison.Ordinal) || !Own(sumsUrl) || !Own(sigUrl) || sumsUrl == null && sigUrl == null) return null;
        var size = setup.TryGetProperty("size", out var s) && s.TryGetInt64(out var n) ? n : 0;
        return new Release(tag, url, size, sumsUrl, sigUrl);
    }

    private static string Text(JsonElement e, string key) =>
        e.ValueKind == JsonValueKind.Object && e.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";

    /// <summary>
    /// Downloads the release's setup into <see cref="DownloadDir"/> and checks it: against its signature when the
    /// release has one, else against SHA256SUMS.txt. A setup that does not pass is deleted and refused. Returns its path.
    /// </summary>
    public static async Task<string> DownloadAsync(HttpClient http, Release release, Action<string> log, Action<string>? progress, CancellationToken ct = default)
    {
        if (release.SigUrl != null) return await DownloadSignedAsync(http, release, release.SigUrl, log, progress, ct);
        var expected = BogdyPackage.SumFor(await http.GetStringAsync(release.SumsUrl!, ct), Setup);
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

    /// <summary>The signed route: the sidecar first, then the setup, accepted only when <see cref="AmericasMSignature"/> passes it.</summary>
    private static async Task<string> DownloadSignedAsync(HttpClient http, Release release, string sigUrl, Action<string> log, Action<string>? progress, CancellationToken ct)
    {
        var sidecar = AmericasMSignature.Parse(await http.GetStringAsync(sigUrl, ct))
                      ?? throw new InvalidDataException($"The release's {SigName} could not be read, so {Setup} was not downloaded.");
        Directory.CreateDirectory(DownloadDir);
        var file = Path.Combine(DownloadDir, Setup);
        if (File.Exists(file) && await SignatureProblemAsync(file, sidecar, ct) == null)
        {
            log($"{Setup} {release.Tag} is already downloaded and matches its signature.");
            return file;
        }
        var part = file + ".part";
        log($"Downloading {Setup} {release.Tag} ({release.Size / (1024 * 1024)} MB) from {ReleasesUrl}...");
        await ReleaseDownload.DownloadAsync(http, release.SetupUrl, part,
            (done, total) => progress?.Invoke(total is > 0 ? $"{done * 100 / total}%" : $"{done / 1048576} MB"), ct);
        progress?.Invoke("Checking the signature...");
        if (await SignatureProblemAsync(part, sidecar, ct) is { } problem)
        {
            try { File.Delete(part); } catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
            throw new InvalidDataException($"{Setup} was refused: {problem}.");
        }
        File.Move(part, file, overwrite: true);
        log($"{Setup} {release.Tag} is signed by AmericasM's release key (BLAKE3 {Convert.ToHexString(sidecar.Blake3).ToLowerInvariant()}).");
        return file;
    }

    private static Task<string?> SignatureProblemAsync(string file, AmericasMSignature.Sidecar sidecar, CancellationToken ct) => Task.Run(() =>
    {
        using var fs = File.OpenRead(file);
        return AmericasMSignature.Check(sidecar, Setup, AmericasMSignature.Blake3Of(fs));
    }, ct);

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
