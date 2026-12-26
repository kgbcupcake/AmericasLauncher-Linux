// SPDX-License-Identifier: GPL-2.0-only
using System.Text.Json;
using AmericasLauncher.Models;
using AmericasLauncher.Platform;
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

public class LinuxPlatformTests
{
    [Theory]
    [InlineData("cargo +stable-x86_64-pc-windows-msvc build --release --workspace",
        "cargo xwin build --release --workspace --target x86_64-pc-windows-msvc")]
    [InlineData("cargo build --locked --release -p victory",
        "cargo xwin build --locked --release -p victory --target x86_64-pc-windows-msvc")]
    [InlineData("cargo build --release --target x86_64-pc-windows-msvc",
        "cargo xwin build --release --target x86_64-pc-windows-msvc")]
    [InlineData("cargo --locked build --release",
        "cargo --locked xwin build --release --target x86_64-pc-windows-msvc")]
    public void Cargo_builds_go_through_cargo_xwin(string command, string expected)
    {
        var rewritten = LinuxPlatform.RewriteBuildCommand(command);
        Assert.NotNull(rewritten);
        Assert.Equal(expected, string.Join(" ", rewritten.Value.Words!));
    }

    [Fact]
    public void Rustup_msvc_toolchain_install_is_skipped() =>
        Assert.Null(LinuxPlatform.RewriteBuildCommand("rustup toolchain install stable-x86_64-pc-windows-msvc --profile minimal"));

    [Fact]
    public void Other_commands_run_unchanged_in_a_shell()
    {
        var rewritten = LinuxPlatform.RewriteBuildCommand("python3 scripts/gen.py --out x");
        Assert.NotNull(rewritten);
        Assert.Null(rewritten.Value.Words);
        Assert.Equal("python3 scripts/gen.py --out x", rewritten.Value.Shell);
    }

    [Theory]
    [InlineData("target\\release\\victory.exe", "target/x86_64-pc-windows-msvc/release/victory.exe")]
    [InlineData("target/release/xcl.exe", "target/x86_64-pc-windows-msvc/release/xcl.exe")]
    [InlineData("leila.exe", "leila.exe")]
    [InlineData("bin\\tool.exe", "bin/tool.exe")]
    public void Exe_paths_follow_the_cross_build(string exe, string expected) =>
        Assert.Equal(expected, LinuxPlatform.MapExePath(exe));

    [Theory]
    [InlineData("/home/me/Games/Forza", "Z:\\home\\me\\Games\\Forza")]
    [InlineData("/pfx/drive_c/users/steamuser/AppData/Local/victory", "C:\\users\\steamuser\\AppData\\Local\\victory")]
    [InlineData("/pfx/drive_c", "C:\\")]
    [InlineData("/pfx/drive_cx/a", "Z:\\pfx\\drive_cx\\a")]
    [InlineData("relative/path", "relative/path")]
    public void Paths_are_shown_as_Wine_sees_them(string host, string expected) =>
        Assert.Equal(expected, LinuxPlatform.ToWinePath("/pfx", host));

    [Theory]
    [InlineData("Z:\\home\\me\\Games\\Forza", "/home/me/Games/Forza")]
    [InlineData("z:/home/me/Games/Forza.exe", "/home/me/Games/Forza.exe")]
    [InlineData("C:\\users\\steamuser\\AppData\\Local\\victory", "/pfx/drive_c/users/steamuser/AppData/Local/victory")]
    [InlineData("\"Z:\\My Games\\game.exe\"", "/My Games/game.exe")]
    [InlineData("  /home/me/Games  ", "/home/me/Games")]
    [InlineData("'/home/me/My Games'", "/home/me/My Games")]
    [InlineData("file:///home/me/My%20Games/game.exe", "/home/me/My Games/game.exe")]
    [InlineData("C:\\", "/pfx/drive_c")]
    [InlineData("", "")]
    public void Typed_paths_may_be_Windows_or_Linux_paths(string typed, string expected) =>
        Assert.Equal(expected, LinuxPlatform.FromWinePath("/pfx", typed));

    [Fact]
    public void Home_shortcut_is_expanded() =>
        Assert.Equal(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Games"),
            LinuxPlatform.FromWinePath("/pfx", "~/Games"));

    [Fact]
    public void Other_drive_letters_follow_the_prefix_dosdevices_link()
    {
        var prefix = Path.Combine(Path.GetTempPath(), "al-test-dos-" + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(Path.Combine(prefix, "dosdevices"));
            File.CreateSymbolicLink(Path.Combine(prefix, "dosdevices", "d:"), "/mnt/games");
            Assert.Equal("/mnt/games/Forza/game.exe", LinuxPlatform.FromWinePath(prefix, "D:\\Forza\\game.exe"));
        }
        finally { Directory.Delete(prefix, true); }
    }

