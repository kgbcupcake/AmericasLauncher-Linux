// SPDX-License-Identifier: GPL-2.0-only
using System.Globalization;
using System.IO;
using System.Text;
using AmericasLauncher.Platform;

namespace AmericasLauncher.Services;

public enum CheckState { Ok, Warning, Problem }

/// <summary>One thing checked before a start: what it is, how it stands, and the fix the launcher has for it (or none).</summary>
public sealed record PreflightCheck(string Id, string Title, CheckState State, string Detail, string? FixId = null, string? FixLabel = null);

/// <summary>
/// What is checked before a runner starts on Linux: the things that made a start fail or crawl before (no Vulkan
/// driver, Wine's own D3D12 instead of vkd3d-proton, no DXC, graphics memory already taken, a runner still open).
/// A Problem is something the game will not start or show a picture with; a Warning is something to know.
/// </summary>
public static class LinuxPreflight
{
    public const string FixDxc = "dxc";
    public const string FixD3dCompiler = "d3dcompiler";
    public const string FixStopRunners = "stop-runners";
    public const string FixShaderCache = "shader-cache";
    public const string FixHelperProfile = "helper-profile";
    public const string FixGameMode = "gamemode";

    public static async Task<List<PreflightCheck>> RunAsync(LinuxPlatform linux, IReadOnlyCollection<string> runnerExeNames, CancellationToken ct = default)
    {
        var checks = new List<PreflightCheck>();

        checks.Add(LinuxPlatform.FindTool("umu-run") != null
            ? new("umu", "umu-launcher", CheckState.Ok, "umu-run is installed: it starts the runners through Proton.")
            : new("umu", "umu-launcher", CheckState.Problem, linux.LaunchProblem() ?? "umu-run was not found."));

        checks.Add(linux.ProtonDir() is { } proton
            ? new("proton", "Proton", CheckState.Ok, Path.GetFileName(proton.TrimEnd('/')))
            : new("proton", "Proton", CheckState.Warning, $"\"{linux.ProtonPath}\" is not on this PC yet: umu-run downloads it at the first start, which takes a few minutes."));

        checks.Add(Vulkan(LinuxPlatform.FindTool("vulkaninfo") is { } vulkaninfo ? await CaptureAsync(vulkaninfo, "--summary", ct) : null));

        if (!linux.PrefixReady)
        {
            checks.Add(new("d3d12", "Direct3D 12 (vkd3d-proton)", CheckState.Warning,
                "The Wine prefix does not exist yet: it is set up at the first start (about ten seconds)."));
        }
        else
        {
            var system32 = Path.Combine(linux.Prefix, "drive_c", "windows", "system32");
            checks.Add(D3D12(Path.Combine(system32, "d3d12.dll"), Path.Combine(system32, "d3d12core.dll")));
            checks.Add(D3dCompiler(Path.Combine(system32, "d3dcompiler_47.dll")));
        }

        checks.Add(linux.HasDxc
            ? new("dxc", "DXC shader compiler", CheckState.Ok, "dxcompiler.dll and dxil.dll are installed.")
            : new("dxc", "DXC shader compiler", CheckState.Problem,
                "Not installed: the runner cannot build its shaders and the screen stays black.", FixDxc, "Download DXC"));

        if (LinuxPlatform.FindTool("nvidia-smi") is { } smi)
        {
            if (NvidiaGraphics.DriverCheck(await CaptureAsync(smi, "--query-gpu=driver_version,name --format=csv,noheader", ct),
                    Environment.GetEnvironmentVariable("XDG_SESSION_TYPE") == "wayland") is { } driver) checks.Add(driver);
            checks.Add(Vram(await CaptureAsync(smi, "--query-gpu=memory.used,memory.total --format=csv,noheader,nounits", ct),
                await CaptureAsync(smi, "pmon -c 1 -s m", ct)));
            if (await Task.Run(() => FolderBytes(LinuxPlatform.NvidiaShaderCacheDir), ct) is { } cached) checks.Add(ShaderCache(cached));
            checks.Add(HelperProfile(NvidiaAppProfile.State()));
        }

        checks.Add(Disk(FreeBytes(LinuxPlatform.NvidiaShaderCacheDir), "the shader cache"));

        if (linux.UsesGameMode && LinuxPlatform.FindTool("gamemoded") != null)
            checks.Add(GameMode(await GameModeAccess.AllowedAsync(ct)));

        var open = OpenRunners(runnerExeNames);
        checks.Add(open.Count == 0
            ? new("runners", "No other runner open", CheckState.Ok, "Nothing else is using the graphics card's memory for the game.")
            : new("runners", "Another runner is open", CheckState.Problem,
                $"{string.Join(", ", open)} is still running: the graphics card has no memory for two.", FixStopRunners, "Stop it"));

        return checks;
    }

