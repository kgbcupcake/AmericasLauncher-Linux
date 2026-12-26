// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Models;

/// <summary>The startup check only needs to remember the notice. Always fetch fresh download details.</summary>
public sealed record LauncherCheck(DateTimeOffset CheckedAt, string Version, bool UpdateAvailable)
{
    public bool CanReuse(DateTimeOffset now, string version, bool autoUpdate) =>
        Version == version && now >= CheckedAt && now - CheckedAt < TimeSpan.FromHours(10)
        && !(UpdateAvailable && autoUpdate);
}

public sealed class AppConfig
{
    /// <summary>
    /// The repositories the multiplayer launchers download from, when the player changed them (Edit repository on
    /// their page): owner/name on GitHub, host/owner/name on a Forgejo server. Empty: the launcher's default.
    /// </summary>
    public string SixMRepo { get; set; } = "";
    public string AmericasMRepo { get; set; } = "";
    public string VimpRepo { get; set; } = "";

    /// <summary>Named save profiles and the selected profile ID for each runner. Missing selection means Default.</summary>
    public List<SaveProfile> SaveProfiles { get; set; } = new();
    public Dictionary<string, string> SelectedSaveProfiles { get; set; } = new();
    /// <summary>Darner page: the folder darner.exe was downloaded to (next to the game files and exe).</summary>
    public string NvidiaFolder { get; set; } = "";

    /// <summary>FoxHound: the release tag of the FoxHound zip that was unpacked.</summary>
    public string FoxHoundTag { get; set; } = "";
    public string ReVIctoryTag { get; set; } = "";
    public string CnfTag { get; set; } = "";
    public string CnfCommunityTag { get; set; } = "";
    public LarpCityHdr? CommunityHdr { get; set; }
    public string CnfAmdTag { get; set; } = "";
    public string CnfGimzzyTag { get; set; } = "";
    /// <summary>The Larp More Better release installed (upstream v3.4.8).</summary>
    public string CnfLmbTag { get; set; } = "";
    /// <summary>
    /// CNF runners (Original, Community, Amd, Gimzzy) whose configure was started and did not finish. Their files are
    /// in place, but the runner is not set up: Quick Play runs configure again before it calls the setup completed.
    /// </summary>
    public List<string> CnfConfigurePending { get; set; } = new();
    /// <summary>The community fix (larpcity/larp) applied to CNF's larp.exe; empty when none. Cleared when the normal runner is installed.</summary>
    public string CnfFixTag { get; set; } = "";
    /// <summary>The CNF-Larp folder the user chose or moved it to; empty = %LOCALAPPDATA%\CNF-Larp.</summary>
    public string CnfFolder { get; set; } = "";
    /// <summary>The Larpcity (Community CNF-Larp) folder the user chose or moved it to; empty = %LOCALAPPDATA%\CNF-Larp-Community.</summary>
    public string CnfCommunityFolder { get; set; } = "";
    /// <summary>The Larp-AMD folder the user chose or moved it to; empty = %LOCALAPPDATA%\CNF-Larp-AMD.</summary>
    public string CnfAmdFolder { get; set; } = "";
    /// <summary>The CNF version the CNF page showed last (Original, Community or Amd); empty = Community.</summary>
    public string CnfSelected { get; set; } = "";

    /// <summary>Sidebar shown as an icon rail instead of the full menu.</summary>
    public bool SidebarCollapsed { get; set; }
    /// <summary>"New" tags the player has already opened (MainWindow.NewTags.cs).</summary>
    public List<string> SeenNewTags { get; set; } = new();

    /// <summary>Sidebar: the runner pages under Launch are folded away.</summary>
    public bool LaunchMenuCollapsed { get; set; }
    public string ReVIctoryFolder { get; set; } = "";

    /// <summary>The folder MiniXS lives in (a minixs folder inside it). Empty = %LocalAppData%.</summary>
    public string MiniXsFolder { get; set; } = "";

    /// <summary>A MiniXS folder the player already had. Empty: the launcher's own.</summary>
    public string MiniXsLinkedDir { get; set; } = "";

    /// <summary>Runners the player already had: runner id to its exe.</summary>
    public Dictionary<string, string> LinkedRunners { get; set; } = new();
    public string FoxHoundFolder { get; set; } = "";



    /// <summary>CNF page, VODKA (git.gtahub.st/skuza/vodka): the release tag unpacked into %LOCALAPPDATA%\CNF-Vodka.</summary>
    public string CnfVodkaTag { get; set; } = "";

