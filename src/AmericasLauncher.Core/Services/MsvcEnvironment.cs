// SPDX-License-Identifier: GPL-2.0-only
using System.IO;

namespace AmericasLauncher.Services;

/// <summary>Fallback for a missing or incomplete vcvars64 environment. Never change the user's PATH.</summary>
internal sealed record MsvcEnvironment(string Bin, string Lib, string Include)
{
    // A newer but partially installed SDK is not usable. Keep headers and libraries on the same version.
    private static IEnumerable<string> Versions(string parent) =>
        Directory.Exists(parent)
            ? Directory.EnumerateDirectories(parent)
                .Where(d => Version.TryParse(Path.GetFileName(d), out _))
                .OrderByDescending(d => Version.Parse(Path.GetFileName(d)))
            : [];

    private static bool HasTools(string dir)
    {
        var bin = Path.Combine(dir, "bin", "Hostx64", "x64");
        return File.Exists(Path.Combine(bin, "cl.exe")) && File.Exists(Path.Combine(bin, "link.exe"))
            && File.Exists(Path.Combine(dir, "lib", "x64", "msvcrt.lib"))
            && File.Exists(Path.Combine(dir, "include", "vcruntime.h"));
    }

    public static MsvcEnvironment? Find(string kits, IEnumerable<string> installations, string? selectedToolset = null)
    {
        var msvc = selectedToolset ?? installations.SelectMany(root => Versions(Path.Combine(root, "VC", "Tools", "MSVC")))
            .FirstOrDefault(HasTools);
        if (msvc == null || !HasTools(msvc)) return null;
        foreach (var sdk in Versions(Path.Combine(kits, "Lib")))
        {
            var headers = Path.Combine(kits, "Include", Path.GetFileName(sdk));
            var ucrt = Path.Combine(sdk, "ucrt", "x64");
            var um = Path.Combine(sdk, "um", "x64");
            if (!File.Exists(Path.Combine(um, "kernel32.lib")) || !File.Exists(Path.Combine(ucrt, "ucrt.lib"))
                || !File.Exists(Path.Combine(headers, "ucrt", "stdio.h"))
                || !File.Exists(Path.Combine(headers, "um", "Windows.h"))
                || !File.Exists(Path.Combine(headers, "shared", "sdkddkver.h"))) continue;
            return new MsvcEnvironment(Path.Combine(msvc, "bin", "Hostx64", "x64"),
                string.Join(';', Path.Combine(msvc, "lib", "x64"), ucrt, um),
                string.Join(';', Path.Combine(msvc, "include"), Path.Combine(headers, "ucrt"),
                    Path.Combine(headers, "um"), Path.Combine(headers, "shared"), Path.Combine(headers, "winrt")));
        }
        return null;
    }

}
