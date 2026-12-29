// SPDX-License-Identifier: GPL-2.0-only
using System.IO.Compression;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>The runners the Larp Based page installs and plays.</summary>
public enum CnfRunner { Original, Community, Vodka, MiniXs, VodkaRdna, Gimzzy, Bogdy, Lmb }

/// <summary>
/// One downloadable build of a runner. Label: what Install old shows (the tag, and for Larpcity the platform and the zip
/// kind). Platform: "Windows" or "Linux" for Larpcity, "" for the original CNF. Update: the small UPDATE zip, which only
/// goes over an installed FULL build of the same platform. UpdateUrl: on a FULL build, the UPDATE zip of the same
/// release and platform, null when there is none.
/// </summary>
public sealed record CnfBuild(string Tag, string Label, string Url, bool Prerelease,
    string Platform = "", bool Update = false, string? UpdateUrl = null);

/// <summary>
/// What the CNF page does with the release lists of the original CNF (git.gtahub.st/recklessfish/CNF-Larp) and Larpcity
/// (git.larpcity.xyz/larpcity/larp), with their zips and with the game's settings.ini. Nothing here touches the window, so it
/// is tested on its own.
/// </summary>
public static partial class CnfService
{
    public const string ZipName = "larp.zip";

    /// <summary>The zip of a VODKA release (git.gtahub.st/skuza/vodka): vodka.exe and its files at the top, no wrapping folder and no bin\.</summary>
    public const string VodkaZipName = "vodka-win64.zip";

    /// <summary>Vodka-RDNA (VGLALALA/vodka-rdna): VODKA for AMD Radeon cards, released as a zip of the same layout.</summary>
    public const string VodkaRdnaZipName = "vodka-rdna-win64.zip";

    /// <summary>MiniXS (github.com/Androtim/MiniXS) is released as the bare exe, with MiniXS.exe.sha256 beside it; no zip.</summary>
    public const string MiniXsExe = "MiniXS.exe";

    /// <summary>The download of the asset of a release called exactly <paramref name="name"/> (any case); "" when there is none.</summary>
    public static string NamedAssetUrl(JsonElement release, string name)
    {
        if (!release.TryGetProperty("assets", out var assets) || assets.ValueKind != JsonValueKind.Array) return "";
        foreach (var asset in assets.EnumerateArray())
            if (string.Equals(Text(asset, "name"), name, StringComparison.OrdinalIgnoreCase)) return Text(asset, "browser_download_url");
        return "";
    }

    /// <summary>The hash a MiniXS.exe.sha256 holds ("hash  MiniXS.exe" or only the hash), lower case; "" when it holds none.</summary>
    public static string ParseSha256(string text)
    {
        var first = (text ?? "").Split([' ', '\t', '\r', '\n', '*'], StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? "";
        return first.Length == 64 && first.All(Uri.IsHexDigit) ? first.ToLowerInvariant() : "";
    }

    /// <summary>
    /// How MiniXS.exe is started: "play" with the console profile, and the cache and data folders in its own folder.
    /// Its upscaler runtimes are found by itself (get-dlss, get-fsr), so only these two folders are set.
    /// </summary>
    public static CnfStart PlanMiniXsStart(string folder, string gameExe, bool seriesS, string resolution = "default", bool watchdogOff = false,
        IReadOnlyDictionary<string, bool>? choices = null, IEnumerable<VodkaOption>? switches = null)
    {
        var home = folder.TrimEnd('\\', '/');
        var environment = new Dictionary<string, string?>
        {
            ["LARP_CACHE_DIR"] = home + "\\cache",
            ["LARP_DATA_DIR"] = home + "\\data",
        };
        ApplyPerformanceOptions(environment, switches ?? [], choices);
        ApplyResolution(environment, resolution);
        ApplyTitleWatchdog(environment, watchdogOff);
        return new CnfStart($"play \"{gameExe}\" --series-{(seriesS ? "s" : "x")}", environment, "", "");
    }

    /// <summary>
    /// A problem with the game's settings.ini that leaves a black screen: an upscaler (or frame generation) is chosen, but its
    /// runtime files are not beside the exe. The game then draws at the reduced size and has nothing to scale it up with.
    /// <paramref name="ini"/> holds the file's values, <paramref name="exists"/> tells whether a file under the runner's folder
    /// (relative, with \ or /) is there. Null when nothing is wrong.
    /// </summary>
    public static string? UpscalerProblem(IReadOnlyDictionary<string, string> ini, Func<string, bool> exists)
    {
        static string Value(IReadOnlyDictionary<string, string> d, string key) => d.TryGetValue(key, out var v) ? v.Trim().ToLowerInvariant() : "default";
        var upscaler = Value(ini, "upscaler");
        var files = new Dictionary<string, (string File, string Name, string Runtime)>
        {
            ["dlss"] = (@"dlss\nvngx_dlss.dll", "DLSS", "DLSS"),
            ["fsr"] = (@"fsr\amd_fidelityfx_loader_dx12.dll", "FSR", "FSR"),
            ["xess"] = (@"xess\libxess.dll", "XeSS", "XeSS"),
        };
        if (files.TryGetValue(upscaler, out var f) && !exists(f.File))
            return $"settings.ini asks for the {f.Name} upscaler, but its files are not installed, so the screen can stay black. Install {f.Runtime} under Runtime, or set Upscaler to Off in Game settings.";
        if (WantsDlssFrameGeneration(ini) && !exists(@"streamline\sl.interposer.dll"))
            return "settings.ini turns on frame generation, but Streamline is not installed, so it cannot run. Install Streamline under Runtime, or set Frame generation to Off in Game settings.";
        return null;
    }

    /// <summary>Whether VODKA's settings.ini asks for NVIDIA DLSS frame generation, the one thing Streamline is there for.</summary>
    public static bool WantsDlssFrameGeneration(IReadOnlyDictionary<string, string> ini)
    {
        static string Value(IReadOnlyDictionary<string, string> d, string key) => d.TryGetValue(key, out var v) ? v.Trim().ToLowerInvariant() : "default";
        return Value(ini, "frame_generation") is not ("default" or "off" or "") && Value(ini, "frame_generator") is "default" or "dlss";
    }

    /// <summary>The picture size VODKA and MiniXS start with: "ultrawide" is the monitor's own shape, "default" leaves the game's saved setting alone.</summary>
    public static void ApplyResolution(Dictionary<string, string?> environment, string resolution)
    {
        if (string.IsNullOrWhiteSpace(resolution) || resolution == "default") return;
        if (resolution == "ultrawide") environment["LARP_ULTRAWIDE"] = "1";
        else environment["LARP_RESOLUTION"] = resolution;
    }

    /// <summary>
    /// The title's 30-second watchdog ends the run when its main loop stands still that long, as a crash at +0x23cf683
    /// ("write 0x0"). It stays on unless the player turns it off for the runner (<paramref name="off"/>): then
    /// LARP_TITLE_WATCHDOG=0 lets a long stall (the card busy past 30 s, as at the start of Jack of Clubs) pass, but a
    /// card that is really hung leaves the game frozen instead of closed. With it on nothing is set, so a
    /// LARP_TITLE_WATCHDOG the launcher was started with still reaches the runner.
    /// </summary>
    public static void ApplyTitleWatchdog(IDictionary<string, string?> environment, bool off)
    {
        if (off) environment["LARP_TITLE_WATCHDOG"] = "0";
    }

    /// <summary>The runner exe inside a runner's zip, relative to the runner's folder.</summary>
    public const string VodkaExe = "vodka.exe";

    private static string Text(JsonElement el, string name) =>
        el.ValueKind == JsonValueKind.Object && el.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";

    /// <summary>The larp.zip of a release (else its first zip); "" when there is none.</summary>
    public static string AssetUrl(JsonElement release) => AssetUrl(release, ZipName);

    /// <summary>The zip of a release called <paramref name="zipName"/> (else its first zip); "" when there is none.</summary>
    public static string AssetUrl(JsonElement release, string zipName)
    {
        if (!release.TryGetProperty("assets", out var assets) || assets.ValueKind != JsonValueKind.Array) return "";
        var fallback = "";
        foreach (var asset in assets.EnumerateArray())
        {
            var name = Text(asset, "name");
            var url = Text(asset, "browser_download_url");
            if (url.Length == 0 || !name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)) continue;
            if (string.Equals(name, zipName, StringComparison.OrdinalIgnoreCase)) return url;
            if (fallback.Length == 0) fallback = url;
        }
        return fallback;
    }

