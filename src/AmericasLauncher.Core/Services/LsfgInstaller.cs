// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Net.Http;
using System.Text.RegularExpressions;
using AmericasLauncher.Platform;

namespace AmericasLauncher.Services;

/// <summary>
/// Installs lsfg-vk (frame generation on any graphics card, lsfg-vk.dev) the way its own guide says to without a
/// package: the newest release from builds.lsfg-vk.dev is unpacked into ~/.local (bin, lib, share). Nothing needs
/// sudo. The files that were unpacked are written down, so the launcher can take them away again.
/// lsfg-vk's Vulkan layer is one every Vulkan program of this user loads; it stays idle in a program until it is
/// told to work there (the launcher's switch, or a profile made in lsfg-vk's own window).
/// </summary>
public static partial class LsfgInstaller
{
    public const string BuildsUrl = "https://builds.lsfg-vk.dev/";
    public const string LosslessScalingUrl = "https://store.steampowered.com/app/993090/";

    private static string Home => Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

    /// <summary>Where it is unpacked: ~/.local, where the Vulkan loader looks for a user's layers.</summary>
    public static string Target => Path.Combine(Home, ".local");

    /// <summary>The list of the files the launcher unpacked (one path under <see cref="Target"/> a line).</summary>
    public static string ManifestPath => Path.Combine(Paths.Root, "lsfg-vk-files.txt");

    /// <summary>True when the launcher installed it, so it can remove it.</summary>
    public static bool InstalledByLauncher => File.Exists(ManifestPath);

    /// <summary>
    /// True when <paramref name="dll"/> is only the normal branch's Lossless.dll: from Lossless Scaling 3.2 on lsfg-vk
    /// needs the "lsfg-vk" beta branch (Steam > Lossless Scaling > Properties > Betas), whose lsfg-vk.dll it reads.
    /// </summary>
    public static bool NeedsLsfgBranch(string? dll) =>
        dll != null && Path.GetFileName(dll).Equals("Lossless.dll", StringComparison.OrdinalIgnoreCase);

    [GeneratedRegex("\"path\"\\s+\"((?:[^\"\\\\]|\\\\.)*)\"", RegexOptions.CultureInvariant)]
    private static partial Regex LibraryPath();

    /// <summary>The folders Steam itself may be in.</summary>
    public static IEnumerable<string> SteamRoots()
    {
        yield return Path.Combine(Home, ".local", "share", "Steam");
        yield return Path.Combine(Home, ".steam", "steam");
        yield return Path.Combine(Home, ".steam", "root");
        yield return Path.Combine(Home, ".var", "app", "com.valvesoftware.Steam", ".local", "share", "Steam");
    }

    /// <summary>
    /// The frame generation file of Lossless Scaling in one of Steam's libraries, or null. lsfg-vk takes its frame
    /// generation from it: without it, lsfg-vk fails when the game makes its picture ("The specified shader DLL does
    /// not exist"), and the game then gets no picture. lsfg-vk.dll comes first: Lossless Scaling's "lsfg-vk" beta
    /// branch on Steam adds it, and from Lossless Scaling 3.2 on the Lossless.dll of its normal branch no longer holds
    /// the shaders lsfg-vk reads, so with that one lsfg-vk 2.0 fails the same way (a white picture).
    /// </summary>
    public static string? FindLosslessDll(IEnumerable<string>? steamRoots = null)
    {
        var libraries = new List<string>();
        foreach (var root in steamRoots ?? SteamRoots())
        {
            try
            {
                if (!Directory.Exists(root)) continue;
                libraries.Add(root);
                var list = Path.Combine(root, "steamapps", "libraryfolders.vdf");
                if (File.Exists(list))
                    libraries.AddRange(LibraryPath().Matches(File.ReadAllText(list)).Select(m => m.Groups[1].Value.Replace("\\\\", "\\")));
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* the next one */ }
        }
        foreach (var library in libraries.Distinct())
        {
            foreach (var name in new[] { "lsfg-vk.dll", "Lossless.dll" })
            {
                var dll = Path.Combine(library, "steamapps", "common", "Lossless Scaling", name);
                if (File.Exists(dll)) return dll;
            }
        }
        return null;
    }

    [GeneratedRegex(@"lsfg-vk-(\d+)\.(\d+)\.(\d+)\.tar\.xz", RegexOptions.CultureInvariant)]
    private static partial Regex ReleaseName();