    [Fact]
    public void Running_runners_are_found_whatever_drive_Wine_shows_them_on()
    {
        // GE-Proton maps the home folder as X: (dosdevices/x: -> /home/user): the same exe as Z:\home\user\….
        var prefix = Path.Combine(Path.GetTempPath(), "al-test-x-" + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(Path.Combine(prefix, "dosdevices"));
            File.CreateSymbolicLink(Path.Combine(prefix, "dosdevices", "x:"), "/home/user");
            Assert.Equal("/home/user/.local/xcl.exe", LinuxPlatform.FromWinePath(prefix, "X:\\.local\\xcl.exe"));
            Assert.Equal("/home/user/.local/xcl.exe", LinuxPlatform.FromWinePath(prefix, "Z:\\home\\user\\.local\\xcl.exe"));
        }
        finally { Directory.Delete(prefix, true); }
    }

    [Theory]
    [InlineData("/home/me/Games/Forza")]
    [InlineData("/pfx/drive_c/users/steamuser/AppData/Local")]
    public void Paths_survive_the_way_there_and_back(string host) =>
        Assert.Equal(host, LinuxPlatform.FromWinePath("/pfx", LinuxPlatform.ToWinePath("/pfx", host)));

    [Fact]
    public void Runner_appdata_is_inside_the_prefix() =>
        Assert.Equal("/pfx/drive_c/users/steamuser/AppData/Local", LinuxPlatform.PrefixLocalAppData("/pfx"));

    [Fact]
    public void Newest_GE_Proton_is_picked_by_version_number()
    {
        var installed = new List<(string, string)>
        {
            ("GE-Proton11-9-x86_64", "/c/9"), ("GE-Proton11-16-x86_64", "/c/16"), ("GE-Proton10-30", "/c/10"), ("Proton 10.0", "/c/p10")
        };
        Assert.Equal("/c/16", LinuxPlatform.ResolveProtonDir("GE-Proton", installed));
        Assert.Equal("/c/p10", LinuxPlatform.ResolveProtonDir("Proton 10.0", installed));
        Assert.Null(LinuxPlatform.ResolveProtonDir("UMU-Proton-11", installed));
    }

    [Fact]
    public void Prebuilt_exes_start_through_umu_run_in_the_launchers_prefix()
    {
        var prefix = Path.Combine(Path.GetTempPath(), "al-test-prefix-" + Guid.NewGuid().ToString("N"));
        try
        {
            var linux = new LinuxPlatform(() => new AppConfig { WinePrefix = prefix, ProtonVersion = "GE-Proton11-16-x86_64" });
            var psi = linux.ExeStartInfo("/games/darner.exe", "--flag \"Z:\\My Game\"", "/games");
            Assert.EndsWith("umu-run", psi.FileName);
            Assert.Equal(["/games/darner.exe", "--flag", "Z:\\My Game"], psi.ArgumentList);
            Assert.Equal(prefix, psi.Environment["WINEPREFIX"]);
            Assert.Equal("GE-Proton11-16-x86_64", psi.Environment["PROTONPATH"]);
            Assert.Equal("umu-0", psi.Environment["GAMEID"]);
            Assert.Equal("runinprefix", psi.Environment["PROTON_VERB"]);
            // Proton's xalia helper keeps windows of its own and takes the game's focus: off, unless the user sets it.
            if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("PROTON_USE_XALIA"))) Assert.Equal("0", psi.Environment["PROTON_USE_XALIA"]);
            Assert.StartsWith(LinuxPlatform.ProtonDllOverrides, psi.Environment["WINEDLLOVERRIDES"]);
            Assert.Contains("d3d12,d3d12core=n", psi.Environment["WINEDLLOVERRIDES"]);
            Assert.DoesNotContain(LinuxPlatform.MfgDllOverride, psi.Environment["WINEDLLOVERRIDES"]);

