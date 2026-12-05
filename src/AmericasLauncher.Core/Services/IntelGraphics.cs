// SPDX-License-Identifier: GPL-2.0-only
using System.IO;

namespace AmericasLauncher.Services;

/// <summary>
/// The Intel preset of Settings > Linux (Mesa's ANV driver). Two things, both ignored by other drivers' own
/// settings: Mesa's shader cache gets its own folder and 10 GB instead of Mesa's 1 GB (a runner's pipelines take
/// more, and what does not fit is compiled again at the next start), and on a PC with a second graphics card the
/// game is shown the Intel one only, so it does not start on the other.
/// </summary>
public static class IntelGraphics
{
    public const string IntelVendor = "0x8086";

    public static string ShaderCacheDir => Path.Combine(
        Environment.GetEnvironmentVariable("XDG_CACHE_HOME") is { Length: > 0 } xdg ? xdg
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".cache"),
        "AmericasLauncher", "mesa");

    /// <summary>The PCI vendor of each graphics card ("0x8086", "0x10de"), from /sys/class/drm/card*/device/vendor.</summary>
    public static List<string> CardVendors(string drmRoot = "/sys/class/drm")
    {
        var vendors = new List<string>();
        try
        {
            if (!Directory.Exists(drmRoot)) return vendors;
            foreach (var card in Directory.EnumerateDirectories(drmRoot, "card*").OrderBy(d => d, StringComparer.Ordinal))
            {
                if (Path.GetFileName(card).Contains('-')) continue;   // card1-DP-1: an output, not a card
                var file = Path.Combine(card, "device", "vendor");
                if (File.Exists(file)) vendors.Add(File.ReadAllText(file).Trim().ToLowerInvariant());
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* what was read so far */ }
        return vendors;
    }

    public static bool HasIntel(IEnumerable<string> vendors) => vendors.Contains(IntelVendor);

    /// <summary>
    /// The variables a start gets. The device filters (vkd3d-proton's and DXVK's: only cards with "Intel" in their
    /// name are offered to the game) are set only when there is an Intel card and another one beside it: without
    /// an Intel card they would leave the game no card at all.
    /// </summary>
    public static List<(string Name, string Value)> StartEnvironment(IReadOnlyCollection<string> vendors, string cacheDir)
    {
        var env = new List<(string, string)>
        {
            ("MESA_SHADER_CACHE_DIR", cacheDir),
            ("MESA_SHADER_CACHE_MAX_SIZE", "10G"),
        };
        if (HasIntel(vendors) && vendors.Any(v => v != IntelVendor))
        {
            env.Add(("VKD3D_FILTER_DEVICE_NAME", "Intel"));
            env.Add(("DXVK_FILTER_DEVICE_NAME", "Intel"));
        }
        return env;
    }
}
