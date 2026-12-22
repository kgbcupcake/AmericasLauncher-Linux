// SPDX-License-Identifier: GPL-2.0-only
using System.Security.Cryptography;
using System.Text.Json;

namespace AmericasLauncher.Services;

/// <summary>
/// SixM (github.com/PlaySixM/launcher, sixm.win): a multiplayer platform with its own Windows launcher. Its setup and
/// launcher are distributed by the project as binaries only, so this launcher never ships or re-hosts them: at the
/// player's request it downloads the setup the project's download page (sixm.win/download) links, from
/// downloads.sixm.win, checks it against the SHA-256 that page shows, and runs it (silently: /S). When the page cannot
/// be read, the GitHub release's SixM-Setup-vX.exe and its .sha256 are used. The page's build comes first: the GitHub
/// setup can lag behind it, and SixM's launcher before 0.2.43.1 cannot open its window under Wine, so it cannot update
/// itself there either. The setup installs SixM.exe into %LOCALAPPDATA%\Programs, which then
/// keeps itself up to date. It installs as "SixM Launcher": %LOCALAPPDATA%\Programs\SixM Launcher\SixM.exe. On Linux all of it runs in the runners' Wine prefix, so SixM finds the runners there.
/// </summary>
internal static class SixMPackage
{
    public static readonly RepoAddress DefaultRepo = RepoAddress.GitHub("PlaySixM", "launcher");
    /// <summary>The repository SixM comes from: <see cref="DefaultRepo"/>, or the one the player set (Edit repository): GitHub or a Forgejo server.</summary>
    public static RepoAddress Repo { get; set; } = DefaultRepo;
    public static string PageUrl => Repo.PageUrl;
    public static string ReleasesUrl => Repo.ReleasesUrl;
    public static string ReleasesApi => Repo.LatestApi;
    public const string Website = "https://sixm.win";
    public const string DownloadPage = Website + "/download/";
    private const string DownloadHost = "https://downloads.sixm.win/releases/";
    public const string Exe = "SixM.exe";

    /// <summary>The WebView2 runtime's id, under which SixM's setup looks for its version ("pv") in EdgeUpdate\Clients.</summary>
    public const string WebView2ClientKey = @"Software\Microsoft\EdgeUpdate\Clients\{F3017226-FE2A-4295-8BDF-00C3A9A7E4C5}";

    /// <summary>Edge's WebView2 policies (HKLM), which SixM's launcher reads to find WebView2 (BrowserExecutableFolder).</summary>
    public const string WebView2PolicyKey = @"Software\Policies\Microsoft\Edge\WebView2";

    /// <summary>The program SixM.exe starts (through its update agent) that shows SixM's window.</summary>
    public const string LauncherExe = "sixm_launcher.exe";

    /// <summary>The value SixM's "Start with Windows" puts under HKCU\...\CurrentVersion\Run.</summary>
    public const string RunValue = "SixM Launcher";

    /// <summary>SixM's launcher settings (launcher.json) for the prefix's user (steamuser under Proton).</summary>
    public static string SettingsFile(string prefix) =>
        Path.Combine(prefix, "drive_c", "users", "steamuser", "AppData", "Local", "SixM", "Launcher", "launcher.json");

