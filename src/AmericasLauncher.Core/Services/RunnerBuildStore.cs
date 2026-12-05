// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Security.Cryptography;
using System.Text.Json;

namespace AmericasLauncher.Services;

/// <summary>One kept build of a runner's exe (a release, or a file the user built).</summary>
public sealed class RunnerBuild
{
    public string Name { get; set; } = "";
    /// <summary>SHA-256 of the exe, lower-case hex: what tells one build from another.</summary>
    public string Sha256 { get; set; } = "";
    public long Size { get; set; }
    /// <summary>"release" (downloaded), "file" (added by the user) or "found" (was in the game folder).</summary>
    public string Source { get; set; } = "file";
    /// <summary>The release tag of a downloaded build ("" for the others): what "Check for updates" compares.</summary>
    public string Tag { get; set; } = "";
    public DateTime AddedUtc { get; set; }
    /// <summary>When a shader preload last finished with this build; null: never on this PC.</summary>
    public DateTime? PreloadedUtc { get; set; }
    public DateTime? LastRunUtc { get; set; }
    public int LastRunMinutes { get; set; }
}

/// <summary>
/// The builds of one runner exe (darner.exe), each kept as a file in the launcher's data folder, so that a new build
/// never replaces the only copy of the one that worked. "Use" copies a build over the exe in the game folder; the
/// build that was in use before is remembered for "Roll back". Each build also remembers whether its shaders were
/// preloaded: a build that was not needs a preload of several minutes before it plays smoothly.
/// </summary>
public sealed class RunnerBuildStore
{
    private sealed class Index
    {
        public List<RunnerBuild> Builds { get; set; } = new();
        public string PreviousSha256 { get; set; } = "";
        /// <summary>Builds the user deleted: a file found in the game folder that is one of them is not kept again.</summary>
        public List<string> DeletedSha256 { get; set; } = new();
        /// <summary>The build a background preload took out of the game folder and has not put back yet ("": none).</summary>
        public string PutBackSha256 { get; set; } = "";
    }

    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    private readonly string _dir;
    private Index _index;
    // The exe in the game folder is hashed once for each (size, time) it has.
    private (string Path, long Size, DateTime Time, string Sha) _hashed;

    public RunnerBuildStore(string dir)
    {
        _dir = dir;
        _index = Load();
    }

    private string IndexFile => Path.Combine(_dir, "builds.json");

    public IReadOnlyList<RunnerBuild> Builds => _index.Builds;

    public string FileOf(RunnerBuild build) => Path.Combine(_dir, build.Sha256[..16] + ".exe");

    private Index Load()
    {
        try
        {
            if (File.Exists(IndexFile))
            {
                var index = JsonSerializer.Deserialize<Index>(File.ReadAllText(IndexFile)) ?? new Index();
                index.Builds.RemoveAll(b => b.Sha256.Length < 16 || !File.Exists(Path.Combine(_dir, b.Sha256[..16] + ".exe")));
                return index;
            }
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException) { /* start with an empty list */ }
        return new Index();
    }

    private void Save()
    {
        Directory.CreateDirectory(_dir);
        var temp = IndexFile + ".part";
        File.WriteAllText(temp, JsonSerializer.Serialize(_index, Options));
        File.Move(temp, IndexFile, overwrite: true);
    }

    public static string HashFile(string path)
    {
        using var stream = File.OpenRead(path);
        return Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();
    }

    private string HashOfExe(string exe)
    {
        var info = new FileInfo(exe);
        if (_hashed.Path == exe && _hashed.Size == info.Length && _hashed.Time == info.LastWriteTimeUtc) return _hashed.Sha;
        var sha = HashFile(exe);
        _hashed = (exe, info.Length, info.LastWriteTimeUtc, sha);
        return sha;
    }

    public RunnerBuild? Find(string sha256) => _index.Builds.FirstOrDefault(b => b.Sha256 == sha256);

