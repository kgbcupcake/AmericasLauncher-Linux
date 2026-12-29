// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.IO.Compression;
using System.Security.Cryptography;
using AmericasLauncher.Platform;

namespace AmericasLauncher.Services;

/// <summary>Runs the creator's complete, SHA-256-verified Vice Living release installer, including phone apps.</summary>
internal static class ViceLivingSetup
{
    internal static bool IsMod(PortwatchMod mod) => mod.Id.Equals("vice-living", StringComparison.OrdinalIgnoreCase)
        && mod.Repo.Equals("pictoe/vice-living", StringComparison.OrdinalIgnoreCase);

    internal static bool IsPackage(string? asset) => asset?.Equals("ViceLiving.zip", StringComparison.OrdinalIgnoreCase) == true;

    internal static async Task<(List<PortwatchInstalledFile> Files, List<string> Folders)> InstallAsync(
        Stream download, PortwatchRunner runner, Action<string> log, CancellationToken token)
    {
        if (!runner.Installed) throw new IOException("The selected runner is no longer installed.");
        var root = Path.GetDirectoryName(runner.Exe)!;
        // Since v1.16 the phone apps are Vice Living's own, run by VISE: phone-kit is no longer needed.
        if (!File.Exists(Path.Combine(root, "vise_core.dll")))
            throw new InvalidDataException("Install VISE for this runner before installing Vice Living's phone apps.");
        var work = Directory.CreateTempSubdirectory("al-vice-living-").FullName;
        try
        {
            var source = await Task.Run(() => Extract(download, work, token), token);
            var psi = StartInfo(work, root);
            var output = new List<string>();
            int code = await ProcessRunner.RunInteractiveAsync(psi, line =>
            {
                lock (output) output.Add(line);
                log(line);
            }, _ => { }, token, new Dictionary<string, string?> { ["VL_NO_PAUSE"] = "1" }, closeInput: true);
            if (code != 0)
                throw new IOException("Vice Living's installer stopped (exit " + code + "): " + string.Join(" ", output.TakeLast(3)));
            if (!File.Exists(Path.Combine(root, "scripts", "vice_living_phone.luau"))
                || !File.Exists(Path.Combine(root, "plugins", "ViceLivingLink.asi")))
                throw new IOException("Vice Living's installer did not install its phone apps."
                    + (output.Count == 0 ? " PowerShell printed nothing, so the installer did not run." : " " + string.Join(" ", output.TakeLast(3))));
            return await Task.Run(() => InstalledFiles(source, root, token), token);
        }
        finally
        {
            try { Directory.Delete(work, recursive: true); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* temporary files */ }
        }
    }

    /// <summary>
    /// The most files and bytes a Vice Living release may unpack to: a guard against a broken or hostile zip, well above
    /// the real ones (v1.25: 18,300 files, 334 MB; it grows with each release, 16,384 files were too few).
    /// </summary>
    internal const int MaxEntries = 65536;
    internal const long MaxUnpackedBytes = 2L * 1024 * 1024 * 1024;

    internal static List<string> Extract(Stream download, string work, CancellationToken token)
    {
        using var zip = new ZipArchive(download, ZipArchiveMode.Read, leaveOpen: true);
        if (zip.Entries.Count > MaxEntries) throw new InvalidDataException("Too many files in Vice Living's release.");
        var names = new List<string>();
        long total = 0;
        var buffer = new byte[81920];
        foreach (var entry in zip.Entries)
        {
            token.ThrowIfCancellationRequested();
            var name = entry.FullName.Replace('\\', '/');
            if (name.EndsWith('/')) continue;
            var parts = name.Split('/');
            if (parts.Any(p => p.Length == 0 || p is "." or ".." || p.Contains(':')) ||
                !(name == "install.ps1" || name.StartsWith("mods/", StringComparison.Ordinal)
                    || name.StartsWith("plugins/", StringComparison.Ordinal)
                    || name.StartsWith("scripts/", StringComparison.Ordinal)
                    || name.StartsWith("link/", StringComparison.Ordinal))) continue;
            int type = (entry.ExternalAttributes >> 16) & 0xf000;
            if ((entry.ExternalAttributes & (int)FileAttributes.ReparsePoint) != 0 || type is not (0 or 0x8000))
                throw new InvalidDataException("Vice Living's release contains a link or special file.");
            if (entry.Length > MaxUnpackedBytes - total) throw new InvalidDataException("Vice Living's release is too large after extraction.");
            total += entry.Length;
            var destination = Path.GetFullPath(Path.Combine(work, name));
            if (!destination.StartsWith(work + Path.DirectorySeparatorChar, StringComparison.Ordinal))
                throw new InvalidDataException("Invalid path in Vice Living's release.");
            VerifiedZip.Extract(entry, destination, buffer);
            names.Add(name);
        }
        if (!names.Contains("install.ps1") || !names.Contains("mods/ViceLiving.asi")
            || !names.Contains("scripts/vice_living_phone.luau") || !names.Contains("plugins/ViceLivingLink.asi"))
            throw new InvalidDataException("Vice Living's release is missing its installer or phone apps.");
        return names;
    }

    private static ProcessStartInfo StartInfo(string work, string runner)
    {
        var script = Path.Combine(work, "install.ps1");
        if (OperatingSystem.IsWindows())
        {
            var psi = new ProcessStartInfo("powershell.exe") { WorkingDirectory = work, UseShellExecute = false };
            foreach (var arg in new[] { "-NoProfile", "-NonInteractive", "-ExecutionPolicy", "Bypass", "-File", script, "-Runner", runner })
                psi.ArgumentList.Add(arg);
            return psi;
        }
        if (Platforms.Current is not LinuxPlatform linux || !WinePowerShell.Ready(linux.Prefix))
            throw new InvalidOperationException("Vice Living's phone installer needs PowerShell in the Wine prefix. Install it in Settings, then retry.");
        static string Q(string value) => "\"" + value.Replace("\"", "\\\"") + "\"";
        // Through the launcher's powershell.exe, not pwsh.exe itself: under Proton pwsh has no Windows console, its
        // console host stops at its start with exit 0 and install.ps1 never runs. The shim gives it a hidden one.
        var shell = Platforms.Current.ToRunnerPath(WinePowerShell.ShimPath(linux.Prefix));
        var args = "-NoProfile -NonInteractive -ExecutionPolicy Bypass -File "
            + Q(Platforms.Current.ToRunnerPath(script)) + " -Runner " + Q(Platforms.Current.ToRunnerPath(runner));
        return Platforms.Current.ExeStartInfo(shell, args, work);
    }

    private static (List<PortwatchInstalledFile>, List<string>) InstalledFiles(List<string> names, string root, CancellationToken token)
    {
        var into = File.Exists(Path.Combine(root, "mods", "ViceLiving.asi")) ? "mods" : "plugins";
        var paths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var name in names)
        {
            if (name == "mods/ViceLiving.asi" || name.StartsWith("mods/ViceLiving/", StringComparison.Ordinal))
                paths.Add(Path.Combine(root, into, name[5..]));
            else if (name is "plugins/ViceLivingLink.asi" or "scripts/vice_living_phone.luau")
                paths.Add(Path.Combine(root, name));
        }
        var files = new List<PortwatchInstalledFile>();
        foreach (var path in paths)
        {
            token.ThrowIfCancellationRequested();
            if (!File.Exists(path)) continue;
            using var stream = File.OpenRead(path);
            files.Add(new(path, Convert.ToHexString(SHA256.HashData(stream))));
        }
        var folders = files.Select(f => Path.GetDirectoryName(f.Path)!).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        return (files, folders);
    }
}
