// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>
/// A runner checkout with linux/fetch-release.sh (VODKA Linux): Install puts in the published release whose code is
/// the checkout's, so what is installed is named by that release tag, and new commits that change no code (docs, the
/// Linux scripts) are no update. The rule is the script's own: a release tag "vX.Y.Z-linux.N", and "the same code"
/// means no difference outside the paths <see cref="NonCodePathspecs"/> leaves out.
/// </summary>
public static partial class ReleaseBackedSource
{
    public const string Script = "linux/fetch-release.sh";

    /// <summary>What fetch-release.sh lets differ from a release (its "Only documentation and the Linux scripts").</summary>
    public static readonly string[] NonCodePathspecs =
        [":(exclude,glob)**/*.md", ":(exclude)docs", ":(exclude)linux", ":(exclude).github", ":(exclude)pgo", ":(exclude)licenses", ":(exclude)LICENSE"];

    [GeneratedRegex(@"^v(?<version>[0-9]+(\.[0-9]+){0,3})-linux\.(?<n>[0-9]+)$")]
    private static partial Regex ReleaseTagRegex();

    /// <summary>True for a checkout that installs its runner with <see cref="Script"/>.</summary>
    public static bool Applies(string sourceDir) => File.Exists(Path.Combine(sourceDir, Script));

    public static bool IsReleaseTag(string tag) => ReleaseTagRegex().IsMatch(tag);

    /// <summary>The order of release tags: v0.9.2-linux.6 after v0.9.2-linux.5, v0.10.0-linux.1 after both. Not a release tag: null.</summary>
    public static (Version Version, int N)? ReleaseOrder(string tag)
    {
        var m = ReleaseTagRegex().Match(tag);
        if (!m.Success) return null;
        var parts = m.Groups["version"].Value.Split('.').Select(int.Parse).ToList();
        while (parts.Count < 2) parts.Add(0);
        return (new Version(string.Join('.', parts)), int.Parse(m.Groups["n"].Value));
    }

    /// <summary>The newest release tag of these, or null when none is one.</summary>
    public static string? Newest(IEnumerable<string> tags) =>
        tags.Where(IsReleaseTag).OrderByDescending(t => ReleaseOrder(t)!.Value.Version).ThenByDescending(t => ReleaseOrder(t)!.Value.N).FirstOrDefault();

    /// <summary>The release tags (name → commit) in the lines of <c>git ls-remote</c>, peeled ("^{}") commits preferred.</summary>
    public static Dictionary<string, string> RemoteReleaseTags(IEnumerable<string> lsRemoteLines)
    {
        var tags = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var line in lsRemoteLines)
        {
            var cols = line.Trim().Split('\t', 2);
            if (cols.Length != 2 || cols[0].Length < 40 || !cols[1].StartsWith("refs/tags/", StringComparison.Ordinal)) continue;
            var name = cols[1]["refs/tags/".Length..];
            var peeled = name.EndsWith("^{}", StringComparison.Ordinal);
            if (peeled) name = name[..^3];
            if (!IsReleaseTag(name)) continue;
            if (peeled || !tags.ContainsKey(name)) tags[name] = cols[0][..40];
        }
        return tags;
    }

    /// <summary>
    /// Whether two revisions of the checkout have the same code (they differ at most in what <see cref="NonCodePathspecs"/>
    /// leaves out). Null when git could not tell (a revision is not in the checkout, git failed).
    /// </summary>
    public static async Task<bool?> SameCodeAsync(string dir, string a, string b, CancellationToken ct = default)
    {
        var code = await ProcessRunner.RunAsync("git",
            $"diff --quiet {a} {b} -- . " + string.Join(' ', NonCodePathspecs.Select(s => $"\"{s}\"")), dir, _ => { }, ct);
        return code switch { 0 => true, 1 => false, _ => null };
    }

    /// <summary>
    /// The release whose code the checkout has (HEAD), as Install would name it: the newest local release tag with
    /// the same code as HEAD. Null when none has (a build of other code), or git could not tell.
    /// </summary>
    public static async Task<string?> ReleaseOfHeadAsync(string dir, CancellationToken ct = default)
    {
        var lines = new List<string>();
        if (await ProcessRunner.RunAsync("git", "tag --list \"v*-linux.*\"", dir, s => { lock (lines) lines.Add(s.Trim()); }, ct) != 0) return null;
        List<string> tags;
        lock (lines) tags = lines.Where(IsReleaseTag)
            .OrderByDescending(t => ReleaseOrder(t)!.Value.Version).ThenByDescending(t => ReleaseOrder(t)!.Value.N).ToList();
        // The newest few are enough: an older release than these would not be what an install now picks.
        foreach (var tag in tags.Take(5))
            if (await SameCodeAsync(dir, $"refs/tags/{tag}^{{commit}}", "HEAD", ct) == true) return tag;
        return null;
    }

    /// <summary>
    /// Whether the runner has an update, for a checkout at <paramref name="local"/> whose remote branch is at
    /// <paramref name="remote"/>, with these remote release tags. A newer release than the installed one is one; so is
    /// new code on the branch. New commits that change only documentation or the Linux scripts are not.
    /// Fetches the branch and the newest release tag into the checkout first (objects and that tag only; the files of
    /// the checkout and the installed runner are not touched).
    /// </summary>
    public static async Task<UpdateStatus> CheckAsync(string dir, string gitUrl, string remoteRef, string local, string remote,
        IReadOnlyDictionary<string, string> remoteTags, CancellationToken ct = default)
    {
        var newest = Newest(remoteTags.Keys);
        var fetch = $"fetch -q --no-tags \"{gitUrl}\" {remoteRef}";
        if (newest != null) fetch += $" \"refs/tags/{newest}:refs/tags/{newest}\"";
        if (await ProcessRunner.RunAsync("git", fetch, dir, _ => { }, ct) != 0)
            return string.Equals(local, remote, StringComparison.OrdinalIgnoreCase) ? UpdateStatus.UpToDate : UpdateStatus.Unknown;

        var installed = await ReleaseOfHeadAsync(dir, ct);
        if (installed != null && newest != null && Newer(newest, installed)) return UpdateStatus.UpdateAvailable;
        if (string.Equals(local, remote, StringComparison.OrdinalIgnoreCase)) return UpdateStatus.UpToDate;
        return await SameCodeAsync(dir, local, remote, ct) switch
        {
            true => UpdateStatus.UpToDate,
            false => UpdateStatus.UpdateAvailable,
            null => UpdateStatus.Unknown
        };
    }

    private static bool Newer(string a, string b) =>
        ReleaseOrder(a) is { } x && ReleaseOrder(b) is { } y && (x.Version > y.Version || (x.Version == y.Version && x.N > y.N));
}
