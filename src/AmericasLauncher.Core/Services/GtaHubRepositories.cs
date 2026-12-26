// SPDX-License-Identifier: GPL-2.0-only
using System.Net.Http.Json;
using System.Text.Json;

namespace AmericasLauncher.Services;

internal sealed record GtaHubRepository(
    string FullName, string Description, string Language, int Stars, int Forks,
    DateTimeOffset UpdatedAt, string Url, bool Mirror);

internal sealed record GtaHubRepositoryPage(IReadOnlyList<GtaHubRepository> Repositories, bool HasMore);

/// <summary>Public repository search from GTAHub's Forgejo API.</summary>
internal sealed class GtaHubRepositories
{
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(15) };
    private const int PageSize = 20;

    internal async Task<GtaHubRepositoryPage> SearchAsync(string search, string mode, string sort, int page, CancellationToken cancellationToken)
    {
        var (ownerId, name) = await OwnerQueryAsync(search, cancellationToken);
        if (ownerId is not null)
            return await FetchAsync(SearchUrl(name, ownerId, mode, sort, page), page, cancellationToken);

        var result = await FetchAsync(SearchUrl(search, null, mode, sort, page), page, cancellationToken);
        if (page != 1 || !IsOwnerShaped(search.Trim())) return result;

        // Part of an owner's name ("google" for googlebing): put the repositories of
        // matching owners above the name matches on the first page.
        var owned = new List<GtaHubRepository>();
        foreach (var userId in await MatchingOwnersAsync(search.Trim(), cancellationToken))
        {
            try { owned.AddRange((await FetchAsync(SearchUrl("", userId, mode, sort, 1), 1, cancellationToken)).Repositories); }
            catch (HttpRequestException) { }
            catch (InvalidDataException) { }
            catch (JsonException) { }
        }
        if (owned.Count == 0) return result;
        var seen = new HashSet<string>(owned.Select(repo => repo.FullName), StringComparer.OrdinalIgnoreCase);
        return new([.. owned, .. result.Repositories.Where(repo => seen.Add(repo.FullName))], result.HasMore);
    }

    private static async Task<GtaHubRepositoryPage> FetchAsync(string url, int page, CancellationToken cancellationToken)
    {
        using var response = await Http.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();
        using var json = await response.Content.ReadFromJsonAsync<JsonDocument>(cancellationToken: cancellationToken)
            ?? throw new InvalidDataException("GTAHub returned an empty response.");
        if (!json.RootElement.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Array)
            throw new InvalidDataException("GTAHub returned an invalid repository list.");

        var repositories = new List<GtaHubRepository>();
        foreach (var item in data.EnumerateArray())
        {
            if (item.ValueKind != JsonValueKind.Object) continue;
            var fullName = Text(item, "full_name");
            var address = Text(item, "html_url");
            if (fullName.Length == 0 || !Uri.TryCreate(address, UriKind.Absolute, out var uri)
                || uri.Scheme != Uri.UriSchemeHttps || !uri.Host.Equals("git.gtahub.st", StringComparison.OrdinalIgnoreCase)) continue;
            DateTimeOffset.TryParse(Text(item, "updated_at"), out var updated);
            repositories.Add(new(
                fullName, Text(item, "description"), Text(item, "language"),
                Number(item, "stars_count"), Number(item, "forks_count"), updated,
                uri.GetLeftPart(UriPartial.Path), Flag(item, "mirror")));
        }
        // GTAHub's Forgejo API supplies a Link: rel="next" header and X-Total-Count.
        // Read those from the current response so loading a page needs only one request.
        var hasMore = response.Headers.TryGetValues("Link", out var links)
            ? links.Any(link => link.Contains("rel=\"next\"", StringComparison.OrdinalIgnoreCase))
            : response.Headers.TryGetValues("X-Total-Count", out var totals)
                && int.TryParse(totals.FirstOrDefault(), out var total)
                    ? page * PageSize < total
                    : data.GetArrayLength() == PageSize;
        return new(repositories, hasMore);
    }

    private static bool IsOwnerShaped(string text) =>
        text.Length is >= 2 and <= 40 && text.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_' or '.');

    private static async Task<IReadOnlyList<long>> MatchingOwnersAsync(string text, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await Http.GetAsync($"https://git.gtahub.st/api/v1/users/search?q={Uri.EscapeDataString(text)}&limit=5", cancellationToken);
            if (!response.IsSuccessStatusCode) return [];
            using var json = await response.Content.ReadFromJsonAsync<JsonDocument>(cancellationToken: cancellationToken);
            if (json is null || !json.RootElement.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Array) return [];
            var ids = new List<long>();
            foreach (var user in data.EnumerateArray())
                if (user.ValueKind == JsonValueKind.Object && user.TryGetProperty("id", out var id) && id.TryGetInt64(out var value)) ids.Add(value);
            return ids;
        }
        catch (HttpRequestException) { return []; }
        catch (JsonException) { return []; }
    }

    // Forgejo's q= only matches repository names and descriptions, so typing an owner
    // ("googlebing") or "owner/repo" found nothing. When the first word names a GTAHub
    // user, search that user's own repositories instead, keeping sort, filter and paging.
    private readonly Dictionary<string, long?> _owners = new(StringComparer.OrdinalIgnoreCase);

    private async Task<(long? OwnerId, string Name)> OwnerQueryAsync(string search, CancellationToken cancellationToken)
    {
        var text = search.Trim();
        var slash = text.IndexOf('/');
        var owner = slash >= 0 ? text[..slash].Trim() : text;
        var name = slash >= 0 ? text[(slash + 1)..].Trim() : "";
        if (!IsOwnerShaped(owner))
            return (null, text);
        if (!_owners.TryGetValue(owner, out var id))
        {
            try
            {
                using var response = await Http.GetAsync($"https://git.gtahub.st/api/v1/users/{Uri.EscapeDataString(owner)}", cancellationToken);
                if (response.IsSuccessStatusCode)
                {
                    using var json = await response.Content.ReadFromJsonAsync<JsonDocument>(cancellationToken: cancellationToken);
                    if (json?.RootElement.TryGetProperty("id", out var value) == true && value.TryGetInt64(out var userId)) id = userId;
                }
                // Cache misses too, but only definite ones: a 5xx or timeout should retry later.
                if (response.IsSuccessStatusCode || response.StatusCode == System.Net.HttpStatusCode.NotFound) _owners[owner] = id;
            }
            catch (HttpRequestException) { }
            catch (JsonException) { }
        }
        return (id, name);
    }

    private static string SearchUrl(string search, long? ownerId, string mode, string sort, int page)
    {
        var order = sort == "alpha" ? "asc" : "desc";
        var url = $"https://git.gtahub.st/api/v1/repos/search?sort={sort}&order={order}&page={Math.Max(1, page)}&limit={PageSize}&includeDesc=true&private=false";
        if (ownerId is not null) url += $"&uid={ownerId}&exclusive=true";
        if (!string.IsNullOrWhiteSpace(search)) url += "&q=" + Uri.EscapeDataString(search.Trim());
        if (mode is "source" or "mirror" or "fork") url += "&mode=" + mode;
        return url;
    }

    private static string Text(JsonElement item, string name) =>
        item.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() ?? "" : "";

    private static int Number(JsonElement item, string name) =>
        item.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var number)
            ? Math.Max(0, number) : 0;

    private static bool Flag(JsonElement item, string name) =>
        item.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.True;
}