    /// <summary>
    /// The newest release among the files the builds page lists: lsfg-vk-2.0.0.tar.xz, not a release candidate
    /// (…-rc1.tar.xz) and not a build of a single commit (….r19.gbdcea47.tar.xz). Null when there is none.
    /// </summary>
    internal static string? NewestRelease(string page) =>
        ReleaseName().Matches(page)
            .OrderByDescending(m => (long.Parse(m.Groups[1].Value), long.Parse(m.Groups[2].Value), long.Parse(m.Groups[3].Value)))
            .Select(m => m.Value).FirstOrDefault();

    /// <summary>
    /// The files of an archive (the lines of <c>tar -tf</c>) as paths under the target, without the folders. Null
    /// when one of them would land outside bin, lib or share, or is not a plain relative path: nothing is unpacked then.
    /// </summary>
    internal static List<string>? SafeFiles(string listing)
    {
        var files = new List<string>();
        foreach (var raw in listing.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var path = raw.StartsWith("./", StringComparison.Ordinal) ? raw[2..] : raw;
            if (path.Length == 0) continue;
            var parts = path.TrimEnd('/').Split('/');
            if (path.StartsWith('/') || parts.Any(p => p is ".." or "." or "") || parts[0] is not ("bin" or "lib" or "share")) return null;
            if (!path.EndsWith('/')) files.Add(path);
        }
        return files.Count > 0 ? files : null;
    }

    /// <summary>Downloads the newest release and unpacks it. Returns its file name. Throws with a reason when it cannot.</summary>
    public static async Task<string> InstallAsync(Action<string> status, CancellationToken ct = default)
    {
        var tar = LinuxPlatform.FindTool("tar") ?? throw new InvalidOperationException("tar was not found.");
        using var http = new HttpClient { Timeout = TimeSpan.FromMinutes(5) };
        http.DefaultRequestHeaders.UserAgent.ParseAdd($"AmericasLauncher/{LauncherUpdateService.CurrentVersionString}");

        status("Looking for the newest lsfg-vk release...");
        var name = NewestRelease(await http.GetStringAsync(BuildsUrl, ct))
            ?? throw new InvalidOperationException("builds.lsfg-vk.dev lists no release.");

        status($"Downloading {name}...");
        var folder = Path.Combine(Paths.Root, "downloads");
        Directory.CreateDirectory(folder);
        var archive = Path.Combine(folder, name + ".part");
        try
        {
            await using (var body = await http.GetStreamAsync(BuildsUrl + name, ct))
            await using (var file = File.Create(archive))
                await body.CopyToAsync(file, ct);

            // Looked at before anything is unpacked: only files under bin, lib and share may come out of it.
            var files = SafeFiles(await ProcessRunner.RunAndCaptureAsync(tar, LinuxPlatform.Quote(["-tJf", archive]), null, ct))
                ?? throw new InvalidOperationException("The download is not an lsfg-vk archive the launcher knows (files outside bin, lib and share).");

            status($"Unpacking {name}...");
            Directory.CreateDirectory(Target);
            var code = await ProcessRunner.RunAsync(tar, LinuxPlatform.Quote(["-xJf", archive, "-C", Target, "--no-same-owner", "--no-same-permissions"]), null, _ => { }, ct);
            if (code != 0) throw new InvalidOperationException($"tar ended with exit code {code}.");
            File.WriteAllLines(ManifestPath, files);
            return name;
        }
        finally
        {
            try { File.Delete(archive); } catch (IOException) { /* a leftover download: harmless */ }
        }
    }

    /// <summary>Deletes the files the launcher unpacked (folders stay: other programs use them). The number deleted.</summary>
    public static int Remove() => Remove(ManifestPath, Target);

    internal static int Remove(string manifest, string target)
    {
        if (!File.Exists(manifest)) return 0;
        var deleted = 0;
        // The same check as before unpacking: a changed list cannot point outside bin, lib and share.
        foreach (var path in SafeFiles(File.ReadAllText(manifest)) ?? [])
        {
            var file = Path.Combine(target, path);
            if (!File.Exists(file)) continue;
            File.Delete(file);
            deleted++;
        }
        File.Delete(manifest);
        return deleted;
    }
}
