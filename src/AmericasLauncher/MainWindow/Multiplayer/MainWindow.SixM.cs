// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using AmericasLauncher.Controls;
using AmericasLauncher.Platform;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// The SixM page: SixM (github.com/PlaySixM/launcher) is a multiplayer platform with its own Windows launcher, which signs
/// the player in, prepares a copy of their Larp or VODKA runner and starts the game through it. Install downloads the
/// project's setup from its GitHub release (never a copy of the launcher's own), checks it against the release's .sha256
/// and runs it silently; Open SixM starts the installed SixM.exe, which updates itself. On Linux both run in the
/// runners' Wine prefix, with Microsoft's WebView2 there (SixM's window is one), as Homestead's setup does. The page also
/// lists the folders SixM's settings ask for, as SixM sees them, ready to copy.
/// </summary>
public partial class MainWindow
{
    private const string SixMTitle = "SixM";
    private bool _sixmBusy;
    private string? _sixmLatest;
    private string? _sixmNote;
    private bool _sixmAutoChecked;

    /// <summary>The runners' Wine prefix on Linux; null on Windows (SixM is installed for the Windows user).</summary>
    private static string? SixMPrefix => Platforms.Current is LinuxPlatform linux ? linux.Prefix : null;

    private static string? SixMExe => SixMPackage.InstalledExe(SixMPrefix);

    internal void UpdateSixMPage()
    {
        if (SixMView == null) return;
        ShowRepoLink(SixMRepoLinkText, SixMPackage.Repo, SixMPackage.DefaultRepo);
        var exe = SixMExe;
        var version = exe != null ? SixMPackage.InstalledVersion(exe) : null;
        var running = SixMPackage.RunningUnderWine().Count > 0;
        SixMStateText.Text = Localizer.T(_sixmBusy ? "Working..." : running ? "Running" : exe != null ? "Installed" : "Not installed");
        // Green while the launcher works on SixM and when it is installed; grey when it is not.
        SixMStateDot.Fill = ThemeBrush(_sixmBusy || exe != null ? "OnlineBrush" : "MutedBrush");
        // Under Wine SixM's tray icon (its only way to quit) may not show anywhere: Quit SixM closes it.
        SixMQuitButton.IsVisible = SixMPrefix != null;
        SixMQuitButton.IsEnabled = !_sixmBusy && running;
        SixMOpenButton.IsEnabled = !_sixmBusy && exe != null;
        SixMInstallButton.IsEnabled = SixMCheckButton.IsEnabled = !_sixmBusy;
        SixMInstallButton.Content = Localizer.T(exe != null ? "Reinstall" : "Install SixM");
        SixMFolderButton.IsEnabled = exe != null;
        // Update SixM: shown once SixM is installed; it stands out once a newer release is known.
        var newer = SixMIsNewer(_sixmLatest, version);
        SixMUpdateButton.IsVisible = exe != null;
        SixMUpdateButton.IsEnabled = !_sixmBusy;
        SixMUpdateButton.Content = newer ? string.Format(Localizer.T("Update to {0}"), _sixmLatest) : Localizer.T("Update SixM");
        SixMUpdateButton.Theme = Dialogs.Theme(newer ? "PatriotBlueButton" : "SecondaryButton");
        // The first time the page shows an installed SixM, it looks for a newer release quietly.
        if (exe != null && !_sixmAutoChecked && !_sixmBusy)
        {
            _sixmAutoChecked = true;
            _ = SixMQuietCheckAsync();
        }
        var status = exe == null ? Localizer.T("SixM is not installed yet. Install downloads its setup (about 270 MB) and installs it.")
            : version != null ? string.Format(Localizer.T("Installed: {0}"), version) : Localizer.T("Installed.");
        if (_sixmLatest != null) status += "  ·  " + string.Format(Localizer.T("Latest release: {0}"), _sixmLatest);
        // SixM's launcher drew its WebView2 window with DirectComposition only, which Wine's dcomp.dll does not implement
        // (DCompositionCreateDevice2: 0x80004001). From 0.2.43.1 it falls back to a windowed WebView2 (PlaySixM/launcher#16),
        // which works under Proton; 0.2.43.2 also shows the mouse pointer over it.
        if (SixMPrefix != null)
            status += "\n" + Localizer.T("On Linux SixM needs version 0.2.43.2 or newer (it updates itself when you open it). If its page looks too small or shifted, resize SixM's window.");
        if (!string.IsNullOrEmpty(_sixmNote)) status += "\n" + _sixmNote;
        SixMStatusText.Text = status;
        RefreshSixMFolders();
    }