    // ---------------------------------------------------------------- the single checks (pure, so they can be tested)

    /// <summary>From the output of <c>vulkaninfo --summary</c> (null: the tool is not installed).</summary>
    internal static PreflightCheck Vulkan(string? summary)
    {
        const string title = "Vulkan graphics driver";
        if (summary == null)
            return new("vulkan", title, CheckState.Warning, "Could not be checked: vulkaninfo is not installed (package vulkan-tools).");
        var devices = new List<(string Name, string Type, string Driver)>();
        string name = "", type = "", driver = "";
        void Flush() { if (name.Length > 0) devices.Add((name, type, driver)); name = type = driver = ""; }
        foreach (var raw in summary.Split('\n'))
        {
            var line = raw.Trim();
            if (line.StartsWith("GPU", StringComparison.Ordinal) && line.EndsWith(':')) { Flush(); continue; }
            var eq = line.IndexOf('=');
            if (eq <= 0) continue;
            var value = line[(eq + 1)..].Trim();
            switch (line[..eq].Trim())
            {
                case "deviceName": name = value; break;
                case "deviceType": type = value; break;
                case "driverInfo": driver = value; break;
            }
        }
        Flush();
        var real = devices.Where(d => !d.Type.EndsWith("_CPU", StringComparison.Ordinal)).ToList();
        if (real.Count > 0)
            return new("vulkan", title, CheckState.Ok, string.Join("; ", real.Select(d => d.Driver.Length > 0 ? $"{d.Name} (driver {d.Driver})" : d.Name)));
        return devices.Count > 0
            ? new("vulkan", title, CheckState.Problem, $"Only a software renderer was found ({devices[0].Name}): the graphics card's Vulkan driver is not installed or not working.")
            : new("vulkan", title, CheckState.Problem, "No Vulkan device was found: install your graphics card's Vulkan driver.");
    }

    /// <summary>Wine's own DLLs in a prefix are small stand-ins that say so near their start; Proton's and Microsoft's do not.</summary>
    internal static bool IsWineBuiltin(string dll)
    {
        try
        {
            using var stream = File.OpenRead(dll);
            var head = new byte[4096];
            var read = stream.ReadAtLeast(head, head.Length, throwOnEndOfStream: false);
            var text = Encoding.Latin1.GetString(head, 0, read);
            return text.Contains("Wine builtin DLL", StringComparison.Ordinal) || text.Contains("Wine placeholder DLL", StringComparison.Ordinal);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return false; }
    }

    internal static PreflightCheck D3D12(string d3d12, string d3d12core)
    {
        const string title = "Direct3D 12 (vkd3d-proton)";
        if (!File.Exists(d3d12) || !File.Exists(d3d12core))
            return new("d3d12", title, CheckState.Problem,
                "d3d12.dll or d3d12core.dll is missing from the Wine prefix: choose a current GE-Proton in Settings > Linux, or Reset the prefix there.");
        return IsWineBuiltin(d3d12) || IsWineBuiltin(d3d12core)
            ? new("d3d12", title, CheckState.Problem,
                "The prefix has Wine's own D3D12, which the runners cannot use (\"no D3D12 device\"): choose a current GE-Proton in Settings > Linux.")
            : new("d3d12", title, CheckState.Ok, "vkd3d-proton is in the Wine prefix.");
    }

    internal static PreflightCheck D3dCompiler(string dll)
    {
        const string title = "Microsoft d3dcompiler_47";
        if (!File.Exists(dll) || IsWineBuiltin(dll))
            return new("d3dcompiler", title, CheckState.Warning,
                "Not in the Wine prefix. Darner does not need it; the VIctory forks and CNF build their overlay shaders with it.",
                FixD3dCompiler, "Install it");
        return D3dCompilerService.IsOld2013(dll)
            ? new("d3dcompiler", title, CheckState.Problem,
                "The 2013 version (from winetricks) is in the Wine prefix: it cannot compile shader model 5.1, so CNF shows a black screen.",
                FixD3dCompiler, "Update it")
            : new("d3dcompiler", title, CheckState.Ok, "Installed in the Wine prefix.");
    }

