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
        using var response = await Http.GetAsync(SearchUrl(search, mode, sort, page), cancellationToken);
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
        // Forgejo instances may cap the requested limit or omit X-Total-Count. Probe the next API page
        // instead of guessing from the number of results on this one.
        var hasMore = false;
        if (data.GetArrayLength() > 0)
        {
            try
            {
                using var nextResponse = await Http.GetAsync(SearchUrl(search, mode, sort, page + 1), cancellationToken);
                nextResponse.EnsureSuccessStatusCode();
                using var nextJson = await nextResponse.Content.ReadFromJsonAsync<JsonDocument>(cancellationToken: cancellationToken)
                    ?? throw new InvalidDataException("GTAHub returned an empty next page.");
                hasMore = nextJson.RootElement.TryGetProperty("data", out var nextData)
                    && nextData.ValueKind == JsonValueKind.Array && nextData.GetArrayLength() > 0;
            }
            catch (Exception ex) when (!cancellationToken.IsCancellationRequested && ex is HttpRequestException or TaskCanceledException or InvalidDataException or JsonException)
            {
                // Keep the current page usable if only the look-ahead request fails.
                hasMore = response.Headers.TryGetValues("X-Total-Count", out var totals)
                    && int.TryParse(totals.FirstOrDefault(), out var total)
                        ? page * PageSize < total
                        : true;
            }
        }
        return new(repositories, hasMore);
    }

    private static string SearchUrl(string search, string mode, string sort, int page)
    {
        var order = sort == "alpha" ? "asc" : "desc";
        var url = $"https://git.gtahub.st/api/v1/repos/search?sort={sort}&order={order}&page={Math.Max(1, page)}&limit={PageSize}&includeDesc=true&private=false";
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
