// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;

namespace AmericasLauncher.Services;

/// <summary>
/// VODKA's replacement shaders (shader-replace\*.dxil), which vodka.exe needs beside it. Vodka-RDNA's releases hold none:
/// its scripts\get-runtimes.ps1 ("Shaders", Sync-LatestOgVodkaShaders) takes them from the newest release of VODKA
/// itself (git.gtahub.st/skuza/vodka, formerly github.com/skuza-oss/vodka): vodka-win64.zip, checked against that release's SHA256SUMS.txt, and only the files under
/// shader-replace\ taken out. This does the same, so no PowerShell is needed. A manifest beside them
/// (shader-pack-manifest.json, the script's own) lets a second run with the same release do nothing.
/// </summary>
public static class VodkaShaders
{
    public const string Folder = "shader-replace";
    public const string ManifestFile = "shader-pack-manifest.json";
    /// <summary>Where VODKA's newest release is asked for, in order: its home on git.gtahub.st, then GitHub, then VODKA
    /// Linux's releases (the same vodka-win64.zip and SHA256SUMS.txt) now that VODKA's own repository is gone.</summary>
    private static readonly string[] LatestApis =
    [
        "https://git.gtahub.st/api/v1/repos/skuza/vodka/releases/latest", "https://api.github.com/repos/skuza-oss/vodka/releases/latest",
        "https://git.gtahub.st/api/v1/repos/googlebing/Vodka_Linux/releases/latest",
    ];
    private static readonly string[] TrustedHosts =
        ["git.gtahub.st", "github.com", "api.github.com", "objects.githubusercontent.com", "release-assets.githubusercontent.com", "codeload.github.com"];

    /// <summary>Whether the folder has replacement shaders (at least one .dxil in shader-replace).</summary>
    public static bool Present(string runnerFolder)
    {
        var dir = Path.Combine(runnerFolder, Folder);
        return Directory.Exists(dir) && Directory.EnumerateFiles(dir, "*.dxil").Any();
    }

    /// <summary>The SHA-256 SHA256SUMS.txt gives for a file name (lower case), or null.</summary>
    public static string? ShaFor(string sums, string fileName)
    {
        foreach (var raw in sums.Split('\n'))
        {
            var line = raw.Trim();
            if (line.Length == 0 || line.StartsWith('#')) continue;
            var parts = line.Split((char[])[' ', '\t'], 2, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 2 && parts[0].Length == 64 && parts[0].All(Uri.IsHexDigit)
                && string.Equals(parts[1].Trim().TrimStart('*'), fileName, StringComparison.OrdinalIgnoreCase))
                return parts[0].ToLowerInvariant();
        }
        return null;
    }

