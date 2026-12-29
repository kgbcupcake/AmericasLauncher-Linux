// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO;
using AmericasLauncher.Models;
using AmericasLauncher.Platform;

namespace AmericasLauncher.Services;

public enum UpdateStatus { NotInstalled, UpToDate, UpdateAvailable, Unknown, NotChecked }

/// <summary>Installs requirements, downloads the runner's source with git and builds it (the platform does the parts
/// that differ between Windows and Linux).</summary>
public sealed class RunnerService
{
    private static IPlatform Platform => Platforms.Current;

    public static string CustomRunnersRoot { get; set; } = "";
    public static string CustomCacheRoot { get; set; } = "";

    /// <summary>Vodka's folder: the chosen one, or %LOCALAPPDATA%\larp. Its cache is root\cache, its data root\data.</summary>
    public static string VodkaRoot { get; set; } = "";
    public static string DefaultVodkaRoot => Path.Combine(Paths.DataHome, "larp");
    public static string VodkaRootDirectory => string.IsNullOrWhiteSpace(VodkaRoot) ? DefaultVodkaRoot : VodkaRoot;

    /// <summary>Vodka's mods folder: root\mods. Vodka is started with LARP_MODS_DIR set to it (LaunchService).</summary>
    public static string VodkaModsDirectory => Path.Combine(VodkaRootDirectory, "mods");

    public static string EffectiveRunnersRoot =>
        !string.IsNullOrWhiteSpace(CustomRunnersRoot) ? CustomRunnersRoot : Paths.Root;

    public static string SourceDir(RunnerProfile p) => Path.Combine(EffectiveRunnersRoot, "sources", p.Id);

    /// <summary>
    /// Copies the player already had: runner id to its exe. They are only run. Building, updating and deleting stay
    /// with the launcher's own SourceDir, so nothing in the player's folder is ever touched by those.
    /// </summary>
    public static Dictionary<string, string> Linked { get; } = new(StringComparer.OrdinalIgnoreCase);
    public static string? LinkedExe(RunnerProfile p) => Linked.TryGetValue(p.Id, out var exe) ? exe : null;

    /// <summary>
    /// The folder the runner runs from ({sourceDir} in launch options): the player's copy, else the installed release
    /// (<see cref="UsesRelease"/>), else the launcher's source folder.
    /// </summary>
    public static string RunDir(RunnerProfile p) =>
        LinkedExe(p) is { } exe ? InstallFinder.RootOf(exe) : UsesRelease(p) ? ReleaseDir(p) : SourceDir(p);

    private static bool RefuseLinked(RunnerProfile p, Action<string> log)
    {
        if (LinkedExe(p) is not { } exe) return false;
        log($"[!!] {p.Name} runs from your own copy ({exe}), which the launcher does not build or update. " +
            "Choose Manage, then Stop using this copy, to install it here.");
        return true;
    }

    /// <summary>The runner's exe: the player's copy, else the installed release's when that is in use
    /// (<see cref="UsesRelease"/>), else the built one (<see cref="SourceExePath"/> returns the player's copy first).</summary>
    public static string ExePath(RunnerProfile p) =>
        UsesRelease(p) ? Path.Combine(ReleaseDir(p), ReadRelease(p)!.Exe) : SourceExePath(p);

    /// <summary>
    /// The exe built from source. A build that produced a different file name (larp.exe, a custom name) is remembered in a
    /// small marker file in the source folder, so the name is found again on the next start.
    /// </summary>
    public static string SourceExePath(RunnerProfile p)
    {
        if (LinkedExe(p) is { } linked) return linked;
        var rel = Platform.ExeRelativePath(p);
        try
        {
            var marker = ExeMarkerPath(p);
            if (File.Exists(marker))
            {
                var text = File.ReadAllText(marker).Trim();
                if (text.Length > 0) rel = text;
            }
        }
        catch { /* unreadable marker: use the exe from the runner profile */ }
        return Path.Combine(SourceDir(p), rel);
    }

    private static string ExeMarkerPath(RunnerProfile p) => Path.Combine(SourceDir(p), ".al-exe.txt");

    /// <summary>
    /// The newest .exe that a build wrote into the folder of the profile's exe (for example target\release).
    /// Returns its path relative to the source folder, or null when the build wrote none.
    /// </summary>
    private static string? DetectBuiltExe(RunnerProfile p, DateTime since, Action<string> log)
    {
        var rel = Path.GetDirectoryName(p.Exe) ?? "";
        var dir = Path.Combine(SourceDir(p), rel);
        if (!Directory.Exists(dir)) return null;
        var candidates = Directory.GetFiles(dir, "*.exe", SearchOption.TopDirectoryOnly)
            .Where(f => File.GetLastWriteTimeUtc(f) >= since.AddSeconds(-2))
            .OrderByDescending(f => new FileInfo(f).Length)
            .ToList();
        if (candidates.Count == 0) return null;
        if (candidates.Count > 1)
            log("[..] The build wrote more than one exe: " + string.Join(", ", candidates.Select(Path.GetFileName)) +
                ". Using the largest one.");
        return Path.Combine(rel, Path.GetFileName(candidates[0]));
    }
    public static string PipelineCacheDir =>
        !string.IsNullOrWhiteSpace(CustomCacheRoot)
            ? CustomCacheRoot
            : Path.Combine(Platform.RunnerLocalAppData, "victory", "cache");

    public static long GetDirectorySize(string path)
    {
        if (!Directory.Exists(path)) return 0;
        long total = 0;
        try
        {
            foreach (var file in Directory.EnumerateFiles(path, "*", new EnumerationOptions { RecurseSubdirectories = true,
                         AttributesToSkip = FileAttributes.ReparsePoint }))
            {
                try { total += new FileInfo(file).Length; } catch { /* ignore locked/inaccessible files */ }
            }
        }
        catch { /* ignore */ }
        return total;
    }

    public static string FormatBytes(long bytes)
    {
        string[] units = ["B", "KB", "MB", "GB", "TB"];
        double size = bytes;
        var idx = 0;
        while (size >= 1024 && idx < units.Length - 1)
        {
            size /= 1024;
            idx++;
        }
        return $"{size:0.##} {units[idx]}";
    }

    public static void DeleteDirectorySafe(string path)
    {
        if (!Directory.Exists(path)) return;
        if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
            throw new IOException("Refusing to remove a linked folder: " + path);
        // Directory.Delete removes links without traversing them. The read-only attribute pass
        // must follow the same rule, or it can change files in a different installation.
        foreach (var file in Directory.EnumerateFiles(path, "*", new EnumerationOptions { RecurseSubdirectories = true,
                     AttributesToSkip = FileAttributes.ReparsePoint, IgnoreInaccessible = false }))
        {
            File.SetAttributes(file, FileAttributes.Normal);
        }
        Directory.Delete(path, recursive: true);
    }

