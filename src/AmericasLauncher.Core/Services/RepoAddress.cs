// SPDX-License-Identifier: GPL-2.0-only
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>
/// A repository the multiplayer launchers (SixM, AmericasM, VI:MP) install and update from: on GitHub, or on a Forgejo
/// or Gitea server such as git.gtahub.st, whose release API has the same shape (tag_name, assets with name, size and
/// browser_download_url under /releases/download/). Read from what a player types: a full HTTPS URL (with or without
/// .git, a trailing slash or a deeper path such as /releases), host/owner/name, or owner/name for GitHub.
/// </summary>
public sealed partial record RepoAddress(string Host, string Owner, string Name)
{
    public const string GitHubHost = "github.com";

    public static RepoAddress GitHub(string owner, string name) => new(GitHubHost, owner, name);

    public bool IsGitHub => Host == GitHubHost;

    /// <summary>The repository's web page.</summary>
    public string PageUrl => $"https://{Host}/{Owner}/{Name}";

    /// <summary>Its releases; a release file is under ReleasesUrl/download/TAG/NAME on GitHub and Forgejo alike.</summary>
    public string ReleasesUrl => PageUrl + "/releases";

    /// <summary>The newest release, from GitHub's API or the server's Forgejo/Gitea API.</summary>
    public string LatestApi => IsGitHub
        ? $"https://api.github.com/repos/{Owner}/{Name}/releases/latest"
        : $"https://{Host}/api/v1/repos/{Owner}/{Name}/releases/latest";

    /// <summary>owner/name on GitHub, host/owner/name elsewhere (what the settings keep).</summary>
    public override string ToString() => IsGitHub ? $"{Owner}/{Name}" : $"{Host}/{Owner}/{Name}";

    [GeneratedRegex(@"^[A-Za-z0-9](?:[A-Za-z0-9._-]{0,99})$")]
    private static partial Regex SegmentPattern();

    /// <summary>The repository in <paramref name="text"/>, or null when it is not one.</summary>
    public static RepoAddress? Parse(string? text)
    {
        var t = (text ?? "").Trim();
        if (t.Length == 0 || t.StartsWith("http://", StringComparison.OrdinalIgnoreCase)) return null;   // HTTPS only
        var hadScheme = t.StartsWith("https://", StringComparison.OrdinalIgnoreCase);
        if (hadScheme) t = t[8..];
        if (t.Contains('@') || t.Contains('?') || t.Contains('#') || t.Contains('\\')) return null;
        var parts = t.Split('/', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length < 2) return null;
        // A first part with a dot is the host (git.gtahub.st/owner/name); without one it is a GitHub owner.
        string host;
        if (hadScheme || parts[0].Contains('.'))
        {
            host = parts[0].ToLowerInvariant();
            if (host.StartsWith("www.", StringComparison.Ordinal)) host = host[4..];
            if (Uri.CheckHostName(host) != UriHostNameType.Dns || !host.Contains('.')) return null;
            parts = parts[1..];
            if (parts.Length < 2) return null;
        }
        else host = GitHubHost;
        var owner = parts[0];
        var name = parts[1].EndsWith(".git", StringComparison.OrdinalIgnoreCase) ? parts[1][..^4] : parts[1];
        if (!SegmentPattern().IsMatch(owner) || !SegmentPattern().IsMatch(name)) return null;
        return new RepoAddress(host, owner, name);
    }

    /// <summary>The player's repository (when it parses), else <paramref name="fallback"/>.</summary>
    public static RepoAddress OrDefault(string? configured, RepoAddress fallback) => Parse(configured) ?? fallback;
}
