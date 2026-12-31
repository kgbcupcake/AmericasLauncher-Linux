// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <param name="UsedByFork">The runner's folder is in use by one of the player's runners based on it (VODKA Linux on
/// VODKA), which runs from a folder that links to it: installed although the runner's own exe is not there.</param>
internal sealed record PortwatchRunner(string Build, string Name, string Exe, string? Mods, bool AllowPlugins = true,
    bool UsedByFork = false)
{
    /// <summary>The runner is there to install into: its exe, or its folder in use by a runner based on it.</summary>
    internal bool Installed => Path.IsPathFullyQualified(Exe) && (UsedByFork || File.Exists(Exe));

    // VISE loads plugins/scripts next to the executable. A runner's mods directory may be elsewhere.
    /// <param name="asi">For a lone .asi: the loader the file itself was built for (<see cref="AsiLoader"/>).</param>
    internal string Destination(string relative, AsiLoaderKind asi = AsiLoaderKind.Standalone)
    {
        if (!Installed) throw new IOException("The selected runner is no longer installed.");
        string bin = Path.GetDirectoryName(Exe)!;
        string? mods = Mods;
        bool vise = File.Exists(Path.Combine(bin, "vise.ini")) && File.Exists(Path.Combine(bin, "vise_core.dll"));
        bool viceHook = mods != null && File.Exists(Path.Combine(mods, "ViceHook.dll"));
        int slash = relative.IndexOf('/');
        string area = slash < 0 ? "" : relative[..slash].ToLowerInvariant();
        string name = relative[(slash + 1)..];
        string ext = Path.GetExtension(name).ToLowerInvariant();
        // A companion program (and its runtime) goes in its own folder beside the runner's exe, never among the game's
        // files: the launcher starts it with the game (CompanionPrograms). Its DLLs are its own, not proxies.
        if (PortwatchPackage.IsCompanionPath(relative))
        {
            string own = Path.GetFullPath(Path.Combine(bin, relative[..slash]));
            string file = Path.GetFullPath(Path.Combine(own, name));
            if (!file.StartsWith(own + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)) throw Manual(relative);
            return file;
        }
        // Proxy DLLs belong beside the executable and often replace a loader. Never infer a mods layout for them.
        if (Path.GetFileName(name).ToLowerInvariant() is "hid.dll" or "dinput8.dll" or "dxgi.dll" or "d3d12.dll"
            or "d3d11.dll" or "winmm.dll" or "version.dll" or "xinput1_3.dll" or "xinput1_4.dll" or "dsound.dll"
            or "winhttp.dll" or "wininet.dll" or "vcruntime140.dll" or "d3dcompiler_47.dll" or "vise_core.dll")
            throw Manual(relative);
        if (area == "")
        {
            area = ext switch
            {
                ".dll" => "mods",
                // A VISE plugin goes to plugins, a ViceHook script to mods, whatever else the runner has.
                ".asi" when asi == AsiLoaderKind.Vise => vise ? "plugins"
                    : throw new ViseMissingException("This mod is a VISE plugin. Install VISE in this runner first."),
                ".asi" when asi == AsiLoaderKind.ViceHook => "mods",
                ".asi" when vise && !viceHook => "plugins",
                ".asi" when viceHook && !vise => "mods",
                // A standalone .asi with both loaders: ViceHook starts any .asi in mods.
                ".asi" when vise && viceHook => "mods",
                ".asi" => throw new InvalidDataException("This ASI needs a single identifiable loader. Check the creator’s instructions for VISE or ViceHook."),
                ".luau" => "scripts",
                _ => throw Manual(relative)
            };
        }
        // A plugin's own script in its folder (plugins/vi-stance/ui/vi_stance.luau), loaded by the plugin, is its data.
        bool pluginScript = ext == ".luau" && area == "plugins" && name.Contains('/');
        if (area != PortwatchPackage.PackagesArea
            && (ext == ".luau" && area != "scripts" && !pluginScript || ext == ".asi" && area == "scripts" || ext == ".dll" && area != "mods"))
            throw Manual(relative);
        string folder;
        if (area == PortwatchPackage.PackagesArea)
        {
            // A VISE package (packages/atm_mod/vise.mod.json with its own plugins/ and scripts/): VISE loads the whole
            // folder beside the executable, so it is installed there as it is.
            if (!AllowPlugins || !name.Contains('/')) throw Manual(relative);
            if (!vise) throw new ViseMissingException("This mod is a VISE package. Install VISE in this runner first.");
            if (!PortwatchPackage.ViseLoadsPackages(bin))
                throw new InvalidDataException("This mod is a VISE package, which this runner's VISE is too old to load. Update VISE in this runner, then install the mod again.");
            folder = Path.Combine(bin, PortwatchPackage.PackagesArea);
        }
        else if (area == "mods")
        {
            if (mods == null || !Path.IsPathFullyQualified(mods) ||
                !Path.GetFileName(mods).Equals("mods", StringComparison.OrdinalIgnoreCase))
                throw new IOException("This runner has no dedicated mods folder. Check its settings or use the creator’s instructions.");
            if (ext == ".asi" && !viceHook) throw new InvalidDataException("This package needs ViceHook in the runner’s mods folder.");
            folder = mods;
        }
        else if (area is "plugins" or "scripts")
        {
            if (!AllowPlugins) throw Manual(relative);
            if (!vise || ext == ".luau" && !pluginScript && !File.Exists(Path.Combine(bin, "plugins", "vise-luau.asi")))
                throw new ViseMissingException("Install VISE with the required plugins in this runner first.");
            folder = Path.Combine(bin, area);
        }
        else throw Manual(relative);
        string root = Path.GetFullPath(folder);
        string target = Path.GetFullPath(Path.Combine(root, name));
        if (!target.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)) throw Manual(relative);
        return target;
    }

    /// <param name="path">The file in the package that the launcher cannot place, shown on a second line.</param>
    internal static InvalidDataException Manual(string? path = null) =>
        CreatorSetup.Manual("This package needs a custom setup. Open the creator’s page for installation instructions." + (path == null ? "" : "\n" + path));
}

/// <summary>Inspect the entire release in temporary files before asking to create anything under a runner.</summary>
internal sealed class PortwatchPackage : IDisposable
{
    /// <param name="Beside">For a loose data file at the top (NativeQuit.ini): the top-level plugin it is installed next to.</param>
    private sealed record Part(string Relative, string Target, FileStream Content, AsiLoaderKind Asi = AsiLoaderKind.Standalone, Part? Beside = null)
    {
        public string Sha256 { get; set; } = "";
    }
    private readonly List<Part> _parts = new();
    /// <summary>Files of the package already in the runner with the same content (a bundled ViceHook.dll): not written, not recorded.</summary>
    private int _present;
    private readonly HashSet<string> _presentAreas = new(StringComparer.OrdinalIgnoreCase);
    /// <summary>The folders ("mods/mtx-radio/") of the helper programs this package installs.</summary>
    private readonly HashSet<string> _helperRoots = new(StringComparer.OrdinalIgnoreCase);
    private bool InHelper(string relative) => _helperRoots.Any(h => relative.StartsWith(h, StringComparison.OrdinalIgnoreCase));
    private readonly PortwatchRunner _runner;
    private PortwatchPackage(PortwatchRunner runner, IReadOnlyDictionary<string, string>? replacing)
    {
        _runner = runner;
        _replacing = replacing is null ? new(IgnoreCase) : new(replacing, IgnoreCase);
    }