    /// <summary>
    /// Sets "start_with_windows" to false in SixM's launcher.json. Under Wine a Run entry starts with the prefix, so
    /// SixM would start in the background with every runner. Returns true when the file was changed. Only call it
    /// while SixM is closed: it writes the same file.
    /// </summary>
    public static bool TurnOffStartWithWindows(string file)
    {
        try
        {
            if (!File.Exists(file)) return false;
            if (System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(file)) is not System.Text.Json.Nodes.JsonObject root ||
                root["settings"] is not System.Text.Json.Nodes.JsonObject settings) return false;
            if (settings["start_with_windows"] is System.Text.Json.Nodes.JsonValue v && v.TryGetValue<bool>(out var on) && !on) return false;
            settings["start_with_windows"] = false;
            var part = file + ".part";
            File.WriteAllText(part, root.ToJsonString());
            File.Move(part, file, overwrite: true);
            return true;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException or InvalidOperationException) { return false; }
    }

    /// <summary>
    /// The Linux processes of SixM running in a Wine prefix (its launcher, update agent and client, whose command lines
    /// name the "SixM Launcher" folder), read from /proc. Empty on Windows.
    /// </summary>
    public static List<int> RunningUnderWine()
    {
        var ids = new List<int>();
        if (!OperatingSystem.IsLinux()) return ids;
        try
        {
            foreach (var dir in Directory.EnumerateDirectories("/proc"))
            {
                if (!int.TryParse(Path.GetFileName(dir), out var pid)) continue;
                try
                {
                    var cmd = File.ReadAllText(Path.Combine(dir, "cmdline"));
                    // Only the Windows processes themselves, not umu-run or a shell that names the path.
                    if (cmd.StartsWith(@"C:\", StringComparison.OrdinalIgnoreCase) && cmd.Contains(@"\SixM Launcher\", StringComparison.OrdinalIgnoreCase)) ids.Add(pid);
                }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* gone or not ours */ }
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
        return ids;
    }

    /// <summary>A setup to download: from a GitHub release (its .sha256 at <paramref name="SumUrl"/>) or from the download
    /// page (its checksum in <paramref name="Sha256"/>). <paramref name="Size"/> is 0 when not known.</summary>
    public sealed record Release(string Tag, string SetupName, string SetupUrl, long Size, string SumUrl, string? Sha256 = null)
    {
        public string Source => Sha256 != null ? DownloadPage : ReleasesUrl;
    }

    /// <summary>
    /// The setup sixm.win/download links (https://downloads.sixm.win/releases/VERSION/SixM%20Setup.exe) with the SHA-256
    /// the page shows beside it (code class "installer-checksum"), or null when the page has not exactly one of each.
    /// </summary>
    public static Release? FromDownloadPage(string html)
    {
        var links = System.Text.RegularExpressions.Regex.Matches(html,
                @"href=""(https://downloads\.sixm\.win/releases/(\d+(?:\.\d+){2,3})/SixM%20Setup\.exe)""")
            .Select(m => (Url: m.Groups[1].Value, Version: m.Groups[2].Value)).Distinct().ToList();
        var sums = System.Text.RegularExpressions.Regex.Matches(html, @"installer-checksum[^>]*>\s*([0-9A-Fa-f]{64})\s*<")
            .Select(m => m.Groups[1].Value.ToLowerInvariant()).Distinct().ToList();
        if (links.Count != 1 || sums.Count != 1 || !links[0].Url.StartsWith(DownloadHost, StringComparison.Ordinal)) return null;
        var (url, version) = links[0];
        return new Release("v" + version, $"SixM-Setup-v{version}.exe", url, 0, "", sums[0]);
    }

    /// <summary>Where the setup is downloaded to (and removed from once it has installed SixM).</summary>
    public static string DownloadDir => Path.Combine(Paths.Root, "sixm");

    /// <summary>
    /// The release's setup and its .sha256, from GitHub's "latest release" answer, or null when it has not exactly one
    /// SixM-Setup-*.exe with its .sha256, or they are not on the project's own release page.
    /// </summary>
    public static Release? FromLatest(JsonElement release)
    {
        if (release.ValueKind != JsonValueKind.Object) return null;
        var tag = Text(release, "tag_name");
        if (tag.Length == 0 || tag.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0) return null;
        if (!release.TryGetProperty("assets", out var assets) || assets.ValueKind != JsonValueKind.Array) return null;
        var setups = assets.EnumerateArray().Where(a =>
        {
            var n = Text(a, "name");
            return n.StartsWith("SixM-Setup", StringComparison.OrdinalIgnoreCase) && n.EndsWith(".exe", StringComparison.OrdinalIgnoreCase);
        }).ToList();
        if (setups.Count != 1) return null;
        var setup = setups[0];
        var name = Text(setup, "name");
        if (name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0) return null;
        var sum = assets.EnumerateArray().FirstOrDefault(a => Text(a, "name").Equals(name + ".sha256", StringComparison.OrdinalIgnoreCase));
        if (sum.ValueKind != JsonValueKind.Object) return null;
        var url = Text(setup, "browser_download_url");
        var sumUrl = Text(sum, "browser_download_url");
        // Only the project's own release downloads.
        if (!url.StartsWith(ReleasesUrl + "/download/", StringComparison.Ordinal) || !sumUrl.StartsWith(ReleasesUrl + "/download/", StringComparison.Ordinal)) return null;
        var size = setup.TryGetProperty("size", out var s) && s.TryGetInt64(out var n) ? n : 0;
        return new Release(tag, name, url, size, sumUrl);
    }

    private static string Text(JsonElement e, string key) =>
        e.ValueKind == JsonValueKind.Object && e.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";

    /// <summary>The checksum in a .sha256 file ("HASH  name", or the hash alone), lower case, or "" when there is none.</summary>
    public static string ParseSum(string text, string name)
    {
        var named = BogdyPackage.SumFor(text, name);
        if (named.Length > 0) return named;
        var only = text.Trim();
        return only.Length == 64 && only.All(Uri.IsHexDigit) ? only.ToLowerInvariant() : "";
    }

    /// <summary>
    /// Downloads the release's setup into <see cref="DownloadDir"/> and checks it against the release's .sha256 (a
    /// setup that does not match is deleted and refused). Returns the setup's path.
    /// </summary>
    public static async Task<string> DownloadAsync(HttpClient http, Release release, Action<string> log, Action<string>? progress, CancellationToken ct = default)
    {
        Directory.CreateDirectory(DownloadDir);
        var file = Path.Combine(DownloadDir, release.SetupName);
        var part = file + ".part";
        var expected = release.Sha256 ?? ParseSum(await http.GetStringAsync(release.SumUrl, ct), release.SetupName);
        if (expected.Length == 0) throw new InvalidDataException($"The release's {release.SetupName}.sha256 has no checksum, so the setup was not downloaded.");
        if (File.Exists(file) && await HashAsync(file, ct) == expected)
        {
            log($"{release.SetupName} is already downloaded and matches its SHA-256.");
            return file;
        }
        log($"Downloading {release.SetupName} from {release.SetupUrl}...");
        await ReleaseDownload.DownloadAsync(http, release.SetupUrl, part,
            (done, total) => progress?.Invoke(total is > 0 ? $"{done * 100 / total}%" : $"{done / 1048576} MB"), ct);
        progress?.Invoke("Checking the download...");
        var actual = await HashAsync(part, ct);
        if (actual != expected)
        {
            try { File.Delete(part); } catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
            throw new InvalidDataException($"The SHA-256 of {release.SetupName} does not match the one {release.Source} gives, so it was not used.");
        }
        File.Move(part, file, overwrite: true);
        log($"{release.SetupName} SHA-256 matches its release: {expected}");
        return file;
    }

    private static Task<string> HashAsync(string file, CancellationToken ct) => Task.Run(() =>
    {
        using var fs = File.OpenRead(file);
        return Convert.ToHexString(SHA256.HashData(fs)).ToLowerInvariant();
    }, ct);

    /// <summary>Removes downloaded setups (they are large, and SixM updates itself once installed).</summary>
    public static void DeleteDownloads()
    {
        try
        {
            if (!Directory.Exists(DownloadDir)) return;
            foreach (var f in Directory.EnumerateFiles(DownloadDir, "SixM-Setup*")) File.Delete(f);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* removed another time */ }
    }

    /// <summary>
    /// The installed SixM.exe, or null. On Windows: %LOCALAPPDATA%\Programs\SixM Launcher (the setup's product name;
    /// "SixM" too, in case it is renamed). In a Wine prefix: the same folder of the prefix's user (steamuser under
    /// Proton, else the first user that has it).
    /// </summary>
    public static string? InstalledExe(string? prefix)
    {
        if (prefix == null) return InLocal(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData));
        var users = Path.Combine(prefix, "drive_c", "users");
        if (InLocal(Path.Combine(users, "steamuser", "AppData", "Local")) is { } steam) return steam;
        try
        {
            if (!Directory.Exists(users)) return null;
            return Directory.EnumerateDirectories(users).Select(u => InLocal(Path.Combine(u, "AppData", "Local"))).FirstOrDefault(e => e != null);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }

        static string? InLocal(string local) => InstallFolders.Select(f => Path.Combine(local, "Programs", f, Exe)).FirstOrDefault(File.Exists);
    }

    private static readonly string[] InstallFolders = ["SixM Launcher", "SixM"];

    /// <summary>
    /// The version SixM has installed, from its sixm-install.json ("highest"), else the active release folder's
    /// freeroam-version.json, or null.
    /// </summary>
    public static string? InstalledVersion(string exe)
    {
        try
        {
            var root = Path.GetDirectoryName(exe)!;
            using var pointer = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "sixm-install.json")));
            if (Text(pointer.RootElement, "highest") is { Length: > 0 } highest) return "v" + highest;
            var active = Text(pointer.RootElement, "active");
            if (active.Length == 0 || active.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0) return null;
            using var version = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, active, "freeroam-version.json")));
            foreach (var key in new[] { "version", "launcherVersion", "Version" })
                if (Text(version.RootElement, key) is { Length: > 0 } v) return v;
            return null;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException or ArgumentException) { return null; }
    }
}
