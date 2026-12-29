// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

internal sealed record Gta6ModsCategory(int Id, string Name)
{
    internal static readonly Gta6ModsCategory[] All =
    [
        new(8, "Vehicles"), new(9, "Tools"), new(10, "Player"), new(11, "Scripts"),
        new(14, "Paint jobs"), new(12, "Maps"), new(13, "Weapons"),
        new(267, "Graphics"), new(15, "Miscellaneous")
    ];

    internal static string NameFor(int id) => All.FirstOrDefault(c => c.Id == id)?.Name ?? "Other";
}

internal sealed record Gta6ModsItem(int Id, string Name, string Slug, string Author, string ImageUrl,
    string Category, DateTimeOffset Published)
{
    public string PageUrl => $"https://gta6-mods.fr/en/{Slug}/";
}

internal sealed record Gta6ModsPageResult(IReadOnlyList<Gta6ModsItem> Mods, int Total);
internal enum Gta6ModsSort { Newest, Name, MostRated, MostLiked }

/// <summary>
/// Reads the site's public WordPress mod listing. No download URLs or install commands are accepted from it: downloads
/// go through the site's own page in the player's browser.
/// </summary>
internal sealed class Gta6ModsCatalog
{
    private static readonly HttpClient Shared = new(new HttpClientHandler { AllowAutoRedirect = false, UseCookies = false });
    private readonly HttpClient _http;
    internal Gta6ModsCatalog(HttpClient? http = null) => _http = http ?? Shared;

    // ---- Whole-catalog snapshot ------------------------------------------------------------------------------------
    // The site's API is slow (often 20s+ per request), so the whole listing is kept on disk and filtered, sorted and
    // paged locally. The page shows the saved copy at once and refreshes it in the background.

    internal sealed record Snapshot(List<Gta6ModsItem> Mods, Dictionary<int, double[]> Stats, DateTimeOffset Saved);

    internal static string CachePath => Path.Combine(Paths.Root, "gta6-mods-catalog.json");

    internal static Snapshot? LoadCache()
    {
        try
        {
            if (!File.Exists(CachePath)) return null;
            var snapshot = JsonSerializer.Deserialize<Snapshot>(File.ReadAllText(CachePath));
            return snapshot is { Mods.Count: > 0 } ? snapshot with { Stats = snapshot.Stats ?? new() } : null;
        }
        catch (Exception e) when (e is JsonException or IOException or UnauthorizedAccessException or NotSupportedException) { return null; }
    }

    private static void SaveCache(Snapshot snapshot)
    {
        try
        {
            Directory.CreateDirectory(Paths.Root);
            File.WriteAllText(CachePath + ".part", JsonSerializer.Serialize(snapshot));
            File.Move(CachePath + ".part", CachePath, overwrite: true);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* shown, just not saved */ }
    }

    /// <summary>Downloads the whole listing (pages fetched in parallel) plus ratings, and saves it.</summary>
    internal async Task<Snapshot> FetchSnapshotAsync(Snapshot? previous, CancellationToken token)
    {
        var first = await FetchListingAsync(1, 100, null, "", false, token).ConfigureAwait(false);
        int pages = Math.Clamp((first.Total + 99) / 100, 1, 30);
        var rest = await Task.WhenAll(Enumerable.Range(2, pages - 1)
            .Select(page => FetchListingAsync(page, 100, null, "", false, token))).ConfigureAwait(false);
        var mods = first.Mods.Concat(rest.SelectMany(r => r.Mods)).DistinctBy(m => m.Id).ToList();
        var stats = await TryFetchStatsAsync(token).ConfigureAwait(false) ?? previous?.Stats ?? new();
        var snapshot = new Snapshot(mods, stats, DateTimeOffset.UtcNow);
        SaveCache(snapshot);
        return snapshot;
    }

    /// <summary>Ratings and likes only (one small request), for when the listing is saved but its ratings are missing.</summary>
    internal async Task<Snapshot> RefreshStatsAsync(Snapshot snapshot, CancellationToken token)
    {
        var stats = await TryFetchStatsAsync(token).ConfigureAwait(false);
        if (stats == null || stats.Count == 0) return snapshot;
        var updated = snapshot with { Stats = stats };
        SaveCache(updated);
        return updated;
    }

