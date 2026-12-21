// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Services;

/// <summary>
/// The Performance page of each runner that documents its tuning variables: the switches (in groups) and the profiles
/// that set several at once, as VODKA's page has them. Only variables the runner's own documentation describes are
/// offered, each with the value its documentation gives:
/// Larpcity: docs/environment-variables.md of git.larpcity.xyz/larpcity/larp (each one checked in larp.exe v1.3.1);
/// Vodka-RDNA: the README of github.com/VGLALALA/vodka-rdna; Gimzzy: launcher/bin/extra-env.defaults.txt of
/// git.gtahub.st/gimzzy/GimzzyLarp. The original CNF, MiniXS, VIctory - Bogdy and Larp More Better (and Gimzzy, beyond
/// its own file) get the shared larp switches that Larpcity's and Larp More Better's references describe alike
/// (<see cref="LarpPerformanceOptions"/>, <see cref="LarpGameOptions"/>), each one only when the installed exe reads it
/// (<see cref="ExeReads"/>): all of these runners are forks of the same larp, which names its variables the same way.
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

    /// <summary>The shared larp tuning switches (Larpcity's list, the same variables in Larp More Better's reference).</summary>
    public static VodkaOption[] LarpPerformanceOptions => CommunityPerformanceOptions;

    /// <summary>
    /// The options grid of a runner other than VODKA (VODKA has its own, <see cref="VodkaOptions"/>): the game options both
    /// references describe. Allow tearing is on unless turned off, as in VODKA's grid.
    /// </summary>
    public static readonly VodkaOption[] LarpGameOptions =
    [
        new("Allow tearing", "LARP_NO_TEARING", "", "1", true),
        new("Weather fix", "LARP_WEATHER_FIX", "1", "", false),
        new("Fix road loading", "LARP_DSTORAGE_WORKERS", "6", "", false),
        new("Skip intro movie", "LARP_SKIP_INTRO", "1", "", false),
        new("HDR (Windows HDR on)", "LARP_HDR", "1", "", false),
        new("Borderless window", "LARP_DISPLAY_MODE", "borderless", "", false),
    ];

    /// <summary>The game options Pre-settings leaves to the player (as VSync and Ultrawide on VODKA).</summary>
    public static readonly string[] LarpGameOptionsLeftAlone = ["LARP_HDR", "LARP_DISPLAY_MODE"];

    /// <summary>Every variable whose presence the exe is checked for.</summary>
    public static IEnumerable<string> CheckedVariables =>
        LarpPerformanceOptions.Concat(LarpGameOptions).Concat(GimzzyPerformanceOptions).Select(o => o.Key).Distinct();

    /// <summary>
    /// The runner's Performance page. VODKA, Vodka-RDNA and Larpcity have their own documented lists; Gimzzy its
    /// extra-env switches plus the shared ones its exe reads; the others the shared ones their exe reads
    /// (<paramref name="exeReads"/>, null when the exe is not there: then the page has no switches yet).
    /// </summary>
    public static RunnerPerformance PerformanceFor(CnfRunner runner, string name = "", IReadOnlySet<string>? exeReads = null)
    {
        switch (runner)
        {
            case CnfRunner.Vodka: return new("VODKA", VodkaPerformanceOptions, VodkaProfiles);
            case CnfRunner.VodkaRdna: return new("Vodka-RDNA", VodkaRdnaPerformanceOptions, VodkaRdnaProfiles);
            case CnfRunner.Community: return new("Larpcity", CommunityPerformanceOptions, CommunityProfiles);
        }
        var shared = LarpPerformanceOptions.Where(o => exeReads?.Contains(o.Key) == true);
        if (runner == CnfRunner.Gimzzy)
        {
            var own = GimzzyPerformanceOptions.Concat(shared.Where(o => GimzzyPerformanceOptions.All(g => g.Key != o.Key))).ToArray();
            return new("Gimzzy", own, GimzzyProfiles.Concat(SharedProfiles(own, "")).ToArray());
        }
        var options = shared.ToArray();
        var title = name.Length > 0 ? name : runner.ToString();
        return new(title, options, SharedProfiles(options, title).ToArray());
    }

    /// <summary>Larpcity's profiles for a runner with the shared switches: those whose every switch the runner has.
    /// <paramref name="title"/>: the name of the runner's own default ("" leaves the default out).</summary>
    private static IEnumerable<VodkaProfile> SharedProfiles(VodkaOption[] options, string title)
    {
        if (title.Length > 0) yield return new("default", title + " default", $"Leaves all of these to {title}.", new Dictionary<string, bool>());
        foreach (var p in CommunityProfiles.Skip(1))
            if (p.Choices.Keys.All(k => options.Any(o => o.Key == k))) yield return p;
    }

    /// <summary>The options grid of a runner other than VODKA and Vodka-RDNA: the shared game options its exe reads.</summary>
    public static VodkaOption[] GameOptionsFor(IReadOnlySet<string>? exeReads) =>
        LarpGameOptions.Where(o => exeReads?.Contains(o.Key) == true).ToArray();

    private static readonly Dictionary<string, (long Length, DateTime Written, IReadOnlySet<string> Reads)> ExeReadsCache = new();

    /// <summary>
    /// The variables of <see cref="CheckedVariables"/> whose names are in the exe: the larp forks are Rust programs, whose
    /// names lie in the file as UTF-8, often run together ("LARP_ALIASLARP_..."), so a name counts where it is followed by
    /// something that cannot continue it, or by the next "LARP_". Null when the file is not there. Kept per file and date.
    /// </summary>
    public static IReadOnlySet<string>? ExeReads(string exePath)
    {
        try
        {
            var info = new FileInfo(exePath);
            if (!info.Exists) return null;
            lock (ExeReadsCache)
                if (ExeReadsCache.TryGetValue(info.FullName, out var hit) && hit.Length == info.Length && hit.Written == info.LastWriteTimeUtc)
                    return hit.Reads;
            var bytes = File.ReadAllBytes(info.FullName);
            var reads = new HashSet<string>(CheckedVariables.Where(k => Names(bytes, k)));
            lock (ExeReadsCache) ExeReadsCache[info.FullName] = (info.Length, info.LastWriteTimeUtc, reads);
            return reads;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return null; }
    }

    /// <summary>Whether <paramref name="bytes"/> hold the variable name <paramref name="key"/> as a whole name.</summary>
    public static bool Names(ReadOnlySpan<byte> bytes, string key)
    {
        var name = System.Text.Encoding.ASCII.GetBytes(key);
        var next = "LARP_"u8;
        for (var at = bytes.IndexOf(name); at >= 0;)
        {
            var end = at + name.Length;
            if (end >= bytes.Length) return true;
            var c = bytes[end];
            if (!(c is >= (byte)'A' and <= (byte)'Z' or >= (byte)'0' and <= (byte)'9' or (byte)'_') || bytes[end..].StartsWith(next)) return true;
            var rest = bytes[end..].IndexOf(name);
            if (rest < 0) return false;
            at = end + rest;
        }
        return false;
    }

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

    /// <summary>
    /// The player's choices as env.ini lines (Larp More Better: its launchers clear inherited LARP_* variables, but its
    /// env.ini wins last, where an empty value hands the variable back to the game). Only chosen switches are named.
    /// </summary>
    public static List<(string Name, string Value)> EnvIniValues(IEnumerable<VodkaOption> switches, IReadOnlyDictionary<string, bool>? choices, string resolution)
    {
        var lines = new List<(string, string)>();
        foreach (var option in switches)
        {
            if (choices == null || !choices.TryGetValue(option.Key, out var on)) continue;
            lines.Add((option.Key, on ? option.OnValue : option.OffValue));
            if (option.Also != null)
                foreach (var (key, value) in option.Also) lines.Add((key, on ? value : ""));
        }
        if (resolution is { Length: > 0 } and not "default" and not "ultrawide") lines.Add(("LARP_RESOLUTION", resolution));
        return lines;
    }

    /// <summary>The comment on the env.ini lines the launcher writes, so it changes only its own lines.</summary>
    public const string EnvIniMark = "# Americas Launcher";

    /// <summary>env.ini with the launcher's earlier lines taken out and <paramref name="values"/> added at the end (the
    /// later line wins); every other line stays as it is.</summary>
    public static string WithEnvIniValues(string text, IEnumerable<(string Name, string Value)> values)
    {
        var lines = text.Replace("\r\n", "\n").Split('\n').Where(l => !l.TrimEnd().EndsWith(EnvIniMark, StringComparison.Ordinal)).ToList();
        while (lines.Count > 0 && lines[^1].Trim().Length == 0) lines.RemoveAt(lines.Count - 1);
        foreach (var (name, value) in values) lines.Add($"{name} = {value} {EnvIniMark}");
        return lines.Count == 0 ? "" : string.Join("\n", lines) + "\n";
    }

    /// <summary>Put the player's choices for a runner's Performance switches into its start. A switch never chosen is left alone.</summary>
    public static void ApplyPerformanceOptions(IDictionary<string, string?> environment, IEnumerable<VodkaOption> options, IReadOnlyDictionary<string, bool>? choices)
    {
        if (choices == null) return;
        foreach (var option in options)
            if (choices.TryGetValue(option.Key, out var on)) ApplyOption(environment, option, on);
    }
}
