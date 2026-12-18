// SPDX-License-Identifier: GPL-2.0-only
using System.Reflection.PortableExecutable;
using System.Text;

namespace AmericasLauncher.Services;

/// <summary>Which loader an .asi was built for, read from the file itself.</summary>
public enum AsiLoaderKind
{
    /// <summary>Neither: a standalone .asi (vi_radio.asi, LeonidaNativeMap.asi) that any .asi loader can start.</summary>
    Standalone,
    /// <summary>A VISE plugin: it exports vise_plugin_init (ExtendedShops, Leonida Exchange, Show Me The Logos). VISE loads it from plugins.</summary>
    Vise,
    /// <summary>A ViceHook script: it imports ViceHook.dll (Riptide, ViceNativeELS). ViceHook loads it from mods.</summary>
    ViceHook,
}

/// <summary>
/// Tells a VISE plugin from a ViceHook script by its export and import tables (headers only: the code is never
/// loaded). A runner can have both loaders (VODKA with VISE beside vodka.exe and ViceHook in mods), and a lone .asi in a
/// mod's release does not say which folder it belongs in; the file does.
/// </summary>
public static class AsiLoader
{
    public static AsiLoaderKind Detect(Stream asi)
    {
        try
        {
            asi.Position = 0;
            using var pe = new PEReader(asi, PEStreamOptions.LeaveOpen | PEStreamOptions.PrefetchEntireImage);
            var headers = pe.PEHeaders;
            if (headers.PEHeader == null) return AsiLoaderKind.Standalone;
            var image = pe.GetEntireImage().GetContent();
            if (Exports(image, headers).Any(n => n.StartsWith("vise_plugin_", StringComparison.Ordinal))) return AsiLoaderKind.Vise;
            if (Imports(image, headers).Any(n => n.Equals("ViceHook.dll", StringComparison.OrdinalIgnoreCase))) return AsiLoaderKind.ViceHook;
            return AsiLoaderKind.Standalone;
        }
        catch (Exception e) when (e is BadImageFormatException or ArgumentOutOfRangeException or InvalidOperationException) { return AsiLoaderKind.Standalone; }
        finally { asi.Position = 0; }
    }

    private static IEnumerable<string> Exports(System.Collections.Immutable.ImmutableArray<byte> image, PEHeaders headers)
    {
        var dir = headers.PEHeader!.ExportTableDirectory;
        if (dir.RelativeVirtualAddress == 0 || Offset(headers, dir.RelativeVirtualAddress) is not { } at) yield break;
        var count = Math.Min(U32(image, at + 24), 65536u);   // NumberOfNames
        if (Offset(headers, (int)U32(image, at + 32)) is not { } names) yield break;   // AddressOfNames
        for (var i = 0; i < count; i++)
            if (Offset(headers, (int)U32(image, names + i * 4)) is { } name) yield return Text(image, name);
    }

    private static IEnumerable<string> Imports(System.Collections.Immutable.ImmutableArray<byte> image, PEHeaders headers)
    {
        var dir = headers.PEHeader!.ImportTableDirectory;
        if (dir.RelativeVirtualAddress == 0 || Offset(headers, dir.RelativeVirtualAddress) is not { } at) yield break;
        // IMAGE_IMPORT_DESCRIPTOR: 20 bytes each, the name's RVA at 12, ended by an all-zero one.
        for (var i = 0; i < 1024 && at + i * 20 + 20 <= image.Length; i++)
        {
            var nameRva = U32(image, at + i * 20 + 12);
            if (nameRva == 0) yield break;
            if (Offset(headers, (int)nameRva) is { } name) yield return Text(image, name);
        }
    }

    private static int? Offset(PEHeaders headers, int rva)
    {
        foreach (var s in headers.SectionHeaders)
            if (rva >= s.VirtualAddress && rva < s.VirtualAddress + Math.Max(s.VirtualSize, s.SizeOfRawData))
            {
                var offset = rva - s.VirtualAddress + s.PointerToRawData;
                return offset >= 0 && offset < s.PointerToRawData + s.SizeOfRawData ? offset : null;
            }
        return null;
    }

    private static uint U32(System.Collections.Immutable.ImmutableArray<byte> image, int at) =>
        at < 0 || at + 4 > image.Length ? 0 : (uint)(image[at] | image[at + 1] << 8 | image[at + 2] << 16 | image[at + 3] << 24);

    private static string Text(System.Collections.Immutable.ImmutableArray<byte> image, int at)
    {
        var end = at;
        while (end < image.Length && end - at < 256 && image[end] != 0) end++;
        return Encoding.ASCII.GetString(image.AsSpan()[at..end]);
    }
}
