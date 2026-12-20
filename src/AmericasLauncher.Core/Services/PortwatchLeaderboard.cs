// SPDX-License-Identifier: GPL-2.0-only
using System.Text.Json;

namespace AmericasLauncher.Services;

/// <summary>A tested port build from PortWatch's public community leaderboard.</summary>
internal sealed record PortwatchLeaderboardBuild(
    string Id, string Name, string? Repo, string Status, double Score, int Testers, int Reports,
    int NvidiaReports, int AmdReports, double? AverageFps, string? IconUrl, int Rank, bool FullyTested);

internal static class PortwatchLeaderboard
{
    internal static IReadOnlyList<PortwatchLeaderboardBuild> Parse(JsonElement root, int take = 200)
    {
        if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty("builds", out var builds) || builds.ValueKind != JsonValueKind.Object)
            throw new InvalidDataException("PortWatch returned no community build list.");

        var ranked = new List<PortwatchLeaderboardBuild>();
        foreach (var property in builds.EnumerateObject())
        {
            var item = property.Value;
            if (item.ValueKind != JsonValueKind.Object) continue;
            var status = ReadText(item, "status") ?? "testing";
            if (!status.Equals("testing", StringComparison.OrdinalIgnoreCase)) continue;
            var lab = Property(item, "lab");
            var need = Property(item, "need");
            Number(lab, "score", out var score);

            var fps = Property(item, "gta");
            double? averageFps = Number(fps, "fps", out var value) ? value : null;
            var vendors = Property(item, "byVendor");
            ranked.Add(new(
                property.Name,
                ReadText(item, "name") is { Length: > 0 } name ? name : property.Name,
                ReadText(item, "repo") is { Length: > 0 } repo ? repo : null,
                status,
                score,
                ReadInt(item, "testers"),
                ReadInt(item, "reports"),
                ReadInt(Property(vendors, "NVIDIA"), "reports"),
                ReadInt(Property(vendors, "AMD"), "reports"),
                averageFps,
                ReadText(item, "iconUrl") is { Length: > 0 } icon ? icon : null,
                0,
                AllNeedsMet(need)));
        }

        return ranked.OrderByDescending(b => b.Score).ThenByDescending(b => b.Testers)
            .Take(Math.Clamp(take, 1, 500)).Select((b, i) => b with { Rank = i + 1 }).ToList();
    }

    private static bool AllNeedsMet(JsonElement need)
    {
        if (need.ValueKind != JsonValueKind.Object) return false;
        return need.EnumerateObject().All(p => p.Value.ValueKind == JsonValueKind.Number && p.Value.TryGetInt32(out var n) && n == 0);
    }

    private static JsonElement Property(JsonElement value, string name) =>
        value.ValueKind == JsonValueKind.Object && value.TryGetProperty(name, out var found) ? found : default;

    private static string? ReadText(JsonElement value, string name)
    {
        var field = Property(value, name);
        return field.ValueKind == JsonValueKind.String ? field.GetString() : null;
    }

    private static int ReadInt(JsonElement value, string name)
    {
        var field = Property(value, name);
        return field.ValueKind == JsonValueKind.Number && field.TryGetInt32(out var n) ? Math.Max(0, n) : 0;
    }

    private static bool Number(JsonElement value, string name, out double number)
    {
        var field = Property(value, name);
        if (field.ValueKind == JsonValueKind.Number && field.TryGetDouble(out var parsed) && double.IsFinite(parsed))
        {
            number = parsed;
            return true;
        }
        number = 0;
        return false;
    }
}
