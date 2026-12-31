// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Threading;
using AmericasLauncher.Controls;
using AmericasLauncher.Platform;
using AmericasLauncher.Services;
using System.Collections.Concurrent;
using System.IO;
using System.Text.Json;

namespace AmericasLauncher;

/// <summary>
/// CNF, a sub-page of Launch, with two runners shown as cards: the original CNF (git.gtahub.st/recklessfish/CNF-Larp,
/// in %LOCALAPPDATA%\CNF-Larp or a folder the user chose) and Larpcity (Community) (git.larpcity.xyz/larpcity/larp, in
/// %LOCALAPPDATA%\CNF-Larp-Community). On Linux both folders are inside the Wine prefix. Clicking a card shows that
/// runner's sections and log under the cards; Install, Play, the settings and the log then work on its folder.
/// Install unpacks a release and writes game-dir.txt with the Game Folder (what the runner's configure.cmd does). The
/// user's saves, mods and options are never overwritten. Play runs series-s.cmd / series-x.cmd (Linux: bin\larp.exe
/// itself through Proton, as the scripts need PowerShell).
/// </summary>
public partial class MainWindow
{
    private const string CnfSite = "https://git.gtahub.st";
    private const string CnfRepo = "recklessfish/CNF-Larp";
    private const string CnfPageUrl = CnfSite + "/" + CnfRepo + "/";
    private const string CommunityApi = "https://git.larpcity.xyz/api/v1/repos/larpcity/larp";
    private const string CommunityPageUrl = "https://git.larpcity.xyz/larpcity/larp";
    /// <summary>VODKA lives on git.gtahub.st (Gitea's API); GitHub (skuza-oss/vodka, now answering 451) is only a fallback.</summary>
    private const string VodkaRepo = "skuza/vodka";
    private const string VodkaApi = "https://api.github.com/repos/skuza-oss/vodka";
    /// <summary>
    /// VODKA Linux (git.gtahub.st): VODKA's own repository is gone (git.gtahub.st answers 404, GitHub 451), and VODKA Linux
    /// publishes the same vodka-win64.zip with a SHA256SUMS.txt. VODKA is installed from it when VODKA's own cannot answer.
    /// </summary>
    private const string VodkaLinuxRepo = "googlebing/Vodka_Linux";
    private const string VodkaPageUrl = CnfSite + "/" + VodkaRepo;
    private const string GimzzyRepo = "gimzzy/GimzzyLarp";
    private const string GimzzyPageUrl = CnfSite + "/" + GimzzyRepo;
    /// <summary>Vodka-RDNA's gtahub mirror of github.com/VGLALALA/vodka-rdna (GitHub answers 451); GitHub is only a fallback.</summary>
    private const string VodkaRdnaRepo = "github/VGLALALA--vodka-rdna";
    private const string VodkaRdnaApi = "https://api.github.com/repos/VGLALALA/vodka-rdna";
    private const string VodkaRdnaPageUrl = CnfSite + "/" + VodkaRdnaRepo;
    private const string MiniXsApi = "https://api.github.com/repos/Androtim/MiniXS";
    private const string MiniXsPageUrl = "https://github.com/Androtim/MiniXS";

    private bool _cnfBusy;
    private bool _cnfRunning;

    /// <summary>The runner whose game is running (the one open can be another).</summary>
    private CnfRunner? _cnfRunningRunner;

    /// <summary>The open runner is the one whose game runs.</summary>
    private bool CnfOpenIsRunning => _cnfRunning && _cnfRunningRunner == CnfActive && _cnfRunningCustom == _cnfCustom?.Id;
    private bool _cnfExpanded = true;   // Larp Based always shows the chosen runner
    private string? _cnfNote;
    private string? _cnfLatestTag;
    private string? _cnfLatestUrl;
    /// <summary>Larpcity: the UPDATE zip of the build Install last takes, and that build's platform ("Windows" or "Linux").</summary>
    private string? _cnfLatestUpdateUrl;
    private string _cnfLatestPlatform = "";
    private Action<string>? _cnfSend;
    private CancellationTokenSource? _cnfCts;
    private readonly ConcurrentQueue<string> _cnfLogQueue = new();

    /// <summary>The runner the Larp Based page shows.</summary>
    private CnfRunner CnfActive { get; set; } = CnfRunner.Vodka;   // the first row of Larp Based

    private bool CnfIsCommunity => CnfActive == CnfRunner.Community;

    /// <summary>VODKA or Vodka-RDNA: the same zip layout, runtimes and start (VODKA family).</summary>
    private bool CnfIsVodka => CnfActive is CnfRunner.Vodka or CnfRunner.VodkaRdna;

    private bool CnfIsVodkaRdna => CnfActive == CnfRunner.VodkaRdna;

    /// <summary>Gimzzy (git.gtahub.st/gimzzy/GimzzyLarp): larp's layout (bin\larp.exe), started as its launch.ps1 would.</summary>
    private bool CnfIsGimzzy => CnfActive == CnfRunner.Gimzzy;

    /// <summary>VIctory - Bogdy (BogdyPackage): a ready-made package, started with its own linux/play.sh.</summary>
    private bool CnfIsBogdy => CnfActive == CnfRunner.Bogdy;

    private bool CnfIsMiniXs => CnfActive == CnfRunner.MiniXs;

    private bool CnfIsOriginal => CnfActive == CnfRunner.Original;

    private static string CnfDefaultFolder => Path.Combine(Platforms.Current.RunnerLocalAppData, "CNF-Larp");

    private static string CnfCommunityFolder => Path.Combine(Platforms.Current.RunnerLocalAppData, "CNF-Larp-Community");

    /// <summary>The original CNF's folder: the one the user chose or moved it to, else the default one.</summary>
    private string CnfOriginalFolder => string.IsNullOrWhiteSpace(_config.CnfFolder) ? CnfDefaultFolder : _config.CnfFolder;

    private static string CnfVodkaFolder => Path.Combine(Platforms.Current.RunnerLocalAppData, "CNF-Vodka");

    /// <summary>
    /// VODKA's installed release: what its files say (CHANGELOG.md), so a release unpacked by hand shows as itself, else
    /// the tag the launcher noted when it installed one. What the page, the update badge and the report go by.
    /// </summary>
    private string VodkaInstalledTag => CnfService.InstalledVodkaTag(CnfVodkaFolder) is { Length: > 0 } tag ? tag : _config.CnfVodkaTag;

    private static string CnfVodkaRdnaFolder => Path.Combine(Platforms.Current.RunnerLocalAppData, "CNF-Vodka-RDNA");

    private static string CnfGimzzyFolder => Path.Combine(Platforms.Current.RunnerLocalAppData, "CNF-Gimzzy");

    private string CnfFolderFor(CnfRunner runner) => runner switch
    {
        CnfRunner.Community => CnfCommunityFolder,
        CnfRunner.Vodka => CnfVodkaFolder,
        CnfRunner.VodkaRdna => CnfVodkaRdnaFolder,
        CnfRunner.Gimzzy => CnfGimzzyFolder,
        CnfRunner.Bogdy => BogdyPackage.Root,
        CnfRunner.MiniXs => CnfMiniXsFolder,
        CnfRunner.Lmb => CnfLmbFolder,
        _ => CnfOriginalFolder,
    };

    private static string CnfMiniXsFolder => Path.Combine(Platforms.Current.RunnerLocalAppData, "CNF-MiniXS");

    /// <summary>The GitHub API of the shown runner when it is one of the two on GitHub that are not Larpcity.</summary>
    private string CnfGitHubApi => CnfIsLmb ? LmbPackage.Api : CnfIsMiniXs ? MiniXsApi : CnfIsVodkaRdna ? VodkaRdnaApi : VodkaApi;

    /// <summary>The asset a release of the shown runner is installed from: MiniXS.exe, vodka-win64.zip or larp.zip.</summary>
    private string CnfAssetName => CnfIsLmb ? "LarpMoreBetter-X.Y.Z.zip" : CnfIsMiniXs ? CnfService.MiniXsExe : CnfIsVodkaRdna ? CnfService.VodkaRdnaZipName : CnfIsVodka ? CnfService.VodkaZipName : CnfService.ZipName;

    private string CnfAssetUrl(JsonElement release) =>
        CnfIsLmb ? LmbAssetUrl(release) : CnfIsMiniXs ? CnfService.NamedAssetUrl(release, CnfAssetName) : CnfService.AssetUrl(release, CnfAssetName);

    private string CnfPageUrlFor => _cnfCustom is { } customPage ? CustomPageRepoUrl(customPage) : CnfActive switch { CnfRunner.Community => CommunityPageUrl, CnfRunner.Vodka => VodkaPageUrl, CnfRunner.VodkaRdna => VodkaRdnaPageUrl, CnfRunner.Gimzzy => GimzzyPageUrl, CnfRunner.Bogdy => BogdyPackage.PageUrl, CnfRunner.MiniXs => MiniXsPageUrl, CnfRunner.Lmb => LmbPackage.PageUrl, _ => CnfPageUrl };

    /// <summary>The folder of the runner that is shown.</summary>
    private string CnfFolderPath => CnfFolderFor(CnfActive);

    private string CnfRunnerName => _cnfCustom is { } customPage ? customPage.Name : CnfDisplayName(CnfActive);

    /// <summary>The installed tag of the runner that is shown.</summary>
    private string CnfActiveTag
    {
        get => _cnfCustom != null ? "" : CnfActive switch { CnfRunner.Community => _config.CnfCommunityTag, CnfRunner.Vodka => VodkaInstalledTag, CnfRunner.VodkaRdna => _config.CnfVodkaRdnaTag, CnfRunner.Gimzzy => _config.CnfGimzzyTag, CnfRunner.Bogdy => BogdyPackage.InstalledTag ?? "", CnfRunner.MiniXs => _config.CnfMiniXsTag, CnfRunner.Lmb => _config.CnfLmbTag, _ => _config.CnfTag };
        set
        {
            if (_cnfCustom != null) return;   // a custom runner is built from its source, not installed from a release
            switch (CnfActive)
            {
                case CnfRunner.Community: _config.CnfCommunityTag = value; break;
                case CnfRunner.Vodka: _config.CnfVodkaTag = value; break;
                case CnfRunner.VodkaRdna: _config.CnfVodkaRdnaTag = value; break;
                case CnfRunner.Gimzzy: _config.CnfGimzzyTag = value; break;
                case CnfRunner.Bogdy: break;   // the package's installed-version.txt is its tag
                case CnfRunner.MiniXs: _config.CnfMiniXsTag = value; break;
                case CnfRunner.Lmb: _config.CnfLmbTag = value; break;
                default: _config.CnfTag = value; break;
            }
        }
    }

    private string CnfGameDirFile => Path.Combine(CnfFolderPath, "game-dir.txt");

    private string CnfExePath => _cnfCustom is { } customPage ? RunnerService.ExePath(customPage) : CnfIsBogdy ? BogdyPackage.ExePath : CnfIsMiniXs ? Path.Combine(CnfFolderPath, CnfService.MiniXsExe) : CnfIsVodka ? Path.Combine(CnfFolderPath, CnfService.VodkaExe) : Path.Combine(CnfFolderPath, "bin", "larp.exe");

    /// <summary>The runner's exe inside its zip (the shown runner), as <see cref="CnfService.HoldsRunner"/> wants it.</summary>
    private string CnfZipExe => CnfIsVodka ? CnfService.VodkaExe : "bin/larp.exe";