    /// <summary>
    /// The folders SixM's Settings > Game installation asks for: each installed Larp or VODKA runner (its Host folder,
    /// for Larp the folder above bin\larp.exe) and the game's folder, written as SixM sees them.
    /// </summary>
    private void RefreshSixMFolders()
    {
        SixMFolderList.Children.Clear();
        // SixM's hosts: a Larp runner (bin\larp.exe) or VODKA (vodka.exe); Darner, FoxHound and Bogdy are not.
        var rows = ModTargets().Where(t => t.HasExe && (File.Exists(Path.Combine(t.RootDir, "bin", "larp.exe")) || File.Exists(Path.Combine(t.RootDir, CnfService.VodkaExe))))
            .Select(t => (Localizer.T("Host folder") + ": " + t.Name, t.RootDir)).ToList();
        if (!string.IsNullOrWhiteSpace(_config.GameFolder) && Directory.Exists(_config.GameFolder))
            rows.Add((Localizer.T("Game folder"), _config.GameFolder));
        if (rows.Count == 0)
        {
            SixMFolderList.Children.Add(new TextBlock
            {
                Text = Localizer.T("No runner is installed yet. Install LarpCity or VODKA on the Larp Based page first."),
                FontSize = 12, TextWrapping = TextWrapping.Wrap, Foreground = ThemeBrush("TextDimBrush"),
            });
            return;
        }
        foreach (var (label, folder) in rows)
        {
            var path = Win(folder);
            var copy = new Button { Content = Localizer.T("Copy"), Theme = Dialogs.Theme("SecondaryButton"), Padding = new Avalonia.Thickness(10, 3), VerticalAlignment = VerticalAlignment.Center };
            copy.Click += async (_, _) =>
            {
                try { if (Clipboard != null) await Clipboard.SetTextAsync(path); }
                catch (Exception) { /* no clipboard: the path is shown */ }
            };
            var text = new StackPanel { Margin = new Avalonia.Thickness(0, 0, 10, 0) };
            text.Children.Add(new TextBlock { Text = label, FontSize = 11.5, FontWeight = FontWeight.SemiBold, Foreground = ThemeBrush("TextDimBrush") });
            text.Children.Add(new SelectableTextBlock { Text = path, FontSize = 12, Foreground = ThemeBrush("TextBrush"), TextWrapping = TextWrapping.Wrap });
            var row = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
            Grid.SetColumn(copy, 1);
            row.Children.Add(text);
            row.Children.Add(copy);
            SixMFolderList.Children.Add(row);
        }
    }

    private void SixMNote(string? text)
    {
        _sixmNote = text;
        UpdateSixMPage();
    }

    internal void SixMWebsite_Click(object? sender, RoutedEventArgs e) => Platforms.Current.OpenUrl(SixMPackage.Website);

    internal void SixMGitHub_Click(object? sender, RoutedEventArgs e) => Platforms.Current.OpenUrl(SixMPackage.PageUrl);

    internal void SixMFolder_Click(object? sender, RoutedEventArgs e)
    {
        if (SixMExe is { } exe) OpenFolder(Path.GetDirectoryName(exe)!);
    }

    /// <summary>
    /// The setup to install: the one sixm.win/download links, with the checksum it shows, else the newest GitHub
    /// release's (with its .sha256), or null when neither has one.
    /// </summary>
    private static async Task<SixMPackage.Release?> SixMLatestAsync()
    {
        // sixm.win belongs to the default repository; a repository the player set is asked on GitHub only.
        if (SixMPackage.Repo == SixMPackage.DefaultRepo)
            try
            {
                if (SixMPackage.FromDownloadPage(await NvidiaHttp.GetStringAsync(SixMPackage.DownloadPage)) is { } page) return page;
            }
            catch (Exception e) when (e is System.Net.Http.HttpRequestException or TaskCanceledException) { /* GitHub then */ }
        return SixMPackage.FromLatest(await GetJsonAsync(SixMPackage.ReleasesApi));
    }

