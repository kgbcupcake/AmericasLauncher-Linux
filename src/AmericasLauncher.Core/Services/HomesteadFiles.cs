// SPDX-License-Identifier: GPL-2.0-only
using System.IO.Compression;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>
/// Installs Homestead into a runner's mods folder the way the creator's own installer does (homestead-installer 2.0,
/// Installer/package.ps1: Install-Homestead and Remove-Homestead), so neither its PowerShell window nor WebView2 is
/// needed: the mod's release ZIP (Homestead-VERSION.zip from git.gtahub.st/seven/homestead, checked against the release's
/// SHA256SUMS.txt) carries Homestead/MANIFEST.txt, a list of every file with its SHA-256 and size. Every listed file is
/// checked before anything in the mods folder changes. homestead.dll goes out first and back in last, so the game never
/// loads a half-replaced set; files only the old list named are removed; files no list names (the log, home packs, the
/// player's pictures) stay. The licence lets each player download Homestead from the creator, so the launcher only ever
/// fetches it from there.
/// </summary>
internal static partial class HomesteadFiles
{
    public const string Manifest = "Homestead/MANIFEST.txt";
    private const string Folder = "Homestead";

    /// <summary>The mod's newest release with Homestead-VERSION.zip and SHA256SUMS.txt, both from the creator's own page.</summary>
    public static HomesteadPackage.Release? NewestMod(JsonElement releases)
    {
        if (releases.ValueKind != JsonValueKind.Array) return null;
        foreach (var r in releases.EnumerateArray())
        {
            if (r.ValueKind != JsonValueKind.Object || r.TryGetProperty("draft", out var d) && d.ValueKind == JsonValueKind.True) continue;
            var tag = Text(r, "tag_name");
            if (!BogdyPackage.IsGameTag(tag) || tag.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0) continue;
            if (!r.TryGetProperty("assets", out var assets) || assets.ValueKind != JsonValueKind.Array) continue;
            var version = tag.TrimStart('v');
            var zipName = $"Homestead-{version}.zip";   // not the -pengvin.zip, which is for Linux-native PengVIn
            var zip = assets.EnumerateArray().FirstOrDefault(a => Text(a, "name").Equals(zipName, StringComparison.OrdinalIgnoreCase));
            var sums = assets.EnumerateArray().FirstOrDefault(a => Text(a, "name").Equals("SHA256SUMS.txt", StringComparison.OrdinalIgnoreCase));
            if (zip.ValueKind != JsonValueKind.Object || sums.ValueKind != JsonValueKind.Object) continue;
            var own = HomesteadPackage.PageUrl + "/releases/download/" + tag + "/";
            var url = Text(zip, "browser_download_url");
            var sumsUrl = Text(sums, "browser_download_url");
            if (!url.StartsWith(own, StringComparison.Ordinal) || !sumsUrl.StartsWith(own, StringComparison.Ordinal)) continue;
            var size = zip.TryGetProperty("size", out var s) && s.TryGetInt64(out var n) ? n : 0;
            var pre = r.TryGetProperty("prerelease", out var p) && p.ValueKind == JsonValueKind.True;
            return new HomesteadPackage.Release(tag, Text(zip, "name"), url, size, sumsUrl, pre);
        }
        return null;
    }

    /// <summary>
    /// Downloads the release's ZIP into <paramref name="folder"/> and checks it against the release's SHA256SUMS.txt (a
    /// release that does not list it is refused). Returns the ZIP; a download that does not match is deleted.
    /// </summary>
    public static async Task<string> DownloadAsync(HttpClient http, HomesteadPackage.Release release, string folder,
        Action<string> log, Action<string>? progress, CancellationToken ct = default)
    {
        Directory.CreateDirectory(folder);
        var zip = Path.Combine(folder, release.ZipName);
        log($"Downloading {release.ZipName} ({release.Size / (1024 * 1024)} MB) from {HomesteadPackage.PageUrl}...");
        await ReleaseDownload.DownloadAsync(http, release.ZipUrl, zip,
            (done, total) => progress?.Invoke(total is > 0 ? $"{done * 100 / total}%" : $"{done / 1048576} MB"), ct);
        var expected = BogdyPackage.SumFor(await http.GetStringAsync(release.SumsUrl, ct), release.ZipName);
        progress?.Invoke("Checking the download...");
        var actual = await Task.Run(() =>
        {
            using var fs = File.OpenRead(zip);
            return Convert.ToHexString(SHA256.HashData(fs)).ToLowerInvariant();
        }, ct);
        if (expected.Length == 0 || actual != expected)
        {
            try { File.Delete(zip); } catch (IOException) { }
            throw new InvalidDataException(expected.Length == 0
                ? $"The release's SHA256SUMS.txt names no {release.ZipName}, so it was not used."
                : $"The SHA-256 of {release.ZipName} does not match its release's SHA256SUMS.txt, so it was not used.");
        }
        log($"{release.ZipName} SHA-256 matches its release: {expected}");
        return zip;
    }

