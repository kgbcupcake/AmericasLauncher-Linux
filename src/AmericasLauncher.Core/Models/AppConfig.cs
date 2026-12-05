// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Models;

public sealed class AppConfig
{
    /// <summary>Darner page: the folder darner.exe was downloaded to (next to the game files and exe).</summary>
    public string NvidiaFolder { get; set; } = "";

    /// <summary>FoxHound page: the release tag of the FoxHound zip that was unpacked.</summary>
    public string FoxHoundTag { get; set; } = "";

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
    public string SelectedRunnerId { get; set; } = "xcl";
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

    /// <summary>Darner: a build that was just installed or added is preloaded in the background, without being asked.</summary>
    public bool PreloadNewBuilds { get; set; } = true;

    /// <summary>Home > Profiles: named ways to start the game.</summary>
    public List<PlayProfile> Profiles { get; set; } = new();

    /// <summary>The user accepted the Microsoft license of the MSVC CRT and Windows SDK that cargo-xwin downloads.</summary>
    public bool XwinLicenseAccepted { get; set; }
}
