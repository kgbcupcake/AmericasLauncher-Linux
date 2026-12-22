// SPDX-License-Identifier: GPL-2.0-only
using System.IO;

namespace AmericasLauncher.Services;

/// <summary>
/// The folder a custom runner based on VODKA (or Vodka-RDNA) runs from. Windows loads some mods only from beside the exe:
/// VISE's loader (xinput1_4.dll) and vise_core.dll, which then load the plugins folder, SDL3.dll and other loose files.
/// A fork's exe sits in its build folder, where none of them are. So the fork runs from a folder that looks like its base
/// runner's: its own exe (copied from the build) and replacement shaders, and a link to every other file and folder of
/// the base runner's folder. Saves, mods, plugins, upscalers and settings are the base runner's, and whatever the game
/// or a mod writes through a link lands in the base runner's folder.
/// </summary>
public static class ForkRunFolder
{
    public const string ShaderFolder = "shader-replace";
    public const string LogsFolder = "logs";

    /// <summary>The name of a custom runner's run folder ("CNF-" + its id), beside its base runner's folder.</summary>
    public static string FolderName(string runnerId) => "CNF-" + runnerId;

    /// <summary>A custom runner's run folder: not an install of its own (its exe is a copy), so install searches skip it.</summary>
    public static bool IsRunFolder(string name) => name.StartsWith("CNF-custom-", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Removes a run folder: its links first (never what they lead to: the base runner's files stay), then the copied exe
    /// and its logs.
    /// </summary>
    public static void Remove(string runFolder)
    {
        if (!Directory.Exists(runFolder)) return;
        foreach (var entry in new DirectoryInfo(runFolder).EnumerateFileSystemInfos())
            if (entry.LinkTarget != null) new FileInfo(entry.FullName).Delete();
        Directory.Delete(runFolder, recursive: true);
    }

    /// <summary>
    /// Makes <paramref name="runFolder"/> look like <paramref name="baseFolder"/> with <paramref name="builtExe"/> as its exe,
    /// and returns the exe to start. <paramref name="shaderFolder"/>: the build's replacement shaders (null when it has none).
    /// Entries of the run folder that are not links (logs, or a file a tool made there) are left as they are.
    /// </summary>
    public static string Sync(string baseFolder, string runFolder, string builtExe, string? shaderFolder, Action<string> log)
    {
        if (!Directory.Exists(baseFolder)) throw new DirectoryNotFoundException("The base runner is not installed: " + baseFolder);
        if (!File.Exists(builtExe)) throw new FileNotFoundException("The runner is not built yet.", builtExe);
        Directory.CreateDirectory(runFolder);
        Directory.CreateDirectory(Path.Combine(runFolder, LogsFolder));

        var exeName = Path.GetFileName(builtExe);
        var own = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            exeName, Path.ChangeExtension(exeName, ".pdb"), ShaderFolder, LogsFolder,
        };

        // The exe is copied, not linked: Windows then sees it in this folder, and finds what is beside it here.
        var exe = Path.Combine(runFolder, exeName);
        var built = new FileInfo(builtExe);
        var current = new FileInfo(exe);
        if (current.LinkTarget != null) current.Delete();
        if (!current.Exists || current.Length != built.Length || current.LastWriteTimeUtc != built.LastWriteTimeUtc)
        {
            File.Copy(builtExe, exe, overwrite: true);
            File.SetLastWriteTimeUtc(exe, built.LastWriteTimeUtc);
            log($"{exeName} copied from the build into {runFolder}.");
        }

        if (shaderFolder != null && Directory.Exists(shaderFolder)) Link(Path.Combine(runFolder, ShaderFolder), shaderFolder, directory: true);
        else Unlink(Path.Combine(runFolder, ShaderFolder));

        foreach (var entry in new DirectoryInfo(baseFolder).EnumerateFileSystemInfos())
        {
            if (own.Contains(entry.Name)) continue;
            Link(Path.Combine(runFolder, entry.Name), entry.FullName, entry is DirectoryInfo);
        }

        // A link to something the base runner no longer has (a mod that was deleted) goes too.
        foreach (var entry in new DirectoryInfo(runFolder).EnumerateFileSystemInfos())
            if (entry.LinkTarget != null && !own.Contains(entry.Name) && !Path.Exists(Path.Combine(baseFolder, entry.Name)))
                entry.Delete();
        return exe;
    }

    /// <summary>A link at <paramref name="path"/> to <paramref name="target"/>; a link elsewhere is replaced, a real entry kept.</summary>
    private static void Link(string path, string target, bool directory)
    {
        var existing = new FileInfo(path);   // a link to a folder is read and removed as itself, like one to a file
        if (existing.LinkTarget is { } linked)
        {
            if (string.Equals(linked, target, StringComparison.Ordinal)) return;
            existing.Delete();
        }
        else if (Path.Exists(path)) return;   // a real file or folder made here: not ours to replace
        if (directory) Directory.CreateSymbolicLink(path, target);
        else File.CreateSymbolicLink(path, target);
    }

    private static void Unlink(string path)
    {
        var info = new FileInfo(path);
        if (info.LinkTarget != null) info.Delete();
    }
}
