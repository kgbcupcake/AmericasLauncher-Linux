// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Services;

/// <summary>Branch names a custom runner may be built from.</summary>
public static class GitBranch
{
    /// <summary>A branch name git takes, and nothing a shell or a git option could read differently.</summary>
    public static bool IsValidName(string branch) =>
        branch.Length is > 0 and <= 200
        && branch.All(c => char.IsAsciiLetterOrDigit(c) || c is '.' or '_' or '-' or '/')
        && !branch.StartsWith('-') && !branch.StartsWith('/') && !branch.StartsWith('.')
        && !branch.EndsWith('/') && !branch.EndsWith('.') && !branch.EndsWith(".lock")
        && !branch.Contains("..") && !branch.Contains("//") && !branch.Contains("/.");
}
