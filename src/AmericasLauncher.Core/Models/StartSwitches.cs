// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Models;

/// <summary>
/// The optional switches of Settings > NVIDIA and Settings > Performance as a play profile keeps them. All are off
/// until the user turns them on.
/// </summary>
public sealed class StartSwitches
{
    public bool NvidiaOffload { get; set; }
    public bool NvidiaSmoothMotion { get; set; }
    public bool NvidiaDlssUpgrade { get; set; }
    public bool NvidiaVrrOff { get; set; }
    public bool FrameLimitOn { get; set; }
    public int FrameLimit { get; set; } = 60;
    public bool PerformanceCores { get; set; }
    public bool LowLatency { get; set; }
    public bool WineWayland { get; set; }
    public bool Lsfg { get; set; }
    public int LsfgMultiplier { get; set; } = 2;
    public bool LsfgPerformance { get; set; }

    public static StartSwitches From(AppConfig c) => new()
    {
        NvidiaOffload = c.UseNvidiaOffload, NvidiaSmoothMotion = c.UseNvidiaSmoothMotion, NvidiaDlssUpgrade = c.UseNvidiaDlssUpgrade,
        NvidiaVrrOff = c.UseNvidiaVrrOff, FrameLimitOn = c.UseFrameLimit, FrameLimit = c.FrameLimit,
        PerformanceCores = c.UsePerformanceCores, LowLatency = c.UseLowLatency, WineWayland = c.UseWineWayland,
        Lsfg = c.UseLsfg, LsfgMultiplier = c.LsfgMultiplier, LsfgPerformance = c.UseLsfgPerformance,
    };

    public void ApplyTo(AppConfig c)
    {
        c.UseNvidiaOffload = NvidiaOffload; c.UseNvidiaSmoothMotion = NvidiaSmoothMotion; c.UseNvidiaDlssUpgrade = NvidiaDlssUpgrade;
        c.UseNvidiaVrrOff = NvidiaVrrOff; c.UseFrameLimit = FrameLimitOn; c.FrameLimit = FrameLimit;
        c.UsePerformanceCores = PerformanceCores; c.UseLowLatency = LowLatency; c.UseWineWayland = WineWayland;
        c.UseLsfg = Lsfg; c.LsfgMultiplier = LsfgMultiplier; c.UseLsfgPerformance = LsfgPerformance;
    }

    /// <summary>The switches that are on, for a line of text ("Smooth Motion", "at most 72 fps").</summary>
    public List<string> Names()
    {
        var on = new List<string>();
        if (NvidiaOffload) on.Add("NVIDIA card");
        if (NvidiaSmoothMotion) on.Add("Smooth Motion");
        if (NvidiaDlssUpgrade) on.Add("newest DLSS");
        if (NvidiaVrrOff) on.Add("variable refresh off");
        if (FrameLimitOn && FrameLimit is >= 10 and <= 1000) on.Add($"at most {FrameLimit} fps");
        if (PerformanceCores) on.Add("performance cores");
        if (LowLatency) on.Add("low input delay");
        if (WineWayland) on.Add("Wayland driver");
        if (Lsfg) on.Add($"lsfg-vk {Math.Clamp(LsfgMultiplier, 2, 4)}x");
        return on;
    }
}
