// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Models;

namespace AmericasLauncher.Services;

/// <summary>A monitor's rectangle in desktop pixels.</summary>
internal readonly record struct DisplayBounds(int Left, int Top, int Right, int Bottom);

/// <summary>
/// The monitors LarpCity can present on. Upstream reads them through DXGI and DisplayConfig, which only exist on Windows:
/// there is no such list on Linux (the game runs in Wine's own desktop), so <see cref="Connected"/> is empty there and
/// the monitor choice and the HDR notice stay hidden. <see cref="Select"/> is the same plain logic as upstream's.
/// </summary>
internal sealed record LarpCityDisplay(string Id, string Device, string Name, bool DefaultOutput, bool Active,
    bool? Supported, int? PeakNits, int? WhiteNits, DisplayBounds Bounds)
{
    public static List<LarpCityDisplay> Connected() => [];

    public static LarpCityMonitorSelection Select(List<LarpCityDisplay> displays, LarpCityHdr? hdr)
    {
        var runner = displays.Find(d => d.DefaultOutput);
        var target = displays.Find(d => string.Equals(d.Id, hdr?.MonitorId, StringComparison.OrdinalIgnoreCase));
        string? fallback = null;
        if (!string.IsNullOrEmpty(hdr?.MonitorId) && target == null)
        {
            var saved = string.IsNullOrWhiteSpace(hdr.MonitorName) ? "The saved game monitor" : hdr.MonitorName;
            var output = runner == null ? "the runner default" : $"{runner.Name} (runner default)";
            fallback = $"{saved} is unavailable. Using {output} until it reconnects.";
        }
        return new(target, runner, fallback);
    }

    /// <summary>Moving the game window to a monitor is Windows only.</summary>
    public bool PlaceWindow(IntPtr handle) => false;
}

internal sealed record LarpCityMonitorSelection(LarpCityDisplay? Target, LarpCityDisplay? RunnerDefault, string? FallbackNotice)
{
    public LarpCityDisplay? Effective => Target ?? RunnerDefault;

    // v1.3.0 checks adapter 0, output 0 before it considers the luminance overrides.
    public string? HdrNotice => Target is { Active: true } && RunnerDefault is { Active: false }
        ? $"LarpCity v1.3.0 falls back to SDR while Windows HDR is off on its first output ({RunnerDefault.Name})."
        : null;
}
