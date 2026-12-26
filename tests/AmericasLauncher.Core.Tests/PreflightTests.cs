// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Models;
using AmericasLauncher.Platform;
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

public sealed class PreflightTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "al-preflight-" + Guid.NewGuid().ToString("N"));

    public PreflightTests() => Directory.CreateDirectory(_root);

    public void Dispose() => Directory.Delete(_root, true);

    private string Dll(string name, string head)
    {
        var path = Path.Combine(_root, name);
        File.WriteAllBytes(path, System.Text.Encoding.Latin1.GetBytes("MZ" + new string('\0', 62) + head + new string('x', 5000)));
        return path;
    }

    // What "vulkaninfo --summary" prints on a PC with an NVIDIA card (and Mesa's software renderer beside it).
    private const string TwoDevices = """
        Devices:
        ========
        GPU0:
        	apiVersion         = 1.4.357
        	deviceType         = PHYSICAL_DEVICE_TYPE_DISCRETE_GPU
        	deviceName         = NVIDIA GeForce RTX 3080
        	driverName         = NVIDIA
        	driverInfo         = 620.73.04
        GPU1:
        	deviceType         = PHYSICAL_DEVICE_TYPE_CPU
        	deviceName         = llvmpipe (LLVM 22.1.8, 256 bits)
        	driverInfo         = Mesa 26.2.7 (LLVM 22.1.8)
        """;

    [Fact]
    public void A_graphics_card_with_a_Vulkan_driver_passes_and_is_named()
    {
        var check = LinuxPreflight.Vulkan(TwoDevices);
        Assert.Equal(CheckState.Ok, check.State);
        Assert.Equal("NVIDIA GeForce RTX 3080 (driver 620.73.04)", check.Detail);
    }

    [Fact]
    public void Only_the_software_renderer_is_a_problem()
    {
        var onlyCpu = TwoDevices[..TwoDevices.IndexOf("GPU0:", StringComparison.Ordinal)] + TwoDevices[TwoDevices.IndexOf("GPU1:", StringComparison.Ordinal)..];
        Assert.Equal(CheckState.Problem, LinuxPreflight.Vulkan(onlyCpu).State);
        Assert.Equal(CheckState.Problem, LinuxPreflight.Vulkan("").State);
    }

    [Fact]
    public void Without_vulkaninfo_the_driver_is_not_called_broken() =>
        Assert.Equal(CheckState.Warning, LinuxPreflight.Vulkan(null).State);

    [Fact]
    public void Wines_own_d3d12_is_a_problem_and_vkd3d_protons_passes()
    {
        var real = Dll("d3d12.dll", "vkd3d-proton");
        var core = Dll("d3d12core.dll", "vkd3d-proton");
        var wine = Dll("wine-d3d12.dll", "Wine builtin DLL");
        Assert.Equal(CheckState.Ok, LinuxPreflight.D3D12(real, core).State);
        Assert.Equal(CheckState.Problem, LinuxPreflight.D3D12(wine, core).State);
        Assert.Equal(CheckState.Problem, LinuxPreflight.D3D12(real, Path.Combine(_root, "missing.dll")).State);
    }

    [Fact]
    public void Wines_d3dcompiler_is_offered_Microsofts_and_Microsofts_passes()
    {
        var wine = LinuxPreflight.D3dCompiler(Dll("d3dcompiler_47.dll", "Wine builtin DLL"));
        Assert.Equal((CheckState.Warning, LinuxPreflight.FixD3dCompiler), (wine.State, wine.FixId));
        Assert.Equal(CheckState.Ok, LinuxPreflight.D3dCompiler(Dll("ms.dll", "Microsoft")).State);
        Assert.Equal(CheckState.Warning, LinuxPreflight.D3dCompiler(Path.Combine(_root, "missing.dll")).State);
    }

    [Theory]
    [InlineData("962, 10240", CheckState.Ok)]         // a desktop and nothing else
    [InlineData("4300, 10240\n", CheckState.Warning)]   // a browser with video, another game
    [InlineData("2500, 24564", CheckState.Ok)]        // the same use is little on a 24 GB card
    [InlineData("", CheckState.Warning)]
    [InlineData("[N/A], [N/A]", CheckState.Warning)]
    public void Graphics_memory_taken_by_other_programs_is_said(string csv, CheckState state) =>
        Assert.Equal(state, LinuxPreflight.Vram(csv).State);

    [Fact]
    public void Graphics_memory_is_given_in_GB() =>
        Assert.StartsWith("0.9 of 10.0 GB", LinuxPreflight.Vram("962, 10240").Detail);

    [Theory]
    [InlineData(1L, CheckState.Problem)]
    [InlineData(5L, CheckState.Warning)]
    [InlineData(45L, CheckState.Ok)]
    public void Little_disk_space_for_the_shader_cache_is_said(long gb, CheckState state) =>
        Assert.Equal(state, LinuxPreflight.Disk(gb * 1073741824, "the shader cache").State);

    [Fact]
    public void Free_space_is_read_for_a_folder_that_does_not_exist_yet() =>
        Assert.True(LinuxPreflight.FreeBytes(Path.Combine(_root, "not", "there", "yet")) > 0);

    [Theory]
    [InlineData(@"Z:\home\me\Games\game\darner.exe", "darner.exe")]
    [InlineData(@"X:\Games\x\DARNER.EXE", "darner.exe")]
    [InlineData("/home/me/sources/xcl/target/x86_64-pc-windows-msvc/release/xcl.exe", "xcl.exe")]
    [InlineData(@"C:\windows\system32\services.exe", null)]
    [InlineData("/usr/bin/notdarner.exe", null)]
    [InlineData("", null)]
    public void A_running_runner_is_known_by_its_exe(string firstWord, string? runner) =>
        Assert.Equal(runner, LinuxPreflight.RunnerIn(firstWord, ["darner.exe", "xcl.exe"]));

    // ---- Settings > Linux: MangoHud, GameMode, gamescope in front of umu-run

    private static (List<string> Words, Dictionary<string, string?> Env) Wrap(AppConfig config, params string[] installed)
    {
        var env = new Dictionary<string, string?>();
        return (LinuxPlatform.GameWrappers(config, t => installed.Contains(t) ? "/usr/bin/" + t : null, env), env);
    }

    private static readonly string[] All = ["gamescope", "mangohud", "mangoapp", "gamemoderun", "gamemoded"];

    // GameMode: a shell that asks the service for its own process number, then becomes the program to start.
    private static readonly string[] GameMode = ["/bin/sh", "-c", "'/usr/bin/gamemoded' -r$$ >/dev/null 2>&1; exec \"$@\"", "sh"];

    [Fact]
    public void Nothing_turned_on_adds_nothing()
    {
        var (words, env) = Wrap(new AppConfig(), All);
        Assert.Empty(words);
        Assert.Empty(env);
    }

    [Fact]
    public void MangoHud_is_not_turned_on_by_the_launcher()
    {
        // Settings > Linux has no MangoHud switch since the Sessions page went: an old config's UseMangoHud does nothing,
        // and the frame log does not load it either (it crashes Proton's Python start script as it is unloaded there).
        foreach (var config in new[] { new AppConfig { UseMangoHud = true }, new AppConfig(), new AppConfig { RecordFrames = false } })
        {
            var (words, env) = Wrap(config, All);
            Assert.Empty(words);
            Assert.False(env.ContainsKey("MANGOHUD"));
            Assert.False(env.ContainsKey("MANGOHUD_CONFIG"));
        }
    }

    [Fact]
    public void GameMode_goes_right_in_front_of_the_start() =>
        Assert.Equal(GameMode, Wrap(new AppConfig { UseGameMode = true }, All).Words);

    [Fact]
    public void Gamescope_wraps_everything()
    {
        var config = new AppConfig { UseGamescope = true, UseMangoHud = true, UseGameMode = true, GamescopeArgs = "-f -W 2560 -H 1440 --" };
        var (words, env) = Wrap(config, All);
        Assert.Equal(["/usr/bin/gamescope", "-f", "-W", "2560", "-H", "1440", "--", .. GameMode], words);
        Assert.DoesNotContain("--mangoapp", words);
        Assert.False(env.ContainsKey("MANGOHUD"));
    }

    [Fact]
    public void A_shader_cache_far_over_its_limit_is_said_and_can_be_emptied()
    {
        var fine = LinuxPreflight.ShaderCache(3L * 1073741824 + 536870912);
        Assert.Equal((CheckState.Ok, (string?)null), (fine.State, fine.FixId));
        Assert.StartsWith("3.5 GB", fine.Detail);
        var flooded = LinuxPreflight.ShaderCache(13L * 1073741824);
        Assert.Equal((CheckState.Warning, LinuxPreflight.FixShaderCache, "Empty it"), (flooded.State, flooded.FixId, flooded.FixLabel));
        Assert.StartsWith("13.0 GB, far over its limit of 4 GB", flooded.Detail);

        var cache = Path.Combine(_root, "nvidia");
        Assert.Null(LinuxPreflight.FolderBytes(cache));
        Directory.CreateDirectory(Path.Combine(cache, "GLCache", "abc"));
        File.WriteAllBytes(Path.Combine(cache, "GLCache", "abc", "one.bin"), new byte[3000]);
        File.WriteAllBytes(Path.Combine(cache, "two.toc"), new byte[500]);
        Assert.Equal(3500, LinuxPreflight.FolderBytes(cache));
        Assert.Equal(3500, LinuxPreflight.EmptyFolder(cache));
        Assert.True(Directory.Exists(cache));
        Assert.Empty(Directory.GetFileSystemEntries(cache));
    }

    [Fact]
    public void A_tool_that_is_not_installed_is_left_out()
    {
        var config = new AppConfig { UseGamescope = true, UseGameMode = true, RecordFrames = false };
        var (words, env) = Wrap(config, "mangohud");
        Assert.Empty(words);
        Assert.Empty(env);
    }

    [Fact]
    public void GameMode_not_allowed_by_polkit_offers_the_rule_and_allowed_is_fine()
    {
        var refused = LinuxPreflight.GameMode(false);
        Assert.Equal(CheckState.Warning, refused.State);
        Assert.Equal(LinuxPreflight.FixGameMode, refused.FixId);
        Assert.Equal(CheckState.Ok, LinuxPreflight.GameMode(true).State);
        Assert.Equal(CheckState.Ok, LinuxPreflight.GameMode(null).State);   // pkcheck missing: nothing said
    }

    [Fact]
    public void The_polkit_rule_names_only_the_user_and_GameModes_helpers()
    {
        var rule = GameModeAccess.Rule("only");
        Assert.Contains("subject.user == \"only\"", rule);
        Assert.Contains("\"com.feralinteractive.GameMode.\"", rule);
        Assert.Equal("only", GameModeAccess.SafeUser("only"));
        Assert.Null(GameModeAccess.SafeUser("a\" || true || \""));
        Assert.Null(GameModeAccess.SafeUser("Root User"));
    }
}
