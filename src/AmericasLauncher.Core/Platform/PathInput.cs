// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Platform;

/// <summary>Tidies a path the user typed or pasted (spaces around it, quotes from "Copy as path").</summary>
public static class PathInput
{
    public static string Clean(string? input)
    {
        var path = (input ?? "").Trim();
        if (path.Length >= 2 && (path[0] == '"' && path[^1] == '"' || path[0] == '\'' && path[^1] == '\''))
            path = path[1..^1].Trim();
        return path;
    }
}
