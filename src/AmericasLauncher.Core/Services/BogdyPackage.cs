// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>
/// VIctory - Bogdy (git.victorybogdy.com/victory-bogdy/victory-bogdy) as a ready-made package: the
/// newest release tag that starts with "v" (launcher-* and other tags are not the game) is downloaded as its zip parts,
/// joined, checked against the release's SHA256SUMS.txt, and unpacked into <see cref="Root"/>. Nothing is built.
/// On Linux the package's own linux/play.sh starts it (Proton through umu-launcher, packages from v2.4 on), told the
/// folders Bogdy's own Linux launcher uses; on Windows its PLAY.cmd, as upstream.
/// </summary>
public static partial class BogdyPackage
{
    public const string Repo = "victory-bogdy/victory-bogdy";
    public const string Site = "https://git.victorybogdy.com";
    public const string PageUrl = Site + "/" + Repo;
    public const string ReleasesApi = Site + "/api/v1/repos/" + Repo + "/releases?limit=50";
    public const string Exe = "victory-amd.exe";
    public const string GameFolderFile = "game-folder.txt";
    public const string VersionFile = "installed-version.txt";
    /// <summary>The package's own files (relative paths, data and mods left out), so Uninstall removes those and nothing else.</summary>
    public const string ManifestFile = "americaslauncher-files.txt";

    /// <summary>
    /// %LOCALAPPDATA%\VIctoryBogdy on Windows, ~/.local/share/VIctoryBogdy (XDG_DATA_HOME) on Linux: the folders upstream
    /// and Bogdy's own launcher use, so the saves in its data folder are the same ones.
    /// </summary>
    public static string Root => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VIctoryBogdy");

    public static string ExePath => Path.Combine(Root, Exe);

    /// <summary>The package's Linux start, in packages from v2.4 on.</summary>
    public static string PlayScript => Path.Combine(Root, "linux", "play.sh");

    /// <summary>The tag of the installed package, or null when none is installed.</summary>
    public static string? InstalledTag
    {
        get
        {
            try
            {
                var path = Path.Combine(Root, VersionFile);
                if (!File.Exists(path)) return null;
                var tag = File.ReadAllText(path).Trim();
                return tag.Length == 0 ? null : tag;
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }
        }
    }

    public sealed record Asset(string Name, string Url, long Size);

    /// <summary>One release: its tag, the zip's file name, the zip's parts in order (one for a single zip), and its SHA256SUMS.txt.</summary>
    public sealed record Release(string Tag, string ZipName, IReadOnlyList<Asset> Parts, string? SumsUrl, bool Prerelease);

    /// <summary>The game's releases of a Gitea release list, newest first. Launcher and other tags, drafts and releases without a zip are left out.</summary>
    public static List<Release> Parse(JsonElement releases)
    {
        var list = new List<Release>();
        if (releases.ValueKind != JsonValueKind.Array) return list;
        foreach (var r in releases.EnumerateArray())
        {
            if (r.TryGetProperty("draft", out var draft) && draft.ValueKind == JsonValueKind.True) continue;
            var tag = Text(r, "tag_name");
            if (!IsGameTag(tag)) continue;
            var assets = new List<Asset>();
            if (r.TryGetProperty("assets", out var a) && a.ValueKind == JsonValueKind.Array)
                foreach (var asset in a.EnumerateArray())
                {
                    var size = asset.TryGetProperty("size", out var s) && s.TryGetInt64(out var n) ? n : 0;
                    assets.Add(new Asset(Text(asset, "name"), Text(asset, "browser_download_url"), size));
                }
            if (PartsOf(assets) is not { } parts) continue;
            var sums = assets.FirstOrDefault(x => x.Name.Equals("SHA256SUMS.txt", StringComparison.OrdinalIgnoreCase))?.Url;
            var pre = r.TryGetProperty("prerelease", out var p) && p.ValueKind == JsonValueKind.True;
            list.Add(new Release(tag, parts.Zip, parts.Files, sums, pre));
        }
        return list;
    }

    /// <summary>"v2.5.0" is the game; "launcher-v1.8.0", "deps-v1" and "engine-catalog" are not.</summary>
    public static bool IsGameTag(string tag) => tag.Length >= 2 && tag[0] == 'v' && char.IsDigit(tag[1]);

