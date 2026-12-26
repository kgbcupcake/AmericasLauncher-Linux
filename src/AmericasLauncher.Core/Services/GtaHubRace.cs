// SPDX-License-Identifier: GPL-2.0-only
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace AmericasLauncher.Services;

/// <summary>One build of The race on gtahub.st (ranked by actiVIty's score from its own fair benchmark runs).</summary>
public sealed record HubBuild(
    int Rank,
    string Id,
    string Name,
    string Author,
    double Score,
    string Status,
    bool Verified,
    IReadOnlyList<string> Vendors,
    string Os,
    string Summary,
    double? Fps,
    double? Stability,
    double? Graphics,
    string MirrorUrl,
    string MirrorLabel,
    string GitHubUrl,
    string ActivityUrl,
    string AvatarUrl)
{
    public string ScoreText => $"{Score:0.#}%";

    /// <summary>"lewisdoesstuff · NVIDIA + AMD · Windows · Playable · Verified", as on the site.</summary>
    public string MetaText
    {
        get
        {
            var vendors = string.Join(" + ", Vendors.Select(v => v.ToLowerInvariant() switch
            {
                "nvidia" => "NVIDIA", "amd" => "AMD", "intel" => "Intel", var other => other,
            }));
            var os = Os.ToLowerInvariant() switch { "windows" => "Windows", "linux" => "Linux", "" => "", var other => other };
            return string.Join(" · ", new[] { Author, vendors, os, Status, Verified ? "Verified" : "" }.Where(s => s.Length > 0));
        }
    }

    public string FpsText => Fps is { } f ? $"Avg FPS  {f:0.0}" : "Avg FPS  -";
    public string StabilityText => Stability is { } s ? $"Stability  {s:0}%" : "Stability  -";
    public string GraphicsText => Graphics is { } g ? $"Graphics  {g:0}%" : "Graphics  -";

    public bool HasMirror => MirrorUrl.Length > 0;
    public bool HasGitHub => GitHubUrl.Length > 0;
    public bool HasActivity => ActivityUrl.Length > 0;

    /// <summary>The bundled picture is chosen from this until the creator's avatar loads.</summary>
    public string Key => Id.Length > 0 ? Id : Name;
}

public sealed record HubRaceReport(string UpdatedAt, HubBuild? Leader, int Playable, int Total, IReadOnlyList<HubBuild> Race);

/// <summary>
/// Reads The race from gtahub.st: the page's own data (/__data.json, SvelteKit's encoding) holds tracker.activity,
/// the builds as actiVIty (activity.wtf) ranks them, with gtahub's mirror of each repository.
/// </summary>
public sealed class GtaHubRace
{
    public const string SiteUrl = "https://gtahub.st/";
    private const string DataUrl = "https://gtahub.st/__data.json";

    private static readonly HttpClient Http = CreateClient();

