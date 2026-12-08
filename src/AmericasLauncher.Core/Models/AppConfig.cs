// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Models;

public sealed class AppConfig
{
    /// <summary>Darner page: the folder darner.exe was downloaded to (next to the game files and exe).</summary>
    public string NvidiaFolder { get; set; } = "";

    /// <summary>FoxHound page: the release tag of the FoxHound zip that was unpacked.</summary>
    public string FoxHoundTag { get; set; } = "";

    /// <summary>CNF page: the release tag of the larp.zip that was unpacked into %LOCALAPPDATA%\CNF-Larp.</summary>
    public string CnfTag { get; set; } = "";

    /// <summary>CNF page, Larpcity (Community): the release tag unpacked into %LOCALAPPDATA%\CNF-Larp-Community.</summary>
    public string CnfCommunityTag { get; set; } = "";

    /// <summary>The original CNF's folder when the user chose or moved it; empty means %LOCALAPPDATA%\CNF-Larp.</summary>
    public string CnfFolder { get; set; } = "";

    /// <summary>Darner page: the release tag of the darner.exe that was downloaded.</summary>
    public string NvidiaTag { get; set; } = "";

    /// <summary>Leila page-less runner: the folder its leila.exe was downloaded to.</summary>
    public string LeilaFolder { get; set; } = "";

    /// <summary>Leila: the release tag of the leila.exe that was downloaded.</summary>
    public string LeilaTag { get; set; } = "";

    /// <summary>Custom Runner id -> the name the user gave it (Launch page, pencil on the card).</summary>
    public Dictionary<string, string> CustomRunnerNames { get; set; } = new();

    /// <summary>Home > Quick Play: the runner of the finished setup ("" = no setup).</summary>
    public string OneClickRunnerId { get; set; } = "";

    /// <summary>Quick Play with Darner: the kept build the setup starts (its SHA-256, and its name for the text); "" = the build in use.</summary>
    public string OneClickBuildSha { get; set; } = "";
    public string OneClickBuildName { get; set; } = "";

    public string GameFolder { get; set; } = "";
    public string GameExe { get; set; } = "";
    public string SelectedRunnerId { get; set; } = "sandbar";
    /// <summary>Apply each runner's recommended settings when it starts (your own Launch Options win over them).</summary>
    public bool UseRecommended { get; set; } = true;
    public bool AutoUpdate { get; set; } = false;

    /// <summary>Launcher language: "en", "ru", "es", "fr", "tr", "pl" or "pt".</summary>
    public string Language { get; set; } = "en";

    /// <summary>
    /// On (default): "Update Source" only downloads and "Build" only builds, so new runner code can be checked in between.
    /// Off: one "Install / Update" button downloads and builds a runner.
    /// </summary>
    public bool ReviewBeforeBuild { get; set; } = true;
    public string? PendingUpdateNotes { get; set; }
    public string? PendingUpdateVersion { get; set; }
    public string CustomRunnersDir { get; set; } = "";
    public string CustomCacheDir { get; set; } = "";
    public string CustomRunnerGitUrl { get; set; } = "";
    public string CustomRunner2GitUrl { get; set; } = "";
    public string CustomRunner3GitUrl { get; set; } = "";

    /// <summary>Runner id -> true when Xbox Series S is chosen (legacy, migrated to ConsoleMode).</summary>
    public Dictionary<string, bool> SeriesS { get; set; } = new();

    /// <summary>Runner id -> "x", "s", or "off" (default "x").</summary>
    public Dictionary<string, string> ConsoleMode { get; set; } = new();

    /// <summary>Runner id -> "amd", "nvidia", or "off": the graphics card whose recommended settings are used.</summary>
    public Dictionary<string, string> RunnerGpu { get; set; } = new();

    /// <summary>Runner id -> installed source revision (short git hash).</summary>
    public Dictionary<string, string> InstalledVersions { get; set; } = new();

    // ---------------------------------------------------------------- Linux (runners start through Proton)

    /// <summary>Proton to start runners with: a folder name in compatibilitytools.d (e.g. "GE-Proton11-16-x86_64")
    /// or a folder path. Empty: the newest GE-Proton (umu-run downloads it when it is missing).</summary>
    public string ProtonVersion { get; set; } = "";

    /// <summary>Wine prefix for the runners. Empty: the "prefix" folder in the launcher's data folder.</summary>
    public string WinePrefix { get; set; } = "";

    /// <summary>Folder with DXC's dxcompiler.dll and dxil.dll (XCL compiles shaders with it). Empty: "dxc/bin/x64"
    /// in the launcher's data folder.</summary>
    public string DxcDir { get; set; } = "";

    /// <summary>Show MangoHud's overlay (frame rate, frame times, load) over the game.</summary>
    public bool UseMangoHud { get; set; }

