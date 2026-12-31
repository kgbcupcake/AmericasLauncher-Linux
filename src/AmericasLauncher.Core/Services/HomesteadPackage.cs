// SPDX-License-Identifier: GPL-2.0-only
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;

namespace AmericasLauncher.Services;

/// <summary>
/// Homestead (git.gtahub.st/seven/homestead): where its releases are, how an install is recognised, Vodka's settings it
/// reads, and the WebView2 runtime the launcher also puts into the Wine prefix for other Windows launchers. Installing it
/// is in HomesteadFiles.
/// </summary>
internal static class HomesteadPackage
{
    public const string Site = "https://git.gtahub.st";
    public const string Repo = "seven/homestead";
    public const string PageUrl = Site + "/" + Repo;
    // Loaded from the creator's repository at runtime; the artwork is not bundled with this launcher.
    public const string IconUrl = PageUrl + "/raw/branch/main/assets/homestead-light.png";
    public const string ReleasesApi = Site + "/api/v1/repos/" + Repo + "/releases?limit=10";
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

    /// <summary>
    /// Microsoft's WebView2 page, which lists the Fixed Version runtime downloads. The Evergreen installer fails under
    /// Wine (0x80070057), so the launcher unpacks the Fixed Version runtime instead and points Windows launchers at it.
    /// </summary>
    public const string WebView2Page = "https://developer.microsoft.com/en-us/microsoft-edge/webview2/";
    private const string WebView2Host = "msedge.sf.dl.delivery.mp.microsoft.com";

    /// <summary>A release of the mod: its ZIP and the release's SHA256SUMS.txt (HomesteadFiles.NewestMod).</summary>
    public sealed record Release(string Tag, string ZipName, string ZipUrl, long Size, string SumsUrl, bool Prerelease);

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
