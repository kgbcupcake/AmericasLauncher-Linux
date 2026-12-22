// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;

namespace AmericasLauncher.Services;

/// <summary>
/// Leonida Exchange (upstream v3.4.8), a stock market on the phone, built on VISE 0.6.0. The newest stable release's
/// win64 zip is downloaded and checked against the SHA-256 digest GitHub reports for it. Its Install.ps1 needs Windows'
/// own system files, so it cannot run here: the launcher does what it does instead. Every file is checked against the
/// package's runtime\SHA256SUMS.txt, vise.ini is kept, a loader (xinput1_4.dll) or VISE runtime from someone else stops
/// the install with nothing changed, replaced files are copied to Leonida-backups first and everything is put back when
/// a copy fails. A manifest records what was written, so Delete removes only those files and restores the replaced
/// ones. Saves and LeonidaExchange.history are never in it.
/// </summary>
public static class LeonidaPackage
{
    public const string PageUrl = "https://github.com/Geovannisz/leonida-exchange";
    private const string LatestApi = "https://api.github.com/repos/Geovannisz/leonida-exchange/releases/latest";

    /// <summary>The runtime files Install.ps1 places, with where they go (vise-luau.asi goes into plugins).</summary>
    private static readonly (string Source, string Target)[] RuntimeFiles =
    [
        ("plugins/LeonidaExchange.asi", "plugins/LeonidaExchange.asi"),
        ("vise_core.dll", "vise_core.dll"),
        ("vise-luau.asi", "plugins/vise-luau.asi"),
        ("profiles/1.0.2.1.json", "profiles/1.0.2.1.json"),
        ("profiles/natives.1.0.2.1.json", "profiles/natives.1.0.2.1.json"),
        ("vise.ini", "vise.ini"),
        ("vise-bundle.json", "vise-bundle.json"),
        ("xinput1_4.dll", "xinput1_4.dll"),
    ];

    /// <summary>The 0.5.2 bundle's own xinput1_4.dll, which an upgrade from it may replace.</summary>
    private const string Vise052Loader = "90d377f525d0b66fb5006269f0745f90c5b578b306121f50ff13a250635d136f";

    public sealed record Release(string Tag, string ZipUrl, string Sha256);

    public sealed class FileEntry
    {
        public string Path { get; set; } = "";
        /// <summary>Whether the file was there before the first install. Those are restored, the others are deleted.</summary>
        public bool Existed { get; set; }
        /// <summary>The copy of the replaced file in Leonida-backups, or null when nothing was replaced.</summary>
        public string? Backup { get; set; }
    }

    public sealed class Manifest
    {
        public string Runner { get; set; } = "";
        public string ExeDir { get; set; } = "";
        public string Tag { get; set; } = "";
        public List<FileEntry> Files { get; set; } = new();
    }

    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public static string StateDir => Path.Combine(Paths.Root, "leonida");

    private static string ManifestPath(string runner) =>
        Path.Combine(StateDir, string.Concat(runner.Select(c => char.IsLetterOrDigit(c) ? c : '_')) + ".json");

    public static Manifest? LoadManifest(string runner)
    {
        try
        {
            var path = ManifestPath(runner);
            return File.Exists(path) ? JsonSerializer.Deserialize<Manifest>(File.ReadAllText(path)) : null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            return null;   // an unreadable manifest counts as not installed; nothing is deleted from it
        }
    }

    private static void SaveManifest(Manifest m)
    {
        Directory.CreateDirectory(StateDir);
        File.WriteAllText(ManifestPath(m.Runner), JsonSerializer.Serialize(m, JsonOptions));
    }

