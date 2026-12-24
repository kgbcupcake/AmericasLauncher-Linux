// SPDX-License-Identifier: GPL-2.0-only
using System.IO;

namespace AmericasLauncher.Services;

/// <summary>
/// NVIDIA's shader cache files stop working at 4 GiB. The runners start with __GL_SHADER_DISK_CACHE_SIZE at its largest
/// and SKIP_CLEANUP on (LinuxPlatform.NvidiaShaderCache), so the driver never trims a file; but it keeps offsets into a
/// .bin in 32 bits, so a .bin of 4 GiB or more is never found again and every start compiles all pipelines anew.
/// Before a start such a file is removed, with its .toc, from the launcher's own cache folder only. Shaders then
/// compile again once and are kept from that start on. The same check as VODKA Linux's drop_full_nvidia_cache.
/// </summary>
public static class NvidiaShaderCacheGuard
{
    /// <summary>The first size the driver can no longer index: 4 GiB.</summary>
    public const long DriverLimit = 4L * 1024 * 1024 * 1024;

    public static bool IsFull(long length) => length >= DriverLimit;

    /// <summary>The driver's .bin files of 4 GiB or more under <paramref name="dir"/> (its GLCache subfolders included, links not followed).</summary>
    public static IReadOnlyList<string> FullCaches(string dir)
    {
        if (!Directory.Exists(dir)) return [];
        var options = new EnumerationOptions
        {
            RecurseSubdirectories = true, IgnoreInaccessible = true, MatchCasing = MatchCasing.CaseSensitive,
            // Never out of the folder: a linked folder or file is skipped.
            AttributesToSkip = FileAttributes.ReparsePoint,
        };
        try
        {
            return Directory.EnumerateFiles(dir, "*.bin", options)
                .Where(file => { try { return IsFull(new FileInfo(file).Length); } catch (IOException) { return false; } })
                .ToList();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return []; }
    }

    /// <summary>Removes every full .bin under <paramref name="dir"/> and its .toc; returns how many were removed.</summary>
    public static int DropFull(string dir, Action<string>? log)
    {
        var removed = 0;
        foreach (var bin in FullCaches(dir))
        {
            try
            {
                File.Delete(bin);
                var toc = Path.ChangeExtension(bin, ".toc");
                if (File.Exists(toc)) File.Delete(toc);
                removed++;
                log?.Invoke($"[..] Removed a full NVIDIA shader cache file (the driver can only use 4 GiB of one): {bin}");
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                log?.Invoke($"[!] {bin} has reached the 4 GiB the NVIDIA driver can use and could not be removed: {ex.Message}");
            }
        }
        if (removed > 0) log?.Invoke("[..] Shaders compile again this session (a longer first start), and are kept from then on.");
        return removed;
    }
}
