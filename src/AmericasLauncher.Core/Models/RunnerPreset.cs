// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;

namespace AmericasLauncher.Models;

/// <summary>
/// One preset card of a Larp Based runner's page: several of the runner's start settings in one pick. Console,
/// RayTracing and MemoryProfile may be "auto" (decided by the card's memory). Resolution (a LARP_RESOLUTION size or
/// "default") only applies to runners that take one; ray tracing to the VODKA family; the memory profile (a
/// CnfService.VodkaProfiles id, for the Video memory and Shaders and pipelines switches) and the effects to VODKA
/// itself. Fixes, personal choices, the processor switches and the troubleshooting switches are never touched.
/// </summary>
public sealed record RunnerPreset(string Id, string Name, string Image, string Console, string Resolution, string RayTracing,
    string MemoryProfile, bool Effects)
{
    /// <summary>Cards with at most this much memory of their own count as small on "auto" (8 GB, with room for how drivers count it).</summary>
    public const long SmallCardAtOrBelowMib = 8 * 1024 + 512;

    public const string RayTracingKey = "LARP_RT";

    /// <summary>The effects Performance turns off (the others are left to the player).</summary>
    public static readonly string[] EffectKeys = ["LARP_DEPTH_OF_FIELD", "LARP_HEAT_HAZE"];

    /// <summary>The Performance window groups a memory profile sets; the other groups are left to the player.</summary>
    public static readonly string[] ProfileGroups = ["Video memory", "Shaders and pipelines"];

    public static readonly IReadOnlyList<RunnerPreset> All =
    [
        new("quality", "QUALITY", "sunset-coast", "x", "default", "on", "smooth", true),
        new("balanced", "BALANCED", "palms", "auto", "default", "auto", "auto", true),
        new("performance", "PERFORMANCE", "night-drive", "s", "1920x1080", "off", "low-vram", false),
    ];

    public static RunnerPreset? Find(string? id) =>
        All.FirstOrDefault(p => string.Equals(p.Id, id, StringComparison.OrdinalIgnoreCase));

    private static bool SmallCard(long? cardMib) => cardMib is { } mib && mib <= SmallCardAtOrBelowMib;

    /// <summary>The console this preset gives on a card with <paramref name="cardMib"/> of memory ("x" when unknown).</summary>
    public string ConsoleFor(long? cardMib) => Console != "auto" ? Console : SmallCard(cardMib) ? "s" : "x";

    /// <summary>Whether this preset turns VODKA's hardware ray tracing on (on when the card's memory is unknown).</summary>
    public bool RayTracingFor(long? cardMib) => RayTracing == "on" || (RayTracing == "auto" && !SmallCard(cardMib));

    /// <summary>The VODKA performance profile this preset uses on this card.</summary>
    public CnfService.VodkaProfile ProfileFor(long? cardMib) => CnfService.VodkaProfiles.First(p => p.Id ==
        (MemoryProfile != "auto" ? MemoryProfile : SmallCard(cardMib) ? "low-vram" : "rtx3080-10gb"));

    /// <summary>
    /// The VODKA choices this preset sets: key -> on/off, or null to leave the variable to VODKA. Only ray tracing for
    /// Vodka-RDNA (<paramref name="performanceOptions"/> false), which has no Performance window.
    /// </summary>
    public IReadOnlyDictionary<string, bool?> VodkaTargets(long? cardMib, bool performanceOptions)
    {
        var targets = new Dictionary<string, bool?> { [RayTracingKey] = RayTracingFor(cardMib) };
        if (!performanceOptions) return targets;
        var profile = ProfileFor(cardMib);
        foreach (var option in CnfService.VodkaPerformanceOptions.Where(o => ProfileGroups.Contains(o.Group)))
            targets[option.Key] = profile.Choices.TryGetValue(option.Key, out var on) ? on : null;
        foreach (var key in EffectKeys) targets[key] = Effects ? null : false;
        return targets;
    }

    public static CnfService.VodkaOption VodkaOption(string key) =>
        CnfService.VodkaOptions.Concat(CnfService.VodkaPerformanceOptions).First(o => o.Key == key);

    /// <summary>Whether an option ends up on with this target (null: VODKA's own default).</summary>
    public static bool TargetOn(string key, bool? target) => target ?? VodkaOption(key).DefaultOn;

    /// <summary>The settings this preset changes, a line each, for the card's tooltip.</summary>
    public IEnumerable<string> Describe(long? cardMib, bool hasResolution, bool rayTracing, bool performanceOptions)
    {
        yield return Console == "auto" && cardMib == null ? "Quick Play: Series X (Series S on an 8 GB card)" : $"Quick Play: Series {ConsoleFor(cardMib).ToUpperInvariant()}";
        if (hasResolution) yield return "Resolution: " + (Resolution == "default" ? "the game's" : Resolution);
        if (rayTracing) yield return "Hardware ray tracing: " + (RayTracingFor(cardMib) ? "on" : "off");
        if (!performanceOptions) yield break;
        yield return $"Video memory and pipelines (Performance): {ProfileFor(cardMib).Name}";
        yield return "Depth of field and heat haze: " + (Effects ? "VODKA's default (on)" : "off");
    }

    /// <summary>What the card says under its name.</summary>
    public string Subtitle(long? cardMib, bool hasResolution, bool hasRayTracing)
    {
        var parts = new List<string> { Console == "auto" && cardMib is { } mib
            ? $"Series {ConsoleFor(cardMib).ToUpperInvariant()} for your {mib / 1024} GB card"
            : Console == "auto" ? "Console by card" : $"Series {Console.ToUpperInvariant()}" };
        if (hasRayTracing) parts.Add(RayTracing == "auto" && cardMib == null ? "ray tracing by card" : RayTracingFor(cardMib) ? "ray tracing" : "no ray tracing");
        if (hasResolution && Resolution != "default") parts.Add(Resolution);
        return string.Join(" · ", parts);
    }

    /// <summary>
    /// The preset a runner's current settings still match: the one it was given, when nothing it sets was changed
    /// since; null (Custom) otherwise. <paramref name="resolution"/> is null for a runner without one; <paramref
    /// name="vodkaChoices"/> null for a runner outside the VODKA family.
    /// </summary>
    public static RunnerPreset? Matching(string? chosenId, string console, string? resolution, long? cardMib,
        IReadOnlyDictionary<string, bool>? vodkaChoices = null, bool vodka = false, bool performanceOptions = false)
    {
        if (Find(chosenId) is not { } p || p.ConsoleFor(cardMib) != console) return null;
        if (resolution != null && !string.Equals(p.Resolution, resolution, StringComparison.OrdinalIgnoreCase)) return null;
        if (vodka && p.VodkaTargets(cardMib, performanceOptions).Any(t =>
                TargetOn(t.Key, t.Value) != CnfService.VodkaOptionOn(VodkaOption(t.Key), vodkaChoices)))
            return null;
        return p;
    }
}
