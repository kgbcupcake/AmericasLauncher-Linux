// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using AmericasLauncher.Platform;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using AmericasLauncher.Controls;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>Darner page: installing darner.exe, starting and stopping it, and its log and input box.</summary>
public partial class MainWindow
{
    // ---- Darner page ----------------------------------------------------------------------------

    private static bool IsNvidiaProfile(RunnerProfile p) => string.Equals(p.Id, "nvidia", StringComparison.OrdinalIgnoreCase);

    private const string NvidiaSite = "https://codefloe.com";
    private const string NvidiaRepo = "TrustNo1/Darner";
    // The versions and their download links come from this file in the launcher repository (read from the
    // GitHub API, not the raw CDN, so a new line shows up at once). Line format: "Darner <tag> = <download url>"
    private const string NvidiaLinkFile = "https://api.github.com/repos/isaac-btw/americaslauncher/contents/link-for-darner/link.txt?ref=main";
    private static readonly System.Net.Http.HttpClient NvidiaHttp = CreateNvidiaHttp();

    private static System.Net.Http.HttpClient CreateNvidiaHttp()
    {
        // The rate-limit handler answers api.github.com release requests from github.com's pages once the 60/hour
        // limit is used up; every installer that shares this client (Leonida, Homestead, 6M...) reads releases here.
        var client = new System.Net.Http.HttpClient(new GitHubRateLimitHandler()) { Timeout = TimeSpan.FromMinutes(15) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("AmericasLauncher");
        return client;
    }

    private string NvidiaExe => string.IsNullOrWhiteSpace(_config.NvidiaFolder) ? "" : Path.Combine(_config.NvidiaFolder, "darner.exe");

    private bool NvidiaInstalled => NvidiaExe != "" && File.Exists(NvidiaExe);

    private bool _nvidiaBusy;
    private bool _nvidiaRunning;
    private CancellationTokenSource? _nvidiaCts;
    private Action<string>? _nvidiaSend;

    private void UpdateNvidiaState()
    {
        if (NvidiaStatusText == null) return;
        var installed = NvidiaInstalled;
        RefreshNvBuilds();
        if (!_nvidiaBusy)
            NvidiaStatusText.Text = installed
                ? $"Installed: {Win(NvidiaExe)}" + (NvBuilds.ActiveFor(NvidiaExe) is { } inUse
                    ? $" (build {inUse.Name})"
                    : string.IsNullOrEmpty(_config.NvidiaTag) ? "" : $" (release {_config.NvidiaTag})")
                : NvBuilds.Builds.Count > 0 ? "No darner.exe in the game folder. Click Install, or Use on a build."
                : "Not installed yet. Click Install.";
        NvidiaInstallButton.IsEnabled = !_nvidiaBusy && !_nvidiaRunning;
        NvidiaCheckButton.IsEnabled = !_nvidiaBusy && installed;
        NvidiaFramegenButton.IsEnabled = !_nvidiaBusy && !_nvidiaRunning && installed;
        NvidiaStopButton.IsEnabled = _nvidiaRunning;
        UpdateStandaloneState();
        RefreshUpdateBadges();
        ApplyPlayLock();
    }

    private void NvidiaLog(string msg) => _nvidiaLogQueue.Enqueue(msg);

    /// <summary>
    /// Reads every "Darner &lt;tag&gt; = &lt;url&gt;" line of link.txt, newest first. The order of the lines in the file
    /// does not matter: the tags are compared by their numbers (v2026.12.02.02 is newer than v2026.12.02.01).
    /// </summary>
    private static async Task<List<(string Tag, string Url)>> GetNvidiaLinksAsync()
    {
        using var req = new System.Net.Http.HttpRequestMessage(System.Net.Http.HttpMethod.Get, NvidiaLinkFile);
        req.Headers.Accept.ParseAdd("application/vnd.github.raw");
        using var resp = await NvidiaHttp.SendAsync(req);
        resp.EnsureSuccessStatusCode();
        var text = await resp.Content.ReadAsStringAsync();
        var list = new List<(string Tag, string Url)>();
        foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(text, @"Darner\s+(\S+)\s*=\s*(https?://\S+)"))
            list.Add((m.Groups[1].Value, m.Groups[2].Value));
        if (list.Count == 0) throw new InvalidOperationException("link.txt has no Darner download link.");
        list.Sort((a, b) => CompareTags(b.Tag, a.Tag));
        return list;
    }