    /// <summary>From <c>nvidia-smi --query-gpu=memory.used,memory.total --format=csv,noheader,nounits</c> (MiB, one line per card).</summary>
    /// <param name="pmon">The output of <c>nvidia-smi pmon -c 1 -s m</c>, to name the programs that hold the most (or null).</param>
    internal static PreflightCheck Vram(string? csv, string? pmon = null)
    {
        const string title = "Graphics memory";
        var first = csv?.Split('\n').Select(l => l.Split(',')).FirstOrDefault(p => p.Length >= 2);
        if (first == null ||
            !long.TryParse(first[0].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var used) ||
            !long.TryParse(first[1].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var total) || total <= 0)
            return new("vram", title, CheckState.Warning, "Could not be read from nvidia-smi.");
        var text = $"{Gb(used)} of {Gb(total)} GB already in use by other programs.";
        // The game alone fills a 10 GB card: what a browser or a second monitor's programs hold comes off its share.
        var most = NvidiaGraphics.TopMemoryPrograms(pmon);
        return used > Math.Max(1536, total / 5)
            ? new("vram", title, CheckState.Warning, text + " Close programs that use the graphics card (browsers, video, other games) for a smoother game." +
                (most.Length > 0 ? $" The most is held by: {most}." : ""))
            : new("vram", title, CheckState.Ok, text);
    }

    private static string Gb(long mib) => (mib / 1024.0).ToString("0.0", CultureInfo.InvariantCulture);

    internal static PreflightCheck Disk(long? freeBytes, string what)
    {
        const string title = "Disk space";
        if (freeBytes is not { } free) return new("disk", title, CheckState.Warning, $"Could not be read for {what}.");
        var gb = free / 1073741824.0;
        var text = $"{gb.ToString("0", CultureInfo.InvariantCulture)} GB free for {what}.";
        return gb < 2 ? new("disk", title, CheckState.Problem, text + " Compiled shaders cannot be kept: free some space.")
            : gb < 10 ? new("disk", title, CheckState.Warning, text + " A full preload can take several GB.")
            : new("disk", title, CheckState.Ok, text);
    }

    /// <summary>
    /// NVIDIA's driver is told to keep at most 4 GB of compiled shaders (see <see cref="LinuxPlatform.NvidiaShaderCache"/>),
    /// but a full preload can leave far more in the folder. With 13 GB in it, the game was seen to build its pipelines
    /// anew for minutes at every start; emptied, it started quickly again after one slow start.
    /// </summary>
    internal static PreflightCheck ShaderCache(long bytes)
    {
        const string title = "NVIDIA shader cache";
        var gb = (bytes / 1073741824.0).ToString("0.0", CultureInfo.InvariantCulture);
        return bytes > 6L * 1073741824
            ? new("shadercache", title, CheckState.Warning,
                $"{gb} GB, far over its limit of 4 GB: the game can then build its shaders anew for minutes at every start. Emptying it costs one slow start.",
                FixShaderCache, "Empty it")
            : new("shadercache", title, CheckState.Ok, $"{gb} GB of compiled shaders (the limit is 4 GB).");
    }

    /// <summary>
    /// GameMode switches the CPU to its performance governor through a helper polkit has to allow (see
    /// <see cref="GameModeAccess"/>). <paramref name="allowed"/>: polkit's answer for this process (null: not asked).
    /// </summary>
    internal static PreflightCheck GameMode(bool? allowed) => allowed switch
    {
        true => new("gamemode", "GameMode CPU governor", CheckState.Ok, "GameMode can switch the CPU to its performance governor while you play."),
        false => new("gamemode", "GameMode CPU governor", CheckState.Warning,
            "GameMode is on, but it is not allowed to switch the CPU to its performance governor, so the game runs on powersave. A polkit rule for your user allows it at once, without a new login (it asks for your password).",
            FixGameMode, "Allow GameMode"),
        _ => new("gamemode", "GameMode CPU governor", CheckState.Ok, "GameMode is on (pkcheck was not found to check what it may do)."),
    };