    private static bool IsTrue(JsonElement el, string name) =>
        el.ValueKind == JsonValueKind.Object && el.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.True;

    /// <summary>
    /// The builds of a Larpcity release, as its release page has them: "Windows FULL" (-windows-nvidia-FULL.zip, else
    /// -windows-FULL.zip) and "Linux FULL" (a FULL zip named for Linux), each followed by its "UPDATE" zip (the same name
    /// ending in -UPDATE.zip) when the release has one. The AMD builds are left out.
    /// </summary>
    public static List<CnfBuild> CommunityBuilds(JsonElement release)
    {
        var builds = new List<CnfBuild>();
        var tag = Text(release, "tag_name");
        if (tag.Length == 0 || IsTrue(release, "draft")) return builds;
        if (!release.TryGetProperty("assets", out var assets) || assets.ValueKind != JsonValueKind.Array) return builds;
        string? nvidia = null, windows = null, linux = null;
        var byName = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var asset in assets.EnumerateArray())
        {
            var name = Text(asset, "name");
            var url = Text(asset, "browser_download_url");
            if (url.Length == 0) continue;
            byName[name] = url;
            if (!name.EndsWith("FULL.zip", StringComparison.OrdinalIgnoreCase)) continue;
            if (name.Contains("amd", StringComparison.OrdinalIgnoreCase)) continue;
            if (name.EndsWith("-windows-nvidia-FULL.zip", StringComparison.OrdinalIgnoreCase)) nvidia ??= url;
            else if (name.EndsWith("-windows-FULL.zip", StringComparison.OrdinalIgnoreCase)) windows ??= url;
            else if (name.Contains("linux", StringComparison.OrdinalIgnoreCase)) linux ??= url;
        }
        var pre = IsTrue(release, "prerelease");
        void Add(string platform, string? full)
        {
            if (full == null) return;
            var update = UpdateUrl(full, byName);
            builds.Add(new CnfBuild(tag, $"{tag} {platform} FULL", full, pre, platform, UpdateUrl: update));
            if (update != null) builds.Add(new CnfBuild(tag, $"{tag} {platform} UPDATE", update, pre, platform, Update: true));
        }
        Add("Windows", nvidia ?? windows);
        Add("Linux", linux);
        return builds;
    }

    /// <summary>The UPDATE zip that belongs to a FULL zip: the same file name ending in -UPDATE.zip, or null.</summary>
    private static string? UpdateUrl(string fullUrl, Dictionary<string, string> byName)
    {
        const string full = "-FULL.zip";
        var fullName = Uri.UnescapeDataString(fullUrl[(fullUrl.LastIndexOf('/') + 1)..]);
        if (!fullName.EndsWith(full, StringComparison.OrdinalIgnoreCase)) return null;
        return byName.GetValueOrDefault(fullName[..^full.Length] + "-UPDATE.zip");
    }

    /// <summary>
    /// What Install last takes for Larpcity: the Windows FULL build of the newest release (prereleases left out; the
    /// list is newest first, as GitHub gives it). <paramref name="linux"/>: the Linux build of that version comes first,
    /// the one in the release itself or in its Linux prerelease ("v1.2.3-linux.1" for "v1.2.3"). Both are the same
    /// Windows program started through Proton; the Linux one is the build its makers tested there.
    /// </summary>
    public static CnfBuild? PickCommunityLatest(JsonElement releases, bool linux)
    {
        if (releases.ValueKind != JsonValueKind.Array) return null;
        var all = releases.EnumerateArray().ToList();
        static CnfBuild? Full(JsonElement release, string platform) =>
            CommunityBuilds(release).FirstOrDefault(b => b.Platform == platform && !b.Update);
        foreach (var release in all)
        {
            if (IsTrue(release, "prerelease")) continue;
            var windows = Full(release, "Windows");
            if (windows == null) continue;
            if (!linux) return windows;
            if (Full(release, "Linux") is { } own) return own;
            foreach (var other in all)
            {
                var tag = Text(other, "tag_name");
                if (!tag.StartsWith(windows.Tag + "-linux", StringComparison.OrdinalIgnoreCase)) continue;
                if (Full(other, "Linux") is { } build) return build;
            }
            return windows;
        }
        return null;
    }

    /// <summary>
    /// True when the folder holds a Larpcity install that the <paramref name="platform"/> UPDATE zip can go over:
    /// bin\larp.exe, the folders only the FULL zip carries (bin\dlss, bin\fsr and bin\D3D12, each with a .dll), and a
    /// BUILD.txt whose first line names a build of that platform ("LarpCity v1.2.4 - Windows NVIDIA (FULL)",
    /// "LarpCity v1.2.6-linux-rc.2 - Linux/Proton [Test] (UPDATE)"). Install old can put another build in the folder, so
    /// the build is read from BUILD.txt, which every zip replaces, and not from the tag.
    /// </summary>
    public static bool CommunityCanUpdate(string folder, string platform)
    {
        try
        {
            var buildFile = FindEntry(folder, "BUILD.txt");
            if (buildFile == null || !File.Exists(buildFile)) return false;
            var first = File.ReadLines(buildFile).FirstOrDefault() ?? "";
            if (first.Contains("AMD", StringComparison.OrdinalIgnoreCase)) return false;
            var isLinux = first.Contains("Linux", StringComparison.OrdinalIgnoreCase);
            if (platform == "Linux" ? !isLinux : isLinux || !first.Contains("Windows", StringComparison.OrdinalIgnoreCase)) return false;
            var bin = FindEntry(folder, "bin");
            if (bin == null || FindEntry(bin, "larp.exe") is not { } exe || !File.Exists(exe)) return false;
            foreach (var name in new[] { "dlss", "fsr", "D3D12" })
            {
                var dir = FindEntry(bin, name);
                if (dir == null || !Directory.Exists(dir) || !Directory.EnumerateFiles(dir, "*.dll").Any()) return false;
            }
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    /// <summary>The path of <paramref name="name"/> in <paramref name="folder"/> under any spelling (the zips are made for Windows), or null.</summary>
    private static string? FindEntry(string folder, string name)
    {
        if (!Directory.Exists(folder)) return null;
        var spelled = ExistingName(folder, name);
        var path = Path.Combine(folder, spelled);
        return File.Exists(path) || Directory.Exists(path) ? path : null;
    }

    /// <summary>
    /// The VODKA release a folder holds, as its tag ("v0.7.5"), from the first "## 0.7.5 - ..." heading of the
    /// CHANGELOG.md that every VODKA zip replaces: right also after a release was unpacked by hand, which the tag the
    /// launcher noted at its own install is not. "" without that file or heading.
    /// </summary>
    public static string InstalledVodkaTag(string folder)
    {
        try
        {
            var changelog = FindEntry(folder, "CHANGELOG.md");
            if (changelog == null || !File.Exists(changelog)) return "";
            foreach (var line in File.ReadLines(changelog).Take(200))
            {
                if (!line.StartsWith("## ", StringComparison.Ordinal)) continue;
                var match = ChangelogVersion().Match(line);
                return match.Success ? "v" + match.Groups[1].Value : "";
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
        return "";
    }

    [GeneratedRegex(@"^##\s+v?(\d+(?:\.\d+)+)(?![\d.])")]
    private static partial Regex ChangelogVersion();

    /// <summary>
    /// The user's files: saves and settings (data), mods, and the options the scripts and the game read. An install or
    /// update never overwrites one that is there already; it only adds what is missing.
    /// </summary>
    public static bool IsKeptFile(string relative)
    {
        var r = relative.Replace('\\', '/').TrimStart('/');
        return r.StartsWith("data/", StringComparison.OrdinalIgnoreCase)
            || r.StartsWith("mods/", StringComparison.OrdinalIgnoreCase)
            || r.Equals("options.ini", StringComparison.OrdinalIgnoreCase)
            || r.Equals("controls.ini", StringComparison.OrdinalIgnoreCase)
            || r.Equals("game-dir.txt", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// What an uninstall keeps at the top of a runner's folder besides <see cref="IsKeptFile"/>: the player's mod setup,
    /// which mods and VISE put beside the exe and which no runner release brings back. VISE (its files, its loader
    /// xinput1_4.dll and their backups), plugins, scripts, packages, profiles, Leonida Exchange and its history and backups,
    /// companion programs, and every .ini (key bindings, VISE's and the mods' settings).
    /// <paramref name="usedByFork"/>: a runner of the player's based on this one (VODKA Linux) runs from this folder; its
    /// runtimes (D3D12, DLSS, FSR, XeSS, Streamline, SDL3) stay too, as that runner needs them.
    /// </summary>
    public static bool IsKeptOnUninstall(string name, bool directory, bool usedByFork = false)
    {
        if (IsKeptFile(directory ? name + "/" : name)) return true;
        var n = name.ToLowerInvariant();
        if (directory)
            return n is "plugins" or "scripts" or "packages" or "profiles" or "leonidaexchange" or "leonida-backups" or "mfg"
                   || n.StartsWith("companion-", StringComparison.Ordinal) || n.StartsWith("vise-backup", StringComparison.Ordinal)
                   || usedByFork && n is "d3d12" or "dlss" or "fsr" or "xess" or "streamline" or "streamline-off";
        return n.EndsWith(".ini", StringComparison.Ordinal)
               || n.StartsWith("vise", StringComparison.Ordinal) || n.StartsWith(".vise", StringComparison.Ordinal)
               || n.StartsWith("xinput1_4.dll", StringComparison.Ordinal)
               || n.StartsWith("leonidaexchange.history", StringComparison.Ordinal)
               || usedByFork && n is "sdl3.dll" or "sdl3-license.txt";
    }

    /// <summary>
    /// Uninstall of a runner: what goes in its folder are the entries at the top that are not the player's: the exe, bin,
    /// cache, logs, the runtimes... Saves and settings (data), mods and the player's mod setup stay
    /// (<see cref="IsKeptOnUninstall"/>), and so does every entry holding a file a mod installed
    /// (<paramref name="modFiles"/>, from the PortWatch install record), so installing the runner again finds them.
    /// Full paths; none when the folder is not there.
    /// </summary>
    public static IReadOnlyList<string> UninstallEntries(string folder, IEnumerable<string>? modFiles = null, bool usedByFork = false)
    {
        if (!Directory.Exists(folder)) return [];
        var root = Path.GetFullPath(folder).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
        // The top entries of the folder that hold a mod's file: "plugins/x.asi" keeps "plugins", "hid.dll" keeps itself.
        var holdsMod = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var file in modFiles ?? [])
        {
            string full;
            try { full = Path.GetFullPath(file); }
            catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException) { continue; }
            if (!full.StartsWith(root, StringComparison.Ordinal)) continue;
            holdsMod.Add(full[root.Length..].Split(Path.DirectorySeparatorChar)[0]);
        }
        return Directory.EnumerateFileSystemEntries(folder)
            .Where(path =>
            {
                var name = Path.GetFileName(path);
                return !holdsMod.Contains(name) && !IsKeptOnUninstall(name, Directory.Exists(path), usedByFork);
            })
            .OrderBy(path => path, StringComparer.Ordinal)
            .ToList();
    }

    /// <summary>Deletes <see cref="UninstallEntries"/>. A linked folder is refused, not followed.</summary>
    public static void Uninstall(string folder, IEnumerable<string>? modFiles = null, bool usedByFork = false)
    {
        foreach (var path in UninstallEntries(folder, modFiles, usedByFork))
        {
            if (Directory.Exists(path)) RunnerService.DeleteDirectorySafe(path);
            else
            {
                File.SetAttributes(path, FileAttributes.Normal);
                File.Delete(path);
            }
        }
    }

    /// <summary>
    /// Extracts every entry of a zip into the folder, overwriting, except the user's files (<see cref="IsKeptFile"/>)
    /// that are there already; the paths must stay inside it. Returns the number of files written. The zips are made for Windows, where "Bin\larp.exe" and "bin\larp.exe" are one file: a folder or
    /// file that is already there under another spelling is the one written to, so Linux does not end up with both.
    /// </summary>
    public static int ExtractInto(string zipPath, string folder)
    {
        Directory.CreateDirectory(folder);
        var root = Path.GetFullPath(folder);
        var count = 0;
        using var zip = ZipFile.OpenRead(zipPath);
        var wrapper = WrappingFolder(zip.Entries.Select(e => e.FullName));
        foreach (var entry in zip.Entries)
        {
            var name = entry.FullName.Replace('\\', '/').TrimStart('/');
            if (wrapper != null)
            {
                // Loose files next to the wrapping folder (INSTALL-UPDATE.txt of an UPDATE zip) are notes, not the runner.
                if (!name.StartsWith(wrapper + "/", StringComparison.Ordinal)) continue;
                name = name[(wrapper.Length + 1)..];
            }
            var isFolder = name.EndsWith('/');
            var target = root;
            foreach (var part in name.Split('/', StringSplitOptions.RemoveEmptyEntries))
            {
                if (part is "." or ".." || part.Contains(':'))
                    throw new InvalidDataException("unsafe path in the zip: " + entry.FullName);
                target = Path.Combine(target, ExistingName(target, part));
            }
            if (target == root) continue;
            if (isFolder)
            {
                Directory.CreateDirectory(target);
                continue;
            }
            if (IsKeptFile(name) && File.Exists(target)) continue;
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            entry.ExtractToFile(target, overwrite: true);
            count++;
        }
        return count;
    }

    /// <summary>The folder beside a runner's folder that an update is unpacked into before any live file changes.</summary>
    public static string UpdateStagingFolder(string folder) => Path.TrimEndingDirectorySeparator(Path.GetFullPath(folder)) + ".al-update";

    /// <summary>The folder beside a runner's folder that holds the files an update replaced, until it is done.</summary>
    public static string UpdateBackupFolder(string folder) => Path.TrimEndingDirectorySeparator(Path.GetFullPath(folder)) + ".al-backup";

    /// <summary>Written into the staging folder once the whole zip is unpacked there: from then on the update is finished, not redone.</summary>
    private const string UpdateReadyMarker = ".al-update-ready";

    /// <summary>
    /// Installs a zip into a runner's folder without leaving it half updated. The zip is first unpacked whole into a
    /// folder beside it (<see cref="UpdateStagingFolder"/>), so a broken or cut-off zip changes nothing. Then each file
    /// is moved in, the file it replaces going aside (<see cref="UpdateBackupFolder"/>); the user's files
    /// (<see cref="IsKeptFile"/>) that are there stay. If moving fails, the replaced files are put back. An update that
    /// was interrupted (the launcher closed, the PC went off) is finished first: the next call completes it, as its zip
    /// was already unpacked whole. Returns the number of files moved in.
    /// </summary>
    public static int InstallZip(string zipPath, string folder)
    {
        FinishInterruptedUpdate(folder);
        var staging = UpdateStagingFolder(folder);
        if (Directory.Exists(staging)) RunnerService.DeleteDirectorySafe(staging);
        try { ExtractInto(zipPath, staging); }
        catch
        {
            try { RunnerService.DeleteDirectorySafe(staging); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
            throw;
        }
        File.WriteAllText(Path.Combine(staging, UpdateReadyMarker), "");
        try
        {
            return MoveStagedIn(folder);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            // Put the old files back; when that works too, the update is dropped, else it is finished next time.
            try { RestoreBackup(folder); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                throw new IOException("The update stopped half way. Install or Update again to finish it.", new AggregateException(error, ex));
            }
            try { RunnerService.DeleteDirectorySafe(staging); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
            throw;
        }
    }

    /// <summary>
    /// Finishes an update of <paramref name="folder"/> that was stopped while its files were moved in. A staging folder
    /// without the ready marker (the unpacking itself was stopped) is dropped: no live file was changed yet. True when
    /// there was an update to finish.
    /// </summary>
    public static bool FinishInterruptedUpdate(string folder)
    {
        var staging = UpdateStagingFolder(folder);
        var backup = UpdateBackupFolder(folder);
        if (Directory.Exists(staging) && File.Exists(Path.Combine(staging, UpdateReadyMarker)))
        {
            MoveStagedIn(folder);
            return true;
        }
        if (Directory.Exists(staging)) RunnerService.DeleteDirectorySafe(staging);
        if (Directory.Exists(backup)) RunnerService.DeleteDirectorySafe(backup);
        return false;
    }

    /// <summary>
    /// Moves every file of the staging folder into the runner's folder, the file it replaces going to the backup
    /// folder first. Safe to run again after any interruption: what was moved is no longer in the staging folder.
    /// Both folders are removed at the end.
    /// </summary>
    private static int MoveStagedIn(string folder)
    {
        var root = Path.GetFullPath(folder);
        var staging = UpdateStagingFolder(folder);
        var backup = UpdateBackupFolder(folder);
        Directory.CreateDirectory(root);
        var moved = 0;
        foreach (var dir in Directory.EnumerateDirectories(staging, "*", SearchOption.AllDirectories).OrderBy(d => d.Length))
            Directory.CreateDirectory(LivePath(root, Path.GetRelativePath(staging, dir)));
        foreach (var source in Directory.EnumerateFiles(staging, "*", SearchOption.AllDirectories).ToList())
        {
            var relative = Path.GetRelativePath(staging, source);
            if (relative == UpdateReadyMarker) continue;
            var target = LivePath(root, relative);
            if (IsKeptFile(relative.Replace('\\', '/')) && File.Exists(target))
            {
                File.Delete(source);
                continue;
            }
            if (File.Exists(target))
            {
                var aside = Path.Combine(backup, relative);
                // Already set aside by the run that was interrupted: that copy is the old file, keep it.
                if (File.Exists(aside)) File.Delete(target);
                else
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(aside)!);
                    File.Move(target, aside);
                }
            }
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Move(source, target);
            moved++;
        }
        RunnerService.DeleteDirectorySafe(staging);
        if (Directory.Exists(backup)) RunnerService.DeleteDirectorySafe(backup);
        return moved;
    }

    /// <summary>Puts the files an update set aside back into the runner's folder, replacing the new ones.</summary>
    private static void RestoreBackup(string folder)
    {
        var root = Path.GetFullPath(folder);
        var backup = UpdateBackupFolder(folder);
        if (!Directory.Exists(backup)) return;
        foreach (var aside in Directory.EnumerateFiles(backup, "*", SearchOption.AllDirectories).ToList())
        {
            var target = LivePath(root, Path.GetRelativePath(backup, aside));
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Move(aside, target, overwrite: true);
        }
        RunnerService.DeleteDirectorySafe(backup);
    }

    /// <summary>A path inside the runner's folder, each part spelled as it is there already (see <see cref="ExistingName"/>).</summary>
    private static string LivePath(string root, string relative)
    {
        var target = root;
        foreach (var part in relative.Split(['/', '\\'], StringSplitOptions.RemoveEmptyEntries))
            target = Path.Combine(target, ExistingName(target, part));
        return target;
    }

    /// <summary>
    /// The one folder a zip keeps the whole runner in ("Larp" of the community's full builds: Larp/bin/larp.exe,
    /// Larp/series-s.cmd ...), or null. It is left out when the zip is unpacked, so bin lands in the CNF folder itself.
    /// A zip that only holds bin/... (an update) has no such folder.
    /// </summary>
    public static string? WrappingFolder(IEnumerable<string> entryNames)
    {
        var names = entryNames.Select(n => n.Replace('\\', '/').TrimStart('/')).Where(n => n.Length > 0).ToList();
        if (names.Count == 0) return null;
        // Files at the top next to one folder (INSTALL-UPDATE.txt of an UPDATE zip) do not count.
        names = names.Where(n => n.Contains('/')).ToList();
        if (names.Count == 0) return null;
        var first = names[0].Split('/')[0];
        if (names.Any(n => !n.StartsWith(first + "/", StringComparison.Ordinal))) return null;
        var inside = names.Select(n => n.Length > first.Length ? n[(first.Length + 1)..] : "").ToList();
        return inside.Any(n => n.StartsWith("bin/", StringComparison.OrdinalIgnoreCase)) ? first : null;
    }

    /// <summary>True when the zip holds the runner itself (bin/larp.exe, in its wrapping folder or not), not only parts of it.</summary>
    public static bool HoldsRunner(string zipPath, string exeRelative = "bin/larp.exe")
    {
        using var zip = ZipFile.OpenRead(zipPath);
        var names = zip.Entries.Select(e => e.FullName.Replace('\\', '/')).ToList();
        var wrapper = WrappingFolder(names);
        var exe = (wrapper == null ? "" : wrapper + "/") + exeRelative;
        return names.Any(n => string.Equals(n, exe, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>The name as it is spelled in the folder already (ignoring case), else the name given.</summary>
    private static string ExistingName(string folder, string name)
    {
        if (OperatingSystem.IsWindows() || !Directory.Exists(folder)) return name;
        if (File.Exists(Path.Combine(folder, name)) || Directory.Exists(Path.Combine(folder, name))) return name;
        foreach (var entry in Directory.EnumerateFileSystemEntries(folder))
        {
            var existing = Path.GetFileName(entry);
            if (string.Equals(existing, name, StringComparison.OrdinalIgnoreCase)) return existing;
        }
        return name;
    }

    /// <summary>How larp.exe is started: its arguments (a Windows command line) and the LARP_* variables it reads.</summary>
    public sealed record CnfStart(string Arguments, IReadOnlyDictionary<string, string?> Environment, string FrameRate, string StreamBudget);

    [GeneratedRegex(@"^(default|[1-9][0-9]{0,6})$")]
    private static partial Regex StreamBudget();

    /// <summary>
    /// What bin\launch.ps1 of the runner does, for where there is no PowerShell to run it (Proton): the options of
    /// options.ini (frame_rate: 30, 40 or 60; stream_budget: default or a number of MB), the LARP_* variables and the
    /// arguments of larp.exe. The paths are the ones the runner sees (Windows paths). Throws
    /// <see cref="InvalidDataException"/> for an options.ini the script would refuse too.
    /// </summary>
    /// <remarks><paramref name="performance"/>: the player's switch choices; <paramref name="switches"/>: the runner's
    /// switches they are for (Larpcity's when not given). <paramref name="resolution"/>: LARP_RESOLUTION, never on a
    /// Series X start (Larpcity: the title's 4K backbuffer arena asserts at a custom size there, "int3" at startup).</remarks>
    public static CnfStart PlanStart(string optionsIni, string folder, string gameExe, bool seriesS, bool intro = false, bool watchdogOff = false,
        IReadOnlyDictionary<string, bool>? performance = null, IEnumerable<VodkaOption>? switches = null, string resolution = "default")
    {
        var frameRate = "60";
        var budget = "default";
        foreach (var raw in optionsIni.Split('\n'))
        {
            var t = raw.Split(';', '#')[0].Trim();
            if (t.Length == 0) continue;
            var eq = t.IndexOf('=');
            var key = (eq < 0 ? t : t[..eq]).Trim().ToLowerInvariant();
            var value = eq < 0 ? null : t[(eq + 1)..].Trim().ToLowerInvariant();
            if (value == null || key is not ("frame_rate" or "stream_budget"))
                throw new InvalidDataException("options.ini: not an option: " + raw.Trim());
            if (key == "frame_rate") frameRate = value; else budget = value;
        }
        if (frameRate is not ("30" or "40" or "60"))
            throw new InvalidDataException("options.ini: frame_rate is 30, 40 or 60, not " + frameRate);
        if (!StreamBudget().IsMatch(budget))
            throw new InvalidDataException("options.ini: stream_budget is default or a number of MB (as 2000), not " + budget);

        var home = folder.TrimEnd('\\', '/');
        var environment = new Dictionary<string, string?>
        {
            ["LARP_CACHE_DIR"] = home + "\\cache",
            ["LARP_DATA_DIR"] = home + "\\data",
            ["LARP_FRAME_RATE"] = frameRate,
            ["LARP_DLSS_PATH"] = home + "\\bin\\dlss",
            ["LARP_FSR_PATH"] = home + "\\bin\\fsr",
            ["LARP_DS_TRIGGERS"] = "1",
            ["LARP_PROMPTS"] = "auto",
            ["LARP_TRAINER"] = "1",
        };
        ApplyPerformanceOptions(environment, switches ?? CommunityPerformanceOptions, performance);
        if (seriesS && resolution != "ultrawide") ApplyResolution(environment, resolution);
        ApplyTitleWatchdog(environment, watchdogOff);
        var args = $"run \"{gameExe}\" --execute";
        if (seriesS) args += " --console series-s";
        if (budget != "default") args += " --stream-budget " + budget;
        args += " --";
        if (!intro) args += " -skipToIIS";
        return new CnfStart(args, environment, frameRate, budget);
    }

    /// <summary>
    /// How vodka.exe (VODKA, a larp fork) is started, as its README does: no script, just the LARP_* folders and the arguments
    /// of "vodka.exe run". Its runtimes (dlss, streamline, mfg, fsr) sit beside the exe. The frame rate and the rest are
    /// left to its own settings.ini, so no LARP_FRAME_RATE is set here. The paths are the ones the runner sees.
    /// Without <paramref name="streamline"/> (settings.ini asks for no DLSS frame generation) Streamline and the MFG
    /// Unlocker are left out: under Wine the frame pacer of Streamline's DLSS-G plugin fails at every frame even with
    /// frame generation off ("RSYNC: setDynamicMFGParams failed with status 1"). DLSS upscaling does not go through
    /// Streamline, and Reflex is then the driver's own. LARP_STREAMLINE_DIR names a folder that is not there, so
    /// vodka.exe does not find the one beside it either.
    /// </summary>
    public static CnfStart PlanVodkaStart(string folder, string gameExe, bool seriesS, string resolution = "default", bool streamline = true, bool watchdogOff = false,
        IReadOnlyDictionary<string, bool>? options = null, bool rainFix = true, IEnumerable<VodkaOption>? performance = null)
    {
        var home = folder.TrimEnd('\\', '/');
        var environment = new Dictionary<string, string?>
        {
            ["LARP_CACHE_DIR"] = home + "\\cache",
            ["LARP_DATA_DIR"] = home + "\\data",
            ["LARP_DLSS_PATH"] = home + "\\dlss",
            ["LARP_STREAMLINE_DIR"] = home + (streamline ? "\\streamline" : "\\streamline-off"),
            ["LARP_FSR_PATH"] = home + "\\fsr",
            ["LARP_XESS_PATH"] = home + "\\xess",   // where Runtime puts Intel XeSS (get-runtimes.ps1's folder)
        };
        if (streamline) environment["LARP_MFG_UNLOCKER"] = home + "\\mfg\\MFGUnlocker.dll";
        var skipIntro = ApplyVodkaOptions(environment, options, rainFix, performance);
        ApplyVodkaDefaults(environment);
        ApplyResolution(environment, resolution);
        ApplyTitleWatchdog(environment, watchdogOff);
        // Arguments after "--" are the game's; -skipToIIS there skips the intro (upstream: "after -- so the run command parses").
        var args = $"run \"{gameExe}\" --execute" + (seriesS ? " --console series-s" : "") + (skipIntro ? " -- " + VodkaSkipIntroArg : "");
        return new CnfStart(args, environment, "", "");
    }

    /// <summary>
    /// How Gimzzy (git.gtahub.st/gimzzy/GimzzyLarp) is started, as its bin\launch.ps1 does, for where there is no
    /// PowerShell (Proton): options.ini (frame_rate, stream_budget, recording_threads, keyboard, shader_wait,
    /// ray_tracing, graphics, detailed_log), then bin\extra-env.txt (or, without one, the release's
    /// extra-env.defaults.txt), the cache and data folders in the runner's folder (upstream answers Gimzzy's cache
    /// question with "this folder" too), bin\dlss, bin\fsr, the keyboard bindings and the MFG Unlocker when they are
    /// there, and -skipToIIS after "--". Left out: the NVIDIA profile check and the larp-launcher component manager,
    /// which are Windows tools. <paramref name="coreUltra"/>: an Intel Core Ultra CPU, which gets 5 recording threads
    /// when options.ini leaves them at default (the script's fix for seconds-long freezes).
    /// </summary>
    public static CnfStart PlanGimzzyStart(string optionsIni, string? extraEnv, string folder, string gameExe, bool seriesS,
        string resolution = "default", bool watchdogOff = false, bool coreUltra = false, bool hasBindings = true, bool hasMfg = false, bool intro = false,
        IReadOnlyDictionary<string, bool>? performance = null, IEnumerable<VodkaOption>? switches = null)
    {
        var opt = new Dictionary<string, string>
        {
            ["frame_rate"] = "60", ["stream_budget"] = "default", ["recording_threads"] = "default", ["keyboard"] = "on",
            ["shader_wait"] = "full", ["ray_tracing"] = "full", ["graphics"] = "default", ["detailed_log"] = "off",
        };
        foreach (var raw in optionsIni.Split('\n'))
        {
            var t = raw.Split(';', '#')[0].Trim();
            if (t.Length == 0) continue;
            var eq = t.IndexOf('=');
            if (eq < 0) continue;
            var key = t[..eq].Trim().ToLowerInvariant();
            if (opt.ContainsKey(key)) opt[key] = t[(eq + 1)..].Trim().ToLowerInvariant();   // keys it does not know are left alone
        }
        void Check(string key, bool ok, string allowed)
        {
            if (!ok) throw new InvalidDataException($"options.ini: {key} is {allowed}, not {opt[key]}");
        }
        Check("frame_rate", opt["frame_rate"] is "30" or "40" or "60", "30, 40 or 60");
        Check("stream_budget", StreamBudget().IsMatch(opt["stream_budget"]), "default or a number of MB (as 2000)");
        Check("recording_threads", opt["recording_threads"] is "default" or "5" or "6" or "7" or "8", "default or 5 to 8");
        Check("keyboard", opt["keyboard"] is "on" or "off", "on or off");
        Check("graphics", opt["graphics"] is "default" or "ultra", "default or ultra");
        Check("ray_tracing", opt["ray_tracing"] is "full" or "reduced" or "off", "full, reduced or off");
        Check("shader_wait", opt["shader_wait"] is "full" or "skip", "full or skip");

        var home = folder.TrimEnd('\\', '/');
        var bin = home + "\\bin";
        var environment = new Dictionary<string, string?>();
        foreach (var raw in (extraEnv ?? "").Split('\n'))
        {
            var m = ExtraEnvLine().Match(raw);
            if (m.Success) environment[m.Groups[1].Value] = m.Groups[2].Value;
        }
        environment["LARP_CACHE_DIR"] = home + "\\cache";
        environment["LARP_DATA_DIR"] = home + "\\data";
        if (opt["recording_threads"] != "default") environment["LARP_SUBRENDER_WORKERS"] = opt["recording_threads"];
        else if (coreUltra && !environment.ContainsKey("LARP_SUBRENDER_WORKERS")) environment["LARP_SUBRENDER_WORKERS"] = "5";
        if (opt["keyboard"] == "on" && hasBindings) environment["LARP_MNK_BINDINGS"] = bin + "\\bindings.ini";
        if (opt["shader_wait"] == "skip") environment["LARP_PIPELINE_STARTUP_WAIT"] = "0";
        if (opt["ray_tracing"] is "reduced" or "off") environment["LARP_RAY_TRACING"] = opt["ray_tracing"];
        if (opt["graphics"] == "ultra") environment["LARP_GRAPHICS"] = "ultra";
        if (opt["detailed_log"] == "on")
        {
            environment["LARP_LOG"] = "info,larp=trace";
            environment["LARP_CARD_TIMES"] = "1";
        }
        environment["LARP_DLSS_PATH"] = bin + "\\dlss";
        environment["LARP_FSR_PATH"] = bin + "\\fsr";
        if (hasMfg) environment["LARP_MFG_UNLOCKER_DLL"] = bin + "\\mfg\\MFGUnlocker.dll";
        ApplyPerformanceOptions(environment, switches ?? GimzzyPerformanceOptions, performance);
        ApplyResolution(environment, resolution);
        ApplyTitleWatchdog(environment, watchdogOff);

        var args = $"run \"{gameExe}\" --execute";
        if (seriesS) args += " --console series-s";
        if (opt["stream_budget"] != "default") args += " --stream-budget " + opt["stream_budget"];
        args += " --";
        if (!intro) args += " " + VodkaSkipIntroArg;
        return new CnfStart(args, environment, opt["frame_rate"], opt["stream_budget"]);
    }

    [GeneratedRegex(@"^\s*(LARP_\w+)\s*=\s*(.*?)\s*$")]
    private static partial Regex ExtraEnvLine();

    /// <summary>One of VODKA's game options (upstream's Game Settings checkboxes): the variable, what it is set to when
    /// on and when off ("" = left out), and what VODKA does when it is not set.</summary>
    /// <summary>Also: variables set along with this one when it is on and left out with it when off (Gimzzy's compile switches go together).</summary>
    public sealed record VodkaOption(string Label, string Key, string OnValue, string OffValue, bool DefaultOn, string Group = "",
        IReadOnlyDictionary<string, string>? Also = null);

    public const string VodkaSkipIntroKey = "skipIntro";
    public const string VodkaSkipIntroArg = "-skipToIIS";
    public const string VodkaRainFixKey = "LARP_RAIN_FIX";

    /// <summary>
    /// VODKA's options as upstream v3.4 shows them. Upstream's Ultrawide is left out: the Resolution box's "Ultrawide
    /// (native)" sets LARP_ULTRAWIDE already, and the two would fight. Rain fix is VODKA's own (0.7.4 and newer).
    /// </summary>
    public static readonly VodkaOption[] VodkaOptions =
    [
        new("Hardware ray tracing", "LARP_RT", "hardware", "off", true),
        new("Weather fix", "LARP_WEATHER_FIX", "1", "", false),
        new("VSync", "LARP_VSYNC", "1", "", false),
        new("Allow tearing", "LARP_NO_TEARING", "", "1", true),       // "1" when tearing is off
        new("Async compute", "LARP_ASYNC_COMPUTE", "", "0", true),    // "0" when async compute is off
        // On by default in VODKA (it reads anything but 0/off/false as on), so "off" must be said: "0".
        new("Rain fix", VodkaRainFixKey, "1", "0", true),
        // Upstream v3.4.5: LARP_DSTORAGE_WORKERS=6 when on; left out when off, so the game picks its own worker count.
        new("Fix road loading", "LARP_DSTORAGE_WORKERS", "6", "", false),
    ];

    /// <summary>
    /// VODKA's tuning variables (its README), shown in the Performance window and not in the options grid, in groups.
    /// Values are as the README gives them. A "0" off value turns a default-on feature off; an option that is off by default
    /// sets its variable only when on. LARP_DLSS_KEEP_SR is not on/off in VODKA (it releases idle Super Resolution by
    /// itself on cards under 10 GiB), so only "always keep" is offered. Post-processing has no variable for motion blur.
    /// </summary>
    public static readonly VodkaOption[] VodkaPerformanceOptions =
    [
        new("Always keep Super Resolution loaded (VODKA releases it on cards under 10 GiB)", "LARP_DLSS_KEEP_SR", "1", "", false, "Video memory"),
        new("Create the fallback upscaler early (high-memory cards)", "LARP_RR_PREWARM_SR", "", "0", true, "Video memory"),
        new("Skip optional GPU copies below 768 MiB of free memory", "LARP_HOST_RAM_FLOOR_MB", "768", "", false, "Video memory"),
        new("Let texture requests grow after slow frames (experimental)", "LARP_ADAPTIVE_MIP_LIMITS", "1", "", false, "Video memory"),
        new("Build graphics pipelines lazily", "LARP_LAZY_PIPELINES", "1", "", false, "Shaders and pipelines"),
        new("Two pipeline workers while in the world", "LARP_IN_WORLD_PIPELINE_WORKERS", "2", "", false, "Shaders and pipelines"),
        new("Keep every graphics pipeline (uses more memory)", "LARP_KEEP_GRAPHICS_PIPELINES", "all", "", false, "Shaders and pipelines"),
        new("Show the compile banner only during startup", "LARP_PIPELINE_BANNER", "startup", "", false, "Shaders and pipelines"),
        new("Background work on efficiency cores (hybrid CPUs)", "LARP_BG_ECORES", "", "0", true, "Processor"),
        new("Translator threads at normal priority", "LARP_THIN_PRIORITY", "normal", "", false, "Processor"),
        new("Shed work under streaming pressure", "LARP_THIN_STREAM_YIELD", "1", "", false, "Processor"),
        new("Raise render-recording thread priority", "LARP_RECORD_PRIORITY", "1", "", false, "Processor"),
        new("Reuse recent texture lookups per worker", "LARP_TEXTURE_AT_CACHE", "1", "", false, "Processor"),
        new("Start with the performance panel on (Simple; F9 cycles it in the game)", "LARP_PERF_OVERLAY", "mini", "", false, "Performance panel"),
        new("Depth of field", "LARP_DEPTH_OF_FIELD", "", "0", true, "Effects"),
        new("Vignette", "LARP_VIGNETTE", "", "0", true, "Effects"),
        new("Aiming and driving vignette", "LARP_AIM_VIGNETTE", "", "0", true, "Effects"),
        new("Dark screen edges", "LARP_DARK_EDGES", "", "0", true, "Effects"),
        new("Heat haze", "LARP_HEAT_HAZE", "", "0", true, "Effects"),
        new("Hide the mouse pointer while using a controller", "LARP_HIDE_PAD_CURSOR", "1", "", false, "Other"),
        new("Direct root-signature bindings (turn off to troubleshoot)", "LARP_PROMOTE_BINDINGS", "", "0", true, "Other"),
        new("GPU copy slab allocations (turn off to troubleshoot)", "LARP_COPY_SLAB", "", "0", true, "Other"),
    ];

    /// <summary>A named set of choices for <see cref="VodkaPerformanceOptions"/>. An option a profile does not name is left to VODKA.</summary>
    public sealed record VodkaProfile(string Id, string Name, string Description, IReadOnlyDictionary<string, bool> Choices);

    public static readonly VodkaProfile[] VodkaProfiles =
    [
        new("default", "VODKA default", "Leaves all of these to VODKA.", new Dictionary<string, bool>()),
        new("rtx3080-10gb", "RTX 3080 10 GB",
            "Keeps Super Resolution loaded, which VODKA would release on a 10 GB card, and uses two pipeline workers in the world.",
            new Dictionary<string, bool> { ["LARP_DLSS_KEEP_SR"] = true, ["LARP_IN_WORLD_PIPELINE_WORKERS"] = true }),
        new("low-vram", "Low video memory (8 GB or less)",
            "Lets VODKA release Super Resolution, skips the early fallback upscaler and builds pipelines lazily.",
            new Dictionary<string, bool>
            {
                ["LARP_RR_PREWARM_SR"] = false, ["LARP_LAZY_PIPELINES"] = true, ["LARP_IN_WORLD_PIPELINE_WORKERS"] = true,
                ["LARP_HOST_RAM_FLOOR_MB"] = true,
            }),
        new("smooth", "Smoothest (lots of memory)",
            "Keeps every pipeline once built and Super Resolution loaded, for fewer hitches, at the cost of memory.",
            new Dictionary<string, bool>
            {
                ["LARP_DLSS_KEEP_SR"] = true, ["LARP_IN_WORLD_PIPELINE_WORKERS"] = true, ["LARP_KEEP_GRAPHICS_PIPELINES"] = true,
            }),
        new("few-effects", "Fewer effects",
            "Turns off depth of field, vignettes, dark edges and heat haze.",
            new Dictionary<string, bool>
            {
                ["LARP_DEPTH_OF_FIELD"] = false, ["LARP_VIGNETTE"] = false, ["LARP_AIM_VIGNETTE"] = false,
                ["LARP_DARK_EDGES"] = false, ["LARP_HEAT_HAZE"] = false,
            }),
    ];

    /// <summary>Whether an option is on: the player's choice, else what VODKA does without the variable.</summary>
    public static bool VodkaOptionOn(VodkaOption option, IReadOnlyDictionary<string, bool>? choices) =>
        choices != null && choices.TryGetValue(option.Key, out var on) ? on : option.DefaultOn;

    /// <summary>Upstream v3.5.1 defaults, preserving explicit and inherited environment settings.</summary>
    public static void ApplyVodkaDefaults(IDictionary<string, string?> environment)
    {
        foreach (var (key, value) in new[] { ("LARP_DSTORAGE_CACHE_GB", "256"), ("LARP_LAZY_PIPELINES", "0") })
            if (!environment.ContainsKey(key) && Environment.GetEnvironmentVariable(key) == null) environment[key] = value;
    }

    /// <summary>Apply the player's choices and return whether the intro should be skipped. <paramref name="performance"/>:
    /// the runner's Performance switches (VODKA's when not given; Vodka-RDNA has its own).</summary>
    public static bool ApplyVodkaOptions(IDictionary<string, string?> environment, IReadOnlyDictionary<string, bool>? choices, bool rainFix = true,
        IEnumerable<VodkaOption>? performance = null)
    {
        if (choices != null)
            foreach (var option in VodkaOptions.Concat(performance ?? VodkaPerformanceOptions))
            {
                if (option.Key == VodkaRainFixKey && !rainFix) continue;
                if (choices.TryGetValue(option.Key, out var on)) ApplyOption(environment, option, on);
            }
        return choices != null && choices.TryGetValue(VodkaSkipIntroKey, out var skip) && skip;
    }

    [GeneratedRegex(@"^exit\s+-?\d+$", RegexOptions.IgnoreCase)]
    private static partial Regex ExitLine();

    /// <summary>
    /// The line series-s.cmd / series-x.cmd prints when the game has closed ("exit N"), or its pause prompt. The
    /// script then waits for a key that never comes from the launcher, so this is where it is stopped.
    /// </summary>
    public static bool IsGameExitLine(string line)
    {
        var plain = TerminalText.StripControlSequences(line).Trim();
        return ExitLine().IsMatch(plain) || plain.Contains("Press any key", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Key / value pairs of an ini text (comments after ; or # are dropped).</summary>
    public static Dictionary<string, string> ParseIniValues(string text)
    {
        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var raw in text.Split('\n'))
        {
            var t = raw.Trim();
            if (t.Length == 0 || t[0] is ';' or '#' or '[') continue;
            var eq = t.IndexOf('=');
            if (eq <= 0) continue;
            values[t[..eq].Trim()] = t[(eq + 1)..].Split(';', '#')[0].Trim();
        }
        return values;
    }

    /// <summary>
    /// The text with key = value in place of the key's line, else added at the end of its section (the section is added at
    /// the end of the file when missing). Every other line, and every comment, stays as it is.
    /// </summary>
    public static string SetIniValue(string text, string section, string key, string value)
    {
        // An empty file has no lines (not one empty line, which would put a blank line above the first section).
        var lines = text.Length == 0 ? new List<string>() : text.Replace("\r\n", "\n").Split('\n').ToList();
        var line = key + " = " + value;
        for (var i = 0; i < lines.Count; i++)
        {
            var t = lines[i].Trim();
            if (t.Length == 0 || t[0] is ';' or '#' or '[') continue;
            var eq = t.IndexOf('=');
            if (eq > 0 && t[..eq].Trim() == key)
            {
                lines[i] = line;
                return string.Join("\n", lines);
            }
        }

        var header = "[" + section + "]";
        var h = lines.FindIndex(l => l.Trim() == header);
        if (h < 0)
        {
            if (lines.Count > 0 && lines[^1].Length > 0) lines.Add("");
            lines.Add(header);
            lines.Add(line);
        }
        else
        {
            var next = h + 1;
            while (next < lines.Count && !lines[next].Trim().StartsWith('[')) next++;
            var at = next;
            while (at > h + 1 && lines[at - 1].Trim().Length == 0) at--;
            lines.Insert(at, line);
        }
        return string.Join("\n", lines);
    }
}