    public sealed record Listed(long Size, string Sha);

    // One line of a release's list: SHA-256, size and a name that stays inside the mods folder (package.ps1's $ListLine).
    [GeneratedRegex("""^([0-9a-f]{64})\s+(\d{1,12})\s+(homestead\.dll|Homestead(?:/(?!(?i:CON|PRN|NUL|AUX|COM\d|LPT\d)(?:\.|/|\s|$))[^\x00-\x20\x7f/\\:<>|"?*]*(?<!\.))+)\s*$""")]
    private static partial Regex ListLine();

    [GeneratedRegex(@"\AHomestead ([^ |\r\n]+)( \| |\r?\n)")]
    private static partial Regex FirstLine();

    /// <summary>The version a manifest names on its first line ("Homestead 0.6.0 | commit"), or null.</summary>
    public static string? VersionOf(string manifest) => FirstLine().Match(manifest) is { Success: true } m ? m.Groups[1].Value : null;

    /// <summary>The files a manifest lists, by name (package.ps1's Read-Files). Throws on a line it does not expect.</summary>
    public static SortedDictionary<string, Listed> ReadFiles(string manifest)
    {
        var named = new SortedDictionary<string, Listed>(StringComparer.Ordinal);
        var lines = manifest.Split('\n');
        for (var i = 1; i < lines.Length; i++)
        {
            if (lines[i].Trim().Length == 0) continue;
            var line = ListLine().Match(lines[i].TrimEnd('\r'));
            var name = line.Groups[3].Value;
            if (!line.Success || name.Contains("//") || name.EndsWith('/') || name == Manifest)
                throw new InvalidDataException("Unexpected line in the Homestead file list: " + lines[i].Trim());
            named[name] = new(long.Parse(line.Groups[2].Value), line.Groups[1].Value);
        }
        if (!named.ContainsKey(HomesteadPackage.ModDll)) throw new InvalidDataException("Unreadable Homestead file list.");
        return named;
    }

    /// <summary>The version installed in <paramref name="mods"/> (its MANIFEST.txt), or null.</summary>
    public static string? InstalledVersion(string mods)
    {
        try
        {
            var list = Path.Combine(mods, Manifest);
            return File.Exists(list) && File.Exists(Path.Combine(mods, HomesteadPackage.ModDll)) ? VersionOf(File.ReadAllText(list)) : null;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }
    }