    /// <summary>
    /// For an update: the files of the installed version (path → SHA-256 at its install), which this one may replace.
    /// Every other existing file still stops the install.
    /// </summary>
    private readonly Dictionary<string, string> _replacing;
    /// <summary>An update's settings and data the player changed since the install: their own copy stays as it is.</summary>
    private readonly List<PortwatchInstalledFile> _kept = new();
    /// <summary>The player's changed files the update leaves as they are (mods/Riptide/settings.ini).</summary>
    internal IReadOnlyList<string> Kept => _kept.Select(k => k.Path).ToList();
    /// <summary>Whether this package replaces the files of an installed version.</summary>
    internal bool IsUpdate => _replacing.Count > 0;
    /// <summary>Extra setup in a creator's archive that a plain mod-file update cannot apply.</summary>
    internal bool NeedsCreatorFollowup { get; private set; }
    internal const string CreatorFollowupText = "This updates Vice Living's mod files. To refresh its phone apps and Leonida Account link, download ViceLiving.zip from the creator's release page and run Install.cmd for this runner.";
    /// <summary>
    /// The creator's readme or install script asks for VISE's overlay (ViceDealerships: "enable_overlay = true") and this
    /// runner's vise.ini switches it off: the install switches it on, as the creator's script does.
    /// </summary>
    internal bool EnablesViseOverlay { get; private set; }
    internal const string ViseOverlayText = "This mod draws on VISE's overlay, which is switched off in this runner's vise.ini. The install switches it on (enable_overlay = true).";
    /// <summary>The install could not switch VISE's overlay on: the player sets enable_overlay = true themselves.</summary>
    internal bool OverlayNotEnabled { get; private set; }
    internal const string ViseOverlayFailedText = "The mod is installed, but vise.ini could not be changed. Set enable_overlay = true in this runner's vise.ini so the mod can draw.";
    /// <summary>What to tell the player about VISE's overlay after the install, or "".</summary>
    internal string OverlayResult => !EnablesViseOverlay ? "" : OverlayNotEnabled ? ViseOverlayFailedText : "VISE's overlay was switched on in vise.ini (enable_overlay = true).";
    private static readonly Regex OverlayOn = new(@"enable_overlay\s*=\s*true", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);
    private static readonly Regex OverlayOff = new(@"^(\s*enable_overlay\s*=\s*)(?:false|0|off|no)(\s*(?:[;#].*)?)$",
        RegexOptions.CultureInvariant | RegexOptions.IgnoreCase | RegexOptions.Multiline);

    /// <summary>Whether <paramref name="ini"/> switches VISE's overlay off (it is on unless the file says otherwise).</summary>
    internal static bool OverlayIsOff(string ini) => File.Exists(ini) && OverlayOff.IsMatch(File.ReadAllText(ini));

    /// <summary>Switches VISE's overlay on in <paramref name="ini"/>, keeping everything else in the file as it is.</summary>
    internal static void EnableOverlay(string ini)
    {
        CheckLinks(ini);
        var text = File.ReadAllText(ini);
        var changed = OverlayOff.Replace(text, m => m.Groups[1].Value + "true" + m.Groups[2].Value);
        if (changed == text) return;
        var temp = ini + "." + Path.GetRandomFileName() + ".tmp";
        File.WriteAllText(temp, changed, new UTF8Encoding(false));
        File.Move(temp, ini, overwrite: true);
    }

    /// <summary>A readme or install script of the creator (README.txt, INSTALL.bat) that asks for VISE's overlay.</summary>
    private static bool AsksForOverlay(ZipArchive zip) => zip.Entries.Any(e =>
    {
        var name = e.FullName.Replace('\\', '/');
        var ext = Path.GetExtension(name).ToLowerInvariant();
        if (e.Length is 0 or > 256 * 1024 || !(ext is ".txt" or ".md" or ".bat" or ".cmd" or ".ps1" || IsNote(name))) return false;
        using var reader = new StreamReader(e.Open(), Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        return OverlayOn.IsMatch(reader.ReadToEnd());
    });
    internal IEnumerable<string> Paths => _parts.Select(p => p.Target);
    /// <summary>Every file an install writes, with the SHA-256 of what is written, for <see cref="PortwatchInstalls"/>.</summary>
    internal IReadOnlyList<PortwatchInstalledFile> Files => _parts.Select(p => new PortwatchInstalledFile(p.Target, p.Sha256)).Concat(_kept).ToList();
    private string ViseIni => Path.Combine(Path.GetDirectoryName(_runner.Exe)!, "vise.ini");
    internal bool UsesModsFolder => _runner.Mods != null &&
        Paths.Any(path => path.StartsWith(_runner.Mods + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase));
    // Photo-heavy packages can exceed 200 MB even before extraction. This remains a hard
    // uncompressed-size limit, alongside the per-archive file-count and path checks below.
    private const long ExpandedLimit = 512L * 1024 * 1024;
    private const int MaxFiles = 8192;
    private static readonly StringComparer IgnoreCase = StringComparer.OrdinalIgnoreCase;
    private static readonly Regex Device = new(@"^(?:con|prn|aux|nul|conin\$|conout\$|com[0-9¹²³]|lpt[0-9¹²³])(?:\.|$)",
        RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);

    public void Dispose()
    {
        foreach (var part in _parts) part.Content.Dispose();
        _parts.Clear();
    }

    /// <param name="replacing">For an update, the installed version's files (path → SHA-256 recorded at its install).</param>
    internal static PortwatchPackage Prepare(Stream file, string assetName, PortwatchRunner runner, CancellationToken token,
        IReadOnlyDictionary<string, string>? replacing = null)
    {
        var package = new PortwatchPackage(runner, replacing);
        // The creator's installer in the package (logos-installer.exe), when a file turns out not to be placeable.
        string? installer = null;
        try
        {
            token.ThrowIfCancellationRequested();
            CheckLinks(runner.Exe);
            bool tarball = IsTarball(assetName);
            if (tarball || Path.GetExtension(assetName).Equals(".zip", StringComparison.OrdinalIgnoreCase))
            {
                // A Linux build's .tar.gz is read as a zip, so it goes through every check below the same way.
                using var converted = tarball ? TarballAsZip(file, token) : null;
                using var zip = new ZipArchive(converted ?? file, ZipArchiveMode.Read, leaveOpen: true);
                installer = CreatorSetup.Installer(zip.Entries.Select(e => e.FullName));
                var entries = SelectFiles(zip, assetName, out var needsCreatorFollowup, out var binMods);
                // Marina's native DLL carries its phone icon. The copy in scripts is only for older VISE;
                // without VISE it is unnecessary and must not cause a loader installation prompt.
                string runnerBin = Path.GetDirectoryName(runner.Exe)!;
                if (!File.Exists(Path.Combine(runnerBin, "vise.ini")) || !File.Exists(Path.Combine(runnerBin, "vise_core.dll")))
                {
                    var paths = entries.Select(e => e.Relative).ToArray();
                    entries.RemoveAll(e => IsMarinaLegacyIcon(e.Relative, paths));
                }
                package.NeedsCreatorFollowup = needsCreatorFollowup;
                // bin/mods/… (SUBWOOFER++'s mods/mtx-radio/MixSub++.exe, found by its plugin beside the exe) is the mods
                // folder beside the runner's exe: a runner whose mods folder is elsewhere would leave the plugin without it.
                if (binMods && !string.Equals(runner.Mods is null ? null : Path.GetFullPath(runner.Mods),
                        Path.GetFullPath(Path.Combine(Path.GetDirectoryName(runner.Exe)!, "mods")), StringComparison.OrdinalIgnoreCase))
                    throw PortwatchRunner.Manual(entries.First(e => Area(e.Relative) == "mods").Entry.FullName);
                // The folder of each helper program (mods/mtx-radio/), with its runtime.
                foreach (var (_, relative) in entries)
                    if (relative.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) && !IsCompanionPath(relative))
                        package._helperRoots.Add(string.Join('/', relative.Split('/')[..2]) + "/");
                package.EnablesViseOverlay = AsksForOverlay(zip) && OverlayIsOff(package.ViseIni);
                var buffer = new byte[81920];
                // A data file or folder at the top (NativeQuit.asi + NativeQuit.ini, WheelBridge.asi + WheelBridge/,
                // companion-pets.dll + companion-pets/) has no install folder of its own: it goes beside the top-level
                // plugin or script it belongs to, so those are placed first.
                bool Loose(string r) => !IsCompanionPath(r) && !IsCode(r) && Area(r) != PackagesArea && (!r.Contains('/') || !IsArea(Area(r)));
                foreach (var (entry, relative) in entries.Where(e => !Loose(e.Relative)).Concat(entries.Where(e => Loose(e.Relative))))
                {
                    token.ThrowIfCancellationRequested();
                    using var input = entry.Open();
                    package.Add(relative, output => VerifiedZip.CopyChecked(entry, input, output, buffer),
                        Loose(relative) ? package.Companion(relative) : null);
                }
            }
            else
            {
                if (file.Length > ExpandedLimit || assetName != Path.GetFileName(assetName)) throw PortwatchRunner.Manual(assetName);
                ValidatePath(assetName);
                package.Add(assetName, output => file.CopyTo(output));
            }
            // Every data folder must accompany an entry point in the same area. A lone nested
            // DLL or an unrelated configuration directory is not an installable mod.
            if (package._parts.Count == 0)
                throw package._present > 0 ? new IOException("Every file of this mod is already in the runner.") : PortwatchRunner.Manual();
            var placed = package._parts.Where(p => p.Beside == null).ToList();
            var roots = placed.Select(p => Area(p.Relative)).Distinct().ToArray();
            // A VISE package's manifest names its own entry point and plugins (checked in VisePackageFiles).
            var lone = roots.FirstOrDefault(area => area != PackagesArea && !area.StartsWith(CompanionPrefix, StringComparison.Ordinal) && !placed.Any(p =>
                Area(p.Relative) == area && IsCode(p.Relative) && p.Relative.Count(c => c == '/') <= 1)
                // A shared loader the runner already has (Riptide's mods/ViceHook.dll) still counts as the area's entry point.
                && !package._presentAreas.Contains(area)
                // A helper program's folder (mods/mtx-radio/, run by plugins/mtx-radio-schafter.asi) beside the mod's data
                // (mods/stream/…): its plugin is the entry point.
                && !(package._helperRoots.Any(h => Area(h) == area)
                     && placed.Where(p => Area(p.Relative) == area).All(p => package.InHelper(p.Relative) || !IsCode(p.Relative)))
                // Only the settings of a plugin elsewhere in the package (ViceDealerships: plugins/ViceDealerships.asi
                // reads mods/ViceDealerships_stands.ini).
                && !placed.Where(p => Area(p.Relative) == area).All(p => IsSettingsOf(p.Relative, placed.Select(q => q.Relative))
                    || IsMarinaLegacyIcon(p.Relative, placed.Select(q => q.Relative))));
            if (lone != null) throw PortwatchRunner.Manual(placed.First(p => Area(p.Relative) == lone).Relative);
            token.ThrowIfCancellationRequested();
            return package;
        }
        catch (InvalidDataException error) when (installer != null && CreatorSetup.IsManual(error))
        {
            // A file the launcher cannot place, in a mod that brings its own installer: that installer is the way.
            package.Dispose();
            throw CreatorSetup.NeedsInstaller(installer);
        }
        catch { package.Dispose(); throw; }
    }

