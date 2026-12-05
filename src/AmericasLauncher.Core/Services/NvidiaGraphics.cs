// SPDX-License-Identifier: GPL-2.0-only
using System.Globalization;
using System.IO;
using AmericasLauncher.Models;

namespace AmericasLauncher.Services;

/// <summary>
/// The switches of Settings > NVIDIA and Settings > Performance. All are off until the user turns
/// them on, and none changes anything outside the start of a runner: each is a few environment variables.
/// </summary>
public static class NvidiaGraphics
{
    public const string NvidiaVendor = "0x10de";

    /// <summary>The first driver with explicit sync: older ones can show a Wayland game's frames out of order.</summary>
    public const int FirstExplicitSyncDriver = 555;

    public static bool HasNvidia(IEnumerable<string> vendors) => vendors.Contains(NvidiaVendor);

    /// <summary>True when the PC has an NVIDIA card and one of another maker (a laptop with two, mostly).</summary>
    public static bool HasSecondCard(IReadOnlyCollection<string> vendors) => HasNvidia(vendors) && vendors.Any(v => v != NvidiaVendor);

    /// <summary>
    /// "Run on the NVIDIA card": the driver's render offload, and the device filters of vkd3d-proton and DXVK (only
    /// cards with "NVIDIA" in their name are offered to the game). Set only when there is an NVIDIA card and another
    /// one beside it: with one card there is nothing to choose, and without an NVIDIA card the filters would leave
    /// the game no card at all. It goes to every start in the prefix, the shader preload too: the driver keeps
    /// compiled shaders per card.
    /// </summary>
    public static List<(string Name, string Value)> OffloadEnvironment(IReadOnlyCollection<string> vendors) =>
        HasSecondCard(vendors)
            ?
            [
                ("__NV_PRIME_RENDER_OFFLOAD", "1"),
                ("__VK_LAYER_NV_optimus", "NVIDIA_only"),
                ("__GLX_VENDOR_LIBRARY_NAME", "nvidia"),
                ("VKD3D_FILTER_DEVICE_NAME", "NVIDIA"),
                ("DXVK_FILTER_DEVICE_NAME", "NVIDIA"),
            ]
            : [];

    /// <summary>The frame rate limit as it is used: 0 when it is off or not a sensible number.</summary>
    public static int FrameLimit(AppConfig config) => config.UseFrameLimit && config.FrameLimit is >= 10 and <= 1000 ? config.FrameLimit : 0;

    /// <summary>
    /// What a start of the game itself gets (not a tool or a preload), from the switches that are on:
    /// Smooth Motion (the driver's own layer puts a frame between every two the game shows; RTX 40 series and newer,
    /// says the driver's README), the newest DLSS (Proton fetches it and tells DXVK-NVAPI to use it), variable
    /// refresh off (the driver's own per-program switch, which an X11 desktop obeys), the frame rate limit and the
    /// frame latency (vkd3d-proton's and DXVK's own), and Wine's Wayland driver (Proton's switch; left out inside
    /// gamescope, which is an X11 desktop of its own).
    /// </summary>
    /// <param name="losslessDll">Lossless Scaling's frame generation file (<see cref="LsfgInstaller.FindLosslessDll"/>), or null.</param>
    public static List<(string Name, string Value)> GameEnvironment(AppConfig config, bool insideGamescope = false, string? losslessDll = null)
    {
        var env = new List<(string, string)>();
        if (config.UseNvidiaSmoothMotion) env.Add(("NVPRESENT_ENABLE_SMOOTH_MOTION", "1"));
        if (config.UseNvidiaDlssUpgrade) env.Add(("PROTON_DLSS_UPGRADE", "1"));
        if (config.UseNvidiaVrrOff)
        {
            env.Add(("__GL_VRR_ALLOWED", "0"));
            env.Add(("__GL_GSYNC_ALLOWED", "0"));
        }
        if (FrameLimit(config) is > 0 and var limit)
        {
            var text = limit.ToString(CultureInfo.InvariantCulture);
            env.Add(("VKD3D_FRAME_RATE", text));
            env.Add(("DXVK_FRAME_RATE", text));
        }
        if (config.UseLowLatency) env.Add(("VKD3D_SWAPCHAIN_LATENCY_FRAMES", "1"));
        if (config.UseWineWayland && !insideGamescope) env.Add(("PROTON_ENABLE_WAYLAND", "1"));
        // lsfg-vk (lsfg-vk.dev, "Environment Variables"): LSFGVK_ENV=1 has it take its settings from the variables
        // that follow, not from its own file of profiles. Without lsfg-vk installed nothing reads them. Only with
        // Lossless Scaling's file, which it is told the place of: without the file lsfg-vk fails when the game makes
        // its picture, and the game then shows none.
        if (config.UseLsfg && losslessDll != null)
        {
            env.Add(("LSFGVK_ENV", "1"));
            env.Add(("LSFGVK_DLL_PATH", losslessDll));
            env.Add(("LSFGVK_MULTIPLIER", Math.Clamp(config.LsfgMultiplier, 2, 4).ToString(CultureInfo.InvariantCulture)));
            if (config.UseLsfgPerformance) env.Add(("LSFGVK_PERFORMANCE_MODE", "1"));
        }
        return env;
    }

