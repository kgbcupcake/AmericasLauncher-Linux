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
///
/// VISE's Luau loader refuses to <c>require()</c> a module through a link ("is a symbolic link or reparse point; not
/// followed"), and Wine shows a Linux link as one. So the folders VISE loads modules from (<see cref="ModuleFolders"/>)
/// are real folders here, their files hard links to the base runner's: the same files, no copy, edits shared. Their
/// dot folders (<c>.data</c>, where scripts keep their state) stay links, which VISE reads.
/// </summary>
public static class ForkRunFolder
{
    public const string ShaderFolder = "shader-replace";
    public const string LogsFolder = "logs";

    /// <summary>The folders VISE loads Luau modules from: mirrored with hard links, not linked.</summary>
    public static readonly IReadOnlySet<string> ModuleFolders = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "scripts", "LeonidaExchange" };

    /// <summary>
    /// Beside a mirrored folder (".americas-mirror-scripts"): the files the last sync linked, so a file the base runner
    /// removed is told from one made here. Never inside it: LeonidaExchange refused to load with an extra file in its folder.
    /// </summary>
    private const string MirrorList = ".americas-mirror";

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
        RemoveTree(runFolder);
    }

    /// <summary>Deletes a folder of this run folder: links are removed as links (what they lead to stays), and only real folders are entered.</summary>
    private static void RemoveTree(string dir)
    {
        foreach (var entry in new DirectoryInfo(dir).EnumerateFileSystemInfos())
        {
            if (entry.LinkTarget != null) new FileInfo(entry.FullName).Delete();
            else if (entry is DirectoryInfo) RemoveTree(entry.FullName);
            else entry.Delete();
        }
        Directory.Delete(dir);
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
            if (entry is DirectoryInfo && entry.LinkTarget == null && ModuleFolders.Contains(entry.Name))
                Mirror(entry.FullName, Path.Combine(runFolder, entry.Name), log);
            else Link(Path.Combine(runFolder, entry.Name), entry.FullName, entry is DirectoryInfo);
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

    /// <summary>
    /// Makes <paramref name="mirror"/> a real folder holding <paramref name="source"/>'s files as hard links (its dot folders
    /// as links). A file made in the mirror during a run is moved into <paramref name="source"/>, so nothing a script wrote
    /// is lost; a file the source no longer has is removed from the mirror.
    /// </summary>
    private static void Mirror(string source, string mirror, Action<string> log)
    {
        if (new FileInfo(mirror).LinkTarget != null) new FileInfo(mirror).Delete();   // a link from before mirroring
        Directory.CreateDirectory(mirror);
        var listFile = Path.Combine(Path.GetDirectoryName(mirror)!, MirrorList + "-" + Path.GetFileName(mirror));
        var oldListFile = Path.Combine(mirror, MirrorList);   // where the list was kept at first
        if (!File.Exists(listFile) && File.Exists(oldListFile)) File.Move(oldListFile, listFile);
        else if (File.Exists(oldListFile)) File.Delete(oldListFile);
        var linkedBefore = File.Exists(listFile)
            ? new HashSet<string>(File.ReadAllLines(listFile), StringComparer.Ordinal)
            : new HashSet<string>(StringComparer.Ordinal);
        var linked = new List<string>();
        MirrorFolder(source, mirror, "", linkedBefore, linked, log);
        File.WriteAllLines(listFile, linked);
    }

    private static void MirrorFolder(string source, string mirror, string relative, HashSet<string> linkedBefore,
        List<string> linked, Action<string> log)
    {
        Directory.CreateDirectory(mirror);
        var sourceNames = new HashSet<string>(StringComparer.Ordinal);
        foreach (var entry in new DirectoryInfo(source).EnumerateFileSystemInfos())
        {
            sourceNames.Add(entry.Name);
            var target = Path.Combine(mirror, entry.Name);
            var rel = relative.Length == 0 ? entry.Name : relative + "/" + entry.Name;
            if (entry is DirectoryInfo && (entry.Name.StartsWith('.') || entry.LinkTarget != null))
            {
                // State folders (.data) stay shared as links; VISE reads them.
                if (Directory.Exists(target) && new FileInfo(target).LinkTarget == null) RemoveTree(target);
                Link(target, entry.FullName, directory: true);
            }
            else if (entry is DirectoryInfo)
            {
                if (new FileInfo(target).LinkTarget != null) new FileInfo(target).Delete();
                MirrorFolder(entry.FullName, target, rel, linkedBefore, linked, log);
            }
            else
            {
                if (Path.Exists(target) || new FileInfo(target).LinkTarget != null) new FileInfo(target).Delete();
                HardLink(entry.FullName, target);
                linked.Add(rel);
            }
        }
        foreach (var entry in new DirectoryInfo(mirror).EnumerateFileSystemInfos())
        {
            if (sourceNames.Contains(entry.Name) || (relative.Length == 0 && entry.Name == MirrorList)) continue;
            var rel = relative.Length == 0 ? entry.Name : relative + "/" + entry.Name;
            if (entry.LinkTarget != null) new FileInfo(entry.FullName).Delete();
            else if (entry is DirectoryInfo dir && linkedBefore.Any(f => f.StartsWith(rel + "/", StringComparison.Ordinal))) RemoveTree(dir.FullName);
            else if (entry is FileInfo && linkedBefore.Contains(rel)) entry.Delete();   // the base runner removed it
            else
            {
                // Made here during a run (a script's new file): it belongs with the base runner's files.
                var into = Path.Combine(source, entry.Name);
                if (entry is DirectoryInfo) Directory.Move(entry.FullName, into);
                else File.Move(entry.FullName, into);
                log($"Kept {rel}, made during the last run: moved into {source}.");
                if (entry is DirectoryInfo) MirrorFolder(into, Path.Combine(mirror, entry.Name), rel, linkedBefore, linked, log);
                else { HardLink(into, Path.Combine(mirror, entry.Name)); linked.Add(rel); }
            }
        }
    }

    /// <summary>A hard link at <paramref name="link"/> to <paramref name="existing"/>: the same file under a second name.</summary>
    private static void HardLink(string existing, string link)
    {
        var ok = OperatingSystem.IsWindows() ? CreateHardLinkW(link, existing, IntPtr.Zero) : LinkUnix(existing, link) == 0;
        if (!ok) File.Copy(existing, link, overwrite: true);   // another drive: a copy still loads
    }

    [System.Runtime.InteropServices.DllImport("libc", EntryPoint = "link", SetLastError = true)]
    private static extern int LinkUnix(string oldPath, string newPath);

    [System.Runtime.InteropServices.DllImport("kernel32", CharSet = System.Runtime.InteropServices.CharSet.Unicode, SetLastError = true)]
    private static extern bool CreateHardLinkW(string newFileName, string existingFileName, IntPtr securityAttributes);

    private static void Unlink(string path)
    {
        var info = new FileInfo(path);
        if (info.LinkTarget != null) info.Delete();
    }
}