    private static HttpClient CreateClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromSeconds(20) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd($"AmericasLauncher/{LauncherUpdateService.CurrentVersionString}");
        return client;
    }

    public async Task<HubRaceReport> FetchAsync(int top = 10, CancellationToken ct = default) =>
        Parse(await Http.GetStringAsync(DataUrl, ct), top);

    /// <summary>The race from the text of /__data.json: its first line is the page's data, later lines are deferred parts.</summary>
    internal static HubRaceReport Parse(string text, int top = 10)
    {
        var firstLine = text.Split('\n', 2)[0];
        using var doc = JsonDocument.Parse(firstLine);
        JsonNode? activity = null;
        if (doc.RootElement.TryGetProperty("nodes", out var nodes) && nodes.ValueKind == JsonValueKind.Array)
        {
            foreach (var node in nodes.EnumerateArray())
            {
                if (node.ValueKind != JsonValueKind.Object || !node.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Array)
                    continue;
                var root = Devalue(data, 0) as JsonObject;
                if (root?["tracker"]?["activity"] is JsonObject found)
                {
                    activity = found;
                    break;
                }
            }
        }
        if (activity == null) throw new InvalidDataException("gtahub.st's page has no race data.");

        var builds = (activity["builds"] as JsonArray ?? [])
            .OfType<JsonObject>()
            .Select(ToBuild)
            .Where(b => b.Name.Length > 0)
            .OrderBy(b => b.Rank > 0 ? b.Rank : int.MaxValue)
            .ThenByDescending(b => b.Score)
            .ToList();
        var playable = Int(activity["playable"]) ?? builds.Count(b => b.Status.Equals("Playable", StringComparison.OrdinalIgnoreCase));
        return new HubRaceReport(Str(activity["updated"]), builds.FirstOrDefault(), playable, builds.Count, builds.Take(top).ToList());
    }

    private static HubBuild ToBuild(JsonObject b)
    {
        var metrics = b["metrics"] as JsonObject;
        var mirror = b["mirror"] as JsonObject;
        var mirrorUrl = Https(Str(mirror?["url"]));
        return new HubBuild(
            Int(b["rank"]) ?? 0,
            Str(b["id"]),
            Str(b["name"]),
            Str(b["author"]),
            Num(b["score"]) ?? 0,
            Str(b["status"]),
            b["verified"] is JsonValue v && v.TryGetValue<bool>(out var verified) && verified,
            (b["vendors"] as JsonArray ?? []).Select(Str).Where(s => s.Length > 0).ToList(),
            Str(b["os"]),
            Str(b["summary"]),
            Num(metrics?["fps"]),
            Num(metrics?["stability"]),
            Num(metrics?["graphics"]),
            mirrorUrl,
            mirrorUrl.Length > 0 ? Str(mirror?["label"]) : "",
            Https(Str(b["github"])),
            Https(Str(b["page"])),
            Https(Str(b["avatar"])));
    }

    /// <summary>Only https links are opened from the page.</summary>
    private static string Https(string url) =>
        Uri.TryCreate(url, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps ? uri.AbsoluteUri : "";

    private static string Str(JsonNode? node) =>
        node is JsonValue value && value.TryGetValue<string>(out var s) ? s : "";

    private static double? Num(JsonNode? node) =>
        node is JsonValue value && value.TryGetValue<double>(out var d) ? d : null;

    private static int? Int(JsonNode? node) => Num(node) is { } d ? (int)Math.Round(d) : null;

    /// <summary>
    /// One value of SvelteKit's encoding (devalue): a flat array where objects and arrays hold the indexes of their
    /// values. Negative indexes stand for undefined, holes, NaN and infinities (here: null). Tagged arrays
    /// (["Date", …], ["Promise", n]) and anything nested too deep become null.
    /// </summary>
    internal static JsonNode? Devalue(JsonElement table, int index, int depth = 0)
    {
        if (index < 0 || index >= table.GetArrayLength() || depth > 64) return null;
        var value = table[index];
        switch (value.ValueKind)
        {
            case JsonValueKind.Object:
            {
                var obj = new JsonObject();
                foreach (var prop in value.EnumerateObject())
                    obj[prop.Name] = prop.Value.ValueKind == JsonValueKind.Number && prop.Value.TryGetInt32(out var i) ? Devalue(table, i, depth + 1) : null;
                return obj;
            }
            case JsonValueKind.Array:
            {
                if (value.GetArrayLength() > 0 && value[0].ValueKind == JsonValueKind.String) return null;   // a tagged value
                var array = new JsonArray();
                foreach (var item in value.EnumerateArray())
                    array.Add(item.ValueKind == JsonValueKind.Number && item.TryGetInt32(out var i) ? Devalue(table, i, depth + 1) : null);
                return array;
            }
            case JsonValueKind.Null:
            case JsonValueKind.Undefined:
                return null;
            default:
                return JsonValue.Create(value.Clone());
        }
    }
}
