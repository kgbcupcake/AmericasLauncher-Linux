// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Platform;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>Port notifications, the Proton manager, the Intel preset and the slower-build warning.</summary>
public sealed class NewFeatureTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "al-new-" + Guid.NewGuid().ToString("N"));

    public NewFeatureTests() => Directory.CreateDirectory(_root);

    public void Dispose()
    {
        if (Directory.Exists(_root)) Directory.Delete(_root, recursive: true);
    }

    // ---- Port Status: followed builds

    private static RaceEntry Entry(string key, string name, string reached) =>
        new(1, name, false, "", "50.0%", 50, reached, "-", "-", "-", "RT -", "", "-", "", "", key);

    [Fact]
    public void A_followed_port_that_reached_another_stage_is_said_once()
    {
        var file = Path.Combine(_root, "port-watch.json");
        var followed = new List<string> { "a" };
        var first = new[] { Entry("a", "Alpha", "First frame"), Entry("b", "Beta", "Exe runs") };
        Assert.Empty(PortWatch.Changes(PortWatch.Load(file), first, followed));   // seen for the first time
        PortWatch.Save(PortWatch.Merge(PortWatch.Load(file), first), file);

        var second = new[] { Entry("a", "Alpha", "Main menu"), Entry("b", "Beta", "First frame") };
        Assert.Equal(["Alpha: First frame → Main menu"], PortWatch.Changes(PortWatch.Load(file), second, followed));   // Beta is not followed
        PortWatch.Save(PortWatch.Merge(PortWatch.Load(file), second), file);
        Assert.Empty(PortWatch.Changes(PortWatch.Load(file), second, followed));
    }

    [Fact]
    public void A_port_that_left_the_race_keeps_its_last_stage()
    {
        var seen = PortWatch.Merge(new Dictionary<string, string>(), [Entry("a", "Alpha", "Main menu")]);
        seen = PortWatch.Merge(seen, [Entry("b", "Beta", "Exe runs")]);
        Assert.Equal("Main menu", seen["a"]);
        Assert.Equal("☆ Follow", Entry("a", "Alpha", "x").FollowText);
        Assert.Equal("★ Following", (Entry("a", "Alpha", "x") with { Followed = true }).FollowText);
    }

    // ---- Proton manager

    private const string Releases = """
        [
          { "tag_name": "GE-Proton10-4", "assets": [
              { "name": "GE-Proton10-4.sha512sum", "browser_download_url": "https://example.test/GE-Proton10-4.sha512sum" },
              { "name": "GE-Proton10-4.tar.gz", "size": 536870912, "browser_download_url": "https://example.test/GE-Proton10-4.tar.gz",
                "digest": "sha256:ABCDEF" } ] },
          { "tag_name": "GE-Proton10-3", "assets": [
              { "name": "GE-Proton10-3.tar.gz", "size": 1, "browser_download_url": "https://example.test/GE-Proton10-3.tar.gz" } ] },
          { "tag_name": "../evil", "assets": [ { "name": "x.tar.gz", "browser_download_url": "https://example.test/x.tar.gz" } ] },
          { "tag_name": "GE-Proton10-2", "assets": [] }
        ]
        """;

    [Fact]
    public void The_releases_with_a_download_are_listed()
    {
        var releases = ProtonManager.ParseReleases(Releases);
        Assert.Equal(["GE-Proton10-4", "GE-Proton10-3"], releases.Select(r => r.Tag));
        Assert.Equal("ABCDEF", releases[0].Sha256);
        Assert.Equal("https://example.test/GE-Proton10-4.sha512sum", releases[0].Sha512Url);
        Assert.Null(releases[1].Sha256);
        Assert.Equal("512 MB", ProtonManager.SizeText(releases[0].Size));
    }

    [Fact]
    public void The_hash_of_a_sha512sum_file()
    {
        var hash = new string('a', 128);
        Assert.Equal(hash, ProtonManager.ParseSha512(hash + "  GE-Proton10-4.tar.gz\n"));
        Assert.Null(ProtonManager.ParseSha512("not a hash  file"));
        Assert.Null(ProtonManager.ParseSha512(""));
    }

    [Fact]
    public void Only_a_build_right_inside_the_download_folder_may_be_deleted()
    {
        var mine = Path.Combine(_root, "tools", "GE-Proton10-4");
        var steams = Path.Combine(_root, "steamapps", "common", "Proton 9");
        foreach (var dir in new[] { mine, steams })
        {
            Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir, "proton"), "");
        }
        var root = Path.Combine(_root, "tools");
        Assert.True(ProtonManager.CanDelete(mine, root));
        Assert.False(ProtonManager.CanDelete(steams, root));
        Assert.False(ProtonManager.CanDelete(root, root));
        Assert.Throws<InvalidOperationException>(() => ProtonManager.Delete(steams, root));
        ProtonManager.Delete(mine, root);
        Assert.False(Directory.Exists(mine));
        Assert.True(Directory.Exists(steams));
    }

    [Fact]
    public void A_profile_names_its_Proton()
    {
        Assert.Equal("MangoHud, GE-Proton10-4", new PlayProfile { UseMangoHud = true, ProtonVersion = "GE-Proton10-4" }.ToolsText());
        Assert.Equal("", new PlayProfile { ProtonVersion = "" }.ToolsText());   // the newest GE-Proton: nothing to name
        Assert.Null(new PlayProfile().ProtonVersion);                            // a profile of an older version keeps none
    }

    // ---- Intel preset

    [Fact]
    public void The_graphics_cards_are_read_and_outputs_are_not_cards()
    {
        foreach (var (card, vendor) in new[] { ("card0", "0x8086\n"), ("card1", "0x10DE\n") })
        {
            Directory.CreateDirectory(Path.Combine(_root, card, "device"));
            File.WriteAllText(Path.Combine(_root, card, "device", "vendor"), vendor);
        }
        Directory.CreateDirectory(Path.Combine(_root, "card1-DP-1"));
        Assert.Equal(["0x8086", "0x10de"], IntelGraphics.CardVendors(_root));
        Assert.Empty(IntelGraphics.CardVendors(Path.Combine(_root, "none")));
    }

    [Fact]
    public void The_game_is_shown_the_Intel_card_only_when_there_is_one_and_another()
    {
        static List<string> Names(params string[] vendors) =>
            IntelGraphics.StartEnvironment(vendors, "/cache").Select(e => e.Name).ToList();
        Assert.Equal(["MESA_SHADER_CACHE_DIR", "MESA_SHADER_CACHE_MAX_SIZE", "VKD3D_FILTER_DEVICE_NAME", "DXVK_FILTER_DEVICE_NAME"],
            Names("0x8086", "0x10de"));
        Assert.Equal(["MESA_SHADER_CACHE_DIR", "MESA_SHADER_CACHE_MAX_SIZE"], Names("0x8086"));
        Assert.Equal(["MESA_SHADER_CACHE_DIR", "MESA_SHADER_CACHE_MAX_SIZE"], Names("0x10de"));   // no Intel card: no filter
    }

    // ---- NVIDIA switches and the frame rate limit: nothing unless switched on

    [Fact]
    public void A_start_gets_nothing_from_switches_that_are_off()
    {
        Assert.Empty(NvidiaGraphics.GameEnvironment(new AppConfig()));
        Assert.Equal(0, NvidiaGraphics.FrameLimit(new AppConfig()));
        Assert.Equal(0, NvidiaGraphics.FrameLimit(new AppConfig { UseFrameLimit = true, FrameLimit = 5 }));   // not a sensible limit
    }

    [Fact]
    public void Smooth_Motion_and_the_frame_rate_limit_are_set_when_switched_on()
    {
        Assert.Equal([("NVPRESENT_ENABLE_SMOOTH_MOTION", "1")], NvidiaGraphics.GameEnvironment(new AppConfig { UseNvidiaSmoothMotion = true }));
        Assert.Equal([("VKD3D_FRAME_RATE", "72"), ("DXVK_FRAME_RATE", "72")],
            NvidiaGraphics.GameEnvironment(new AppConfig { UseFrameLimit = true, FrameLimit = 72 }));
    }

    [Fact]
    public void The_game_is_sent_to_the_NVIDIA_card_only_when_there_is_one_and_another()
    {
        var names = NvidiaGraphics.OffloadEnvironment(["0x8086", "0x10de"]).Select(e => e.Name).ToList();
        Assert.Equal(["__NV_PRIME_RENDER_OFFLOAD", "__VK_LAYER_NV_optimus", "__GLX_VENDOR_LIBRARY_NAME", "VKD3D_FILTER_DEVICE_NAME", "DXVK_FILTER_DEVICE_NAME"], names);
        Assert.Empty(NvidiaGraphics.OffloadEnvironment(["0x10de"]));             // the only card: nothing to choose
        Assert.Empty(NvidiaGraphics.OffloadEnvironment(["0x8086", "0x1002"]));   // no NVIDIA card: no filter
    }

    [Fact]
    public void The_driver_check_tells_a_half_updated_driver_and_an_old_one_on_Wayland()
    {
        Assert.Null(NvidiaGraphics.DriverCheck("", wayland: true));
        Assert.Null(NvidiaGraphics.DriverCheck("something else", wayland: true));
        Assert.Equal(CheckState.Problem, NvidiaGraphics.DriverCheck("Failed to initialize NVML: Driver/library version mismatch\n", true)!.State);
        var ok = NvidiaGraphics.DriverCheck("620.73.04, NVIDIA GeForce RTX 3080\n", wayland: true)!;
        Assert.Equal((CheckState.Ok, "NVIDIA GeForce RTX 3080, driver 620.73.04."), (ok.State, ok.Detail));
        Assert.Equal(CheckState.Warning, NvidiaGraphics.DriverCheck("550.120, NVIDIA GeForce GTX 1070\n", wayland: true)!.State);
        Assert.Equal(CheckState.Ok, NvidiaGraphics.DriverCheck("550.120, NVIDIA GeForce GTX 1070\n", wayland: false)!.State);
    }

    [Fact]
    public void Each_other_switch_sets_its_own_variables_and_Wayland_is_left_out_inside_gamescope()
    {
        static List<string> Names(AppConfig c, bool gamescope = false) => NvidiaGraphics.GameEnvironment(c, gamescope).Select(e => e.Name).ToList();
        Assert.Equal(["PROTON_DLSS_UPGRADE"], Names(new AppConfig { UseNvidiaDlssUpgrade = true }));
        Assert.Equal(["__GL_VRR_ALLOWED", "__GL_GSYNC_ALLOWED"], Names(new AppConfig { UseNvidiaVrrOff = true }));
        Assert.Equal(["VKD3D_SWAPCHAIN_LATENCY_FRAMES"], Names(new AppConfig { UseLowLatency = true }));
        Assert.Equal(["PROTON_ENABLE_WAYLAND"], Names(new AppConfig { UseWineWayland = true }));
        Assert.Empty(Names(new AppConfig { UseWineWayland = true }, gamescope: true));
    }

    [Fact]
    public void Frame_generation_with_lsfg_vk_is_set_from_its_switch_and_found_by_its_layer_file()
    {
        Assert.Equal([("LSFGVK_ENV", "1"), ("LSFGVK_DLL_PATH", "/s/Lossless.dll"), ("LSFGVK_MULTIPLIER", "3"), ("LSFGVK_PERFORMANCE_MODE", "1")],
            NvidiaGraphics.GameEnvironment(new AppConfig { UseLsfg = true, LsfgMultiplier = 3, UseLsfgPerformance = true }, losslessDll: "/s/Lossless.dll"));
        Assert.Equal([("LSFGVK_ENV", "1"), ("LSFGVK_DLL_PATH", "/s/Lossless.dll"), ("LSFGVK_MULTIPLIER", "4")],
            NvidiaGraphics.GameEnvironment(new AppConfig { UseLsfg = true, LsfgMultiplier = 9 }, losslessDll: "/s/Lossless.dll"));
        Assert.Empty(NvidiaGraphics.GameEnvironment(new AppConfig { LsfgMultiplier = 3, UseLsfgPerformance = true }, losslessDll: "/s/Lossless.dll"));   // the switch is off
        // Without Lossless Scaling's file lsfg-vk breaks the game's picture: it is left out of the start.
        Assert.Empty(NvidiaGraphics.GameEnvironment(new AppConfig { UseLsfg = true }));

        var steam = Path.Combine(_root, "steam");
        var second = Path.Combine(_root, "second library");
        Directory.CreateDirectory(Path.Combine(steam, "steamapps"));
        File.WriteAllText(Path.Combine(steam, "steamapps", "libraryfolders.vdf"), $"\"libraryfolders\"\n{{\n\t\"1\"\n\t{{\n\t\t\"path\"\t\t\"{second}\"\n\t}}\n}}\n");
        Assert.Null(LsfgInstaller.FindLosslessDll([steam]));
        Directory.CreateDirectory(Path.Combine(second, "steamapps", "common", "Lossless Scaling"));
        File.WriteAllText(Path.Combine(second, "steamapps", "common", "Lossless Scaling", "Lossless.dll"), "");
        Assert.Equal(Path.Combine(second, "steamapps", "common", "Lossless Scaling", "Lossless.dll"), LsfgInstaller.FindLosslessDll([steam]));
        Assert.True(LsfgInstaller.NeedsLsfgBranch(LsfgInstaller.FindLosslessDll([steam])));
        // Lossless Scaling's "lsfg-vk" beta branch adds lsfg-vk.dll beside it: that one holds what lsfg-vk reads.
        File.WriteAllText(Path.Combine(second, "steamapps", "common", "Lossless Scaling", "lsfg-vk.dll"), "");
        Assert.Equal(Path.Combine(second, "steamapps", "common", "Lossless Scaling", "lsfg-vk.dll"), LsfgInstaller.FindLosslessDll([steam]));
        Assert.False(LsfgInstaller.NeedsLsfgBranch(LsfgInstaller.FindLosslessDll([steam])));

        Assert.False(NvidiaGraphics.LsfgInstalled([_root, Path.Combine(_root, "none")]));
        File.WriteAllText(Path.Combine(_root, "MangoHud.x86_64.json"), "{}");
        Assert.False(NvidiaGraphics.LsfgInstalled([_root]));
        File.WriteAllText(Path.Combine(_root, "VkLayer_LSFGVK_frame_generation.json"), "{}");
        Assert.True(NvidiaGraphics.LsfgInstalled([_root]));
    }

    [Fact]
    public void The_newest_lsfg_vk_release_is_picked_and_only_its_own_folders_are_unpacked_and_removed()
    {
        const string page = "lsfg-vk-2.0.0-rc1.tar.xz lsfg-vk-2.0.0.tar.xz lsfg-vk-2.0.0.r19.gbdcea47.tar.xz lsfg-vk-2.1.0-rc1.r2.g60c7a5b.tar.xz lsfg-vk-1.9.12.tar.xz";
        Assert.Equal("lsfg-vk-2.0.0.tar.xz", LsfgInstaller.NewestRelease(page));
        Assert.Null(LsfgInstaller.NewestRelease("nothing here"));

        Assert.Equal(["bin/lsfg-vk-cli", "share/vulkan/implicit_layer.d/VkLayer_LSFGVK_frame_generation.json", "lib/liblsfg-vk-layer.so"],
            LsfgInstaller.SafeFiles("./\n./bin/\n./bin/lsfg-vk-cli\n./share/vulkan/implicit_layer.d/VkLayer_LSFGVK_frame_generation.json\n./lib/\n./lib/liblsfg-vk-layer.so\n"));
        Assert.Null(LsfgInstaller.SafeFiles("./bin/ok\n./.bashrc\n"));
        Assert.Null(LsfgInstaller.SafeFiles("./bin/../../.ssh/authorized_keys\n"));
        Assert.Null(LsfgInstaller.SafeFiles("/etc/passwd\n"));

        var manifest = Path.Combine(_root, "files.txt");
        Directory.CreateDirectory(Path.Combine(_root, "t", "bin"));
        File.WriteAllText(Path.Combine(_root, "t", "bin", "lsfg-vk-cli"), "");
        File.WriteAllText(Path.Combine(_root, "t", "bin", "other"), "");
        File.WriteAllLines(manifest, ["bin/lsfg-vk-cli", "lib/gone.so"]);
        Assert.Equal(1, LsfgInstaller.Remove(manifest, Path.Combine(_root, "t")));
        Assert.False(File.Exists(manifest));
        Assert.True(File.Exists(Path.Combine(_root, "t", "bin", "other")));
    }

    [Fact]
    public void The_fast_cores_are_read_only_from_a_processor_that_has_slow_ones_too()
    {
        Assert.Null(NvidiaGraphics.PerformanceCores(_root));
        Directory.CreateDirectory(Path.Combine(_root, "cpu_core"));
        File.WriteAllText(Path.Combine(_root, "cpu_core", "cpus"), "0-15\n");
        Assert.Null(NvidiaGraphics.PerformanceCores(_root));   // no slow cores listed
        Directory.CreateDirectory(Path.Combine(_root, "cpu_atom"));
        File.WriteAllText(Path.Combine(_root, "cpu_atom", "cpus"), "16-19\n");
        Assert.Equal("0-15", NvidiaGraphics.PerformanceCores(_root));
    }

    [Fact]
    public void The_game_is_kept_on_the_fast_cores_inside_gamescope_and_only_when_switched_on()
    {
        static List<string> Wrap(AppConfig c, string? cores) =>
            LinuxPlatform.GameWrappers(c, t => "/usr/bin/" + t, new Dictionary<string, string?>(), cores);
        Assert.Empty(Wrap(new AppConfig(), "0-15"));
        Assert.Empty(Wrap(new AppConfig { UsePerformanceCores = true }, null));   // one kind of core
        Assert.Equal(["/usr/bin/taskset", "-c", "0-15"], Wrap(new AppConfig { UsePerformanceCores = true }, "0-15"));
        Assert.Equal(["/usr/bin/gamescope", "-f", "--", "/usr/bin/taskset", "-c", "0-15"],
            Wrap(new AppConfig { UsePerformanceCores = true, UseGamescope = true }, "0-15"));
    }

    [Fact]
    public void The_programs_that_hold_the_most_graphics_memory_are_named()
    {
        const string pmon = """
            # gpu         pid   type     fb   ccpm    command
            # Idx           #    C/G     MB     MB    name
                0       8795   C+G     39      0    kwin_wayland
                0       9001     G   1229      0    firefox
                0       9002     G    307      0    firefox
                0       9140     G      -      0    Xwayland
                0      69694     G    512      0    steamwebhelper
            """;
        Assert.Equal("firefox 1.5 GB, steamwebhelper 0.5 GB", NvidiaGraphics.TopMemoryPrograms(pmon));
        Assert.Equal("", NvidiaGraphics.TopMemoryPrograms(null));
        Assert.EndsWith("The most is held by: firefox 1.5 GB, steamwebhelper 0.5 GB.", LinuxPreflight.Vram("3200, 10240", pmon).Detail);
        Assert.EndsWith("by other programs.", LinuxPreflight.Vram("900, 10240", pmon).Detail);   // little in use: nothing to name
    }

    [Fact]
    public void A_profile_keeps_the_switches_and_puts_them_back()
    {
        var saved = StartSwitches.From(new AppConfig { UseNvidiaSmoothMotion = true, UseFrameLimit = true, FrameLimit = 72, UsePerformanceCores = true });
        var config = new AppConfig { UseLowLatency = true };
        saved.ApplyTo(config);
        Assert.True(config is { UseNvidiaSmoothMotion: true, UseFrameLimit: true, FrameLimit: 72, UsePerformanceCores: true, UseLowLatency: false });
        Assert.Equal(["Smooth Motion", "at most 72 fps", "performance cores"], saved.Names());
        Assert.Empty(StartSwitches.From(new AppConfig()).Names());
    }

    // ---- A build that runs slower than the one before

    private static GameSession Run(string sha, int day, double average, double low, int seconds = 600, bool preload = false) => new()
    {
        Runner = "Darner", Build = "build-" + sha, BuildSha = sha, StartedUtc = new DateTime(2026, 12, day, 20, 0, 0, DateTimeKind.Utc),
        Seconds = seconds, AverageFps = average, Low1Fps = low, Preload = preload,
    };

    [Fact]
    public void A_build_that_lost_a_tenth_against_the_build_before_is_said()
    {
        var sessions = new[] { Run("old", 1, 60, 40), Run("new", 2, 51, 39) };
        var slower = SessionStore.FindRegression(sessions, "new");
        Assert.NotNull(slower);
        Assert.Equal("old", slower.PreviousSha);
        Assert.Equal("build-new runs slower than build-old: average 51 fps, was 60 (-15%).", slower.Text());
        Assert.Null(SessionStore.FindRegression(sessions, "old"));   // the faster one has nothing before it
    }

    [Fact]
    public void A_drop_of_the_1_percent_low_alone_is_said_too()
    {
        var slower = SessionStore.FindRegression([Run("old", 1, 60, 40), Run("new", 2, 59, 30)], "new");
        Assert.Equal("build-new runs slower than build-old: 1% low 30 fps, was 40 (-25%).", slower?.Text());
    }

    [Fact]
    public void Small_drops_short_runs_and_preloads_say_nothing()
    {
        Assert.Null(SessionStore.FindRegression([Run("old", 1, 60, 40), Run("new", 2, 57, 38)], "new"));
        Assert.Null(SessionStore.FindRegression([Run("old", 1, 60, 40), Run("new", 2, 30, 20, seconds: 60)], "new"));
        Assert.Null(SessionStore.FindRegression([Run("old", 1, 60, 40), Run("new", 2, 30, 20, preload: true)], "new"));
        Assert.Null(SessionStore.FindRegression([Run("new", 2, 30, 20)], "new"));
        Assert.Null(SessionStore.FindRegression([Run("old", 1, 60, 40)], ""));
    }

    [Fact]
    public void The_build_before_is_the_one_measured_last_before_it()
    {
        var sessions = new[] { Run("a", 1, 90, 70), Run("b", 2, 60, 40), Run("c", 3, 58, 39) };
        Assert.Null(SessionStore.FindRegression(sessions, "c"));        // against b, not against a
        Assert.Equal("a", SessionStore.FindRegression(sessions, "b")?.PreviousSha);
    }
}