    /// <summary>See <see cref="NvidiaAppProfile"/>. <paramref name="covered"/>: its State().</summary>
    internal static PreflightCheck HelperProfile(bool? covered)
    {
        const string title = "Shader cache of Wine's helper programs";
        return covered switch
        {
            true => new("helperprofile", title, CheckState.Ok, "The driver's shader cache is off for explorer.exe and xalia.exe, so the game keeps its cache file."),
            false => new("helperprofile", title, CheckState.Warning,
                "Wine's helper programs (explorer.exe, xalia.exe) each take one of the driver's shader cache files at a start. The game can then get another file than last time and compile its shaders again. A driver profile switches the cache off for those two.",
                FixHelperProfile, "Add the profile"),
            _ => new("helperprofile", title, CheckState.Warning,
                "~/.nv/nvidia-application-profiles-rc could not be read, so the launcher leaves it alone. The README says what to add by hand."),
        };
    }

    /// <summary>The size of everything in <paramref name="dir"/>; null when there is no such folder.</summary>
    internal static long? FolderBytes(string dir)
    {
        try
        {
            if (!Directory.Exists(dir)) return null;
            long total = 0;
            foreach (var file in new DirectoryInfo(dir).EnumerateFiles("*", new EnumerationOptions { RecurseSubdirectories = true, IgnoreInaccessible = true }))
                total += file.Length;
            return total;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return null; }
    }

    /// <summary>Deletes what is in <paramref name="dir"/> (the folder stays). The number of bytes that are gone.</summary>
    public static long EmptyFolder(string dir)
    {
        var before = FolderBytes(dir) ?? 0;
        foreach (var entry in new DirectoryInfo(dir).EnumerateFileSystemInfos())
        {
            if (entry is DirectoryInfo sub && sub.LinkTarget == null) sub.Delete(recursive: true);
            else entry.Delete();
        }
        return before - (FolderBytes(dir) ?? 0);
    }

    /// <summary>The free space of the drive <paramref name="path"/> is (or will be) on.</summary>
    internal static long? FreeBytes(string path)
    {
        try
        {
            var dir = path;
            while (!Directory.Exists(dir) && Path.GetDirectoryName(dir) is { Length: > 0 } parent) dir = parent;
            return new DriveInfo(dir).AvailableFreeSpace;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException) { return null; }
    }

    /// <summary>The runner programs that are running now (by the name of their exe), each once.</summary>
    internal static List<string> OpenRunners(IReadOnlyCollection<string> exeNames)
    {
        var found = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
        try
        {
            foreach (var dir in Directory.EnumerateDirectories("/proc"))
            {
                if (!int.TryParse(Path.GetFileName(dir), out _)) continue;
                try
                {
                    var cmdline = File.ReadAllBytes(Path.Combine(dir, "cmdline"));
                    var end = Array.IndexOf(cmdline, (byte)0);
                    if (RunnerIn(Encoding.UTF8.GetString(cmdline, 0, end < 0 ? cmdline.Length : end), exeNames) is { } name) found.Add(name);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* it exited, or is another user's */ }
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* no /proc: nothing to say */ }
        return found.ToList();
    }

    /// <summary>The runner exe a process's first word names (Z:\games\darner.exe, /home/…/xcl.exe), or null.</summary>
    internal static string? RunnerIn(string firstWord, IReadOnlyCollection<string> exeNames)
    {
        var file = firstWord[(firstWord.LastIndexOfAny(['\\', '/']) + 1)..];
        return exeNames.FirstOrDefault(n => string.Equals(n, file, StringComparison.OrdinalIgnoreCase));
    }

    private static async Task<string?> CaptureAsync(string tool, string args, CancellationToken ct)
    {
        try
        {
            using var limit = CancellationTokenSource.CreateLinkedTokenSource(ct);
            limit.CancelAfter(TimeSpan.FromSeconds(10));
            return await ProcessRunner.RunAndCaptureAsync(tool, args, null, limit.Token);
        }
        catch (Exception ex) when (ex is OperationCanceledException or IOException or System.ComponentModel.Win32Exception or InvalidOperationException)
        {
            ct.ThrowIfCancellationRequested();
            return "";
        }
    }
}