            // MFG Unlocker's winmm.dll in a mods folder: Wine loads the native one first.
            var mfg = new LinuxPlatform(() => new AppConfig { WinePrefix = prefix, ProtonVersion = "GE-Proton11-16-x86_64", MfgUnlockerInstalled = { ["darner"] = "v1" } });
            Assert.Contains(LinuxPlatform.MfgDllOverride, mfg.ExeStartInfo("/games/darner.exe", "", "/games").Environment["WINEDLLOVERRIDES"]);
            Assert.Equal("/games", psi.WorkingDirectory);
            Assert.False(psi.UseShellExecute);
            // NVIDIA's shader cache: a folder of the launcher's and a size under 4 GiB, unless the user set their own
            foreach (var (name, value) in LinuxPlatform.NvidiaShaderCache)
                Assert.Equal(Environment.GetEnvironmentVariable(name) is { Length: > 0 } own ? own : value, psi.Environment[name]);
            Assert.True(ulong.Parse(LinuxPlatform.NvidiaShaderCache.Single(v => v.Name == "__GL_SHADER_DISK_CACHE_SIZE").Value) < 1UL << 32);
            // The cache is not switched on by a variable: that would beat the driver's settings per program.
            Assert.DoesNotContain(LinuxPlatform.NvidiaShaderCache, v => v.Name == "__GL_SHADER_DISK_CACHE");
            if (Environment.GetEnvironmentVariable("__GL_SHADER_DISK_CACHE") == null)
                Assert.False(psi.Environment.ContainsKey("__GL_SHADER_DISK_CACHE"));
        }
        finally { if (Directory.Exists(prefix)) Directory.Delete(prefix, true); }
    }

    [Fact]
    public void Game_launches_point_phone_hosts_at_the_fixed_WebView2_runtime()
    {
        var prefix = Directory.CreateTempSubdirectory("al-webview2-game-").FullName;
        try
        {
            var linux = new LinuxPlatform(() => new AppConfig { WinePrefix = prefix });
            var folder = Path.Combine(HomesteadPackage.FixedRuntimeRoot(prefix), "Microsoft.WebView2.FixedVersionRuntime.159.0.4402.55.x64");
            var withoutRuntime = linux.ExeStartInfo("/games/vodka.exe", "", "/games", game: true);
            Assert.False(withoutRuntime.Environment.ContainsKey("WEBVIEW2_BROWSER_EXECUTABLE_FOLDER"));

            Directory.CreateDirectory(folder);
            File.WriteAllText(Path.Combine(folder, "msedgewebview2.exe"), "x");
            var game = linux.ExeStartInfo("/games/vodka.exe", "", "/games", game: true);
            Assert.Equal(linux.ToRunnerPath(folder), game.Environment["WEBVIEW2_BROWSER_EXECUTABLE_FOLDER"]);
            Assert.Equal("--disable-gpu --no-sandbox", game.Environment["WEBVIEW2_ADDITIONAL_BROWSER_ARGUMENTS"]);
            Assert.False(linux.ExeStartInfo("/games/setup.exe", "", "/games").Environment.ContainsKey("WEBVIEW2_BROWSER_EXECUTABLE_FOLDER"));
        }
        finally { Directory.Delete(prefix, recursive: true); }
    }

    [Fact]
    public void DXC_is_put_where_Windows_programs_look_for_it()
    {
        var root = Path.Combine(Path.GetTempPath(), "al-test-sys32-" + Guid.NewGuid().ToString("N"));
        var dxc = Path.Combine(root, "dxc");
        var system32 = Path.Combine(root, "pfx", "drive_c", "windows", "system32");
        try
        {
            Directory.CreateDirectory(dxc);
            Directory.CreateDirectory(system32);
            File.WriteAllText(Path.Combine(dxc, "dxcompiler.dll"), "compiler v1");
            File.WriteAllText(Path.Combine(dxc, "dxil.dll"), "dxil v1");
            var linux = new LinuxPlatform(() => new AppConfig { WinePrefix = Path.Combine(root, "pfx"), DxcDir = dxc });
            linux.CopyDxcIntoPrefix(null);
            Assert.Equal("compiler v1", File.ReadAllText(Path.Combine(system32, "dxcompiler.dll")));
            Assert.Equal("dxil v1", File.ReadAllText(Path.Combine(system32, "dxil.dll")));

            File.WriteAllText(Path.Combine(dxc, "dxcompiler.dll"), "compiler v2, newer");   // a newer DXC is copied over
            linux.CopyDxcIntoPrefix(null);
            Assert.Equal("compiler v2, newer", File.ReadAllText(Path.Combine(system32, "dxcompiler.dll")));
        }
        finally { Directory.Delete(root, true); }
    }

    [Fact]
    public void Every_runner_is_told_where_DXC_is()
    {
        var root = Path.Combine(Path.GetTempPath(), "al-test-dxc-" + Guid.NewGuid().ToString("N"));
        var dxc = Path.Combine(root, "dxc");
        try
        {
            Directory.CreateDirectory(dxc);
            foreach (var f in new[] { "dxcompiler.dll", "dxil.dll", "dxc.exe" }) File.WriteAllText(Path.Combine(dxc, f), "");
            var linux = new LinuxPlatform(() => new AppConfig { WinePrefix = Path.Combine(root, "pfx"), DxcDir = dxc });
            var psi = linux.ExeStartInfo("/games/darner.exe", "", "/games");
            var winDir = "Z:" + dxc.Replace('/', '\\');
            Assert.Equal(winDir, psi.Environment["XCL_DXC_DIR"]);
            Assert.Equal(winDir, psi.Environment["DARNER_DXC"]);
            Assert.Equal(winDir + "\\dxc.exe", psi.Environment["VICTORY_PC_DXC"]);
        }
        finally { Directory.Delete(root, true); }
    }

    [Fact]
    public void C_flags_let_libudis86_build_without_touching_assembly()
    {
        var flags = LinuxPlatform.WindowsCFlags("/cache/xwin");
        Assert.Contains("-Wno-error=implicit-function-declaration", flags);
        Assert.DoesNotContain("/FI", flags);   // a forced include also lands in .S files (blake3) and breaks them
        Assert.Contains("/imsvc /cache/xwin/sdk/include/um", flags);
        Assert.StartsWith("--target=x86_64-pc-windows-msvc", flags);
    }

    [Fact]
    public void Every_cargo_runner_in_runners_json_builds_with_cargo_xwin()
    {
        var json = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "runners.json"));
        var runners = JsonSerializer.Deserialize<List<RunnerProfile>>(json)!;
        Assert.NotEmpty(runners);
        foreach (var runner in runners.Where(r => r.BuildCommands.Any(c => c.StartsWith("cargo"))))
        {
            var builds = runner.BuildCommands.Select(LinuxPlatform.RewriteBuildCommand).Where(r => r?.Words != null).ToList();
            Assert.All(builds, b => Assert.Equal(["cargo", "xwin"], b!.Value.Words!.Take(2)));
            Assert.All(builds, b => Assert.Contains("x86_64-pc-windows-msvc", b!.Value.Words!));
            Assert.StartsWith("target/x86_64-pc-windows-msvc/release/", LinuxPlatform.MapExePath(runner.Exe));
        }
    }
}