    private async Task<Dictionary<int, double[]>?> TryFetchStatsAsync(CancellationToken token)
    {
        for (int attempt = 1; attempt <= 3; attempt++)
        {
            try
            {
                return (await FetchStatsAsync(token).ConfigureAwait(false))
                    .ToDictionary(p => p.Key, p => new double[] { p.Value.Rating, p.Value.RatingCount, p.Value.Likes });
            }
            catch (Exception e) when (!token.IsCancellationRequested && e is HttpRequestException or IOException
                                          or JsonException or InvalidDataException or OperationCanceledException)
            {
                if (attempt < 3) await Task.Delay(TimeSpan.FromSeconds(2 * attempt), token).ConfigureAwait(false);
            }
        }
        return null;
    }

    internal static Gta6ModsPageResult Query(Snapshot snapshot, int page, int? category, string search, Gta6ModsSort sort)
    {
        var query = search.Trim();
        var categoryName = category is { } id ? Gta6ModsCategory.NameFor(id) : null;
        var matches = snapshot.Mods.Where(m => (categoryName == null || m.Category == categoryName) &&
            (query.Length == 0 || m.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
             m.Author.Contains(query, StringComparison.OrdinalIgnoreCase))).ToList();
        double Stat(Gta6ModsItem m, int i) => snapshot.Stats.TryGetValue(m.Id, out var v) && v.Length > i ? v[i] : 0;
        var ranked = sort switch
        {
            Gta6ModsSort.MostRated => matches.OrderByDescending(m => Stat(m, 0)).ThenByDescending(m => Stat(m, 1))
                .ThenByDescending(m => m.Published),
            Gta6ModsSort.MostLiked => matches.OrderByDescending(m => Stat(m, 2)).ThenByDescending(m => m.Published),
            Gta6ModsSort.Name => matches.OrderBy(m => m.Name, StringComparer.CurrentCultureIgnoreCase),
            _ => matches.OrderByDescending(m => m.Published)
        };
        return new(ranked.Skip((page - 1) * 24).Take(24).ToArray(), matches.Count);
    }

    internal static Dictionary<int, int> CategoryCounts(Snapshot snapshot) =>
        Gta6ModsCategory.All.ToDictionary(c => c.Id, c => snapshot.Mods.Count(m => m.Category == c.Name));

    private async Task<Gta6ModsPageResult> FetchListingAsync(int page, int perPage, int? category, string search,
        bool sortByName, CancellationToken token)
    {
        for (int attempt = 1; ; attempt++)
        {
            try { return await FetchListingOnceAsync(page, perPage, category, search, sortByName, token).ConfigureAwait(false); }
            catch (Exception e) when (attempt < 3 && !token.IsCancellationRequested && e is not Gta6ModsClosedException &&
                                      e is HttpRequestException or OperationCanceledException or IOException)
            {
                await Task.Delay(TimeSpan.FromSeconds(2 * attempt), token).ConfigureAwait(false);
            }
        }
    }