    /// <summary>The installed Vodka-RDNA release tag (empty: not installed by the launcher).</summary>
    public string CnfVodkaRdnaTag { get; set; } = "";

    /// <summary>CNF page, MiniXS (github.com/Androtim/MiniXS): the release tag of the MiniXS.exe in %LOCALAPPDATA%\CNF-MiniXS.</summary>
    public string CnfMiniXsTag { get; set; } = "";


    /// <summary>Leila page-less runner: the folder its leila.exe was downloaded to.</summary>
    public string LeilaFolder { get; set; } = "";

    /// <summary>Leila: the release tag of the leila.exe that was downloaded.</summary>
    public string LeilaTag { get; set; } = "";

    /// <summary>Darner page: the release tag of the darner.exe that was downloaded.</summary>
    public string NvidiaTag { get; set; } = "";



    /// <summary>Custom Runner id -> the name the user gave it (Launch page, pencil on the card).</summary>
    public Dictionary<string, string> CustomRunnerNames { get; set; } = new();

    /// <summary>Custom repositories added on the Runners page, beyond the three legacy settings slots.</summary>
    public List<RunnerProfile> CustomRunners { get; set; } = new();

    /// <summary>The Custom Runner slot ids ("custom", "custom2", "custom3") that are in use, in the order they were added.
    /// A slot with a GitHub URL counts as added too; the others are hidden until Runners > Add custom runner.</summary>
    public List<string> AddedCustomRunners { get; set; } = new();

    /// <summary>Built-in runners removed on the Runners page: left out of the Launch list until restored. Files stay on disk.</summary>
    public List<string> HiddenRunnerIds { get; set; } = new();

    /// <summary>Sidebar sections the player folded ("play", "library", "mods", "more"). All are open by default.</summary>
    public List<string> FoldedNavSections { get; set; } = new();

    /// <summary>Runner ids starred on the Launch page. Starred runners are listed first.</summary>
    public List<string> FavoriteRunnerIds { get; set; } = new();

    /// <summary>The Portwatch mods the player starred, by their Portwatch id.</summary>
    public List<string> PortwatchFavourites { get; set; } = new();

