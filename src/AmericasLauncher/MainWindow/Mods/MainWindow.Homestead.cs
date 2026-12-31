// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using AmericasLauncher.Controls;
using AmericasLauncher.Platform;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Mods > Homestead: the launcher downloads the creator's release for the player (never a copy of its own: the licence
/// allows downloading it from the creator, not passing it on), checks it against SHA256SUMS.txt, unpacks it and opens the
/// creator's own setup app, Homestead.exe, which installs, updates and removes Homestead. On Linux the setup runs through
/// the same Wine prefix as the runners, so it finds them where it looks; it needs Microsoft's WebView2 runtime there,
/// which the launcher offers to install first. The card shows the runners whose mods folder has Homestead (HomesteadStart.dll, or homestead.dll from RC17 on).
/// </summary>
public partial class MainWindow
{
    private const string HomesteadTitle = "Homestead";
    private ModCardHandles? _homestead;
    private bool _homesteadBusy;
    private string? _homesteadLatest;

    private void BuildHomesteadCard()
    {
        // On Linux Homestead is unpacked on the prefix's C: drive: its setup refuses paths through Wine's other drives.
        if (Platforms.Current is LinuxPlatform linux)
        {
            var inPrefix = HomesteadPackage.PrefixRoot(linux.Prefix);
            // Downloads from before (outside the prefix, then C:\AmericasLauncher): same drive, so a rename.
            foreach (var old in new[] { Path.Combine(Paths.Root, "homestead"), Path.Combine(linux.Prefix, "drive_c", "AmericasLauncher", "Homestead") })
                try
                {
                    if (Directory.Exists(old) && !Directory.Exists(inPrefix))
                    {
                        Directory.CreateDirectory(Path.GetDirectoryName(inPrefix)!);
                        Directory.Move(old, inPrefix);
                    }
                }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* it is downloaded again */ }
            HomesteadPackage.Root = inPrefix;
        }
        _homestead = BuildModCard(HomesteadTitle,
            "Buy, furnish and sell 13 homes in single-player free roam (by svnvs). Install downloads the newest release from the creator's page, checks its SHA-256 and opens Homestead's own setup, where you pick the runner and your saves. " +
            "Update does the same with a newer release; Delete opens the setup to remove it (Installation > Uninstall Homestead). On Linux the setup runs in the runners' Wine prefix and needs Microsoft WebView2 there, which Install offers to add.",
            HomesteadPackage.InstallerPageUrl, HomesteadInstallAsync, HomesteadInstallAsync, HomesteadOpenSetupAsync,
            "Release candidate: back up your saves first. Tested by its creator with Vodka 0.7.6/0.7.7, Vodka RDNA 1.4.1 and VIctory Bogdy 2.5.0; in Vodka, turn on Native mods.");
        _modRefreshers.Add(RefreshHomestead);
        RefreshHomestead();
    }

    /// <summary>
    /// The installed runners Homestead supports, each with what its setup calls it: the folder the setup must be given
    /// is the runner's own folder, recognised by the files the creator's guide names.
    /// </summary>
    private List<(ModTarget Target, string Kind)> HomesteadRunners() => ModTargets().Select(t => (t, t.Name switch
    {
        // vodka.exe alone, as Homestead's own installer (discover.rs) recognises Vodka: vodka-launcher.exe was dropped
        // with VODKA's launcher, so a current VODKA folder does not have it.
        "VODKA" or "Vodka-RDNA" when File.Exists(Path.Combine(t.RootDir, "vodka.exe"))
            => t.Name == "VODKA" ? "Vodka" : "Vodka RDNA",
        "Larpcity (Community)" when File.Exists(Path.Combine(t.RootDir, "BUILD.txt")) && File.Exists(Path.Combine(t.RootDir, "bin", "launch.ps1")) => "LarpCity",
        "VIctory - Bogdy" when File.Exists(Path.Combine(t.RootDir, BogdyPackage.Exe)) => "VIctory Bogdy",
        _ => null
    })).Where(x => x.Item2 != null).Select(x => (x.t, x.Item2!))
        // On Linux only Vodka gets the game on C: (GameMirror) that Homestead's setup needs; LarpCity and Bogdy would stop
        // at "Choose a folder without links" (and Bogdy lives outside the prefix, on Z:).
        .Where(x => OperatingSystem.IsWindows() || HomesteadPackage.VodkaSettingsApp(x.Item2) != null).ToList();

    /// <summary>The runners whose mods folder has Homestead's start file.</summary>
    private List<ModTarget> HomesteadInstalled() =>
        ModTargets().Where(t => HomesteadPackage.IsInstalledIn(t.ModsDir)).ToList();

    private void RefreshHomestead()
    {
        if (_homestead == null) return;
        var installed = HomesteadInstalled();
        var downloaded = HomesteadPackage.DownloadedTag;
        _homestead.Install.IsEnabled = !_homesteadBusy;
        _homestead.Update!.IsEnabled = !_homesteadBusy && (installed.Count > 0 || downloaded != null);
        _homestead.Delete.IsEnabled = !_homesteadBusy && HomesteadPackage.DownloadedSetup != null;
        _homestead.Delete.Content = Localizer.T("Open setup");
        _homestead.Runners.Text = installed.Count == 0 ? Localizer.T("Not installed for any runner.")
            : string.Format(Localizer.T("Installed for: {0}"), string.Join(", ", installed.Select(t => t.Name)));
        _homestead.Status.Text = _homesteadBusy ? Localizer.T("Working...")
            : downloaded == null ? ModLatestText(null, _homesteadLatest)
            : string.Format(Localizer.T("Setup downloaded: {0}"), downloaded) + (_homesteadLatest != null && !string.Equals(_homesteadLatest, downloaded, StringComparison.OrdinalIgnoreCase)
                ? "  ·  " + string.Format(Localizer.T("Latest version: {0}"), _homesteadLatest) : "");
        _homestead.Status.IsVisible = _homestead.Status.Text.Length > 0;
    }

    private async Task HomesteadInstallAsync()
    {
        if (_homesteadBusy) return;
        if (ModInstallBusy)
        {
            await LocBox.Show("Wait for the current operation or game to finish.", HomesteadTitle, MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var runners = HomesteadRunners();
        if (runners.Count == 0)
        {
            await LocBox.Show(Localizer.T(OperatingSystem.IsWindows()
                    ? "Homestead runs on Vodka, Vodka RDNA, LarpCity and VIctory - Bogdy. Install one of them first."
                    : "On Linux, Homestead runs on VODKA and Vodka-RDNA. Install one of them from Play > Runners first."),
                HomesteadTitle, MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var choice = await AskModInstallAsync(HomesteadTitle, runners.Select(r => r.Target).ToList(), ask: "Which runner should Homestead be installed for?");
        if (choice is not { } picked) return;
        var target = runners.First(r => r.Target == picked.Target);
        _homesteadBusy = true;
        RefreshHomestead();
        string? setup = null;
        try
        {
            var release = HomesteadPackage.NewestInstaller(await GetJsonAsync(HomesteadPackage.InstallerReleasesApi))
                          ?? throw new InvalidDataException("No Homestead installer release with Homestead.exe and SHA256SUMS.txt was found.");
            _homesteadLatest = release.Tag;
            if (!string.Equals(HomesteadPackage.DownloadedTag, release.Tag, StringComparison.OrdinalIgnoreCase) || HomesteadPackage.DownloadedSetup == null)
            {
                var ask = string.Format(Localizer.T("Download Homestead {0} ({1} MB) from {2}?"), release.Tag, release.Size / (1024 * 1024), HomesteadPackage.InstallerPageUrl)
                    + (release.Prerelease ? "\n\n" + Localizer.T("This is a release candidate. Back up your saves before you play with it.") : "")
                    + "\n\n" + Localizer.T("The launcher checks it against the release's SHA-256 and then opens Homestead's own setup, where you pick the runner and your saves.");
                if (await LocBox.Show(ask, HomesteadTitle, MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
                setup = await HomesteadPackage.DownloadAsync(SharedHttp, release, CnfLog, note => Avalonia.Threading.Dispatcher.UIThread.Post(() =>
                {
                    _homestead!.Status.Text = Localizer.T("Downloading Homestead...") + "  " + note;
                    _homestead.Status.IsVisible = true;
                }));
                CnfLog($"Homestead {release.Tag} downloaded to {Path.GetDirectoryName(setup)}.");
            }
            else setup = HomesteadPackage.DownloadedSetup;
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException
                                      or System.Net.Http.HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
        {
            await LocBox.Show(Localizer.T("Homestead was not downloaded:") + " " + ex.Message, HomesteadTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        finally
        {
            _homesteadBusy = false;
            RefreshHomestead();
        }
        if (setup != null) await HomesteadRunSetupAsync(setup, target);
    }

    private async Task HomesteadOpenSetupAsync()
    {
        if (HomesteadPackage.DownloadedSetup is { } setup) await HomesteadRunSetupAsync(setup);
    }

    /// <summary>
    /// Opens the creator's setup app. On Linux it runs in the runners' Wine prefix with WebView2 there: the prefix's own
    /// install if it has one, else Microsoft's Fixed Version runtime the launcher unpacks into the prefix, which the setup
    /// is pointed at (WEBVIEW2_BROWSER_EXECUTABLE_FOLDER). WebView2 runs in Windows 7 mode there, as winetricks sets it
    /// (Wine bug 58921).
    /// </summary>
    private async Task HomesteadRunSetupAsync(string setup, (ModTarget Target, string Kind)? runner = null)
    {
        if (_homesteadBusy) return;
        if (ModInstallBusy)
        {
            await LocBox.Show("Close the game first: Homestead's setup must not run while the game does.", HomesteadTitle, MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (runner is { } r)
        {
            // The setup cannot be told the folder, so the player gets it ready to paste.
            // The setup searches only where the official launchers install, so it may not list the runner: the folder
            // is copied for the player to paste in its Select Folder window (Wine's, so pasting is the easy way).
            var folder = Win(r.Target.RootDir);
            try { if (Clipboard != null) await Clipboard.SetTextAsync(folder); }
            catch (Exception) { /* no clipboard: the path is shown below */ }
            await LocBox.Show(string.Format(Localizer.T("Homestead's setup opens next. Choose Next and pick {0} if it is listed. If not, choose Browse for a game, click File name in the Select Folder window, paste this folder (it is copied) and choose Open:"), r.Kind)
                + "\n\n" + folder + "\n\n" + Localizer.T("Then choose Install Homestead. Start the game from this launcher afterwards, so it uses the game path Homestead checks."),
                HomesteadTitle, MessageBoxButton.OK, MessageBoxImage.Information);
        }
        _homesteadBusy = true;
        RefreshHomestead();
        var work = Directory.CreateTempSubdirectory("AmericasLauncher-homestead-run-").FullName;
        var opened = false;
        try
        {
            var env = new Dictionary<string, string?>
            {
                // Chromium-based WebView2 is steadier under Wine without its GPU process and sandbox.
                ["WEBVIEW2_ADDITIONAL_BROWSER_ARGUMENTS"] = "--disable-gpu --no-sandbox",
            };
            if (Platforms.Current is LinuxPlatform linux)
            {
                if (!HomesteadPackage.HasWebView2(linux.Prefix))
                {
                    var runtime = HomesteadPackage.FixedRuntimeFolder(linux.Prefix) ?? await HomesteadWebView2Async(linux.Prefix);
                    if (runtime == null) return;
                    env["WEBVIEW2_BROWSER_EXECUTABLE_FOLDER"] = Win(runtime);
                }
                // Vodka's settings for its runners, as Vodka's own launcher writes them: the setup reads them.
                var roaming = Path.Combine(linux.Prefix, "drive_c", "users", "steamuser", "AppData", "Roaming");
                // The game as Homestead must see it: its hard-link copy on C: (GameMirror), as VODKA then starts it.
                var mirror = GameMirror.Sync(linux.Prefix, _config.GameFolder, CnfLog);
                foreach (var (target, kind) in HomesteadRunners().Where(x => HomesteadPackage.VodkaSettingsApp(x.Kind) != null))
                {
                    var gameDirFile = Path.Combine(target.RootDir, "game-dir.txt");
                    var gameDir = mirror != null ? Win(mirror) : File.Exists(gameDirFile) ? File.ReadAllText(gameDirFile).Trim() : Win(_config.GameFolder);
                    try
                    {
                        if (gameDir.Length > 0 && HomesteadPackage.WriteVodkaSettings(roaming, kind, gameDir,
                                Win(Path.Combine(target.RootDir, "vodka.exe")), Win(Path.Combine(target.RootDir, "data"))))
                            CnfLog($"Homestead: wrote {kind}'s launcher settings (game, saves, native mods on) for its setup.");
                        else if (mirror != null && HomesteadPackage.PointVodkaGame(roaming, kind, Win(_config.GameFolder), Win(mirror)))
                            CnfLog($"Homestead: {kind}'s settings now name the game's copy on C: ({Win(mirror)}).");
                    }
                    catch (Exception e) when (e is IOException or UnauthorizedAccessException) { CnfLog($"Homestead: {kind}'s settings not written: {e.Message}"); }
                }
                // WebView2 in Windows 7 mode (Wine bug 58921, as winetricks sets it), then the setup app itself.
                await HomesteadWine7Async(work);
                CnfLog("Opening Homestead's setup: " + setup);
                opened = true;
                await RunModScriptAsync(HomesteadTitle + " setup", new ModScript(setup, [], Path.GetDirectoryName(setup)!, env));
            }
            else
            {
                CnfLog("Opening Homestead's setup: " + setup);
                opened = true;
                await RunModScriptAsync(HomesteadTitle + " setup", new ModScript(setup, [], Path.GetDirectoryName(setup)!, env));
            }
        }
        finally
        {
            try { Directory.Delete(work, recursive: true); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
            _homesteadBusy = false;
            RefreshHomestead();
            RefreshRunnerModCards();
        }
        if (opened && runner is { } done)
        {
            var installed = HomesteadPackage.IsInstalledIn(done.Target.ModsDir);
            await LocBox.Show(installed
                    ? string.Format(Localizer.T("Homestead is installed for {0}. Start the game, pause in free roam and choose Homestead (or press H)."), done.Target.Name)
                    : string.Format(Localizer.T("Homestead's setup closed without installing for {0} (no {1} in its mods folder). Open setup again to finish, or see the setup's Help."), done.Target.Name, HomesteadPackage.ModDll),
                HomesteadTitle, MessageBoxButton.OK, installed ? MessageBoxImage.Information : MessageBoxImage.Warning);
        }
    }

    /// <summary>Sets msedgewebview2.exe to Windows 7 mode in the prefix with Wine's reg (no shell script: its quoting breaks under Wine's cmd).</summary>
    private static async Task HomesteadWine7Async(string workDir)
    {
        try
        {
            var psi = Platforms.Current.ExeStartInfo("reg.exe", @"add HKCU\Software\Wine\AppDefaults\msedgewebview2.exe /v Version /d win7 /f", workDir);
            psi.RedirectStandardOutput = psi.RedirectStandardError = true;
            using var p = System.Diagnostics.Process.Start(psi)!;
            var output = Task.WhenAll(p.StandardOutput.ReadToEndAsync(), p.StandardError.ReadToEndAsync());
            using var limit = new CancellationTokenSource(TimeSpan.FromMinutes(2));
            await p.WaitForExitAsync(limit.Token);
            await output;
        }
        catch (Exception e) when (e is OperationCanceledException or System.ComponentModel.Win32Exception or InvalidOperationException)
        {
            // Not fatal: the setup may still run without it.
        }
    }

    /// <summary>
    /// Offers to put Microsoft's WebView2 Fixed Version runtime into the prefix (downloaded from Microsoft, unpacked with
    /// cabextract or 7z). Returns its msedgewebview2.exe folder, or null.
    /// </summary>
    private Task<string?> HomesteadWebView2Async(string prefix) => WebView2IntoPrefixAsync(prefix, HomesteadTitle,
        Localizer.T("Homestead's setup needs Microsoft WebView2, which the runners' Wine prefix does not have yet. Add it now? The launcher downloads Microsoft's WebView2 runtime (about 450 MB, once) from microsoft.com and unpacks it into the prefix.")
        + "\n\n" + Localizer.T("WebView2 does not always work under Wine. If the setup window stays empty, Homestead cannot be set up on this PC yet."),
        text => Avalonia.Threading.Dispatcher.UIThread.Post(() =>
        {
            _homestead!.Status.Text = text;
            _homestead.Status.IsVisible = true;
        }));

    /// <summary>
    /// Puts Microsoft's WebView2 Fixed Version runtime into the prefix, with progress to <paramref name="note"/>.
    /// When <paramref name="ask"/> is supplied, asks first; custom launcher prerequisites are automatic.
    /// </summary>
    private async Task<string?> WebView2IntoPrefixAsync(string prefix, string title, string? ask, Action<string> note)
    {
        if (ask != null && await LocBox.Show(ask, title, MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return null;
        var work = Directory.CreateTempSubdirectory("AmericasLauncher-webview2-").FullName;
        void Note(string text) => note(text);
        try
        {
            Note(Localizer.T("Finding WebView2..."));
            var page = await SharedHttp.GetStringAsync(HomesteadPackage.WebView2Page);
            var (url, version) = HomesteadPackage.FixedRuntime(page)
                ?? throw new InvalidDataException(Localizer.T("Microsoft's WebView2 page lists no Fixed Version runtime for x64."));
            var cab = Path.Combine(work, $"Microsoft.WebView2.FixedVersionRuntime.{version}.x64.cab");
            CnfLog($"Downloading WebView2 {version} from Microsoft...");
            await ReleaseDownload.DownloadAsync(SharedHttp, url, cab,
                (done, total) => Note(Localizer.T("Downloading WebView2...") + "  " + (total is > 0 ? $"{done * 100 / total}%" : $"{done / 1048576} MB")));
            Note(Localizer.T("Unpacking WebView2..."));
            var folder = await HomesteadPackage.UnpackFixedRuntimeAsync(cab, version, prefix, ModFindTool);
            CnfLog($"WebView2 {version} unpacked into {folder}");
            return folder;
        }
        catch (Exception ex) when (ex is IOException or System.Net.Http.HttpRequestException or TaskCanceledException
                                      or UnauthorizedAccessException or InvalidDataException or InvalidOperationException
                                      or System.ComponentModel.Win32Exception)
        {
            await LocBox.Show(Localizer.T("WebView2 was not added:") + " " + ex.Message, title, MessageBoxButton.OK, MessageBoxImage.Warning);
            return null;
        }
        finally
        {
            try { Directory.Delete(work, recursive: true); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
        }
    }
}