    internal async void SixMCheck_Click(object? sender, RoutedEventArgs e)
    {
        if (_sixmBusy) return;
        try
        {
            var release = await SixMLatestAsync();
            _sixmLatest = release?.Tag;
            SixMNote(release == null ? Localizer.T("Neither sixm.win/download nor SixM's GitHub release offers a setup with a checksum.")
                : SixMExe != null ? Localizer.T("SixM updates itself when you open it.") : null);
        }
        catch (Exception ex) when (ex is System.Net.Http.HttpRequestException or TaskCanceledException or InvalidOperationException or System.Text.Json.JsonException)
        {
            SixMNote(Localizer.T("Could not check for updates:") + " " + ex.Message);
        }
    }

    /// <summary>Whether <paramref name="latest"/> is a newer version than <paramref name="installed"/> (tags as "v0.2.45").</summary>
    private static bool SixMIsNewer(string? latest, string? installed)
    {
        static Version? Parse(string? tag) =>
            tag != null && Version.TryParse(Regex.Match(tag, @"\d+(\.\d+){1,3}").Value, out var v) ? v : null;
        return Parse(latest) is { } l && Parse(installed) is { } i && l > i;
    }

    /// <summary>Finds the latest release for the page, without a note when it cannot.</summary>
    private async Task SixMQuietCheckAsync()
    {
        try
        {
            if (await SixMLatestAsync() is { } release)
            {
                _sixmLatest = release.Tag;
                UpdateSixMPage();
            }
        }
        catch (Exception ex) when (ex is System.Net.Http.HttpRequestException or TaskCanceledException or InvalidOperationException or System.Text.Json.JsonException)
        {
            /* offline: Check for updates says why */
        }
    }

