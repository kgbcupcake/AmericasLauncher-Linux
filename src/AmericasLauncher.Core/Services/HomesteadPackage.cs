// SPDX-License-Identifier: GPL-2.0-only
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;

namespace AmericasLauncher.Services;

/// <summary>
/// Homestead (git.gtahub.st/seven/homestead), a mod that installs itself with its own setup app. Its licence lets each
/// player download it from the creator's releases and use it, but not have it passed on, so the launcher never ships or
/// re-hosts it: at the player's request it downloads the release from the creator's page, checks it against the
/// release's SHA256SUMS.txt, unpacks it into its own folder (as the creator's guide says: the whole ZIP, to a new folder)
/// and runs the creator's own Homestead.exe, which does the installing. On Linux that runs through the same Wine prefix
/// as the runners, where the setup app also needs Microsoft's WebView2 runtime.
/// </summary>
internal static class HomesteadPackage
{
    public const string Site = "https://git.gtahub.st";
    public const string Repo = "seven/homestead";
    public const string PageUrl = Site + "/" + Repo;
    // Loaded from the creator's repository at runtime; the artwork is not bundled with this launcher.
    public const string IconUrl = PageUrl + "/raw/branch/main/assets/homestead-light.png";
    public const string ReleasesApi = Site + "/api/v1/repos/" + Repo + "/releases?limit=10";
    public const string InstallerRepo = "seven/homestead-installer";
    public const string InstallerPageUrl = Site + "/" + InstallerRepo;
    public const string InstallerReleasesApi = Site + "/api/v1/repos/" + InstallerRepo + "/releases?limit=10";
    public const string SetupExe = "Homestead.exe";
    /// <summary>What Homestead's setup put in a runner's mods folder to start it with the game, up to RC16.</summary>
    public const string StartDll = "HomesteadStart.dll";

    /// <summary>From RC17 on: homestead.dll and its Homestead folder, directly in the mods folder.</summary>
    public const string ModDll = "homestead.dll";

    /// <summary>
    /// Whether Homestead is installed in <paramref name="modsDir"/>: HomesteadStart.dll (up to RC16), or homestead.dll
    /// with its Homestead folder (RC17 on, by its setup or by hand). The names are matched whatever their case, as
    /// Windows does, since on Linux the folder is case-sensitive.
    /// </summary>
    public static bool IsInstalledIn(string modsDir)
    {
        try
        {
            if (!Directory.Exists(modsDir)) return false;
            var files = Directory.EnumerateFiles(modsDir).Select(Path.GetFileName).ToList();
            if (files.Any(f => f!.Equals(StartDll, StringComparison.OrdinalIgnoreCase))) return true;
            return files.Any(f => f!.Equals(ModDll, StringComparison.OrdinalIgnoreCase))
                && Directory.EnumerateDirectories(modsDir).Any(d => Path.GetFileName(d).Equals("Homestead", StringComparison.OrdinalIgnoreCase));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return false; }
    }
    private const string TagFile = ".americaslauncher-tag";

    /// <summary>
    /// Microsoft's WebView2 page, which lists the Fixed Version runtime downloads. The Evergreen installer fails under
    /// Wine (0x80070057), so the launcher unpacks the Fixed Version runtime instead and points the setup app at it.
    /// </summary>
    public const string WebView2Page = "https://developer.microsoft.com/en-us/microsoft-edge/webview2/";
    private const string WebView2Host = "msedge.sf.dl.delivery.mp.microsoft.com";

    /// <summary>
    /// Where the downloaded releases are unpacked, one folder per tag. On Linux the launcher sets it inside the runners'
    /// Wine prefix (C:\AmericasLauncher\Homestead): the setup refuses to work from a folder whose path goes through a
    /// link, and every Wine drive but C: is one (Z: is the Linux root).
    /// </summary>
    public static string Root { get; set; } = Path.Combine(Paths.Root, "homestead");

    /// <summary>
    /// The unpack folder inside a Wine prefix: the Windows user's own Downloads folder, where a player would unpack the
    /// zip. A folder outside the user's folders (C:\AmericasLauncher) made the setup's WebView2 fail with access denied.
    /// </summary>
    public static string PrefixRoot(string prefix) => Path.Combine(prefix, "drive_c", "users", "steamuser", "Downloads", "Homestead");

