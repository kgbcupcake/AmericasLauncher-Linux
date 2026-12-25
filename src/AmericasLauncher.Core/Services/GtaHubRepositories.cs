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
        using var response = await Http.GetAsync(SearchUrl(ownerId is null ? search : name, ownerId, mode, sort, page), cancellationToken);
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
        if (owner.Length == 0 || owner.Length > 40 || !owner.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_' or '.'))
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
