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
