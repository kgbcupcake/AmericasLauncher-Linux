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

    /// <summary>LarpMoreBetter-0.8.1.zip (0.8.0 and later) or larp-more-better-v0.6.3-universal.zip (older). The 0.8.1
    /// "dropin" zip only patches an install, so it is left out.</summary>
    [GeneratedRegex(@"^(?:LarpMoreBetter-\d+\.\d+\.\d+|larp-more-better-v\d+\.\d+\.\d+-universal)\.zip$", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase)]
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

    /// <summary>LMB 0.8.0 and later start through their own launcher: larp-launcher.exe --play [--hardware JSON] [--profile NAME].</summary>
    public const string LauncherExe = "larp-launcher.exe";

    /// <summary>The five presets larp-launcher.exe takes after --profile (upstream v3.5.2).</summary>
    public static readonly string[] Presets = ["Series S", "Series X", "PS5 Pro", "Low-Spec 8GB", "High-End PC"];

    /// <summary>A 0.8.0+ install: larp-launcher.exe and bin\larp.exe in the folder.</summary>
    public static bool HasLauncher(string folder) =>
        File.Exists(Path.Combine(folder, LauncherExe)) && File.Exists(Path.Combine(folder, "bin", "larp.exe"));

    private static string AppliedProfileFile(string folder) => Path.Combine(folder, "al-applied-profile.txt");

    /// <summary>The preset applied at the last start that finished. --profile rewrites lmb.toml, so it is passed only when
    /// the preset changes; the settings changed in the game (F10) are kept otherwise (upstream v3.5.3).</summary>
    public static string? AppliedProfile(string folder)
    {
        try { return File.Exists(AppliedProfileFile(folder)) ? File.ReadAllText(AppliedProfileFile(folder)).Trim() : null; }
        catch (IOException) { return null; }
    }

    public static void MarkProfileApplied(string folder, string profile)
    {
        try { File.WriteAllText(AppliedProfileFile(folder), profile); }
        catch (IOException) { }
    }

    /// <summary>The arguments of larp-launcher.exe for a start: --play, the hardware reading when there is one, and --profile when it changed.</summary>
    public static List<string> PlayArguments(string folder, string profile, string? hardwareJson)
    {
        var args = new List<string> { "--play" };
        if (!string.IsNullOrWhiteSpace(hardwareJson)) args.AddRange(["--hardware", hardwareJson.Trim()]);
        if (!string.Equals(AppliedProfile(folder), profile, StringComparison.Ordinal)) args.AddRange(["--profile", profile]);
        return args;
    }
}

/// <summary>
/// The lmb.toml values Americas Launcher sets (upstream v3.5.2/v3.5.3): the DLC switches in [addons], read by the game
/// at its start, and the game folder in [meta] game_dir, which larp-launcher.exe uses to find the game.
/// </summary>
public static class LmbToml
{
    public const string UltimateEdition = "ultimate_edition";
    public const string ViceCityPack = "vice_city_pack";

    private static string FilePath(string folder) => Path.Combine(folder, "lmb.toml");

    public static bool Read(string folder, string key)
    {
        var path = FilePath(folder);
        if (!File.Exists(path)) return false;
        var rx = new Regex(@"^\s*" + Regex.Escape(key) + @"\s*=\s*(true|false)\b");
        foreach (var line in File.ReadAllLines(path))
        {
            var m = rx.Match(line);
            if (m.Success) return m.Groups[1].Value == "true";
        }
        return false;
    }

    public static void WriteAddon(string folder, string key, bool value) => Set(folder, "addons", key, value ? "true" : "false");

    /// <summary>meta.game_dir as larp-launcher.exe writes it: the Windows path (Z:\… under Wine), backslashes escaped.</summary>
    public static void WriteGameDir(string folder, string windowsPath) =>
        Set(folder, "meta", "game_dir", "\"" + windowsPath.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"");

    /// <summary>Replaces the line of one key, or adds it at the end of its section (making the section when needed).</summary>
    internal static void Set(string folder, string section, string key, string valueText)
    {
        var path = FilePath(folder);
        var lines = File.Exists(path) ? File.ReadAllLines(path).ToList() : [];
        var rx = new Regex(@"^\s*" + Regex.Escape(key) + @"\s*=");
        var text = $"{key} = {valueText}";
        var header = "[" + section + "]";
        var sec = lines.FindIndex(l => l.Trim() == header);
        var end = sec < 0 ? -1 : lines.FindIndex(sec + 1, l => l.TrimStart().StartsWith('['));
        if (end < 0 && sec >= 0) end = lines.Count;
        var at = sec < 0 ? -1 : lines.FindIndex(sec + 1, end - sec - 1, l => rx.IsMatch(l));
        if (at >= 0) lines[at] = text;
        else if (sec >= 0) lines.Insert(end, text);
        else
        {
            if (lines.Count > 0 && lines[^1].Trim().Length > 0) lines.Add("");
            lines.Add(header);
            lines.Add(text);
        }
        Directory.CreateDirectory(folder);
        File.WriteAllLines(path, lines);
    }
}
