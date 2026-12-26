// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using AmericasLauncher.Services;
using Xunit;

namespace AmericasLauncher.Core.Tests;

/// <summary>Settings > Steam on Linux: finding Steam, one shortcut per runner, and the direct-start script.</summary>
public sealed class SteamDirectTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("al-steam-").FullName;
    public void Dispose() => Directory.Delete(_root, recursive: true);

    private static ProcessStartInfo Start(IDictionary<string, string?> current)
    {
        var psi = new ProcessStartInfo { FileName = "/bin/sh", WorkingDirectory = "/runners/vodka it's" };
        psi.Environment.Clear();
        foreach (var (k, v) in current) psi.Environment[k] = v;
        foreach (var a in new[] { "-c", "exec \"$@\" >>\"$AL_LOG\" 2>&1", "sh", "umu-run", "/runners/vodka/vodka.exe", "--console", "series-x" })
            psi.ArgumentList.Add(a);
        return psi;
    }

    [Fact]
    public void The_script_sets_only_what_differs_and_quotes_every_word()
    {
        var current = new Dictionary<string, string?> { ["HOME"] = "/home/me", ["DISPLAY"] = ":0", ["OLD"] = "x" };
        var psi = Start(current);
        psi.Environment["WINEPREFIX"] = "/home/me/prefix";
        psi.Environment["LARP_DATA_DIR"] = "Z:\\data's";
        psi.Environment.Remove("OLD");
        var script = SteamDirect.Script(psi, current, "VODKA");

        Assert.StartsWith("#!/bin/sh\n", script);
        Assert.Contains("cd '/runners/vodka it'\\''s' || exit 1\n", script);
        Assert.Contains("export WINEPREFIX='/home/me/prefix'\n", script);
        Assert.Contains("export LARP_DATA_DIR='Z:\\data'\\''s'\n", script);
        Assert.Contains("unset OLD\n", script);
        Assert.DoesNotContain("DISPLAY", script);
        Assert.DoesNotContain("HOME", script);
        Assert.EndsWith("exec '/bin/sh' '-c' 'exec \"$@\" >>\"$AL_LOG\" 2>&1' 'sh' 'umu-run' '/runners/vodka/vodka.exe' '--console' 'series-x'\n", script);
    }

    [Fact]
    public void Steams_shader_cache_settings_are_dropped_and_Plays_are_always_written()
    {
        var current = new Dictionary<string, string?> { ["__GL_SHADER_DISK_CACHE_SIZE"] = "4294967295" };
        var psi = Start(current);
        psi.Environment["__GL_SHADER_DISK_CACHE_PATH"] = "/home/me/.cache/AmericasLauncher/nvidia";
        var script = SteamDirect.Script(psi, current, "VODKA");
        Assert.Contains("export __GL_SHADER_DISK_CACHE_PATH='/home/me/.cache/AmericasLauncher/nvidia'\n", script);
        Assert.Contains("export __GL_SHADER_DISK_CACHE_SIZE='4294967295'\n", script);   // the same as the session's, still written
        var unset = script.Split('\n').Single(l => l.StartsWith("unset __GL_SHADER_DISK_CACHE_APP_NAME", StringComparison.Ordinal));
        Assert.Contains("MESA_SHADER_CACHE_DIR", unset);
        Assert.Contains("DXVK_STATE_CACHE_PATH", unset);
        Assert.DoesNotContain("__GL_SHADER_DISK_CACHE_PATH", unset);
        Assert.True(script.IndexOf(unset, StringComparison.Ordinal) < script.IndexOf("exec ", StringComparison.Ordinal));
    }

    [Fact]
    public void A_start_from_Steam_is_known_by_its_app_id()
    {
        Assert.True(SteamDirect.StartedBySteam(n => n == "SteamGameId" ? "2386524464" : null));
        Assert.False(SteamDirect.StartedBySteam(_ => null));
    }

    [Fact]
    public void The_script_runs_its_command_in_sh()
    {
        if (OperatingSystem.IsWindows()) return;
        var current = new Dictionary<string, string?>();
        var psi = new ProcessStartInfo { FileName = "/bin/sh", WorkingDirectory = _root };
        psi.Environment.Clear();
        psi.Environment["GREETING"] = "it's ok";
        foreach (var a in new[] { "-c", "printf '%s|%s' \"$GREETING\" \"$1\" > out.txt", "sh", "two words" }) psi.ArgumentList.Add(a);
        var path = Path.Combine(_root, "start.sh");
        File.WriteAllText(path, SteamDirect.Script(psi, current, "test"));
        using var run = Process.Start(new ProcessStartInfo("/bin/sh", [path]))!;
        run.WaitForExit();
        Assert.Equal("it's ok|two words", File.ReadAllText(Path.Combine(_root, "out.txt")));
    }

    [Fact]
    public void Steam_is_found_where_Linux_keeps_it_and_listed_once()
    {
        var home = Path.Combine(_root, "home");
        var native = Path.Combine(home, ".local", "share", "Steam");
        Directory.CreateDirectory(Path.Combine(native, "userdata"));
        Directory.CreateDirectory(Path.Combine(home, ".steam"));
        Directory.CreateSymbolicLink(Path.Combine(home, ".steam", "steam"), native);
        var dirs = SteamShortcuts.LinuxSteamDirs(_ => null, home);
        Assert.Equal(native, dirs[0]);
        Assert.DoesNotContain(Path.Combine(home, ".steam", "steam"), dirs);
        Assert.Contains(Path.Combine(home, ".var", "app", "com.valvesoftware.Steam", ".local", "share", "Steam"), dirs);
    }

    [Fact]
    public void A_launcher_shortcut_replaces_the_runners_direct_one()
    {
        var steam = Path.Combine(_root, "Steam");
        var config = Path.Combine(steam, "userdata", "12345", "config");
        Directory.CreateDirectory(config);
        var script = "\"/data/steam/vodka-linux.sh\"";
        SteamShortcuts.AddShortcut(steam, script, "\"/run\"", "GTA VI - (VODKA Linux, direct)", "");
        SteamShortcuts.AddShortcut(steam, "\"/opt/americas/start.sh\"", "\"/opt\"", "Americas Launcher - (Sandbar)", "--launch sandbar");
        var result = SteamShortcuts.AddShortcut(steam, "\"/opt/americas/start.sh\"", "\"/opt\"", "Americas Launcher - (VODKA Linux)",
            "--launch vodka-linux", replacesExes: [script]);
        Assert.Equal(1, result.Updated);
        var top = SteamShortcuts.ReadFile(Path.Combine(config, "shortcuts.vdf"));
        var names = ((List<SteamShortcuts.Node>)top[0].Value)
            .Select(n => (string)((List<SteamShortcuts.Node>)n.Value).First(f => f.Name == "appname").Value).ToList();
        Assert.Equal(["Americas Launcher - (Sandbar)", "Americas Launcher - (VODKA Linux)"], names);
    }

    [Fact]
    public void Each_runner_keeps_its_own_shortcut_and_adding_again_replaces_only_itself()
    {
        var steam = Path.Combine(_root, "Steam");
        var config = Path.Combine(steam, "userdata", "12345", "config");
        Directory.CreateDirectory(config);
        var exe = "\"/opt/americas/start.sh\"";
        Assert.Equal(1, SteamShortcuts.AddShortcut(steam, exe, "\"/opt/americas\"", "GTA VI - (VODKA)", "--launch vodka").Added);
        Assert.Equal(1, SteamShortcuts.AddShortcut(steam, exe, "\"/opt/americas\"", "GTA VI - (Sandbar)", "--launch sandbar").Added);
        Assert.Equal(1, SteamShortcuts.AddShortcut(steam, exe, "\"/opt/americas\"", "Grand Theft Auto VI - (VODKA)", "--launch vodka", "/icon.png").Updated);

        var top = SteamShortcuts.ReadFile(Path.Combine(config, "shortcuts.vdf"));
        var entries = ((List<SteamShortcuts.Node>)top[0].Value).Select(n => (List<SteamShortcuts.Node>)n.Value).ToList();
        string Field(List<SteamShortcuts.Node> e, string name) => (string)e.First(n => n.Name == name).Value;
        Assert.Equal(2, entries.Count);
        Assert.Equal(["GTA VI - (Sandbar)", "Grand Theft Auto VI - (VODKA)"], entries.Select(e => Field(e, "appname")));
        Assert.Equal("/icon.png", Field(entries[1], "icon"));
    }
}
