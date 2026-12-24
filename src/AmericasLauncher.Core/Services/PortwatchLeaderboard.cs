// SPDX-License-Identifier: GPL-2.0-only
using System.Text.Json;

namespace AmericasLauncher.Services;

/// <summary>A tested port build from PortWatch's public community leaderboard.</summary>
internal sealed record PortwatchLeaderboardBuild(
    string Id, string Name, string? Repo, string Status, double Score, int Testers, int Reports,
    int NvidiaReports, int AmdReports, double? AverageFps, string? IconUrl, int Rank, bool FullyTested)
{
    public bool RunsOnNvidia { get; init; }
    public bool RunsOnAmd { get; init; }
}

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
            var gpuSupport = ReadGpuSupport(item, property.Name, ReadText(item, "repo"));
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
                AllNeedsMet(need))
            {
                RunsOnNvidia = gpuSupport.Nvidia,
                RunsOnAmd = gpuSupport.Amd
            });
        }

        return ranked.OrderByDescending(b => b.Score).ThenByDescending(b => b.Testers)
            .Take(Math.Clamp(take, 1, 500)).Select((b, i) => b with { Rank = i + 1 }).ToList();
    }

    private static (bool Nvidia, bool Amd) ReadGpuSupport(JsonElement item, string id, string? repo)
    {
        // Known vendor-specific variants keep their intended GPU family. A test report is not a support claim.
        var identity = id.ToLowerInvariant();
        var repository = (repo ?? "").Trim().TrimEnd('/').ToLowerInvariant();
        if (repository.EndsWith(".git", StringComparison.Ordinal)) repository = repository[..^4];
        if (identity is "vodka-rdna" or "larp-amd" or "larp-amd-rdna1"
            || repository is "vglalala/vodka-rdna" or "https://github.com/vglalala/vodka-rdna"
                or "github/vglalala--vodka-rdna" or "https://git.gtahub.st/github/vglalala--vodka-rdna") return (false, true);
        if (identity == "vodka" || repository is "skuza-oss/vodka" or "https://github.com/skuza-oss/vodka" or "skuza/vodka" or "https://git.gtahub.st/skuza/vodka") return (true, false);

        // PortWatch's runs-on rule: RT-on results, at least five reports, and >= half the best vendor's FPS.
        // https://portwatch-vi.xyz/assets/js/lab-engine.js (LAB_GPU_MIN_REPORTS / LAB_GPU_SHARE).
        var rtOn = ReadText(item, "rt") == "on" ? item : Property(Property(item, "modes"), "on");
        var vendors = Property(rtOn, "byVendor");
        double? Fps(string vendor)
        {
            var row = Property(vendors, vendor);
            return ReadInt(row, "reports") >= 5 && Number(row, "fps", out var fps) && fps > 0 ? fps : null;
        }
        var nvidia = Fps("NVIDIA");
        var amd = Fps("AMD");
        var best = new[] { nvidia, amd, Fps("Intel") }.Max();
        return (nvidia is { } n && best is { } b && n >= b * 0.5,
                amd is { } a && best is { } top && a >= top * 0.5);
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