    /// <summary>Installed: the runner is in its folder (also when it was put there by hand), or the launcher installed it.</summary>
    private bool CnfInstalled => _cnfCustom is { } customPage ? RunnerInstalled(customPage) : File.Exists(CnfExePath) || (!string.IsNullOrEmpty(CnfActiveTag) && Directory.Exists(CnfFolderPath));

    /// <summary>
    /// A line for the Larp Based log, from any thread: a build or a game writes its output from a background thread.
    /// Whether the Launch page is shown (where the line is mirrored) is read on the window's thread, as Avalonia
    /// allows; reading it from another thread ended the launcher ("Call from invalid thread").
    /// </summary>
    private void CnfLog(string msg)
    {
        _cnfLogQueue.Enqueue(msg);
        if (Dispatcher.UIThread.CheckAccess()) MirrorCnfLog(msg);
        else Dispatcher.UIThread.Post(() => MirrorCnfLog(msg));
    }

    private void MirrorCnfLog(string msg)
    {
        if (LaunchNavButton?.IsChecked == true)
            _logQueue.Enqueue("[Runner] " + msg);
    }

    /// <summary>
    /// A Larpcity build installed before the page had two runners sits in CNF-Larp, noted as "community vX": it is moved
    /// to CNF-Larp-Community (saves, cache and settings with it) and noted as Larpcity's.
    /// </summary>
    private void MigrateCnfCommunityInstall()
    {
        const string prefix = "community ";
        if (!_config.CnfTag.StartsWith(prefix, StringComparison.Ordinal) || _config.CnfCommunityTag.Length > 0) return;
        try
        {
            if (Directory.Exists(CnfOriginalFolder) && !Directory.Exists(CnfCommunityFolder))
            {
                Directory.Move(CnfOriginalFolder, CnfCommunityFolder);
                CnfLog($"Larpcity {_config.CnfTag[prefix.Length..]} was moved to {Win(CnfCommunityFolder)}, the folder of Larpcity (Community).");
            }
            _config.CnfCommunityTag = _config.CnfTag[prefix.Length..];
            _config.CnfTag = "";
            _configService.Save(_config);
        }
        catch (Exception ex)
        {
            CnfLog("The Larpcity install could not be moved to its own folder: " + ex.Message);
        }
    }

    private void UpdateCnfState()
    {
        if (CnfStatusText == null) return;
        ApplyCnfFavorites();
        var installed = CnfInstalled;
        var tag = CnfActiveTag;
        // A zip from this PC or a folder added by hand is not one of the releases: nothing to compare it with.
        var release = ReleaseTags.CanCompare(tag);
        var hasUpdate = installed && ReleaseTags.IsNewer(tag, _cnfLatestTag);

        if (_cnfNote != null) CnfStatusText.Text = _cnfNote;
        else if (_cnfBusy) CnfStatusText.Text = "Working...";
        else if (CnfOpenIsRunning) CnfStatusText.Text = "Running...";
        else if (!installed) CnfStatusText.Text = "Not installed yet. Click Install.";
        else if (_cnfCustom is { } customPage) CnfStatusText.Text = CustomPageStatus(customPage);
        else if (tag.Length == 0) CnfStatusText.Text = "Installed (manual install).";
        else if (hasUpdate) CnfStatusText.Text = $"Installed: {tag}. Update available: {_cnfLatestTag}.";
        else CnfStatusText.Text = $"Installed: {tag}" + (_cnfLatestTag == null || !release ? "" : " (up to date).");

        // The banner's pill and each row's dot: green installed, amber update or working, pink running, grey not installed.
        var (state, stateBrush) = CnfOpenIsRunning ? ("Running", "AccentBrush")
            : _cnfBusy ? ("Working", "WarningBrush")
            : !installed ? ("Not installed", "MutedBrush")
            : hasUpdate ? ("Update available", "WarningBrush")
            : ("Installed", "OnlineBrush");
        CnfStateText.Text = Localizer.T(state);
        CnfStateDot.Fill = ThemeBrush(stateBrush);
        foreach (var (runner, dot) in new[] { (CnfRunner.Original, CnfCardOriginalDot), (CnfRunner.Community, CnfCardCommunityDot),
                     (CnfRunner.Vodka, CnfCardVodkaDot), (CnfRunner.VodkaRdna, CnfCardVodkaRdnaDot), (CnfRunner.MiniXs, CnfCardMiniXsDot), (CnfRunner.Gimzzy, CnfCardGimzzyDot), (CnfRunner.Bogdy, CnfCardBogdyDot), (CnfRunner.Lmb, CnfCardLmbDot) })
        {
            var on = CnfInstalledFor(runner);
            dot.Fill = ThemeBrush(on ? "OnlineBrush" : "MutedBrush");
            ToolTip.SetTip(dot, Localizer.T(on ? "Installed" : "Not installed"));
        }
        CnfCardSuspectDot.Fill = ThemeBrush(File.Exists(SuspectPackage.ExePath) ? "OnlineBrush" : "MutedBrush");

        var idle = !_cnfBusy && !_cnfRunning;
        CnfInstallButton.IsEnabled = idle;
        CnfCheckButton.IsEnabled = idle;
        CnfPlaySButton.IsEnabled = installed && idle;
        CnfPlayXButton.IsEnabled = installed && idle;
        var lmbPresets = CnfIsLmb && LmbPackage.HasLauncher(CnfLmbFolder);
        CnfPlayProButton.IsVisible = CnfActive == CnfRunner.Vodka || lmbPresets;
        CnfPlayProButton.IsEnabled = installed && idle;
        CnfPlayLowSpecButton.IsVisible = CnfPlayHighEndButton.IsVisible = lmbPresets;
        CnfPlayLowSpecButton.IsEnabled = CnfPlayHighEndButton.IsEnabled = installed && idle;
        CnfLmbAddons.IsVisible = lmbPresets;
        if (lmbPresets)
        {
            CnfLmbUltimate.IsChecked = LmbToml.Read(CnfLmbFolder, LmbToml.UltimateEdition);
            CnfLmbViceCity.IsChecked = LmbToml.Read(CnfLmbFolder, LmbToml.ViceCityPack);
        }
        CnfStopButton.IsEnabled = CnfOpenIsRunning;
        CnfOriginalFolderItems.IsVisible = CnfIsOriginal;
        CnfSetDefaultFolderButton.IsVisible = CnfIsOriginal && !string.IsNullOrWhiteSpace(_config.CnfFolder);
        CnfFolderText.Text = Localizer.T("Folder:") + " " + Win(CnfFolderPath);
        // A save profile's data is elsewhere: say where the game settings and saves of the next Play are.
        if (TryCnfGameData(out _) is { FromProfile: true } gameData)
            CnfFolderText.Text += "\n" + Localizer.T("Game data:") + " " + Win(gameData.DataRoot);
        if (CnfView?.CnfOpenFolderButton is { } openFolder)
        {
            openFolder.IsEnabled = Directory.Exists(CnfFolderPath);
            ToolTip.SetTip(openFolder, openFolder.IsEnabled ? CnfFolderPath : Localizer.T("The folder is made when the runner is installed."));
        }
        RefreshCnfExtras();
        RefreshUpdateBadges();
        ApplyPlayLock();
        RenderPortwatchRunnerCards();
    }

    // ---- The runner cards -----------------------------------------------------------------------------------------

    internal void CnfCardOriginal_Click(object? sender, RoutedEventArgs e) => CnfSelectRunner(CnfRunner.Original);

    internal void CnfCardCommunity_Click(object? sender, RoutedEventArgs e) => CnfSelectRunner(CnfRunner.Community);

    internal void CnfCardVodka_Click(object? sender, RoutedEventArgs e) => CnfSelectRunner(CnfRunner.Vodka);

    internal void CnfCardVodkaRdna_Click(object? sender, RoutedEventArgs e) => CnfSelectRunner(CnfRunner.VodkaRdna);

    internal void CnfCardGimzzy_Click(object? sender, RoutedEventArgs e) => CnfSelectRunner(CnfRunner.Gimzzy);

    internal void CnfCardBogdy_Click(object? sender, RoutedEventArgs e) => CnfSelectRunner(CnfRunner.Bogdy);

    internal void CnfCardMiniXs_Click(object? sender, RoutedEventArgs e) => CnfSelectRunner(CnfRunner.MiniXs);

    internal void CnfCardLmb_Click(object? sender, RoutedEventArgs e) => CnfSelectRunner(CnfRunner.Lmb);

    private string CnfReleaseKeyActive => CnfActive switch { CnfRunner.Community => CnfCommunityReleaseKey, CnfRunner.Vodka => CnfVodkaReleaseKey, CnfRunner.VodkaRdna => CnfVodkaRdnaReleaseKey, CnfRunner.Gimzzy => CnfGimzzyReleaseKey, CnfRunner.Bogdy => CnfBogdyReleaseKey, CnfRunner.MiniXs => CnfMiniXsReleaseKey, CnfRunner.Lmb => CnfLmbReleaseKey, _ => CnfReleaseKey };

