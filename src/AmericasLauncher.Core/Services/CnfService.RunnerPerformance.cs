// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Services;

/// <summary>
/// The Performance page of each runner that documents its tuning variables: the switches (in groups) and the profiles
/// that set several at once, as VODKA's page has them. Only variables the runner's own documentation describes are
/// offered, each with the value its documentation gives:
/// Larpcity: docs/environment-variables.md of git.larpcity.xyz/larpcity/larp (each one checked in larp.exe v1.3.1);
/// Vodka-RDNA: the README of github.com/VGLALALA/vodka-rdna; Gimzzy: launcher/bin/extra-env.defaults.txt of
/// git.gtahub.st/gimzzy/GimzzyLarp. The original CNF, MiniXS, VIctory - Bogdy and Larp More Better document none.
/// </summary>
public static partial class CnfService
{
    /// <summary>A runner's Performance page: its name as the page shows it, its switches and its profiles (the first is its default).</summary>
    public sealed record RunnerPerformance(string Name, VodkaOption[] Options, VodkaProfile[] Profiles);

    public static readonly VodkaOption[] CommunityPerformanceOptions =
    [
        new("Keep warmed graphics pipelines in RAM (64 GB of RAM or more)", "LARP_KEEP_GRAPHICS_PIPELINES", "1", "", false, "Video memory"),
        new("Textures one level coarser (for a card whose memory fills)", "LARP_TEXTURE_DETAIL", "1", "", false, "Video memory"),
        new("CPU-visible video memory (NVIDIA with Resizable BAR)", "LARP_CVV", "1", "", false, "Video memory"),
        new("Wait up to 8 ms a frame for a pipeline being built (fewer hitches)", "LARP_PIPELINE_WAIT_MS", "8", "", false, "Shaders and pipelines"),
        new("Also prewarm each pipeline's fade-in variant", "LARP_QUAD_PREWARM", "1", "", false, "Shaders and pipelines"),
        new("Keep only the pipelines earlier runs drew", "LARP_KEEP_DRAWN_PIPELINES", "", "0", true, "Shaders and pipelines"),
        new("Keep the pipelines made while the world loads", "LARP_KEEP_WORLD_LOAD", "", "0", true, "Shaders and pipelines"),
        new("Compile at normal priority while the game waits at its menu", "LARP_PIPELINE_HOLD_PRIORITY", "normal", "", false, "Shaders and pipelines"),
        new("Five recording threads (the game's own; try it if the game freezes for seconds)", "LARP_SUBRENDER_WORKERS", "5", "", false, "Processor"),
        new("Reuse recent texture lookups per thread", "LARP_TEXTURE_AT_CACHE", "1", "", false, "Processor"),
        new("Even frame pacing", "LARP_EVEN_PACING", "1", "", false, "Frame pacing"),
        new("Pace frame generation from the first generated frame", "LARP_FG_PACE_MADE", "", "0", true, "Frame pacing"),
        new("AMD Anti-Lag 2 (AMD driver only)", "LARP_ANTILAG2", "1", "", false, "Frame pacing"),
        new("Start with the performance panel on (Simple; F9 cycles it in the game)", "LARP_PERF_OVERLAY", "mini", "", false, "Performance panel"),
        new("Convolution reverb (turn off to save processor time)", "LARP_DSP_REVERB", "", "0", true, "Audio"),
        new("Keep the sound's memory in RAM (against crackle after long stalls)", "LARP_AUDIO_LOCK", "1", "", false, "Audio"),
        new("Skip the logo and intro movies", "LARP_SKIP_BINK", "1", "", false, "Other"),
        new("Hide the startup shader heap and RAM speed warnings", "LARP_NO_ADVISOR", "1", "", false, "Other"),
    ];

