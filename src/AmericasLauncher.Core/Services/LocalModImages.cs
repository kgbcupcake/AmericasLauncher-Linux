// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Services;

/// <summary>
/// Finds card art for a mod that was installed by hand (a file in the runner's folder, no catalog record) by matching
/// its name against the catalogs the launcher already has. Only an exact match after dropping case and punctuation
/// counts ("phone_kit" = "Phone Kit"), and a name that matches different mods with different art gets none, so a card
/// never shows another mod's picture.
/// </summary>
internal static class LocalModImages
{
    /// <summary>
    /// Built-in art for a hand-installed file the launcher knows: a GTA6 Mods listing to take the picture from, the VISE
    /// banner (VISE's own bundled plugins), or an icon glyph from the launcher's icon font, with the card's label.
    /// </summary>
    internal sealed record KnownArt(string Label, string? Gta6Slug = null, bool ViseBanner = false, string? Glyph = null);

    // Font Awesome 6 Free (solid) code points, as in the launcher's icon font.
    internal const string PhoneGlyph = "\uf3cd", ScriptGlyph = "\uf121", PluginGlyph = "\uf12e";

    /// <summary>What the launcher knows about a hand-installed file by its name, or null.</summary>
    internal static KnownArt? Known(string name)
    {
        var key = PortwatchDetect.Key(Path.GetFileNameWithoutExtension(name.Trim()));
        return key switch
        {
            // Plugins that ship inside the VISE bundle (vise-bundle.json "bundled_plugins").
            "visemnk" or "visetextures" or "visevfs" or "visemenu" => new("VISE PLUGIN", ViseBanner: true),
            // The Viscord script installs as discord_rpc.luau.
            "discordrpc" => new("DISCORD", Gta6Slug: "viscord-discord-rich-presence"),
            // The shared phone app host used by Real Garages, Vice Living and others.
            "phonekit" or "phonekitruntime" or "phonekithost" => new("PHONE KIT", Glyph: PhoneGlyph),
            _ => null
        };
    }

    /// <summary>The icon for a hand-installed file nothing else has art for: a script or a plugin.</summary>
    internal static string FallbackGlyph(IEnumerable<string> files) =>
        files.Select(f => f.EndsWith(PortwatchModSwitches.DisabledSuffix, StringComparison.OrdinalIgnoreCase)
                ? f[..^PortwatchModSwitches.DisabledSuffix.Length] : f)
            .Any(f => Path.GetExtension(f).ToLowerInvariant() is ".lua" or ".luau") ? ScriptGlyph : PluginGlyph;

    /// <summary>The picture of the GTA6 Mods listing with this slug, or null.</summary>
    internal static string? Gta6Image(string slug, IEnumerable<Gta6ModsItem>? gta6Mods) =>
        (gta6Mods ?? []).FirstOrDefault(m => m.Slug.Equals(slug, StringComparison.OrdinalIgnoreCase) && m.ImageUrl.Length > 0)?.ImageUrl;

    // Shorter keys ("ui", "fps") match too many unrelated mods.
    private const int MinKeyLength = 4;

    internal static string? Find(string name, IEnumerable<PortwatchMod>? portwatch, IEnumerable<Gta6ModsItem>? gta6Mods)
    {
        var key = PortwatchDetect.Key(Path.GetFileNameWithoutExtension(name.Trim()));
        if (key.Length < MinKeyLength) return null;

        var portwatchImages = (portwatch ?? [])
            .Where(m => PortwatchDetect.Key(m.Id) == key || PortwatchDetect.Key(m.Name) == key)
            .Select(m => m.ImageUrl.Length > 0 ? m.ImageUrl : m.AvatarUrl)
            .Where(url => url.Length > 0).Distinct(StringComparer.Ordinal).ToList();
        if (portwatchImages.Count > 0) return portwatchImages.Count == 1 ? portwatchImages[0] : null;

        var gta6Images = (gta6Mods ?? [])
            .Where(m => PortwatchDetect.Key(m.Slug) == key || PortwatchDetect.Key(m.Name) == key)
            .Select(m => m.ImageUrl).Where(url => url.Length > 0).Distinct(StringComparer.Ordinal).ToList();
        return gta6Images.Count == 1 ? gta6Images[0] : null;
    }
}
