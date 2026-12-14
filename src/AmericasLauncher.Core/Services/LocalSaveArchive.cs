// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace AmericasLauncher.Services;

// Capture a local list item's identity before the player chooses an action. Recheck
// it after any dialog so a replaced ZIP or redirected library needs a new selection.
internal sealed record LocalSaveArchive(string FilePath, long Length, DateTime Created, DateTime Written,
    uint Volume, ulong FileId)
{
    internal static void CheckLibrary(string library)
    {
        if (!Path.IsPathFullyQualified(library)) throw new IOException("Invalid save library.");
        for (var dir = new DirectoryInfo(library); dir != null; dir = dir.Parent)
            if (dir.LinkTarget != null || (dir.Exists && (dir.Attributes & FileAttributes.ReparsePoint) != 0))
                throw new IOException("Cannot use a linked save library: " + dir.FullName);
    }

    internal static LocalSaveArchive? Inspect(string library, string url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || !uri.IsFile) return null;
        try
        {
            var file = new FileInfo(uri.LocalPath);
            if (!string.Equals(file.DirectoryName, library, StringComparison.OrdinalIgnoreCase)
                || !file.Name.StartsWith("saves.", StringComparison.OrdinalIgnoreCase)
                || !file.Extension.Equals(".zip", StringComparison.OrdinalIgnoreCase)
                || file.Name.Length <= "saves..zip".Length) return null;
            CheckLibrary(library);
            if (!file.Exists || (file.Attributes & FileAttributes.ReparsePoint) != 0) return null;
            var id = FileIdentity.Of(file.FullName);
            return new(file.FullName, file.Length, file.CreationTimeUtc, file.LastWriteTimeUtc, id.Volume, id.Index);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            return null;
        }
    }

    internal static string CheckedPath(string library, string url, LocalSaveArchive? selected)
    {
        if (selected == null || Inspect(library, url) != selected)
            throw new IOException("The selected save changed or is unavailable. Refresh the list and choose it again.");
        return selected.FilePath;
    }

    private static void CheckHandle(SafeFileHandle handle, string path, LocalSaveArchive selected)
    {
        FileIdentity.Id id;
        try { id = FileIdentity.Of(handle, path); }
        catch (IOException) { throw new IOException("The selected save is in use or unavailable."); }
        if (id.Reparse || id.Volume != selected.Volume || id.Index != selected.FileId)
            throw new IOException("The selected save changed. Refresh the list and choose it again.");
    }

    internal static async Task CopyToAsync(string library, string url, LocalSaveArchive? selected, string destination)
    {
        var path = CheckedPath(library, url, selected);
        await using var source = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, useAsync: true);
        CheckHandle(source.SafeFileHandle, path, selected!);
        await using var output = new FileStream(destination, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true);
        await source.CopyToAsync(output);
    }

    // Delete the same file that was checked, even if a replacement has identical timestamps and length.
    internal static void Delete(string library, string url, LocalSaveArchive? selected)
    {
        var path = CheckedPath(library, url, selected);
        FileIdentity.DeleteIfSame(path, new FileIdentity.Id(selected!.Volume, selected.FileId, false), ignoreReadOnly: false);
    }
}
