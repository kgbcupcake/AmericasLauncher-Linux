// SPDX-License-Identifier: GPL-2.0-only
using System.Globalization;
using System.IO;
using AmericasLauncher.Platform;

namespace AmericasLauncher.Services;

/// <summary>
/// How much memory of its own the graphics card has, and a note before a CNF start when the chosen settings ask for
/// nearly all of it. One report (an RTX 5070, 12 GB, in Jack of Clubs) had the card's reported budget nearly used up
/// (9.4 of 10 GB) at 2560x1440 with frame generation when the game stopped getting answers from the card. That is not
/// proven to be the cause, so this is a note in the log, never a block.
/// </summary>
public static class GraphicsMemory
{
    /// <summary>Cards with this much memory of their own or less get the note (12 GB, with room for how drivers count it).</summary>
    public const long NoteAtOrBelowMib = 12 * 1024 + 512;

    /// <summary>The card's own memory in MiB: nvidia-smi for NVIDIA, the kernel's mem_info_vram_total for AMD and Intel. Null when unknown (and on Windows).</summary>
    public static async Task<long?> TotalMibAsync(CancellationToken ct = default)
    {
        if (OperatingSystem.IsWindows()) return null;
        try
        {
            if (LinuxPlatform.FindTool("nvidia-smi") is { } smi)
            {
                using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
                cts.CancelAfter(TimeSpan.FromSeconds(5));
                if (ParseNvidiaTotal(await ProcessRunner.RunAndCaptureAsync(smi, "--query-gpu=memory.total --format=csv,noheader,nounits", null, cts.Token)) is { } mib)
                    return mib;
            }
            long? largest = null;
            foreach (var file in Directory.EnumerateFiles("/sys/class/drm", "mem_info_vram_total", new EnumerationOptions { RecurseSubdirectories = true, MaxRecursionDepth = 3, IgnoreInaccessible = true }))
                if (long.TryParse(File.ReadAllText(file).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var bytes) && bytes > 0)
                    largest = Math.Max(largest ?? 0, bytes / (1024 * 1024));
            return largest;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or OperationCanceledException or System.ComponentModel.Win32Exception)
        {
            return null;
        }
    }

    /// <summary>The largest card in <c>nvidia-smi --query-gpu=memory.total --format=csv,noheader,nounits</c> (MiB, a line per card).</summary>
    public static long? ParseNvidiaTotal(string? output)
    {
        long? largest = null;
        foreach (var line in (output ?? "").Split('\n'))
            if (long.TryParse(line.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var mib) && mib > 0)
                largest = Math.Max(largest ?? 0, mib);
        return largest;
    }

    /// <summary>
    /// The note, or null: a card of <see cref="NoteAtOrBelowMib"/> or less, a picture of 2560x1440 or more, and frame
    /// generation on. The size is the launcher's own choice when it set one (<paramref name="launcherResolution"/>, as
    /// "1920x1080"), else settings.ini's resolution. Frame generation is settings.ini's.
    /// </summary>
    public static string? Note(long? cardMib, IReadOnlyDictionary<string, string>? ini, string? launcherResolution = null)
    {
        if (cardMib is not { } card || card <= 0 || card > NoteAtOrBelowMib || ini == null) return null;
        static string Value(IReadOnlyDictionary<string, string> d, string key) => d.TryGetValue(key, out var v) ? v.Trim().ToLowerInvariant() : "";
        var generation = Value(ini, "frame_generation");
        if (generation is "" or "default" or "off") return null;
        var size = Size(launcherResolution) is not null ? launcherResolution!.Trim().ToLowerInvariant() : Value(ini, "resolution");
        if (Size(size) is not { } pixels || pixels < 2560L * 1440) return null;
        var gb = (card / 1024.0).ToString("0", CultureInfo.InvariantCulture);
        return $"Graphics memory: this card has {gb} GB of its own, and {size} with frame generation {generation} can use nearly all of it in busy places. " +
            "If the game freezes or closes there, turn Frame generation off or lower the resolution in Game settings.";
    }

    private static long? Size(string? text)
    {
        var parts = (text ?? "").Trim().ToLowerInvariant().Split('x');
        return parts.Length == 2
            && long.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var w)
            && long.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var h) && w > 0 && h > 0
            ? w * h : null;
    }
}