    public static readonly VodkaProfile[] CommunityProfiles =
    [
        new("default", "Larpcity default", "Leaves all of these to Larpcity.", new Dictionary<string, bool>()),
        new("low-vram", "Low video memory (8 GB or less)",
            "Streams textures one level coarser, so the card's memory does not fill.",
            new Dictionary<string, bool> { ["LARP_TEXTURE_DETAIL"] = true }),
        new("smooth", "Smoothest (lots of RAM)",
            "Keeps warmed pipelines in RAM, prewarms their fade-in variants and waits up to 8 ms a frame for one being built, for fewer hitches.",
            new Dictionary<string, bool>
            {
                ["LARP_KEEP_GRAPHICS_PIPELINES"] = true, ["LARP_QUAD_PREWARM"] = true, ["LARP_PIPELINE_WAIT_MS"] = true,
            }),
        new("freezes", "Seconds-long freezes",
            "Uses the game's own five recording threads, which its documentation suggests when the game freezes for seconds in busy places.",
            new Dictionary<string, bool> { ["LARP_SUBRENDER_WORKERS"] = true }),
    ];

    public static readonly VodkaOption[] VodkaRdnaPerformanceOptions =
    [
        new("Keep extra base pipelines in RAM (slower start, more memory)", "LARP_KEEP_GRAPHICS_PIPELINES", "base", "", false, "Video memory"),
        new("Build graphics pipelines lazily", "LARP_LAZY_PIPELINES", "1", "", false, "Shaders and pipelines"),
        new("Two pipeline workers while in the world", "LARP_IN_WORLD_PIPELINE_WORKERS", "2", "", false, "Shaders and pipelines"),
        new("Show the compile banner only during startup", "LARP_PIPELINE_BANNER", "startup", "", false, "Shaders and pipelines"),
        new("Background work on efficiency cores (hybrid CPUs)", "LARP_BG_ECORES", "", "0", true, "Processor"),
        new("Translator threads at normal priority", "LARP_THIN_PRIORITY", "normal", "", false, "Processor"),
        new("Raise an awaited translator above the game's threads", "LARP_THIN_BOOST", "highest", "", false, "Processor"),
        new("Pause decompression while the game waits on translators", "LARP_DSTORAGE_YIELD_MS", "4", "", false, "Processor"),
        new("Frame-start pacing", "LARP_EVEN_PACING", "", "0", true, "Frame pacing"),
        new("Pace FSR frame generation from the first generated frame", "LARP_FG_PACE_MADE", "1", "", false, "Frame pacing"),
        new("Guard indirect lighting work (for GPU hangs)", "LARP_GUARD_RT_DISPATCH", "1", "", false, "Stability"),
        new("Guard indirect mesh draws (for hangs seen on RX 7900 XT)", "LARP_GUARD_MESH_INDIRECT", "1", "", false, "Stability"),
        new("Check indirect argument ranges (turn off for compatibility)", "LARP_REJECT_INDIRECT_RANGES", "", "0", true, "Stability"),
        new("Apply F10 upscaler changes at the next start (if they reset the device)", "LARP_DEFER_UPSCALER_RESET", "1", "", false, "Stability"),
        new("Draw the interface on its own plane at 4K (minimap or text distorts with FSR 2x)", "LARP_4K_UI_PLANE", "1", "", false, "Other"),
        new("Depth of field", "LARP_DEPTH_OF_FIELD", "", "0", true, "Effects"),
        new("Vignette", "LARP_VIGNETTE", "", "0", true, "Effects"),
        new("Aiming and driving vignette", "LARP_AIM_VIGNETTE", "", "0", true, "Effects"),
        new("Dark screen edges", "LARP_DARK_EDGES", "", "0", true, "Effects"),
        new("Heat haze", "LARP_HEAT_HAZE", "", "0", true, "Effects"),
    ];

    public static readonly VodkaProfile[] VodkaRdnaProfiles =
    [
        new("default", "Vodka-RDNA default", "Leaves all of these to Vodka-RDNA.", new Dictionary<string, bool>()),
        new("hangs", "GPU hangs",
            "Guards indirect lighting work and indirect mesh draws, the README's first steps when the card hangs.",
            new Dictionary<string, bool> { ["LARP_GUARD_RT_DISPATCH"] = true, ["LARP_GUARD_MESH_INDIRECT"] = true }),
        new("low-memory", "Less memory",
            "Builds pipelines lazily with two workers in the world.",
            new Dictionary<string, bool> { ["LARP_LAZY_PIPELINES"] = true, ["LARP_IN_WORLD_PIPELINE_WORKERS"] = true }),
        new("few-effects", "Fewer effects",
            "Turns off depth of field, vignettes, dark edges and heat haze.",
            new Dictionary<string, bool>
            {
                ["LARP_DEPTH_OF_FIELD"] = false, ["LARP_VIGNETTE"] = false, ["LARP_AIM_VIGNETTE"] = false,
                ["LARP_DARK_EDGES"] = false, ["LARP_HEAT_HAZE"] = false,
            }),
    ];

