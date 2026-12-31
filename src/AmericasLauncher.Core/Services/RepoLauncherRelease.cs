// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;
using AmericasLauncher.Models;

namespace AmericasLauncher.Services;

/// <summary>
/// A launcher the player adds to Play > Launchers from its GitHub repository (CustomLauncher.Repo): its newest release
/// is installed only when the file can be shown to be the one its publisher released.
///
/// The checks, all of which must pass:
/// <list type="bullet">
/// <item>The file comes from that repository's own release on github.com, over https.</item>
/// <item>Its SHA-256 matches one the publisher put out: GitHub's own digest of the uploaded file, or the release's
/// SHA256SUMS file when that file was uploaded by the same publisher. A release that gives neither is refused: there is
/// no "install anyway".</item>
/// <item>The release was published by the account(s) the player accepted when adding the launcher
/// (CustomLauncher.Publishers, pinned on the first install). An update published or uploaded by any other account is
/// refused, so a new collaborator or a take-over of the repository cannot slip a different program in.</item>
/// </list>
/// On the first install the player sees who published the release and whether that is the repository's owner, and
/// accepts it: that is what gets pinned. A match proves the file is what that publisher released, not that it is harmless.
/// </summary>
public static class RepoLauncherRelease
{
    /// <summary>
    /// One release as the launcher judges it. <see cref="Author"/> published the release, <see cref="Uploader"/> uploaded
    /// the file; <see cref="Digest"/> is GitHub's SHA-256 of that file (lower case), when GitHub lists one.
    /// </summary>
    public sealed record Info(string Tag, bool Prerelease, string Author, GitHubReleases.Asset Asset, string Uploader,
        string? Digest, GitHubReleases.Asset? Sums, string SumsUploader)
    {
        /// <summary>Every account that had a hand in this release, as pinned: the release's author and the file's uploader.</summary>
        public IReadOnlyList<string> Publishers =>
            new[] { Author, Uploader }.Where(a => a.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
    }

    /// <summary>
    /// The repository the player typed: on GitHub, or on a Forgejo or Gitea server (git.gtahub.st). Such a server does
    /// not say who uploaded each file: the release's author is taken as its publisher there, and the files as theirs.
    /// </summary>
    public static RepoAddress? ParseRepo(string? text) => RepoAddress.Parse(text);

    /// <summary>The address that lists the repository's releases.</summary>
    public static string ReleasesApi(RepoAddress repo) => repo.IsGitHub
        ? $"https://api.github.com/repos/{repo.Owner}/{repo.Name}/releases?per_page=30"
        : $"https://{repo.Host}/api/v1/repos/{repo.Owner}/{repo.Name}/releases?limit=30";

    /// <summary>"github.com/owner/name" or "git.gtahub.st/owner/name": the repository as the player is shown it.</summary>
    public static string Label(RepoAddress repo) => $"{repo.Host}/{repo.Owner}/{repo.Name}";

    /// <summary>
    /// The release to install from a release list: the newest stable one with a Windows zip or exe
    /// (GitHubReleases.PickAsset), else the newest pre-release with one. Null when none has such a file.
    /// </summary>
    public static Info? Newest(string releasesJson, RepoAddress repo)
    {
        using var doc = JsonDocument.Parse(releasesJson);
        if (doc.RootElement.ValueKind != JsonValueKind.Array) return null;
        var found = new List<Info>();
        foreach (var r in doc.RootElement.EnumerateArray())
            if (Read(r, repo) is { } info) found.Add(info);
        return found.FirstOrDefault(i => !i.Prerelease) ?? found.FirstOrDefault();
    }

    private static Info? Read(JsonElement r, RepoAddress repo)
    {
        if (r.ValueKind != JsonValueKind.Object) return null;
        if (r.TryGetProperty("draft", out var draft) && draft.ValueKind == JsonValueKind.True) return null;
        var tag = Text(r, "tag_name");
        if (tag.Length == 0 || !r.TryGetProperty("assets", out var assets) || assets.ValueKind != JsonValueKind.Array) return null;
        var author = Login(r, "author");
        var list = new List<(GitHubReleases.Asset Asset, string Uploader, string? Digest)>();
        foreach (var a in assets.EnumerateArray())
        {
            var size = a.TryGetProperty("size", out var s) && s.TryGetInt64(out var n) ? n : 0;
            var digest = Text(a, "digest");
            list.Add((new GitHubReleases.Asset(Text(a, "name"), Text(a, "browser_download_url"), size),
                repo.IsGitHub ? Login(a, "uploader") : author,   // Forgejo lists no uploader: the release's author
                digest.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase) && digest.Length == 71 ? digest[7..].ToLowerInvariant() : null));
        }
        if (GitHubReleases.PickAsset(list.Select(x => x.Asset), repo.Name) is not { } pick) return null;
        var chosen = list.First(x => x.Asset == pick);
        var sums = list.FirstOrDefault(x => x.Asset.Name.ToLowerInvariant() is "sha256sums" or "sha256sums.txt");
        var pre = r.TryGetProperty("prerelease", out var p) && p.ValueKind == JsonValueKind.True;
        return new Info(tag, pre, author, pick, chosen.Uploader, chosen.Digest,
            sums.Asset, sums.Uploader ?? "");
    }

