// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>
/// Larp More Better (LMB, upstream v3.4.8): a larp build released on GitHub as larp-more-better-vX.Y.Z-universal.zip,
/// with larp's layout (bin\larp.exe, series-s.cmd, series-x.cmd, options.ini) in one wrapping folder. Only a release
/// whose zip has a SHA-256 digest on GitHub is installed. Its bin\launch.ps1 runs on Linux itself: under PowerShell 7
/// it starts larp.exe through Proton with umu-run, so Play runs that script with pwsh, as series-s.cmd and
/// series-x.cmd do on Windows.
/// </summary>
public static partial class LmbPackage
{
    public const string Api = "https://api.github.com/repos/larp-more-better/larp-more-better";
    public const string PageUrl = "https://github.com/larp-more-better/larp-more-better";
    public const string FolderName = "larp-more-better";

    [GeneratedRegex(@"^larp-more-better-v\d+\.\d+\.\d+-universal\.zip$", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase)]
    private static partial Regex ZipName();

    /// <summary>The universal zip of a release and the SHA-256 GitHub reports for it (null when it gives none); ("", null) when there is no such zip.</summary>
    public static (string Url, string? Sha256) Asset(JsonElement release)
    {
        if (release.ValueKind != JsonValueKind.Object || !release.TryGetProperty("assets", out var assets) || assets.ValueKind != JsonValueKind.Array)
            return ("", null);
        foreach (var asset in assets.EnumerateArray())
        {
            var name = asset.TryGetProperty("name", out var n) ? n.GetString() ?? "" : "";
            if (!ZipName().IsMatch(name)) continue;
            var url = asset.TryGetProperty("browser_download_url", out var u) ? u.GetString() ?? "" : "";
            var digest = asset.TryGetProperty("digest", out var d) && d.ValueKind == JsonValueKind.String ? d.GetString() ?? "" : "";
            return (url, digest.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase) ? digest["sha256:".Length..].ToLowerInvariant() : null);
        }
        return ("", null);
    }

    /// <summary>The profile series-s.cmd and series-x.cmd give bin\launch.ps1.</summary>
    public static string Profile(bool seriesS) => seriesS ? "Series S" : "XSX";

    /// <summary>What is missing for a Linux start (PowerShell 7, umu-run, bin\launch.ps1), or null when nothing is.</summary>
    public static string? LinuxStartProblem(string folder, Func<string, string?> findTool)
    {
        if (!File.Exists(Path.Combine(folder, "bin", "launch.ps1")))
            return "bin/launch.ps1 is not in the Larp More Better folder. Install it again.";
        if (findTool("pwsh") == null)
            return "Larp More Better is started by its own bin/launch.ps1, which needs PowerShell 7 (pwsh). Install it from your distribution (for example the \"powershell\" package from Microsoft's repository), then press Play again.";
        if (findTool("umu-run") == null)
            return "Larp More Better starts the game under Proton through umu-launcher (umu-run), which is not installed. Install umu-launcher from your distribution, then press Play again.";
        return null;
    }

    /// <summary>pwsh -NoProfile -File bin/launch.ps1 -Profile …, in the LMB folder. LARP_LINUX_RUNNER names umu-run for the script.</summary>
    public static ProcessStartInfo PlayStartInfo(string pwsh, string folder, bool seriesS, string umuRun)
    {
        var psi = new ProcessStartInfo(pwsh) { WorkingDirectory = folder, UseShellExecute = false };
        foreach (var arg in new[] { "-NoProfile", "-ExecutionPolicy", "Bypass", "-File", Path.Combine(folder, "bin", "launch.ps1"), "-Profile", Profile(seriesS) })
            psi.ArgumentList.Add(arg);
        psi.Environment["LARP_LINUX_RUNNER"] = umuRun;
        return psi;
    }
}
