// SPDX-License-Identifier: GPL-2.0-only
using System.Text;

namespace AmericasLauncher.Services;

/// <summary>
/// Settings > ReShade: turns a ReShade the player put next to the game on and off. ReShade loads as a proxy DLL
/// (dxgi.dll, d3d9.dll ...), so turning it off renames that DLL to "NAME.dll.reshade-off" and turning it on renames it
/// back. Only a DLL that is ReShade is touched: other mods that use the same names (Menyoo's dxgi.dll ...) are left alone.
/// </summary>
public static class ReShadeService
{
    public const string OffSuffix = ".reshade-off";

    private static readonly string[] ProxyNames =
        ["dxgi.dll", "d3d9.dll", "d3d10.dll", "d3d11.dll", "d3d12.dll", "opengl32.dll", "dinput8.dll"];

    private static readonly byte[] AsciiMark = Encoding.ASCII.GetBytes("ReShade");
    private static readonly byte[] Utf16Mark = Encoding.Unicode.GetBytes("ReShade");

    /// <summary>Renames ReShade's DLLs in each folder so ReShade is on or off. Returns one line per file it changed or skipped.</summary>
    public static List<string> Apply(IEnumerable<string> folders, bool enabled)
    {
        var report = new List<string>();
        foreach (var folder in folders.Where(Directory.Exists).Select(Path.GetFullPath).Distinct(StringComparer.Ordinal))
        {
            foreach (var name in ProxyNames)
            {
                var live = Path.Combine(folder, name);
                var off = live + OffSuffix;
                try
                {
                    if (enabled)
                    {
                        if (!File.Exists(off)) continue;
                        if (File.Exists(live))
                        {
                            report.Add($"ReShade: left {off} off, another {name} is already there.");
                            continue;
                        }
                        File.Move(off, live);
                        report.Add($"ReShade on: {live}");
                    }
                    else
                    {
                        if (!File.Exists(live) || !IsReShade(live)) continue;
                        if (File.Exists(off)) File.Delete(off);   // an older copy that was turned off before
                        File.Move(live, off);
                        report.Add($"ReShade off: {live}");
                    }
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    report.Add($"ReShade: could not rename {live}: {ex.Message}");
                }
            }
        }
        return report;
    }

    /// <summary>Where ReShade is found: the DLL's path (live or turned off) and whether it is on. Null when none is there.</summary>
    public static (string Path, bool On)? Find(IEnumerable<string> folders)
    {
        foreach (var folder in folders.Where(Directory.Exists).Select(Path.GetFullPath).Distinct(StringComparer.Ordinal))
        foreach (var name in ProxyNames)
        {
            var live = Path.Combine(folder, name);
            if (File.Exists(live) && IsReShade(live)) return (live, true);
            if (File.Exists(live + OffSuffix) && IsReShade(live + OffSuffix)) return (live + OffSuffix, false);
        }
        return null;
    }

    /// <summary>
    /// Puts ReShade into <paramref name="gameDir"/> as dxgi.dll (DirectX 12, which the game uses), or as
    /// dxgi.dll.reshade-off when the switch is off. <paramref name="source"/> is ReShade's setup exe (the DLL is taken
    /// from the zip inside it) or ReShade64.dll itself. Throws with a message for the player when it cannot.
    /// </summary>
    public static string Install(string source, string gameDir, bool enabled)
    {
        if (!Directory.Exists(gameDir)) throw new InvalidOperationException("The game folder was not found. Choose it in Settings > Game Paths first.");

        byte[] dll = source.EndsWith(".dll", StringComparison.OrdinalIgnoreCase)
            ? File.ReadAllBytes(source)
            : ExtractFromSetup(File.ReadAllBytes(source));
        if (dll.AsSpan().IndexOf(Utf16Mark) < 0 && dll.AsSpan().IndexOf(AsciiMark) < 0)
            throw new InvalidOperationException("That file is not ReShade. Choose ReShade's setup exe from reshade.me or ReShade64.dll.");

        var live = Path.Combine(gameDir, "dxgi.dll");
        var off = live + OffSuffix;
        if (File.Exists(live) && !IsReShade(live))
            throw new InvalidOperationException($"Another mod's dxgi.dll is already in the game folder ({live}). Remove it first; ReShade would replace it.");

        // One copy only: the old one goes, whether it was on or off.
        if (File.Exists(live)) File.Delete(live);
        if (File.Exists(off)) File.Delete(off);
        var target = enabled ? live : off;
        File.WriteAllBytes(target, dll);
        return target;
    }

    /// <summary>ReShade's setup exe ends with a zip that holds ReShade64.dll; the zip starts after the exe's own code.</summary>
    private static byte[] ExtractFromSetup(byte[] setup)
    {
        ReadOnlySpan<byte> localHeader = [0x50, 0x4B, 0x03, 0x04];
        for (var at = setup.AsSpan().IndexOf(localHeader); at >= 0;)
        {
            try
            {
                using var zip = new System.IO.Compression.ZipArchive(new MemoryStream(setup, at, setup.Length - at, writable: false));
                var entry = zip.Entries.FirstOrDefault(e => e.Name.Equals("ReShade64.dll", StringComparison.OrdinalIgnoreCase));
                if (entry != null)
                {
                    using var input = entry.Open();
                    using var output = new MemoryStream();
                    input.CopyTo(output);
                    return output.ToArray();
                }
            }
            catch (Exception ex) when (ex is InvalidDataException or IOException or ArgumentException or NotSupportedException)
            {
                // Not the zip's start: look for the next header.
            }
            var next = setup.AsSpan(at + 1).IndexOf(localHeader);
            at = next < 0 ? -1 : at + 1 + next;
        }
        throw new InvalidOperationException("ReShade64.dll was not found in that file. Choose ReShade's setup exe from reshade.me or ReShade64.dll.");
    }

    /// <summary>True when the DLL carries ReShade's name (its version resource and strings do).</summary>
    public static bool IsReShade(string path)
    {
        try
        {
            var bytes = File.ReadAllBytes(path);
            return bytes.AsSpan().IndexOf(Utf16Mark) >= 0 || bytes.AsSpan().IndexOf(AsciiMark) >= 0;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }
}