    /// <summary>
    /// The folder ("FruitBowl/payload/") under which every code file (.dll, .asi, .luau) sits in plugins, scripts, mods or
    /// bin, at most three folders deep; null when there is none, or when the code is already at the top.
    /// </summary>
    internal static string? PayloadRoot(IReadOnlyList<string> paths)
    {
        var code = paths.Where(IsCode).ToList();
        if (code.Count == 0) return null;
        var parts = code[0].Split('/');
        for (int depth = 1; depth <= Math.Min(3, parts.Length - 2); depth++)
        {
            var root = string.Join('/', parts.Take(depth)) + "/";
            if (code.All(c => c.StartsWith(root, StringComparison.OrdinalIgnoreCase)
                              && Area(c[root.Length..]) is "plugins" or "scripts" or "mods" or "bin"))
                return root;
        }
        return null;
    }

    private static string Area(string path)
    {
        int slash = path.IndexOf('/');
        return slash < 0 ? "" : path[..slash].ToLowerInvariant();
    }

    // This documented compatibility asset has no script entry point of its own. Require the native
    // mod and its primary icon so arbitrary files in scripts still need their own entry point.
    private static bool IsMarinaLegacyIcon(string relative, IEnumerable<string> paths) =>
        relative.Equals("scripts/nmvi_app_personal_vessel.png", StringComparison.OrdinalIgnoreCase)
        && paths.Contains("mods/BriansMarina.dll", IgnoreCase)
        && paths.Contains("mods/BriansMarina/nmvi_app_personal_vessel.png", IgnoreCase);

    /// <summary>
    /// A data file directly in an install folder (mods/ViceDealerships_stands.ini) named after a plugin or script of the
    /// package in another install folder (plugins/ViceDealerships.asi): that plugin's own settings, read from there.
    /// </summary>
    internal static bool IsSettingsOf(string relative, IEnumerable<string> paths)
    {
        if (relative.Count(c => c == '/') != 1 || !IsArea(Area(relative)) || !IsData(relative)) return false;
        var name = Path.GetFileName(relative);
        return paths.Any(p => IsCode(p) && p.Count(c => c == '/') == 1 && IsArea(Area(p)) && Area(p) != Area(relative)
            && Path.GetFileNameWithoutExtension(p) is { Length: >= 3 } stem
            && name.StartsWith(stem, StringComparison.OrdinalIgnoreCase)
            && name.Length > stem.Length && name[stem.Length] is '_' or '-' or '.');
    }

    // ---- VISE packages ------------------------------------------------------------------------------------------------

    /// <summary>The folder beside the runner's exe that holds VISE packages, one folder each (packages/atm_mod/).</summary>
    internal const string PackagesArea = "packages";
    private const string ViseManifest = "vise.mod.json";
    private static readonly Regex PackageId = new(@"^[A-Za-z0-9_][A-Za-z0-9_.-]{0,63}$", RegexOptions.CultureInvariant);

