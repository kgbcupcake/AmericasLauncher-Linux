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
