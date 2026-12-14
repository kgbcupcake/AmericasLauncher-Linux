// SPDX-License-Identifier: GPL-3.0-or-later
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>One file of a runtime component: its name in the runner's folder, its SHA-256, and where it is in the archive or at the base address.</summary>
public sealed record RuntimeFile(string Name, string Sha256, string Source);

/// <summary>
/// A runtime component (Direct3D 12 Agility SDK, DLSS, Streamline ...) as VODKA's scripts/get-runtimes.ps1 lists it:
/// files in Folder (under the runner's folder), either all inside one Archive (checked by ArchiveSha256) or each one
/// downloaded from Base. Every file has its own SHA-256.
/// </summary>
public sealed record RuntimeComponent(string Key, string Label, string Folder, string? Archive, string? ArchiveSha256,
    string? Base, IReadOnlyList<RuntimeFile> Files);

/// <summary>
/// Reads the component table out of get-runtimes.ps1. The launcher uses the table of the script that came with the
/// runner, so the files, addresses and hashes are the runner's own and follow its updates; nothing is copied into the
/// launcher. This is for systems without PowerShell (Linux); where PowerShell is there, the script itself can run.
/// </summary>
public static partial class RuntimeManifest
{
    [GeneratedRegex(@"(?m)^\$(\w+)\s*=\s*'([^']*)'")]
    private static partial Regex Variable();

    // A component is "    Name = @{" ... a closing brace at the same indent.
    [GeneratedRegex(@"(?ms)^    (\w+) = @\{\r?\n(.*?)^    \}")]
    private static partial Regex Block();

    [GeneratedRegex(@"\(New-RuntimeFile\s+'([^']*)'\s+'([0-9A-Fa-f]{64})'(?:\s+'([^']*)')?\)")]
    private static partial Regex FileEntry();

    private static string? Field(string body, string name)
    {
        var m = Regex.Match(body, @"(?m)^\s*" + name + @"\s*=\s*'([^']*)'");
        return m.Success ? m.Groups[1].Value : null;
    }

    /// <summary>The components of the script, in the order it lists them. Empty when the text has no table.</summary>
    public static List<RuntimeComponent> Parse(string script)
    {
        var vars = Variable().Matches(script).ToDictionary(m => m.Groups[1].Value, m => m.Groups[2].Value);
        var start = script.IndexOf("$runtimes", StringComparison.Ordinal);
        if (start < 0) return [];
        var list = new List<RuntimeComponent>();
        foreach (Match block in Block().Matches(script, start))
        {
            var body = block.Groups[2].Value;
            var files = FileEntry().Matches(body)
                .Select(f => new RuntimeFile(f.Groups[1].Value, f.Groups[2].Value, f.Groups[3].Success ? f.Groups[3].Value : f.Groups[1].Value)).ToList();
            if (files.Count == 0) continue;
            string? baseUrl = null;
            var b = Regex.Match(body, "(?m)^\\s*Base\\s*=\\s*(?:\\$(\\w+)|\"\\$(\\w+)([^\"]*)\")");
            if (b.Success)
            {
                var name = b.Groups[1].Success ? b.Groups[1].Value : b.Groups[2].Value;
                if (vars.TryGetValue(name, out var root)) baseUrl = root + (b.Groups[3].Success ? b.Groups[3].Value : "");
            }
            list.Add(new RuntimeComponent(block.Groups[1].Value, Field(body, "Label") ?? block.Groups[1].Value, Field(body, "Folder") ?? "",
                Field(body, "Archive"), Field(body, "ArchiveSha256"), baseUrl, files));
        }
        return list;
    }
}

public static class RuntimeInstaller
{
    /// <summary>Downloads one address to one file.</summary>
    public delegate Task Download(string url, string path, CancellationToken token);

    public static string Sha256Of(string path)
    {
        using var stream = File.OpenRead(path);
        return Convert.ToHexString(SHA256.HashData(stream));
    }

    private static bool Matches(string path, string sha256) =>
        File.Exists(path) && string.Equals(Sha256Of(path), sha256, StringComparison.OrdinalIgnoreCase);

    /// <summary>The files of the component that are missing or not the listed ones in <paramref name="destination"/>.</summary>
    public static List<RuntimeFile> Missing(RuntimeComponent c, string destination) =>
        c.Files.Where(f => !Matches(Path.Combine(destination, c.Folder, f.Name), f.Sha256)).ToList();

    /// <summary>A plain downloader over an HttpClient.</summary>
    public static Download HttpDownload(HttpClient http) => async (url, path, token) =>
    {
        using var response = await http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, token);
        response.EnsureSuccessStatusCode();
        await using var input = await response.Content.ReadAsStreamAsync(token);
        await using var output = File.Create(path);
        await input.CopyToAsync(output, token);
    };

    /// <summary>
    /// Downloads and checks what is missing, then puts it in place: everything is checked in a temporary folder first, so
    /// a file that fails its SHA-256 leaves the runner's folder as it was. Returns true when anything was installed.
    /// </summary>
    public static async Task<bool> InstallAsync(RuntimeComponent c, string destination, Download download, Action<string> log, CancellationToken token = default)
    {
        var missing = Missing(c, destination);
        var folder = Path.Combine(destination, c.Folder);
        if (missing.Count == 0)
        {
            log($"{c.Label} is already verified in '{folder}'.");
            return false;
        }
        var stage = Path.Combine(Path.GetTempPath(), "larp-runtimes-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(stage);
        ZipArchive? zip = null;
        try
        {
            log($"Downloading {c.Label}...");
            if (c.Archive != null)
            {
                var archive = Path.Combine(stage, "archive.part");
                await download(c.Archive, archive, token);
                if (c.ArchiveSha256 == null || !string.Equals(Sha256Of(archive), c.ArchiveSha256, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException($"{c.Label}: the archive failed its SHA-256 check, so it was not used.");
                zip = ZipFile.OpenRead(archive);
            }
            foreach (var file in missing)
            {
                token.ThrowIfCancellationRequested();
                var staged = Path.Combine(stage, file.Name.Replace('/', Path.DirectorySeparatorChar));
                Directory.CreateDirectory(Path.GetDirectoryName(staged)!);
                if (zip != null)
                {
                    var entry = zip.GetEntry(file.Source) ?? throw new InvalidDataException($"The archive does not contain '{file.Source}'.");
                    entry.ExtractToFile(staged, overwrite: true);
                }
                else
                {
                    if (c.Base == null) throw new InvalidDataException($"{c.Label} has no download address.");
                    await download($"{c.Base}/{file.Source}", staged, token);
                }
                if (!string.Equals(Sha256Of(staged), file.Sha256, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException($"{file.Name} failed its SHA-256 check, so nothing was installed.");
            }
            foreach (var file in missing)
            {
                var target = Path.Combine(folder, file.Name.Replace('/', Path.DirectorySeparatorChar));
                Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                File.Move(Path.Combine(stage, file.Name.Replace('/', Path.DirectorySeparatorChar)), target, overwrite: true);
            }
            log($"Verified runtime files are in '{folder}'.");
            return true;
        }
        finally
        {
            zip?.Dispose();
            try { Directory.Delete(stage, true); } catch (IOException) { /* the temp folder is cleaned later */ }
        }
    }
}