    /// <summary>Shows the runner picked in Larp Based's list beside it.</summary>
    private async void CnfSelectRunner(CnfRunner runner)
    {
        // While a game runs the other runners can be looked at (only Play stays locked); not while an install works.
        if (_cnfBusy)
        {
            await LocBox.Show("Wait until CNF has finished.", "CNF", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        _cnfExpanded = true;
        _suspectShown = false;
        var fromCustom = _cnfCustom != null;
        _cnfCustom = null;
        if (CnfActive != runner || fromCustom)
        {
            CnfToolDetailPanel.IsVisible = false;
            _cnfNote = null;
            _cnfLatestTag = null;
            _cnfLatestUrl = null;
            _cnfLatestUpdateUrl = null;
        }
        CnfActive = runner;
        // What the update watch found already is shown at once (Install last looks up the download itself).
        _cnfLatestTag ??= _latestRelease.GetValueOrDefault(CnfReleaseKeyActive);
        ShowCnfRunner();
    }

    /// <summary>Shows the open runner: its row marked in the list, its banner, and the text that belongs to it.</summary>
    private void ShowCnfRunner()
    {
        if (CnfDetailPanel == null) return;
        CnfDetailPanel.IsVisible = true;
        ApplyLarpBasedArt();
        ShowLarpHeroPortrait();
        CnfCardOriginal.Classes.Set("Open", CnfIsOriginal);
        CnfCardCommunity.Classes.Set("Open", CnfIsCommunity);
        CnfCardVodka.Classes.Set("Open", CnfActive == CnfRunner.Vodka && _cnfCustom == null);
        CnfCardVodkaRdna.Classes.Set("Open", CnfIsVodkaRdna && _cnfCustom == null);
        CnfCardGimzzy.Classes.Set("Open", CnfIsGimzzy);
        CnfCardBogdy.Classes.Set("Open", CnfIsBogdy);
        CnfCardMiniXs.Classes.Set("Open", CnfIsMiniXs);
        CnfCardLmb.Classes.Set("Open", CnfIsLmb);
        ShowSuspectOrRunner();
        CnfTitleText.Text = CnfRunnerName;
        CnfChooseFolderButton.IsVisible = CnfIsOriginal;
        CnfHeaderDescription.Text = _cnfCustom is { } customPage ? CustomPageDescription(customPage) : Localizer.T(CnfActive switch
        {
            CnfRunner.Community => "Install downloads a FULL build from git.larpcity.xyz/larpcity/larp, extracts it and writes game-dir.txt with your Game Folder. Play runs series-s.cmd or series-x.cmd.",
            CnfRunner.Bogdy => "Install downloads the newest VIctory - Bogdy release (git.victorybogdy.com/victory-bogdy/victory-bogdy), checks it against the release's SHA256SUMS.txt and unpacks it into VIctoryBogdy beside your other data. Nothing is built. Play starts the package's own linux/play.sh, which runs it under Proton through umu-launcher (umu-run must be installed). Its saves, settings and mods stay when you update.",
            CnfRunner.Gimzzy => "Install downloads the newest GimzzyLarp zip from git.gtahub.st/gimzzy/GimzzyLarp (a larp build with its own fixes), extracts it and writes game-dir.txt with your Game Folder. Play starts bin\\larp.exe with what its launch.ps1 would set: options.ini, bin\\extra-env.txt (else the release's defaults), its keyboard bindings and its DLSS and FSR files.",
            CnfRunner.VodkaRdna => "Install downloads vodka-rdna-win64.zip from git.gtahub.st/github/VGLALALA--vodka-rdna (VODKA for AMD Radeon cards, RDNA 2 and 3), extracts it and writes game-dir.txt with your Game Folder. Play starts vodka.exe. Runtime downloads its replacement shaders, Direct3D 12 and FSR beside it. Use FSR: the DLSS options need an NVIDIA card.",
            CnfRunner.Vodka => "Install downloads vodka-win64.zip from git.gtahub.st/skuza/vodka (NVIDIA RTX only), extracts it and writes game-dir.txt with your Game Folder. Play starts vodka.exe. Its runtimes (Direct3D, DLSS...) are installed by scripts\\get-runtimes.ps1.",
            CnfRunner.MiniXs => "Install downloads MiniXS.exe from github.com/Androtim/MiniXS (NVIDIA and AMD), checks its SHA-256 and writes game-dir.txt with your Game Folder. Play starts MiniXS.exe. Run MiniXS.exe get-d3d12 once for its Direct3D 12 Agility SDK; MiniXS-Launcher also manages its runtimes.",
            CnfRunner.Lmb => "Install downloads a release of github.com/larp-more-better/larp-more-better, checks it against the SHA-256 GitHub gives for it and extracts it. 0.8.0 and later start through larp-launcher.exe under Proton with one of five presets; the game folder is written to lmb.toml, and your in-game (F10) settings are kept until you pick another preset. Older releases run bin/launch.ps1 with PowerShell 7 and umu-run.",
            _ => "Install downloads larp.zip, extracts it and writes game-dir.txt with your Game Folder. Play runs series-s.cmd or series-x.cmd.",
        });
        ToolTip.SetTip(CnfGitHubButton, CnfPageUrlFor);
        UpdateCnfState();
        LoadCnfSettings();
    }

    // ---- Releases -------------------------------------------------------------------------------------------------

    private static async Task<JsonElement> GetJsonAsync(string url)
    {
        using var resp = await SharedHttp.GetAsync(url);
        if (resp.StatusCode is System.Net.HttpStatusCode.Forbidden or System.Net.HttpStatusCode.TooManyRequests
            && resp.Headers.TryGetValues("x-ratelimit-remaining", out var left) && left.FirstOrDefault() == "0")
        {
            var when = "later";
            if (resp.Headers.TryGetValues("x-ratelimit-reset", out var reset) && long.TryParse(reset.FirstOrDefault(), out var epoch))
                when = "after " + DateTimeOffset.FromUnixTimeSeconds(epoch).ToLocalTime().ToString("HH:mm");
            throw new GitHubRateLimitException($"GitHub is limiting requests from your network (rate limit reached). Try again {when}.");
        }
        resp.EnsureSuccessStatusCode();
        using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
        return doc.RootElement.Clone();
    }

    private sealed class GitHubRateLimitException(string message) : InvalidOperationException(message);

    /// <summary>
    /// The Larpcity releases. Larpcity moved from GitHub to its own Forgejo (git.larpcity.xyz), whose release list has
    /// the same shape (tag_name, prerelease, draft, assets with browser_download_url).
    /// </summary>
    private static Task<JsonElement> GetCommunityReleasesAsync() => GetJsonAsync($"{CommunityApi}/releases?limit=30");

    private static Task<JsonElement> GetCnfApiAsync(string path) => GetGiteaAsync(CnfRepo, path);

    /// <summary>A repository on git.gtahub.st (Gitea's API): the original CNF's, or Gimzzy's.</summary>
    private static Task<JsonElement> GetGiteaAsync(string repo, string path) => GetJsonAsync($"{CnfSite}/api/v1/repos/{repo}/{path}");

    /// <summary>
    /// A VODKA release request: git.gtahub.st first, then GitHub when gtahub cannot answer, then VODKA Linux's releases
    /// (<see cref="VodkaLinuxRepo"/>) when neither has VODKA any more. The first error is the one kept when all fail.
    /// <paramref name="giteaPath"/> and <paramref name="gitHubPath"/> differ only in the paging query.
    /// </summary>
    private static async Task<JsonElement> GetVodkaAsync(string giteaPath, string gitHubPath)
    {
        try { return await GetMirroredAsync(VodkaRepo, VodkaApi, giteaPath, gitHubPath); }
        catch (Exception first) when (first is System.Net.Http.HttpRequestException or TaskCanceledException or JsonException)
        {
            try { return await GetGiteaAsync(VodkaLinuxRepo, giteaPath); }
            catch (Exception) { throw first; }
        }
    }

    /// <summary>
    /// A VODKA zip is checked against the SHA256SUMS.txt beside it in its release, when the release has one (VODKA
    /// Linux's always does): a zip that does not match is not installed. A release without the file is not checked.
    /// </summary>
    private async Task VodkaCheckDownloadAsync(string url, string zip)
    {
        var slash = url.LastIndexOf('/');
        if (slash < 0) return;
        string sums;
        try { sums = await SharedHttp.GetStringAsync(url[..(slash + 1)] + "SHA256SUMS.txt"); }
        catch (Exception ex) when (ex is System.Net.Http.HttpRequestException or TaskCanceledException)
        {
            CnfLog("This release has no SHA256SUMS.txt, so the download was not checked.");
            return;
        }
        var name = Uri.UnescapeDataString(url[(slash + 1)..]);
        var expected = VodkaShaders.ShaFor(sums.Replace("\r", ""), name)
                       ?? throw new InvalidDataException($"The release's SHA256SUMS.txt does not list {name}. Nothing was installed.");
        await using var stream = File.OpenRead(zip);
        var actual = Convert.ToHexString(await System.Security.Cryptography.SHA256.HashDataAsync(stream)).ToLowerInvariant();
        if (actual != expected) throw new InvalidDataException("The download does not match the SHA-256 in its release's SHA256SUMS.txt. Nothing was installed.");
        CnfLog($"Checked against the release's SHA256SUMS.txt ({name}: {expected}).");
    }

    /// <summary>A Vodka-RDNA release request: its git.gtahub.st mirror first, then GitHub, like <see cref="GetVodkaAsync"/>.</summary>
    private static Task<JsonElement> GetVodkaRdnaAsync(string giteaPath, string gitHubPath) =>
        GetMirroredAsync(VodkaRdnaRepo, VodkaRdnaApi, giteaPath, gitHubPath);

    private static async Task<JsonElement> GetMirroredAsync(string giteaRepo, string gitHubApi, string giteaPath, string gitHubPath)
    {
        try { return await GetGiteaAsync(giteaRepo, giteaPath); }
        catch (Exception first) when (first is System.Net.Http.HttpRequestException or TaskCanceledException or JsonException)
        {
            try { return await GetJsonAsync($"{gitHubApi}/{gitHubPath}"); }
            catch (Exception) { throw first; }
        }
    }

    /// <summary>The shown runner's repository on git.gtahub.st.</summary>
    private string CnfGiteaRepo => CnfIsGimzzy ? GimzzyRepo : CnfRepo;

    /// <summary>The text for a failed release request; a site that cannot be reached gets a plain explanation.</summary>
    private string CnfReadError(string what, Exception ex)
    {
        var network = ex is System.Net.Http.HttpRequestException or TaskCanceledException or System.Net.Sockets.SocketException
                      || ex.InnerException is System.Net.Sockets.SocketException;
        if (!network) return what + ": " + ex.Message;
        if (CnfIsBogdy)
            return "Could not connect to git.victorybogdy.com. The site may be blocked on your network or temporarily unavailable. Check your internet connection, then try again.";
        return CnfIsCommunity || CnfIsMiniXs || CnfIsLmb
            ? "Could not connect to github.com. Check your internet connection, then try again."
            : "Could not connect to git.gtahub.st. The site may be blocked on your network or temporarily unavailable. Check your internet connection (or try a different network), then try again.";
    }

    /// <summary>Finds the newest release of the shown runner and keeps its tag and download.</summary>
    private async Task<bool> CnfFetchLatestAsync()
    {
        try
        {
            if (CnfIsBogdy)
            {
                var newest = BogdyPackage.Parse(await GetJsonAsync(BogdyPackage.ReleasesApi)).FirstOrDefault(r => !r.Prerelease)
                             ?? throw new InvalidOperationException("no v release has a zip.");
                _cnfLatestTag = newest.Tag;
                _cnfLatestUrl = newest.Parts[0].Url;
                _cnfLatestUpdateUrl = null;
                NoteLatestRelease(CnfBogdyReleaseKey, newest.Tag);
                return true;
            }
            if (CnfIsCommunity)
            {
                var build = CnfService.PickCommunityLatest(await GetCommunityReleasesAsync(), linux: !OperatingSystem.IsWindows())
                            ?? throw new InvalidOperationException("no release has a FULL build.");
                _cnfLatestTag = build.Tag;
                _cnfLatestUrl = build.Url;
                _cnfLatestUpdateUrl = build.UpdateUrl;
                _cnfLatestPlatform = build.Platform;
                NoteLatestRelease(CnfCommunityReleaseKey, build.Tag);
                return true;
            }
            var onGitHub = CnfIsMiniXs || CnfIsLmb;
            var release = CnfActive == CnfRunner.Vodka ? await GetVodkaAsync("releases/latest", "releases/latest")
                : CnfIsVodkaRdna ? await GetVodkaRdnaAsync("releases/latest", "releases/latest")
                : onGitHub ? await GetJsonAsync($"{CnfGitHubApi}/releases/latest") : await GetGiteaAsync(CnfGiteaRepo, "releases/latest");
            var tag = JsonText(release, "tag_name");
            var url = CnfAssetUrl(release);
            if (tag.Length == 0 || url.Length == 0) throw new InvalidOperationException($"the newest release has no {CnfAssetName}.");
            _cnfLatestTag = tag;
            _cnfLatestUrl = url;
            _cnfLatestUpdateUrl = null;
            NoteLatestRelease(CnfReleaseKeyActive, tag);
            return true;
        }
        catch (Exception ex)
        {
            _cnfLatestTag = null;
            _cnfLatestUrl = null;
            _cnfLatestUpdateUrl = null;
            _cnfNote = CnfReadError("Could not read the CNF release page", ex);
            return false;
        }
    }

    internal async void CnfCheck_Click(object? sender, RoutedEventArgs e)
    {
        if (_cnfBusy || _cnfRunning) return;
        if (_cnfCustom is { } customPage) { await CustomPageCheckAsync(customPage); return; }
        _cnfBusy = true;
        _cnfNote = "Checking for updates...";
        UpdateCnfState();
        try
        {
            if (await CnfFetchLatestAsync())
                _cnfNote = string.IsNullOrEmpty(CnfActiveTag) ? $"Latest release: {_cnfLatestTag}. Click Install to download it."
                    : !ReleaseTags.IsNewer(CnfActiveTag, _cnfLatestTag) ? $"Up to date ({CnfActiveTag})."
                    : $"A new release is available ({CnfActiveTag} -> {_cnfLatestTag}). Click Install to update.";
        }
        finally
        {
            _cnfBusy = false;
            UpdateCnfState();
        }
    }

    internal void CnfGitHub_Click(object? sender, RoutedEventArgs e) => Platforms.Current.OpenUrl(CnfPageUrlFor);

    /// <summary>Opens the runner's folder (its exe and files) in the file manager; on Linux that is inside the Wine prefix.</summary>
    internal void CnfOpenFolder_Click()
    {
        if (Directory.Exists(CnfFolderPath)) OpenFolder(CnfFolderPath);
    }

    internal async void CnfInstall_Click(object? sender, RoutedEventArgs e)
    {
        if (_cnfCustom is { } customPage) { await CustomPageInstallAsync(customPage); return; }
        CnfInstallMenu.IsOpen = true;
    }

    internal async void CnfInstallLast_Click(object? sender, RoutedEventArgs e)
    {
        CnfInstallMenu.IsOpen = false;
        await CnfInstallLastAsync();
    }

    private async Task CnfInstallLastAsync()
    {
        if (_cnfBusy || _cnfRunning) return;
        if (_cnfLatestTag == null || _cnfLatestUrl == null)
        {
            _cnfBusy = true;
            _cnfNote = "Checking for updates...";
            UpdateCnfState();
            var found = await CnfFetchLatestAsync();
            _cnfBusy = false;
            if (!found)
            {
                UpdateCnfState();
                if (CnfIsOriginal) await CnfOfferCommunityAsync();
                return;
            }
        }
        // An installed Larpcity build of the same platform takes the small UPDATE zip (about 17 MB instead of 127 MB). A
        // first install, another build, or a folder that misses the files the update does not carry, takes the FULL zip,
        // and so does an update that failed. Install old takes the zip that was picked.
        var tag = _cnfLatestTag!;
        var fullUrl = _cnfLatestUrl!;
        if (CnfIsCommunity && _cnfLatestUpdateUrl is { } updateUrl && CnfService.CommunityCanUpdate(CnfFolderPath, _cnfLatestPlatform))
        {
            CnfLog($"Updating to {tag} with the UPDATE zip. The files it does not carry are kept.");
            if (await CnfInstallAsync(tag, updateUrl)) return;
            if (_cnfBusy || _cnfRunning) return;
            CnfLog($"The UPDATE zip could not be installed ({_cnfNote}). Installing the FULL zip instead.");
        }
        await CnfInstallAsync(tag, fullUrl);
    }

    /// <summary>Install old: lists the releases (Larpcity: each build of a release) and installs the one picked.</summary>
    internal async void CnfInstallOld_Click(object? sender, RoutedEventArgs e)
    {
        if (_cnfCustom is { } customShown)
        {
            await LocBox.Show($"{customShown.Name} is built from its source: Install builds its newest commit.", customShown.Name, MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        CnfInstallMenu.IsOpen = false;
        if (_cnfBusy || _cnfRunning) return;
        _cnfBusy = true;
        _cnfNote = "Loading releases...";
        UpdateCnfState();
        var list = new List<CnfBuild>();
        try
        {
            if (CnfIsBogdy)
                list.AddRange(BogdyPackage.Parse(await GetJsonAsync(BogdyPackage.ReleasesApi)).Select(r => new CnfBuild(r.Tag, r.Tag, r.Parts[0].Url, r.Prerelease)));
            var releases = CnfIsBogdy ? default : CnfIsCommunity
                ? await GetCommunityReleasesAsync()
                : CnfActive == CnfRunner.Vodka ? await GetVodkaAsync("releases?limit=30", "releases?per_page=30")
                : CnfIsVodkaRdna ? await GetVodkaRdnaAsync("releases?limit=30", "releases?per_page=30")
                : CnfIsMiniXs || CnfIsLmb ? await GetJsonAsync($"{CnfGitHubApi}/releases?per_page=30")
                : await GetGiteaAsync(CnfGiteaRepo, "releases?limit=30");
            if (releases.ValueKind == JsonValueKind.Array)
                foreach (var release in releases.EnumerateArray())
                {
                    if (CnfIsCommunity)
                    {
                        list.AddRange(CnfService.CommunityBuilds(release));
                        continue;
                    }
                    var tag = JsonText(release, "tag_name");
                    var url = CnfAssetUrl(release);
                    if (tag.Length == 0 || url.Length == 0 || ((CnfIsVodka || CnfIsMiniXs || CnfIsLmb) && release.TryGetProperty("draft", out var d) && d.ValueKind == JsonValueKind.True)) continue;
                    var pre = release.TryGetProperty("prerelease", out var p) && p.ValueKind == JsonValueKind.True;
                    list.Add(new CnfBuild(tag, tag, url, pre));
                }
            _cnfNote = null;
        }
        catch (Exception ex)
        {
            _cnfNote = CnfReadError("Could not load the CNF releases", ex);
        }
        finally
        {
            _cnfBusy = false;
            UpdateCnfState();
        }
        if (list.Count == 0)
        {
            if (_cnfNote == null) await LocBox.Show(CnfIsVodka || CnfIsMiniXs || CnfIsLmb ? $"No releases with a {CnfAssetName} were found." : "No releases with a larp.zip were found.", "CNF", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var win = NewDialog("Install an older version", 520, 560);
        var stack = new StackPanel();
        if (list.Any(b => b.Update))
            stack.Children.Add(Txt(Localizer.T("Only Install \"Update\" if you have a full build!"), 13, "#FACC15"));
        foreach (var build in list)
        {
            // The installed mark goes on the FULL build of the installed tag only (Windows, else the only one there is).
            var installed = string.Equals(build.Tag, CnfActiveTag, StringComparison.OrdinalIgnoreCase) && !build.Update
                            && (build.Platform is "" or "Windows" || !list.Any(b => b.Tag == build.Tag && b.Platform == "Windows"));
            var button = new Button
            {
                Content = build.Label + (build.Prerelease ? "  " + Localizer.T("(experimental)") : "") + (installed ? "  " + Localizer.T("(installed)") : ""),
                Theme = Dialogs.Theme("SecondaryButton"),
                HorizontalContentAlignment = HorizontalAlignment.Left,
                Padding = new Thickness(14, 8, 14, 8),
                Margin = new Thickness(0, 0, 0, 6)
            };
            button.Click += async (_, _) =>
            {
                if (build.Update && !CnfService.CommunityCanUpdate(CnfFolderPath, build.Platform))
                {
                    var go = await LocBox.Show(win,
                        $"The CNF folder does not hold a full {build.Platform} build of Larpcity, so this UPDATE zip may leave it unable to start. Install the FULL zip first.\n\nInstall the UPDATE zip anyway?",
                        "CNF", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                    if (go != MessageBoxResult.Yes) return;
                }
                win.Close();
                await CnfInstallAsync(build.Tag, build.Url);
            };
            stack.Children.Add(button);
        }
        var scroll = new ScrollViewer { Content = stack, Height = 410, VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto };
        var close = new Button { Content = "Close", Theme = Dialogs.Theme("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        win.Content = DialogLayout(new Control[] { Txt(Localizer.T("Choose a CNF release to download:"), 14, "#F8FAFC"), scroll }, close);
        await Dialogs.ShowAsync(win, this);
    }

    // ---- Install --------------------------------------------------------------------------------------------------

    /// <summary>
    /// Downloads a file into a new folder only this user can open (the temp folder is shared on Linux). A download that
    /// is cut off or times out is tried again (<see cref="ReleaseDownload.DownloadAsync"/>).
    /// </summary>
    private static async Task<string> CnfDownloadAsync(string url, string fileName, Action<string>? progress = null)
    {
        var folder = Directory.CreateTempSubdirectory("AmericasLauncher-cnf-").FullName;
        var path = Path.Combine(folder, fileName);
        try
        {
            // upstream v3.4.8: percentage, downloaded and total size and the speed, twice a second at most.
            var shown = progress == null ? null
                : new DownloadProgress(text => progress(Localizer.RightToLeft ? DownloadProgress.KeepLeftToRight(text) : text));
            await ReleaseDownload.DownloadAsync(SharedHttp, url, path, shown == null ? null : shown.Report);
            return path;
        }
        catch
        {
            CnfDeleteDownload(path);
            throw;
        }
    }

    private static void CnfDeleteDownload(string? path)
    {
        try { if (path != null) Directory.Delete(Path.GetDirectoryName(path)!, recursive: true); } catch { /* temp folder */ }
    }

    private async Task<bool> CnfHasGameFolderAsync()
    {
        if (!string.IsNullOrWhiteSpace(_config.GameFolder) && Directory.Exists(_config.GameFolder)) return true;
        await LocBox.Show("Set the Game Folder in Settings first. game-dir.txt is written with it.", "CNF", MessageBoxButton.OK, MessageBoxImage.Information);
        return false;
    }

    /// <summary>
    /// Downloads a release of the shown runner, extracts it into its folder and writes game-dir.txt. Returns true once
    /// the files and the tag are in place.
    /// </summary>
    private async Task<bool> CnfInstallAsync(string tag, string url)
    {
        if (_cnfBusy || _cnfRunning) return false;
        if (!await CnfHasGameFolderAsync()) return false;
        if (CnfIsBogdy) return await BogdyInstallAsync(tag);
        var installed = false;

        string? zipPath = null;
        string? unreachable = null;
        var file = CnfIsCommunity || CnfIsVodka || CnfIsMiniXs || CnfIsGimzzy || CnfIsLmb ? Uri.UnescapeDataString(Path.GetFileName(new Uri(url).LocalPath)) : CnfService.ZipName;
        _cnfBusy = true;
        _cnfNote = $"Downloading {file}...";
        UpdateCnfState();
        try
        {
            try
            {
                zipPath = await CnfDownloadAsync(url, "runner.zip", done => { _cnfNote = $"Downloading {file}... {done}"; UpdateCnfState(); });
            }
            catch (Exception ex) when (ex is System.Net.Http.HttpRequestException or TaskCanceledException)
            {
                // The original CNF's release only links to the file; it is kept on another server, which may be gone.
                unreachable = ex.Message;
                throw;
            }
            if (CnfIsLmb) await LmbCheckDownloadAsync(url, zipPath);
            if (CnfIsVodka) await VodkaCheckDownloadAsync(url, zipPath);
            if (CnfIsVodka && url.Contains("/" + VodkaLinuxRepo + "/", StringComparison.OrdinalIgnoreCase))
                CnfLog("VODKA's own download is gone, so this is VODKA Linux's release of VODKA (git.gtahub.st/" + VodkaLinuxRepo + ").");
            _cnfNote = Localizer.T("Unpacking...");
            UpdateCnfState();
            if (CnfIsMiniXs) await CnfPlaceMiniXsAsync(zipPath, tag, url);
            else await CnfUnpackAsync(zipPath, tag, mustHoldRunner: CnfIsCommunity || CnfIsVodka || CnfIsGimzzy || CnfIsLmb);
            CnfLog($"Installed {CnfRunnerName} {tag} into {Win(CnfFolderPath)}. game-dir.txt: {Win(_config.GameFolder)}");
            if (CnfIsMiniXs) CnfLog("MiniXS needs the Direct3D 12 Agility SDK beside MiniXS.exe: run MiniXS.exe get-d3d12 once (get-dlss and get-fsr fetch the upscaler runtimes), or let MiniXS-Launcher do it. On NVIDIA also run MiniXS.exe nv-profile as administrator.");
            if (CnfIsVodka) CnfLog("VODKA needs its runtimes (Direct3D 12 Agility SDK, DLSS, Streamline, FSR, SDL3) beside vodka.exe. Run scripts\\get-runtimes.ps1 (on Linux inside the Wine prefix), or copy the folders by hand. Only NVIDIA RTX cards are supported.");
            installed = true;
        }
        catch (Exception ex)
        {
            _cnfNote = "Install failed: " + ex.Message;
        }
        finally
        {
            _cnfBusy = false;
            CnfDeleteDownload(zipPath);
            UpdateCnfState();
            LoadCnfSettings();
        }

        if (unreachable == null) return installed;
        CnfLog($"The download of {CnfRunnerName} {tag} failed: {unreachable} ({url})");
        if (CnfIsOriginal) await CnfOfferCommunityAsync();
        return false;
    }

    /// <summary>The original CNF's download is gone: offers Larpcity (Community), a runner that can be downloaded.</summary>
    private async Task CnfOfferCommunityAsync()
    {
        var answer = await LocBox.Show(
            "The download of the original CNF cannot be reached. Larpcity (Community) is the same runner, kept up by the community on GitHub.\n\nInstall Larpcity (Community) instead?",
            "CNF", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (answer != MessageBoxResult.Yes) return;
        _cnfNote = null;
        _cnfLatestTag = null;
        _cnfLatestUrl = null;
        _cnfLatestUpdateUrl = null;
        _cnfExpanded = true;
        CnfActive = CnfRunner.Community;
        ShowCnfRunner();
        await CnfInstallLastAsync();
    }

    /// <summary>
    /// Unpacks a zip of the runner into the shown runner's folder, writes game-dir.txt and notes the tag. Called while
    /// the page is busy; what goes wrong is thrown.
    /// </summary>
    private async Task CnfUnpackAsync(string zipPath, string tag, bool mustHoldRunner)
    {
        var zipExe = CnfZipExe;
        if (mustHoldRunner && !await Task.Run(() => CnfService.HoldsRunner(zipPath, zipExe)))
            throw new InvalidDataException(CnfIsVodka ? "the zip has no vodka.exe in it, so it is not VODKA." : "the zip has no bin\\larp.exe in it, so it is not the CNF runner.");
        _cnfNote = "Unpacking...";
        UpdateCnfState();
        var dir = CnfFolderPath;
        // Unpacked beside the folder first and moved in file by file; an interrupted update is finished here.
        await Task.Run(() => CnfService.InstallZip(zipPath, dir));
        CnfWriteGameDir();
        CnfActiveTag = tag;
        _configService.Save(_config);
        _cnfLatestTag ??= tag;
        _cnfNote = null;
        RefreshCnfPaths();
    }

    /// <summary>
    /// MiniXS is a single exe: it is checked against the MiniXS.exe.sha256 of its release (when the download has one) and
    /// put in the folder under the name MiniXS.exe, beside what is there (D3D12, mods, data). Called while the page is busy.
    /// </summary>
    private async Task CnfPlaceMiniXsAsync(string exePath, string tag, string? url)
    {
        if (url != null)
        {
            _cnfNote = "Checking the download...";
            UpdateCnfState();
            string expected;
            try { expected = CnfService.ParseSha256(await SharedHttp.GetStringAsync(url + ".sha256")); }
            catch (Exception ex) when (ex is System.Net.Http.HttpRequestException or TaskCanceledException) { expected = ""; CnfLog("MiniXS.exe.sha256 could not be read, so the download was not checked: " + ex.Message); }
            if (expected.Length > 0)
            {
                var actual = await Task.Run(() =>
                {
                    using var fs = File.OpenRead(exePath);
                    return Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(fs)).ToLowerInvariant();
                });
                if (actual != expected) throw new InvalidDataException("the SHA-256 of MiniXS.exe does not match the one of its release, so it was not installed.");
                CnfLog($"MiniXS.exe SHA-256 matches its release: {expected}");
            }
        }
        _cnfNote = "Installing...";
        UpdateCnfState();
        var dir = CnfFolderPath;
        await Task.Run(() =>
        {
            Directory.CreateDirectory(dir);
            File.Copy(exePath, Path.Combine(dir, CnfService.MiniXsExe), overwrite: true);
        });
        CnfWriteGameDir();
        CnfActiveTag = tag;
        _configService.Save(_config);
        _cnfLatestTag ??= tag;
        _cnfNote = null;
        RefreshCnfPaths();
    }

    /// <summary>Install ▾ > Install from a zip file: a build of the runner that is on this PC already.</summary>
    internal async void CnfInstallFile_Click(object? sender, RoutedEventArgs e)
    {
        if (_cnfCustom is { } customShown)
        {
            await LocBox.Show($"{customShown.Name} is built from its source: Install builds it, so there is no zip to pick.", customShown.Name, MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        CnfInstallMenu.IsOpen = false;
        if (_cnfBusy || _cnfRunning) return;
        if (!await CnfHasGameFolderAsync()) return;
        var file = CnfIsMiniXs
            ? await Dialogs.PickFileAsync(this, "Choose MiniXS.exe", "MiniXS.exe (*.exe)", ["*.exe", "*.EXE", "*.Exe"])
            : await Dialogs.PickFileAsync(this, "Choose the zip of the CNF runner", "Zip file (*.zip)", ["*.zip", "*.ZIP", "*.Zip"]);
        if (string.IsNullOrWhiteSpace(file) || _cnfBusy || _cnfRunning) return;
        if (CnfIsBogdy)
        {
            await BogdyInstallZipAsync(file);
            return;
        }

        _cnfBusy = true;
        _cnfNote = "Unpacking...";
        UpdateCnfState();
        try
        {
            if (CnfIsMiniXs) await CnfPlaceMiniXsAsync(file, "from " + Path.GetFileName(file), null);
            else await CnfUnpackAsync(file, "from " + Path.GetFileName(file), mustHoldRunner: true);
            CnfLog($"Installed {Win(file)} into {Win(CnfFolderPath)}. game-dir.txt: {Win(_config.GameFolder)}");
        }
        catch (Exception ex)
        {
            _cnfNote = "Install failed: " + ex.Message;
        }
        finally
        {
            _cnfBusy = false;
            UpdateCnfState();
            LoadCnfSettings();
        }
    }

    /// <summary>
    /// game-dir.txt holds the Game Folder path only: the old text is replaced, nothing else is written. The runner is
    /// a Windows program, so the path is the one it sees (Linux: Z:\… or C:\… of the Wine prefix).
    /// </summary>
    private void CnfWriteGameDir()
    {
        // VIctory - Bogdy runs natively through its linux/play.sh, which is given the folder as it is here.
        if (CnfIsBogdy) File.WriteAllText(Path.Combine(BogdyPackage.Root, BogdyPackage.GameFolderFile), _config.GameFolder);
        // Larp More Better's launch.ps1 runs here under PowerShell 7 and reads the folder as it is here (Linux).
        else if (CnfIsLmb && !OperatingSystem.IsWindows())
        {
            File.WriteAllText(CnfGameDirFile, _config.GameFolder);
            // 0.8.0 and later: larp-launcher.exe finds the game through lmb.toml [meta] game_dir, written after each
            // install and before each start, so "Select target executable" no longer appears (upstream v3.5.3).
            if (LmbPackage.HasLauncher(CnfLmbFolder)) LmbToml.WriteGameDir(CnfLmbFolder, Win(_config.GameFolder));
        }
        else File.WriteAllText(CnfGameDirFile, Win(_config.GameFolder));
    }

    // ---- The gear menu --------------------------------------------------------------------------------------------

    internal void CnfGear_Click(object? sender, RoutedEventArgs e) => CnfGearMenu.IsOpen = true;

    private async Task<bool> CnfIdleAsync()
    {
        CnfGearMenu.IsOpen = false;
        if (!_cnfBusy && !_cnfRunning) return true;
        await LocBox.Show("Wait until CNF has finished.", "CNF", MessageBoxButton.OK, MessageBoxImage.Information);
        return false;
    }

    /// <summary>Gear > Change game folder: the picked folder becomes the Game Folder and is written to game-dir.txt.</summary>
    internal async void CnfChangeGameFolder_Click(object? sender, RoutedEventArgs e)
    {
        if (!await CnfIdleAsync()) return;
        var folder = await Dialogs.PickFolderAsync(this, "Choose the game folder", _config.GameFolder);
        if (string.IsNullOrWhiteSpace(folder)) return;

        SetGameFolder(folder);   // a folder above the game's own is replaced by the game's own
        try
        {
            foreach (var runner in new[] { CnfRunner.Original, CnfRunner.Community, CnfRunner.Vodka, CnfRunner.VodkaRdna, CnfRunner.MiniXs, CnfRunner.Gimzzy })
            {
                var dir = CnfFolderFor(runner);
                if (Directory.Exists(dir)) File.WriteAllText(Path.Combine(dir, "game-dir.txt"), Win(_config.GameFolder));
            }
            if (File.Exists(BogdyPackage.ExePath)) File.WriteAllText(Path.Combine(BogdyPackage.Root, BogdyPackage.GameFolderFile), _config.GameFolder);
            if (Directory.Exists(CnfLmbFolder))
                File.WriteAllText(Path.Combine(CnfLmbFolder, "game-dir.txt"), OperatingSystem.IsWindows() ? Win(_config.GameFolder) : _config.GameFolder);
            CnfLog($"Game folder set to {Win(_config.GameFolder)}. game-dir.txt of each installed runner was updated.");
        }
        catch (Exception ex)
        {
            CnfLog("game-dir.txt could not be written: " + ex.Message);
        }
    }

    /// <summary>
    /// Gear > Uninstall this runner: the shown runner's program files go (<see cref="CnfService.Uninstall"/>), its saves,
    /// mods and .ini files stay, and it is no longer noted as installed. Asks first, with what goes and what stays.
    /// </summary>
    internal async void CnfUninstall_Click(object? sender, RoutedEventArgs e)
    {
        if (_cnfCustom is { } customShown)
        {
            await LocBox.Show($"{customShown.Name} is built from its source: remove it on the Runners page. The folder here is shared with its base runner and is kept.", customShown.Name, MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (!await CnfIdleAsync()) return;
        if (CnfIsBogdy)
        {
            await BogdyUninstallAsync();
            return;
        }
        var folder = CnfFolderPath;
        var name = CnfRunnerName;
        // A runner of the player's based on this one (VODKA Linux on VODKA) runs from this folder: it keeps working.
        var forks = _profiles.Where(p => RunnerBase.RunnerOf(p) == CnfActive).Select(p => p.Name).ToList();
        var usedByFork = forks.Count > 0;
        var modFiles = PortwatchInstalls.Load().SelectMany(i => i.Files.Select(f => f.Path)).ToList();
        var entries = CnfService.UninstallEntries(folder, modFiles, usedByFork);
        if (entries.Count == 0 && string.IsNullOrEmpty(CnfActiveTag))
        {
            await LocBox.Show($"{name} is not installed.", "CNF", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var shown = string.Join("\n", entries.Take(12).Select(p => "  " + Path.GetFileName(p) + (Directory.Exists(p) ? "/" : "")));
        if (entries.Count > 12) shown += "\n  ...";
        var forkNote = usedByFork
            ? $"{string.Join(" and ", forks)} {(forks.Count == 1 ? "runs" : "run")} from this folder and keeps working: its runtimes stay too.\n\n"
            : "";
        var answer = await LocBox.Show(
            $"Uninstall {name}? These are removed from {Win(folder)}:\n\n{shown}\n\n{forkNote}" +
            "Your saves and settings (data), mods, VISE, plugins, scripts, key bindings and the mods' settings stay, so installing it again finds them.",
            "Uninstall this runner", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (answer != MessageBoxResult.Yes) return;
        try
        {
            await Task.Run(() => CnfService.Uninstall(folder, modFiles, usedByFork));
            CnfActiveTag = "";
            _configService.Save(_config);
            CnfLog($"{name} uninstalled. Your saves, settings, mods and mod setup are still in {Win(folder)}.");
        }
        catch (Exception ex)
        {
            CnfLog($"{name} could not be uninstalled completely (is the game still running?): {ex.Message}");
            await LocBox.Show($"{name} could not be uninstalled completely: {ex.Message}", "CNF", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            UpdateCnfState();
            RefreshCnfExtras();
            _ = RefreshStorageAsync();
        }
    }

    /// <summary>Remembers the original CNF's folder (the default one is stored as empty) and refreshes what uses it.</summary>
    private void CnfSetFolder(string folder)
    {
        var full = Path.GetFullPath(folder).TrimEnd(Path.DirectorySeparatorChar);
        _config.CnfFolder = string.Equals(full, Path.GetFullPath(CnfDefaultFolder).TrimEnd(Path.DirectorySeparatorChar), StringComparison.Ordinal) ? "" : full;
        _configService.Save(_config);
        RefreshCnfPaths();
        UpdateCnfState();
        LoadCnfSettings();
        _ = RefreshStorageAsync();
    }

    /// <summary>Gear > Check manually added CNF: a CNF-Larp folder the user put in place becomes the original CNF's folder.</summary>
    internal async void CnfCheckFolder_Click(object? sender, RoutedEventArgs e)
    {
        if (!await CnfIdleAsync()) return;
        var folder = await Dialogs.PickFolderAsync(this, "Choose the CNF-Larp folder", Directory.Exists(CnfOriginalFolder) ? CnfOriginalFolder : null);
        if (string.IsNullOrWhiteSpace(folder)) return;
        var looksLikeCnf = File.Exists(Path.Combine(folder, "bin", "larp.exe"))
                           || File.Exists(Path.Combine(folder, "series-s.cmd"))
                           || File.Exists(Path.Combine(folder, "series-x.cmd"));
        if (!looksLikeCnf)
        {
            await LocBox.Show("This folder does not look like CNF-Larp. Pick the folder that contains bin\\larp.exe, series-s.cmd or series-x.cmd.",
                "CNF", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        CnfSetFolder(folder);
        if (string.IsNullOrEmpty(_config.CnfTag))
        {
            _config.CnfTag = "manual";
            _configService.Save(_config);
        }
        try
        {
            if (Directory.Exists(_config.GameFolder)) CnfWriteGameDir();
            CnfLog($"Original CNF now uses {Win(CnfOriginalFolder)}." + (Directory.Exists(_config.GameFolder) ? $" game-dir.txt: {Win(_config.GameFolder)}" : ""));
        }
        catch (Exception ex)
        {
            CnfLog("game-dir.txt could not be written: " + ex.Message);
        }
        UpdateCnfState();
    }

    /// <summary>Gear > Set default folder: the original CNF uses %LOCALAPPDATA%\CNF-Larp again. Files are not moved.</summary>
    internal async void CnfSetDefaultFolder_Click(object? sender, RoutedEventArgs e)
    {
        if (!await CnfIdleAsync()) return;
        CnfSetFolder(CnfDefaultFolder);
        CnfLog($"Original CNF uses {Win(CnfDefaultFolder)} again.");
    }

    /// <summary>Gear > Move CNF folder: moves the original CNF's whole folder into another folder, as CNF-Larp.</summary>
    internal async void CnfMoveFolder_Click(object? sender, RoutedEventArgs e)
    {
        if (_cnfCustom is { } customShown)
        {
            await LocBox.Show($"{customShown.Name} is built from its source: its folder here is its base runner's. Move it from that runner's page.", customShown.Name, MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (!await CnfIdleAsync()) return;
        var source = Path.GetFullPath(CnfOriginalFolder).TrimEnd(Path.DirectorySeparatorChar);
        if (!Directory.Exists(source))
        {
            await LocBox.Show("CNF is not installed here, so there is nothing to move.", "CNF", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (await LocBox.Show("The CNF-Larp folder will be moved to a new place. Moving it can break system settings that point to the old folder, for example shortcuts or links. Continue carefully?",
                "CNF", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        var parent = await Dialogs.PickFolderAsync(this, "Choose where to move CNF-Larp", null);
        if (string.IsNullOrWhiteSpace(parent)) return;
        parent = Path.GetFullPath(parent).TrimEnd(Path.DirectorySeparatorChar);
        if (parent == source || parent.StartsWith(source + Path.DirectorySeparatorChar, StringComparison.Ordinal))
        {
            await LocBox.Show("Pick a place outside the CNF-Larp folder.", "CNF", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        var target = Path.Combine(parent, "CNF-Larp");
        if (Directory.Exists(target) || File.Exists(target))
        {
            await LocBox.Show($"A folder named CNF-Larp already exists in {Win(parent)}. Pick another place.", "CNF", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        _cnfBusy = true;
        _cnfNote = Localizer.T("Preparing the move...");
        UpdateCnfState();
        string? error = null;
        string? leftover = null;
        var template = Localizer.T("Moving CNF-Larp: {0}% ({1} of {2})");
        var progress = new Progress<(long Done, long Total)>(p =>
        {
            var pct = p.Total <= 0 ? 100 : (int)Math.Min(100, p.Done * 100 / p.Total);
            _cnfNote = string.Format(template, pct, RunnerService.FormatBytes(p.Done), RunnerService.FormatBytes(p.Total));
            UpdateCnfState();
        });
        try
        {
            leftover = await Task.Run(() => CnfMoveTree(source, target, progress));
        }
        catch (Exception ex)
        {
            error = ex.Message;
        }
        finally
        {
            _cnfBusy = false;
            _cnfNote = null;
        }

        if (error != null)
        {
            UpdateCnfState();
            await LocBox.Show("Could not move CNF-Larp: " + error, "CNF", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }
        // The copy in the new place is complete, so the new place is the original CNF's folder either way.
        CnfSetFolder(target);
        CnfLog($"CNF-Larp was moved to: {Win(target)}");
        if (leftover != null)
            await LocBox.Show("CNF-Larp was copied to " + Win(target) + ", and CNF now uses that folder. " + leftover, "CNF", MessageBoxButton.OK, MessageBoxImage.Warning);
    }

    /// <summary>
    /// Moves a folder: a rename on the same drive, else a copy and then the old folder is deleted. Returns a note when
    /// the copy is complete but the old folder could not be fully deleted; throws (and removes the partial copy) when
    /// the copy failed.
    /// </summary>
    private static string? CnfMoveTree(string source, string target, IProgress<(long Done, long Total)> progress)
    {
        try
        {
            Directory.Move(source, target);
            progress.Report((1, 1));
            return null;
        }
        catch (IOException)
        {
            // The new place is on another drive: copy everything, then delete the old folder.
        }
        var total = RunnerService.GetDirectorySize(source);
        long done = 0;
        try
        {
            foreach (var dir in Directory.EnumerateDirectories(source, "*", SearchOption.AllDirectories))
                Directory.CreateDirectory(Path.Combine(target, Path.GetRelativePath(source, dir)));
            Directory.CreateDirectory(target);
            var buffer = new byte[1 << 20];
            foreach (var file in Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories))
            {
                using var input = File.OpenRead(file);
                using var output = File.Create(Path.Combine(target, Path.GetRelativePath(source, file)));
                int read;
                while ((read = input.Read(buffer, 0, buffer.Length)) > 0)
                {
                    output.Write(buffer, 0, read);
                    done += read;
                    progress.Report((done, total));
                }
            }
        }
        catch
        {
            try { if (Directory.Exists(target)) Directory.Delete(target, recursive: true); } catch { /* best effort */ }
            throw;
        }
        try
        {
            Directory.Delete(source, recursive: true);
            return null;
        }
        catch (Exception ex)
        {
            return $"The old folder could not be fully deleted ({ex.Message}). Delete it by hand.";
        }
    }

    // ---- Play -----------------------------------------------------------------------------------------------------

    internal void CnfPlayS_Click(object? sender, RoutedEventArgs e) => _ = CnfRunAsync(seriesS: true);

    internal void CnfPlayX_Click(object? sender, RoutedEventArgs e) => _ = CnfRunAsync(seriesS: false);

    internal void CnfQuickPlay_Click(object? sender, RoutedEventArgs e)
    {
        var mode = _config.CnfQuickPlayConsoleMode.GetValueOrDefault(CnfRunnerKey, "");
        if (mode == "s") CnfPlayS_Click(sender, e);
        else if (mode == "x") CnfPlayX_Click(sender, e);
        else
        {
            CnfNavButton.IsChecked = true;
            CnfLog($"Choose Series S or Series X for {CnfRunnerName} under Quick Play in runner settings, then use Play.");
        }
    }

    internal void CnfPlayPro_Click(object? sender, RoutedEventArgs e) => _ = CnfRunAsync(seriesS: false, ps5Pro: true);

    /// <summary>Larp More Better 0.8+: the two presets beyond the consoles (upstream v3.5.2).</summary>
    internal void CnfPlayLowSpec_Click(object? sender, RoutedEventArgs e) => _ = CnfRunAsync(seriesS: true, lmbProfile: "Low-Spec 8GB");

    internal void CnfPlayHighEnd_Click(object? sender, RoutedEventArgs e) => _ = CnfRunAsync(seriesS: false, lmbProfile: "High-End PC");

    internal void CnfRunnerSettingsBack_Click(object? sender, RoutedEventArgs e) => LaunchNavButton.IsChecked = true;

    private static readonly IReadOnlyDictionary<string, string> CnfPs5ProSettings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["bvh_quality"] = "ultra", ["rt_directional_shadows"] = "low", ["rt_lod_light_shadows"] = "on",
        ["rt_dynamic_shadows"] = "on", ["global_illumination_quality"] = "high", ["reflection_quality"] = "high",
        ["mirror_quality"] = "high", ["directional_shadow_quality"] = "high", ["local_shadow_quality"] = "high",
        ["shadow_soft_shadows"] = "high", ["directional_screen_space_shadow_quality"] = "2", ["lighting_quality"] = "high",
        ["particle_quality"] = "high", ["subsurface_scatter_quality"] = "high", ["tessellation"] = "high",
        ["texture_quality"] = "high", ["volumetrics_quality"] = "medium", ["water_quality"] = "high",
        ["async_compute_enabled"] = "on", ["damage_models_enabled"] = "on", ["decal_quality"] = "high",
        ["decoration_resolution_shift"] = "0", ["deepsurface_quality"] = "high", ["fur_display_quality"] = "high",
        ["hair_gpu_memory_budget"] = "high", ["hair_simulation_quality"] = "high", ["texture_streaming_quality"] = "medium",
        ["ped_max_texture_quality"] = "high", ["ped_prop_max_texture_quality"] = "high", ["pom_quality"] = "high",
        ["shadow_alpha_shadow_quality"] = "high", ["shadow_alpha_tinted_shadows"] = "on", ["shadow_grass_shadows"] = "high",
        ["shadow_long_shadows"] = "on", ["shadow_particle_shadows"] = "on", ["tree_tessellation_enabled"] = "off",
        ["vehicle_max_texture_quality"] = "ultra", ["vehicle_hd_count"] = "2", ["volumetrics_lighting_quality"] = "medium",
        ["volumetrics_raymarch_resolution_unclamped"] = "on", ["water_lighting_quality"] = "high",
        ["water_simulation_quality"] = "high", ["water_surface_wave_sim_quality"] = "high",
        ["weapon_max_texture_quality"] = "medium", ["map_msaa"] = "on", ["vrs_enabled"] = "on",
        ["timecycle_quality"] = "medium"
    };

    private void CnfSetVodkaPs5Pro(bool enabled)
    {
        var settings = RunnerGameData.ExistingSettingsFile(CnfGameData.DataRoot);
        if (settings == null)
        {
            CnfLog("VODKA has no data/settings.ini yet; start it once to create game settings before applying the PS5 Pro preset.");
            return;
        }
        var text = File.ReadAllText(settings);
        var values = CnfService.ParseIniValues(text);
        foreach (var (key, proValue) in CnfPs5ProSettings)
        {
            if (enabled) text = CnfService.SetIniValue(text, "Graphics", key, proValue);
            else if (values.TryGetValue(key, out var current) && string.Equals(current, proValue, StringComparison.OrdinalIgnoreCase))
                text = CnfService.SetIniValue(text, "Graphics", key, "default");
        }
        var temp = settings + ".tmp";
        File.WriteAllText(temp, text);
        File.Move(temp, settings, overwrite: true);
    }

    /// <summary>The script of the runner's folder under the name it has there (the zips are made for Windows, where case does not matter).</summary>
    private string? CnfScriptName(string script)
    {
        if (!Directory.Exists(CnfFolderPath)) return null;
        return Directory.EnumerateFiles(CnfFolderPath).Select(Path.GetFileName)
            .FirstOrDefault(n => string.Equals(n, script, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>The game's exe: the one of Settings, else game_scarlett_master.exe of the Game Folder. Null when neither is there.</summary>
    private string? CnfGameExe()
    {
        if (File.Exists(_config.GameExe)) return _config.GameExe;
        if (string.IsNullOrWhiteSpace(_config.GameFolder)) return null;
        var exe = Path.Combine(_config.GameFolder, "game_scarlett_master.exe");
        return File.Exists(exe) ? exe : null;
    }

    /// <summary>
    /// Starts the game. Windows runs series-s.cmd / series-x.cmd of the runner's folder. They hand on to PowerShell
    /// (bin\launch.ps1), which Proton does not have: Linux starts bin\larp.exe itself, with what the script would
    /// start it with (see <see cref="CnfService.PlanStart"/>). The output goes to the log below.
    /// </summary>
    private async Task CnfRunAsync(bool seriesS, bool ps5Pro = false, string? lmbProfile = null)
    {
        if (!CnfInstalled || _cnfRunning || _cnfBusy) return;
        string? saveDataRoot;
        // The same data the page's Game settings edit (CnfGameData): a selected profile is passed as LARP_DATA_DIR.
        try { saveDataRoot = CnfGameData is { FromProfile: true } data ? data.DataRoot : null; }
        catch (Exception ex) when (ex is InvalidDataException or IOException) { CnfLog("ERROR: " + ex.Message); return; }
        if (ps5Pro && CnfActive != CnfRunner.Vodka && !CnfIsLmb) return;
        if (CnfActive == CnfRunner.Vodka)
        {
            var enablePro = ps5Pro;
            if (enablePro || _config.CnfVodkaConsoleMode == "pro")
                CnfSetVodkaPs5Pro(enablePro);
            _config.CnfVodkaConsoleMode = enablePro ? "pro" : seriesS ? "s" : "x";
            _configService.Save(_config);
        }
        if (CnfIsBogdy)
        {
            await BogdyRunAsync(seriesS);
            return;
        }
        if (CnfIsLmb && !OperatingSystem.IsWindows())
        {
            await LmbRunAsync(seriesS, lmbProfile ?? (ps5Pro ? "PS5 Pro" : null));
            return;
        }
        var vodka = CnfIsVodka;
        var miniXs = CnfIsMiniXs;
        var gimzzy = CnfIsGimzzy;
        // Larpcity's launch.ps1 clears every LARP_* variable, so with Performance choices it is started as on Linux, without the script.
        var direct = vodka || miniXs || gimzzy || !OperatingSystem.IsWindows() || saveDataRoot != null
            || ((CnfIsCommunity || CnfIsOriginal) && (_config.VodkaOptions.GetValueOrDefault(CnfOptionsKey) is { Count: > 0 } || CnfResolution != "default"));
        var exeName = vodka ? CnfService.VodkaExe : miniXs ? CnfService.MiniXsExe : "larp.exe";
        var script = seriesS ? "series-s.cmd" : "series-x.cmd";
        var name = direct ? exeName : CnfScriptName(script);
        if (name == null)
        {
            await LocBox.Show($"{script} is not in the CNF folder. Install CNF again.", "CNF", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (direct && !File.Exists(CnfExePath))
        {
            await LocBox.Show($"{exeName} is not in the {CnfRunnerName} folder. Install it again.", "CNF", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        var gameExe = CnfGameExe();
        if (direct && gameExe == null)
        {
            await LocBox.Show("The game's exe (game_scarlett_master.exe) was not found. Set the Game Folder in Settings first.", "CNF", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        var folder = CnfFolderPath;
        if (CnfIsVodka && CnfUpscalerProblem(folder) is { } upscalerProblem)
        {
            CnfLog("[!] " + upscalerProblem);
            if (await LocBox.Show(upscalerProblem + "\n\nStart VODKA anyway?", "VODKA", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        }
        var cts = new CancellationTokenSource();
        _cnfCts = cts;
        _cnfRunning = true;
        _cnfRunningRunner = CnfActive;
        _cnfRunningCustom = _cnfCustom?.Id;
        var runnerName = CnfRunnerName;
        var runnerTag = CnfActiveTag;
        DiscordRpcService.SetBuild(runnerName);
        var autoStopped = false;
        DateTime? gameStartedUtc = null;   // set once the game's process is started: Stop then still counts as play time
        string runExe = "";
        _cnfNote = null;
        UpdateCnfState();
        try
        {
            if (!await Platforms.Current.PrepareAsync(CnfLog, cts.Token)) return;
            // game-dir.txt is written again, so a Game Folder changed in Settings is the one used.
            if (Directory.Exists(_config.GameFolder)) CnfWriteGameDir();
            // Homestead refuses a game whose path goes through a link, and under Wine every drive but C: is one. With
            // Homestead installed for this Vodka, the game starts from its hard-link copy on C: (GameMirror), the path
            // Homestead's setup recorded, and game-dir.txt names that copy.
            if (vodka && Linux is { } mirrorLinux && gameExe != null && HomesteadPackage.IsInstalledIn(Path.Combine(folder, "mods"))
                && GameMirror.Sync(mirrorLinux.Prefix, _config.GameFolder, CnfLog) is { } mirror)
            {
                gameExe = Path.Combine(mirror, Path.GetRelativePath(_config.GameFolder, gameExe));
                File.WriteAllText(CnfGameDirFile, Win(mirror));
                CnfLog("Homestead is installed: the game starts from its copy on C: (" + Win(mirror) + "), the path Homestead checks.");
            }

            if (direct)
            {
                // larp.exe compiles the shaders that put the picture on screen with d3dcompiler_47: with Wine's own or
                // winetricks' 2013 one they do not compile (vs_5_1) and the game runs behind a black screen.
                if (Linux is { } linux && D3dCompilerService.NeedsInstall(linux.Prefix))
                {
                    CnfLog("d3dcompiler_47.dll in the Wine prefix is missing or too old for CNF: installing Microsoft's current one...");
                    if (!await linux.InstallD3dCompilerAsync(CnfLog, cts.Token))
                        CnfLog("CNF starts anyway, but the screen may stay black.");
                }
                // A custom runner based on VODKA runs from a folder that looks like VODKA's (ForkRunFolder): its own exe
                // and shaders, and links to the rest, so VISE, its plugins and every file Windows wants beside the exe load.
                var runFolder = folder;
                string? forkExe = null;
                if (_cnfCustom is { } fork)
                {
                    runFolder = CustomRunFolder(fork);
                    forkExe = ForkRunFolder.Sync(folder, runFolder, RunnerService.ExePath(fork), CustomShaderFolder(fork), CnfLog);
                }
                var options = Path.Combine(folder, "options.ini");
                // Before the game has made its settings.ini, VODKA gets Streamline as before. Vodka-RDNA runs on AMD cards,
                // where NVIDIA's Streamline has nothing to do: never.
                var rdna = CnfIsVodkaRdna;
                var streamline = !rdna && (!vodka || CnfVodkaIni(folder) is not { } vodkaIni || CnfService.WantsDlssFrameGeneration(vodkaIni));
                if (!streamline && !rdna)
                    CnfLog("DLSS frame generation is off in settings.ini: VODKA starts without Streamline and the MFG Unlocker (under Wine their frame pacer fails at every frame). DLSS upscaling still works; turn frame generation on in Game settings and start again to use it.");
                var start = vodka
                    ? CnfService.PlanVodkaStart(Win(runFolder), Win(gameExe), seriesS, CnfResolution, streamline, watchdogOff: CnfWatchdogOff,
                        options: CnfVodkaChoices, rainFix: !CnfIsVodkaRdna, performance: CnfPerformance?.Options)
                    : miniXs ? CnfService.PlanMiniXsStart(Win(folder), Win(gameExe), seriesS, CnfResolution, watchdogOff: CnfWatchdogOff,
                        choices: _config.VodkaOptions.GetValueOrDefault(CnfOptionsKey), switches: CnfRunnerSwitches)
                    : gimzzy ? GimzzyStart(folder, gameExe, seriesS)
                    : CnfService.PlanStart(File.Exists(options) ? File.ReadAllText(options) : "", Win(folder), Win(gameExe), seriesS, watchdogOff: CnfWatchdogOff,
                        performance: _config.VodkaOptions.GetValueOrDefault(CnfOptionsKey), switches: CnfRunnerSwitches, resolution: CnfResolution);
                var startEnv = new Dictionary<string, string?>(start.Environment);
                if (saveDataRoot != null)
                {
                    Directory.CreateDirectory(saveDataRoot);
                    startEnv["LARP_DATA_DIR"] = Platforms.Current.ToRunnerPath(saveDataRoot);
                }
                Directory.CreateDirectory(Path.Combine(folder, "cache"));
                Directory.CreateDirectory(saveDataRoot ?? Path.Combine(folder, "data"));
                // What launch.ps1 does on Windows: the output is kept in logs\play.log too (written anew at each start),
                // the file larp's bug reports ask for.
                var logs = Path.Combine(runFolder, "logs");
                Directory.CreateDirectory(logs);
                using var playLog = new StreamWriter(Path.Combine(logs, "play.log"), append: false) { AutoFlush = true };
                void PlayLine(string line)
                {
                    CnfLog(line);
                    lock (playLog) playLog.WriteLine(line);
                }
                var exe = forkExe ?? CnfExePath;
                // Frame times for the session (FrameLog): written by the runner itself when it knows LARP_FRAME_LOG
                // (VODKA Linux). Never set for one that does not: there it would change its shader cache's key.
                if (_config.RecordFrames && FrameLog.RunnerWrites(exe) && FrameLog.NewFile() is { } frameFile)
                {
                    startEnv[FrameLog.Variable] = Win(frameFile);
                    PlayLine("frame log: " + Win(frameFile));
                }
                PlayLine($"> {Win(exe)} {start.Arguments}");
                PlayLine($"{runnerName}, game: {Win(gameExe)}, as {(ps5Pro ? "a PS5 Pro" : $"an Xbox Series {(seriesS ? "S" : "X")}")}");
                if (!vodka && !miniXs) PlayLine($"options.ini: {start.FrameRate} frames a second, stream budget {start.StreamBudget}");
                PlayLine($"log:  {Win(Path.Combine(logs, "play.log"))}");
                if (!vodka && !miniXs && !gimzzy && !seriesS && CnfResolution is not ("default" or "ultrawide"))
                    PlayLine($"picture size {CnfResolution} is left out as a Series X: there a custom size stops the game at startup (Larpcity's note); it is used as a Series S");
                if (CnfWatchdogOff) PlayLine("watchdog: off (LARP_TITLE_WATCHDOG=0, chosen in the runner settings): a long stall no longer closes the game");
                if (GraphicsMemory.Note(await GraphicsMemory.TotalMibAsync(cts.Token), CnfVodkaIni(folder),
                        CnfResolution) is { } memoryNote)
                    PlayLine(memoryNote);
                if (vodka && ViseBundle.RepairLoaderFromManifest(folder))
                    PlayLine("VISE's verified xinput1_4.dll was restored from its installer backup; the replaced loader was kept beside it.");
                var psi = Platforms.Current.ExeStartInfo(exe, start.Arguments, runFolder, game: true);
                var startedUtc = DateTime.UtcNow;
                gameStartedUtc = startedUtc;
                runExe = exe;
                var code = await ProcessRunner.RunInteractiveAsync(psi, PlayLine, send => { _cnfSend = send; }, cts.Token, startEnv);
                PlayLine($"{exeName} exited with code {code}.");
                gameStartedUtc = null;
                // Kept as a session too, so its play time shows on Home and on the Sessions page.
                NoteRun(new RunInfo(runnerName, exe, runnerTag, code, startedUtc, DateTime.UtcNow - startedUtc, StoppedByUser: false), CnfLog);
                return;
            }

            // The script prints "exit N" when the game has closed and then waits at a pause. The pause prompt has no line
            // break, so ProcessRunner does not emit it as a line: the "exit N" line is what stops the cmd window.
            void Line(string line)
            {
                CnfLog(line);
                if (autoStopped || !CnfService.IsGameExitLine(line)) return;
                autoStopped = true;
                cts.Cancel();
            }
            CnfLog($"> {name}");
            var cmd = Platforms.Current.ExeStartInfo("cmd.exe", $"/c {name}", folder, game: true);
            var scriptEnv = new Dictionary<string, string?>();
            CnfService.ApplyTitleWatchdog(scriptEnv, CnfWatchdogOff);
            if (CnfWatchdogOff) CnfLog("watchdog: off (LARP_TITLE_WATCHDOG=0, chosen in the runner settings)");
            var result = await ProcessRunner.RunInteractiveAsync(cmd, Line, send => { _cnfSend = send; }, cts.Token, scriptEnv.Count > 0 ? scriptEnv : null);
            CnfLog(autoStopped ? $"{name} closed: the game has exited, so the window was stopped." : $"{name} finished with code {result}.");
        }
        catch (OperationCanceledException)
        {
            if (gameStartedUtc is { } started)
                NoteRun(new RunInfo(runnerName, runExe, runnerTag, null, started, DateTime.UtcNow - started, StoppedByUser: true), CnfLog);
            Platforms.Current.AfterStop(CnfLog);   // Linux: what is left in the Wine prefix
            CnfLog(autoStopped ? $"{name} closed: the game has exited, so the window was stopped." : $"{name} stopped.");
        }
        catch (Exception ex)
        {
            CnfLog("ERROR: " + ex.Message);
        }
        finally
        {
            _cnfSend = null;
            _cnfCts = null;
            cts.Dispose();
            _cnfRunning = false;
            _cnfRunningRunner = null;
            _cnfRunningCustom = null;
            UpdateCnfState();
            DiscordRpcService.ClearBuild();
            SaveBackupAfterGame();
            LoadCnfSettings();   // the game may have changed settings.ini: show what it holds now
            RefreshCnfPaths();
        }
    }

    internal void CnfStop_Click(object? sender, RoutedEventArgs e) => _cnfCts?.Cancel();

    // ---- Save and Mods pages --------------------------------------------------------------------------------------

    /// <summary>A runner's saves folder (data\TITLE_ID\saves), or null until the game has made it.</summary>
    private static string? CnfDefaultSavesIn(string folder) => FindSavesFolderIn(Path.Combine(folder, "data"));

    /// <summary>
    /// The saves folder of the runner whose folder this is, in the data its game reads (<see cref="RunnerGameData"/>).
    /// <paramref name="customRunnerId"/>: a custom runner that runs from this folder (VODKA Linux on CNF-Vodka); its own
    /// save profile is used, not its base runner's.
    /// </summary>
    private string? CnfSavesIn(string folder, string? customRunnerId = null)
    {
        var key = string.Equals(folder, CnfOriginalFolder, StringComparison.OrdinalIgnoreCase) ? "original"
            : string.Equals(folder, CnfCommunityFolder, StringComparison.OrdinalIgnoreCase) ? "community"
            : string.Equals(folder, CnfVodkaFolder, StringComparison.OrdinalIgnoreCase) ? "vodka"
            : string.Equals(folder, CnfVodkaRdnaFolder, StringComparison.OrdinalIgnoreCase) ? "vodka-rdna"
            : string.Equals(folder, CnfGimzzyFolder, StringComparison.OrdinalIgnoreCase) ? "gimzzy"
            : string.Equals(folder, CnfMiniXsFolder, StringComparison.OrdinalIgnoreCase) ? "minixs"
            : string.Equals(folder, CnfLmbFolder, StringComparison.OrdinalIgnoreCase) ? "lmb"
            : string.Equals(folder, BogdyPackage.Root, StringComparison.OrdinalIgnoreCase) ? "victory-bogdy" : null;
        try
        {
            return FindSavesFolderIn(key == null && customRunnerId == null ? Path.Combine(folder, "data")
                : RunnerGameData.Resolve(_config, customRunnerId, key ?? "", folder).DataRoot);
        }
        catch (Exception ex) when (ex is InvalidDataException or IOException) { return null; }
    }

    /// <summary>
    /// Shows each runner's saves and mods folder on the Save and Mods pages. A mods folder is created once its runner is
    /// installed (not before: the runner's folder would then look installed in Storage).
    /// </summary>
    private void RefreshCnfPaths()
    {
        if (CnfSavePathBox == null || CnfModsPathBox == null) return;
        RefreshBogdyMods();
        RefreshRunnerModCards();
        SetCnfSaveBox(CnfSavePathBox, CnfSaveOpenButton, CnfOriginalFolder);
        SetCnfSaveBox(CnfCommunitySavePathBox, CnfCommunitySaveOpenButton, CnfCommunityFolder);
        SetCnfModsBox(CnfModsPathBox, CnfModsOpenButton, CnfOriginalFolder);
        SetCnfModsBox(CnfCommunityModsPathBox, CnfCommunityModsOpenButton, CnfCommunityFolder);
    }

    private void SetCnfSaveBox(TextBox box, Button open, string folder)
    {
        var saves = CnfSavesIn(folder);
        box.Text = saves != null ? Win(saves)
            : Localizer.T("Not found yet. Start CNF once so its data\\TITLE_ID\\saves folder is created, then press Refresh.");
        open.IsEnabled = saves != null;
    }

    private void SetCnfModsBox(TextBox box, Control open, string folder)
    {
        var mods = Path.Combine(folder, "mods");
        box.Text = Win(mods);
        try
        {
            if (Directory.Exists(folder)) Directory.CreateDirectory(mods);
        }
        catch (Exception ex)
        {
            CnfLog("The CNF folders could not be created: " + ex.Message);
        }
        open.IsEnabled = Directory.Exists(mods);
    }

    internal void CnfSaveOpen_Click(object? sender, RoutedEventArgs e)
    {
        if (CnfSavesIn(CnfOriginalFolder) is { } saves) OpenFolder(saves);
    }

    internal void CnfCommunitySaveOpen_Click(object? sender, RoutedEventArgs e)
    {
        if (CnfSavesIn(CnfCommunityFolder) is { } saves) OpenFolder(saves);
    }

    internal void CnfSaveRefresh_Click(object? sender, RoutedEventArgs e) => RefreshCnfPaths();

    internal void CnfModsOpen_Click(object? sender, RoutedEventArgs e) => OpenCnfMods(CnfOriginalFolder);

    internal void CnfCommunityModsOpen_Click(object? sender, RoutedEventArgs e) => OpenCnfMods(CnfCommunityFolder);

    private static void OpenCnfMods(string folder)
    {
        var mods = Path.Combine(folder, "mods");
        if (Directory.Exists(mods)) OpenFolder(mods);
    }

    // ---- Log input ------------------------------------------------------------------------------------------------

    internal void CnfInputBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        SendCnfInput();
    }

    internal void CnfSend_Click(object? sender, RoutedEventArgs e) => SendCnfInput();

    /// <summary>The input line works at any time; it reaches the script only while one is running.</summary>
    private void SendCnfInput()
    {
        var text = CnfInputBox.Text ?? "";
        CnfInputBox.Clear();
        CnfLog($"> {text}");
        if (_cnfSend != null) _cnfSend(text);
        else CnfLog("(No script is running, so nothing received this.)");
    }

    // ---- Settings > Storage & Cache -------------------------------------------------------------------------------

    /// <summary>The cache folders of the runners (each runner's cache folder).</summary>
    private string[] CnfCacheDirs => [Path.Combine(CnfOriginalFolder, "cache"), Path.Combine(CnfCommunityFolder, "cache"), Path.Combine(CnfVodkaFolder, "cache"), Path.Combine(CnfVodkaRdnaFolder, "cache"), Path.Combine(CnfGimzzyFolder, "cache"), Path.Combine(BogdyPackage.Root, "bogdy-cache"), Path.Combine(CnfMiniXsFolder, "cache")];

    internal async void DeleteCnfCache_Click(object? sender, RoutedEventArgs e)
    {
        if (_cnfRunning)
        {
            await LocBox.Show("Wait until CNF has finished.", "CNF", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        try
        {
            var dirs = CnfCacheDirs;
            await Task.Run(() => { foreach (var dir in dirs) RunnerService.DeleteDirectorySafe(dir); });
            await RefreshStorageAsync();
        }
        catch (Exception ex)
        {
            await LocBox.Show("Failed to delete the CNF cache: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