    private const string TrashPrefix = ".al-removed-";

    /// <summary>
    /// Removes a runner's folder all at once, as far as its place goes: the folder is first moved aside (one rename, which
    /// fails as a whole while a file in it is in use, and then nothing is changed) and only then deleted. A delete that
    /// stops halfway used to leave the folder without its .git, and Update Source then refused that place ("already in
    /// use and has no Git checkout"), so the runner could not be installed again. What could not be deleted stays under
    /// a hidden name beside it and is taken away at the next removal in that folder.
    /// </summary>
    public static void RemoveRunnerFolder(string path)
    {
        var parent = Path.GetDirectoryName(Path.TrimEndingDirectorySeparator(path));
        if (parent != null) RemoveLeftovers(parent);
        if (!Directory.Exists(path)) return;
        if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
            throw new IOException("Refusing to remove a linked folder: " + path);
        var aside = Path.Combine(parent ?? "", TrashPrefix + Path.GetFileName(Path.TrimEndingDirectorySeparator(path)) + "-" + Guid.NewGuid().ToString("N")[..8]);
        try { Directory.Move(path, aside); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            throw new IOException("A file in it is still in use (is the game or a build still running?). Nothing was removed. " +
                "Close it and try again: " + path, e);
        }
        try { DeleteDirectorySafe(aside); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* its place is free; removed next time */ }
    }

    /// <summary>The folders <see cref="RemoveRunnerFolder"/> moved aside and could not delete yet. Never throws.</summary>
    public static void RemoveLeftovers(string parent)
    {
        try
        {
            if (!Directory.Exists(parent)) return;
            foreach (var dir in Directory.EnumerateDirectories(parent, TrashPrefix + "*"))
                try { DeleteDirectorySafe(dir); }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* still in use */ }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
    }

    public bool IsInstalled(RunnerProfile p) => File.Exists(ExePath(p));

    // ---- Installed from a GitHub release (Custom Runners) ----------------------------------------------------------

    /// <summary>Where a runner's release is unpacked: beside the source folder, under "releases".</summary>
    public static string ReleaseDir(RunnerProfile p) => Path.Combine(EffectiveRunnersRoot, "releases", p.Id);

    private const string ReleaseStateFile = ".al-release.txt";

    /// <summary>
    /// The installed release: its tag, the exe (relative to <see cref="ReleaseDir"/>), the file it came from, whether it
    /// was a pre-release, whether it is the copy Launch Game starts, and the repository it came from. A later Build from
    /// source makes the build the active one; installing a release makes the release active again.
    /// </summary>
    public sealed record ReleaseState(string Tag, string Exe, string Asset, bool Prerelease, bool Active, string Url);