    /// <summary>
    /// Takes the files directly under shader-replace/ out of VODKA's zip into <paramref name="target"/> (each written to a
    /// part file first, then moved in). Names other than plain file names are skipped. Returns name -> SHA-256.
    /// Throws when the zip has no .dxil there, so a changed release layout is not taken for a good install.
    /// </summary>
    public static Dictionary<string, string> Extract(string zipPath, string target)
    {
        using var zip = ZipFile.OpenRead(zipPath);
        var picked = zip.Entries.Select(e => (Entry: e, Name: ShaderName(e.FullName))).Where(x => x.Name != null && x.Entry.Name.Length > 0).ToList();
        if (!picked.Any(x => x.Name!.EndsWith(".dxil", StringComparison.OrdinalIgnoreCase)))
            throw new InvalidDataException("VODKA's release zip has no shader-replace/*.dxil files.");
        Directory.CreateDirectory(target);
        var hashes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var (entry, name) in picked)
        {
            var final = Path.Combine(target, name!);
            var part = final + "." + Guid.NewGuid().ToString("N") + ".part";
            entry.ExtractToFile(part, overwrite: true);
            using (var file = File.OpenRead(part)) hashes[name!] = Convert.ToHexString(SHA256.HashData(file)).ToLowerInvariant();
            File.Move(part, final, overwrite: true);
        }
        return hashes;
    }

    private static string? ShaderName(string fullName)
    {
        var norm = fullName.Replace('\\', '/');
        if (!norm.StartsWith(Folder + "/", StringComparison.Ordinal)) return null;
        var name = norm[(Folder.Length + 1)..];
        return name.Length > 0 && !name.StartsWith('.') && !name.Contains('/') && !name.Contains("..")
               && name.All(c => char.IsAsciiLetterOrDigit(c) || c is '.' or '_' or '-') ? name : null;
    }

    /// <summary>
    /// Puts the newest VODKA release's replacement shaders into the runner's shader-replace folder, unless the manifest
    /// says that release's are there already and every file still matches.
    /// </summary>
    public static async Task SyncAsync(HttpClient http, string runnerFolder, Action<string> log, CancellationToken ct = default)
    {
        using var release = JsonDocument.Parse(await LatestReleaseJsonAsync(http, ct));
        var tag = release.RootElement.TryGetProperty("tag_name", out var t) ? t.GetString() ?? "" : "";
        string? zipUrl = null, sumsUrl = null;
        foreach (var asset in release.RootElement.GetProperty("assets").EnumerateArray())
        {
            var name = asset.GetProperty("name").GetString();
            var url = asset.GetProperty("browser_download_url").GetString();
            if (string.Equals(name, "vodka-win64.zip", StringComparison.OrdinalIgnoreCase)) zipUrl = url;
            if (string.Equals(name, "SHA256SUMS.txt", StringComparison.OrdinalIgnoreCase)) sumsUrl = url;
        }
        if (zipUrl == null || sumsUrl == null) throw new InvalidDataException($"VODKA {tag} has no vodka-win64.zip or SHA256SUMS.txt.");
        foreach (var url in new[] { zipUrl, sumsUrl })
            if (!Uri.TryCreate(url, UriKind.Absolute, out var u) || u.Scheme != "https" || !TrustedHosts.Contains(u.Host.ToLowerInvariant()))
                throw new InvalidDataException("Refusing a VODKA download from outside git.gtahub.st and GitHub: " + url);

        var expected = ShaFor(await http.GetStringAsync(sumsUrl, ct), "vodka-win64.zip")
                       ?? throw new InvalidDataException($"VODKA {tag}'s SHA256SUMS.txt does not list vodka-win64.zip.");
        var target = Path.Combine(runnerFolder, Folder);
        var manifestPath = Path.Combine(runnerFolder, ManifestFile);
        if (ManifestMatches(manifestPath, tag, expected, target))
        {
            log($"VODKA {tag}'s replacement shaders are already in {target}.");
            return;
        }

        var stage = Directory.CreateTempSubdirectory("vodka-shaders-").FullName;
        try
        {
            log($"Downloading VODKA {tag}'s replacement shaders (vodka-win64.zip)...");
            var zip = Path.Combine(stage, "vodka-win64.zip");
            await using (var source = await http.GetStreamAsync(zipUrl, ct))
            await using (var file = File.Create(zip))
                await source.CopyToAsync(file, ct);
            string actual;
            await using (var file = File.OpenRead(zip)) actual = Convert.ToHexString(await SHA256.HashDataAsync(file, ct)).ToLowerInvariant();
            if (actual != expected) throw new InvalidDataException($"VODKA {tag}'s zip does not match its SHA256SUMS.txt.");
            var files = Extract(zip, target);
            await File.WriteAllTextAsync(manifestPath, JsonSerializer.Serialize(new { tag, archiveSha256 = expected, files }), ct);
            log($"{files.Count} replacement shaders of VODKA {tag} are in {target}.");
        }
        finally
        {
            try { Directory.Delete(stage, recursive: true); } catch (IOException) { /* a temp folder */ }
        }
    }

    /// <summary>The newest release's JSON from the first of <see cref="LatestApis"/> that answers; the first error when none does.</summary>
    private static async Task<string> LatestReleaseJsonAsync(HttpClient http, CancellationToken ct)
    {
        Exception? first = null;
        foreach (var api in LatestApis)
        {
            try { return await http.GetStringAsync(api, ct); }
            catch (HttpRequestException ex) { first ??= ex; }
            catch (TaskCanceledException ex) when (!ct.IsCancellationRequested) { first ??= ex; }
        }
        System.Runtime.ExceptionServices.ExceptionDispatchInfo.Throw(first!);
        throw first!;
    }

    /// <summary>The manifest names this release and archive, and every file it lists is there with its SHA-256.</summary>
    public static bool ManifestMatches(string manifestPath, string tag, string archiveSha256, string target)
    {
        try
        {
            if (!File.Exists(manifestPath)) return false;
            using var doc = JsonDocument.Parse(File.ReadAllText(manifestPath));
            var root = doc.RootElement;
            if (root.GetProperty("tag").GetString() != tag
                || !string.Equals(root.GetProperty("archiveSha256").GetString(), archiveSha256, StringComparison.OrdinalIgnoreCase)) return false;
            var any = false;
            foreach (var file in root.GetProperty("files").EnumerateObject())
            {
                any = true;
                var path = Path.Combine(target, file.Name);
                if (!File.Exists(path)) return false;
                using var stream = File.OpenRead(path);
                if (!string.Equals(Convert.ToHexString(SHA256.HashData(stream)), file.Value.GetString(), StringComparison.OrdinalIgnoreCase)) return false;
            }
            return any;
        }
        catch (Exception e) when (e is IOException or JsonException or KeyNotFoundException or InvalidOperationException)
        {
            return false;
        }
    }
}
