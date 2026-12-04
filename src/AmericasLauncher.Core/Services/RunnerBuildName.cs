// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>
/// The name a darner.exe gives itself. Darner compiles its build name in (the release tag it was built at, such as
/// "v2026.12.02.03" or "v2026.12.02.01-112" for 112 commits later, or whatever DARNER_BUILD_NAME was), but as bare
/// text between other texts, with nothing that marks where it ends. So it is looked for in two ways that do not
/// need the end: a name like one already known with another number ("marie-src-4" is known: "marie-src-5"), and a
/// release tag. Null when neither finds exactly one name.
/// </summary>
public static partial class RunnerBuildName
{
    [GeneratedRegex(@"v20\d{2}\.\d{2}\.\d{2}\.\d{2}(-\d{1,5})?")]
    private static partial Regex ReleaseTag();

    [GeneratedRegex(@"^(.*\D)\d+$")]
    private static partial Regex NumberedName();

    [GeneratedRegex(@"^(?:(?:stock|official|release|darner)[-_ ]*)*(v20\d{2}\.\d{2}\.\d{2}\.\d{2}.*)$", RegexOptions.IgnoreCase)]
    private static partial Regex ReleaseName();

    /// <summary>
    /// The name a build is listed under. An official Darner release is "Darner" and its version, whatever the file
    /// was called ("stock-v2026.12.02.03-playtest", "v2026.12.02.03"): "Darner v2026.12.02.03-playtest". A build
    /// with a name of its own ("marie-src-5") keeps it.
    /// </summary>
    public static string Display(string name) =>
        ReleaseName().Match(name.Trim()) is { Success: true } m ? "Darner " + m.Groups[1].Value : name.Trim();

    public static string? Detect(string exe, IEnumerable<string> knownNames)
    {
        string text;
        try { text = Encoding.Latin1.GetString(File.ReadAllBytes(exe)); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return null; }
        return DetectIn(text, knownNames);
    }

    internal static string? DetectIn(string text, IEnumerable<string> knownNames)
    {
        // A name like a known one: the same words, another number. Release tags are left to the second way.
        var stems = knownNames
            .Select(n => NumberedName().Match(n))
            .Where(m => m.Success && !ReleaseTag().IsMatch(m.Value))
            .Select(m => m.Groups[1].Value)
            .Where(stem => stem.Length >= 4)
            .Distinct(StringComparer.Ordinal);
        foreach (var stem in stems)
        {
            var found = Regex.Matches(text, Regex.Escape(stem) + @"\d{1,6}").Select(m => m.Value).Distinct().ToList();
            if (found.Count == 1) return found[0];
        }
        var tags = ReleaseTag().Matches(text).Select(m => m.Value).Distinct().ToList();
        return tags.Count == 1 ? tags[0] : null;
    }
}