    /// <summary>
    /// Whether <paramref name="release"/> may be installed for a launcher that pinned <paramref name="pinned"/>: null when
    /// it may, else the reason it is refused. With nothing pinned yet (the first install) any publisher passes here;
    /// the player is shown who it is and accepts it first.
    /// </summary>
    public static string? PublisherProblem(Info release, IReadOnlyCollection<string> pinned)
    {
        if (release.Publishers.Count == 0) return "The repository's server does not say who published this release, so it cannot be checked.";
        if (pinned.Count == 0) return null;
        var stranger = release.Publishers.FirstOrDefault(p => !pinned.Contains(p, StringComparer.OrdinalIgnoreCase));
        return stranger == null ? null
            : $"Release {release.Tag} was published by {stranger}, not by {string.Join(" or ", pinned)}, who published the " +
              "release you accepted. It was not installed. If the project really changed hands, remove the launcher and add it again.";
    }

    /// <summary>True when the publisher is the repository's owner (a personal repository the publisher owns).</summary>
    public static bool PublishedByOwner(Info release, RepoAddress repo) =>
        release.Publishers.All(p => string.Equals(p, repo.Owner, StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// The release file is that repository's own release download on its own server (github.com, git.gtahub.st) over
    /// https; false for anything else, such as a link to another repository or website.
    /// </summary>
    public static bool IsOwnDownload(string url, RepoAddress repo, string tag) =>
        Uri.TryCreate(url, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps
        && uri.Host.Equals(repo.Host, StringComparison.OrdinalIgnoreCase) && uri.UserInfo.Length == 0
        && uri.AbsolutePath.StartsWith($"/{repo.Owner}/{repo.Name}/releases/download/{Uri.EscapeDataString(tag)}/", StringComparison.OrdinalIgnoreCase);

    /// <summary>Where the expected SHA-256 comes from, for the player: GitHub's digest or the release's SHA256SUMS.</summary>
    public static string HashSource(Info release) =>
        release.Digest != null ? "GitHub's own SHA-256 of the uploaded file" : $"the release's {release.Sums?.Name ?? "SHA256SUMS"} file";

    /// <summary>
    /// The SHA-256 values the file must match: GitHub's digest, else the release's SHA256SUMS when it was uploaded by one of
    /// the release's publishers. Empty when there is neither: then the file is refused.
    /// </summary>
    public static async Task<string[]> ExpectedHashesAsync(HttpClient http, Info release, RepoAddress repo, CancellationToken ct = default)
    {
        if (release.Digest != null) return [release.Digest];
        if (release.Sums is not { } sums || !release.Publishers.Contains(release.SumsUploader, StringComparer.OrdinalIgnoreCase)
            || !IsOwnDownload(sums.Url, repo, release.Tag))
            return [];
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, sums.Url);
            request.Headers.UserAgent.ParseAdd("AmericasLauncher");
            using var response = await http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct);
            if (!response.IsSuccessStatusCode || response.Content.Headers.ContentLength > 64 * 1024) return [];
            var text = await response.Content.ReadAsStringAsync(ct);
            return text.Length > 64 * 1024 ? [] : DownloadCheck.HashesFromSums(text, release.Asset.Name);
        }
        catch (Exception ex) when (ex is HttpRequestException or IOException) { return []; }
    }

    /// <summary>Throws when the file at <paramref name="path"/> matches none of <paramref name="expected"/>.</summary>
    public static async Task VerifyFileAsync(string path, IReadOnlyCollection<string> expected, string file, CancellationToken ct = default)
    {
        if (expected.Count == 0)
            throw new InvalidDataException($"{file} was not installed: its release publishes no SHA-256 to check it against.");
        await using var content = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        var actual = Convert.ToHexString(await SHA256.HashDataAsync(content, ct)).ToLowerInvariant();
        if (!expected.Contains(actual, StringComparer.OrdinalIgnoreCase))
            throw new InvalidDataException($"{file} does not match the SHA-256 its publisher lists, so it was not installed.");
    }

    /// <summary>What the release installer works with for a launcher: its own release folder, releases\launcher-ID.</summary>
    public static RunnerProfile Profile(CustomLauncher launcher) => new()
    {
        Id = "launcher-" + launcher.Id, Name = launcher.Name,
        GitUrl = RepoAddress.Parse(launcher.Repo)?.PageUrl ?? "https://github.com/" + launcher.Repo,
    };

    /// <summary>
    /// The program to open in an installed launcher release: an exe with "launcher" in its name (tequila-launcher.exe next to
    /// tequila.exe), else the one the release installer picked. Relative to the release folder.
    /// </summary>
    public static string PickProgram(string root, string installedExe)
    {
        var launcher = Directory.Exists(root)
            ? Directory.GetFiles(root, "*.exe", SearchOption.AllDirectories)
                .Where(f => Path.GetFileName(f).Contains("launcher", StringComparison.OrdinalIgnoreCase)
                            && !HelperPrograms.IsHelperExe(Path.GetFileName(f)))
                .OrderBy(f => Path.GetRelativePath(root, f).Count(c => c == Path.DirectorySeparatorChar))
                .FirstOrDefault()
            : null;
        return launcher != null ? Path.GetRelativePath(root, launcher) : installedExe;
    }

    private static string Login(JsonElement el, string name) =>
        el.TryGetProperty(name, out var who) && who.ValueKind == JsonValueKind.Object ? Text(who, "login") : "";

    private static string Text(JsonElement el, string name) =>
        el.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";
}