    /// <summary>The folders a Vulkan layer that is always loaded (an "implicit" one) is announced in.</summary>
    public static IEnumerable<string> ImplicitLayerFolders()
    {
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        yield return Path.Combine(Environment.GetEnvironmentVariable("XDG_DATA_HOME") is { Length: > 0 } data ? data : Path.Combine(home, ".local", "share"),
            "vulkan", "implicit_layer.d");
        yield return "/usr/local/share/vulkan/implicit_layer.d";
        yield return "/usr/share/vulkan/implicit_layer.d";
        yield return "/etc/vulkan/implicit_layer.d";
    }

    /// <summary>True when lsfg-vk's Vulkan layer is announced in one of <paramref name="folders"/> (a .json with "lsfg" in its name).</summary>
    public static bool LsfgInstalled(IEnumerable<string>? folders = null)
    {
        foreach (var folder in folders ?? ImplicitLayerFolders())
        {
            try
            {
                if (Directory.Exists(folder) &&
                    Directory.EnumerateFiles(folder, "*.json").Any(f => Path.GetFileName(f).Contains("lsfg", StringComparison.OrdinalIgnoreCase)))
                    return true;
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* the next folder */ }
        }
        return false;
    }

    /// <summary>
    /// The fast cores of a processor that has fast and slow ones (Intel's P and E cores), as the kernel lists them
    /// ("0-15"), or null when it has one kind only.
    /// </summary>
    public static string? PerformanceCores(string root = "/sys/devices")
    {
        try
        {
            var fast = Path.Combine(root, "cpu_core", "cpus");
            var slow = Path.Combine(root, "cpu_atom", "cpus");
            if (!File.Exists(fast) || !File.Exists(slow) || File.ReadAllText(slow).Trim().Length == 0) return null;
            var list = File.ReadAllText(fast).Trim();
            return list.Length > 0 && list.All(c => char.IsAsciiDigit(c) || c is '-' or ',') ? list : null;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }
    }

    /// <summary>
    /// The programs that hold the most graphics memory, from <c>nvidia-smi pmon -c 1 -s m</c> (card, process, type,
    /// MB, MB, name): at most three, each with 100 MB or more, as "firefox 1.2 GB, steamwebhelper 0.4 GB". "" for none.
    /// </summary>
    internal static string TopMemoryPrograms(string? pmon)
    {
        var byName = new Dictionary<string, long>(StringComparer.Ordinal);
        foreach (var line in (pmon ?? "").Split('\n'))
        {
            var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 6 || parts[0].StartsWith('#') ||
                !long.TryParse(parts[3], NumberStyles.None, CultureInfo.InvariantCulture, out var mb)) continue;
            var name = string.Join(" ", parts.Skip(5));
            byName[name] = byName.GetValueOrDefault(name) + mb;
        }
        return string.Join(", ", byName.Where(p => p.Value >= 100).OrderByDescending(p => p.Value).Take(3)
            .Select(p => $"{p.Key} {(p.Value / 1024.0).ToString("0.0", CultureInfo.InvariantCulture)} GB"));
    }

    /// <summary>
    /// The driver's state from <c>nvidia-smi --query-gpu=driver_version,name --format=csv,noheader</c>. Null when
    /// there is nothing to say (no output that can be read). <paramref name="wayland"/>: the desktop is a Wayland one.
    /// </summary>
    internal static PreflightCheck? DriverCheck(string? output, bool wayland)
    {
        const string title = "NVIDIA driver";
        if (string.IsNullOrWhiteSpace(output)) return null;
        // After a driver update without a restart the new programs meet the old kernel part, and nothing can use the card.
        if (output.Contains("version mismatch", StringComparison.OrdinalIgnoreCase))
            return new("nvidiadriver", title, CheckState.Problem,
                "The driver was updated but its old kernel part is still loaded: the game finds no graphics card until the PC is restarted.");
        var parts = output.Split('\n')[0].Split(',', 2);
        if (parts.Length < 2 || !int.TryParse(parts[0].Trim().Split('.')[0], NumberStyles.None, CultureInfo.InvariantCulture, out var major))
            return null;
        var (version, name) = (parts[0].Trim(), parts[1].Trim());
        return wayland && major < FirstExplicitSyncDriver
            ? new("nvidiadriver", title, CheckState.Warning,
                $"{name}, driver {version}. Drivers older than {FirstExplicitSyncDriver} can show frames out of order on Wayland: update the driver.")
            : new("nvidiadriver", title, CheckState.Ok, $"{name}, driver {version}.");
    }
}
