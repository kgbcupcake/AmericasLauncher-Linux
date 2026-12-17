// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Runtime.InteropServices;

namespace AmericasLauncher.Services;

/// <summary>
/// A hard-link copy of the game folder inside the Wine prefix (C:\Games\…), for Linux. Some mods refuse a game whose
/// path goes through a link, and under Wine every drive but C: is one (Z: is the Linux root): Homestead does. The copy
/// is the same files under a second name, on the prefix's C: drive, so it takes no extra space and has no link in its
/// path. It only works when the game and the prefix are on one filesystem; else <see cref="Sync"/> returns null.
/// Each sync makes the copy match the game again: a file the game's update replaced is linked anew, a file it removed
/// loses its second name. The game's own files are never changed.
/// </summary>
internal static class GameMirror
{
    [DllImport("libc", SetLastError = true, EntryPoint = "link")]
    private static extern int LinkNative(string oldPath, string newPath);

    /// <summary>Where the copy of <paramref name="gameFolder"/> goes in the prefix: C:\Games\&lt;its parent&gt;\&lt;its name&gt;.</summary>
    public static string PathFor(string prefix, string gameFolder)
    {
        var full = Path.TrimEndingDirectorySeparator(Path.GetFullPath(gameFolder));
        var name = Path.GetFileName(full);
        var parent = Path.GetFileName(Path.GetDirectoryName(full) ?? "") ?? "";
        return parent.Length == 0
            ? Path.Combine(prefix, "drive_c", "Games", name)
            : Path.Combine(prefix, "drive_c", "Games", parent, name);
    }

    /// <summary>
    /// Makes the copy match <paramref name="gameFolder"/> and returns its folder; null when hard links cannot be made
    /// (another filesystem, not Linux) or the game folder is missing. Links inside the game folder are left out.
    /// </summary>
    public static string? Sync(string prefix, string gameFolder, Action<string>? log = null)
    {
        if (OperatingSystem.IsWindows() || !Directory.Exists(gameFolder)) return null;
        var source = Path.TrimEndingDirectorySeparator(Path.GetFullPath(gameFolder));
        var target = PathFor(prefix, source);
        try
        {
            var wanted = new HashSet<string>(StringComparer.Ordinal);
            foreach (var file in Directory.EnumerateFiles(source, "*", new EnumerationOptions { RecurseSubdirectories = true, AttributesToSkip = FileAttributes.ReparsePoint }))
            {
                var info = new FileInfo(file);
                if (info.LinkTarget != null) continue;
                var relative = Path.GetRelativePath(source, file);
                wanted.Add(relative);
                var copy = new FileInfo(Path.Combine(target, relative));
                // The same file under two names has the same size and time; a file the update replaced does not.
                if (copy.Exists && copy.LinkTarget == null && copy.Length == info.Length && copy.LastWriteTimeUtc == info.LastWriteTimeUtc) continue;
                Directory.CreateDirectory(copy.DirectoryName!);
                if (copy.Exists || copy.LinkTarget != null) copy.Delete();
                if (LinkNative(file, copy.FullName) != 0)
                {
                    var errno = Marshal.GetLastPInvokeError();
                    log?.Invoke(errno == 18 // EXDEV: another filesystem
                        ? "The game and the Wine prefix are on different drives, so the launcher cannot give the game a path without links."
                        : $"The game copy in the prefix could not be made (error {errno}).");
                    return null;
                }
            }
            if (wanted.Count == 0) return null;
            // Names the game no longer has: only the second name goes, the game's own files are elsewhere.
            foreach (var extra in Directory.EnumerateFiles(target, "*", SearchOption.AllDirectories).ToList())
                if (!wanted.Contains(Path.GetRelativePath(target, extra))) File.Delete(extra);
            foreach (var dir in Directory.EnumerateDirectories(target, "*", SearchOption.AllDirectories).OrderByDescending(d => d.Length).ToList())
                if (!Directory.EnumerateFileSystemEntries(dir).Any()) Directory.Delete(dir);
            return target;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or DllNotFoundException or EntryPointNotFoundException)
        {
            log?.Invoke("The game copy in the prefix could not be made: " + e.Message);
            return null;
        }
    }
}