public class CommandLineTests
{
    [Theory]
    [InlineData("run \"Z:\\Games\\My Game\\game.exe\" --execute", new[] { "run", "Z:\\Games\\My Game\\game.exe", "--execute" })]
    [InlineData("run \"Z:\\Games\\Forza\"", new[] { "run", "Z:\\Games\\Forza" })]
    [InlineData("a\\\\\"b c\" d", new[] { "a\\b c", "d" })]
    [InlineData("say \\\"hi\\\"", new[] { "say", "\"hi\"" })]
    [InlineData("  ", new string[0])]
    [InlineData("\"\"", new[] { "" })]
    public void Splits_like_Windows_programs(string commandLine, string[] expected) =>
        Assert.Equal(expected, CommandLine.Split(commandLine));

    [Fact]
    public void Quoted_words_survive_the_process_argument_string()
    {
        string[] words = ["build", "--release", "with space", "back\\slash", "quo\"te", ""];
        Assert.Equal(words, CommandLine.Split(LinuxPlatform.Quote(words)));
    }

    /// <summary>
    /// The recommended settings are passed to the runner as they are, so an option its current code does not have
    /// ends the start at once. ReVIctory dropped --rt and --no-rt (ray tracing is VICTORY_RT_PRESET now).
    /// </summary>
    [Fact]
    public void ReVIctorys_recommended_settings_pass_no_option_it_dropped()
    {
        var file = Path.Combine(AppContext.BaseDirectory, "Data", "runners.json");
        using var doc = System.Text.Json.JsonDocument.Parse(File.ReadAllText(file));
        var revictory = doc.RootElement.EnumerateArray().Single(r => r.GetProperty("id").GetString() == "revictory");
        foreach (var gpu in revictory.GetProperty("recommended").EnumerateObject())
            Assert.True(!gpu.Value.TryGetProperty("args", out var args) || string.IsNullOrWhiteSpace(args.GetString()), gpu.Name);
        var nvidia = revictory.GetProperty("recommended").GetProperty("nvidia").GetProperty("env").EnumerateArray()
            .ToDictionary(e => e.GetProperty("name").GetString()!, e => e.GetProperty("value").GetString());
        Assert.Equal("nort", nvidia["VICTORY_RT_PRESET"]);
    }
}