    /// <summary>
    /// Puts the release in <paramref name="zipPath"/> into <paramref name="mods"/> in place of the one there
    /// (Install-Homestead). Returns the version installed.
    /// </summary>
    public static string Install(string zipPath, string mods, Action<string>? progress = null, CancellationToken ct = default)
    {
        if (File.Exists(Path.Combine(mods, HomesteadPackage.StartDll)))
            throw new InvalidOperationException("The older Homestead setup is still in this folder, with your payment history. Move it with Homestead's guide first.");
        using var zip = ZipFile.OpenRead(zipPath);
        var manifestEntry = zip.GetEntry(Manifest);
        if (manifestEntry == null || manifestEntry.Length > 4 * 1024 * 1024) throw new InvalidDataException($"{Path.GetFileName(zipPath)} is not a Homestead download.");
        string text;
        using (var reader = new StreamReader(manifestEntry.Open())) text = reader.ReadToEnd();
        var version = VersionOf(text) ?? throw new InvalidDataException("Unreadable Homestead file list.");
        var listed = ReadFiles(text);

        progress?.Invoke("Checking the download...");
        foreach (var (name, expected) in listed)
        {
            ct.ThrowIfCancellationRequested();
            var entry = zip.GetEntry(name);
            if (entry == null || entry.Length != expected.Size || Sha(entry) != expected.Sha)
                throw new InvalidDataException($"This download is incomplete or changed ({name}). Download it again.");
        }

        Directory.CreateDirectory(Path.Combine(mods, Folder));
        SortedDictionary<string, Listed>? before = null;
        var oldList = Path.Combine(mods, Manifest);
        if (File.Exists(oldList))
            try { before = ReadFiles(File.ReadAllText(oldList)); }
            catch (InvalidDataException) { /* only its leftovers stay behind */ }
        DeleteFile(Path.Combine(mods, HomesteadPackage.ModDll), "Close the game first, then try again.");
        DeleteFile(oldList);

        void Put(string name)
        {
            var to = Path.Combine(mods, name.Replace('/', Path.DirectorySeparatorChar));
            if (Same(to, listed[name])) return;
            Directory.CreateDirectory(Path.GetDirectoryName(to)!);
            var part = to + ".homestead-part";
            using (var input = zip.GetEntry(name)!.Open())
            using (var output = File.Create(part))
                input.CopyTo(output);
            if (!Same(part, listed[name]))
            {
                DeleteFile(part);
                throw new InvalidDataException($"This download is incomplete or changed ({name}). Download it again.");
            }
            DeleteFile(to);
            File.Move(part, to);
        }

        progress?.Invoke("Copying Homestead's files...");
        foreach (var name in listed.Keys)
        {
            ct.ThrowIfCancellationRequested();
            if (name != HomesteadPackage.ModDll) Put(name);
        }
        if (before != null)
        {
            foreach (var name in before.Keys.Where(n => !listed.ContainsKey(n)))
                DeleteFile(Path.Combine(mods, name.Replace('/', Path.DirectorySeparatorChar)));
            RemoveEmptyFolders(mods);
        }
        File.WriteAllText(oldList, text);
        Put(HomesteadPackage.ModDll);
        return version;
    }

    /// <summary>
    /// Takes out the files the installed release listed, its list and its log (Remove-Homestead). Homes and settings are
    /// in the saves and stay.
    /// </summary>
    public static void Remove(string mods)
    {
        if (File.Exists(Path.Combine(mods, HomesteadPackage.StartDll)))
            throw new InvalidOperationException("This folder has the older Homestead setup. Remove it with Homestead's guide.");
        SortedDictionary<string, Listed>? installed = null;
        var list = Path.Combine(mods, Manifest);
        try { if (File.Exists(list)) installed = ReadFiles(File.ReadAllText(list)); }
        catch (InvalidDataException) { /* without a readable list only the DLL, the list and the log are known to be Homestead's */ }
        DeleteFile(Path.Combine(mods, HomesteadPackage.ModDll), "Close the game first, then try again.");
        if (installed != null)
            foreach (var name in installed.Keys) DeleteFile(Path.Combine(mods, name.Replace('/', Path.DirectorySeparatorChar)));
        DeleteFile(list);
        DeleteFile(Path.Combine(mods, "Homestead", "homestead.log"));
        RemoveEmptyFolders(mods);
    }

    // Only an empty folder goes: what the player added keeps it.
    private static void RemoveEmptyFolders(string mods)
    {
        foreach (var folder in new[] { "Homestead/pictures", "Homestead/properties", "Homestead/pets", Folder })
        {
            var path = Path.Combine(mods, folder.Replace('/', Path.DirectorySeparatorChar));
            if (Directory.Exists(path) && !Directory.EnumerateFileSystemEntries(path).Any()) Directory.Delete(path);
        }
    }

    private static void DeleteFile(string path, string? problem = null)
    {
        try { File.Delete(path); }
        catch (DirectoryNotFoundException) { }
        catch (Exception e) when (problem != null && e is IOException or UnauthorizedAccessException) { throw new IOException(problem, e); }
    }

    private static bool Same(string path, Listed expected)
    {
        var file = new FileInfo(path);
        if (!file.Exists || file.Length != expected.Size) return false;
        using var fs = file.OpenRead();
        return Convert.ToHexString(SHA256.HashData(fs)).Equals(expected.Sha, StringComparison.OrdinalIgnoreCase);
    }

    private static string Sha(ZipArchiveEntry entry)
    {
        using var stream = entry.Open();
        return Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();
    }

    private static string Text(JsonElement e, string key) =>
        e.ValueKind == JsonValueKind.Object && e.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";
}