    /// <param name="ZipName">The file to download: the Windows zip with the setup app in it, or (from RC17 on) the setup
    /// app itself, Homestead.exe, which fetches the mod's files on its own.</param>
    public sealed record Release(string Tag, string ZipName, string ZipUrl, long Size, string SumsUrl, bool Prerelease)
    {
        /// <summary>The download is the setup app itself, not a zip to unpack.</summary>
        public bool IsSetup => ZipName.Equals(SetupExe, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// The newest release with the setup app and a SHA256SUMS.txt (Homestead publishes release candidates as
    /// pre-releases, so those count): one Windows zip with the setup in it (up to RC16), or from RC17 on the setup
    /// app as its own file (Homestead.exe) beside the mod's zip, which the setup fetches itself. Older releases split
    /// in several zips are skipped.
    /// </summary>
    public static Release? Newest(JsonElement releases)
    {
        if (releases.ValueKind != JsonValueKind.Array) return null;
        foreach (var r in releases.EnumerateArray())
        {
            if (r.ValueKind != JsonValueKind.Object || r.TryGetProperty("draft", out var d) && d.ValueKind == JsonValueKind.True) continue;
            var tag = Text(r, "tag_name");
            if (!BogdyPackage.IsGameTag(tag) || tag.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0) continue;
            if (!r.TryGetProperty("assets", out var assets) || assets.ValueKind != JsonValueKind.Array) continue;
            var zips = assets.EnumerateArray().Where(a => Text(a, "name").EndsWith("-windows-x64.zip", StringComparison.OrdinalIgnoreCase)).ToList();
            var sums = assets.EnumerateArray().FirstOrDefault(a => Text(a, "name").Equals("SHA256SUMS.txt", StringComparison.OrdinalIgnoreCase));
            if (zips.Count != 1)
                zips = assets.EnumerateArray().Where(a => Text(a, "name").Equals(SetupExe, StringComparison.OrdinalIgnoreCase)).ToList();
            if (zips.Count != 1 || sums.ValueKind != JsonValueKind.Object) continue;
            var zip = zips[0];
            var url = Text(zip, "browser_download_url");
            var sumsUrl = Text(sums, "browser_download_url");
            // Only the creator's own release downloads.
            if (!url.StartsWith(PageUrl + "/releases/download/", StringComparison.Ordinal) || !sumsUrl.StartsWith(PageUrl + "/releases/download/", StringComparison.Ordinal)) continue;
            var size = zip.TryGetProperty("size", out var s) && s.TryGetInt64(out var n) ? n : 0;
            var pre = r.TryGetProperty("prerelease", out var p) && p.ValueKind == JsonValueKind.True;
            return new Release(tag, Text(zip, "name"), url, size, sumsUrl, pre);
        }
        return null;
    }

    /// <summary>The creator's current standalone installer, published separately from the mod ZIP.</summary>
    public static Release? NewestInstaller(JsonElement releases)
    {
        if (releases.ValueKind != JsonValueKind.Array) return null;
        foreach (var r in releases.EnumerateArray())
        {
            if (r.ValueKind != JsonValueKind.Object || r.TryGetProperty("draft", out var d) && d.ValueKind == JsonValueKind.True) continue;
            var tag = Text(r, "tag_name");
            if (!tag.StartsWith("app-v", StringComparison.Ordinal) || tag.Length < 6 || !char.IsDigit(tag[5]) ||
                tag.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0) continue;
            if (!r.TryGetProperty("assets", out var assets) || assets.ValueKind != JsonValueKind.Array) continue;
            var setup = assets.EnumerateArray().Where(a => Text(a, "name").Equals(SetupExe, StringComparison.OrdinalIgnoreCase)).ToList();
            var sums = assets.EnumerateArray().FirstOrDefault(a => Text(a, "name").Equals("SHA256SUMS.txt", StringComparison.OrdinalIgnoreCase));
            if (setup.Count != 1 || sums.ValueKind != JsonValueKind.Object) continue;
            var url = Text(setup[0], "browser_download_url");
            var sumsUrl = Text(sums, "browser_download_url");
            if (!url.StartsWith(InstallerPageUrl + "/releases/download/" + tag + "/", StringComparison.Ordinal) ||
                !sumsUrl.StartsWith(InstallerPageUrl + "/releases/download/" + tag + "/", StringComparison.Ordinal)) continue;
            var size = setup[0].TryGetProperty("size", out var s) && s.TryGetInt64(out var n) ? n : 0;
            if (size <= 0) continue;
            var pre = r.TryGetProperty("prerelease", out var p) && p.ValueKind == JsonValueKind.True;
            return new Release(tag, SetupExe, url, size, sumsUrl, pre);
        }
        return null;
    }

    private static string Text(JsonElement e, string key) =>
        e.ValueKind == JsonValueKind.Object && e.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";

    /// <summary>The tag of the newest release unpacked here, or null.</summary>
    public static string? DownloadedTag => NewestFolder() is { } f ? File.ReadAllText(Path.Combine(f, TagFile)).Trim() : null;

    /// <summary>The setup app of the newest release unpacked here, or null.</summary>
    public static string? DownloadedSetup
    {
        get
        {
            if (NewestFolder() is not { } folder) return null;
            return Directory.EnumerateFiles(folder, SetupExe, SearchOption.AllDirectories)
                .OrderBy(p => p.Count(c => c == Path.DirectorySeparatorChar)).FirstOrDefault();
        }
    }

    private static string? NewestFolder()
    {
        try
        {
            if (!Directory.Exists(Root)) return null;
            return Directory.GetDirectories(Root).Where(d => File.Exists(Path.Combine(d, TagFile)))
                .OrderByDescending(d => File.GetLastWriteTimeUtc(Path.Combine(d, TagFile))).FirstOrDefault();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }
    }

    /// <summary>
    /// Downloads <paramref name="release"/>, checks it against its SHA256SUMS.txt (a release that does not name the
    /// zip there is refused) and unpacks all of it into a new folder under <see cref="Root"/>. Returns the setup app.
    /// </summary>
    public static async Task<string> DownloadAsync(HttpClient http, Release release, Action<string> log, Action<string>? progress, CancellationToken ct = default)
    {
        var target = Path.Combine(Root, release.Tag);
        var work = Directory.CreateTempSubdirectory("AmericasLauncher-homestead-").FullName;
        try
        {
            var zip = Path.Combine(work, release.ZipName);
            var sourcePage = release.IsSetup && release.Tag.StartsWith("app-v", StringComparison.Ordinal) ? InstallerPageUrl : PageUrl;
            log($"Downloading {release.ZipName} ({release.Size / (1024 * 1024)} MB) from {sourcePage}...");
            await ReleaseDownload.DownloadAsync(http, release.ZipUrl, zip,
                (done, total) => progress?.Invoke(total is > 0 ? $"{done * 100 / total}%" : $"{done / 1048576} MB"), ct);
            var expected = BogdyPackage.SumFor(await http.GetStringAsync(release.SumsUrl, ct), release.ZipName);
            if (expected.Length == 0) throw new InvalidDataException($"The release's SHA256SUMS.txt names no {release.ZipName}, so it was not used.");
            progress?.Invoke("Checking the download...");
            var actual = await Task.Run(() =>
            {
                using var fs = File.OpenRead(zip);
                return Convert.ToHexString(SHA256.HashData(fs)).ToLowerInvariant();
            }, ct);
            if (actual != expected) throw new InvalidDataException($"The SHA-256 of {release.ZipName} does not match its release's SHA256SUMS.txt, so it was not used.");
            log($"{release.ZipName} SHA-256 matches its release: {expected}");

            if (Directory.Exists(target)) Directory.Delete(target, recursive: true);
            var staging = target + ".part";
            if (Directory.Exists(staging)) Directory.Delete(staging, recursive: true);
            if (release.IsSetup)
            {
                // RC17 on: the setup app is the download; it fetches the mod's files itself.
                Directory.CreateDirectory(staging);
                File.Move(zip, Path.Combine(staging, SetupExe));
            }
            else
            {
                progress?.Invoke("Unpacking...");
                await Task.Run(() => ZipFile.ExtractToDirectory(zip, staging), ct);   // refuses entries outside the folder
            }
            Directory.Move(staging, target);
            File.WriteAllText(Path.Combine(target, TagFile), release.Tag);
            return DownloadedSetup ?? throw new InvalidDataException($"The release has no {SetupExe}.");
        }
        finally
        {
            try { Directory.Delete(work, recursive: true); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { log("Temporary files kept: " + work); }
        }
    }

    // ---- Vodka's own settings --------------------------------------------------------------------------------

    /// <summary>Where Vodka's launcher keeps its settings, by runner (Vodka, Vodka RDNA), under the Windows user's Roaming folder.</summary>
    public static string? VodkaSettingsApp(string kind) => kind switch
    {
        "Vodka" => "app.skuza.vodka",
        "Vodka RDNA" => "app.vglalala.vodka-rdna",
        _ => null
    };

    /// <summary>
    /// The settings Vodka's own launcher would have written (launcher-config.json): the game, vodka.exe and the data
    /// (saves) folder as the launcher starts the runner, and native mods on. Homestead's setup reads them; the launcher
    /// starts vodka.exe itself, so Vodka's launcher never wrote them. Paths are Windows paths, as the runner sees them.
    /// </summary>
    public static string VodkaSettingsJson(string gameDir, string vodkaExe, string dataDir)
    {
        var json = new System.Text.Json.Nodes.JsonObject
        {
            ["paths"] = new System.Text.Json.Nodes.JsonObject { ["gameDir"] = gameDir, ["larpExe"] = vodkaExe, ["dataDir"] = dataDir },
            ["launch"] = new System.Text.Json.Nodes.JsonObject { ["disableNativeMods"] = false },
        };
        return json.ToJsonString(new JsonSerializerOptions { WriteIndented = true });
    }

    /// <summary>
    /// Writes Vodka's settings for <paramref name="kind"/> under <paramref name="roaming"/> (the Windows user's
    /// AppData\Roaming) when there are none. Settings Vodka's own launcher wrote are never changed. True when written.
    /// </summary>
    public static bool WriteVodkaSettings(string roaming, string kind, string gameDir, string vodkaExe, string dataDir)
    {
        if (VodkaSettingsApp(kind) is not { } app) return false;
        var file = Path.Combine(roaming, app, "launcher-config.json");
        if (File.Exists(file)) return false;
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        File.WriteAllText(file, VodkaSettingsJson(gameDir, vodkaExe, dataDir));
        return true;
    }

    /// <summary>
    /// Points the game of Vodka's settings at <paramref name="to"/> when it names the same game as <paramref name="from"/>
    /// (as the launcher writes them); any other game the player chose in Vodka is left alone. True when changed.
    /// </summary>
    public static bool PointVodkaGame(string roaming, string kind, string from, string to)
    {
        if (VodkaSettingsApp(kind) is not { } app) return false;
        var file = Path.Combine(roaming, app, "launcher-config.json");
        if (!File.Exists(file)) return false;
        var json = System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(file)) as System.Text.Json.Nodes.JsonObject;
        if (json?["paths"] is not System.Text.Json.Nodes.JsonObject paths || paths["gameDir"]?.GetValue<string>() is not { } game) return false;
        if (string.Equals(game, to, StringComparison.OrdinalIgnoreCase) || !string.Equals(game.TrimEnd('\\'), from.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase)) return false;
        paths["gameDir"] = to;
        File.WriteAllText(file, json.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
        return true;
    }

    // ---- WebView2 Fixed Version runtime -----------------------------------------------------------------------

    private static readonly System.Text.RegularExpressions.Regex FixedCab = new(
        @"https://msedge\.sf\.dl\.delivery\.mp\.microsoft\.com/filestreamingservice/files/[0-9a-fA-F-]{36}/Microsoft\.WebView2\.FixedVersionRuntime\.(\d+\.\d+\.\d+\.\d+)\.x64\.cab",
        System.Text.RegularExpressions.RegexOptions.CultureInvariant);

    /// <summary>The newest x64 Fixed Version runtime the WebView2 page lists, from Microsoft's download host only; or null.</summary>
    public static (string Url, Version Version)? FixedRuntime(string page)
    {
        var text = page.Replace("\\u002F", "/", StringComparison.OrdinalIgnoreCase);
        (string, Version)? best = null;
        foreach (System.Text.RegularExpressions.Match m in FixedCab.Matches(text))
        {
            if (!Version.TryParse(m.Groups[1].Value, out var v)) continue;
            if (new Uri(m.Value).Host != WebView2Host) continue;
            if (best == null || v > best.Value.Item2) best = (m.Value, v);
        }
        return best;
    }

    /// <summary>Where the launcher keeps the Fixed Version runtime in a prefix.</summary>
    public static string FixedRuntimeRoot(string prefix) => Path.Combine(prefix, "drive_c", "AmericasLauncher", "WebView2");

    /// <summary>The folder with msedgewebview2.exe of the newest Fixed Version runtime unpacked in the prefix, or null.</summary>
    public static string? FixedRuntimeFolder(string prefix)
    {
        try
        {
            var root = FixedRuntimeRoot(prefix);
            if (!Directory.Exists(root)) return null;
            return Directory.EnumerateFiles(root, "msedgewebview2.exe", SearchOption.AllDirectories)
                // A failed/interrupted extraction must not count as an installed runtime on the next launch.
                .Where(file => !Path.GetRelativePath(root, file).Split(Path.DirectorySeparatorChar)
                    .Any(part => part.EndsWith(".part", StringComparison.OrdinalIgnoreCase)))
                .Select(Path.GetDirectoryName).OfType<string>()
                .OrderByDescending(d => d, StringComparer.Ordinal).FirstOrDefault();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }
    }

    /// <summary>The program that can unpack a .cab here (cabextract, 7z or bsdtar), with its arguments; or null.</summary>
    public static (string Tool, string[] Args)? CabTool(string cab, string dest, Func<string, string?> find)
    {
        if (find("cabextract") is { } c) return (c, ["-q", "-d", dest, cab]);
        if (find("7z") is { } z) return (z, ["x", "-y", "-o" + dest, cab]);
        if (find("bsdtar") is { } b) return (b, ["-xf", cab, "-C", dest]);
        return null;
    }

    /// <summary>Unpacks the runtime cab into a new folder under <see cref="FixedRuntimeRoot"/>; returns its msedgewebview2.exe folder.</summary>
    public static async Task<string> UnpackFixedRuntimeAsync(string cab, Version version, string prefix, Func<string, string?> find, CancellationToken ct = default)
    {
        var root = FixedRuntimeRoot(prefix);
        var target = Path.Combine(root, "Microsoft.WebView2.FixedVersionRuntime." + version + ".x64");
        var staging = target + ".part";
        if (Directory.Exists(staging)) Directory.Delete(staging, recursive: true);
        Directory.CreateDirectory(staging);
        var (tool, args) = CabTool(cab, staging, find)
            ?? throw new InvalidOperationException("Unpacking WebView2 needs cabextract (or 7z). Install it, for example:  sudo dnf install cabextract  ·  sudo apt install cabextract  ·  sudo pacman -S cabextract");
        var psi = new System.Diagnostics.ProcessStartInfo(tool) { UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true };
        foreach (var a in args) psi.ArgumentList.Add(a);
        using (var p = System.Diagnostics.Process.Start(psi)!)
        {
            var err = p.StandardError.ReadToEndAsync(ct);
            await p.StandardOutput.ReadToEndAsync(ct);
            await p.WaitForExitAsync(ct);
            if (p.ExitCode != 0) throw new InvalidDataException($"{Path.GetFileName(tool)} could not unpack WebView2: {(await err).Trim()}");
        }
        // Refuse anything that is not plain files and folders (a link could point outside the prefix).
        foreach (var e in new DirectoryInfo(staging).EnumerateFileSystemInfos("*", SearchOption.AllDirectories))
            if (e.LinkTarget != null) throw new InvalidDataException("The WebView2 archive contains a link.");
        if (!Directory.EnumerateFiles(staging, "msedgewebview2.exe", SearchOption.AllDirectories).Any())
            throw new InvalidDataException("The WebView2 archive has no msedgewebview2.exe.");
        if (Directory.Exists(target)) Directory.Delete(target, recursive: true);
        Directory.Move(staging, target);
        return FixedRuntimeFolder(prefix) ?? throw new InvalidDataException("The WebView2 archive has no msedgewebview2.exe.");
    }

    /// <summary>Whether the WebView2 runtime the setup app needs is installed in the Wine prefix <paramref name="prefix"/>.</summary>
    public static bool HasWebView2(string prefix)
    {
        foreach (var pf in new[] { "Program Files (x86)", "Program Files" })
        {
            var app = Path.Combine(prefix, "drive_c", pf, "Microsoft", "EdgeWebView", "Application");
            try
            {
                if (Directory.Exists(app) && Directory.EnumerateFiles(app, "msedgewebview2.exe", SearchOption.AllDirectories).Any()) return true;
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
        }
        return false;
    }
}
