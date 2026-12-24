// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.Text;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher.Platform;

/// <summary>
/// Linux: the runners stay Windows programs. They are cross-compiled with cargo-xwin (no Visual Studio needed: it
/// downloads the MSVC CRT and Windows SDK) and started through Proton with umu-run, in the launcher's own Wine prefix.
/// Nothing is installed with sudo: missing system tools are named with the command that installs them.
/// </summary>
public sealed class LinuxPlatform : IPlatform
{
    public const string WindowsTarget = "x86_64-pc-windows-msvc";

    private readonly Func<AppConfig> _config;

    public LinuxPlatform(Func<AppConfig> config) => _config = config;

    private AppConfig Config => _config();

    /// <summary>GameMode is turned on in Settings > Linux (the start checks look at whether it can do its work).</summary>
    public bool UsesGameMode => Config.UseGameMode;

    private static string Home => Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

    private static string CargoBin =>
        Path.Combine(Environment.GetEnvironmentVariable("CARGO_HOME") is { Length: > 0 } h ? h : Path.Combine(Home, ".cargo"), "bin");

    // ---------------------------------------------------------------- settings with their defaults

    public string Prefix => string.IsNullOrWhiteSpace(Config.WinePrefix) ? Path.Combine(Paths.Root, "prefix") : Config.WinePrefix;

    public string DxcDir => string.IsNullOrWhiteSpace(Config.DxcDir) ? Path.Combine(Paths.Root, "dxc", "bin", "x64") : Config.DxcDir;

    public bool HasDxc => File.Exists(Path.Combine(DxcDir, "dxcompiler.dll")) && File.Exists(Path.Combine(DxcDir, "dxil.dll"));

    /// <summary>What umu-run gets as PROTONPATH: the chosen Proton, or "GE-Proton" (the newest, downloaded when missing).</summary>
    public string ProtonPath => string.IsNullOrWhiteSpace(Config.ProtonVersion) ? "GE-Proton" : Config.ProtonVersion;

    /// <summary>Folders where Steam, umu and Proton managers keep Proton builds.</summary>
    public static IEnumerable<string> ProtonSearchFolders()
    {
        yield return Path.Combine(Home, ".local", "share", "Steam", "compatibilitytools.d");
        yield return Path.Combine(Home, ".steam", "root", "compatibilitytools.d");
        yield return Path.Combine(Home, ".steam", "steam", "compatibilitytools.d");
        yield return Path.Combine(Home, ".local", "share", "umu", "compatibilitytools");
        yield return Path.Combine(Home, ".local", "share", "Steam", "steamapps", "common");
        yield return "/usr/share/steam/compatibilitytools.d";
    }