    /// <summary>Start the game with Feral GameMode (asked of its service, gamemoded): CPU governor and priorities for games.</summary>
    public bool UseGameMode { get; set; }

    /// <summary>Start the game inside gamescope (its own compositor) with <see cref="GamescopeArgs"/>.</summary>
    public bool UseGamescope { get; set; }

    /// <summary>gamescope's own arguments, before the "--" (default: fullscreen).</summary>
    public string GamescopeArgs { get; set; } = "-f";

    /// <summary>Off (default): lines every start prints that say nothing about the game are left out of the log boxes.</summary>
    public bool ShowAllLogLines { get; set; }

    /// <summary>Darner: a build that was just installed or added is preloaded in the background, without being asked.</summary>
    public bool PreloadNewBuilds { get; set; } = true;

    /// <summary>Intel graphics: Mesa's shader cache gets its own folder and more room, and with a second card the game is shown the Intel one only.</summary>
    public bool UseIntelPreset { get; set; }

    /// <summary>NVIDIA, a PC with a second graphics card: the game and the shader preload run on the NVIDIA one.</summary>
    public bool UseNvidiaOffload { get; set; }

    /// <summary>NVIDIA Smooth Motion: the driver puts a frame between every two of the game (RTX 40 series and newer).</summary>
    public bool UseNvidiaSmoothMotion { get; set; }

    /// <summary>The game draws at most <see cref="FrameLimit"/> frames a second (vkd3d-proton's and DXVK's own limit).</summary>
    public bool UseFrameLimit { get; set; }

    public int FrameLimit { get; set; } = 60;

    /// <summary>NVIDIA: games that use DLSS get its newest version (Proton's PROTON_DLSS_UPGRADE).</summary>
    public bool UseNvidiaDlssUpgrade { get; set; }

    /// <summary>NVIDIA, X11 desktops: G-Sync / variable refresh is not used for the game.</summary>
    public bool UseNvidiaVrrOff { get; set; }

    /// <summary>A processor with fast and slow cores: the game runs on the fast ones only.</summary>
    public bool UsePerformanceCores { get; set; }

    /// <summary>At most one finished frame waits to be shown (vkd3d-proton's swapchain latency).</summary>
    public bool UseLowLatency { get; set; }

    /// <summary>Frame generation on any graphics card with lsfg-vk (lsfg-vk.dev; needs Lossless Scaling from Steam):
    /// <see cref="LsfgMultiplier"/> frames are shown for every one the game draws.</summary>
    public bool UseLsfg { get; set; }

    public int LsfgMultiplier { get; set; } = 2;

    /// <summary>lsfg-vk's lighter model: faster, a slightly worse picture.</summary>
    public bool UseLsfgPerformance { get; set; }

    /// <summary>Wine's Wayland driver in place of XWayland (Proton's PROTON_ENABLE_WAYLAND). Not inside gamescope.</summary>
    public bool UseWineWayland { get; set; }

    /// <summary>A desktop notification when a port followed on the Port Status page reaches another stage.</summary>
    public bool NotifyPortChanges { get; set; } = true;

    /// <summary>A desktop notification when an installed runner has new commits or a new release.</summary>
    public bool NotifyRunnerUpdates { get; set; } = true;

    /// <summary>Port Status: the keys of the builds that are followed (e.g. "victory-xmem").</summary>
    public List<string> FollowedPorts { get; set; } = new();

    /// <summary>Runner id ("release:" + key for runners from releases) -> the revision or release tag the user was already told about, so each is said once.</summary>
    public Dictionary<string, string> NotifiedRunnerRevisions { get; set; } = new();

    /// <summary>Home > Profiles: named ways to start the game.</summary>
    public List<PlayProfile> Profiles { get; set; } = new();

    /// <summary>The user accepted the Microsoft license of the MSVC CRT and Windows SDK that cargo-xwin downloads.</summary>
    public bool XwinLicenseAccepted { get; set; }

    /// <summary>Show the "Before you launch" tips before a start. Turned off by their "Don't show this again" box.</summary>
    public bool ShowPreLaunchTips { get; set; } = true;

    /// <summary>Discord Rich Presence: "In the launcher", and the runner while the game runs.</summary>
    public bool DiscordRpcEnabled { get; set; } = true;

    /// <summary>Save page > Auto Save: runner label ("Darner", "VIctory", "CNF", "Community CNF-Larp") -> the save installed there.</summary>
    public Dictionary<string, string> AutoSaveInstalled { get; set; } = new();

    /// <summary>Mods page > MFG Unlocker: runner key -> the release tag whose winmm.dll is in its mods folder.</summary>
    public Dictionary<string, string> MfgUnlockerInstalled { get; set; } = new();
}
