// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>
/// VI:MP (github.com/VI-MP/VI-MP, upstream v3.5.2 PR #1130): multiplayer for larp and its forks. Its release zip holds
/// vimp.exe, a launcher with the server list (public, saved and local servers) and a command line: <c>vimp install
/// --larp RUNNER.exe</c> puts the client (vimp.asi) into the runner's mods folder, <c>vimp remove --larp RUNNER.exe</c>
/// takes it out, and <c>vimp update</c> brings vimp.exe up to date, checking each file against its SHA-256. It is a
/// Windows program: on Linux it runs in the runners' Wine prefix, in its LocalAppData\AmericasLauncher\VI-MP, where
/// upstream puts it on Windows.
/// </summary>
public static partial class VimpPackage
{
    public static readonly RepoAddress DefaultRepo = RepoAddress.GitHub("VI-MP", "VI-MP");
    /// <summary>The repository VI:MP comes from: <see cref="DefaultRepo"/>, or the one the player set (Edit repository): GitHub or a Forgejo server.</summary>
    public static RepoAddress Repo { get; set; } = DefaultRepo;
    public static string PageUrl => Repo.PageUrl;
    public const string Website = "https://vimp.app";
    public const string HostingGuide = "https://vimp.app/host";
    public static string LatestApi => Repo.LatestApi;
    public const string Exe = "vimp.exe";
    public const string ClientFile = "vimp.asi";

    /// <summary>The launcher's own copy, in the runners' LocalAppData (the Wine prefix's on Linux).</summary>
    public static string Folder(string runnerLocalAppData) => Path.Combine(runnerLocalAppData, "AmericasLauncher", "VI-MP");

    public static string? InstalledExe(string runnerLocalAppData)
    {
        var exe = Path.Combine(Folder(runnerLocalAppData), Exe);
        return File.Exists(exe) ? exe : null;
    }

    [GeneratedRegex(@"^VI-MP-v[0-9][^/]*-windows-x64\.zip$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex ZipName();

    public sealed record Release(string Tag, string Url, long Size);

    /// <summary>The windows-x64 zip of a release (not the Setup, the runtimes, the server or the macOS preview), or null.</summary>
    public static Release? FromRelease(JsonElement release)
    {
        if (release.ValueKind != JsonValueKind.Object || !release.TryGetProperty("assets", out var assets) || assets.ValueKind != JsonValueKind.Array)
            return null;
        var tag = release.TryGetProperty("tag_name", out var t) ? t.GetString() ?? "" : "";
        foreach (var asset in assets.EnumerateArray())
        {
            var name = asset.TryGetProperty("name", out var n) ? n.GetString() ?? "" : "";
            if (!ZipName().IsMatch(name)) continue;
            var url = asset.TryGetProperty("browser_download_url", out var u) ? u.GetString() ?? "" : "";
            var size = asset.TryGetProperty("size", out var s) && s.TryGetInt64(out var bytes) ? bytes : 0;
            return url.Length > 0 && tag.Length > 0 ? new Release(tag, url, size) : null;
        }
        return null;
    }

    /// <summary>Where VI:MP may have put its client for a runner: its mods folder, or one beside its exe or one up.</summary>
    public static IEnumerable<string> ModsCandidates(string modsDir, string exeDir)
    {
        if (modsDir.Length > 0) yield return modsDir;
        yield return Path.Combine(exeDir, "mods");
        if (Path.GetDirectoryName(exeDir) is { } parent) yield return Path.Combine(parent, "mods");
    }

    public static bool InstalledFor(string modsDir, string exeDir) =>
        ModsCandidates(modsDir, exeDir).Any(m => File.Exists(Path.Combine(m, ClientFile)));

    /// <summary>The last non-empty lines of vimp's output, joined, without the "vimp:" prefix of its errors.</summary>
    public static string LastLines(string output, int count) => string.Join(" ",
        output.Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0).TakeLast(count)
            .Select(l => l.StartsWith("vimp: ", StringComparison.Ordinal) ? l[6..] : l));
}