    /// <summary>
    /// A VISE package (Better ATMs: packages/atm_mod/vise.mod.json, plugins/atm-mod.asi, scripts/main.luau, …): one
    /// folder that VISE loads by its manifest. Every file in it goes to packages/ID/ as it is, so its scripts never mix
    /// with other mods' scripts. Outside that folder only the creator's notes and install scripts may be, left out.
    /// Null when the archive has no manifest.
    /// </summary>
    private static List<(ZipArchiveEntry, string)>? VisePackageFiles(List<(ZipArchiveEntry Entry, string Path)> files)
    {
        var manifests = files.Where(f => Path.GetFileName(f.Path).Equals(ViseManifest, StringComparison.OrdinalIgnoreCase)).ToList();
        if (manifests.Count == 0) return null;
        if (manifests.Count > 1) throw PortwatchRunner.Manual(manifests[1].Path);
        var (manifestEntry, manifestPath) = manifests[0];
        var (id, needed) = ReadViseManifest(manifestEntry) ?? throw PortwatchRunner.Manual(manifestPath);
        string dir = manifestPath[..(manifestPath.LastIndexOf('/') + 1)];
        var segments = dir.Split('/', StringSplitOptions.RemoveEmptyEntries);
        // VISE's own layout (packages/atm_mod/): the folder carries the package's id.
        if (segments.Length >= 2 && segments[^2].Equals(PackagesArea, StringComparison.OrdinalIgnoreCase)
            && !segments[^1].Equals(id, StringComparison.OrdinalIgnoreCase))
            throw PortwatchRunner.Manual(manifestPath);
        var result = new List<(ZipArchiveEntry, string)>();
        var inside = new HashSet<string>(IgnoreCase);
        foreach (var (entry, path) in files)
        {
            if (!path.StartsWith(dir, StringComparison.OrdinalIgnoreCase))
            {
                if (IsNote(path) || Path.GetExtension(path).ToLowerInvariant() is ".txt" or ".bat" or ".cmd" or ".ps1" or ".sh" or ".pdf" or ".url")
                    continue;
                throw PortwatchRunner.Manual(path);
            }
            var relative = path[dir.Length..];
            if (relative.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) throw PortwatchRunner.Manual(path);
            if (result.Count >= MaxFiles) throw new InvalidDataException("Too many files to install.");
            inside.Add(relative);
            result.Add((entry, PackagesArea + "/" + id + "/" + relative));
        }
        // The entry script and plugins the manifest names are in the package.
        var missing = needed.FirstOrDefault(n => !inside.Contains(n));
        if (missing != null) throw PortwatchRunner.Manual(dir + missing);
        return result;
    }

    /// <summary>A vise.mod.v1 manifest's id and the files it names (entry, plugins); null when it is not one.</summary>
    private static (string Id, List<string> Needed)? ReadViseManifest(ZipArchiveEntry entry)
    {
        if (entry.Length is 0 or > 64 * 1024) return null;
        try
        {
            using var stream = entry.Open();
            using var json = System.Text.Json.JsonDocument.Parse(stream);
            var root = json.RootElement;
            if (root.ValueKind != System.Text.Json.JsonValueKind.Object
                || !root.TryGetProperty("schema", out var schema) || schema.GetString() != "vise.mod.v1"
                || !root.TryGetProperty("id", out var idValue) || idValue.GetString() is not { } id
                || !PackageId.IsMatch(id) || id.EndsWith('.'))
                return null;
            var needed = new List<string>();
            if (root.TryGetProperty("entry", out var main))
                needed.Add(main.GetString() ?? throw new InvalidDataException());
            if (root.TryGetProperty("plugins", out var plugins))
                foreach (var plugin in plugins.EnumerateArray())
                    needed.Add(plugin.GetString() ?? throw new InvalidDataException());
            needed = needed.Select(n => n.Replace('\\', '/')).ToList();
            foreach (var n in needed) ValidatePath(n);
            return (id, needed);
        }
        catch (Exception e) when (e is System.Text.Json.JsonException or InvalidOperationException or InvalidDataException)
        {
            return null;
        }
    }

    private static readonly System.Collections.Concurrent.ConcurrentDictionary<(string, DateTime, DateTime), bool> PackageSupport = new();