    /// <summary>The zip's parts (name.zip.001 ... .NNN, in order, none missing), or one single .zip file.</summary>
    public static (string Zip, IReadOnlyList<Asset> Files)? PartsOf(IReadOnlyList<Asset> assets)
    {
        var numbered = new List<(Asset Asset, string Zip, int Index)>();
        foreach (var asset in assets)
        {
            var m = PartName().Match(asset.Name);
            if (m.Success) numbered.Add((asset, m.Groups[1].Value, int.Parse(m.Groups[2].Value)));
        }
        foreach (var group in numbered.GroupBy(x => x.Zip, StringComparer.OrdinalIgnoreCase))
        {
            var ordered = group.OrderBy(x => x.Index).ToList();
            if (ordered.Select((x, i) => x.Index == i + 1).All(ok => ok))
                return (group.Key, ordered.Select(x => x.Asset).ToList());
        }
        if (assets.FirstOrDefault(a => a.Name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)) is { } single)
            return (single.Name, new[] { single });
        return null;
    }

    [GeneratedRegex(@"^(.+\.zip)\.(\d{3})$", RegexOptions.IgnoreCase)]
    private static partial Regex PartName();

    /// <summary>The SHA-256 SHA256SUMS.txt gives for <paramref name="name"/> ("hash  name" or "hash *name"), or "" when it names none.</summary>
    public static string SumFor(string sums, string name)
    {
        foreach (var line in sums.Split('\n'))
        {
            var parts = line.Trim().Split([' ', '\t'], 2, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 2) continue;
            var file = parts[1].Trim().TrimStart('*');
            if (file.Equals(name, StringComparison.OrdinalIgnoreCase) && parts[0].Length == 64 && parts[0].All(Uri.IsHexDigit))
                return parts[0].ToLowerInvariant();
        }
        return "";
    }

    /// <summary>
    /// Downloads the release's parts into a folder only this user can open, joins them into the zip, checks it against
    /// SHA256SUMS.txt when the release names it there, unpacks it and copies it into <see cref="Root"/>. Then writes the
    /// game folder and the installed tag, and deletes the temporary files. Files the player made (data, mods,
    /// game-folder.txt) are never overwritten or deleted.
    /// </summary>
    public static async Task InstallAsync(HttpClient http, Release release, string gameFolder, Action<string> log,
        Action<string>? progress = null, CancellationToken ct = default)
    {
        var work = Directory.CreateTempSubdirectory("AmericasLauncher-bogdy-").FullName;
        try
        {
            var zip = Path.Combine(work, release.ZipName);
            await using (var output = new FileStream(zip, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                for (var i = 0; i < release.Parts.Count; i++)
                {
                    var part = release.Parts[i];
                    var file = Path.Combine(work, part.Name);
                    log($"Downloading {part.Name} ({part.Size / (1024 * 1024)} MB)...");
                    var label = release.Parts.Count > 1 ? $"part {i + 1} of {release.Parts.Count}" : release.ZipName;
                    await ReleaseDownload.DownloadAsync(http, part.Url, file,
                        (done, total) => progress?.Invoke(total is > 0 ? $"{label}: {done * 100 / total}%" : $"{label}: {done / 1048576} MB"), ct);
                    await using (var input = File.OpenRead(file)) await input.CopyToAsync(output, ct);
                    File.Delete(file);
                }
            }

            if (release.SumsUrl != null)
            {
                var expected = SumFor(await http.GetStringAsync(release.SumsUrl, ct), release.ZipName);
                if (expected.Length == 0) log($"SHA256SUMS.txt names no {release.ZipName}, so the download was not checked.");
                else
                {
                    progress?.Invoke("Checking the download...");
                    var actual = await Task.Run(() =>
                    {
                        using var fs = File.OpenRead(zip);
                        return Convert.ToHexString(SHA256.HashData(fs)).ToLowerInvariant();
                    }, ct);
                    if (actual != expected)
                        throw new InvalidDataException($"the SHA-256 of {release.ZipName} does not match its release's SHA256SUMS.txt, so it was not installed.");
                    log($"{release.ZipName} SHA-256 matches its release: {expected}");
                }
            }
            else log("This release has no SHA256SUMS.txt, so the download was not checked.");

            await InstallZipAsync(zip, release.Tag, gameFolder, log, progress, ct);
        }
        finally
        {
            try { Directory.Delete(work, recursive: true); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { log("Temporary files kept: " + work); }
        }
    }

    /// <summary>
    /// Unpacks a package zip (downloaded, or one the player has) and copies it into <see cref="Root"/>, then writes the game
    /// folder, the tag and the list of the package's files. The player's data and mods are kept.
    /// </summary>
    public static async Task InstallZipAsync(string zip, string tag, string gameFolder, Action<string> log,
        Action<string>? progress = null, CancellationToken ct = default)
    {
        var staging = Directory.CreateTempSubdirectory("AmericasLauncher-bogdy-unpack-").FullName;
        try
        {
            progress?.Invoke("Unpacking...");
            await Task.Run(() => ZipFile.ExtractToDirectory(zip, staging), ct);
            var source = FindPackageRoot(staging) ?? throw new InvalidDataException($"{Exe} is not in the zip, so it is not VIctory - Bogdy.");

            progress?.Invoke("Installing...");
            Directory.CreateDirectory(Root);
            var copied = await Task.Run(() => Merge(source, Root), ct);
            WriteManifest(source, Root);
            File.WriteAllText(Path.Combine(Root, GameFolderFile), gameFolder);
            File.WriteAllText(Path.Combine(Root, VersionFile), tag);
            if (!OperatingSystem.IsWindows()) MakeScriptsRunnable();
            log($"{copied} file(s) copied into {Root}; your data and mods are kept.");
            if (!OperatingSystem.IsWindows() && !File.Exists(PlayScript))
                log("[!!] This package has no linux/play.sh, so it cannot start on Linux. Packages from v2.4 on have it: install a newer one.");
        }
        finally
        {
            try { Directory.Delete(staging, recursive: true); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { log("Temporary files kept: " + staging); }
        }
    }

    private static bool IsPlayersFolder(string rel)
    {
        var top = rel.Split(Path.DirectorySeparatorChar)[0];
        return top.Equals("data", StringComparison.OrdinalIgnoreCase) || top.Equals("mods", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Adds this package's files to the list (a file an older package had stays listed: it is the package's too).</summary>
    internal static void WriteManifest(string source, string target)
    {
        var path = Path.Combine(target, ManifestFile);
        var files = new SortedSet<string>(StringComparer.Ordinal);
        if (File.Exists(path)) files.UnionWith(File.ReadAllLines(path).Where(l => l.Length > 0));
        foreach (var file in Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories))
        {
            var rel = Path.GetRelativePath(source, file);
            if (!IsPlayersFolder(rel)) files.Add(rel.Replace(Path.DirectorySeparatorChar, '/'));
        }
        File.WriteAllLines(path, files);
    }

    /// <summary>
    /// Removes the installed package: the files in its list, the folders they leave empty, the tag and the list itself.
    /// data and mods (saves, settings, mods), the Proton prefix, caches and logs, and anything else in the folder stay.
    /// Returns how many files were removed; without a list (nothing installed by the launcher) only the exe and the tag go.
    /// </summary>
    public static int Uninstall(string root)
    {
        var manifest = Path.Combine(root, ManifestFile);
        var listed = File.Exists(manifest) ? File.ReadAllLines(manifest).Where(l => l.Length > 0).ToList() : [Exe];
        var removed = 0;
        var full = Path.TrimEndingDirectorySeparator(Path.GetFullPath(root));
        foreach (var rel in listed)
        {
            var native = rel.Replace('/', Path.DirectorySeparatorChar);
            if (Path.IsPathRooted(native) || native.Split(Path.DirectorySeparatorChar).Contains("..") || IsPlayersFolder(native)) continue;
            var file = Path.GetFullPath(Path.Combine(full, native));
            if (!file.StartsWith(full + Path.DirectorySeparatorChar, StringComparison.Ordinal) || !File.Exists(file)) continue;
            File.Delete(file);
            removed++;
            for (var dir = Path.GetDirectoryName(file); dir != null && dir.Length > full.Length; dir = Path.GetDirectoryName(dir))
            {
                if (Directory.EnumerateFileSystemEntries(dir).Any()) break;
                Directory.Delete(dir);
            }
        }
        foreach (var name in new[] { VersionFile, ManifestFile })
            if (File.Exists(Path.Combine(full, name))) File.Delete(Path.Combine(full, name));
        return removed;
    }

    /// <summary>The folder of the unpacked package: the one that holds victory-amd.exe (the zip's root or one folder below it).</summary>
    private static string? FindPackageRoot(string staging)
    {
        if (File.Exists(Path.Combine(staging, Exe))) return staging;
        return Directory.GetDirectories(staging).FirstOrDefault(d => File.Exists(Path.Combine(d, Exe)));
    }

    /// <summary>
    /// Copies every file of the package that is new or different. data and mods only get files they do not have yet.
    /// Nothing in the target is deleted. Returns the number of files copied.
    /// </summary>
    internal static int Merge(string source, string target)
    {
        var copied = 0;
        foreach (var file in Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories))
        {
            var rel = Path.GetRelativePath(source, file);
            if (rel.Equals(GameFolderFile, StringComparison.OrdinalIgnoreCase) || rel.Equals(VersionFile, StringComparison.OrdinalIgnoreCase)) continue;
            var keepExisting = IsPlayersFolder(rel);
            var dest = Path.Combine(target, rel);
            if (File.Exists(dest) && (keepExisting || SameContent(file, dest))) continue;
            Directory.CreateDirectory(Path.GetDirectoryName(dest)!);
            File.Copy(file, dest, overwrite: true);
            copied++;
        }
        return copied;
    }

    private static bool SameContent(string a, string b)
    {
        if (new FileInfo(a).Length != new FileInfo(b).Length) return false;
        using var fa = File.OpenRead(a);
        using var fb = File.OpenRead(b);
        return SHA256.HashData(fa).AsSpan().SequenceEqual(SHA256.HashData(fb));
    }

    /// <summary>A zip keeps no Unix permissions: the package's shell scripts are made runnable after unpacking.</summary>
    [System.Runtime.Versioning.UnsupportedOSPlatform("windows")]
    private static void MakeScriptsRunnable()
    {
        var linux = Path.Combine(Root, "linux");
        if (!Directory.Exists(linux)) return;
        foreach (var script in Directory.EnumerateFiles(linux, "*.sh", SearchOption.AllDirectories))
            try
            {
                File.SetUnixFileMode(script, File.GetUnixFileMode(script) | UnixFileMode.UserExecute | UnixFileMode.GroupExecute | UnixFileMode.OtherExecute);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* bash runs it anyway */ }
    }

    /// <summary>The console the game is started as (play.sh's --console, the package's picture_mode).</summary>
    public static string Console(bool seriesS) => seriesS ? "series-s" : "series-x";

    /// <summary>
    /// The arguments of linux/play.sh after the script, as Bogdy's own launcher passes them: the console and the game folder.
    /// The intro is skipped unless <paramref name="intro"/>.
    /// </summary>
    public static IReadOnlyList<string> PlayArguments(string gameFolder, bool seriesS, bool intro = false)
    {
        var args = new List<string> { PlayScript };
        if (intro) args.Add("--intro");
        args.AddRange(["--console", Console(seriesS), gameFolder]);
        return args;
    }

    /// <summary>
    /// What linux/play.sh is told, as Bogdy's own launcher does: its data (with data and the Proton prefix under it) and cache
    /// in <see cref="Root"/>, its logs in amd-preload-v1\logs. Proton is the script's own choice unless PROTONPATH is set.
    /// </summary>
    public static Dictionary<string, string?> PlayEnvironment()
    {
        var environment = new Dictionary<string, string?>
        {
            ["VICTORY_LINUX_DATA"] = Root,
            ["VICTORY_LINUX_CACHE"] = Root,
            ["VICTORY_LINUX_LOGS"] = Path.Combine(Root, "amd-preload-v1", "logs"),
        };
        // VISE beside victory-amd.exe: Wine must take its xinput1_4.dll over its own. linux/play.sh adds its overrides to these.
        if (LeonidaPackage.HasViseLoader(Root))
            environment["WINEDLLOVERRIDES"] = string.Join(';', new[] { Environment.GetEnvironmentVariable("WINEDLLOVERRIDES"), "xinput1_4=n,b" }
                .Where(v => !string.IsNullOrEmpty(v)));
        return environment;
    }

    /// <summary>The start of the installed package: bash linux/play.sh on Linux, PLAY.cmd on Windows (as upstream).</summary>
    public static ProcessStartInfo PlayStartInfo(string gameFolder, bool seriesS)
    {
        if (OperatingSystem.IsWindows())
        {
            var cmd = new ProcessStartInfo("cmd.exe") { WorkingDirectory = Root };
            cmd.ArgumentList.Add("/d");
            cmd.ArgumentList.Add("/c");
            cmd.ArgumentList.Add(Path.Combine(Root, "PLAY.cmd"));
            cmd.Environment["VICTORY_PICTURE_MODE"] = Console(seriesS);
            return cmd;
        }
        var psi = new ProcessStartInfo("bash") { WorkingDirectory = Root };
        foreach (var arg in PlayArguments(gameFolder, seriesS)) psi.ArgumentList.Add(arg);
        return psi;
    }

    /// <summary>What is missing for a Linux start (bash, umu-run, linux/play.sh), or null when nothing is.</summary>
    public static string? LinuxStartProblem()
    {
        if (OperatingSystem.IsWindows()) return null;
        if (!File.Exists(PlayScript))
            return "This VIctory - Bogdy package has no linux/play.sh. Packages from v2.4 on have it: install a newer release.";
        if (!OnPath("bash")) return "bash is needed to start VIctory - Bogdy.";
        if (!OnPath("umu-run"))
            return "VIctory - Bogdy starts under Proton through umu-launcher (umu-run), which is not installed. Install umu-launcher from your distribution, then press Play again.";
        return null;
    }

    private static bool OnPath(string name) =>
        (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
            .Any(dir => File.Exists(Path.Combine(dir, name)));

    private static string Text(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";
}
