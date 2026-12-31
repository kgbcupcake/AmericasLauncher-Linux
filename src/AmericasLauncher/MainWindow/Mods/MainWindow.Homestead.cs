// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using AmericasLauncher.Controls;
using AmericasLauncher.Platform;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Mods > Homestead: the launcher downloads the mod's release ZIP from the creator's page (never a copy of its own: the
/// licence allows downloading it from the creator, not passing it on), checks it against the release's SHA256SUMS.txt
/// and every file against the ZIP's own MANIFEST.txt, and puts it into the runner's mods folder as the creator's
/// installer does (Services/HomesteadFiles.cs). No setup window, PowerShell or WebView2 is involved, so it works the
/// same under Wine. Update installs a newer release over it; Delete takes out the files its list names (homes and
/// settings are in the saves and stay). The card shows the runners whose mods folder has Homestead.
/// </summary>
public partial class MainWindow
{
    private const string HomesteadTitle = "Homestead";
    private ModCardHandles? _homestead;
    private bool _homesteadBusy;
    private string? _homesteadLatest;

    private void BuildHomesteadCard()
    {
        _homestead = BuildModCard(HomesteadTitle,
            "Buy, furnish and sell homes in single-player free roam (by svnvs). Install downloads the newest release from the creator's page, checks it against its SHA-256 and every file against Homestead's own list, and puts it into the runner's mods folder, as Homestead's installer does. " +
            "Update installs a newer release over it; Delete takes Homestead's files out again. Your homes and settings are in your saves and stay.",
            HomesteadPackage.PageUrl, HomesteadInstallAsync, HomesteadInstallAsync, HomesteadRemoveAsync,
            "Back up your saves first. In Vodka, turn on Native mods.");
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
        _homestead.Install.IsEnabled = !_homesteadBusy;
        _homestead.Update!.IsEnabled = !_homesteadBusy && installed.Count > 0;
        _homestead.Delete.IsEnabled = !_homesteadBusy && installed.Count > 0;
        _homestead.Runners.Text = installed.Count == 0 ? Localizer.T("Not installed for any runner.")
            : string.Format(Localizer.T("Installed for: {0}"), string.Join(", ", installed.Select(t =>
                HomesteadFiles.InstalledVersion(t.ModsDir) is { } version ? $"{t.Name} ({version})" : t.Name)));
        _homestead.Status.Text = _homesteadBusy ? Localizer.T("Working...") : ModLatestText(null, _homesteadLatest);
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
        void Note(string text) => Avalonia.Threading.Dispatcher.UIThread.Post(() =>
        {
            _homestead!.Status.Text = text;
            _homestead.Status.IsVisible = true;
        });
        var work = Directory.CreateTempSubdirectory("AmericasLauncher-homestead-").FullName;
        try
        {
            var release = HomesteadFiles.NewestMod(await GetJsonAsync(HomesteadPackage.ReleasesApi))
                          ?? throw new InvalidDataException("No Homestead release with its ZIP and SHA256SUMS.txt was found on the creator's page.");
            _homesteadLatest = release.Tag;
            var current = HomesteadFiles.InstalledVersion(target.Target.ModsDir);
            var ask = string.Format(Localizer.T("Install Homestead {0} ({1} MB) from {2} for {3}?"), release.Tag, release.Size / (1024 * 1024), HomesteadPackage.PageUrl, target.Target.Name)
                + (current != null ? "\n\n" + string.Format(Localizer.T("It replaces Homestead {0} there. Your homes and settings are in your saves and stay."), current) : "")
                + (release.Prerelease ? "\n\n" + Localizer.T("This is a release candidate. Back up your saves before you play with it.") : "")
                + "\n\n" + Localizer.T("Close the game first. The launcher checks the download against the release's SHA-256 and every file against Homestead's own list before it changes the mods folder.");
            if (await LocBox.Show(ask, HomesteadTitle, MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
            var zip = await HomesteadFiles.DownloadAsync(SharedHttp, release, work, CnfLog, note => Note(Localizer.T("Downloading Homestead...") + "  " + note));
            var mods = target.Target.ModsDir;
            var version = await Task.Run(() => HomesteadFiles.Install(zip, mods, note => Note(Localizer.T(note))));
            CnfLog($"Homestead {version} installed into {mods}.");
            WriteHomesteadVodkaSettings();
            await LocBox.Show(string.Format(Localizer.T("Homestead {0} is installed for {1}. Start the game, pause in free roam and choose Homestead (or press H)."), version, target.Target.Name),
                HomesteadTitle, MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException or InvalidOperationException
                                      or System.Net.Http.HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
        {
            await LocBox.Show(Localizer.T("Homestead was not installed:") + " " + ex.Message, HomesteadTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        finally
        {
            try { Directory.Delete(work, recursive: true); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
            _homesteadBusy = false;
            RefreshHomestead();
            RefreshRunnerModCards();
        }
    }

    /// <summary>Delete: takes Homestead's listed files, its list and its log out of one runner's mods folder.</summary>
    private async Task HomesteadRemoveAsync()
    {
        if (_homesteadBusy) return;
        if (ModInstallBusy)
        {
            await LocBox.Show("Wait for the current operation or game to finish.", HomesteadTitle, MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var installed = HomesteadInstalled();
        if (installed.Count == 0) return;
        var choice = await AskModInstallAsync("Remove " + HomesteadTitle, installed, ask: "Which runner should Homestead be removed from?");
        if (choice is not { } picked) return;
        if (await LocBox.Show(string.Format(Localizer.T("Remove Homestead from {0}? Its files in the mods folder are deleted. Your homes and settings are in your saves and stay."), picked.Target.Name),
                HomesteadTitle, MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        _homesteadBusy = true;
        RefreshHomestead();
        try
        {
            await Task.Run(() => HomesteadFiles.Remove(picked.Target.ModsDir));
            CnfLog($"Homestead removed from {picked.Target.ModsDir}.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            await LocBox.Show(Localizer.T("Homestead was not removed:") + " " + ex.Message, HomesteadTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        finally
        {
            _homesteadBusy = false;
            RefreshHomestead();
            RefreshRunnerModCards();
        }
    }

    /// <summary>
    /// Linux: the settings Vodka's own launcher would have written for its runners (game, saves, native mods on), which
    /// Homestead reads to find the saves, naming the game's hard-link copy on C: (GameMirror) that Homestead checks.
    /// </summary>
    private void WriteHomesteadVodkaSettings()
    {
        if (Platforms.Current is not LinuxPlatform linux) return;
        var roaming = Path.Combine(linux.Prefix, "drive_c", "users", "steamuser", "AppData", "Roaming");
        var mirror = GameMirror.Sync(linux.Prefix, _config.GameFolder, CnfLog);
        foreach (var (target, kind) in HomesteadRunners().Where(x => HomesteadPackage.VodkaSettingsApp(x.Kind) != null))
        {
            var gameDirFile = Path.Combine(target.RootDir, "game-dir.txt");
            var gameDir = mirror != null ? Win(mirror) : File.Exists(gameDirFile) ? File.ReadAllText(gameDirFile).Trim() : Win(_config.GameFolder);
            try
            {
                if (gameDir.Length > 0 && HomesteadPackage.WriteVodkaSettings(roaming, kind, gameDir,
                        Win(Path.Combine(target.RootDir, "vodka.exe")), Win(Path.Combine(target.RootDir, "data"))))
                    CnfLog($"Homestead: wrote {kind}'s launcher settings (game, saves, native mods on).");
                else if (mirror != null && HomesteadPackage.PointVodkaGame(roaming, kind, Win(_config.GameFolder), Win(mirror)))
                    CnfLog($"Homestead: {kind}'s settings now name the game's copy on C: ({Win(mirror)}).");
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { CnfLog($"Homestead: {kind}'s settings not written: {e.Message}"); }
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
