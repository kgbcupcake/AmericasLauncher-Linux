// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Text.Json;

namespace AmericasLauncher.Services;

/// <summary>
/// What the followed ports of the Port Status page had reached when the launcher last looked (port-watch.json in
/// its data folder), to say so when one of them reaches another stage.
/// </summary>
public static class PortWatch
{
    public static string FilePath => Path.Combine(Paths.Root, "port-watch.json");

    /// <summary>Build key -> the stage it had reached ("Main menu"), as last seen; empty when nothing was seen yet.</summary>
    public static Dictionary<string, string> Load(string? file = null)
    {
        try
        {
            file ??= FilePath;
            if (File.Exists(file))
                return JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(file)) ?? new();
        }
        catch (Exception e) when (e is JsonException or IOException or UnauthorizedAccessException) { /* start anew */ }
        return new();
    }

    public static void Save(IReadOnlyDictionary<string, string> seen, string? file = null)
    {
        file ??= FilePath;
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        File.WriteAllText(file + ".part", JsonSerializer.Serialize(seen));
        File.Move(file + ".part", file, overwrite: true);
    }

    /// <summary>
    /// One line per followed build whose stage is another one than in <paramref name="seen"/>
    /// ("VIctory XMem: First frame → Main menu"). A build seen for the first time says nothing.
    /// </summary>
    public static List<string> Changes(IReadOnlyDictionary<string, string> seen, IEnumerable<RaceEntry> race, ICollection<string> followed) =>
        race.Where(e => e.Key.Length > 0 && followed.Contains(e.Key) &&
                        seen.TryGetValue(e.Key, out var before) && before != e.Reached)
            .Select(e => $"{e.Name}: {seen[e.Key]} → {e.Reached}")
            .ToList();

    /// <summary><paramref name="seen"/> with what the race shows now (builds that left the race keep their last stage).</summary>
    public static Dictionary<string, string> Merge(IReadOnlyDictionary<string, string> seen, IEnumerable<RaceEntry> race)
    {
        var merged = new Dictionary<string, string>(seen);
        foreach (var e in race.Where(e => e.Key.Length > 0)) merged[e.Key] = e.Reached;
        return merged;
    }
}