    private async Task<Gta6ModsPageResult> FetchListingOnceAsync(int page, int perPage, int? category, string search,
        bool sortByName, CancellationToken token)
    {
        var url = $"https://gta6-mods.fr/wp-json/wp/v2/mods?per_page={perPage}&page={page}&_embed=wp:featuredmedia,author";
        if (sortByName) url += "&orderby=title&order=asc";
        if (category != null) url += $"&mod_category={category.Value}";
        if (!string.IsNullOrWhiteSpace(search)) url += "&search=" + Uri.EscapeDataString(search.Trim());
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
        timeout.CancelAfter(TimeSpan.FromSeconds(120));
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.UserAgent.ParseAdd("AmericasLauncher");
        using var response = await _http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, timeout.Token).ConfigureAwait(false);
        // The site answers, and refuses: its catalog is closed to apps (since 12/29/2026: 401 "Accès réservé").
        if (response.StatusCode is System.Net.HttpStatusCode.Unauthorized or System.Net.HttpStatusCode.Forbidden)
            throw new Gta6ModsClosedException(response.StatusCode);
        response.EnsureSuccessStatusCode();
        if (response.Content.Headers.ContentLength is > 8_000_000) throw new InvalidDataException("The GTA6 Mods catalog response is too large.");
        await using var stream = await response.Content.ReadAsStreamAsync(timeout.Token).ConfigureAwait(false);
        using var buffer = new MemoryStream();
        var bytes = new byte[32 * 1024];
        int read;
        while ((read = await stream.ReadAsync(bytes, timeout.Token).ConfigureAwait(false)) > 0)
        {
            if (buffer.Length + read > 8_000_000) throw new InvalidDataException("The GTA6 Mods catalog response is too large.");
            buffer.Write(bytes, 0, read);
        }
        buffer.Position = 0;
        using var json = await JsonDocument.ParseAsync(buffer, cancellationToken: timeout.Token).ConfigureAwait(false);
        if (json.RootElement.ValueKind != JsonValueKind.Array) throw new InvalidDataException("The GTA6 Mods catalog format changed.");
        var mods = json.RootElement.EnumerateArray().Select(Parse).Where(m => m != null).Cast<Gta6ModsItem>().ToArray();
        int total = response.Headers.TryGetValues("X-WP-Total", out var values) && int.TryParse(values.FirstOrDefault(), out var count)
            ? count : (page - 1) * perPage + mods.Length;
        return new(mods, total);
    }

    /// <summary>
    /// The mod's download page on the site (where the player passes the site's human check and the browser saves the
    /// file). Only a numeric download id is taken from the mod page; the URL is rebuilt from the vetted slug. Falls back
    /// to the mod page when no download link is found.
    /// </summary>
    internal async Task<string> FindDownloadPageAsync(Gta6ModsItem mod, CancellationToken token)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
        timeout.CancelAfter(TimeSpan.FromSeconds(20));
        using var request = new HttpRequestMessage(HttpMethod.Get, mod.PageUrl);
        request.Headers.UserAgent.ParseAdd("AmericasLauncher");
        using var response = await _http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, timeout.Token).ConfigureAwait(false);
        if (!response.IsSuccessStatusCode || response.Content.Headers.ContentLength is > 6_000_000) return mod.PageUrl;
        await using var stream = await response.Content.ReadAsStreamAsync(timeout.Token).ConfigureAwait(false);
        using var reader = new StreamReader(stream);
        var buffer = new char[64 * 1024];
        var text = new System.Text.StringBuilder();
        int read;
        while ((read = await reader.ReadAsync(buffer, timeout.Token).ConfigureAwait(false)) > 0 && text.Length < 6_000_000)
            text.Append(buffer, 0, read);
        var match = new Regex(@"gta6-mods\.fr/(?:en/)?" + Regex.Escape(mod.Slug) + @"/(?:telechargement|download)/(\d{1,9})/",
            RegexOptions.CultureInvariant).Match(text.ToString());
        return match.Success ? $"https://gta6-mods.fr/en/{mod.Slug}/download/{match.Groups[1].Value}/" : mod.PageUrl;
    }

    private readonly record struct ModStats(double Rating, int RatingCount, int Likes);

    private async Task<Dictionary<int, ModStats>> FetchStatsAsync(CancellationToken token)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
        timeout.CancelAfter(TimeSpan.FromSeconds(20));
        using var request = new HttpRequestMessage(HttpMethod.Get, "https://gta6-mods.fr/wp-json/gta6-df/v1/stats-all");
        request.Headers.UserAgent.ParseAdd("AmericasLauncher");
        using var response = await _http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, timeout.Token).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        if (response.Content.Headers.ContentLength is > 1_000_000) throw new InvalidDataException("The GTA6 Mods ratings response is too large.");
        await using var stream = await response.Content.ReadAsStreamAsync(timeout.Token).ConfigureAwait(false);
        using var buffer = new MemoryStream();
        var bytes = new byte[16 * 1024];
        int read;
        while ((read = await stream.ReadAsync(bytes, timeout.Token).ConfigureAwait(false)) > 0)
        {
            if (buffer.Length + read > 1_000_000) throw new InvalidDataException("The GTA6 Mods ratings response is too large.");
            buffer.Write(bytes, 0, read);
        }
        buffer.Position = 0;
        using var json = await JsonDocument.ParseAsync(buffer, cancellationToken: timeout.Token).ConfigureAwait(false);
        if (json.RootElement.ValueKind != JsonValueKind.Object) throw new InvalidDataException("The GTA6 Mods ratings format changed.");
        var stats = new Dictionary<int, ModStats>();
        foreach (var entry in json.RootElement.EnumerateObject())
        {
            if (!int.TryParse(entry.Name, out int id) || id < 1) continue;
            var rating = Field(entry.Value, "rating");
            double score = rating.ValueKind == JsonValueKind.Number && rating.TryGetDouble(out var n) && n is >= 0 and <= 5 ? n : 0;
            stats[id] = new(score, Math.Max(0, Number(entry.Value, "rating_count")), Math.Max(0, Number(entry.Value, "likes")));
        }
        return stats;
    }

    private static Gta6ModsItem? Parse(JsonElement item)
    {
        int id = Number(item, "id");
        string slug = Text(item, "slug", 120);
        string name = WebUtility.HtmlDecode(Text(Field(item, "title"), "rendered", 220));
        if (id < 1 || !Slug.IsMatch(slug) || string.IsNullOrWhiteSpace(name)) return null;
        var embedded = Field(item, "_embedded");
        string author = WebUtility.HtmlDecode(Text(First(Field(embedded, "author")), "name", 100));
        var media = First(Field(embedded, "wp:featuredmedia"));
        var sizes = Field(Field(media, "media_details"), "sizes");
        string image = Text(Field(sizes, "gta-mod-480"), "source_url", 600);
        if (image.Length == 0) image = Text(media, "source_url", 600);
        if (!Uri.TryCreate(image, UriKind.Absolute, out var imageUri) || imageUri.Scheme != Uri.UriSchemeHttps ||
            imageUri.Host != "img.gta6-mods.fr" || !imageUri.AbsolutePath.StartsWith("/images-mods/", StringComparison.Ordinal)) image = "";
        int category = Field(item, "mod_category") is { ValueKind: JsonValueKind.Array } categories
            ? categories.EnumerateArray().FirstOrDefault().ValueKind == JsonValueKind.Number
                ? categories[0].GetInt32() : 0 : 0;
        DateTimeOffset.TryParse(Text(item, "date_gmt", 40), out var published);
        return new(id, name, slug, author.Length > 0 ? author : "Unknown creator", image,
            Gta6ModsCategory.NameFor(category), published);
    }

    private static readonly Regex Slug = new(@"\A[a-z0-9][a-z0-9-]*\z", RegexOptions.CultureInvariant);
    private static JsonElement Field(JsonElement item, string key) =>
        item.ValueKind == JsonValueKind.Object && item.TryGetProperty(key, out var value) ? value : default;
    private static JsonElement First(JsonElement item) => item.ValueKind == JsonValueKind.Array && item.GetArrayLength() > 0 ? item[0] : default;
    private static string Text(JsonElement item, string key, int limit) =>
        Field(item, key) is { ValueKind: JsonValueKind.String } value && value.GetString() is { } s && s.Length <= limit
            ? s.Trim() : "";
    private static int Number(JsonElement item, string key) =>
        Field(item, key) is { ValueKind: JsonValueKind.Number } value && value.TryGetInt32(out var n) && n > 0 ? n : 0;
}

/// <summary>
/// GTA6 Mods answered but refused the catalog (401 or 403): its list of mods is closed to apps. Not retried: asking again
/// gets the same answer.
/// </summary>
internal sealed class Gta6ModsClosedException(System.Net.HttpStatusCode status)
    : HttpRequestException($"GTA6 Mods refused the catalog ({(int)status}).", null, status);
