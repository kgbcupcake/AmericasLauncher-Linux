// SPDX-License-Identifier: GPL-3.0-only
using System.IO;

namespace AmericasLauncher.Services;

/// <summary>Read only known phone photo slots. Never rename the extensionless game files.</summary>
internal static class LarpPhotos
{
    private const int MaxBytes = 4 * 1024 * 1024;
    private const int MaxPixels = 4096 * 4096;
    private const int MaxEntries = 4096;

    private static bool IsSlot(string name) =>
        name.Length is >= 7 and <= 16 && name[..6] is "GA411_" or "GA412_" or "GA811_" or "GA812_" &&
        name.AsSpan(6).IndexOfAnyExceptInRange('0', '9') == -1;

    private static void CheckFolder(string folder)
    {
        if (!Path.IsPathFullyQualified(folder)) throw new InvalidDataException();
        for (var dir = new DirectoryInfo(folder); dir != null; dir = dir.Parent)
            if ((File.GetAttributes(dir.FullName) & FileAttributes.ReparsePoint) != 0) throw new InvalidDataException();
    }

    internal static string[] List(string folder, CancellationToken token = default)
    {
        token.ThrowIfCancellationRequested();
        CheckFolder(folder);
        var files = new List<FileInfo>();
        var count = 0;
        foreach (var file in new DirectoryInfo(folder).EnumerateFiles("GA*"))
        {
            token.ThrowIfCancellationRequested();
            if (++count > MaxEntries) throw new InvalidDataException();
            if (IsSlot(file.Name) && (file.Attributes & FileAttributes.ReparsePoint) == 0)
                files.Add(file);
        }
        return files.OrderByDescending(file => file.LastWriteTimeUtc)
            .ThenBy(file => file.Name, StringComparer.Ordinal).Select(file => file.Name).ToArray();
    }

    /// <summary>
    /// The JPEG inside a phone photo slot, as bytes for the picture control to decode. A slot can have a game header and
    /// padding: the candidates between a JPEG start marker and the last end marker are tried in turn by
    /// <paramref name="decodes"/> (it returns false for a picture that cannot be used), and the first that works is returned.
    /// </summary>
    internal static byte[] ReadJpeg(string folder, string name, Func<byte[], bool> decodes, CancellationToken token = default)
    {
        token.ThrowIfCancellationRequested();
        if (!IsSlot(name)) throw new InvalidDataException();
        CheckFolder(folder);
        var path = Path.Combine(folder, name);
        if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0) throw new InvalidDataException();
        using var file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        if (file.Length is < 4 or > MaxBytes) throw new InvalidDataException();
        var bytes = new byte[(int)file.Length];
        file.ReadExactly(bytes);

        ReadOnlySpan<byte> start = [0xff, 0xd8, 0xff];
        ReadOnlySpan<byte> end = [0xff, 0xd9];
        var last = bytes.AsSpan().LastIndexOf(end);
        var offset = 0;
        for (var attempt = 0; attempt < 8 && offset < last; attempt++)
        {
            token.ThrowIfCancellationRequested();
            var found = bytes.AsSpan(offset, last - offset).IndexOf(start);
            if (found == -1) break;
            var index = offset + found;
            offset = index + 2;
            var candidate = bytes.AsSpan(index, last + 2 - index).ToArray();
            if (decodes(candidate)) return candidate;
        }
        throw new InvalidDataException();
    }

    /// <summary>The largest picture a slot may decode to (width x height).</summary>
    internal const int PixelLimit = MaxPixels;
}
