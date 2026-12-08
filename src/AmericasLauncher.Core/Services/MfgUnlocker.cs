// SPDX-License-Identifier: GPL-2.0-only
using System.IO.Compression;
using System.Text.Json;

namespace AmericasLauncher.Services;

/// <summary>
/// MFG Unlocker for Nvidia (dashdogy/MFG-Unlocker, ported from upstream's Mods page): a release zip holds
/// MFGUnlocker.dll, which goes into a runner's mods folder as winmm.dll. On Linux Wine is told to load that native
/// winmm.dll first (<see cref="Platform.LinuxPlatform.MfgDllOverride"/>).
/// </summary>
public static class MfgUnlocker
{
    public const string LatestApi = "https://api.github.com/repos/dashdogy/MFG-Unlocker/releases/latest";
    public const string ReleasesApi = "https://api.github.com/repos/dashdogy/MFG-Unlocker/releases?per_page=30";
    public const string Page = "https://github.com/dashdogy/MFG-Unlocker";
    public const string DllInZip = "MFGUnlocker.dll";
    public const string FileName = "winmm.dll";

    private static string Text(JsonElement el, string name) =>
        el.ValueKind == JsonValueKind.Object && el.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";

    /// <summary>The tag and the MFGUnlocker zip URL of one release. The URL is "" when the release has no such zip.</summary>
    public static (string Tag, string Url) ReadRelease(JsonElement release)
    {
        var tag = Text(release, "tag_name");
        if (release.ValueKind == JsonValueKind.Object && release.TryGetProperty("assets", out var assets) && assets.ValueKind == JsonValueKind.Array)
            foreach (var asset in assets.EnumerateArray())
            {
                var name = Text(asset, "name");
                var url = Text(asset, "browser_download_url");
                if (url.Length > 0 && name.StartsWith("MFGUnlocker", StringComparison.OrdinalIgnoreCase) && name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
                    return (tag, url);
            }
        return (tag, "");
    }

    /// <summary>The releases (newest first, as GitHub lists them) that have an MFGUnlocker zip.</summary>
    public static List<(string Tag, string Url)> ReadReleases(JsonElement releases)
    {
        var list = new List<(string Tag, string Url)>();
        if (releases.ValueKind != JsonValueKind.Array) return list;
        foreach (var release in releases.EnumerateArray())
        {
            if (release.TryGetProperty("draft", out var d) && d.ValueKind == JsonValueKind.True) continue;
            var (tag, url) = ReadRelease(release);
            if (tag.Length > 0 && url.Length > 0) list.Add((tag, url));
        }
        return list;
    }

    /// <summary>Finds MFGUnlocker.dll in the zip (at any folder depth) and extracts it to <paramref name="dllPath"/>.</summary>
    public static void ExtractDll(string zipPath, string dllPath)
    {
        using var zip = ZipFile.OpenRead(zipPath);
        var entry = zip.Entries.FirstOrDefault(en =>
        {
            var name = en.FullName.Replace('\\', '/');
            return name.Equals(DllInZip, StringComparison.OrdinalIgnoreCase)
                || name.EndsWith("/" + DllInZip, StringComparison.OrdinalIgnoreCase);
        }) ?? throw new InvalidDataException("The zip has no MFGUnlocker.dll.");
        entry.ExtractToFile(dllPath, overwrite: true);
    }
}