    /// <summary>
    /// Whether the runner's VISE loads packages/: its vise-bundle.json lists the "packages" feature (VISE 1.2.0), or,
    /// without that file, its vise_core.dll reads vise.mod.json manifests.
    /// </summary>
    internal static bool ViseLoadsPackages(string bin)
    {
        string bundle = Path.Combine(bin, "vise-bundle.json"), core = Path.Combine(bin, "vise_core.dll");
        var key = (bin, File.Exists(bundle) ? File.GetLastWriteTimeUtc(bundle) : default, File.Exists(core) ? File.GetLastWriteTimeUtc(core) : default);
        return PackageSupport.GetOrAdd(key, _ =>
        {
            if (File.Exists(bundle) && new FileInfo(bundle).Length < 1024 * 1024)
            {
                try
                {
                    using var json = System.Text.Json.JsonDocument.Parse(File.ReadAllText(bundle));
                    if (json.RootElement.ValueKind == System.Text.Json.JsonValueKind.Object
                        && json.RootElement.TryGetProperty("features", out var features)
                        && features.ValueKind == System.Text.Json.JsonValueKind.Array)
                        return features.EnumerateArray().Any(f => f.ValueKind == System.Text.Json.JsonValueKind.String && f.GetString() == "packages");
                }
                catch (Exception e) when (e is System.Text.Json.JsonException or IOException or UnauthorizedAccessException) { }
            }
            if (!File.Exists(core) || new FileInfo(core).Length > 128L * 1024 * 1024) return false;
            try { return File.ReadAllBytes(core).AsSpan().IndexOf("vise.mod.json"u8) >= 0; }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return false; }
        });
    }

    private static bool IsCode(string path) =>Path.GetExtension(path).ToLowerInvariant() is ".dll" or ".asi" or ".luau";

    private static bool IsArea(string area) => area is "mods" or "plugins" or "scripts";

    // ---- Companion programs -----------------------------------------------------------------------------------------

    /// <summary>The start of the folder name (beside the runner's exe) that holds a mod's companion program.</summary>
    internal const string CompanionPrefix = "companion-";

    internal static bool IsTarball(string name) => name.EndsWith(".tar.gz", StringComparison.OrdinalIgnoreCase)
        || name.EndsWith(".tgz", StringComparison.OrdinalIgnoreCase);

    /// <summary>A path of the package that goes to the companion program's folder (companion-gta6_rpc/…).</summary>
    internal static bool IsCompanionPath(string relative) => relative.Contains('/') && Area(relative).StartsWith(CompanionPrefix, StringComparison.Ordinal);

    internal static string CompanionFolder(string entry) =>
        CompanionPrefix + Regex.Replace(Path.GetFileNameWithoutExtension(entry).ToLowerInvariant(), "[^a-z0-9_.-]", "-");

    private static readonly Regex SetupName = new(@"(?:^|[-_. ])(setup|install|installer|uninstall|unins\d*|update|updater|patcher)(?:[-_. ]|$)",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    /// <summary>
    /// The program a mod runs beside the game, at the top of its package next to its in-game parts: GTA VI Rich Presence's
    /// gta6_rpc.exe (with its Python runtime in _internal/) beside scripts/discord_rpc.luau, or gta6_rpc.py in its Linux
    /// build. Null when there is none, or several (the launcher would not know which to start). A setup program is not one.
    /// </summary>
    internal static string? CompanionEntry(IReadOnlyList<string> paths)
    {
        // Alone, a program is a tool of its own or the creator's installer, not part of a mod.
        if (!paths.Any(p => IsCode(p) && Area(p) is "mods" or "plugins" or "scripts" or "bin" or "larp")) return null;
        var programs = paths.Where(p => !p.Contains('/') && !SetupName.IsMatch(Path.GetFileNameWithoutExtension(p))
            && Path.GetExtension(p).ToLowerInvariant() switch
            {
                ".exe" => true,
                // A Python bridge runs on Linux with the system's python3; on Windows its .exe build is the one.
                ".py" => !OperatingSystem.IsWindows(),
                _ => false
            }).ToList();
        return programs.Count == 1 ? programs[0] : null;
    }

    /// <summary>The companion program itself, its PyInstaller runtime (_internal/), or a data file at the top that it reads.</summary>
    private static bool IsCompanionFile(string relative, string companion, IEnumerable<string> paths)
    {
        if (relative.Equals(companion, StringComparison.OrdinalIgnoreCase)) return true;
        if (relative.StartsWith("_internal/", StringComparison.OrdinalIgnoreCase))
            return Path.GetExtension(companion).Equals(".exe", StringComparison.OrdinalIgnoreCase);
        if (relative.Contains('/') || !IsData(relative)) return false;
        // NativeQuit.ini beside NativeQuit.asi stays the plugin's.
        var stem = Path.GetFileNameWithoutExtension(relative);
        return !paths.Any(p => !p.Contains('/') && IsCode(p) && Path.GetFileNameWithoutExtension(p).Equals(stem, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>A Linux build's .tar.gz as a zip in a temporary file. Only plain files and folders; links stop it.</summary>
    internal static FileStream TarballAsZip(Stream file, CancellationToken token)
    {
        var temp = new FileStream(Path.Combine(Path.GetTempPath(), Path.GetRandomFileName()), FileMode.CreateNew,
            FileAccess.ReadWrite, FileShare.None, 81920, FileOptions.DeleteOnClose);
        try
        {
            using (var gz = new GZipStream(file, CompressionMode.Decompress, leaveOpen: true))
            using (var tar = new System.Formats.Tar.TarReader(gz))
            using (var zip = new ZipArchive(temp, ZipArchiveMode.Create, leaveOpen: true))
            {
                long total = 0;
                int count = 0;
                while (tar.GetNextEntry() is { } entry)
                {
                    token.ThrowIfCancellationRequested();
                    var name = entry.Name.Replace('\\', '/');
                    while (name.StartsWith("./", StringComparison.Ordinal)) name = name[2..];
                    switch (entry.EntryType)
                    {
                        case System.Formats.Tar.TarEntryType.Directory:
                        case System.Formats.Tar.TarEntryType.GlobalExtendedAttributes:
                            continue;
                        case System.Formats.Tar.TarEntryType.RegularFile:
                        case System.Formats.Tar.TarEntryType.V7RegularFile:
                            break;
                        default:
                            throw new InvalidDataException("The archive contains a link or a special file.");
                    }
                    if (name.Length == 0 || name.EndsWith('/')) continue;
                    if (++count > MaxFiles * 2) throw new InvalidDataException("Too many files in the mod archive.");
                    if (entry.Length > ExpandedLimit - total) throw new InvalidDataException("The mod archive is too large.");
                    total += entry.Length;
                    using var output = zip.CreateEntry(name, CompressionLevel.NoCompression).Open();
                    entry.DataStream?.CopyTo(output);
                }
            }
            temp.Position = 0;
            return temp;
        }
        catch { temp.Dispose(); throw; }
    }

    /// <summary>The companion program among a package's installed files: the .exe or .py right inside a companion folder.</summary>
    internal static bool IsCompanionProgram(string path) =>
        Path.GetExtension(path).ToLowerInvariant() is ".exe" or ".py"
        && Path.GetFileName(Path.GetDirectoryName(path)) is { } folder && folder.StartsWith(CompanionPrefix, StringComparison.OrdinalIgnoreCase);

    /// <summary>The companion program this package installs, or null.</summary>
    internal string? CompanionProgram => _parts.Select(p => p.Target).FirstOrDefault(IsCompanionProgram);

    /// <summary>What to tell the player before the install about the companion program, or "".</summary>
    internal string CompanionText => CompanionProgram is not { } program ? ""
        : string.Format(Localizer.T("This mod comes with a companion program, {0}. The launcher starts it when you play this runner and stops it when the game ends."), Path.GetFileName(program))
          + (program.EndsWith(".py", StringComparison.OrdinalIgnoreCase) ? " " + Localizer.T("It needs Python 3 (python3).") : "");

    /// <summary>A file Windows or a shell would run. Never installed as a mod's data, whatever folder it is in.</summary>
    private static bool IsRunnable(string path) => Path.GetExtension(path).ToLowerInvariant() is
        ".exe" or ".com" or ".scr" or ".bat" or ".cmd" or ".ps1" or ".psm1" or ".vbs" or ".vbe" or ".js" or ".jse" or ".wsf"
        or ".wsh" or ".hta" or ".msi" or ".msp" or ".lnk" or ".reg" or ".jar" or ".py" or ".pyw" or ".sh" or ".cpl"
        or ".sys" or ".drv" or ".ocx" or ".so" or ".elf" or ".url";

    /// <summary>
    /// The creator's working files, which no mod loads: their scripts (tools/get_icons.py, update.bat, Build-Native.ps1),
    /// debug symbols, patches and checksums, and a docs folder anywhere. Left out of the install.
    /// </summary>
    private static bool IsCreatorFile(string path) =>
        Path.GetExtension(path).ToLowerInvariant() is ".py" or ".pyw" or ".ps1" or ".psm1" or ".bat" or ".cmd" or ".sh"
            or ".pdb" or ".patch" or ".diff" or ".sha256" or ".md5" or ".pdf" or ".url"
        || path.Split('/')[..^1].Any(folder => folder.Equals("docs", StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// A file in a mod's own folder (mods/french-touch/x.ftp, plugins/Speedo/themes/bar.speedo, or a companion folder
    /// beside a top-level plugin) of a type the mod reads itself: anything that is not code and nothing a system runs.
    /// </summary>
    private static bool IsOwnData(string path)
    {
        var depth = path.Count(c => c == '/');
        return !IsCode(path) && !IsRunnable(path) && (IsArea(Area(path)) ? depth >= 2 : depth >= 1);
    }

    /// <summary>
    /// A mod's own data that goes with it: settings, text, pictures, sounds, fonts and its binary data files
    /// (HeavyWeight's faces.bin). Nothing a loader runs: programs and scripts of other kinds stop the install.
    /// </summary>
    internal static bool IsData(string path) => Path.GetExtension(path).ToLowerInvariant() is
        ".ini" or ".json" or ".toml" or ".cfg" or ".txt" or ".tsv" or ".csv" or ".xml" or ".yaml" or ".yml"
        or ".png" or ".jpg" or ".jpeg" or ".dds" or ".wav" or ".ogg" or ".opus" or ".mp3" or ".flac"
        or ".ttf" or ".otf" or ".bin" or ".dat"
        // A phone app's page and pictures (Real Garages: scripts/phone_kit/apps/sunshine/index.html), shown by the mod.
        or ".html" or ".htm" or ".css" or ".svg" or ".webp" or ".gif";

    /// <summary>
    /// A note for people, not the mod: a .md file, LICENSE, COPYING, NOTICE without an extension, or a licence text
    /// (third_party/LICENSE-Kerosene.txt).
    /// </summary>
    private static bool IsNote(string path)
    {
        var name = Path.GetFileName(path).ToLowerInvariant();
        var stem = Path.GetFileNameWithoutExtension(name);
        return name.EndsWith(".md", StringComparison.Ordinal)
            // LICENSE-Kerosene, DejaVu-LICENSE, LICENSE.port, ImGui-LICENSE.txt
            || (stem.Contains("license", StringComparison.Ordinal) || stem.Contains("licence", StringComparison.Ordinal))
               // …but not a mod's own data that is named so (license_plate.png).
               && (Path.GetExtension(name) is "" or ".txt" || !IsData(name) && !IsCode(name) && !IsRunnable(name))
            || name is "license" or "licence" or "copying" or "notice" or "readme" or "credits" or "changelog" or "third_party_notices";
    }

    private static void ValidatePath(string path)
    {
        if (path.Length is 0 or > 240 || path.Split('/').Any(segment =>
            segment.Length == 0 || segment != segment.Trim() || segment.EndsWith('.') || segment.StartsWith('.') && !IsDataFolder(segment) ||
            segment.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || Device.IsMatch(segment) ||
            segment.Any(c => char.GetUnicodeCategory(c) == System.Globalization.UnicodeCategory.Format)))
            throw new InvalidDataException("The archive contains an unsafe file name.\n" + path);
    }

    /// <summary>".data": the folder in which a VISE script keeps its saved settings (scripts/.data/taxi.json).</summary>
    private static bool IsDataFolder(string segment) => segment.Equals(".data", StringComparison.OrdinalIgnoreCase);

    internal const string SourceArchive = "This zip is the creator’s source code, not the mod. On the creator’s releases page, download the file listed under Assets (a .dll, .asi, .luau or .zip), not “Source code”.";

    /// <summary>GitHub's "Source code (zip)" of a project: Git files or a build project rather than built mod files.</summary>
    internal static bool IsSourceArchive(ZipArchive zip) => zip.Entries.Any(e =>
    {
        var parts = e.FullName.Replace('\\', '/').Split('/', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Any(p => p.ToLowerInvariant() is ".git" or ".github" or ".gitignore" or ".gitattributes" or ".vscode")) return true;
        // A build project at the top, or inside the one wrapper folder GitHub adds.
        var name = parts.Length is 1 or 2 ? parts[^1].ToLowerInvariant() : "";
        return name is "cargo.toml" or "cmakelists.txt" or "package.json" or "meson.build" || name.EndsWith(".sln") || name.EndsWith(".csproj") || name.EndsWith(".vcxproj");
    });

    private static List<(ZipArchiveEntry Entry, string Relative)> SelectFiles(ZipArchive zip, string assetName,
        out bool needsCreatorFollowup, out bool binMods)
    {
        needsCreatorFollowup = false;
        binMods = false;
        if (IsSourceArchive(zip)) throw new InvalidDataException(SourceArchive);
        var setup = zip.Entries.Select(e => e.FullName.Replace('\\', '/')).Where(n => n.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
            .OrderBy(n => n.Count(c => c == '/')).FirstOrDefault();
        // Only a setup program (and nothing the launcher can place): the creator's installer is the way.
        if (setup != null && !zip.Entries.Any(e => IsCode(e.FullName)))
            throw CreatorSetup.Installer(zip.Entries.Select(e => e.FullName)) is { } installer
                ? CreatorSetup.NeedsInstaller(installer)
                : new InvalidDataException(string.Format(Localizer.T("This mod comes with its own setup program ({0}). Run it as the creator describes; the launcher installs only mod files."), Path.GetFileName(setup)));
        // Asset-heavy mods (ViceLiving: 4,890 phone pictures; PersistentCars: 2,183) ship thousands of small data files.
        if (zip.Entries.Count > MaxFiles * 2) throw new InvalidDataException("Too many files in the mod archive.");
        var files = new List<(ZipArchiveEntry Entry, string Path)>();
        long total = 0;
        foreach (var entry in zip.Entries)
        {
            string path = entry.FullName.Replace('\\', '/');
            bool directory = path.EndsWith('/');
            // A hidden file is the creator's tooling's (.version, .installed-version, node_modules/.package-lock.json),
            // not the mod's: it is left out rather than refused. Its name is never used for anything.
            if (!directory && path.Split('/')[^1].StartsWith('.')) continue;
            ValidatePath(directory ? path[..^1] : path);
            int type = (entry.ExternalAttributes >> 16) & 0xf000;
            if ((entry.ExternalAttributes & (int)FileAttributes.ReparsePoint) != 0 || type is not (0 or 0x8000 or 0x4000))
                throw new InvalidDataException("The archive contains a link or a special file.");
            if (entry.Length > ExpandedLimit - total) throw new InvalidDataException("The mod archive is too large.");
            total += entry.Length;
            if (!directory) files.Add((entry, path));
        }

        if (VisePackageFiles(files) is { } visePackage) return visePackage;

        // A release often has one versioned wrapper folder. Never flatten arbitrary subdirectories: the wrapper holds the
        // install folders (Mod-v1/plugins/…), or the mod's plugin itself (GoreVI+BrutalFistfights-FeedbackPatch/
        // BrutalFistfightsVI.asi), as a release without a wrapper would.
        string prefix = files.Count == 0 || !files[0].Path.Contains('/') ? "" : files[0].Path.Split('/')[0] + "/";
        if (prefix.ToLowerInvariant() is "" or "bin/" or "mods/" or "plugins/" or "scripts/" or "larp/" ||
            !files.All(x => x.Path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) ||
            !files.Any(x => Area(x.Path[prefix.Length..]) is "bin" or "mods" or "plugins" or "scripts" or "larp"
                            || !x.Path[prefix.Length..].Contains('/') && IsCode(x.Path)))
            prefix = "";

        // A mod pack can keep its files in one folder (FruitBowl/payload/plugins, …/scripts) beside its own installer
        // scripts, docs and source. When one folder holds every code file inside plugins, scripts, mods or bin, the files
        // come from there and everything outside it is left out.
        bool payload = false;
        if (prefix == "" && PayloadRoot(files.Select(f => f.Path).ToList()) is { } root)
        {
            prefix = root;
            payload = true;
        }

        // Vice Living's optional Leonida Account bridge is a source fragment consumed by Install.cmd;
        // it is not a VISE script to put in scripts/. Match the official release's layout so an
        // unrelated archive with a link/ folder still fails closed. Phone apps are also generated
        // by that installer from its templates, not copied as raw files by this package installer.
        bool viceLivingSetup = assetName.Equals("ViceLiving.zip", StringComparison.OrdinalIgnoreCase)
            && files.Any(f => f.Path.Equals(prefix + "mods/ViceLiving.asi", StringComparison.OrdinalIgnoreCase))
            && files.Any(f => f.Path.Equals(prefix + "plugins/ViceLivingLink.asi", StringComparison.OrdinalIgnoreCase))
            && files.Any(f => f.Path.Equals(prefix + "phone-apps/install.py", StringComparison.OrdinalIgnoreCase))
            && files.Any(f => f.Path.Equals(prefix + "link/leonida_account_link.luau", StringComparison.OrdinalIgnoreCase));
        needsCreatorFollowup = viceLivingSetup;

        var inPackage = files.Where(f => f.Path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            .Select(f => f.Path[prefix.Length..]).ToList();
        var companion = CompanionEntry(inPackage);
        var result = new List<(ZipArchiveEntry, string)>();
        foreach (var (entry, path) in files)
        {
            if (payload && !path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) continue;   // the pack's installer, docs, source
            var relative = path[prefix.Length..];
            if (viceLivingSetup && relative.Equals("link/leonida_account_link.luau", StringComparison.OrdinalIgnoreCase)) continue;
            var first = relative.Split('/')[0].ToLowerInvariant();
            // The creator's own installer (tools\install.ps1, and the ViseLoader.dll it copies when it must) and source.
            if (relative.Contains('/') && first is "source" or "src" or "licenses" or "third_party" or "third-party" or "docs" or "tools") continue;
            // At the top of the package: the creator's readmes ("START HERE.txt", LICENSE, CHANGELOG.md) and install
            // scripts (Install.bat, Uninstall.bat, install.ps1), which do what the launcher does, are left out. Anything
            // else there (a config.json or a companion program the mod needs) still stops the install below.
            // The creator's installer manifest at the top (HonorEditor's mods.json and setup.json): the launcher's job.
            if (!relative.Contains('/') && relative.ToLowerInvariant() is "mod.json" or "mods.json" or "setup.json" or "manifest.json") continue;
            // FasterMP's note of where its mod host's source is pinned (host-source.json beside sixm_host.dll): for people, not the mod.
            if (!relative.Contains('/') && relative.Equals("host-source.json", StringComparison.OrdinalIgnoreCase)) continue;
            if (!relative.Contains('/') && (IsNote(relative) ||
                Path.GetExtension(relative).ToLowerInvariant() is ".txt" or ".tsv" or ".bat" or ".cmd" or ".ps1" or ".sh" or ".pdf" or ".url")) continue;
            // The mod's companion program (a Discord bridge beside its VISE script), its runtime and its data at the top.
            if (companion != null && IsCompanionFile(relative, companion, inPackage))
            {
                if (result.Count >= MaxFiles) throw new InvalidDataException("Too many files to install.");
                result.Add((entry, CompanionFolder(companion) + "/" + relative));
                continue;
            }
            // Notes inside the mod's folders (mods/LeonidaMap/data/game_items.LICENSE.md, LICENSE) are not installed.
            if (IsNote(relative) || IsCreatorFile(relative)) continue;
            // With every plugin and script inside mods, plugins or scripts, a folder beside those (ViceLiving's phone-apps
            // kit) belongs to no plugin: it is the creator's extra, left out.
            if (relative.Contains('/') && !IsArea(first) && first is not ("bin" or "larp") && !IsDataFolder(first)
                && !files.Any(f => f.Path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) && IsCode(f.Path[prefix.Length..])
                                   && !f.Path[prefix.Length..].Contains('/'))
                && !files.Any(f => f.Path.StartsWith(prefix + first + "/", StringComparison.OrdinalIgnoreCase) && IsCode(f.Path)))
                continue;
            if (first == "bin")
            {
                if (!relative.Contains('/') || Area(relative[4..]) is not ("plugins" or "scripts" or "mods")) throw PortwatchRunner.Manual(path);
                relative = relative[4..];
            }
            if (relative.StartsWith("larp/mods/", StringComparison.OrdinalIgnoreCase)) relative = relative[5..];
            if (relative.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
            {
                // A setup program at the top (ExtendedShops-Setup-1.2.1.exe beside bin) is the creator's installer for
                // the same files: left out. A helper in the mod's own folder (plugins/ExtendedShops/converter/
                // esconvert.exe, run by ExtendedShops.asi) is part of the mod and goes with it.
                var helper = IsModHelper(relative, files.Where(f => f.Path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)).Select(f => f.Path[prefix.Length..]));
                if (!helper && path.Count(c => c == '/') <= 1) continue;
                if (!helper) throw PortwatchRunner.Manual(path);
                if (result.Count >= MaxFiles) throw new InvalidDataException("Too many files to install.");
                result.Add((entry, relative));
                continue;
            }
            if (!IsCode(relative) && !IsData(relative) && !IsOwnData(relative)) throw PortwatchRunner.Manual(path);
            if (result.Count >= MaxFiles) throw new InvalidDataException("Too many files to install.");
            result.Add((entry, relative));
        }
        // Files of the mods folder that the package keeps under bin/ (directly, or in its payload folder).
        binMods = result.Any(r => Area(r.Item2) == "mods"
            && ("/" + r.Item1.FullName.Replace('\\', '/')).EndsWith("/bin/" + r.Item2, StringComparison.OrdinalIgnoreCase));
        return result;
    }

    /// <summary>
    /// plugins/NAME/…/x.exe or mods/NAME/…/x.exe of a package that also has a plugin named after that folder in plugins
    /// or mods (plugins/NAME.asi, or plugins/NAME-variant.asi: SUBWOOFER++'s mods/mtx-radio/MixSub++.exe, started by
    /// plugins/mtx-radio-schafter.asi): a program the mod itself runs, kept in the mod's own folder. Any other .exe is not
    /// installed by the launcher.
    /// </summary>
    internal static bool IsModHelper(string relative, IEnumerable<string> paths)
    {
        static string Unbin(string p) => p.StartsWith("bin/", StringComparison.OrdinalIgnoreCase) ? p[4..] : p;
        var parts = Unbin(relative).Split('/');
        if (parts.Length < 3 || parts[0].ToLowerInvariant() is not ("plugins" or "mods")) return false;
        var name = parts[1];
        return paths.Select(Unbin).Any(p => p.Count(c => c == '/') == 1 && Area(p) is "plugins" or "mods"
            && Path.GetExtension(p).ToLowerInvariant() is ".asi" or ".dll"
            && Path.GetFileNameWithoutExtension(p) is var stem
            && (stem.Equals(name, StringComparison.OrdinalIgnoreCase)
                || name.Length >= 3 && stem.Length > name.Length && stem.StartsWith(name, StringComparison.OrdinalIgnoreCase)
                   && stem[name.Length] is '-' or '_'));
    }

    /// <summary>
    /// The top-level plugin a loose data file or folder belongs to: the one with the same name (NativeQuit.ini →
    /// NativeQuit.asi, companion-pets/ → companion-pets.dll), or the only one there is, or the place every one of them
    /// goes when they all go to one folder (larp-bot's three scripts and tracker_hack/).
    /// </summary>
    private Part Companion(string relative)
    {
        // The top-level plugins and scripts; with none, those in the install folders (QuicksilverVI: quicksilver.ini at the
        // top, its plugin in plugins/).
        var code = _parts.Where(p => !p.Relative.Contains('/') && IsCode(p.Relative)).ToList();
        if (code.Count == 0) code = _parts.Where(p => IsCode(p.Relative) && p.Relative.Count(c => c == '/') == 1 && p.Beside == null).ToList();
        // WheelBridge/skins/… belongs to WheelBridge.asi; NativeQuit.ini to NativeQuit.asi.
        var stem = relative.Contains('/') ? relative[..relative.IndexOf('/')] : Path.GetFileNameWithoutExtension(relative);
        return code.FirstOrDefault(p => Path.GetFileNameWithoutExtension(p.Relative).Equals(stem, StringComparison.OrdinalIgnoreCase))
            ?? (code.Count > 0 && code.Select(p => Path.GetDirectoryName(p.Target)).Distinct(IgnoreCase).Count() == 1
                ? code[0] : throw PortwatchRunner.Manual(relative));
    }

    private string Target(string relative, AsiLoaderKind asi, Part? beside) => beside == null
        ? _runner.Destination(relative, asi)
        : Path.Combine(Path.GetDirectoryName(_runner.Destination(beside.Relative, beside.Asi))!, relative);

    private void Add(string relative, Action<Stream> extract, Part? beside = null)
    {
        // A lone .asi's folder depends on the loader it was built for, which only its content tells: it is read first.
        AsiLoaderKind asi = AsiLoaderKind.Standalone;
        if (!relative.Contains('/') && Path.GetExtension(relative).Equals(".asi", StringComparison.OrdinalIgnoreCase))
        {
            using var probe = new MemoryStream();
            extract(probe);
            asi = AsiLoader.Detect(probe);
            var bytes = probe.ToArray();
            extract = output => output.Write(bytes);
        }
        string target = Target(relative, asi, beside);
        if (_parts.Any(p => IgnoreCase.Equals(p.Target, target))) throw new InvalidDataException("Duplicate mod file in the archive.");
        if (_replacing.TryGetValue(target, out var recorded) && File.Exists(target))
        {
            // The installed version's file. Settings and data the player changed since stay theirs; the rest is replaced.
            CheckLinks(target);
            if (!IsCode(relative) && !Hash(target).Equals(recorded, StringComparison.OrdinalIgnoreCase))
            {
                _kept.Add(new(target, recorded));
                return;
            }
        }
        else if (SameFile(target, extract))
        {
            _present++;
            _presentAreas.Add(Area(relative));
            return;
        }
        CheckFreeFor(target);
        var file = new FileStream(Path.Combine(Path.GetTempPath(), Path.GetRandomFileName()), FileMode.CreateNew,
            FileAccess.ReadWrite, FileShare.None, 81920, FileOptions.DeleteOnClose);
        _parts.Add(new(relative, target, file, asi, beside));
        extract(file);
        if (file.Length == 0) throw new InvalidDataException("A mod file is empty.");
        file.Position = 0;
        _parts[^1].Sha256 = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(file));
        file.Position = 0;
        switch (Path.GetExtension(relative).ToLowerInvariant())
        {
            case ".dll" when IsCompanionPath(relative):
                break;   // the companion program's runtime (Python's DLLs): loaded by that program, never by the game
            case ".dll" when InHelper(relative):
                // A helper program's own runtime (MixSub++'s bundled .NET, partly AnyCPU assemblies): loaded by it, not the game.
                ModPackage.CheckDll(file, requireDll: false);
                break;
            case ".dll":
            case ".asi":
                ModPackage.CheckDll(file, requireX64: true);
                break;
            case ".exe":
                // A mod's helper program: a Windows program, nothing else under that name.
                Span<byte> mz = stackalloc byte[2];
                if (file.Read(mz) != 2 || mz[0] != (byte)'M' || mz[1] != (byte)'Z') throw PortwatchRunner.Manual(relative);
                file.Position = 0;
                break;
            case ".luau":
                if (file.Length > 4 * 1024 * 1024) throw PortwatchRunner.Manual(relative);
                using (var reader = new StreamReader(file, new UTF8Encoding(false, true), false, leaveOpen: true))
                {
                    string text = reader.ReadToEnd().TrimStart();
                    if (text.Length == 0 || text.Contains('\0') || text.StartsWith('<')) throw PortwatchRunner.Manual(relative);
                }
                break;
        }
    }

    /// <summary>
    /// The runner already has this exact file: a loader the mod bundles (Riptide's and EZKerosene's ViceHook.dll). It is
    /// left as it is, so removing the mod later never takes away a loader other mods use.
    /// </summary>
    private static bool SameFile(string target, Action<Stream> extract)
    {
        CheckLinks(target);
        // Only when the file is there, so the package's content is read here at most once: a different file stops the
        // install right after (CheckFree), and the content is never needed again.
        if (!File.Exists(target) || new FileInfo(target).Length > ExpandedLimit) return false;
        using var hash = System.Security.Cryptography.IncrementalHash.CreateHash(System.Security.Cryptography.HashAlgorithmName.SHA256);
        using (var sink = new HashingSink(hash)) extract(sink);
        using var current = File.OpenRead(target);
        return System.Security.Cryptography.SHA256.HashData(current).AsSpan().SequenceEqual(hash.GetCurrentHash());
    }

    /// <summary>A write-only stream that only hashes what is written to it, and counts it (VerifiedZip checks the length).</summary>
    private sealed class HashingSink(System.Security.Cryptography.IncrementalHash hash) : Stream
    {
        private long _written;
        public override bool CanRead => false;
        public override bool CanSeek => false;
        public override bool CanWrite => true;
        public override long Length => _written;
        public override long Position { get => _written; set => throw new NotSupportedException(); }
        public override void Write(byte[] buffer, int offset, int count) => Write(buffer.AsSpan(offset, count));
        public override void Write(ReadOnlySpan<byte> buffer)
        {
            hash.AppendData(buffer);
            _written += buffer.Length;
        }
        public override void Flush() { }
        public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
    }

    private static string Hash(string path)
    {
        using var stream = File.OpenRead(path);
        return Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(stream));
    }

    /// <summary>Like <see cref="CheckFree"/>, but an update may replace a file of the installed version.</summary>
    private void CheckFreeFor(string path)
    {
        if (_replacing.ContainsKey(path)) CheckLinks(path);
        else CheckFree(path);
    }

    private static void CheckFree(string path)
    {
        CheckLinks(path);
        if (File.Exists(path) || Directory.Exists(path))
            throw new IOException("This file already exists. No existing files will be replaced.\n" + path);
    }

    internal static void CheckLinks(string path)
    {
        if (!Path.IsPathFullyQualified(path) || path.StartsWith(@"\\", StringComparison.Ordinal))
            throw new IOException("Select a local runner folder.");
        FileSystemInfo? part = new FileInfo(path);
        while (part != null)
        {
            if (part.LinkTarget != null || (part.Exists && (part.Attributes & FileAttributes.ReparsePoint) != 0))
                throw new IOException("Cannot install through a linked file or folder.\n" + part.FullName);
            part = part is DirectoryInfo dir ? dir.Parent : ((FileInfo)part).Directory;
        }
    }

    // The launcher re-resolves the selected runner both after confirmation and before publishing the staged files.
    /// <returns>The folders the install created, innermost first, so a removal can take them away again when empty.</returns>
    internal IReadOnlyList<string> Install(Func<PortwatchRunner?> current, CancellationToken token)
    {
        var staged = new List<(string Temp, string Target)>();
        var added = new Stack<string>();
        var created = new Stack<string>();
        // An update moves each file of the installed version aside first, and back if anything fails.
        var aside = new Stack<(string Old, string Target)>();
        void Recheck()
        {
            token.ThrowIfCancellationRequested();
            if (_runner != current()) throw new IOException("The runner changed or is busy. Check the selection and try again.");
            CheckLinks(_runner.Exe);
            foreach (var part in _parts)
            {
                if (!IgnoreCase.Equals(Target(part.Relative, part.Asi, part.Beside), part.Target))
                    throw new IOException("The runner’s mod loader changed. Review the files again.");
                CheckFreeFor(part.Target);
            }
        }

        Recheck();
        try
        {
            foreach (var part in _parts)
            {
                token.ThrowIfCancellationRequested();
                CheckFreeFor(part.Target);
                var parent = new DirectoryInfo(Path.GetDirectoryName(part.Target)!);
                var missing = new Stack<string>();
                for (var dir = parent; dir != null && !dir.Exists; dir = dir.Parent) missing.Push(dir.FullName);
                foreach (var dir in missing)
                {
                    Directory.CreateDirectory(dir);
                    created.Push(dir);
                }
                CheckFreeFor(part.Target);
                var temp = Path.Combine(parent.FullName, Path.GetRandomFileName() + ".tmp");
                using var output = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                staged.Add((temp, part.Target));
                part.Content.Position = 0;
                part.Content.CopyTo(output);
            }
            Recheck();
            foreach (var (temp, target) in staged)
            {
                token.ThrowIfCancellationRequested();
                CheckFreeFor(target);
                if (_replacing.ContainsKey(target) && File.Exists(target))
                {
                    var old = target + "." + Path.GetRandomFileName() + ".old";
                    File.Move(target, old);
                    aside.Push((old, target));
                }
                File.Move(temp, target); // No overwrite, including files created after the preview.
                added.Push(target);
            }
            foreach (var (old, _) in aside)
            {
                try { File.Delete(old); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* a leftover .old file */ }
            }
            if (EnablesViseOverlay)
            {
                // The mod is installed either way; only the setting may need the player's hand.
                try { EnableOverlay(ViseIni); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { OverlayNotEnabled = true; }
            }
            return created.ToList();
        }
        catch (Exception failure)
        {
            var remaining = new List<string>();
            foreach (var path in added.Concat(staged.Skip(added.Count).Select(p => p.Temp)))
            {
                try { CheckLinks(path); File.Delete(path); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { remaining.Add(path); }
            }
            foreach (var (old, target) in aside)
            {
                try { File.Move(old, target); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { remaining.Add(old); }
            }
            foreach (var dir in created)
            {
                try { CheckLinks(dir); Directory.Delete(dir, recursive: false); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
            }
            if (remaining.Count > 0)
                throw new IOException("Some new files could not be removed. Review these paths before retrying.\n" +
                    string.Join("\n", remaining), failure);
            throw;
        }
    }
}

/// <summary>A mod needs VISE (its plugins or scripts) and the runner does not have it: the launcher can install VISE first.</summary>
public sealed class ViseMissingException(string message) : InvalidOperationException(message);
