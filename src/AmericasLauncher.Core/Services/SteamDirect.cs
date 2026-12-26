// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.Text;

namespace AmericasLauncher.Services;

/// <summary>
/// Settings > Steam on Linux. Add to Steam writes a non-Steam shortcut that starts either the launcher
/// ("--launch RUNNER": its checks, save guard and Now Playing run as on Play) or, with "Steam starts the runner
/// itself", a script that starts the runner exactly as Play would (the same umu-run command line, Wine prefix,
/// recommended settings, launch options and environment), so the launcher is not in between. Based on upstream PR
/// #1221 (issue #972): there the reason was the Steam overlay and recording; on Linux Steam's overlay is loaded
/// into what Steam starts, so the direct start reaches the game first-hand.
/// </summary>
public static class SteamDirect
{
    /// <summary>Where the direct-start scripts live: one per runner, written again on every Add to Steam.</summary>
    public static string ScriptDir => Path.Combine(Paths.Root, "steam");

    public static string ScriptPath(string runnerId) =>
        Path.Combine(ScriptDir, string.Concat(runnerId.Select(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_' ? c : '_')) + ".sh");

    /// <summary>
    /// The program a launcher shortcut starts: the AppImage when the launcher runs from one, else start.sh (it says so
    /// when a library is missing) or the program in its install folder, else this process.
    /// </summary>
    public static string LauncherProgram()
    {
        if (Environment.GetEnvironmentVariable("APPIMAGE") is { Length: > 0 } appImage && File.Exists(appImage)) return appImage;
        var starter = Path.Combine(LauncherUpdateService.InstallDir, "start.sh");
        if (File.Exists(starter)) return starter;
        var exe = Path.Combine(LauncherUpdateService.InstallDir, "AmericasLauncher");
        if (File.Exists(exe)) return exe;
        return Environment.ProcessPath ?? "AmericasLauncher";
    }

    /// <summary>The launcher's icon as the menu install leaves it, or "" when there is none.</summary>
    public static string LauncherIcon(string home)
    {
        var icon = Path.Combine(home, ".local", "share", "icons", "hicolor", "256x256", "apps", "americas-launcher.png");
        return File.Exists(icon) ? icon : "";
    }

    /// <summary>
    /// What Steam sets on everything it starts to keep shader caches in its own folders
    /// (steamapps/shadercache/APPID) and under its own names. Play never has them, so the caches the launcher filled
    /// (~/.cache/AmericasLauncher/nvidia, Mesa's and DXVK's own) would not be found and every pipeline compiled again.
    /// A start from Steam drops them, unless the player set one in Settings (then Play's start sets it again).
    /// </summary>
    public static readonly string[] SteamShaderCacheVariables =
    [
        "__GL_SHADER_DISK_CACHE_APP_NAME", "__GL_SHADER_DISK_CACHE_READ_ONLY_APP_NAME", "__GL_SHADER_DISK_CACHE_PATH",
        "__GL_SHADER_DISK_CACHE", "__GL_SHADER_DISK_CACHE_SIZE", "__GL_SHADER_DISK_CACHE_SKIP_CLEANUP", "MESA_SHADER_CACHE_DIR", "MESA_SHADER_CACHE_MAX_SIZE", "MESA_DISK_CACHE_SINGLE_FILE",
        "DXVK_STATE_CACHE_PATH", "VKD3D_SHADER_CACHE_PATH",
    ];

    /// <summary>True when Steam started this process (it sets SteamAppId or SteamGameId).</summary>
    public static bool StartedBySteam(Func<string, string?> env) =>
        !string.IsNullOrEmpty(env("SteamGameId")) || !string.IsNullOrEmpty(env("SteamAppId"));

    /// <summary>
    /// The launcher started from a Steam shortcut: Steam's shader cache settings are taken out of its own environment
    /// before anything starts, so a runner it starts finds the caches Play uses (see SteamShaderCacheVariables).
    /// </summary>
    public static void DropSteamShaderCache()
    {
        if (!StartedBySteam(Environment.GetEnvironmentVariable)) return;
        foreach (var name in SteamShaderCacheVariables) Environment.SetEnvironmentVariable(name, null);
    }

    /// <summary>A word for sh: in single quotes, with a ' inside written as '\''.</summary>
    internal static string Quote(string word) => "'" + word.Replace("'", "'\\''") + "'";

    /// <summary>
    /// The script that starts <paramref name="start"/> as Play would: its folder, the environment it adds to (or
    /// takes from) <paramref name="current"/>, then its program and arguments. Only what differs from
    /// <paramref name="current"/> is written, so the desktop session's own variables (display, sound, Steam's
    /// overlay) come from wherever the script is started.
    /// </summary>
    internal static string Script(ProcessStartInfo start, IReadOnlyDictionary<string, string?> current, string runnerName)
    {
        var text = new StringBuilder();
        text.Append("#!/bin/sh\n");
        text.Append($"# Americas Launcher: starts {runnerName.Replace('\n', ' ')} as Play does, for Steam (Settings > Steam).\n");
        text.Append("# Written again by Add to Steam; changes made here are lost then.\n");
        if (!string.IsNullOrEmpty(start.WorkingDirectory)) text.Append("cd ").Append(Quote(start.WorkingDirectory)).Append(" || exit 1\n");
        foreach (var (name, value) in start.Environment.OrderBy(e => e.Key, StringComparer.Ordinal))
        {
            if (!ValidName(name)) continue;
            current.TryGetValue(name, out var before);
            if (value == null)
            {
                if (before != null) text.Append("unset ").Append(name).Append('\n');
            }
            // A shader cache setting is always written: Steam sets its own over the one the desktop session has.
            else if (value != before || SteamShaderCacheVariables.Contains(name))
                text.Append("export ").Append(name).Append('=').Append(Quote(value)).Append('\n');
        }
        foreach (var name in current.Keys.Where(k => ValidName(k) && !start.Environment.ContainsKey(k)).Order(StringComparer.Ordinal))
            text.Append("unset ").Append(name).Append('\n');
        // Steam's own shader cache settings (it sets them on what it starts), unless Play's start sets them too.
        var steamCache = SteamShaderCacheVariables.Where(n => !start.Environment.TryGetValue(n, out var v) || v == null).ToList();
        if (steamCache.Count > 0)
        {
            text.Append("# Steam's shader cache settings: Play has none of them, so they would hide the caches it filled.\n");
            text.Append("unset ").Append(string.Join(' ', steamCache)).Append('\n');
        }
        text.Append("exec ").Append(Quote(start.FileName));
        foreach (var arg in start.ArgumentList) text.Append(' ').Append(Quote(arg));
        text.Append('\n');
        return text.ToString();
    }

    private static bool ValidName(string name) =>
        name.Length > 0 && (char.IsAsciiLetter(name[0]) || name[0] == '_') && name.All(c => char.IsAsciiLetterOrDigit(c) || c == '_');

    /// <summary>Writes the runner's script (owner-only, runnable) and returns its path.</summary>
    public static string WriteScript(string runnerId, string runnerName, ProcessStartInfo start)
    {
        var current = Environment.GetEnvironmentVariables().Cast<System.Collections.DictionaryEntry>()
            .ToDictionary(e => (string)e.Key, e => (string?)e.Value, StringComparer.Ordinal);
        var path = ScriptPath(runnerId);
        Directory.CreateDirectory(ScriptDir);
        var temp = path + ".part";
        File.WriteAllText(temp, Script(start, current, runnerName));
        if (!OperatingSystem.IsWindows())
            File.SetUnixFileMode(temp, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        File.Move(temp, path, overwrite: true);
        return path;
    }
}