    /// <summary>PortWatch runner IDs shown on Launch after the player customizes its runner catalog.</summary>
    public List<string> PortwatchLaunchRunnerIds { get; set; } = new();
    /// <summary>Whether PortWatchLaunchRunnerIds is an intentional selection (including an empty one).</summary>
    public bool PortwatchLaunchCatalogCustomized { get; set; }
    /// <summary>Launch cards whose repository the player changed: PortWatch build id → repository (owner/name or https URL).</summary>
    public Dictionary<string, string> PortwatchLaunchRepoOverrides { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Home > Quick Play: the runner of the finished setup ("" = no setup).</summary>
    public string OneClickRunnerId { get; set; } = "";

    /// <summary>Quick Play with Darner: the kept build the setup starts (its SHA-256, and its name for the text); "" = the build in use.</summary>
    public string OneClickBuildSha { get; set; } = "";
    public string OneClickBuildName { get; set; } = "";

    public string GameFolder { get; set; } = "";
    public string GameExe { get; set; } = "";

    /// <summary>The games the player added, each with its runner (GameEntry). The game above becomes the first one.</summary>
    public List<GameEntry> Games { get; set; } = new();

    /// <summary>The launchers the player added to Play > Launchers (CustomLauncher), in the order of their cards.</summary>
    public List<CustomLauncher> Launchers { get; set; } = new();

    public string SelectedRunnerId { get; set; } = "sandbar";

    /// <summary>The first-start search found the game and the player answered: it does not run by itself again.</summary>
    public bool GameSearchDone { get; set; }
    /// <summary>Apply each runner's recommended settings when it starts (your own Launch Options win over them).</summary>
    public bool UseRecommended { get; set; } = true;
    public bool AutoUpdate { get; set; } = false;
    /// <summary>
    /// The launcher's own update channel: "stable" (default) or "rc", which also offers release candidates. A string,
    /// not an enum, so a missing or unknown value loads as Stable instead of failing the whole settings file. Runner
    /// release candidates are a separate, per-runner choice.
    /// </summary>
    public string LauncherUpdateChannel { get; set; } = Services.LauncherUpdateChannel.Stable;
    public bool LimitStartupChecks { get; set; }
    public LauncherCheck? LastLauncherCheck { get; set; }

    /// <summary>Show "Playing Americas Launcher" as Discord Rich Presence while the launcher is running.</summary>
    public bool DiscordRpcEnabled { get; set; } = true;
    /// <summary>Show the active build name ("Build: ...") in Discord Rich Presence while a game is running.</summary>
    public bool DiscordRpcShowBuild { get; set; } = true;
    /// <summary>Shows the "Before you launch" tips before the game starts. Turned off from the dialog or in Settings.</summary>
    public bool ShowPreLaunchTips { get; set; } = true;
    /// <summary>Off: ReShade's DLL next to the game is renamed so the game starts without it (Services/ReShadeService.cs).</summary>
    public bool ReShadeEnabled { get; set; } = true;
    /// <summary>
    /// Settings > Steam: the shortcut is named after the game ("GTA VI - (VODKA)"). Off by default, the name is
    /// "Americas Launcher - (VODKA)": Steam shows a shortcut's name to the player's friends and on their profile.
    /// </summary>
    public bool SteamShowGameName { get; set; }
    public string SteamGameName { get; set; } = "Grand Theft Auto 6";
    /// <summary>The truekeys release tag the launcher installed (empty when unknown or not installed).</summary>
    public string TrueKeysInstalledTag { get; set; } = "";

    /// <summary>Xbox (XInput) controller moves focus and clicks in the launcher. Paused while a game runs.</summary>
    public bool EnableControllerNavigation { get; set; } = true;

    /// <summary>Launcher language code, including "fa" for Persian, "ar" for Arabic and "uk" for Ukrainian and "ro" for Romanian.</summary>
    public string Language { get; set; } = "en";

    /// <summary>Interface size in percent (50 to 100). Smaller fits a 4K TV set to 300% scaling.</summary>
    public double UiScale { get; set; } = 100;
    public bool StartMaximized { get; set; }

    /// <summary>
    /// On (default): "Update Source" only downloads and "Build" only builds, so new runner code can be checked in between.
    /// Off: one "Install / Update" button downloads and builds a runner.
    /// </summary>
    public bool ReviewBeforeBuild { get; set; } = true;
    public string? PendingUpdateNotes { get; set; }
    public string? PendingUpdateVersion { get; set; }
    public string CustomRunnersDir { get; set; } = "";
    public string CustomCacheDir { get; set; } = "";
    /// <summary>Vodka's folder (data and cache). Empty = %LOCALAPPDATA%\larp.</summary>
    public string VodkaRoot { get; set; } = "";
    public string CustomRunnerGitUrl { get; set; } = "";
    public string OneClickCnfConsole { get; set; } = "";
    public string CnfCommunityPlatform { get; set; } = "Windows-Nvidia";
    public string CustomRunner2GitUrl { get; set; } = "";
    public string CustomRunner3GitUrl { get; set; } = "";

    /// <summary>Runner id -> true when Xbox Series S is chosen (legacy, migrated to ConsoleMode).</summary>
    public Dictionary<string, bool> SeriesS { get; set; } = new();

    /// <summary>Runner id -> "x", "s", or "off" (default "x").</summary>
    public Dictionary<string, string> ConsoleMode { get; set; } = new();

    /// <summary>Larp Based runner id -> the console mode used by Quick Play ("x" or "s"); absent until chosen.</summary>
    public Dictionary<string, string> CnfQuickPlayConsoleMode { get; set; } = new();

    /// <summary>VODKA's game preset: "s", "x", or "pro" (PS5 Pro quality settings).</summary>
    public string CnfVodkaConsoleMode { get; set; } = "x";

    /// <summary>Runner id -> the LARP_RESOLUTION to start with ("default" or a size such as "1920x1080").</summary>
    public Dictionary<string, string> Resolution { get; set; } = new();

    /// <summary>
    /// Runner id -> true when the title's 30-second watchdog is turned off (LARP_TITLE_WATCHDOG=0). Absent: left on,
    /// the runner's own default.
    /// </summary>
    public Dictionary<string, bool> TitleWatchdogOff { get; set; } = new();

    /// <summary>Whether the first-start welcome setup is done. Null in a config from before it existed: set at start
    /// (an install that already had a config skips it, a fresh one shows it).</summary>
    public bool? WelcomeSetupDone { get; set; }

    /// <summary>
    /// Runner id (vodka, vodka-rdna) -> VODKA's game options the player set: variable (LARP_RT ...) or "skipIntro" -> on.
    /// An option not in it is left to VODKA (see CnfService.VodkaOptions).
    /// </summary>
    public Dictionary<string, Dictionary<string, bool>> VodkaOptions { get; set; } = new();

    /// <summary>Larp Based runner key (vodka, lmb ...) -> the id of the RunnerPreset card last picked on its page.</summary>
    public Dictionary<string, string> RunnerPresets { get; set; } = new();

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

    /// <summary>
    /// Linux: MangoHud (when installed) logs every game's frame times, hidden (no overlay), and each session keeps its
    /// frame rate, lows and stutters (FrameLog).
    /// </summary>
    public bool RecordFrames { get; set; } = true;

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

    /// <summary>Linux: the screen does not dim, blank or lock while a game runs (a gamepad is no activity to the desktop).</summary>
    public bool KeepScreenAwake { get; set; } = true;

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

    /// <summary>Port Status: the race shown, "portwatch" (portwatch-vi.xyz player tests) or "gtahub" (gtahub.st, ranked by actiVIty).</summary>
    public string PortStatusSource { get; set; } = "portwatch";

    /// <summary>Settings > Steam: the runner Play in Steam starts ("" = the launcher alone).</summary>
    public string SteamRunnerId { get; set; } = "";

    /// <summary>Settings > Steam: the shortcut starts the runner itself, not the launcher (upstream #1221, issue #972).</summary>
    public bool SteamDirect { get; set; }

    /// <summary>Runner id ("release:" + key for runners from releases) -> the revision or release tag the user was already told about, so each is said once.</summary>
    public Dictionary<string, string> NotifiedRunnerRevisions { get; set; } = new();

    /// <summary>Home > Profiles: named ways to start the game.</summary>
    public List<PlayProfile> Profiles { get; set; } = new();

    /// <summary>The user accepted the Microsoft license of the MSVC CRT and Windows SDK that cargo-xwin downloads.</summary>
    public bool XwinLicenseAccepted { get; set; }



    /// <summary>Save page > Auto Save: runner label ("Darner", "VIctory", "CNF", "Community CNF-Larp") -> the save installed there.</summary>
    public Dictionary<string, string> AutoSaveInstalled { get; set; } = new();

    /// <summary>Mods page > MFG Unlocker: runner key -> the release tag whose winmm.dll is in its mods folder.</summary>
    public Dictionary<string, string> MfgUnlockerInstalled { get; set; } = new();

    /// <summary>World Smith Trainer VI: runner key -> installed tag.</summary>
    public Dictionary<string, string> WorldSmithInstalled { get; set; } = new();

    /// <summary>Save Backup: back up the best save on its own (on start, every few minutes, and when a game closes).</summary>
    public bool SaveBackupAuto { get; set; } = true;

    /// <summary>Save Backup: minutes between two checks while the launcher is open; 0 = only on start and when a game closes.</summary>
    public int SaveBackupIntervalMinutes { get; set; } = 10;

    /// <summary>Save Backup: which save is the best one, "progress" (most story progress, then newest) or "latest" (newest, then most progress).</summary>
    public string SaveBackupPick { get; set; } = "progress";

    /// <summary>Save Backup: folders the user added beside the runners' own saves folders.</summary>
    public List<string> SaveBackupFolders { get; set; } = new();


    /// <summary>SumoNoir Achievements: runner key ("Vodka", "Community", "AMD", "MiniXS") -> installed release tag.</summary>
    public Dictionary<string, string> AchievementsInstalled { get; set; } = new();

    /// <summary>GTA6 Custom Radio: runner key -> installed release tag.</summary>
    public Dictionary<string, string> RadioInstalled { get; set; } = new();

    /// <summary>The release tag each Mods page mod was installed with, by "mod title|runner name" (VarIable, FasterMP, Modmee ...).</summary>
    public Dictionary<string, string> ModVersions { get; set; } = new();

    /// <summary>Play time: runner key (a runner id, or "cnf:community" ...) -> the time it has run (MainWindow.PlayTime.cs).</summary>
    public Dictionary<string, PlayTimeEntry> PlayTime { get; set; } = new();
}

public sealed class PlayTimeEntry
{
    /// <summary>The runner's name when it last ran, shown on Home.</summary>
    public string Name { get; set; } = "";
    public long Seconds { get; set; }
    public DateTime? LastPlayed { get; set; }
}