    /// <summary>The kept build that <paramref name="exe"/> is, or null (no exe, or one that is not kept yet).</summary>
    public RunnerBuild? ActiveFor(string exe)
    {
        try { return File.Exists(exe) ? Find(HashOfExe(exe)) : null; }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return null; }
    }

    /// <summary>The build that was in use before the last "Use", when it is still kept.</summary>
    public RunnerBuild? Previous => Find(_index.PreviousSha256);

    /// <summary>
    /// Keeps a copy of <paramref name="file"/> as a build. The same file twice is one build: the kept one is
    /// returned (a "release" name replaces a name the launcher made up for a found file).
    /// </summary>
    public RunnerBuild Add(string file, string name, string source, string tag = "")
    {
        var sha = HashFile(file);
        _index.DeletedSha256.Remove(sha);
        if (Find(sha) is { } known)
        {
            if (known.Source == "found" && source != "found")
            {
                known.Name = UniqueName(name, known);
                known.Source = source;
                known.Tag = tag;
                Save();
            }
            return known;
        }
        Directory.CreateDirectory(_dir);
        var build = new RunnerBuild
        {
            Name = UniqueName(name, null), Sha256 = sha, Size = new FileInfo(file).Length, Source = source, Tag = tag, AddedUtc = DateTime.UtcNow
        };
        CopyWhole(file, FileOf(build));
        _index.Builds.Add(build);
        Save();
        return build;
    }

    /// <summary>
    /// Keeps a file that lies in the game folder next to the exe (darner-NAME.exe) as a build, unless the user
    /// deleted that build before. Null when it was deleted before; the kept build when it is one already.
    /// </summary>
    public RunnerBuild? AddFromFolder(string file, string name)
    {
        var sha = HashFile(file);
        if (Find(sha) is { } known)
        {
            // The exe in use was kept under a made-up name before its named copy was seen.
            if (known.Source == "found") { known.Name = UniqueName(name, known); known.Source = "file"; Save(); }
            return known;
        }
        return _index.DeletedSha256.Contains(sha) ? null : Add(file, name, "file");
    }

    private string UniqueName(string name, RunnerBuild? except)
    {
        name = name.Trim();
        if (name.Length == 0) name = "build";
        var candidate = name;
        for (var n = 2; _index.Builds.Any(b => b != except && string.Equals(b.Name, candidate, StringComparison.OrdinalIgnoreCase)); n++)
            candidate = $"{name} ({n})";
        return candidate;
    }

    /// <summary>
    /// Puts <paramref name="build"/> in place as <paramref name="exe"/>. The exe that is there is kept first when it
    /// is not a kept build yet (under <paramref name="nameForUnkept"/>), and remembered for "Roll back".
    /// </summary>
    public void Activate(RunnerBuild build, string exe, string nameForUnkept)
    {
        if (File.Exists(exe))
        {
            var current = ActiveFor(exe) ?? Add(exe, nameForUnkept, "found");
            if (current.Sha256 == build.Sha256) return;
            _index.PreviousSha256 = current.Sha256;
        }
        CopyWhole(FileOf(build), exe);
        Save();
    }

    /// <summary>
    /// Puts <paramref name="build"/> in place as <paramref name="exe"/> for a moment (a background preload, which
    /// has to run from the exe's own place): "Roll back" still goes where it went before.
    /// </summary>
    /// <remarks>
    /// <paramref name="putBack"/> (the build that was in use) is written down first and stays written down until
    /// <see cref="PutBack"/>: a launcher that is closed or ends in between finds it at its next start.
    /// </remarks>
    public void Place(RunnerBuild build, string exe, RunnerBuild? putBack)
    {
        _index.PutBackSha256 = putBack?.Sha256 ?? "";
        Save();
        CopyWhole(FileOf(build), exe);
    }

    /// <summary>The build a background preload still has to put back, or null.</summary>
    public RunnerBuild? PendingPutBack => Find(_index.PutBackSha256);

    /// <summary>Puts the build written down by <see cref="Place"/> back as <paramref name="exe"/>. Null: there was none.</summary>
    public RunnerBuild? PutBack(string exe)
    {
        var build = PendingPutBack;
        if (build != null) CopyWhole(FileOf(build), exe);
        if (_index.PutBackSha256.Length > 0) { _index.PutBackSha256 = ""; Save(); }
        return build;
    }

    /// <summary>Notes that the exe in use is about to be replaced by something else (a download): kept, and the one to roll back to.</summary>
    public void KeepBeforeReplace(string exe, string nameForUnkept)
    {
        if (!File.Exists(exe)) return;
        var current = ActiveFor(exe) ?? Add(exe, nameForUnkept, "found");
        _index.PreviousSha256 = current.Sha256;
        Save();
    }

    public void Rename(RunnerBuild build, string name)
    {
        build.Name = UniqueName(name, build);
        Save();
    }

    public void Remove(RunnerBuild build)
    {
        _index.Builds.Remove(build);
        if (_index.PreviousSha256 == build.Sha256) _index.PreviousSha256 = "";
        if (_index.PutBackSha256 == build.Sha256) _index.PutBackSha256 = "";
        if (!_index.DeletedSha256.Contains(build.Sha256)) _index.DeletedSha256.Add(build.Sha256);
        try { File.Delete(FileOf(build)); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* the list no longer names it */ }
        Save();
    }

    /// <summary>When a preload finished with this build; null takes the mark away again.</summary>
    public void MarkPreloaded(RunnerBuild build, DateTime? whenUtc)
    {
        build.PreloadedUtc = whenUtc;
        Save();
    }

    public void MarkRun(RunnerBuild build, DateTime startedUtc, TimeSpan length)
    {
        build.LastRunUtc = startedUtc;
        build.LastRunMinutes = (int)Math.Round(length.TotalMinutes);
        Save();
    }

    // Written beside the target and moved over it: a copy that stops halfway never leaves half an exe in place.
    private static void CopyWhole(string from, string to)
    {
        var part = to + ".part";
        File.Copy(from, part, overwrite: true);
        File.Move(part, to, overwrite: true);
    }
}
