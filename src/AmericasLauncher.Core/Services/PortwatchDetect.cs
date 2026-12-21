// SPDX-License-Identifier: GPL-2.0-only
using System.IO;

namespace AmericasLauncher.Services;

/// <summary>A Portwatch mod found in a runner by its files, however it was installed.</summary>
internal sealed record PortwatchFound(string ModId, string Build, string RunnerName, List<string> Files);
internal sealed record LocalModFound(string Name, List<string> Files);

/// <summary>
/// Finds the Portwatch mods present in each runner by looking at the files where mods load from: the runner's mods
/// folder (.dll, .asi), and the plugins (.asi) and scripts (.luau) folders beside its executable. A file belongs to a mod
/// when its name, ignoring case, spaces and punctuation, is the mod's name or its repository's name ("Kerosene.asi" is
/// Kerosene, not "EZ Kerosene"). A mod installed some other way, or whose files have other names, is not found here;
/// the launcher's own install record covers what it installed.
/// </summary>
internal static class PortwatchDetect
{
    internal static string Key(string text) => new(text.Where(char.IsLetterOrDigit).Select(char.ToLowerInvariant).ToArray());

    /// <summary>The mod files a runner has, where a mod would load from.</summary>
    internal static IEnumerable<string> Candidates(PortwatchRunner runner)
    {
        var bin = Path.GetDirectoryName(runner.Exe);
        var places = new List<(string? Dir, string[] Ext)>
        {
            (runner.Mods, [".dll", ".asi"]),
            (bin == null ? null : Path.Combine(bin, "plugins"), [".asi"]),
            (bin == null ? null : Path.Combine(bin, "scripts"), [".luau"]),
        };
        foreach (var (dir, ext) in places)
            foreach (var file in CandidateFiles(dir, ext)) yield return file;
    }

    internal static IEnumerable<string> ModsFolderCandidates(string? folder) =>
        CandidateFiles(folder, [".dll", ".asi"]);

    private static IEnumerable<string> CandidateFiles(string? dir, string[] ext)
    {
        if (dir == null || !Directory.Exists(dir)) yield break;
        string[] files;
        try { files = Directory.GetFiles(dir); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { yield break; }
        foreach (var file in files)
        {
            var activePath = file.EndsWith(PortwatchModSwitches.DisabledSuffix, StringComparison.OrdinalIgnoreCase)
                ? file[..^PortwatchModSwitches.DisabledSuffix.Length] : file;
            if (ext.Contains(Path.GetExtension(activePath).ToLowerInvariant())) yield return file;
        }
    }

    /// <param name="skip">Files already accounted for (the launcher's install record), not attributed again.</param>
    internal static List<PortwatchFound> Find(IEnumerable<PortwatchMod> mods, IEnumerable<PortwatchRunner> runners,
        ISet<string>? skip = null, bool includeBuiltIns = false)
    {
        // Name key -> mods with that key. Launcher-owned installers are left to their cards unless requested by the Installed page.
        var byKey = new Dictionary<string, List<PortwatchMod>>();
        foreach (var mod in mods.Where(m => (includeBuiltIns || m.BuiltIn == null) && m.Category != "launchers"))
            foreach (var key in new[] { Key(mod.Name), Key(mod.Repo.Split('/').Last()) }.Concat(KnownNames(mod.BuiltIn))
                         .Where(k => k.Length >= 4).Distinct())
            {
                if (!byKey.TryGetValue(key, out var list)) byKey[key] = list = new();
                list.Add(mod);
            }

        var found = new List<PortwatchFound>();
        foreach (var runner in runners)
            foreach (var file in Candidates(runner))
            {
                var activePath = file.EndsWith(PortwatchModSwitches.DisabledSuffix, StringComparison.OrdinalIgnoreCase)
                    ? file[..^PortwatchModSwitches.DisabledSuffix.Length] : file;
                if (skip != null && (skip.Contains(file) || skip.Contains(activePath) || skip.Contains(PortwatchModSwitches.DisabledPath(activePath)))) continue;
                // Two catalog entries with the same name cannot be told apart from a file name.
                if (!byKey.TryGetValue(Key(Path.GetFileNameWithoutExtension(activePath)), out var matches) || matches.Count != 1) continue;
                var mod = matches[0];
                var entry = found.Find(f => f.ModId == mod.Id && f.Build == runner.Build);
                if (entry == null) found.Add(new(mod.Id, runner.Build, runner.Name, [file]));
                else entry.Files.Add(file);
            }
        return found;
    }

    /// <summary>Loadable files that neither an install record nor the catalog has claimed.</summary>
    internal static List<LocalModFound> FindUnlisted(PortwatchRunner runner, ISet<string> claimed)
        => FindUnlistedFiles(Candidates(runner), claimed);

    internal static List<LocalModFound> FindUnlistedInModsFolder(string folder, ISet<string> claimed)
        => FindUnlistedFiles(ModsFolderCandidates(folder), claimed);

    private static List<LocalModFound> FindUnlistedFiles(IEnumerable<string> files, ISet<string> claimed)
    {
        var found = new Dictionary<string, LocalModFound>(StringComparer.OrdinalIgnoreCase);
        foreach (var file in files)
        {
            var activePath = file.EndsWith(PortwatchModSwitches.DisabledSuffix, StringComparison.OrdinalIgnoreCase)
                ? file[..^PortwatchModSwitches.DisabledSuffix.Length] : file;
            if (claimed.Contains(file) || claimed.Contains(activePath) ||
                claimed.Contains(PortwatchModSwitches.DisabledPath(activePath))) continue;

            var name = Path.GetFileNameWithoutExtension(activePath);
            // These are shared loader entry points, not independently switchable mods.
            if (name.Equals("ViceHook", StringComparison.OrdinalIgnoreCase) ||
                name.Equals("vise-luau", StringComparison.OrdinalIgnoreCase)) continue;
            if (!found.TryGetValue(name, out var mod)) found[name] = mod = new(name, []);
            mod.Files.Add(file);
        }
        return found.Values.ToList();
    }

    private static IEnumerable<string> KnownNames(string? builtIn) => builtIn switch
    {
        "World Smith" => [Key("worldsmith")],
        "SumoNoir Achievements" => [Key("Achievements")],
        "Custom Radio" => [Key("gta6-custom-radio")],
        "VarIable Weather Everywhere" => [Key("VarIableWeather")],
        "FasterMP" => [Key("sixm"), Key("sixm_host")],
        "Modmee Character Editor" => [Key("modmee")],
        "Leonida Exchange" => [Key("LeonidaExchange")],
        _ => []
    };

    /// <summary>Deletes the files found for a mod. Returns those that could not be deleted.</summary>
    internal static List<string> Remove(PortwatchFound found)
    {
        var kept = new List<string>();
        foreach (var file in found.Files)
        {
            try
            {
                if (!File.Exists(file)) continue;
                PortwatchPackage.CheckLinks(file);
                File.Delete(file);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { kept.Add(file); }
        }
        return kept;
    }
}