    /// <summary>
    /// Update SixM: finds the latest release and, when it is newer than the installed one, installs it over it with the
    /// same checked download as Install (SixM's NSIS setup keeps the player's sign-in and settings). SixM is closed first.
    /// </summary>
    internal async void SixMUpdate_Click(object? sender, RoutedEventArgs e)
    {
        if (_sixmBusy || SixMExe is not { } exe) return;
        var installed = SixMPackage.InstalledVersion(exe);
        SixMPackage.Release? release;
        _sixmBusy = true;
        SixMNote(Localizer.T("Finding SixM's latest release..."));
        try
        {
            release = await SixMLatestAsync();
        }
        catch (Exception ex) when (ex is System.Net.Http.HttpRequestException or TaskCanceledException or InvalidOperationException or System.Text.Json.JsonException)
        {
            _sixmBusy = false;
            SixMNote(Localizer.T("Could not check for updates:") + " " + ex.Message);
            return;
        }
        _sixmBusy = false;
        if (release == null)
        {
            SixMNote(Localizer.T("Neither sixm.win/download nor SixM's GitHub release offers a setup with a checksum."));
            return;
        }
        _sixmLatest = release.Tag;
        if (!SixMIsNewer(release.Tag, installed))
        {
            SixMNote(string.Format(Localizer.T("SixM is up to date ({0})."), installed ?? release.Tag));
            return;
        }
        if (SixMPackage.RunningUnderWine().Count > 0)
        {
            if (await LocBox.Show(Localizer.T("SixM is open. Close it and update now?"), SixMTitle, MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                SixMNote(null);
                return;
            }
            SixMQuit_Click(sender, e);
            for (var i = 0; i < 40 && _sixmBusy; i++) await Task.Delay(250);
        }
        await SixMInstallAsync(release, installed);
    }

    internal async void SixMInstall_Click(object? sender, RoutedEventArgs e) => await SixMInstallAsync(null, null);

    /// <summary>
    /// Downloads and installs SixM: <paramref name="known"/> when Update already found the release (<paramref name="from"/>
    /// is then the installed version), else the latest one.
    /// </summary>
    private async Task SixMInstallAsync(SixMPackage.Release? known, string? from)
    {
        if (_sixmBusy) return;
        if (ModInstallBusy)
        {
            await LocBox.Show("Wait for the current operation or game to finish.", SixMTitle, MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        _sixmBusy = true;
        SixMNote(Localizer.T("Finding SixM's latest release..."));
        string? setup = null;
        try
        {
            var release = known ?? await SixMLatestAsync()
                          ?? throw new InvalidDataException(Localizer.T("Neither sixm.win/download nor SixM's GitHub release offers a setup with a checksum."));
            _sixmLatest = release.Tag;
            var ask = (from != null
                    ? string.Format(Localizer.T("Update SixM from {0} to {1}? The setup (about 270 MB) comes from {2}."), from, release.Tag, release.Source)
                    : string.Format(Localizer.T("Download SixM {0} (about 270 MB) from {1} and install it?"), release.Tag, release.Source))
                + "\n\n" + Localizer.T("SixM is alpha software by its own creators. Its setup is not signed; the launcher checks it against the SHA-256 SixM publishes for it before running it.")
                + (SixMPrefix != null ? "\n\n" + Localizer.T("It is installed in the runners' Wine prefix, so it finds them there. SixM's window needs Microsoft WebView2, which the launcher offers to add.") : "");
            if (await LocBox.Show(ask, SixMTitle, MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                SixMNote(null);
                return;
            }
            setup = await SixMPackage.DownloadAsync(NvidiaHttp, release, CnfLog, note => Avalonia.Threading.Dispatcher.UIThread.Post(() =>
                SixMNote(Localizer.T("Downloading SixM...") + "  " + note)));
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException or InvalidOperationException
                                      or System.Net.Http.HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
        {
            _sixmBusy = false;
            SixMNote(null);
            await LocBox.Show(Localizer.T("SixM was not downloaded:") + " " + ex.Message, SixMTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            var env = await SixMEnvironmentAsync();
            if (env == null) return;
            SixMNote(Localizer.T("Installing SixM..."));
            CnfLog("Running SixM's setup: " + setup);
            // /S: NSIS's silent install, to %LOCALAPPDATA%\Programs\SixM (or where it was installed before).
            var code = await RunModScriptAsync("SixM setup", new ModScript(setup, ["/S"], Path.GetDirectoryName(setup)!, env));
            if (SixMExe != null && code == 0)
            {
                SixMPackage.DeleteDownloads();
                SixMNote(null);
                if (await LocBox.Show(Localizer.T("SixM is installed. Open it now?"), SixMTitle, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    _sixmBusy = false;
                    await SixMOpenAsync();
                }
            }
            else
            {
                SixMNote(null);
                await LocBox.Show(code == 0
                        ? Localizer.T("SixM's setup finished, but SixM.exe was not found in AppData\\Local\\Programs\\SixM Launcher. Open its folder from the setup's log, or reinstall.")
                        : string.Format(Localizer.T("SixM's setup did not finish (exit code {0}). Its window shows why; it also writes %TEMP%\\SixM-setup.log in the prefix."), code),
                    SixMTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        finally
        {
            _sixmBusy = false;
            UpdateSixMPage();
        }
    }

    internal async void SixMOpen_Click(object? sender, RoutedEventArgs e) => await SixMOpenAsync();

    /// <summary>
    /// Closes SixM under Wine (its launcher, update agent and client; WebView2 ends with them) and removes its
    /// start-with-Windows entry, which Wine would otherwise run with every program in the prefix.
    /// </summary>
    internal async void SixMQuit_Click(object? sender, RoutedEventArgs e)
    {
        if (_sixmBusy) return;
        _sixmBusy = true;
        UpdateSixMPage();
        try
        {
            var ids = SixMPackage.RunningUnderWine();
            foreach (var id in ids) TryKill(id, entireTree: false);
            for (var i = 0; i < 20 && SixMPackage.RunningUnderWine().Count > 0; i++) await Task.Delay(250);
            foreach (var id in SixMPackage.RunningUnderWine()) TryKill(id, entireTree: true);
            await SixMNoAutostartAsync();
            CnfLog($"SixM closed ({ids.Count} processes).");
            _sixmNote = Localizer.T("SixM is closed.");
        }
        finally
        {
            _sixmBusy = false;
            UpdateSixMPage();
        }

        static void TryKill(int id, bool entireTree)
        {
            try { using var p = Process.GetProcessById(id); p.Kill(entireTree); }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or System.ComponentModel.Win32Exception) { /* already gone */ }
        }
    }

    /// <summary>
    /// Under Wine: turns off SixM's "Start with Windows" (launcher.json; only while SixM is closed, as it writes the same
    /// file) and removes its Run entry. Wine runs HKCU Run entries when the prefix starts, so SixM would otherwise start
    /// in the background with every runner the launcher starts.
    /// </summary>
    private async Task SixMNoAutostartAsync()
    {
        if (SixMPrefix is not { } prefix) return;
        if (SixMPackage.RunningUnderWine().Count == 0 && SixMPackage.TurnOffStartWithWindows(SixMPackage.SettingsFile(prefix)))
            CnfLog("SixM: Start with Windows turned off (under Wine it would start with every runner).");
        await WineRegAsync($@"delete ""HKCU\Software\Microsoft\Windows\CurrentVersion\Run"" /v ""{SixMPackage.RunValue}"" /f", Paths.Root);
    }

    private async Task SixMOpenAsync()
    {
        if (_sixmBusy || SixMExe is not { } exe) return;
        _sixmBusy = true;
        UpdateSixMPage();
        try
        {
            var env = await SixMEnvironmentAsync();
            if (env == null) return;
            await SixMNoAutostartAsync();
            var psi = Platforms.Current.ExeStartInfo(exe, "", Path.GetDirectoryName(exe)!);
            foreach (var (name, value) in env) psi.Environment[name] = value;
            // Its output is not read: SixM's launcher runs on its own, as long as the player keeps it open.
            using var _ = Process.Start(psi);
            CnfLog("SixM started: " + exe);
            _sixmNote = Localizer.T("SixM is starting in its own window. Join a server there.");
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException or IOException)
        {
            _sixmNote = Localizer.T("Could not start SixM:") + " " + ex.Message;
        }
        finally
        {
            _sixmBusy = false;
            UpdateSixMPage();
        }
    }

    /// <summary>
    /// What SixM's setup and launcher are started with. On Linux: WebView2 in the prefix (the prefix's own, else
    /// Microsoft's Fixed Version runtime, offered once and pointed at), recorded where SixM's setup looks for it so it
    /// does not run Microsoft's online installer (which fails under Wine), and in Windows 7 mode (Wine bug 58921).
    /// Null when the player declined WebView2.
    /// </summary>
    private async Task<Dictionary<string, string?>?> SixMEnvironmentAsync()
    {
        var env = new Dictionary<string, string?>
        {
            // Chromium-based WebView2 is steadier under Wine without its GPU process and sandbox.
            ["WEBVIEW2_ADDITIONAL_BROWSER_ARGUMENTS"] = "--disable-gpu --no-sandbox",
        };
        if (SixMPrefix is not { } prefix) return env;
        if (!HomesteadPackage.HasWebView2(prefix))
        {
            var runtime = HomesteadPackage.FixedRuntimeFolder(prefix) ?? await WebView2IntoPrefixAsync(prefix, SixMTitle,
                Localizer.T("SixM needs Microsoft WebView2, which the runners' Wine prefix does not have yet. Add it now? The launcher downloads Microsoft's WebView2 runtime (about 450 MB, once) from microsoft.com and unpacks it into the prefix.")
                + "\n\n" + Localizer.T("WebView2 does not always work under Wine. If SixM's window stays empty, SixM cannot run on this PC yet."),
                text => Avalonia.Threading.Dispatcher.UIThread.Post(() => SixMNote(text)));
            if (runtime == null) return null;
            env["WEBVIEW2_BROWSER_EXECUTABLE_FOLDER"] = Win(runtime);
            var version = Regex.Match(runtime, @"\d+\.\d+\.\d+\.\d+") is { Success: true } m ? m.Value : "1.0.0.0";
            await WineRegAsync($@"add ""HKCU\{SixMPackage.WebView2ClientKey}"" /v pv /d {version} /f /reg:32", Path.GetDirectoryName(runtime)!);
            // SixM's launcher (its msix_ui.dll) does not read WEBVIEW2_BROWSER_EXECUTABLE_FOLDER: it finds WebView2 only
            // through Edge's machine policy or an Evergreen install. The policy names the runtime for sixm_launcher.exe.
            foreach (var (policy, value) in new[] { ("BrowserExecutableFolder", Win(runtime)), ("AdditionalBrowserArguments", "--disable-gpu --no-sandbox") })
                await WineRegAsync($@"add ""HKLM\{SixMPackage.WebView2PolicyKey}\{policy}"" /v {SixMPackage.LauncherExe} /d ""{value}"" /f /reg:64", Path.GetDirectoryName(runtime)!);
        }
        await HomesteadWine7Async(Path.GetDirectoryName(SixMPackage.DownloadDir)!);
        // SixM's Prepare and Join are PowerShell scripts.
        if (!await WinePowerShellAsync(prefix, SixMTitle, text => Avalonia.Threading.Dispatcher.UIThread.Post(() => SixMNote(text))))
            CnfLog("SixM: no PowerShell in the Wine prefix, so its Prepare and Join cannot run.");
        return env;
    }

    /// <summary>
    /// Windows PowerShell in the runners' Wine prefix (WinePowerShell): PowerShell 7 (asked first: Microsoft's MSI,
    /// about 100 MB, from GitHub), powershell.exe and Get-CimInstance through Wine's WMI. Returns true when it is ready.
    /// </summary>
    private async Task<bool> WinePowerShellAsync(string prefix, string title, Action<string> note)
    {
        if (WinePowerShell.Ready(prefix)) return true;
        try
        {
            if (!WinePowerShell.PwshInstalled(prefix))
            {
                var ask = string.Format(Localizer.T("{0} runs its setup steps as Windows PowerShell scripts, and the runners' Wine prefix has no PowerShell. Add it now? The launcher downloads Microsoft's PowerShell {1} ({2} MB, once) from GitHub and installs it into the prefix."),
                    title, WinePowerShell.Version, WinePowerShell.MsiMegabytes);
                if (await LocBox.Show(ask, title, MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return false;
                note(Localizer.T("Downloading PowerShell..."));
                var msi = await WinePowerShell.DownloadMsiAsync(NvidiaHttp, Path.Combine(Paths.Root, "powershell"),
                    (done, total) => note(Localizer.T("Downloading PowerShell...") + "  " + (total is > 0 ? $"{done * 100 / total}%" : $"{done / 1048576} MB")));
                note(Localizer.T("Installing PowerShell into the Wine prefix..."));
                CnfLog($"Installing PowerShell {WinePowerShell.Version} into the Wine prefix from {msi}");
                await WineRunAsync("msiexec.exe", $@"/quiet /i ""{Win(msi)}"" ENABLE_PSREMOTING=1 REGISTER_MANIFEST=1", Path.GetDirectoryName(msi)!, TimeSpan.FromMinutes(10));
                if (!WinePowerShell.PwshInstalled(prefix))
                    throw new InvalidOperationException(Localizer.T("PowerShell's installer finished, but pwsh.exe is not in the prefix."));
            }
            WinePowerShell.InstallFiles(prefix);
            await WineRegAsync(@"add ""HKCU\Software\Wine\DllOverrides"" /v powershell.exe /d native /f", Paths.Root);
            CnfLog("PowerShell is ready in the Wine prefix (powershell.exe and Get-CimInstance through Wine's WMI).");
            note("");
            return WinePowerShell.Ready(prefix);
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException or InvalidOperationException
                                      or System.Net.Http.HttpRequestException or TaskCanceledException)
        {
            note("");
            await LocBox.Show(Localizer.T("PowerShell was not added to the Wine prefix:") + " " + ex.Message, title, MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }
    }

    /// <summary>Runs Wine's reg.exe in the prefix with <paramref name="args"/>; a failure is only logged.</summary>
    private Task WineRegAsync(string args, string workDir) => WineRunAsync("reg.exe", args, workDir, TimeSpan.FromMinutes(2));

    /// <summary>Runs a Windows program in the prefix and waits for it (at most <paramref name="limit"/>); a failure is only logged.</summary>
    private async Task WineRunAsync(string exe, string args, string workDir, TimeSpan limit)
    {
        try
        {
            var psi = Platforms.Current.ExeStartInfo(exe, args, workDir);
            psi.RedirectStandardOutput = psi.RedirectStandardError = true;
            using var p = Process.Start(psi)!;
            var output = Task.WhenAll(p.StandardOutput.ReadToEndAsync(), p.StandardError.ReadToEndAsync());
            using var timeout = new CancellationTokenSource(limit);
            await p.WaitForExitAsync(timeout.Token);
            await output;
        }
        catch (Exception e) when (e is OperationCanceledException or System.ComponentModel.Win32Exception or InvalidOperationException)
        {
            CnfLog($"{exe} in the Wine prefix failed: " + e.Message);
        }
    }
}
