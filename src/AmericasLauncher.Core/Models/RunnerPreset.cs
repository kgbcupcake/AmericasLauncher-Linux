// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Models;

/// <summary>
/// One card of the Preset page: several per-runner settings in one pick. Console is "x", "s" or "auto" (by the card's
/// memory); Resolution is a LARP_RESOLUTION size or "default", and only applies to runners that take one.
/// </summary>
public sealed record RunnerPreset(string Id, string Name, string Subtitle, string Image, string Console, string Resolution)
{
    /// <summary>Cards with at most this much memory of their own get Series S on "auto" (8 GB, with room for how drivers count it).</summary>
    public const long SeriesSAtOrBelowMib = 8 * 1024 + 512;

    public static readonly IReadOnlyList<RunnerPreset> All =
    [
        new("quality", "QUALITY", "Series X · the game's resolution", "sunset-coast", "x", "default"),
        new("balanced", "BALANCED", "automatic by card · the game's resolution", "palms", "auto", "default"),
        new("performance", "PERFORMANCE", "Series S · 1920x1080", "night-drive", "s", "1920x1080"),
    ];

    public static RunnerPreset? Find(string? id) =>
        All.FirstOrDefault(p => string.Equals(p.Id, id, StringComparison.OrdinalIgnoreCase));

    /// <summary>The console this preset gives on a card with <paramref name="cardMib"/> of memory ("x" when unknown).</summary>
    public string ConsoleFor(long? cardMib) => Console != "auto" ? Console
        : cardMib is { } mib && mib <= SeriesSAtOrBelowMib ? "s" : "x";

    /// <summary>
    /// The preset a runner's current settings still match: the one it was given, when nothing was changed since; null
    /// (Custom) otherwise. <paramref name="resolution"/> is null for a runner without a resolution of its own.
    /// </summary>
    public static RunnerPreset? Matching(string? chosenId, string console, string? resolution, long? cardMib) =>
        Find(chosenId) is { } p && p.ConsoleFor(cardMib) == console
        && (resolution == null || string.Equals(p.Resolution, resolution, StringComparison.OrdinalIgnoreCase))
            ? p : null;
}
