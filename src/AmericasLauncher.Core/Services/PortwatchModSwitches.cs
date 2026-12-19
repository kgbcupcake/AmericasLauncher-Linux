// SPDX-License-Identifier: GPL-2.0-only
using System.IO;

namespace AmericasLauncher.Services;

/// <summary>Turns a mod off by moving only its loader entry files out of the loader's file extensions.</summary>
internal static class PortwatchModSwitches
{
    internal const string DisabledSuffix = ".al-disabled";

    internal static string DisabledPath(string path) => Normalize(path) + DisabledSuffix;

    internal static bool IsEnabled(IEnumerable<string> paths)
    {
        var files = CodePaths(paths).ToList();
        return files.Count > 0 && files.All(f => File.Exists(f) && !File.Exists(DisabledPath(f)));
    }

    internal static void SetEnabled(IEnumerable<string> paths, PortwatchRunner runner, bool enabled)
    {
        var files = CodePaths(paths).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        if (files.Count == 0) throw new IOException("No loadable mod files were found.");
        var moved = new List<(string From, string To)>();
        try
        {
            foreach (var file in files)
            {
                if (!InRunner(file, runner)) throw new InvalidDataException("A mod file is outside this runner's load folders.");
                string disabled = DisabledPath(file);
                if (enabled)
                {
                    if (File.Exists(file)) continue;
                    if (!File.Exists(disabled)) continue;
                    PortwatchPackage.CheckLinks(disabled);
                    PortwatchPackage.CheckLinks(file);
                    if (File.Exists(file)) throw new IOException("The enabled mod file already exists: " + file);
                    File.Move(disabled, file);
                    moved.Add((file, disabled));
                }
                else
                {
                    if (File.Exists(disabled)) continue;
                    if (!File.Exists(file)) continue;
                    PortwatchPackage.CheckLinks(file);
                    PortwatchPackage.CheckLinks(disabled);
                    if (File.Exists(disabled)) throw new IOException("The disabled mod file already exists: " + disabled);
                    File.Move(file, disabled);
                    moved.Add((disabled, file));
                }
            }
            if (!files.Any(f => File.Exists(f) || File.Exists(DisabledPath(f))))
                throw new IOException("The mod files are no longer in this runner.");
        }
        catch
        {
            foreach (var move in moved.AsEnumerable().Reverse())
                try { if (File.Exists(move.From) && !File.Exists(move.To)) File.Move(move.From, move.To); }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
            throw;
        }
    }

    internal static bool IsCodePath(string path) => Path.GetExtension(Normalize(path)).ToLowerInvariant() is ".dll" or ".asi" or ".luau";

    private static IEnumerable<string> CodePaths(IEnumerable<string> paths) => paths
        .Where(IsCodePath).Select(Normalize);

    private static string Normalize(string path) => path.EndsWith(DisabledSuffix, StringComparison.OrdinalIgnoreCase)
        ? path[..^DisabledSuffix.Length] : path;

    private static bool InRunner(string file, PortwatchRunner runner)
    {
        try
        {
            string full = Path.GetFullPath(file);
            string bin = Path.GetDirectoryName(Path.GetFullPath(runner.Exe))!;
            var roots = new[] { runner.Mods, Path.Combine(bin, "plugins"), Path.Combine(bin, "scripts") }
                .Where(root => !string.IsNullOrWhiteSpace(root)).Select(root => Path.GetFullPath(root!));
            return roots.Any(root =>
            {
                var cmp = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
                return full.StartsWith(root.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar, cmp);
            });
        }
        catch (Exception e) when (e is ArgumentException or IOException or NotSupportedException) { return false; }
    }
}
