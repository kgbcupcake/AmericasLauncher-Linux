// SPDX-License-Identifier: GPL-2.0-only
using System.ComponentModel;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace AmericasLauncher.Services;

/// <summary>
/// What FolderTransfer and LocalSaveArchive need from an open file: which file it is (so a replaced file is noticed)
/// and deleting exactly that file. Windows asks the file system by handle; Linux has no such handle calls in .NET, so
/// a file is told apart by its size and its two times, and deleting is by name after that check.
/// </summary>
internal static class FileIdentity
{
    internal readonly record struct Id(uint Volume, ulong Index, bool Reparse);

    [StructLayout(LayoutKind.Sequential)]
    private struct ByHandleFileInformation
    {
        public uint FileAttributes;
        public System.Runtime.InteropServices.ComTypes.FILETIME CreationTime, LastAccessTime, LastWriteTime;
        public uint VolumeSerialNumber, FileSizeHigh, FileSizeLow, NumberOfLinks, FileIndexHigh, FileIndexLow;
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GetFileInformationByHandle(SafeFileHandle file, out ByHandleFileInformation info);

    [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern SafeFileHandle CreateFileW(string name, uint access, uint share, IntPtr security, uint disposition, uint flags, IntPtr template);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool SetFileInformationByHandle(SafeFileHandle file, int infoClass, ref uint info, uint size);

    private const uint Delete = 0x00010000, ReadAttributes = 0x80, ShareRead = 1, OpenExisting = 3, OpenReparsePoint = 0x00200000;
    private const int FileDispositionInfoEx = 21;
    private const uint DispositionDelete = 1, DispositionIgnoreReadOnly = 0x10;

    /// <summary>The identity of an open file; throws IOException when it cannot be read.</summary>
    internal static Id Of(SafeFileHandle handle, string path)
    {
        if (handle.IsInvalid) throw new IOException("The file is in use or unavailable: " + path);
        if (OperatingSystem.IsWindows())
        {
            if (!GetFileInformationByHandle(handle, out var info)) throw new IOException(new Win32Exception().Message + " " + path);
            return new(info.VolumeSerialNumber, ((ulong)info.FileIndexHigh << 32) | info.FileIndexLow,
                (info.FileAttributes & (uint)FileAttributes.ReparsePoint) != 0);
        }
        var length = RandomAccess.GetLength(handle);
        var written = File.GetLastWriteTimeUtc(handle).Ticks;
        var created = File.GetCreationTimeUtc(handle).Ticks;
        return new(0, HashCode.Combine(length, written, created) is var h ? (ulong)(uint)h << 32 | (ulong)(uint)(written ^ length) : 0,
            (File.GetAttributes(handle) & FileAttributes.ReparsePoint) != 0);
    }

    /// <summary>The identity of the file at a path, opened without following a link.</summary>
    internal static Id Of(string path)
    {
        using var handle = File.OpenHandle(path, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
        return Of(handle, path);
    }

    /// <summary>
    /// Deletes the file at <paramref name="path"/> if it is still the one with <paramref name="expected"/> (and, for
    /// <paramref name="ignoreReadOnly"/>, deletes it although it is read-only, which git makes its object packs).
    /// </summary>
    internal static void DeleteIfSame(string path, Id expected, bool ignoreReadOnly)
    {
        if (OperatingSystem.IsWindows())
        {
            using var handle = CreateFileW(path, Delete | ReadAttributes, ShareRead, IntPtr.Zero, OpenExisting, OpenReparsePoint, IntPtr.Zero);
            if (Of(handle, path) != expected) throw new IOException("The file changed: " + path);
            var flags = DispositionDelete | (ignoreReadOnly ? DispositionIgnoreReadOnly : 0);
            if (!SetFileInformationByHandle(handle, FileDispositionInfoEx, ref flags, sizeof(uint)))
                throw new IOException(new Win32Exception().Message + " " + path);
            return;
        }
        if (Of(path) != expected) throw new IOException("The file changed: " + path);
        File.Delete(path);
    }
}