    /// <summary>The newest stable release and its win64 zip, with the digest GitHub reports for it.</summary>
    public static async Task<Release> LatestAsync(HttpClient http)
    {
        using var doc = JsonDocument.Parse(await http.GetStringAsync(LatestApi));
        var root = doc.RootElement;
        var tag = root.GetProperty("tag_name").GetString() ?? throw new InvalidOperationException("The release has no tag.");
        foreach (var asset in root.GetProperty("assets").EnumerateArray())
        {
            var name = asset.GetProperty("name").GetString() ?? "";
            if (!name.EndsWith("win64.zip", StringComparison.OrdinalIgnoreCase)) continue;
            var digest = asset.TryGetProperty("digest", out var d) ? d.GetString() ?? "" : "";
            if (!digest.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("The release file has no SHA-256 digest, so it is not installed.");
            var url = asset.GetProperty("browser_download_url").GetString() ?? throw new InvalidOperationException("The release file has no download link.");
            return new Release(tag, url, digest["sha256:".Length..].ToLowerInvariant());
        }
        throw new InvalidOperationException("The release has no win64 zip.");
    }

    /// <summary>Downloads the zip into <paramref name="work"/>, checks its digest and unpacks it. Returns the package folder (the one with Install.ps1).</summary>
    public static async Task<string> DownloadAsync(HttpClient http, Release release, string work, Action<long, long?>? progress = null)
    {
        var zip = Path.Combine(work, "leonida.zip");
        await ReleaseDownload.DownloadAsync(http, release.ZipUrl, zip, progress);
        if (HashOf(zip) != release.Sha256)
            throw new InvalidDataException("The download does not match the published SHA-256. Nothing was installed.");
        var folder = Path.Combine(work, "package");
        await Task.Run(() => ZipFile.ExtractToDirectory(zip, folder));
        var script = Directory.GetFiles(folder, "Install.ps1", SearchOption.AllDirectories).FirstOrDefault()
                     ?? throw new InvalidDataException("The release has no Install.ps1, so its layout is not known.");
        return Path.GetDirectoryName(script)!;
    }

    /// <summary>
    /// Puts the package into <paramref name="runnerDir"/> (the folder of the runner's exe) as Install.ps1 does and records
    /// what was written. Throws, with nothing changed, when another loader or VISE runtime is there.
    /// </summary>
    /// <remarks>
    /// With a newer VISE in the runner (the official one the launcher installs first), only Leonida's own files go in:
    /// its plugin, its scripts and its icon. VISE's runtime is VISE's, and stays as VISE's installer put it.
    /// </remarks>
    public static void Install(string package, string runner, string runnerDir, string tag, Action<string> log)
    {
        // Leonida Exchange is made for the VISE its release bundles (1.3.1: VISE 0.9.7). Upstream's installer keeps a VISE
        // only when it is at least that new; on an older one the new plugin refused to load ("[LX] Cannot load scripts or
        // required GameUI v1 phone, picture and save API"). VISE is updated by VISE's own installer, so this one stops.
        if (TooOldVise(ViseBundle.InstalledVersion(runnerDir), ViseBundle.InstalledVersion(Path.Combine(package, "runtime"))) is { } tooOld)
            throw new InvalidOperationException(
                $"Leonida Exchange {tag} is made for VISE {tooOld.Needed}, and VISE {tooOld.Installed} is installed in {runnerDir}. " +
                "Update VISE on the Mods page first, then install Leonida Exchange again. Nothing was changed.");
        var pluginOnly = ViseBundle.InstalledVersion(runnerDir) is { } vise && vise > new Version(0, 6, 0);
        if (pluginOnly) log($"VISE {ViseBundle.InstalledVersion(runnerDir)} is in {runnerDir}: only Leonida Exchange's own files are installed.");
        var plan = Plan(package, runnerDir, pluginOnly);
        var existing = LoadManifest(runner);
        // Whether each file was there before the launcher first installed Leonida (the first manifest knows it).
        bool Existed(string rel) => existing?.Files.FirstOrDefault(f => f.Path.Equals(rel, StringComparison.OrdinalIgnoreCase)) is { } f
            ? f.Existed : File.Exists(Path.Combine(runnerDir, rel));
        var before = plan.Keys.ToDictionary(k => k, Existed, StringComparer.OrdinalIgnoreCase);

        var changes = plan.Where(p => !(File.Exists(Path.Combine(runnerDir, p.Key)) && HashOf(Path.Combine(runnerDir, p.Key)) == HashOf(p.Value)))
            .ToList();
        var backup = Path.Combine(runnerDir, "Leonida-backups", Guid.NewGuid().ToString("N"));
        var done = new Stack<string>();
        try
        {
            foreach (var (rel, source) in changes)
            {
                var target = Path.Combine(runnerDir, rel);
                Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                if (File.Exists(target))
                {
                    var copy = Path.Combine(backup, rel);
                    Directory.CreateDirectory(Path.GetDirectoryName(copy)!);
                    File.Copy(target, copy);
                }
                done.Push(rel);
                File.Copy(source, target, overwrite: true);
                if (HashOf(target) != HashOf(source)) throw new IOException($"{rel} was not copied correctly.");
            }
        }
        catch
        {
            while (done.Count > 0)
            {
                var rel = done.Pop();
                var target = Path.Combine(runnerDir, rel);
                var copy = Path.Combine(backup, rel);
                try
                {
                    if (File.Exists(copy)) File.Copy(copy, target, overwrite: true);
                    else if (File.Exists(target)) File.Delete(target);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* the rest is still put back */ }
            }
            throw;
        }
        log($"{changes.Count} file(s) installed or updated in {runnerDir}.");
        if (Directory.Exists(backup)) log("The replaced files were copied to " + backup);

        var manifest = existing ?? new Manifest { Runner = runner };
        manifest.ExeDir = runnerDir;
        manifest.Tag = tag;
        foreach (var rel in plan.Keys)
        {
            if (manifest.Files.Any(f => f.Path.Equals(rel, StringComparison.OrdinalIgnoreCase))) continue;
            var copy = Path.Combine(backup, rel);
            manifest.Files.Add(new FileEntry { Path = rel, Existed = before[rel], Backup = before[rel] && File.Exists(copy) ? copy : null });
        }
        SaveManifest(manifest);
    }

    /// <summary>
    /// The files Install.ps1 writes, by their path in the runner folder, with their source in the package. The runtime
    /// files are checked against SHA256SUMS.txt, and the same refusals apply as in the script.
    /// </summary>
    /// <summary>
    /// The installed VISE and the one the package was made for, when the installed one is a newer series than 0.6 (so only
    /// the plugin would go in) but older than the package's; null when there is nothing to stop for.
    /// </summary>
    internal static (Version Installed, Version Needed)? TooOldVise(Version? installed, Version? bundled) =>
        installed is { } vise && vise > new Version(0, 6, 0) && bundled is { } need && vise < need ? (vise, need) : null;

    internal static Dictionary<string, string> Plan(string package, string runnerDir, bool pluginOnly = false)
    {
        var runtime = Path.Combine(package, "runtime");
        var sums = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var line in File.ReadAllLines(Path.Combine(runtime, "SHA256SUMS.txt")))
        {
            if (line.Length < 67 || line[64] != ' ' || line[65] != ' ') throw new InvalidDataException("The package's SHA256SUMS.txt cannot be read.");
            sums[line[66..].Replace('\\', '/')] = line[..64].ToLowerInvariant();
        }

        // VISE 0.5.2 (an upgrade) or 0.6.0 for the game's build 1.0.2.1 can be there; another version cannot.
        var upgrade = false;
        var bundle = Path.Combine(runnerDir, "vise-bundle.json");
        if (File.Exists(bundle) && !pluginOnly)
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(bundle));
            var version = doc.RootElement.TryGetProperty("version", out var v) ? (v.GetString() ?? "").TrimStart('v') : "";
            var build = doc.RootElement.TryGetProperty("target_build", out var b) ? b.GetString() : null;
            if (version is not ("0.5.2" or "0.6.0") || build != "1.0.2.1")
                throw new InvalidOperationException("A different VISE version is installed in this runner. Use a separate runner folder with VISE 0.6.0.");
            upgrade = version == "0.5.2";
        }

        var files = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var (rel, target) in RuntimeFiles)
        {
            if (pluginOnly && !IsOwn(target)) continue;
            var source = Path.Combine(runtime, rel);
            if (!sums.TryGetValue(rel, out var sum) || HashOf(source) != sum) throw new InvalidDataException($"The package's {rel} does not match its SHA256SUMS.txt.");
            var dest = Path.Combine(runnerDir, target);
            if (File.Exists(dest))
            {
                // The player's vise.ini is kept; a bundle file is only replaced on an upgrade from 0.5.2.
                if (rel == "vise.ini" || (!upgrade && rel == "vise-bundle.json")) continue;
                var current = HashOf(dest);
                if (current == sum) continue;
                if (rel is "vise_core.dll" or "vise-luau.asi" && !upgrade && !File.Exists(Path.Combine(runnerDir, "scripts", "leonida_exchange.luau")))
                    throw new InvalidOperationException($"Another VISE runtime is in {dest}. Install the official VISE 0.6.0 first. Nothing was changed.");
                if (rel == "xinput1_4.dll" && !(upgrade && current == Vise052Loader))
                    throw new InvalidOperationException($"Another loader owns {dest}. Nothing was changed.");
            }
            files[target] = source;
        }

        var lib = Path.Combine(package, "scripts", "lib");
        if (Directory.Exists(lib))
            foreach (var file in Directory.EnumerateFiles(lib, "lx_*"))
                if (Path.GetExtension(file).ToLowerInvariant() is ".luau" or ".wav")
                    files["LeonidaExchange/lib/" + Path.GetFileName(file)] = file;
        if (!files.ContainsKey("LeonidaExchange/lib/lx_market.luau")) throw new InvalidDataException("The release's scripts are missing.");
        files["scripts/leonida_exchange/icon.png"] = Path.Combine(package, "scripts", "leonida_exchange", "icon.png");
        files["LeonidaExchange/leonida_exchange.luau"] = Path.Combine(package, "scripts", "leonida_exchange.luau");
        return files;
    }

    /// <summary>Leonida Exchange's own files: its plugin, its scripts folder and its icon. Everything else is VISE's.</summary>
    internal static bool IsOwn(string path) =>
        path.Equals("plugins/LeonidaExchange.asi", StringComparison.OrdinalIgnoreCase)
        || path.StartsWith("LeonidaExchange/", StringComparison.OrdinalIgnoreCase)
        || path.StartsWith("scripts/leonida_exchange/", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Removes Leonida Exchange's own files and puts back the ones it replaced. VISE's files stay, shared with the other
    /// VISE mods (as Leonida's own guide says); saves and LeonidaExchange.history stay too.
    /// </summary>
    public static string Delete(string runner)
    {
        var m = LoadManifest(runner);
        if (m == null) return $"{runner}: nothing installed by the launcher.";
        var removed = 0;
        foreach (var f in m.Files.Where(f => IsOwn(f.Path)))
        {
            var target = Path.Combine(m.ExeDir, f.Path);
            if (!f.Existed)
            {
                if (File.Exists(target)) { File.Delete(target); removed++; }
            }
            else if (f.Backup != null && File.Exists(f.Backup))
                File.Copy(f.Backup, target, overwrite: true);
        }
        File.Delete(ManifestPath(runner));
        return $"{runner}: {removed} file(s) removed; the files it replaced were put back. VISE stays for the other mods.";
    }

    /// <summary>VISE's loader is beside the runner's exe (with vise_core.dll, which it starts).</summary>
    public static bool HasViseLoader(string exeDir) =>
        File.Exists(Path.Combine(exeDir, "vise_core.dll")) && ViseBundle.IsViseLoader(Path.Combine(exeDir, "xinput1_4.dll"));

    private static string HashOf(string file)
    {
        using var stream = File.OpenRead(file);
        return Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();
    }
}
