// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Security.Cryptography;
using System.Text.Json;

namespace AmericasLauncher.Services;

internal sealed record PortwatchInstalledFile(string Path, string Sha256);

/// <summary>
/// One Portwatch mod the launcher installed into one runner: exactly the files it wrote and the folders it made. Version is
/// the release tag; Asset the release file it came from (null for installs from before updates, from a file or a build).
/// </summary>
internal sealed record PortwatchInstall(string ModId, string ModName, string Build, string RunnerName, string Version,
    DateTimeOffset Installed, List<PortwatchInstalledFile> Files, List<string> Folders, string? Asset = null, bool Enabled = true,
    string? ImageUrl = null);

/// <summary>
/// What the Portwatch browser installed (portwatch-installs.json in the launcher's data folder), so the page can say a mod
/// is installed and remove it again. A removal deletes only files whose SHA-256 is still the one installed: a file the
/// player replaced or edited since is left in place and reported.
/// </summary>
internal static class PortwatchInstalls
{
    public static string FilePath => Path.Combine(Paths.Root, "portwatch-installs.json");

    /// <summary>The recorded installs. One whose files are all gone (removed by hand) is dropped.</summary>
    public static List<PortwatchInstall> Load(string? file = null)
    {
        try
        {
            file ??= FilePath;
            if (File.Exists(file))
                return (JsonSerializer.Deserialize<List<PortwatchInstall>>(File.ReadAllText(file)) ?? new())
                    .Where(i => i is { ModId: not null, Build: not null, Files: not null } && i.Files.Any(f =>
                        File.Exists(f.Path) || File.Exists(PortwatchModSwitches.DisabledPath(f.Path))))
                    .Select(i => i with { Folders = i.Folders ?? new() })
                    .ToList();
        }
        catch (Exception e) when (e is JsonException or IOException or UnauthorizedAccessException) { /* start anew */ }
        return new();
    }

    public static void Save(IEnumerable<PortwatchInstall> installs, string? file = null)
    {
        file ??= FilePath;
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        File.WriteAllText(file + ".part", JsonSerializer.Serialize(installs.ToList()));
        File.Move(file + ".part", file, overwrite: true);
    }

    /// <summary>Records an install, replacing an earlier record of the same mod in the same runner.</summary>
    public static void Add(PortwatchInstall install, string? file = null)
    {
        var all = Load(file);
        all.RemoveAll(i => Same(i, install));
        all.Add(install);
        Save(all, file);
    }

    public static void SetEnabled(PortwatchInstall install, PortwatchRunner runner, bool enabled, string? file = null)
    {
        var all = Load(file);
        var current = all.FirstOrDefault(i => Same(i, install)) ?? install;
        if (current.Enabled == enabled && PortwatchModSwitches.IsEnabled(current.Files.Select(f => f.Path)) == enabled) return;
        if (!string.Equals(runner.Build, current.Build, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("The selected runner does not match this mod install.");
        PortwatchModSwitches.SetEnabled(current.Files.Select(f => f.Path), runner, enabled);
        var index = all.FindIndex(i => Same(i, current));
        if (index >= 0) all[index] = current with { Enabled = enabled };
        else all.Add(current with { Enabled = enabled });
        Save(all, file);
    }

    /// <summary>
    /// Deletes the install's files and then its folders when they are empty, and forgets the install.
    /// Returns the files left in place because they changed since the install or could not be deleted.
    /// </summary>
    public static List<string> Remove(PortwatchInstall install, string? file = null)
    {
        var kept = DeleteUnchanged(install.Files);
        DeleteEmpty(install.Folders);
        var all = Load(file);
        all.RemoveAll(i => Same(i, install));
        Save(all, file);
        return kept;
    }

    /// <summary>
    /// After an update: deletes the old version's files the new one no longer has (only those still as installed), and
    /// its folders that are now empty. Returns the files left in place.
    /// </summary>
    public static List<string> RemoveLeftovers(PortwatchInstall old, IEnumerable<string> current)
    {
        var keep = new HashSet<string>(current, StringComparer.OrdinalIgnoreCase);
        var previous = old.Files.ToList();
        var kept = DeleteUnchanged(previous.Where(f => !keep.Contains(f.Path)));
        // An update can write the active filename while an older disabled copy still has the suffix.
        foreach (var file in previous.Where(f => keep.Contains(f.Path)))
        {
            var disabled = PortwatchModSwitches.DisabledPath(file.Path);
            try
            {
                if (!File.Exists(disabled)) continue;
                PortwatchPackage.CheckLinks(disabled);
                if (!Convert.ToHexString(HashOf(disabled)).Equals(file.Sha256, StringComparison.OrdinalIgnoreCase)) { kept.Add(disabled); continue; }
                File.Delete(disabled);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { kept.Add(disabled); }
        }
        DeleteEmpty(old.Folders);
        return kept;
    }

    private static List<string> DeleteUnchanged(IEnumerable<PortwatchInstalledFile> files)
    {
        var kept = new List<string>();
        foreach (var f in files)
        {
            try
            {
                var paths = new[] { f.Path, PortwatchModSwitches.DisabledPath(f.Path) };
                foreach (var path in paths.Distinct(StringComparer.OrdinalIgnoreCase))
                {
                    if (!File.Exists(path)) continue;
                    PortwatchPackage.CheckLinks(path);
                    if (!Convert.ToHexString(HashOf(path)).Equals(f.Sha256, StringComparison.OrdinalIgnoreCase)) { kept.Add(path); continue; }
                    File.Delete(path);
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { kept.Add(f.Path); }
        }
        return kept;
    }

    private static void DeleteEmpty(IEnumerable<string> folders)
    {
        foreach (var dir in folders)
        {
            try
            {
                if (Directory.Exists(dir) && !Directory.EnumerateFileSystemEntries(dir).Any())
                {
                    PortwatchPackage.CheckLinks(dir);
                    Directory.Delete(dir, recursive: false);
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* a folder still in use stays */ }
        }
    }

    private static bool Same(PortwatchInstall a, PortwatchInstall b) => a.ModId == b.ModId && a.Build == b.Build;

    private static byte[] HashOf(string path)
    {
        using var stream = File.OpenRead(path);
        return SHA256.HashData(stream);
    }
}