    /// <summary>
    /// Gimzzy's extra-env.defaults.txt, as switches. They are on in that file, so they show on unless the player's own
    /// bin\extra-env.txt replaces it; a switch turned here wins over either file.
    /// </summary>
    public static readonly VodkaOption[] GimzzyPerformanceOptions =
    [
        new("Compile shaders while you play (less stutter after the menu; an object can show a frame late)", "LARP_COMPILE_ASYNC", "1", "", true, "Shaders and pipelines",
            new Dictionary<string, string> { ["LARP_URGENT_THREADS"] = "1", ["LARP_URGENT_HELP"] = "1", ["LARP_ASYNC_GRACE"] = "8", ["LARP_KEEP_SIBLINGS"] = "1" }),
        new("Give frame generation the game camera (no flicker on bumpers; off if edges ghost)", "LARP_SLFG_MATRICES", "1", "0", true, "Frame generation"),
        new("Decode more sound ahead (against crackle)", "LARP_AUDIO_BUFFER_MS", "250", "", true, "Audio"),
    ];

    public static readonly VodkaProfile[] GimzzyProfiles =
    [
        new("default", "Gimzzy default", "Leaves all of these to Gimzzy's extra-env file.", new Dictionary<string, bool>()),
        new("plain", "Plain (troubleshooting)",
            "Turns every switch of Gimzzy's extra-env file off: shaders compile before a draw again, and sound and frame generation are the game's own.",
            new Dictionary<string, bool> { ["LARP_COMPILE_ASYNC"] = false, ["LARP_SLFG_MATRICES"] = false, ["LARP_AUDIO_BUFFER_MS"] = false }),
    ];

    /// <summary>The runner's Performance page, or null when the runner documents no tuning variables.</summary>
    public static RunnerPerformance? PerformanceFor(CnfRunner runner) => runner switch
    {
        CnfRunner.Vodka => new("VODKA", VodkaPerformanceOptions, VodkaProfiles),
        CnfRunner.VodkaRdna => new("Vodka-RDNA", VodkaRdnaPerformanceOptions, VodkaRdnaProfiles),
        CnfRunner.Community => new("Larpcity", CommunityPerformanceOptions, CommunityProfiles),
        CnfRunner.Gimzzy => new("Gimzzy", GimzzyPerformanceOptions, GimzzyProfiles),
        _ => null,
    };

    /// <summary>The profile whose choices are exactly the player's for the page's switches, or null for a custom mix.</summary>
    public static VodkaProfile? MatchingProfile(RunnerPerformance page, IReadOnlyDictionary<string, bool>? choices) =>
        page.Profiles.FirstOrDefault(p => page.Options.All(o => VodkaOptionOn(o, p.Choices) == VodkaOptionOn(o, choices)));

    /// <summary>Put one switch into the start: its value (and the variables it brings along) when set, else none of them.</summary>
    public static void ApplyOption(IDictionary<string, string?> environment, VodkaOption option, bool on)
    {
        var value = on ? option.OnValue : option.OffValue;
        if (value.Length > 0) environment[option.Key] = value;
        else environment.Remove(option.Key);
        if (option.Also == null) return;
        foreach (var (key, also) in option.Also)
            if (on) environment[key] = also;
            else environment.Remove(key);
    }

    /// <summary>Put the player's choices for a runner's Performance switches into its start. A switch never chosen is left alone.</summary>
    public static void ApplyPerformanceOptions(IDictionary<string, string?> environment, IEnumerable<VodkaOption> options, IReadOnlyDictionary<string, bool>? choices)
    {
        if (choices == null) return;
        foreach (var option in options)
            if (choices.TryGetValue(option.Key, out var on)) ApplyOption(environment, option, on);
    }
}
