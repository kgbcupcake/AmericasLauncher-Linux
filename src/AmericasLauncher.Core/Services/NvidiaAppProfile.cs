// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace AmericasLauncher.Services;

/// <summary>
/// NVIDIA's settings per program (~/.nv/nvidia-application-profiles-rc), for one thing: Wine starts two helper
/// programs with every game, explorer.exe and xalia.exe, and each takes one of the driver's shader cache files.
/// The game gets whichever is left, and when that is another file than last time it compiles its pipelines anew.
/// A profile that switches the shader cache off for those two leaves the game its file. The file is JSON:
/// "rules" (which program gets which profile) and "profiles" (a name and its settings).
/// </summary>
public static class NvidiaAppProfile
{
    public static readonly string[] Helpers = ["explorer.exe", "xalia.exe"];
    public const string Setting = "GLShaderDiskCache";
    private const string ProfileName = "no-shader-cache-for-wine-helpers";

    public static string FilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".nv", "nvidia-application-profiles-rc");

    private static readonly JsonDocumentOptions Reading = new() { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true };

    private static JsonObject? Parse(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return new JsonObject();
        try { return JsonNode.Parse(json, null, Reading) as JsonObject; }
        catch (JsonException) { return null; }
    }

    /// <summary>True when the profile named <paramref name="name"/> (or given in place) switches the shader cache off.</summary>
    private static bool SwitchesCacheOff(JsonObject root, JsonNode? profile)
    {
        if (profile is JsonValue value && value.TryGetValue<string>(out var name))
            profile = (root["profiles"] as JsonArray)?.OfType<JsonObject>().FirstOrDefault(p => Text(p["name"]) == name);
        if ((profile as JsonObject)?["settings"] is not JsonArray settings) return false;
        // Two ways to write a setting: { "key": K, "value": V }, or K and V one after the other.
        for (var i = 0; i < settings.Count; i++)
        {
            if (settings[i] is JsonObject pair && Text(pair["key"]) == Setting) return IsFalse(pair["value"]);
            if (Text(settings[i]) == Setting && i + 1 < settings.Count) return IsFalse(settings[i + 1]);
        }
        return false;
    }

    private static string? Text(JsonNode? node) => node is JsonValue v && v.TryGetValue<string>(out var s) ? s : null;

    private static bool IsFalse(JsonNode? node) =>
        node is JsonValue v && ((v.TryGetValue<bool>(out var b) && !b) || (v.TryGetValue<int>(out var n) && n == 0));

    private static bool Covered(JsonObject root, string helper) =>
        (root["rules"] as JsonArray)?.OfType<JsonObject>().Any(rule =>
            string.Equals(Text((rule["pattern"] as JsonObject)?["matches"]) ?? Text(rule["pattern"]), helper, StringComparison.OrdinalIgnoreCase) &&
            SwitchesCacheOff(root, rule["profile"])) == true;

    /// <summary>
    /// Whether <paramref name="json"/> (the file's text; null or empty: no file) switches the shader cache off for
    /// both helpers. Null when the text is not JSON the launcher can read.
    /// </summary>
    internal static bool? Covers(string? json) => Parse(json) is { } root ? Helpers.All(h => Covered(root, h)) : null;

    /// <summary>
    /// <paramref name="json"/> with the rules and the profile added; everything that is there stays. Null when the
    /// text is not JSON the launcher can read (it is left alone then), or nothing is missing.
    /// </summary>
    internal static string? With(string? json)
    {
        if (Parse(json) is not { } root) return null;
        var missing = Helpers.Where(h => !Covered(root, h)).ToList();
        if (missing.Count == 0) return null;
        if (root["rules"] is not JsonArray rules) root["rules"] = rules = new JsonArray();
        if (root["profiles"] is not JsonArray profiles) root["profiles"] = profiles = new JsonArray();

        // The profile under its usual name; under another one when that name is taken by something else.
        var name = ProfileName;
        var existing = profiles.OfType<JsonObject>().FirstOrDefault(p => Text(p["name"]) == name);
        if (existing != null && !SwitchesCacheOff(root, existing))
        {
            name = "americas-launcher-wine-helpers";
            existing = profiles.OfType<JsonObject>().FirstOrDefault(p => Text(p["name"]) == name);
        }
        if (existing == null)
            profiles.Add(new JsonObject
            {
                ["name"] = name,
                ["settings"] = new JsonArray(new JsonObject { ["key"] = Setting, ["value"] = false })
            });
        // By the program's short name and by its command line: Wine's programs show up under either.
        foreach (var helper in missing)
            foreach (var feature in new[] { "commname", "cmdline" })
                rules.Add(new JsonObject
                {
                    ["pattern"] = new JsonObject { ["feature"] = feature, ["matches"] = helper },
                    ["profile"] = name
                });
        return root.ToJsonString(new JsonSerializerOptions { WriteIndented = true }) + "\n";
    }

    /// <summary>The state of the file on this PC: true (both helpers covered), false, or null (not readable as JSON).</summary>
    public static bool? State()
    {
        try { return Covers(File.Exists(FilePath) ? File.ReadAllText(FilePath) : null); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }
    }

    /// <summary>
    /// Adds what is missing to the file. The file as it was is kept beside it once, as
    /// "nvidia-application-profiles-rc.before-americas-launcher". False when the file could not be read as JSON.
    /// </summary>
    public static bool Apply()
    {
        var file = FilePath;
        var before = File.Exists(file) ? File.ReadAllText(file) : null;
        if (Covers(before) == true) return true;
        if (With(before) is not { } updated) return false;
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        var backup = file + ".before-americas-launcher";
        if (before != null && !File.Exists(backup)) File.WriteAllText(backup, before);
        File.WriteAllText(file + ".part", updated);
        File.Move(file + ".part", file, overwrite: true);
        return true;
    }
}