    /// <summary>The installed release, or null when there is none or it came from another repository than the runner's URL now.</summary>
    public static ReleaseState? ReadRelease(RunnerProfile p)
    {
        try
        {
            var file = Path.Combine(ReleaseDir(p), ReleaseStateFile);
            if (!File.Exists(file)) return null;
            var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var line in File.ReadAllLines(file))
            {
                var i = line.IndexOf('=');
                if (i > 0) values[line[..i].Trim()] = line[(i + 1)..].Trim();
            }
            string Get(string key) => values.TryGetValue(key, out var v) ? v : "";
            if (Get("exe").Length == 0) return null;
            var url = Get("url");
            // A Custom Runner slot that was pointed at another repository: the old repository's release is not this runner.
            if (url.Length > 0 && !string.Equals(VodkaSource.RepoPath(url) ?? url, VodkaSource.RepoPath(p.GitUrl) ?? p.GitUrl,
                    StringComparison.OrdinalIgnoreCase))
                return null;
            return new ReleaseState(Get("tag"), Get("exe"), Get("asset"), Get("prerelease") == "1", Get("active") != "0", url);
        }
        catch { return null; }   // unreadable: as if no release were installed
    }

    private static void WriteRelease(RunnerProfile p, ReleaseState s) =>
        File.WriteAllLines(Path.Combine(ReleaseDir(p), ReleaseStateFile), new[]
        {
            $"tag={s.Tag}", $"exe={s.Exe}", $"asset={s.Asset}",
            $"prerelease={(s.Prerelease ? 1 : 0)}", $"active={(s.Active ? 1 : 0)}", $"url={s.Url}",
        });

    /// <summary>True when Launch Game starts the installed release (not a build from source).</summary>
    public static bool UsesRelease(RunnerProfile p) =>
        LinkedExe(p) == null && ReadRelease(p) is { Active: true } r && File.Exists(Path.Combine(ReleaseDir(p), r.Exe));

    /// <summary>
    /// Downloads a release file and installs it into <see cref="ReleaseDir"/>: a zip is unpacked (one wrapping folder
    /// is skipped), an exe is saved as it is. Files the runner wrote into the old copy that the new one does not have
    /// (its cache, data, logs ...) are kept. Afterwards Launch Game starts this release. Nothing is built.
    /// Returns true when the runner is ready to launch.
    /// </summary>
    public async Task<bool> InstallReleaseAsync(RunnerProfile p, GitHubReleases.Release release,
        System.Net.Http.HttpClient http, Action<string> log, CancellationToken ct = default)
    {
        if (RefuseLinked(p, log)) return false;
        if (release.Usable is not { } asset)
        {
            log($"[!!] Release {release.Tag} has no Windows zip or exe to install.");
            return false;
        }

        var root = ReleaseDir(p);
        Directory.CreateDirectory(Path.GetDirectoryName(root)!);
        var zip = asset.Name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase);
        // Downloaded beside the release folder (same drive), so a large zip does not fill the system drive's temp folder.
        var download = Path.Combine(Path.GetDirectoryName(root)!, $"{p.Id}-download{(zip ? ".zip" : ".exe")}");
        var size = asset.Size > 0 ? " (" + FormatBytes(asset.Size) + ")" : "";
        var old = ReadRelease(p);   // null: nothing of this repository is in the folder, so nothing of it is kept
        log($"=== {p.Name}: downloading release {release.Tag}: {asset.Name}{size} ===");
        try
        {
            var lastStep = -1;
            await ReleaseDownload.DownloadAsync(http, asset.Url, download, (read, total) =>
            {
                if (total is not > 0) return;
                var step = (int)(read * 10 / total.Value);   // a line every 10 %
                if (step == lastStep || step == 0) return;
                lastStep = step;
                log($"    {step * 10} %  ({FormatBytes(read)} of {FormatBytes(total.Value)})");
            }, ct);
            await DownloadCheck.EnsureFileAsync(http, asset.Url, download, ct);

            string exe;
            if (zip)
            {
                log("Unpacking...");
                // A zip that holds only one folder (Larp\...) is unpacked one level down.
                await Task.Run(() => ReleaseDownload.UnpackInto(download, root,
                    dir => !(Directory.GetFileSystemEntries(dir) is [var only] && Directory.Exists(only)),
                    "The zip is empty.",
                    // The player's files are carried over; programs come only from the new release.
                    keepFromOld: old == null ? null : name => !string.Equals(name, ReleaseStateFile, StringComparison.OrdinalIgnoreCase)
                                                              && !name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)), ct);
                exe = FindReleaseExe(p, root)
                      ?? throw new InvalidOperationException("the release zip has no .exe in it.");
            }
            else
            {
                if (old == null && Directory.Exists(root)) DeleteDirectorySafe(root);   // another repository's files
                Directory.CreateDirectory(root);
                var target = Path.Combine(root, asset.Name);
                if (File.Exists(target)) File.Delete(target);
                File.Move(download, target);
                // An exe from an older release under another name would be started by nothing: remove it.
                if (old != null && !string.Equals(old.Exe, asset.Name, StringComparison.OrdinalIgnoreCase)
                    && File.Exists(Path.Combine(root, old.Exe)))
                    File.Delete(Path.Combine(root, old.Exe));
                exe = asset.Name;
            }

            WriteRelease(p, new ReleaseState(release.Tag, exe, asset.Name, release.Prerelease, Active: true, p.GitUrl));
            if (AgilityService.Needed)
            {
                if (AgilityService.HasExports(ExePath(p))) await AgilityService.EnsureRuntimeAsync(ExePath(p), log, ct);
                else log("[!!] Windows 10: this release's exe has no D3D12 Agility SDK exports; it may fail with " +
                         "\"the device supports SM 0x65 only\".");
            }
            log($"[ok] {p.Name} release {release.Tag} is installed in {root}.");
            log($"     Launch Game starts {exe}. Nothing was built.");
            return true;
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception ex)
        {
            log("[!!] Release install failed: " + ex.Message);
            return false;
        }
        finally
        {
            try { if (File.Exists(download)) File.Delete(download); } catch (IOException) { }
        }
    }

    /// <summary>What Install / Update does for a runner whose repository publishes releases.</summary>
    public enum ReleaseChoice { Build, AlreadyInstalled, Install }

    /// <summary>
    /// For Install / Update: the newest stable release with a Windows zip or exe (<see cref="GitHubReleases.Latest"/>),
    /// unless that one is installed and in use already. <see cref="ReleaseChoice.Build"/> when no release has a usable
    /// file: then the runner is compiled from its source as before.
    /// </summary>
    public static (ReleaseChoice Choice, GitHubReleases.Release? Release) ChooseRelease(
        IReadOnlyList<GitHubReleases.Release> releases, ReleaseState? installed, bool installedExeExists)
    {
        if (GitHubReleases.Latest(releases) is not { Usable: not null } latest) return (ReleaseChoice.Build, null);
        if (installed is { Active: true } && installedExeExists
            && string.Equals(installed.Tag, latest.Tag, StringComparison.OrdinalIgnoreCase))
            return (ReleaseChoice.AlreadyInstalled, latest);
        return (ReleaseChoice.Install, latest);
    }

    /// <summary>
    /// Install / Update of a runner from a repository (yours, a community card's, or a built-in one): its newest published release, downloaded,
    /// checked against the SHA-256 its publisher lists and unpacked, so nothing has to be compiled. Null when the
    /// repository publishes no release with a Windows zip or exe (or could not be asked): the caller builds it then.
    /// </summary>
    public async Task<bool?> InstallLatestReleaseAsync(RunnerProfile p, System.Net.Http.HttpClient http, Action<string> log,
        CancellationToken ct = default)
    {
        // VODKA and VIctory - Bogdy have release channels of their own (UpdateVodkaSourceAsync).
        if (IsChannelRunner(p) || LinkedExe(p) != null || string.IsNullOrWhiteSpace(p.GitUrl)) return null;
        IReadOnlyList<GitHubReleases.Release> releases;
        try
        {
            using var limit = CancellationTokenSource.CreateLinkedTokenSource(ct);
            limit.CancelAfter(TimeSpan.FromSeconds(20));
            releases = await GitHubReleases.ListAsync(p.GitUrl, limit.Token);
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            log("[..] The repository's releases did not answer in time. Building from source instead.");
            return null;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            log("[..] Could not read the repository's releases (" + ex.Message + "). Building from source instead.");
            return null;
        }
        var installed = ReadRelease(p);
        var (choice, release) = ChooseRelease(releases, installed,
            installed != null && File.Exists(Path.Combine(ReleaseDir(p), installed.Exe)));
        switch (choice)
        {
            case ReleaseChoice.Build:
                return null;
            case ReleaseChoice.AlreadyInstalled:
                log($"[ok] {p.Name} release {release!.Tag} is installed and is the newest. Nothing was downloaded.");
                return true;
            default:
                log($"{p.Name} publishes ready-made builds: installing release {release!.Tag} instead of compiling it.");
                return await InstallReleaseAsync(p, release, http, log, ct);
        }
    }

    /// <summary>
    /// The replacement shaders of a runner based on VODKA (ForkRunFolder links them beside its exe): beside the installed
    /// release's exe when the release is in use (tequila-win64.zip: shader-replace\ next to tequila.exe), else the source
    /// build's target\shader-replace. Null when there are none.
    /// </summary>
    public static string? ShaderFolder(RunnerProfile p)
    {
        var folder = UsesRelease(p)
            ? Path.Combine(Path.GetDirectoryName(ExePath(p))!, ForkRunFolder.ShaderFolder)
            : Path.Combine(SourceDir(p), "target", ForkRunFolder.ShaderFolder);
        return Directory.Exists(folder) ? folder : null;
    }

    /// <summary>
    /// The program in an unpacked release: an exe named like the runner's own (victory.exe) or its repository (larp.exe),
    /// else the largest exe that is not an installer or helper. Relative to <paramref name="root"/>.
    /// </summary>
    private static string? FindReleaseExe(RunnerProfile p, string root)
    {
        var exes = Directory.GetFiles(root, "*.exe", SearchOption.AllDirectories)
            .Select(f => new FileInfo(f))
            .Where(f => !InstallFinder.IsHelperExe(f.Name))
            .OrderBy(f => Path.GetRelativePath(root, f.FullName).Count(c => c == Path.DirectorySeparatorChar))   // shallowest first
            .ToList();
        if (exes.Count == 0) return null;
        var wanted = new[] { Path.GetFileName(p.Exe), (VodkaSource.RepoPath(p.GitUrl)?.Split('/')[1] ?? "") + ".exe" };
        var pick = exes.FirstOrDefault(f => wanted.Any(w => w.Length > 4 && string.Equals(f.Name, w, StringComparison.OrdinalIgnoreCase)))
                   ?? exes.OrderByDescending(f => f.Length).First();
        return Path.GetRelativePath(root, pick.FullName);
    }


    /// <summary>
    /// Compares the installed release with the latest one. A pre-release that is installed is compared with the newest
    /// release of any kind; a stable one with the newest stable release.
    /// </summary>
    public static async Task<UpdateStatus> CheckReleaseAsync(RunnerProfile p, CancellationToken ct = default)
    {
        if (ReadRelease(p) is not { } installed) return UpdateStatus.NotInstalled;
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        cts.CancelAfter(TimeSpan.FromSeconds(20));
        var latest = GitHubReleases.Latest(await GitHubReleases.ListAsync(p.GitUrl, cts.Token), installed.Prerelease);
        if (latest == null) return UpdateStatus.Unknown;
        return string.Equals(latest.Tag, installed.Tag, StringComparison.OrdinalIgnoreCase)
            ? UpdateStatus.UpToDate
            : UpdateStatus.UpdateAvailable;
    }

    /// <summary>
    /// Stops every running process that was started from this runner's own built exe
    /// (e.g. a leftover victory.exe in the background). Processes with the same name that live
    /// somewhere else, such as another runner's victory.exe, are not touched.
    /// Returns how many processes were stopped.
    /// </summary>
    public static int KillRunnerProcesses(RunnerProfile p)
    {
        var killed = 0;
        foreach (var proc in FindRunnerProcesses(p))
        {
            try
            {
                proc.Kill(entireProcessTree: true);
                killed++;
            }
            catch { /* the process already exited */ }
            finally { proc.Dispose(); }
        }

        return killed;
    }

    /// <summary>
    /// Total CPU time used so far by the running processes of this runner's own exe,
    /// and how many such processes there are. Used to show how busy the runner is.
    /// </summary>
    public static (TimeSpan Cpu, int Count) GetRunnerCpuTime(RunnerProfile p)
    {
        var total = TimeSpan.Zero;
        var count = 0;
        foreach (var proc in FindRunnerProcesses(p))
        {
            try
            {
                total += proc.TotalProcessorTime;
                count++;
            }
            catch { /* the process exited while we were reading it */ }
            finally { proc.Dispose(); }
        }

        return (total, count);
    }

    /// <summary>Running processes that were started from this runner's own built exe. The caller disposes them.</summary>
    private static List<Process> FindRunnerProcesses(RunnerProfile p) => Platform.FindRunnerProcesses(ExePath(p));

    /// <summary>Short git revision of the installed source, or "" if unknown.</summary>
    public Task<string> GetInstalledVersionAsync(RunnerProfile p, CancellationToken ct = default) =>
        GetSourceVersionAsync(p, ct);

    /// <summary>Compares the installed revision with the remote default branch (needs internet).</summary>
    public async Task<UpdateStatus> CheckForUpdateAsync(RunnerProfile p, CancellationToken ct = default, bool sourceOnly = false)
    {
        if (LinkedExe(p) != null) return IsInstalled(p) ? UpdateStatus.NotChecked : UpdateStatus.NotInstalled;
        if (IsChannelRunner(p))
        {
            try { return await CheckVodkaAsync(p, ct); }
            catch (Exception ex) when (ex is not OperationCanceledException) { return UpdateStatus.Unknown; }
        }

        // Installed from a release: compared with the latest release, not with the source.
        if (!sourceOnly && UsesRelease(p))
        {
            try { return await CheckReleaseAsync(p, ct); }
            catch (Exception ex) when (ex is not OperationCanceledException) { return UpdateStatus.Unknown; }
        }

        // sourceOnly: runners without a built exe (Nvidia page) count as installed when the git clone exists.
        if (sourceOnly ? !HasSource(p) : !IsInstalled(p)) return UpdateStatus.NotInstalled;
        if (await CustomSourceProblemAsync(p, ct) != null) return UpdateStatus.NotInstalled;
        try
        {
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            cts.CancelAfter(TimeSpan.FromSeconds(20));

            var local = await GetHeadAsync(SourceDir(p), cts.Token, full: true);
            if (local == "") return UpdateStatus.Unknown;

            var lines = new List<string>();
            var code = await ProcessRunner.RunAsync(
                "git", $"ls-remote \"{p.GitUrl}\" {RemoteRef(p)}", null,
                s => { lock (lines) lines.Add(s); }, cts.Token);
            if (code != 0) return UpdateStatus.Unknown;

            string remote;
            lock (lines)
            {
                remote = lines.Select(l => l.Trim())
                    .FirstOrDefault(l => l.Length >= 40 && l[..40].All(Uri.IsHexDigit))?[..40] ?? "";
            }
            if (remote == "") return UpdateStatus.Unknown;

            return string.Equals(local, remote, StringComparison.OrdinalIgnoreCase)
                ? UpdateStatus.UpToDate
                : UpdateStatus.UpdateAvailable;
        }
        catch
        {
            return UpdateStatus.Unknown;   // offline, git missing, timeout ...
        }
    }

    /// <summary>
    /// The revision of the remote default branch when it is another one than the installed source's (the runner
    /// has new commits); "" when there is none, the runner is not installed, or it could not be asked.
    /// </summary>
    public async Task<string> NewRemoteRevisionAsync(RunnerProfile p, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(p.GitUrl) || !IsInstalled(p) || !HasSource(p)) return "";
        try
        {
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            cts.CancelAfter(TimeSpan.FromSeconds(20));
            var local = await GetHeadAsync(SourceDir(p), cts.Token, full: true);
            if (local == "") return "";
            var lines = new List<string>();
            var code = await ProcessRunner.RunAsync(
                "git", $"ls-remote \"{p.GitUrl}\" {RemoteRef(p)}", null,
                s => { lock (lines) lines.Add(s); }, cts.Token);
            if (code != 0) return "";
            string remote;
            lock (lines)
            {
                remote = lines.Select(l => l.Trim())
                    .FirstOrDefault(l => l.Length >= 40 && l[..40].All(Uri.IsHexDigit))?[..40] ?? "";
            }
            return remote == "" || string.Equals(local, remote, StringComparison.OrdinalIgnoreCase) ? "" : remote;
        }
        catch
        {
            return "";   // offline, git missing, timeout ...
        }
    }

    public async Task<RunnerHealthState> CheckHealthAsync(RunnerProfile p, CancellationToken ct = default)
    {
        if (LinkedExe(p) != null) return IsInstalled(p) ? RunnerHealthState.Installed : RunnerHealthState.NotInstalled;
        if (!UsesRelease(p) && await CustomSourceProblemAsync(p, ct) != null) return RunnerHealthState.NotInstalled;
        try
        {
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            cts.CancelAfter(TimeSpan.FromSeconds(15));

            var lines = new List<string>();
            var code = await ProcessRunner.RunAsync(
                "git", $"ls-remote \"{p.GitUrl}\" {RemoteRef(p)}", null,
                s => { lock (lines) lines.Add(s); }, cts.Token);

            if (code != 0)
            {
                // A remote check cannot invalidate a runner already built on this PC. A private repository can
                // reject credential-free checks, and local commits remain buildable even when the server is down.
                if (IsInstalled(p)) return RunnerHealthState.Installed;
                bool gone;
                lock (lines) gone = lines.Any(IsRepositoryGoneLine);
                return gone ? RunnerHealthState.Broken : RunnerHealthState.NotInstalled;
            }

            if (!IsInstalled(p))
                return RunnerHealthState.NotInstalled;

            if (UsesRelease(p))
            {
                var releaseStatus = await CheckReleaseAsync(p, cts.Token);
                return releaseStatus == UpdateStatus.UpdateAvailable
                    ? RunnerHealthState.UpdateAvailable
                    : RunnerHealthState.UpToDate;
            }

            if (IsChannelRunner(p))
            {
                var vodkaStatus = await CheckVodkaAsync(p, cts.Token);
                return vodkaStatus switch
                {
                    UpdateStatus.UpdateAvailable => RunnerHealthState.UpdateAvailable,
                    UpdateStatus.UpToDate => RunnerHealthState.UpToDate,
                    _ => RunnerHealthState.Installed
                };
            }

            var local = await GetHeadAsync(SourceDir(p), cts.Token, full: true);
            string remote;
            lock (lines)
            {
                remote = lines.Select(l => l.Trim())
                    .FirstOrDefault(l => l.Length >= 40 && l[..40].All(Uri.IsHexDigit))?[..40] ?? "";
            }

            if (local == "" || remote == "") return RunnerHealthState.Installed;
            return string.Equals(local, remote, StringComparison.OrdinalIgnoreCase)
                ? RunnerHealthState.UpToDate : RunnerHealthState.UpdateAvailable;
        }
        catch
        {
            return IsInstalled(p) ? RunnerHealthState.Installed : RunnerHealthState.NotInstalled;
        }
    }

    /// <summary>Only the Stable channel follows GitHub's latest release.</summary>
    private async Task<UpdateStatus> CheckVodkaAsync(RunnerProfile p, CancellationToken ct)
    {
        if (!HasSource(p)) return IsInstalled(p) ? UpdateStatus.Unknown : UpdateStatus.NotInstalled;
        var state = VodkaSource.ReadState(SourceDir(p));
        if (state.Channel != VodkaSource.Stable) return UpdateStatus.NotChecked;
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        cts.CancelAfter(TimeSpan.FromSeconds(20));
        var latest = await VodkaSource.LatestReleaseTagAsync(p.GitUrl, cts.Token);
        if (string.IsNullOrWhiteSpace(latest) || string.IsNullOrWhiteSpace(state.Tag)) return UpdateStatus.Unknown;
        return string.Equals(state.Tag, latest, StringComparison.OrdinalIgnoreCase)
            ? UpdateStatus.UpToDate
            : UpdateStatus.UpdateAvailable;
    }

    /// <summary>
    /// Vodka: installs or updates the source on the Stable (commit of the latest release) or Experimental
    /// (main) channel. Nothing is built. Returns true when the source is there and on the chosen commit.
    /// </summary>
    public async Task<bool> UpdateVodkaSourceAsync(
        RunnerProfile p, string channel, Action<string> log, CancellationToken ct = default, string? version = null)
    {
        if (RefuseLinked(p, log)) return false;
        log($"=== {p.Name}: checking git ===");
        if (!await Platform.EnsureBuildRequirementsAsync(p, log, ct)) return false;

        var dir = SourceDir(p);
        if (!CanUpdateSource(p, dir, log)) return false;
        var previous = VodkaSource.ReadState(dir);

        string? latest;
        try
        {
            // Select Version: the newest release of any kind, so a pre-release counts as "newer" too.
            latest = channel == VodkaSource.Version
                ? (await VodkaSource.ReleaseTagsAsync(p.GitUrl, ct)).FirstOrDefault()?.Tag
                : await VodkaSource.LatestReleaseTagAsync(p.GitUrl, ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            log("[!!] Could not read the latest release from GitHub: " + ex.Message);
            return false;
        }

        string? tag = null;
        if (channel == VodkaSource.Stable)
        {
            if (string.IsNullOrEmpty(latest))
            {
                log("[!!] Vodka has no published release yet. Use Experimental instead.");
                return false;
            }
            tag = latest;
            log($"=== Downloading Vodka release {tag} (Stable) ===");
        }
        else if (channel == VodkaSource.Version)
        {
            if (string.IsNullOrWhiteSpace(version))
            {
                log("[!!] No version was selected.");
                return false;
            }
            tag = version;
            log($"=== Downloading Vodka {tag} (selected version) ===");
        }
        else
        {
            log("=== Downloading Vodka main (Experimental) ===");
        }

        var before = HasSource(p) ? await GetHeadAsync(dir, ct, full: true) : "";
        if (HasSource(p))
        {
            if (await ProcessRunner.RunAsync("git", "fetch --tags --force --prune origin", dir, log, ct) != 0)
            {
                log("[!!] git fetch failed.");
                return false;
            }
            var target = channel is VodkaSource.Stable or VodkaSource.Version ? $"refs/tags/{tag}"
                : string.IsNullOrWhiteSpace(p.Branch) ? "origin/HEAD" : $"origin/{p.Branch}";
            if (!await SwitchSourceRevisionAsync(dir, target, log, ct)) return false;
        }
        else
        {
            var branch = channel is VodkaSource.Stable or VodkaSource.Version ? tag : p.Branch;
            if (!await CloneSourceAsync(p, dir, branch, log, ct)) return false;
        }

        var after = await GetHeadAsync(dir, ct, full: true);
        VodkaSource.WriteState(dir, new VodkaSource.State(
            Channel: channel,
            Tag: tag ?? "",
            StableSeen: latest ?? "",
            Head: after,
            Built: previous.Built));

        var shortAfter = after.Length > 7 ? after[..7] : after;
        log(string.Equals(before, after, StringComparison.OrdinalIgnoreCase)
            ? $"[ok] Vodka source is already at {shortAfter}. Nothing new was downloaded."
            : $"[ok] Vodka source is at {shortAfter} ({(channel is VodkaSource.Stable or VodkaSource.Version ? "release " + tag : "Experimental")}). Nothing was built. Click Build.");
        return true;
    }

    /// <summary>Runners that use the Stable / Experimental source channels (Vodka and VIctory-Bogdy).</summary>
    public static bool IsChannelRunner(RunnerProfile? p) => p?.Id is "vodka" or "victory-bogdy";

    /// <summary>
    /// True for the lines git prints when the server answered that the repository does not exist (or, for a deleted or
    /// private one, asked for a sign-in that the launcher never gives).
    /// </summary>
    private static bool IsRepositoryGoneLine(string line) =>
        line.Contains("not found", StringComparison.OrdinalIgnoreCase)
        || line.Contains("Authentication failed", StringComparison.OrdinalIgnoreCase)
        || line.Contains("could not read Username", StringComparison.OrdinalIgnoreCase)
        || line.Contains("does not appear to be a git repository", StringComparison.OrdinalIgnoreCase);

    public static bool HasSource(RunnerProfile p) => Directory.Exists(Path.Combine(SourceDir(p), ".git"));

    /// <summary>The branch a custom runner is built from, or null for the repository's default branch (or a name git would misread).</summary>
    internal static string? BranchOf(RunnerProfile p) =>
        p.IsCustom && !string.IsNullOrWhiteSpace(p.Branch) && GitBranch.IsValidName(p.Branch.Trim()) ? p.Branch.Trim() : null;

    /// <summary>What <c>git ls-remote</c> asks for to see a runner's newest commit: its branch, or the default branch (HEAD).</summary>
    internal static string RemoteRef(RunnerProfile p) => BranchOf(p) is { } branch ? $"refs/heads/{branch}" : "HEAD";

    // Removing a custom slot deliberately keeps its checkout. Never assume it belongs to the
    // next repository assigned to that slot. Ask Git locally and keep remote URLs out of logs.
    internal static async Task<string?> CustomSourceProblemAsync(RunnerProfile p, CancellationToken ct = default)
    {
        if (!p.IsCustom || LinkedExe(p) != null) return null;
        var url = p.GitUrl;
        if (string.IsNullOrWhiteSpace(url)) return "Set this Custom Runner's GitHub URL in Settings first.";
        var dir = SourceDir(p);
        if (!HasSource(p))
        {
            try
            {
                if (!File.Exists(dir) && (!Directory.Exists(dir) || !Directory.EnumerateFileSystemEntries(dir).Any()))
                    return null;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
            return "This Custom Runner folder is occupied and has no usable Git checkout. " +
                "Keep your files by renaming the folder before using Update Source: " + dir;
        }

        var origin = (await ProcessRunner.RunAndCaptureAsync("git", "remote get-url --all origin", dir, ct)).Trim();
        ct.ThrowIfCancellationRequested();
        if (url != p.GitUrl || dir != SourceDir(p)) return "The Custom Runner changed. Try again.";
        if (origin.Length == 0 || origin.Contains('\n'))
            return "Could not verify a single Git origin for this Custom Runner. Check Git and the checkout in " + dir;
        if (SameRepository(url, origin)) return null;
        return "This Custom Runner's Git origin differs from the URL in Settings. Restore the previous URL or " +
            "rename the folder to keep it, then use Update Source to download a fresh copy: " + dir;
    }

    private static bool SameRepository(string configured, string origin)
    {
        // Settings removes the trailing slash and .git. GitHub owner and repository names ignore
        // case. On other hosts (and for local paths), distinct names can be separate repositories.
        static string Normalize(string value)
        {
            value = value.Trim().TrimEnd('/');
            if (!value.StartsWith("https://github.com/", StringComparison.OrdinalIgnoreCase)) return value;
            if (value.EndsWith(".git", StringComparison.OrdinalIgnoreCase)) value = value[..^4];
            return value.ToUpperInvariant();
        }
        return Normalize(configured) == Normalize(origin);
    }

    private static bool CanUpdateSource(RunnerProfile p, string dir, Action<string> log)
    {
        if (string.IsNullOrWhiteSpace(p.Id) || p.Id.EndsWith('.') || p.Id.EndsWith(' ')
            || p.Id.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || !Path.IsPathFullyQualified(dir))
        {
            log("[!!] Invalid runner source folder. Check the runner ID and the runners folder in Settings.");
            return false;
        }
        for (var part = new DirectoryInfo(Path.Combine(dir, ".git")); part != null; part = part.Parent)
        {
            if (part.LinkTarget == null && (!part.Exists || (part.Attributes & FileAttributes.ReparsePoint) == 0)) continue;
            log("[!!] Cannot update a linked source folder: " + part.FullName);
            return false;
        }
        if (!File.Exists(dir) && (!Directory.Exists(dir) || Directory.Exists(Path.Combine(dir, ".git"))
            || !Directory.EnumerateFileSystemEntries(dir).Any()))
            return true;
        if (RunnerCleanup.IsKeptLeftover(dir))
        {
            // Left by an uninstall that kept saves, data or mods. The checkout is put beside them; they are not touched.
            log("[ok] Keeping the saves, data and mods in " + dir + ". The source is put beside them.");
            return true;
        }
        log("[!!] The source location is already in use and has no Git checkout. Your files are unchanged. " +
            "If it is left over from an uninstall, delete it under Settings > Storage, or move or rename it, then try again: " + dir);
        return false;
    }

    /// <summary>
    /// Moves a fresh checkout into a folder that holds only kept player files. Nothing already there is replaced: a name
    /// that clashes (other than an empty folder) stops the move and leaves everything as it was.
    /// </summary>
    private static bool MergeCheckout(string staging, string dir, Action<string> log)
    {
        var names = Directory.EnumerateFileSystemEntries(staging).Select(e => Path.GetFileName(e)).ToList();
        var clash = names.Where(n =>
        {
            var target = Path.Combine(dir, n);
            if (File.Exists(target)) return true;
            return Directory.Exists(target) && Directory.EnumerateFileSystemEntries(target).Any();
        }).ToList();
        if (clash.Count > 0)
        {
            log("[!!] The source folder has files with the same names as the download: " + string.Join(", ", clash) +
                ". Your files are unchanged. Move them before trying again.");
            return false;
        }
        foreach (var name in names)
        {
            var from = Path.Combine(staging, name);
            var to = Path.Combine(dir, name);
            if (Directory.Exists(to)) Directory.Delete(to);   // an empty folder only, checked above
            if (Directory.Exists(from)) Directory.Move(from, to);
            else File.Move(from, to);
        }
        return true;
    }

    private static async Task<bool> SwitchSourceRevisionAsync(string dir, string target, Action<string> log, CancellationToken ct)
    {
        // A reset also clears the index. Never unstage the user's work, even on unrelated files.
        if (await ProcessRunner.RunAsync("git", "diff --cached --quiet HEAD --", dir, log, ct) != 0)
        {
            log("[!!] Could not update the source. Check the Git output and any staged changes in " + dir);
            return false;
        }
        // A file edited and then restored by hand has a new timestamp. Refresh the index's file
        // information so --keep can distinguish that case from a conflicting local change.
        if (await ProcessRunner.RunAsync("git", "update-index -q --refresh", dir, log, ct) == 0
            && await ProcessRunner.RunAsync("git", $"reset --keep {target}", dir, log, ct) == 0) return true;
        log("[!!] Could not update the source. Check the Git output above for conflicting local changes.");
        return false;
    }

    private static async Task<bool> CloneSourceAsync(RunnerProfile p, string dir, string? branch, Action<string> log, CancellationToken ct)
    {
        // A missing .git is not proof that a folder was left behind by an earlier download.
        // Stage beside the destination so a failed or cancelled clone never needs to clean it.
        var wasEmpty = Directory.Exists(dir);
        var staging = dir + "." + Guid.NewGuid().ToString("N") + ".partial";
        Directory.CreateDirectory(Path.GetDirectoryName(dir)!);
        try
        {
            var branchArg = string.IsNullOrWhiteSpace(branch) ? "" : $"--branch \"{branch}\" ";
            if (await ProcessRunner.RunAsync("git", $"clone --depth 1 {branchArg}-- \"{p.GitUrl}\" \"{staging}\"", null, log, ct) != 0)
            {
                log("[!!] git clone failed. Check the repository URL and branch. The launcher never asks for a GitHub login.");
                return false;
            }
            ct.ThrowIfCancellationRequested();
            if (!CanUpdateSource(p, dir, log)) return false;
            if (Directory.Exists(dir) && Directory.EnumerateFileSystemEntries(dir).Any())
                return MergeCheckout(staging, dir, log);   // kept leftovers: never deleted
            if (wasEmpty && Directory.Exists(dir)) Directory.Delete(dir);  // never recursive
            Directory.Move(staging, dir);
            return true;
        }
        finally
        {
            try { if (Directory.Exists(staging)) DeleteDirectorySafe(staging); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            { log("[!] Could not remove the partial download: " + staging); }
        }
    }

    /// <summary>Short git revision of the downloaded source, or "" if there is none.</summary>
    public async Task<string> GetSourceVersionAsync(RunnerProfile p, CancellationToken ct = default)
    {
        if (!HasSource(p) || await CustomSourceProblemAsync(p, ct) != null) return "";
        try { return await GetHeadAsync(SourceDir(p), ct); }
        catch { return ""; }
    }

    /// <summary>
    /// Downloads or updates the runner's source with git only. Nothing from the runner is built or run,
    /// so the new code can be reviewed before <see cref="BuildAsync"/> is clicked.
    /// Returns true when the source is there and current.
    /// </summary>
    public async Task<bool> UpdateSourceAsync(
        RunnerProfile p, Action<string> log, bool reviewStep = true, CancellationToken ct = default)
    {
        if (RefuseLinked(p, log)) return false;
        // With Review Before Build off this is only the first half of Install / Update: say nothing about reviewing.
        var notBuilt = reviewStep ? " Nothing was built." : "";
        // Only git is needed here; the build tools are installed by BuildAsync.
        log($"=== {p.Name}: checking git ===");
        foreach (var dependency in p.Dependencies.Where(d =>
                     string.Equals(d.Check, "command:git", StringComparison.OrdinalIgnoreCase)))
        {
            if (!await Platform.EnsureDependencyAsync(dependency, log, ct)) return false;
        }

        var dir = SourceDir(p);
        if (!CanUpdateSource(p, dir, log)) return false;
        if (await CustomSourceProblemAsync(p, ct) is { } problem)
        {
            log("[!!] " + problem);
            return false;
        }
        var before = "";
        if (HasSource(p))
        {
            before = await GetHeadAsync(dir, ct, full: true);
            log(reviewStep ? "=== Updating source (download only, nothing is built) ===" : "=== Updating source ===");
            // Do not overwrite local work when the new revision changes the same files.
            if (await ProcessRunner.RunAsync("git", "fetch --prune origin", dir, log, ct) != 0)
            {
                log("[!!] git fetch failed.");
                return false;
            }
            string upstream;
            if (BranchOf(p) is { } branch)
            {
                // The source was downloaded with its default branch only (clone --depth 1), so a branch chosen later is
                // fetched by name: its newest commit, into origin/<branch>, which the source then moves to.
                log($"=== Branch {branch} ===");
                if (await ProcessRunner.RunAsync("git", $"fetch --depth 1 origin \"+refs/heads/{branch}:refs/remotes/origin/{branch}\"", dir, log, ct) != 0)
                {
                    log($"[!!] The branch {branch} could not be downloaded. Check its name under Edit runner.");
                    return false;
                }
                upstream = $"origin/{branch}";
            }
            else
            {
                // Determine the upstream tracking branch (e.g. origin/main or origin/master)
                var trackResult = await ProcessRunner.RunAndCaptureAsync("git", "rev-parse --abbrev-ref --symbolic-full-name @{u}", dir, ct);
                upstream = string.IsNullOrWhiteSpace(trackResult) ? "origin/HEAD" : trackResult.Trim();
            }
            if (!await SwitchSourceRevisionAsync(dir, upstream, log, ct)) return false;
        }
        else
        {
            log(reviewStep ? "=== Downloading source (nothing is built) ===" : "=== Downloading source ===");
            if (!await CloneSourceAsync(p, dir, p.Branch, log, ct)) return false;
        }

        var after = await GetHeadAsync(dir, ct, full: true);
        var shortAfter = after.Length > 7 ? after[..7] : after;
        if (before == "")
        {
            log($"[ok] Source downloaded ({shortAfter}).{notBuilt}");
        }
        else if (string.Equals(before, after, StringComparison.OrdinalIgnoreCase))
        {
            log($"[ok] Source is already up to date ({shortAfter}). Nothing new was downloaded.");
            return true;
        }
        else
        {
            var shortBefore = before.Length > 7 ? before[..7] : before;
            log($"[ok] Source updated {shortBefore} -> {shortAfter}.{notBuilt} New commits:");
            var commits = await ProcessRunner.RunAndCaptureAsync(
                "git", $"log --oneline --no-decorate -n 30 {before}..{after}", dir, ct);
            foreach (var line in commits.Split('\n', StringSplitOptions.RemoveEmptyEntries))
                log("    " + line.TrimEnd());
            var stat = await ProcessRunner.RunAndCaptureAsync("git", $"diff --shortstat {before} {after}", dir, ct);
            if (!string.IsNullOrWhiteSpace(stat)) log("   " + stat.Trim());
        }

        if (reviewStep) log($"Review the source in {dir}, then click 'Build'.");
        return true;
    }

    /// <summary>
    /// "Install / Update" (Review Before Build off): downloads or updates the source, then builds it.
    /// Returns true when the runner is built and ready to launch.
    /// </summary>
    public async Task<bool> InstallOrUpdateAsync(
        RunnerProfile p, AppConfig config, Action<string> log, CancellationToken ct = default) =>
        await UpdateSourceAsync(p, log, reviewStep: false, ct) && await BuildAsync(p, config, log, ct);

    /// <summary>
    /// Builds the source that is already on disk. The runner's source is not updated here
    /// (use <see cref="UpdateSourceAsync"/>), so only code that could be reviewed beforehand is built.
    /// Returns true when the runner is built and ready to launch.
    /// </summary>
    public async Task<bool> BuildAsync(
        RunnerProfile p, AppConfig config, Action<string> log, CancellationToken ct = default)
    {
        if (RefuseLinked(p, log)) return false;
        if (!HasSource(p))
        {
            log($"[!!] {p.Name} has no source yet. Click 'Update Source' first.");
            return false;
        }

        if (await CustomSourceProblemAsync(p, ct) is { } problem)
        {
            log("[!!] " + problem);
            return false;
        }

        // 1) Requirements (git, build tools, rust ...)
        log($"=== {p.Name}: checking requirements ===");
        if (!await Platform.EnsureBuildRequirementsAsync(p, log, ct)) return false;

        var dir = SourceDir(p);
        var after = await GetHeadAsync(dir, ct);
        // Windows 10: a runner built before the launcher added the Agility SDK exports is built
        // again, though its source did not change (AgilityService).
        // A release installed for this runner does not count here: only the exe built from source does.
        bool Built() => File.Exists(SourceExePath(p));
        var missingWindows10Support = AgilityService.Needed && Built() && !AgilityService.HasExports(SourceExePath(p));
        if (Built() && !missingWindows10Support &&
            config.InstalledVersions.TryGetValue(p.Id, out var built) &&
            string.Equals(built, after, StringComparison.OrdinalIgnoreCase))
        {
            log($"Already built from this source ({after}).");
            // (A failed download is said in the log; the launch tries again.)
            await AgilityService.EnsureRuntimeAsync(SourceExePath(p), log, ct);
            if (!await InstallBuiltVodkaShadersAsync(p, dir, log, ct)) return false;
            UseSourceBuild(p, log);
            return true;
        }
        if (missingWindows10Support)
            log("Windows 10: this runner was built without the D3D12 Agility SDK; building it again.");

        // 2) Build
        log($"=== Building {after} from the local source (this can take several minutes) ===");
        string? bogdyOutput = null;
        var buildStart = DateTime.UtcNow;
        if (!await Platform.RunBuildCommandsAsync(p, dir, log, ct)) return false;

        if (p.Id == "victory-bogdy")
        {
            if (BogdyBuild.RelativeExe(dir, bogdyOutput) is not { } relative)
            {
                log(@"[!!] BUILD_AMD.ps1 did not report a usable victory-amd.exe under build\artifacts. Check the build log.");
                return false;
            }
            File.WriteAllText(ExeMarkerPath(p), relative);
            log($"[ok] Found the built exe: {relative}.");
        }
        else if (!Built())
        {
            // The build may have made the exe under another name (larp.exe, a custom name): use the new one.
            if (DetectBuiltExe(p, buildStart, log) is { } detected)
            {
                File.WriteAllText(ExeMarkerPath(p), detected);
                log($"[ok] Found the built exe: {detected}. It is used from now on.");
            }
        }
        if (!Built())
        {
            log($"[!!] Build finished, but '{p.Exe}' was not found.");
            return false;
        }

        if (AgilityService.Needed)
        {
            if (AgilityService.HasExports(SourceExePath(p)))
                await AgilityService.EnsureRuntimeAsync(SourceExePath(p), log, ct);
            else
                log("[!!] Windows 10: the built runner has no D3D12 Agility SDK exports; it may fail with " +
                    "\"the device supports SM 0x65 only\" (not a Rust/cargo runner?).");
        }

        if (!await InstallBuiltVodkaShadersAsync(p, dir, log, ct)) return false;
        config.InstalledVersions[p.Id] = after;
        UseSourceBuild(p, log);
        log(p.IsCustom
            ? $"[ok] {p.Name} compiled ({after}). Check the project's instructions for additional files such as replacement shaders and runtime libraries."
            : $"[ok] {p.Name} is ready ({after}).");
        return true;
    }

    private static Task<bool> InstallBuiltVodkaShadersAsync(RunnerProfile p, string source, Action<string> log, CancellationToken ct)
    {
        var output = Path.GetDirectoryName(SourceExePath(p))!;
        if (p.Id == "vodka-rdna") return VodkaShaderPack.InstallRdnaAsync(source, output, log, ct);
        if (p.Id == "vodka") return Task.FromResult(VodkaShaderPack.Install(Path.Combine(source, "target", "shader-replace"), output, source, log));
        return Task.FromResult(true);
    }

    /// <summary>After a build from source, Launch Game starts the build instead of an installed release (which stays).</summary>
    private static void UseSourceBuild(RunnerProfile p, Action<string> log)
    {
        if (ReadRelease(p) is not { Active: true } r) return;
        try
        {
            WriteRelease(p, r with { Active = false });
            log($"Launch Game now starts the build from source. Release {r.Tag} stays in {ReleaseDir(p)}; Install Release uses it again.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            log("[!!] Could not switch from the installed release to the build: " + ex.Message);
        }
    }

    private static async Task<string> GetHeadAsync(string dir, CancellationToken ct, bool full = false)
    {
        var lines = new List<string>();
        var code = await ProcessRunner.RunAsync(
            "git", full ? "rev-parse HEAD" : "rev-parse --short HEAD", dir, s => { lock (lines) lines.Add(s); }, ct);

        lock (lines) return code == 0 ? (lines.FirstOrDefault()?.Trim() ?? "") : "";
    }
}
