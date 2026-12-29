// SPDX-License-Identifier: GPL-2.0-only
using System.Net.Http;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>
/// FasterMP (fastermp.app) on the Mods page. PortWatch lists it with github.com/traidy2222/FasterMP, which GitHub blocks,
/// so its release cannot be read there. FasterMP publishes its client on its own site instead: sixm-mod-pN.zip holds
/// sixm.dll (the client) and sixm_host.dll (the mod API host), which go into the runner's mods folder (its README), with
/// every file's SHA-256 in downloads/SHA256SUMS.txt beside it. The Mods page installs, updates and removes it like any
/// mod: the zip is downloaded from fastermp.app only, and installed only when it matches the size and the SHA-256 that
/// file lists. That hash comes from the same site, so it shows the file is the one FasterMP lists now, not who made it.
/// FasterMP replaces the zip under the same name for a new client build, so the version is pN and the start of its hash.
/// Its Windows launcher (FasterMP.exe, with usage counts on by default) is not used: only the client files are installed.
/// </summary>
internal static partial class FasterMpSource
{
    public const string Site = "https://fastermp.app";
    public const string Downloads = Site + "/downloads/";
    public const string SumsUrl = Downloads + "SHA256SUMS.txt";

    /// <summary>PortWatch's FasterMP entry: its id, or the repository it names.</summary>
    public static bool IsFasterMp(string? id, string? repo) =>
        string.Equals(id, "fastermp", StringComparison.OrdinalIgnoreCase)
        || string.Equals(repo, "traidy2222/FasterMP", StringComparison.OrdinalIgnoreCase);

    [GeneratedRegex(@"^([0-9a-fA-F]{64})[ \t]+\*?(sixm-mod-p(\d{1,4})\.zip)[ \t\r]*$", RegexOptions.Multiline | RegexOptions.CultureInvariant)]
    private static partial Regex ClientZip();

    /// <summary>The client zip SHA256SUMS.txt lists: the highest sixm-mod-pN.zip, with its SHA-256 (lower case); null when none.</summary>
    public static (string Name, string Sha256, int Patch)? ClientIn(string sums) =>
        ClientZip().Matches(sums)
            .Select(m => (Name: m.Groups[2].Value, Sha256: m.Groups[1].Value.ToLowerInvariant(), Patch: int.Parse(m.Groups[3].Value)))
            .OrderByDescending(c => c.Patch)
            .Select(c => ((string, string, int)?)c)
            .FirstOrDefault();

    /// <summary>The version an install records: pN and the start of the zip's SHA-256, so a rebuilt zip of the same name is an update.</summary>
    public static string Version(int patch, string sha256) => $"p{patch}-{sha256[..8]}";

    /// <summary>The address of a file of the client release; null for a name that is not one of them.</summary>
    public static Uri? DownloadUrl(string name) =>
        ClientZip().IsMatch(new string('0', 64) + "  " + name) ? new Uri(Downloads + name) : null;

    /// <summary>
    /// FasterMP's current client as a release file of PortWatch's entry <paramref name="repo"/>: name, size (from the
    /// site) and SHA-256 (from SHA256SUMS.txt). Empty when the site lists no client.
    /// </summary>
    public static async Task<IReadOnlyList<PortwatchAsset>> ReleasesAsync(HttpClient http, string repo, CancellationToken token)
    {
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(token);
        limit.CancelAfter(TimeSpan.FromSeconds(30));
        string sums;
        using (var request = new HttpRequestMessage(HttpMethod.Get, SumsUrl))
        {
            request.Headers.UserAgent.ParseAdd("AmericasLauncher");
            using var response = await http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, limit.Token).ConfigureAwait(false);
            response.EnsureSuccessStatusCode();
            if (response.Content.Headers.ContentLength > 64 * 1024) throw new InvalidDataException("FasterMP's SHA256SUMS.txt is too large.");
            sums = await response.Content.ReadAsStringAsync(limit.Token).ConfigureAwait(false);
        }
        if (ClientIn(sums) is not { } client) return [];
        using var head = new HttpRequestMessage(HttpMethod.Head, DownloadUrl(client.Name));
        head.Headers.UserAgent.ParseAdd("AmericasLauncher");
        using var answer = await http.SendAsync(head, limit.Token).ConfigureAwait(false);
        answer.EnsureSuccessStatusCode();
        var size = answer.Content.Headers.ContentLength ?? 0;
        if (size <= 0) throw new InvalidDataException("fastermp.app did not say how large " + client.Name + " is.");
        return [new PortwatchAsset(repo, Version(client.Patch, client.Sha256), client.Name, size, client.Sha256)];
    }
}
