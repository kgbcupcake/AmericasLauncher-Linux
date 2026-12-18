// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>
/// VISE (github.com/letilav0/VISE), the script extender the Portwatch plugin mods and Leonida Exchange run on. Its
/// Windows runner bundle is the one for runners under Wine/Proton: the newest release's zip is downloaded, checked
/// against the SHA-256 GitHub gives for it, unpacked, and installed into a runner by the bundle's own
/// tools/vise-manage.py (Python 3). That tool checks every file against the bundle's SHA256SUMS.txt, backs up what it
/// replaces (another loader's xinput1_4.dll included), keeps the player's vise.ini, leaves its ViceHook bridge out when a
/// runner has its own mods/ViceHook.dll (Kerosene), and keeps a manifest for its uninstall.
/// </summary>
public static partial class ViseBundle
{
    public const string PageUrl = "https://github.com/letilav0/VISE";
    private const string LatestApi = "https://api.github.com/repos/letilav0/VISE/releases/latest";

    [GeneratedRegex(@"^VISE-Runner-Bundle-[\d.]+-windows-x64\.zip$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex BundleName();

    public sealed record Release(string Tag, string ZipUrl, string Sha256);

    /// <summary>The newest release's Windows runner bundle with its SHA-256 (refused without one).</summary>
    public static async Task<Release> LatestAsync(HttpClient http)
    {
        using var doc = JsonDocument.Parse(await http.GetStringAsync(LatestApi));
        var root = doc.RootElement;
        var tag = root.GetProperty("tag_name").GetString() ?? throw new InvalidOperationException("The VISE release has no tag.");
        foreach (var asset in root.GetProperty("assets").EnumerateArray())
        {
            if (!BundleName().IsMatch(asset.GetProperty("name").GetString() ?? "")) continue;
            var digest = asset.TryGetProperty("digest", out var d) ? d.GetString() ?? "" : "";
            if (!digest.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("The VISE bundle has no SHA-256 on GitHub, so it is not installed.");
            return new Release(tag, asset.GetProperty("browser_download_url").GetString() ?? "", digest["sha256:".Length..].ToLowerInvariant());
        }
        throw new InvalidOperationException($"VISE {tag} has no Windows runner bundle.");
    }

    /// <summary>Downloads and checks the bundle, unpacks it into <paramref name="work"/> and returns its folder (the one with tools/vise-manage.py).</summary>
    public static async Task<string> DownloadAsync(HttpClient http, Release release, string work, Action<long, long?>? progress = null)
    {
        var zip = Path.Combine(work, "vise.zip");
        await ReleaseDownload.DownloadAsync(http, release.ZipUrl, zip, progress);
        string actual;
        await using (var stream = File.OpenRead(zip))
            actual = Convert.ToHexString(await SHA256.HashDataAsync(stream)).ToLowerInvariant();
        if (actual != release.Sha256) throw new InvalidDataException("The VISE download does not match its SHA-256. Nothing was installed.");
        var folder = Path.Combine(work, "bundle");
        await Task.Run(() => ZipFile.ExtractToDirectory(zip, folder));
        return BundleRoot(folder) ?? throw new InvalidDataException("The VISE bundle has no tools/vise-manage.py.");
    }

    /// <summary>The folder of an unpacked bundle that holds tools/vise-manage.py, or null.</summary>
    public static string? BundleRoot(string folder) =>
        Directory.EnumerateFiles(folder, "vise-manage.py", SearchOption.AllDirectories)
            .Where(f => Path.GetFileName(Path.GetDirectoryName(f)) == "tools")
            .Select(f => Path.GetDirectoryName(Path.GetDirectoryName(f))!)
            .FirstOrDefault();

    /// <summary>
    /// python3 -I tools/vise-manage.py install --target RUNNER --bundle BUNDLE --platform windows. With
    /// <paramref name="disableBundledViceHook"/> (VIctory - Bogdy's Bogdy Menu, whose own ViceHook takes F4 and Insert) its
    /// mods/ViceHook.dll and Bogdy Menu are moved into mods_disabled_external/, as VISE's installer advises.
    /// </summary>
    public static ProcessStartInfo InstallStartInfo(string python, string bundle, string runnerDir, bool disableBundledViceHook)
    {
        var psi = Manage(python, bundle, "install", runnerDir);
        psi.ArgumentList.Add("--bundle");
        psi.ArgumentList.Add(bundle);
        psi.ArgumentList.Add("--platform");
        psi.ArgumentList.Add("windows");
        if (disableBundledViceHook) psi.ArgumentList.Add("--disable-bundled-vicehook");
        return psi;
    }

    /// <summary>python3 -I tools/vise-manage.py doctor --target RUNNER: what VISE thinks of the install.</summary>
    public static ProcessStartInfo DoctorStartInfo(string python, string bundle, string runnerDir) => Manage(python, bundle, "doctor", runnerDir);

    private static ProcessStartInfo Manage(string python, string bundle, string command, string runnerDir)
    {
        var psi = new ProcessStartInfo(python) { WorkingDirectory = bundle, UseShellExecute = false };
        foreach (var arg in new[] { "-I", Path.Combine(bundle, "tools", "vise-manage.py"), command, "--target", runnerDir })
            psi.ArgumentList.Add(arg);
        return psi;
    }

    /// <summary>The VISE version installed beside a runner's exe (vise-bundle.json), or null when there is none.</summary>
    public static Version? InstalledVersion(string exeDir)
    {
        try
        {
            var file = Path.Combine(exeDir, "vise-bundle.json");
            if (!File.Exists(file) || !File.Exists(Path.Combine(exeDir, "vise_core.dll"))) return null;
            using var doc = JsonDocument.Parse(File.ReadAllText(file));
            return doc.RootElement.TryGetProperty("version", out var v) && Version.TryParse((v.GetString() ?? "").TrimStart('v'), out var version)
                ? version : null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException) { return null; }
    }

    /// <summary>VIctory - Bogdy's Bogdy Menu (mods/BogdyMenu.asi) brings a ViceHook of its own that fights VISE's.</summary>
    public static bool HasBundledViceHook(string exeDir) => File.Exists(Path.Combine(exeDir, "mods", "BogdyMenu.asi"));
}
