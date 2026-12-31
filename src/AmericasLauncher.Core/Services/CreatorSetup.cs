// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.IO.Compression;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>
/// A mod's own installer, run by the launcher in the player's Wine prefix (Linux) when the mod cannot be installed as
/// files. The whole release is unpacked into a folder of its own that is kept, as such installers expect: they are run
/// from beside their data, outside the mods folder, and their uninstaller stays there.
/// </summary>
internal static class CreatorSetup
{
    // InvalidDataException is sealed, and callers catch exactly it: the two cases are marked on its Data.
    private const string ManualKey = "al-manual-setup";
    private const string InstallerKey = "al-creator-installer";

    /// <summary>"This package needs a custom setup": a file of a mod package that the launcher cannot place itself.</summary>
    internal static InvalidDataException Manual(string message)
    {
        var error = new InvalidDataException(message);
        error.Data[ManualKey] = true;
        return error;
    }

    internal static bool IsManual(Exception error) => error.Data[ManualKey] is true;

    /// <summary>
    /// A mod that comes with its creator's installer and with files only that installer knows what to do with (Real Car
    /// Logos: logos-installer.exe builds its patches from the player's own game files). The launcher can run that
    /// installer for the player; it cannot place the files itself. <paramref name="installer"/>: its path in the package.
    /// </summary>
    internal static InvalidDataException NeedsInstaller(string installer)
    {
        var error = new InvalidDataException(string.Format(
            Localizer.T("This mod comes with its own installer ({0}). It has to run to install the mod: the launcher can only place ready-made mod files."),
            Path.GetFileName(installer)));
        error.Data[InstallerKey] = installer;
        return error;
    }

    /// <summary>The creator's installer an error names (<see cref="NeedsInstaller"/>), or null.</summary>
    internal static string? InstallerOf(Exception error) => error.Data[InstallerKey] as string;

    private static readonly Regex SetupName = new(@"(?:^|[-_. ])(setup|install|installer|patcher)(?:[-_. ]|$)",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    /// <summary>The most files and bytes a release may unpack to (Real Car Logos 2.3: 7 files, 437 MB).</summary>
    internal const int MaxFiles = 20_000;
    internal const long MaxBytes = 4L * 1024 * 1024 * 1024;

    /// <summary>
    /// The creator's installer in a package: a Windows program at the top, or in the one folder that wraps the release.
    /// When there are several, the one named like an installer (logos-installer.exe, Setup.exe), and none when that is
    /// not one program. An uninstaller is never it.
    /// </summary>
    internal static string? Installer(IEnumerable<string> paths)
    {
        var programs = paths.Select(p => p.Replace('\\', '/'))
            .Where(p => p.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) && p.Count(c => c == '/') <= 1
                        && !Path.GetFileName(p).StartsWith("unins", StringComparison.OrdinalIgnoreCase))
            .ToList();
        if (programs.Count == 1) return programs[0];
        var named = programs.Where(p => SetupName.IsMatch(Path.GetFileNameWithoutExtension(p))).ToList();
        return named.Count == 1 ? named[0] : null;
    }

    /// <summary>
    /// Unpacks the whole release into <paramref name="folder"/> (replacing an earlier copy of the same release there) and
    /// returns the installer's full path in it. Names that could leave the folder, links and too much data are refused.
    /// </summary>
    internal static string Unpack(Stream zipFile, string installer, string folder, CancellationToken token)
    {
        using var zip = new ZipArchive(zipFile, ZipArchiveMode.Read, leaveOpen: true);
        if (zip.Entries.Count > MaxFiles) throw new InvalidDataException("Too many files in the mod's release.");
        var root = Path.GetFullPath(folder);
        if (Directory.Exists(root)) Directory.Delete(root, recursive: true);
        Directory.CreateDirectory(root);
        var buffer = new byte[81920];
        long total = 0;
        foreach (var entry in zip.Entries)
        {
            token.ThrowIfCancellationRequested();
            var name = entry.FullName.Replace('\\', '/');
            if (name.EndsWith('/')) continue;
            if (name.StartsWith('/') || name.Split('/').Any(p => p.Length == 0 || p is "." or ".." || p.Contains(':')))
                throw new InvalidDataException("The mod's release contains an unsafe file name.\n" + name);
            int type = (entry.ExternalAttributes >> 16) & 0xf000;
            if ((entry.ExternalAttributes & (int)FileAttributes.ReparsePoint) != 0 || type is not (0 or 0x8000))
                throw new InvalidDataException("The mod's release contains a link or special file.\n" + name);
            if (entry.Length > MaxBytes - total) throw new InvalidDataException("The mod's release is too large.");
            total += entry.Length;
            var target = Path.GetFullPath(Path.Combine(root, name));
            if (!target.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.Ordinal))
                throw new InvalidDataException("The mod's release contains an unsafe file name.\n" + name);
            VerifiedZip.Extract(entry, target, buffer);
        }
        var exe = Path.GetFullPath(Path.Combine(root, installer.Replace('\\', '/')));
        if (!exe.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.Ordinal) || !File.Exists(exe))
            throw new InvalidDataException("The mod's installer is missing from its release.");
        return exe;
    }

    /// <summary>The folder a release is unpacked into: one per release file, kept under the launcher's data.</summary>
    internal static string FolderFor(string assetName)
    {
        var stem = Path.GetFileNameWithoutExtension(assetName);
        var safe = new string(stem.Select(c => char.IsLetterOrDigit(c) || c is '-' or '_' or '.' ? c : '_').ToArray()).Trim('.');
        return Path.Combine(Paths.Root, "mod-setups", safe.Length == 0 ? "mod" : safe);
    }
}