    /// <summary>The Proton builds on this machine (folders with a "proton" script), by name.</summary>
    public static List<(string Name, string Dir)> InstalledProtons()
    {
        var found = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var root in ProtonSearchFolders())
        {
            if (!Directory.Exists(root)) continue;
            foreach (var dir in Directory.EnumerateDirectories(root))
            {
                var name = Path.GetFileName(dir);
                if (File.Exists(Path.Combine(dir, "proton")) && !found.ContainsKey(name)) found[name] = dir;
            }
        }
        return found.Select(kv => (kv.Key, kv.Value)).OrderBy(t => t.Key, StringComparer.OrdinalIgnoreCase).ToList();
    }

    /// <summary>The folder of the Proton in use, or null (e.g. "GE-Proton" before umu-run downloaded it).</summary>
    public string? ProtonDir() => ResolveProtonDir(ProtonPath, InstalledProtons());

    internal static string? ResolveProtonDir(string protonPath, IReadOnlyList<(string Name, string Dir)> installed)
    {
        if (Path.IsPathRooted(protonPath)) return Directory.Exists(protonPath) ? protonPath : null;
        var exact = installed.FirstOrDefault(p => p.Name == protonPath);
        if (exact.Dir != null) return exact.Dir;
        if (protonPath == "GE-Proton")
        {
            // The newest GE-Proton: compare the numbers in the name (GE-Proton11-16 is newer than GE-Proton11-9).
            return installed.Where(p => p.Name.StartsWith("GE-Proton", StringComparison.Ordinal))
                .OrderByDescending(p => VersionKey(p.Name), Comparer<long[]>.Create(CompareVersions))
                .Select(p => p.Dir).FirstOrDefault();
        }
        return null;
    }

    private static long[] VersionKey(string name) =>
        System.Text.RegularExpressions.Regex.Matches(name, @"\d+").Select(m => long.TryParse(m.Value, out var n) ? n : 0).ToArray();

    private static int CompareVersions(long[] a, long[] b)
    {
        for (var i = 0; i < Math.Min(a.Length, b.Length); i++)
            if (a[i] != b[i]) return a[i].CompareTo(b[i]);
        return a.Length.CompareTo(b.Length);
    }

    // ---------------------------------------------------------------- tools

    /// <summary>The full path of a program (rustup's own folder first, then PATH), or null.</summary>
    public static string? FindTool(string name)
    {
        var inCargo = Path.Combine(CargoBin, name);
        if (File.Exists(inCargo)) return inCargo;
        foreach (var dir in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(':', StringSplitOptions.RemoveEmptyEntries))
        {
            var candidate = Path.Combine(dir, name);
            if (File.Exists(candidate)) return candidate;
        }
        return null;
    }

    private static string InstallHint(string packages) =>
        $"Install it with your package manager, e.g. Fedora: sudo dnf install {packages} | Debian/Ubuntu: sudo apt install {packages} | Arch: sudo pacman -S {packages}";

    public async Task<bool> EnsureDependencyAsync(Dependency dependency, Action<string> log, CancellationToken ct)
    {
        if (!dependency.Check.StartsWith("command:", StringComparison.Ordinal))
            return true;   // "vsbuildtools" is Windows-only; the cargo-xwin toolchain is checked before a build
        var command = dependency.Check["command:".Length..];
        if (command.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) command = command[..^4];
        if (command == "rustup") return await EnsureRustupAsync(log, ct);
        if (FindTool(command) != null)
        {
            log($"[ok] {dependency.Name} is installed.");
            return true;
        }
        log($"[!!] {dependency.Name} ({command}) was not found. " + InstallHint(command));
        return false;
    }

    private static async Task<bool> EnsureRustupAsync(Action<string> log, CancellationToken ct)
    {
        var rustup = FindTool("rustup");
        if (rustup == null)
        {
            log("[!!] rustup was not found. Install it from https://rustup.rs (or your distribution's \"rustup\" package), " +
                "then run Install / Update again. A cargo without rustup cannot build Windows programs.");
            return false;
        }
        var installed = await ProcessRunner.RunAndCaptureAsync(rustup, "target list --installed", null, ct);
        if (installed.Split('\n').Any(l => l.Trim() == WindowsTarget))
        {
            log("[ok] Rust (rustup) with the Windows target is installed.");
            return true;
        }
        log($"[..] Adding Rust's Windows target ({WindowsTarget}) with rustup.");
        if (await ProcessRunner.RunAsync(rustup, "toolchain install stable --profile minimal", null, log, ct) != 0 ||
            await ProcessRunner.RunAsync(rustup, $"target add {WindowsTarget}", null, log, ct) != 0)
        {
            log("[!!] rustup could not add the Windows target.");
            return false;
        }
        return true;
    }

    public async Task<bool> EnsureBuildRequirementsAsync(RunnerProfile p, Action<string> log, CancellationToken ct)
    {
        foreach (var dependency in p.Dependencies.Where(d => d.Check.StartsWith("command:", StringComparison.Ordinal)))
        {
            if (!await EnsureDependencyAsync(dependency, log, ct)) return false;
        }
        if (!p.BuildCommands.Any(IsCargo)) return true;

        // Runners that list no rustup requirement (ReVIctory, SandBar) still build with cargo.
        if (!p.Dependencies.Any(d => d.Check == "command:rustup") && !await EnsureRustupAsync(log, ct)) return false;

        var ok = true;
        foreach (var (tool, package) in new[] { ("clang-cl", "clang"), ("lld-link", "lld") })
        {
            if (FindTool(tool) != null) continue;
            log($"[!!] {tool} was not found: cargo-xwin needs it to compile and link Windows code. " + InstallHint(package));
            ok = false;
        }
        if (!ok) return false;

        if (FindTool("cargo-xwin") == null)
        {
            log("[..] Installing cargo-xwin (builds Windows programs on Linux) with cargo. This takes a minute.");
            var cargo = FindTool("cargo") ?? "cargo";
            if (await ProcessRunner.RunAsync(cargo, "install --locked cargo-xwin", null, log, ct) != 0 || FindTool("cargo-xwin") == null)
            {
                log("[!!] cargo-xwin could not be installed.");
                return false;
            }
        }
        log("[ok] cargo-xwin, clang-cl and lld-link are installed.");

        if (!Config.XwinLicenseAccepted)
        {
            log("[!!] cargo-xwin downloads Microsoft's MSVC CRT and Windows SDK, which are under Microsoft's license. " +
                "Accept it in Settings > Linux, then run Build again.");
            return false;
        }
        return true;
    }

    private static bool IsCargo(string command)
    {
        var words = CommandLine.SplitWords(command);
        return words.Count > 0 && words[0] is "cargo" or "cargo.exe";
    }

    /// <summary>
    /// A build command from runners.json as it runs on Linux: <c>rustup toolchain install …-msvc</c> is not needed
    /// (null), and <c>cargo [+toolchain] build ARGS</c> becomes <c>cargo xwin build ARGS --target x86_64-pc-windows-msvc</c>.
    /// Other commands are returned unchanged as one shell command (Words = null).
    /// </summary>
    public static (List<string>? Words, string? Shell)? RewriteBuildCommand(string command)
    {
        var words = CommandLine.SplitWords(command);
        if (words.Count == 0) return null;
        if (words[0] is "rustup" or "rustup.exe" && words.Count > 1 && words[1] == "toolchain") return null;
        if (words[0] is not ("cargo" or "cargo.exe")) return (null, command);

        var rest = words.Skip(1).Where(w => !w.StartsWith('+')).ToList();   // "+stable-x86_64-pc-windows-msvc": rustup's default stable is used
        var sub = rest.FindIndex(w => !w.StartsWith('-'));
        if (sub < 0 || rest[sub] is not ("build" or "rustc" or "run" or "test")) return (["cargo", .. rest], null);
        rest.Insert(sub, "xwin");
        if (!rest.Any(w => w == "--target" || w.StartsWith("--target=", StringComparison.Ordinal)))
            rest.AddRange(["--target", WindowsTarget]);
        return (["cargo", .. rest], null);
    }

    /// <summary>
    /// The compiler flags for C code in the runners' dependencies. cargo-xwin sets
    /// CFLAGS_x86_64_pc_windows_msvc itself (its include folders); cc-rs reads the hyphenated name first, so this
    /// repeats them and adds <c>-Wno-error=implicit-function-declaration</c>: libudis86-sys (XCL) passes gcc's
    /// "-include string.h", which clang-cl ignores, so its memset is undeclared, an error by default. The warning
    /// flag is harmless for assembly; force-including string.h (/FIstring.h) was not: it was pasted into the .S
    /// files blake3 (ReVIctory) assembles and broke them.
    /// </summary>
    public static string WindowsCFlags(string xwinCache) =>
        $"--target={WindowsTarget} -Wno-unused-command-line-argument -fuse-ld=lld-link " +
        string.Join(" ", new[] { "crt/include", "sdk/include/ucrt", "sdk/include/um", "sdk/include/shared", "sdk/include/winrt" }
            .Select(d => $"/imsvc {Path.Combine(xwinCache, d)}")) +
        " -Wno-error=implicit-function-declaration";

    private static string XwinCache =>
        Environment.GetEnvironmentVariable("XWIN_CACHE_DIR") is { Length: > 0 } dir ? Path.Combine(dir, "xwin")
        : Path.Combine(Environment.GetEnvironmentVariable("XDG_CACHE_HOME") is { Length: > 0 } c ? c : Path.Combine(Home, ".cache"),
            "cargo-xwin", "xwin");

    public async Task<bool> RunBuildCommandsAsync(RunnerProfile p, string dir, Action<string> log, CancellationToken ct)
    {
        var env = new Dictionary<string, string?>
        {
            ["PATH"] = CargoBin + ":" + Environment.GetEnvironmentVariable("PATH"),
            ["XWIN_ACCEPT_LICENSE"] = Config.XwinLicenseAccepted ? "1" : null,
            [$"CFLAGS_{WindowsTarget}"] = WindowsCFlags(XwinCache),
        };
        foreach (var command in LinuxBuildCommands(p, dir, log))
        {
            var rewritten = RewriteBuildCommand(command);
            if (rewritten == null)
            {
                log($"> {command}  (not needed on Linux: cargo-xwin builds with rustup's stable toolchain)");
                continue;
            }
            int code;
            if (rewritten.Value.Words is { } words)
            {
                log("> " + string.Join(" ", words));
                code = await ProcessRunner.RunAsync(FindTool("cargo") ?? "cargo", Quote(words.Skip(1)), dir, log, ct, env);
            }
            else
            {
                log("> " + command);
                code = await ProcessRunner.RunAsync("/bin/sh", Quote(["-c", rewritten.Value.Shell!]), dir, log, ct, env);
            }
            if (code != 0)
            {
                log($"[!!] Command failed with exit code {code}.");
                return false;
            }
        }
        return true;
    }

    /// <summary>VODKA Linux's script that installs its published PGO build, or builds from source when none fits.</summary>
    internal const string VodkaFetchRelease = "linux/fetch-release.sh";

    /// <summary>
    /// The commands a build runs on Linux. A VODKA checkout with linux/fetch-release.sh (VODKA Linux) whose commands
    /// are still the plain cargo ones runs that script instead: it puts the release's profile-guided build, checked
    /// against SHA256SUMS.txt and the tag's commit, where cargo would leave vodka.exe, and builds from source itself
    /// when the checkout's code differs from the release. Commands the user wrote themselves are kept.
    /// </summary>
    public static IReadOnlyList<string> LinuxBuildCommands(RunnerProfile p, string dir, Action<string>? log = null)
    {
        if (!UsesVodkaFetchRelease(p, dir)) return p.BuildCommands;
        log?.Invoke($"[..] This VODKA checkout has {VodkaFetchRelease}: it is used instead of cargo, for the tested PGO release build " +
                    "(or a build from source when the code differs from the release).");
        return [$"bash {VodkaFetchRelease}"];
    }

    internal static bool UsesVodkaFetchRelease(RunnerProfile p, string dir)
    {
        if (!p.IsCustom || p.BuildCommands.Count == 0) return false;
        // Only the default setup (rustup and cargo lines) is replaced; anything else is the user's own choice.
        if (!p.BuildCommands.All(c => IsCargo(c) || CommandLine.SplitWords(c) is [("rustup" or "rustup.exe"), ..])) return false;
        var script = Path.Combine(dir, VodkaFetchRelease);
        try
        {
            return File.Exists(script) && File.ReadAllText(script).Contains("vodka.exe", StringComparison.Ordinal);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    /// <summary>Arguments as one string that .NET splits back into the same words.</summary>
    internal static string Quote(IEnumerable<string> words) => string.Join(" ", words.Select(QuoteWord));

    // The Windows rules (which .NET uses to split ProcessStartInfo.Arguments on every OS): backslashes are only
    // special right before a quote mark, so only those, and the ones before the closing quote, are doubled.
    private static string QuoteWord(string word)
    {
        if (word.Length > 0 && !word.Any(c => char.IsWhiteSpace(c) || c == '"')) return word;
        var sb = new StringBuilder("\"");
        var slashes = 0;
        foreach (var c in word)
        {
            if (c == '\\') { slashes++; continue; }
            if (c == '"') { sb.Append('\\', slashes * 2 + 1).Append('"'); slashes = 0; continue; }
            sb.Append('\\', slashes).Append(c);
            slashes = 0;
        }
        return sb.Append('\\', slashes * 2).Append('"').ToString();
    }

    /// <summary>cargo-xwin puts the exe under target/x86_64-pc-windows-msvc/release instead of target/release.</summary>
    public static string MapExePath(string exe)
    {
        var parts = exe.Replace('\\', '/').Split('/', StringSplitOptions.RemoveEmptyEntries).ToList();
        if (parts.Count >= 3 && parts[0] == "target" && parts[1] is "release" or "debug")
            parts.Insert(1, WindowsTarget);
        return Path.Combine(parts.ToArray());
    }

    public string ExeRelativePath(RunnerProfile p) => p.BuildCommands.Any(IsCargo) ? MapExePath(p.Exe) : p.Exe.Replace('\\', '/');

    // ---------------------------------------------------------------- paths the runner sees

    public string RunnerLocalAppData => PrefixLocalAppData(Prefix);

    internal static string PrefixLocalAppData(string prefix) =>
        Path.Combine(prefix, "drive_c", "users", "steamuser", "AppData", "Local");

    public string ToRunnerPath(string hostPath) => ToWinePath(Prefix, hostPath);

    public string FromUserPath(string input) => FromWinePath(Prefix, input);

    /// <summary>
    /// What the user typed as a Linux path. Z:\ is the root (/); C:\ is the prefix's drive_c; another drive letter is
    /// whatever the prefix's dosdevices link for it points at, as in Wine. Linux paths stay Linux paths (~ is home).
    /// </summary>
    internal static string FromWinePath(string prefix, string input)
    {
        var path = PathInput.Clean(input);
        if (path.Length == 0) return path;
        if (path.StartsWith("file://", StringComparison.OrdinalIgnoreCase) && Uri.TryCreate(path, UriKind.Absolute, out var uri))
            return uri.LocalPath;
        if (path == "~" || path.StartsWith("~/", StringComparison.Ordinal))
            return Path.Combine(Home, path.TrimStart('~').TrimStart('/'));
        if (path.Length >= 2 && char.IsAsciiLetter(path[0]) && path[1] == ':')
        {
            var drive = char.ToLowerInvariant(path[0]);
            var rest = path[2..].Replace('\\', '/').TrimStart('/');
            string root;
            if (drive == 'z') root = "/";
            else if (drive == 'c') root = Path.Combine(prefix, "drive_c");
            else
            {
                var link = Path.Combine(prefix, "dosdevices", drive + ":");
                root = new FileInfo(link).LinkTarget is { } target
                    ? Path.GetFullPath(target, Path.Combine(prefix, "dosdevices"))
                    : link;
            }
            return Path.GetFullPath(Path.Combine(root, rest));
        }
        return path.Contains('\\') && !path.Contains('/') ? path.Replace('\\', '/') : path;
    }

    /// <summary>A Linux path as Wine shows it: C:\ inside the prefix's drive_c, Z:\ for everything else.</summary>
    internal static string ToWinePath(string prefix, string hostPath)
    {
        if (string.IsNullOrEmpty(hostPath) || !Path.IsPathRooted(hostPath)) return hostPath;
        var full = Path.GetFullPath(hostPath);
        var driveC = Path.GetFullPath(Path.Combine(prefix, "drive_c"));
        if (full == driveC || full.StartsWith(driveC + "/", StringComparison.Ordinal))
            return "C:\\" + full[driveC.Length..].TrimStart('/').Replace('/', '\\');
        return "Z:" + full.Replace('/', '\\');
    }

    // ---------------------------------------------------------------- start and stop

    public string? LaunchProblem() => FindTool("umu-run") == null
        ? "umu-run was not found. It starts the runners through Proton: install umu-launcher " +
          "(Fedora: sudo dnf install umu-launcher, Arch: sudo pacman -S umu-launcher, others: https://github.com/Open-Wine-Components/umu-launcher)."
        : null;

    public IReadOnlyList<string> LaunchWarnings(RunnerProfile p)
    {
        var warnings = new List<string>();
        if (!HasDxc)
            warnings.Add($"WARNING: DXC (dxcompiler.dll + dxil.dll) was not found in {DxcDir}: the runner cannot compile shaders and the screen stays black. Settings > Linux > Download DXC.");
        if (ProtonDir() == null)
            warnings.Add($"Proton \"{ProtonPath}\" is not on this machine yet: umu-run downloads it first, which can take a few minutes.");
        if (Config.UseLsfg && (!NvidiaGraphics.LsfgInstalled() || LosslessDll == null))
            warnings.Add("Frame generation (lsfg-vk) is left out of this start: " +
                (NvidiaGraphics.LsfgInstalled() ? "Lossless Scaling was not found in a Steam library." : "lsfg-vk is not installed.") +
                " Settings > Performance says what is missing.");
        warnings.Add($"Proton: {ProtonPath} | Wine prefix: {Prefix}");
        if (GameToolsText() is { Length: > 0 } tools) warnings.Add("With: " + tools);
        return warnings;
    }

    public ProcessStartInfo GameStartInfo(string exe, string args, string workDir, string logPath)
    {
        Directory.CreateDirectory(Prefix);
        // umu-run's output and the game's go into the log file, never through a pipe the launcher reads (see Windows).
        var psi = new ProcessStartInfo
        {
            FileName = "/bin/sh",
            WorkingDirectory = workDir,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardInput = true
        };
        psi.ArgumentList.Add("-c");
        psi.ArgumentList.Add("exec \"$@\" >>\"$AL_LOG\" 2>&1");
        psi.ArgumentList.Add("sh");
        PrepareFrameLog();
        foreach (var word in GameWrappers(Config, FindTool, psi.Environment, NvidiaGraphics.PerformanceCores(), LosslessDll)) psi.ArgumentList.Add(word);
        psi.ArgumentList.Add(FindTool("umu-run") ?? "umu-run");
        psi.ArgumentList.Add(exe);
        foreach (var arg in CommandLine.Split(args)) psi.ArgumentList.Add(arg);
        psi.Environment["AL_LOG"] = logPath;
        ApplyProtonEnvironment(psi);
        return psi;
    }

    /// <summary>True when the prefix has a Windows folder (Proton set it up).</summary>
    public bool PrefixReady => File.Exists(Path.Combine(Prefix, "drive_c", "windows", "system32", "kernel32.dll"));

    /// <summary>
    /// The programs start with Proton's "runinprefix", which needs a prefix that exists: the first time, the prefix
    /// is set up with a normal Proton start of wineboot (also when the prefix folder was deleted or moved).
    /// </summary>
    public async Task<bool> PrepareAsync(Action<string> log, CancellationToken ct)
    {
        if (PrefixReady)
        {
            CopyDxcIntoPrefix(log);
            return true;
        }
        if (FindTool("umu-run") is not { } umu)
        {
            log(LaunchProblem()!);
            return false;
        }
        Directory.CreateDirectory(Prefix);
        log($"Setting up the Wine prefix with Proton ({ProtonPath}), first start only: {Prefix}");
        var env = new Dictionary<string, string?>
        {
            ["WINEPREFIX"] = Prefix, ["GAMEID"] = "umu-0", ["PROTONPATH"] = ProtonPath, ["PROTON_VERB"] = null,
        };
        var code = await ProcessRunner.RunAsync(umu, "wineboot -u", null,
            line => { if (!line.StartsWith("ProtonFixes", StringComparison.Ordinal)) log(line); }, ct, env);
        if (code == 0 && PrefixReady)
        {
            log("[ok] Wine prefix is ready.");
            CopyDxcIntoPrefix(log);
            return true;
        }
        log($"[!!] Proton could not set up the Wine prefix (exit code {code}). Check Settings > Linux > Proton.");
        return false;
    }

    /// <summary>
    /// Installs Microsoft's current d3dcompiler_47.dll in the prefix (<see cref="D3dCompilerService"/>): the runners
    /// build their overlay and present shaders with it, and neither Wine's own nor the 2013 one of winetricks
    /// compiles them (larp / CNF: a black screen). Wine is told to load it by <see cref="ProtonDllOverrides"/>.
    /// </summary>
    public async Task<bool> InstallD3dCompilerAsync(Action<string> log, CancellationToken ct)
    {
        if (!await PrepareAsync(log, ct)) return false;
        try
        {
            await D3dCompilerService.InstallAsync(Prefix, log, ct);
            return true;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            log("[!!] d3dcompiler_47 could not be downloaded: " + ex.Message);
            return false;
        }
    }

    /// <summary>
    /// Puts the launcher's DXC (dxcompiler.dll, dxil.dll) in the prefix's system32, where Windows programs look for
    /// a DLL by name. Darner loads "dxcompiler.dll" by name only (DARNER_DXC alone was not enough): without it, it
    /// cannot build the shader that shows the picture and the screen stays black. Copied when missing or changed.
    /// </summary>
    internal void CopyDxcIntoPrefix(Action<string>? log)
    {
        if (!HasDxc) return;
        var system32 = Path.Combine(Prefix, "drive_c", "windows", "system32");
        if (!Directory.Exists(system32)) return;
        foreach (var name in new[] { "dxcompiler.dll", "dxil.dll" })
        {
            var source = new FileInfo(Path.Combine(DxcDir, name));
            var target = new FileInfo(Path.Combine(system32, name));
            if (target.Exists && target.Length == source.Length && target.LastWriteTimeUtc == source.LastWriteTimeUtc) continue;
            try
            {
                source.CopyTo(target.FullName, overwrite: true);
                File.SetLastWriteTimeUtc(target.FullName, source.LastWriteTimeUtc);
            }
            catch (Exception ex) { log?.Invoke($"Could not put {name} in the Wine prefix: {ex.Message}"); }
        }
    }

    /// <summary>umu-run &lt;exe&gt; &lt;args&gt; in the launcher's prefix: darner.exe, leila.exe and Foxhound.exe run through Proton too.</summary>
    public ProcessStartInfo ExeStartInfo(string exe, string args, string workDir, bool game = false)
    {
        Directory.CreateDirectory(Prefix);
        var psi = new ProcessStartInfo { WorkingDirectory = workDir, UseShellExecute = false };
        if (game) PrepareFrameLog();
        var words = game ? GameWrappers(Config, FindTool, psi.Environment, NvidiaGraphics.PerformanceCores(), LosslessDll) : [];
        words.Add(FindTool("umu-run") ?? "umu-run");
        psi.FileName = words[0];
        foreach (var word in words.Skip(1)) psi.ArgumentList.Add(word);
        psi.ArgumentList.Add(exe);
        foreach (var arg in CommandLine.Split(args)) psi.ArgumentList.Add(arg);
        ApplyProtonEnvironment(psi);
        // In-game phone hosts start WebView2 from the runner process. The Fixed Version runtime used by
        // setup apps is not registered as Evergreen, so its loader needs the folder on game launches too.
        if (game && !HomesteadPackage.HasWebView2(Prefix) && HomesteadPackage.FixedRuntimeFolder(Prefix) is { } webView2)
        {
            psi.Environment["WEBVIEW2_BROWSER_EXECUTABLE_FOLDER"] = ToRunnerPath(webView2);
            psi.Environment["WEBVIEW2_ADDITIONAL_BROWSER_ARGUMENTS"] = "--disable-gpu --no-sandbox";
        }
        // VISE (Leonida Exchange, Vice Mod) starts from its xinput1_4.dll beside the runner's exe. Wine hands the game
        // its own xinput1_4 first, so without this VISE never loads: the one beside the exe first, then Wine's.
        if (Path.GetDirectoryName(exe) is { Length: > 0 } exeDir && LeonidaPackage.HasViseLoader(exeDir))
            psi.Environment["WINEDLLOVERRIDES"] = psi.Environment["WINEDLLOVERRIDES"] + ";" + ViseDllOverride;
        return psi;
    }

    /// <summary>
    /// The words that go in front of "umu-run" for the tools turned on in Settings > Linux, in the order they wrap
    /// each other: <c>gamescope ARGS -- [GameMode] umu-run …</c> (GameMode: see <see cref="GameModeWords"/>). A tool that is not installed is left out.
    /// </summary>
    internal static List<string> GameWrappers(AppConfig config, Func<string, string?> findTool, IDictionary<string, string?> environment,
        string? performanceCores = null, string? losslessDll = null)
    {
        var words = new List<string>();
        var insideGamescope = false;
        if (config.UseGamescope && findTool("gamescope") is { } gamescope)
        {
            insideGamescope = true;
            words.Add(gamescope);
            words.AddRange(CommandLine.SplitWords(config.GamescopeArgs ?? "").Where(w => w != "--"));
            words.Add("--");
        }
        // "Performance cores only" (Settings > Performance): the game, not gamescope, is kept on the fast cores of a
        // processor that has slow ones too. What it starts keeps to them.
        if (config.UsePerformanceCores && performanceCores != null && findTool("taskset") is { } taskset)
            words.AddRange([taskset, "-c", performanceCores]);
        if (config.UseGameMode && findTool("gamemoded") is { } gamemoded) words.AddRange(GameModeWords(gamemoded));
        foreach (var (name, value) in MangoHudEnvironment(config, findTool, FrameLog.Dir, Environment.GetEnvironmentVariable("MANGOHUD_CONFIG")))
            environment[name] = value;
        // The switches that are on in Settings > NVIDIA and > Performance. The user's own values win.
        foreach (var (name, value) in NvidiaGraphics.GameEnvironment(config, insideGamescope, losslessDll))
            if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable(name))) environment[name] = value;
        return words;
    }

    /// <summary>
    /// MangoHud as a hidden frame logger for a game start (<see cref="AppConfig.RecordFrames"/>): its log of every frame
    /// into <paramref name="logDir"/>, nothing shown over the game. Through its Vulkan layer (MANGOHUD=1), which also
    /// reaches the game inside Proton's container. Nothing when MangoHud is not installed. The overlay itself stays out,
    /// as Settings > Linux has had no MangoHud switch since the Sessions page went (an old config's UseMangoHud does nothing).
    /// </summary>
    internal static List<(string Name, string Value)> MangoHudEnvironment(AppConfig config, Func<string, string?> findTool, string logDir, string? ownConfig)
    {
        // Off: MANGOHUD=1 reaches every Vulkan program in Proton's container, Proton's own Python start script too.
        // That script opens and closes Vulkan before it starts the game, and MangoHud 0.8.2 crashes as it is unloaded
        // there (free(): invalid pointer in its NVIDIA stats thread), so the game never started. Its blacklist and
        // gpu_stats=0 do not prevent it. Frames are recorded only once a source that is safe under Proton is found.
        if (!MangoHudSafeUnderProton) return [];
        if (!config.RecordFrames || findTool("mangohud") == null) return [];
        return FrameLog.MangoHudConfig(logDir, ownConfig, overlay: false) is { } mangoConfig
            ? [("MANGOHUD", "1"), ("MANGOHUD_CONFIG", mangoConfig)]
            : [];   // a folder whose path MangoHud cannot take: no log, and nothing to show
    }

    /// <summary>Whether MangoHud's layer may be loaded into a Proton start (see <see cref="MangoHudEnvironment"/>).</summary>
    internal const bool MangoHudSafeUnderProton = false;

    /// <summary>The frame logs' folder, made before a game start that MangoHud logs.</summary>
    private void PrepareFrameLog()
    {
        if (!Config.RecordFrames || !MangoHudSafeUnderProton) return;
        try { Directory.CreateDirectory(FrameLog.Dir); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* the run is not measured */ }
    }

    /// <summary>Lossless Scaling's file for lsfg-vk, looked for only when its switch is on.</summary>
    private string? LosslessDll => Config.UseLsfg ? LsfgInstaller.FindLosslessDll() : null;

    /// <summary>
    /// GameMode for the start that follows these words, without "gamemoderun". That one works by LD_PRELOAD, which
    /// reaches every process in Proton's container, where its second library (libgamemode.so) is not: each Wine
    /// process then printed "gamemodeauto: dlopen failed" into the log, dozens of lines a start. Here a shell asks
    /// GameMode's own service for its process number and then becomes the program to start (exec keeps the number):
    /// GameMode is on while that program runs and goes off by itself when it ends. Nothing is preloaded.
    /// </summary>
    internal static string[] GameModeWords(string gamemoded) =>
        ["/bin/sh", "-c", $"'{gamemoded.Replace("'", "'\\''")}' -r$$ >/dev/null 2>&1; exec \"$@\"", "sh"];

    /// <summary>What the turned-on tools add to a start, for the log, or "".</summary>
    public string GameToolsText()
    {
        var on = new List<string>();
        if (Config.UseGamescope) on.Add(FindTool("gamescope") != null ? $"gamescope {Config.GamescopeArgs}".Trim() : "gamescope (not installed, left out)");
        if (Config.UseGameMode) on.Add(FindTool("gamemoded") != null ? "GameMode" : "GameMode (not installed, left out)");
        if (MangoHudSafeUnderProton && Config.RecordFrames && FindTool("mangohud") != null) on.Add("frame-time log (MangoHud, hidden)");
        if (Config.UseIntelPreset) on.Add("Intel preset");
        var switches = StartSwitches.From(Config);
        // Said only when they do something on this PC.
        switches.NvidiaOffload &= !Config.UseIntelPreset && NvidiaGraphics.HasSecondCard(IntelGraphics.CardVendors());
        switches.PerformanceCores &= NvidiaGraphics.PerformanceCores() != null && FindTool("taskset") != null;
        switches.WineWayland &= !(Config.UseGamescope && FindTool("gamescope") != null);
        switches.Lsfg &= NvidiaGraphics.LsfgInstalled() && LosslessDll != null;
        on.AddRange(switches.Names());
        return string.Join(", ", on);
    }

    /// <summary>The DLL overrides a normal Proton start sets: DXVK, vkd3d-proton and DXVK-NVAPI (DLSS) from the prefix.</summary>
    /// <summary>Added to <see cref="ProtonDllOverrides"/> while MFG Unlocker's winmm.dll is in a mods folder.</summary>
    public const string MfgDllOverride = "winmm=n,b";

    public const string ProtonDllOverrides ="d3d8,d3d9,d3d10core,d3d11,dxgi,d3d12,d3d12core=n;nvapi64,nvapi,nvofapi64=n,b;d3dcompiler_47=n,b;nvcuda=b";

    /// <summary>Where a start's notes go (the launcher's log); set by the window.</summary>
    public static Action<string>? Notice { get; set; }

    /// <summary>The folder NVIDIA's driver keeps the runners' compiled pipelines in.</summary>
    public static string NvidiaShaderCacheDir => Path.Combine(
        Environment.GetEnvironmentVariable("XDG_CACHE_HOME") is { Length: > 0 } xdg ? xdg : Path.Combine(Home, ".cache"),
        "AmericasLauncher", "nvidia");

    /// <summary>
    /// The driver's shader cache settings a runner starts with (ignored by other drivers): where it is, how large
    /// it may get, and that it is not cleaned up. Not __GL_SHADER_DISK_CACHE=1: the cache is on by default, and an
    /// environment variable beats the driver's settings per program, so with it set
    /// ~/.nv/nvidia-application-profiles-rc could no longer switch the cache off for Wine's explorer.exe and
    /// xalia.exe. Those two then each took one of the driver's cache files at every start, the game got whichever
    /// was left, and when that was another file than last time it compiled its pipelines anew.
    /// </summary>
    public static IReadOnlyList<(string Name, string Value)> NvidiaShaderCache =>
    [
        ("__GL_SHADER_DISK_CACHE_PATH", NvidiaShaderCacheDir),
        ("__GL_SHADER_DISK_CACHE_SIZE", "4294967295"),
        ("__GL_SHADER_DISK_CACHE_SKIP_CLEANUP", "1"),
    ];

    internal const string ViseDllOverride = "xinput1_4=n,b";

    private void ApplyProtonEnvironment(ProcessStartInfo psi)
    {
        // "runinprefix": Proton's setup (prefix, DXVK / vkd3d-proton) without its steam.exe wrapper, which does not pass
        // a console program's output on: darner.exe's log and input box, and the runners' output in game.log, need it.
        psi.Environment["PROTON_VERB"] = "runinprefix";
        // runinprefix also skips Proton's prefix update, which is where it tells Wine to use DXVK (dxgi, d3d8-d3d11),
        // vkd3d-proton (d3d12, d3d12core) and DXVK-NVAPI instead of Wine's own: without these the runners got Wine's
        // built-in D3D12 (no feature level 12_0), XCL found no D3D12 device and stopped after shader preparation.
        // The DLLs are in the prefix since PrepareAsync's first, full start. A runner's own launch options win.
        var overrides = ProtonDllOverrides;
        // MFG Unlocker (Mods page) is a winmm.dll in a runner's mods folder. The game has Wine's own winmm loaded
        // already, so without this Wine hands the runner that one and the mod never runs. Native first, then Wine's.
        if (Config.MfgUnlockerInstalled.Count > 0) overrides += ";" + MfgDllOverride;
        if (Environment.GetEnvironmentVariable("WINEDLLOVERRIDES") is { Length: > 0 } own) overrides += ";" + own;
        psi.Environment["WINEDLLOVERRIDES"] = overrides;
        psi.Environment["WINEPREFIX"] = Prefix;
        psi.Environment["GAMEID"] = "umu-0";
        psi.Environment["PROTONPATH"] = ProtonPath;
        // xalia, the accessibility and controller helper Proton starts with each program, keeps windows of its own and
        // takes Wine's foreground from the game: mods that check the game has focus (Homestead: "focused false") then
        // ignore their menus. Games need nothing from it. The user's own value wins.
        if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("PROTON_USE_XALIA"))) psi.Environment["PROTON_USE_XALIA"] = "0";
        // NVIDIA's shader cache on disk: under umu-run nothing gives it a folder or a size (Steam does, for its own
        // games), and the driver's default of about 1 GB is less than a runner's pipelines take: what a preload
        // compiled was dropped again and the next start compiled it anew, minutes of a black screen. The values are
        // the ones Darner's Linux notes measured; a size of 4 GiB or more is read as 0. The user's own values win.
        foreach (var (name, value) in NvidiaShaderCache)
            if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable(name))) psi.Environment[name] = value;
        if (psi.Environment.TryGetValue("__GL_SHADER_DISK_CACHE_PATH", out var cache) && !string.IsNullOrEmpty(cache))
            try { Directory.CreateDirectory(cache); } catch (Exception) { /* the driver then falls back to its own folder */ }
        // A cache file of 4 GiB is never found again by the driver (NvidiaShaderCacheGuard). Only the launcher's own
        // folder is checked: a folder the user chose with __GL_SHADER_DISK_CACHE_PATH is theirs.
        if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("__GL_SHADER_DISK_CACHE_PATH")))
            NvidiaShaderCacheGuard.DropFull(NvidiaShaderCacheDir, Notice);
        // The Intel preset (Settings > Linux): Mesa's shader cache with its own folder and more room, and on a PC
        // with a second card the game is shown the Intel one only. The user's own values win.
        if (Config.UseIntelPreset)
        {
            foreach (var (name, value) in IntelGraphics.StartEnvironment(IntelGraphics.CardVendors(), IntelGraphics.ShaderCacheDir))
                if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable(name))) psi.Environment[name] = value;
            if (psi.Environment.TryGetValue("MESA_SHADER_CACHE_DIR", out var mesa) && !string.IsNullOrEmpty(mesa))
                try { Directory.CreateDirectory(mesa); } catch (Exception) { /* Mesa then falls back to its own folder */ }
        }
        // "Run on the NVIDIA card" (Settings > Linux), on a PC with a second card. Not beside the Intel preset, which
        // shows the game the Intel card only. The user's own values win.
        else if (Config.UseNvidiaOffload)
        {
            foreach (var (name, value) in NvidiaGraphics.OffloadEnvironment(IntelGraphics.CardVendors()))
                if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable(name))) psi.Environment[name] = value;
        }
        if (HasDxc)
        {
            // Every runner compiles shaders with DXC, and on Windows finds it in the Windows SDK, which Linux has not:
            // each is told where the launcher's DXC is. Darner needs it to put the picture on screen (black without).
            var dxcDir = ToRunnerPath(DxcDir);
            psi.Environment["XCL_DXC_DIR"] = dxcDir;                       // XCL: the folder
            psi.Environment["DARNER_DXC"] = dxcDir;                        // Darner: dxcompiler.dll or its folder
            if (File.Exists(Path.Combine(DxcDir, "dxc.exe")))
                psi.Environment["VICTORY_PC_DXC"] = ToRunnerPath(Path.Combine(DxcDir, "dxc.exe"));   // VIctory forks: dxc.exe
        }
    }

    public List<Process> FindRunnerProcesses(string exePath)
    {
        var name = Path.GetFileName(exePath);
        var found = new List<Process>();
        foreach (var dir in Directory.EnumerateDirectories("/proc"))
        {
            if (!int.TryParse(Path.GetFileName(dir), out var pid)) continue;
            string first;
            try
            {
                var cmdline = File.ReadAllBytes(Path.Combine(dir, "cmdline"));
                var end = Array.IndexOf(cmdline, (byte)0);
                first = Encoding.UTF8.GetString(cmdline, 0, end < 0 ? cmdline.Length : end);
            }
            catch { continue; }   // the process exited, or belongs to another user
            // Wine shows its programs with a Windows path, on whatever drive Proton mapped (Z:\home\…, or X:\… when
            // GE-Proton maps the home folder as X:): turned back into the Linux path through the prefix's drives.
            if (!first.EndsWith(name, StringComparison.OrdinalIgnoreCase)) continue;
            var host = first.Length > 1 && first[1] == ':' ? FromWinePath(Prefix, first) : first;
            if (!string.Equals(host, Path.GetFullPath(exePath), StringComparison.Ordinal)) continue;
            try { found.Add(Process.GetProcessById(pid)); } catch { /* exited */ }
        }
        return found;
    }

    /// <summary>Stops what is still running in the prefix (Wine services, leftover game processes).</summary>
    public void AfterStop(Action<string>? log)
    {
        var dir = ProtonDir();
        var wineserver = dir == null ? null : Path.Combine(dir, "files", "bin", "wineserver");
        if (wineserver == null || !File.Exists(wineserver)) return;
        try
        {
            var psi = new ProcessStartInfo(wineserver, "-k") { UseShellExecute = false, CreateNoWindow = true };
            psi.Environment["WINEPREFIX"] = Prefix;
            using var p = Process.Start(psi);
            p?.WaitForExit(5000);
        }
        catch (Exception ex) { log?.Invoke("Could not stop the Wine prefix: " + ex.Message); }
    }

    public void OpenFolder(string path) => Open(path);

    public void OpenUrl(string url)
    {
        if (WebLink.IsWeb(url)) Open(url);
    }

    private static void Open(string target)
    {
        var psi = new ProcessStartInfo("xdg-open") { UseShellExecute = false };
        psi.ArgumentList.Add(target);
        using var _ = Process.Start(psi);
    }
}
