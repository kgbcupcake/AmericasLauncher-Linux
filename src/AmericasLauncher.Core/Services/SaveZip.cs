// SPDX-License-Identifier: GPL-2.0-only
using System.IO.Compression;

namespace AmericasLauncher.Services;

/// <summary>
/// Save zips for the Save page's Auto Save (ported from upstream): a zip with a "saves/" top folder, the layout the
/// GitHub saves use. Local saves (Export/Import) are stored as saves.&lt;name&gt;.zip in one folder.
/// </summary>
public static class SaveZip
{
    public const string LocalPrefix = "saves.";

    // Not allowed in a Windows file name either, so an exported zip can be shared with a Windows player.
    private static readonly char[] BadNameChars = ['<', '>', ':', '"', '/', '\\', '|', '?', '*'];

    /// <summary>The local saves in <paramref name="root"/>: the name is the zip name without "saves." and ".zip".</summary>
    public static List<(string Name, string Path)> LocalSaves(string root)
    {
        var list = new List<(string Name, string Path)>();
        if (!Directory.Exists(root)) return list;
        foreach (var file in Directory.EnumerateFiles(root, LocalPrefix + "*.zip"))
        {
            var name = LocalName(file);
            if (name.Length > 0) list.Add((name, file));
        }
        return list;
    }

    /// <summary>"saves.Darner.01.12.2026-10.00.zip" -> "Darner.01.12.2026-10.00".</summary>
    public static string LocalName(string zipPath)
    {
        var stem = Path.GetFileNameWithoutExtension(zipPath);
        return stem.Length > LocalPrefix.Length && stem.StartsWith(LocalPrefix, StringComparison.OrdinalIgnoreCase)
            ? stem[LocalPrefix.Length..] : "";
    }

    public static string LocalPath(string root, string name) => Path.Combine(root, LocalPrefix + name + ".zip");

    /// <summary>A path for an export named <paramref name="stem"/> that is not taken yet (stem, stem-2, stem-3, ...).</summary>
    public static string FreeExportPath(string root, string stem)
    {
        var path = LocalPath(root, stem);
        for (var n = 2; File.Exists(path); n++) path = LocalPath(root, stem + "-" + n);
        return path;
    }

    public static bool IsValidName(string name) =>
        name.Trim().Length > 0 && name.IndexOfAny(BadNameChars) < 0 && name.IndexOfAny(Path.GetInvalidFileNameChars()) < 0
        && !name.Any(char.IsControl) && name != "." && name != "..";

    /// <summary>
    /// Builds the raw download URL with the file name percent-encoded. GitHub's contents API leaves sequences like
    /// "%20" unescaped in download_url, which gives a 404 for save files whose names contain a literal '%' (upstream #408).
    /// </summary>
    public static string DownloadUrl(string fileName, string downloadUrl)
    {
        var queryIndex = downloadUrl.IndexOf('?');
        var pathPart = queryIndex >= 0 ? downloadUrl[..queryIndex] : downloadUrl;
        var queryPart = queryIndex >= 0 ? downloadUrl[queryIndex..] : "";
        var slashIndex = pathPart.LastIndexOf('/');
        if (slashIndex < 0) return downloadUrl;
        return pathPart[..(slashIndex + 1)] + Uri.EscapeDataString(fileName) + queryPart;
    }

    /// <summary>Writes the files of a saves folder into a zip with a "saves/" top folder. An empty folder is refused.</summary>
    public static void Write(string saves, string zipPath)
    {
        var files = Directory.EnumerateFiles(saves, "*", SearchOption.AllDirectories).ToList();
        if (files.Count == 0) throw new InvalidDataException("The saves folder is empty.");
        var temp = zipPath + ".tmp";
        if (File.Exists(temp)) File.Delete(temp);
        using (var zip = ZipFile.Open(temp, ZipArchiveMode.Create))
        {
            foreach (var file in files)
            {
                var relative = Path.GetRelativePath(saves, file).Replace(Path.DirectorySeparatorChar, '/');
                zip.CreateEntryFromFile(file, "saves/" + relative, CompressionLevel.Optimal);
            }
        }
        File.Move(temp, zipPath, true);
    }

    /// <summary>Copies the saves folder to <paramref name="backup"/> (saves.old). Written under a temporary name first, so a half copy is never taken for a backup.</summary>
    public static void CopyBackup(string saves, string backup)
    {
        // A temp folder of its own, removed when the copy fails, so a half copy is never taken for the backup.
        var temp = backup + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            Directory.CreateDirectory(temp);
            foreach (var dir in Directory.EnumerateDirectories(saves, "*", SearchOption.AllDirectories))
                Directory.CreateDirectory(Path.Combine(temp, Path.GetRelativePath(saves, dir)));
            foreach (var file in Directory.EnumerateFiles(saves, "*", SearchOption.AllDirectories))
                File.Copy(file, Path.Combine(temp, Path.GetRelativePath(saves, file)), true);
            Directory.Move(temp, backup);
        }
        catch
        {
            try { if (Directory.Exists(temp)) Directory.Delete(temp, true); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
            throw;
        }
    }

    /// <summary>
    /// Extracts the "saves" folder of the zip and puts it in place of the given saves folder. The zip is unpacked beside
    /// it first, so a broken or empty zip leaves the current saves folder as it was. The swap itself goes through
    /// <see cref="FolderSwap"/>: the current folder is renamed aside (saves.replacing.&lt;id&gt;), the new one renamed in,
    /// and only then is the old one deleted. If the new folder cannot be put in place the old one is renamed back; if
    /// even that fails, the IOException names the aside folder, which is left untouched for the player to recover.
    /// </summary>
    public static void ReplaceSavesFolder(string zipPath, string saves)
    {
        // A name of its own each time: a folder left by an earlier failure is never mistaken for this one.
        var staging = saves + ".new." + Guid.NewGuid().ToString("N");
        Directory.CreateDirectory(staging);
        try
        {
            var root = Path.GetFullPath(staging) + Path.DirectorySeparatorChar;
            var files = 0;
            using var zip = ZipFile.OpenRead(zipPath);
            foreach (var entry in zip.Entries)
            {
                // Some zips were made on Windows and use backslashes.
                var name = entry.FullName.Replace('\\', '/');
                if (!name.StartsWith("saves/", StringComparison.OrdinalIgnoreCase)) continue;
                var relative = name["saves/".Length..];
                if (relative.Length == 0) continue;
                var target = Path.GetFullPath(Path.Combine(staging, relative.Replace('/', Path.DirectorySeparatorChar)));
                if (!target.StartsWith(root, StringComparison.Ordinal))
                    throw new InvalidDataException("Unsafe path in the save: " + entry.FullName);
                if (name.EndsWith('/'))
                {
                    Directory.CreateDirectory(target);
                    continue;
                }
                Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                entry.ExtractToFile(target, overwrite: true);
                files++;
            }
            // Never delete the current saves for an empty or wrongly packed zip.
            if (files == 0) throw new InvalidDataException("The save zip has no saves folder.");
        }
        catch
        {
            if (Directory.Exists(staging)) Directory.Delete(staging, true);
            throw;
        }
        try
        {
            FolderSwap.Replace(staging, saves, ".replacing", keepAside: false);
        }
        catch
        {
            // The current saves are back in place (or, if putting them back failed, kept aside under the name the error
            // gives). The unpacked copy came from the zip and can be made again, so it is not kept.
            try { if (Directory.Exists(staging)) Directory.Delete(staging, true); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
            throw;
        }
    }
}