    /// <summary>Compares two tags by the numbers they contain (v2026.12.02.10 &gt; v2026.12.02.9).</summary>
    private static int CompareTags(string a, string b)
    {
        static long[] Numbers(string t) =>
            System.Text.RegularExpressions.Regex.Matches(t, @"\d+").Select(m => long.Parse(m.Value)).ToArray();
        var x = Numbers(a);
        var y = Numbers(b);
        for (var i = 0; i < Math.Max(x.Length, y.Length); i++)
        {
            var xi = i < x.Length ? x[i] : 0;
            var yi = i < y.Length ? y[i] : 0;
            if (xi != yi) return xi.CompareTo(yi);
        }
        return 0;
    }

    /// <summary>Reads link.txt: the newest Darner tag and the direct download link of its darner.exe.</summary>
    private static async Task<(string Tag, string Url)> GetLatestNvidiaAsync() => (await GetNvidiaLinksAsync())[0];

    internal void NvidiaInstall_Click(object? sender, RoutedEventArgs e) => NvidiaInstallMenu.IsOpen = true;

    internal void NvidiaGear_Click(object? sender, RoutedEventArgs e) => NvidiaGearMenu.IsOpen = true;

    /// <summary>Gear > Delete darner.exe in folder: removes the darner.exe of the folder chosen at Install.</summary>
    internal async void NvidiaDeleteExe_Click(object? sender, RoutedEventArgs e)
    {
        NvidiaGearMenu.IsOpen = false;
        if (_nvidiaBusy || _nvidiaRunning)
        {
            await LocBox.Show("Stop the game before deleting darner.exe.", "Darner", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var exe = NvidiaExe;
        if (exe == "" || !File.Exists(exe))
        {
            await LocBox.Show("There is no darner.exe to delete yet. Install the runner first.", "Darner", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        try
        {
            File.Delete(exe);
            if (File.Exists(exe + ".part")) File.Delete(exe + ".part");
            _config.NvidiaTag = "";
            _configService.Save(_config);
        }
        catch (Exception ex)
        {
            await LocBox.Show("Could not delete darner.exe: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        UpdateNvidiaState();
    }

    internal async void NvidiaInstallLast_Click(object? sender, RoutedEventArgs e)
    {
        NvidiaInstallMenu.IsOpen = false;
        await NvidiaInstallAsync(null, null);
    }

    internal async void NvidiaInstallOld_Click(object? sender, RoutedEventArgs e)
    {
        NvidiaInstallMenu.IsOpen = false;
        await ShowNvidiaOldReleasesAsync();
    }

    /// <summary>Downloads darner.exe into a folder the user picks. No tag = the newest release; else that release's file.</summary>
    private async Task NvidiaInstallAsync(string? releaseTag, string? downloadUrl)
    {
        if (_nvidiaBusy || _nvidiaRunning) return;
        RunnerBuild? preloadAfter = null;
        await LocBox.Show(
            "darner.exe must be downloaded into the folder where your game files and the game's exe are " +
            "(the folder that contains game_scarlett_master.exe).\n\nNext, choose that folder.",
            "Darner", MessageBoxButton.OK, MessageBoxImage.Information);

        var folder = await Dialogs.PickFolderAsync(this, "Choose the folder with your game files and exe",
            Directory.Exists(_config.NvidiaFolder) ? _config.NvidiaFolder : _config.GameFolder);
        if (string.IsNullOrWhiteSpace(folder)) return;

        var target = Path.Combine(folder, "darner.exe");
        var part = target + ".part";
        _nvidiaBusy = true;
        UpdateNvidiaState();
        NvidiaStatusText.Text = "Downloading darner.exe...";
        NvidiaLog(releaseTag == null
            ? $"Downloading the newest darner.exe from {NvidiaSite}/{NvidiaRepo}/releases ..."
            : $"Downloading darner.exe of release {releaseTag} from {NvidiaSite}/{NvidiaRepo}/releases ...");
        try
        {
            var tag = releaseTag ?? "";
            string exeUrl;
            if (releaseTag == null)
            {
                // Install last: the tag and the download link come from link.txt.
                var latest = await GetLatestNvidiaAsync();
                tag = latest.Tag;
                exeUrl = latest.Url;
            }
            else
            {
                // Install old: only the darner.exe file of the chosen release (never a zip).
                exeUrl = downloadUrl ?? $"{NvidiaSite}/{NvidiaRepo}/releases/download/{tag}/darner.exe";
            }
            using (var resp = await NvidiaHttp.GetAsync(exeUrl,
                       System.Net.Http.HttpCompletionOption.ResponseHeadersRead))
            {
                resp.EnsureSuccessStatusCode();
                var total = resp.Content.Headers.ContentLength ?? 0;
                await using var input = await resp.Content.ReadAsStreamAsync();
                await using var output = new FileStream(part, FileMode.Create, FileAccess.Write, FileShare.None);
                var buffer = new byte[81920];
                long done = 0;
                var lastShown = DateTime.MinValue;
                int n;
                while ((n = await input.ReadAsync(buffer)) > 0)
                {
                    await output.WriteAsync(buffer.AsMemory(0, n));
                    done += n;
                    if (DateTime.UtcNow - lastShown > TimeSpan.FromMilliseconds(300))
                    {
                        lastShown = DateTime.UtcNow;
                        NvidiaStatusText.Text = total > 0
                            ? $"Downloading darner.exe... {done * 100 / total}%"
                            : $"Downloading darner.exe... {done / 1048576} MB";
                    }
                }
            }
            // The darner.exe that is there stays in the list of builds (Roll back goes to it).
            if (File.Exists(target)) NvBuilds.KeepBeforeReplace(target, NvOwnName(target));
            File.Move(part, target, overwrite: true);

            _config.NvidiaFolder = folder;
            _config.NvidiaTag = tag;
            _configService.Save(_config);
            NvidiaLog($"Downloaded: {target}" + (tag.Length > 0 ? $" (release {tag})" : ""));
            var kept = NvBuilds.Add(target, tag.Length > 0 ? RunnerBuildName.Display(tag) : NvOwnName(target), "release", tag);
            if (kept.PreloadedUtc == null)
            {
                if (_config.PreloadNewBuilds) preloadAfter = kept;
                else NvidiaLog("This build has not been preloaded on this PC yet: tick \"Preload shaders\" before its first start (several minutes).");
            }
        }
        catch (Exception ex)
        {
            try { if (File.Exists(part)) File.Delete(part); } catch { /* ignore */ }
            NvidiaLog("Install failed: " + ex.Message);
            NvidiaStatusText.Text = "Install failed: " + ex.Message;
        }
        finally
        {
            _nvidiaBusy = false;
            UpdateNvidiaState();
            if (preloadAfter != null) NvQueuePreload(preloadAfter, byHand: false);
        }
    }

    internal async void NvidiaCheck_Click(object? sender, RoutedEventArgs e)
    {
        _nvidiaBusy = true;
        UpdateNvidiaState();
        NvidiaStatusText.Text = "Checking for updates...";
        string message;
        try
        {
            var latest = (await GetLatestNvidiaAsync()).Tag;
            NoteLatestRelease(DarnerReleaseKey, latest);
            if (latest.Length == 0) message = "Could not read the latest release.";
            else if (string.IsNullOrEmpty(_config.NvidiaTag)) message = $"Latest release: {latest}. The installed version is unknown: click Install to update.";
            else if (string.Equals(latest, _config.NvidiaTag, StringComparison.OrdinalIgnoreCase)) message = $"Up to date (release {latest}).";
            else message = $"An update is available ({_config.NvidiaTag} -> {latest}). Click Install to update.";
        }
        catch
        {
            message = "Could not check (offline?).";
        }
        _nvidiaBusy = false;
        UpdateNvidiaState();
        NvidiaStatusText.Text = message;
    }

    internal async void NvidiaFramegen_Click(object? sender, RoutedEventArgs e)
    {
        // The profile Play was pressed on belongs to this start only, whether it comes about or not.
        var sessionProfile = _sessionProfile;
        _sessionProfile = null;
        if (!NvidiaInstalled || _nvidiaRunning || _nvidiaBusy) return;
        var exe = NvidiaExe;
        _nvidiaBusy = true;
        UpdateNvidiaState();
        try
        {
            // Game Settings that were changed but not saved would not apply: darner.exe reads the file at its start.
            if (_nvDirty)
            {
                var save = await LocBox.Show(
                    "You changed Game Settings but did not save them, so the game would start with the old ones.\n\nSave them now?",
                    "Darner", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
                if (save == MessageBoxResult.Cancel) { _autoLaunch = null; return; }
                if (save == MessageBoxResult.Yes)
                {
                    NvSaveSettings_Click(this, new RoutedEventArgs());
                    if (_nvDirty) { _autoLaunch = null; return; }   // could not save: the settings card says why
                }
            }
            if (!await ChecksAllowStartAsync(NvidiaLog)) { _autoLaunch = null; return; }
        }
        finally
        {
            _nvidiaBusy = false;
            UpdateNvidiaState();
        }
        // "Preload shaders" is for this start only.
        var preload = NvPreloadCheck.IsChecked == true;
        var build = NvActiveBuild();
        // A build that was never preloaded here stutters while it makes its shaders in the game: asked once.
        if (!preload && build is { PreloadedUtc: null } && _nvPreloadAsked.Add(build.Sha256))
        {
            _nvidiaBusy = true;
            UpdateNvidiaState();
            var answer = await LocBox.Show(
                $"\"{build.Name}\" has not been preloaded on this PC yet. Without a preload the game makes its shaders while you play, which stutters.\n\n" +
                "Preload the shaders first? It takes several minutes, then the game starts.",
                "Darner", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
            _nvidiaBusy = false;
            UpdateNvidiaState();
            if (answer == MessageBoxResult.Cancel) { _nvPreloadAsked.Remove(build.Sha256); _autoLaunch = null; return; }
            preload = answer == MessageBoxResult.Yes;
        }
        var cts = new CancellationTokenSource();
        _nvidiaCts = cts;
        _nvidiaRunning = true;
        UpdateNvidiaState();
        DiscordRpcService.SetBuild("Darner");
        NvidiaLog($"> {exe}");
        Action<string> output = NvidiaLog;
        if (preload)
        {
            NvPreloadCheck.IsChecked = false;
            NvidiaLog("Preloading shaders first (VICTORY_PRELOAD=1): this can take a while.");
            NvBeginPreload(build);
            output = line => { NvidiaLog(line); NvNotePreload(line); };
        }
        var started = DateTime.UtcNow;
        int? exitCode = null;
        var stopped = false;
        try
        {
            if (!await Platforms.Current.PrepareAsync(NvidiaLog, cts.Token)) return;
            // Settings > Launch options for the Darner build in use: the extra arguments and environment variables set there.
            var options = _launchStore.Get(DarnerOptionsId(build));
            var env = LaunchOptionsService.ResolveEnv(options, Path.GetDirectoryName(exe)!, _config.GameFolder, _config.GameExe,
                NvidiaLog, Platforms.Current.ToRunnerPath);
            if (SaveProfilePaths.SelectedDataRoot(_config, "darner") is { } saveDataRoot)
            {
                Directory.CreateDirectory(saveDataRoot);
                env["DARNER_DATA_DIR"] = Platforms.Current.ToRunnerPath(saveDataRoot);
                env["VICTORY_DATA_DIR"] = Platforms.Current.ToRunnerPath(saveDataRoot);
            }
            if (preload) env["VICTORY_PRELOAD"] = "1";
            var code = await ProcessRunner.RunInteractiveAsync(
                Platforms.Current.ExeStartInfo(exe, LaunchOptionsService.ComposeArgs("", options), Path.GetDirectoryName(exe)!, game: true), output,
                send => { _nvidiaSend = send; if (send != null) AutoLaunchStarted(); },
                cts.Token,
                env.Count > 0 ? env : null);
            exitCode = code;
            NvidiaLog($"darner.exe exited with code {code}.");
        }
        catch (OperationCanceledException)
        {
            stopped = true;
            Platforms.Current.AfterStop(NvidiaLog);   // Linux: what is left in the Wine prefix
            NvidiaLog("Stopped.");
        }
        catch (Exception ex)
        {
            NvidiaLog("ERROR: " + ex.Message);
        }
        finally
        {
            _nvidiaSend = null;
            _nvidiaCts = null;
            cts.Dispose();
            _nvidiaRunning = false;
            if (preload) NvEndPreload(exitCode);
            if (build != null)
                try { NvBuilds.MarkRun(build, started, DateTime.UtcNow - started); } catch (IOException) { /* only a note */ }
            UpdateNvidiaState();
            DiscordRpcService.ClearBuild();
            LoadNvidiaSettings();   // the first run creates the settings file
            _ = RefreshChecksAsync();
            NoteRun(new RunInfo("Darner", exe, build?.Name, exitCode, started, DateTime.UtcNow - started, StoppedByUser: stopped), NvidiaLog,
                build?.Sha256, preload, sessionProfile);
            AutoLaunchEnded(exitCode == 0);
            NvStartPreloadQueue();   // builds that waited for the game to end
        }
    }

    internal void NvidiaStop_Click(object? sender, RoutedEventArgs e) => _nvidiaCts?.Cancel();

    internal void NvidiaInputBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        SendNvidiaInput();
    }

    internal void NvidiaInputSend_Click(object? sender, RoutedEventArgs e) => SendNvidiaInput();

    private void SendNvidiaInput()
    {
        var text = NvidiaInputBox.Text ?? "";
        NvidiaInputBox.Clear();
        NvidiaLog($"> {text}");
        if (_nvidiaSend != null) _nvidiaSend(text);
        else NvidiaLog("(darner.exe is not running, so nothing received this.)");
    }
}
