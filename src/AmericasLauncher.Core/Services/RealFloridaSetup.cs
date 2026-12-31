// SPDX-License-Identifier: GPL-2.0-only
using System.IO.Compression;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>
/// The mods of ZBGC's Real Miami Suite (Real Brands VI, Real South Florida, Real Miami Signage, Real Apps VI, Real-Florida-
/// Overhaul): a ZIP with bin\ (the files for the runner folder), installer\setup.json (which folders and files make up
/// each part, how many and how big), SHA256SUMS.txt and Install.bat, a PowerShell window that does not open under Wine.
/// The launcher does what that installer's engine.ps1 does (Invoke-Install), and checks more:
/// <list type="bullet">
/// <item>Every file it copies is listed in the ZIP's SHA256SUMS.txt and matches it, and setup.json itself does too.</item>
/// <item>Each part has exactly the file count and size setup.json names, before anything in the runner changes.</item>
/// <item>The ZIP itself is compared with the creator's GitHub release (<see cref="AuthorCheckAsync"/>): GitHub's own
/// SHA-256 of the file the creator uploaded. A ZIP that matches none is not theirs.</item>
/// <item>It writes only below the runner's mods and scripts folders, as engine.ps1's Get-OwnPath allows.</item>
/// </list>
/// The experimental Real Miami Radio is left off, as the installer does unless asked.
/// </summary>
internal static class RealFloridaSetup
{
    public sealed record Part(string Id, string Name, string[] Needs, string[] Folders, string[] Files, int Count, long Bytes, bool Names, bool Elsewhere);

    public sealed record Setup(string Id, string Title, string Version, bool Whole, Part[] Parts, string[] Roots, string[] Old, bool Radio,
        string? AfterFolder, string? AfterText);

    /// <summary>One file to copy: the ZIP entry, where it goes (relative to the runner folder) and its listed SHA-256.</summary>
    public sealed record Item(string Entry, string Target, long Size, string Sha256);

    /// <summary>What a ZIP installs: its setup, the files in order (the main scripts last) and the bytes they take.</summary>
    public sealed record Plan(Setup Setup, string Prefix, List<Item> Items, long Bytes);

    /// <summary>The most files a ZIP may hold: well above the real ones (Real Brands VI 1.12: 1,343).</summary>
    private const int MaxEntries = 65536;

    /// <summary>Whether the ZIP at <paramref name="path"/> is one of these mods: installer/setup.json, bin/ and SHA256SUMS.txt.</summary>
    public static bool IsPackage(string path)
    {
        try
        {
            using var zip = ZipFile.OpenRead(path);
            return Prefix(zip) != null;
        }
        catch (Exception e) when (e is IOException or InvalidDataException or UnauthorizedAccessException) { return false; }
    }

    // The folder the package is in inside the ZIP: "" at its top, or one wrapping folder.
    private static string? Prefix(ZipArchive zip)
    {
        if (zip.Entries.Count > MaxEntries) return null;
        foreach (var e in zip.Entries)
        {
            if (!e.FullName.EndsWith("installer/setup.json", StringComparison.Ordinal)) continue;
            var prefix = e.FullName[..^"installer/setup.json".Length];
            if (prefix.Count(c => c == '/') > 1) continue;
            if (zip.GetEntry(prefix + "SHA256SUMS.txt") != null && zip.Entries.Any(x => x.FullName.StartsWith(prefix + "bin/", StringComparison.Ordinal)))
                return prefix;
        }
        return null;
    }

    public static Setup ParseSetup(string json)
    {
        using var doc = JsonDocument.Parse(json);
        var r = doc.RootElement;
        static string S(JsonElement e, string k) => e.TryGetProperty(k, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";
        static bool B(JsonElement e, string k) => e.TryGetProperty(k, out var v) && v.ValueKind == JsonValueKind.True;
        static string[] A(JsonElement e, string k) => e.TryGetProperty(k, out var v) && v.ValueKind == JsonValueKind.Array
            ? v.EnumerateArray().Where(x => x.ValueKind == JsonValueKind.String).Select(x => x.GetString()!).Where(x => x.Length > 0).ToArray() : [];
        var parts = r.TryGetProperty("parts", out var p) && p.ValueKind == JsonValueKind.Array
            ? p.EnumerateArray().Select(x => new Part(S(x, "id"), S(x, "name"), A(x, "needs"), A(x, "folders"), A(x, "files"),
                x.TryGetProperty("count", out var c) && c.TryGetInt32(out var n) ? n : -1,
                x.TryGetProperty("bytes", out var b) && b.TryGetInt64(out var l) ? l : -1, B(x, "names"), B(x, "elsewhere"))).ToArray()
            : [];
        string? afterFolder = null, afterText = null;
        if (r.TryGetProperty("after", out var after) && after.ValueKind == JsonValueKind.Object)
        {
            afterFolder = S(after, "folder");
            afterText = S(after, "text");
        }
        var setup = new Setup(S(r, "id"), S(r, "title"), S(r, "version"), B(r, "whole"), parts, A(r, "roots"), A(r, "old"), B(r, "radio"),
            afterFolder, afterText);
        if (setup.Id.Length == 0 || setup.Title.Length == 0 || setup.Version.Length == 0 || parts.Length == 0)
            throw new InvalidDataException("The mod's installer/setup.json is not one the launcher can read.");
        foreach (var path in parts.SelectMany(x => x.Folders.Concat(x.Files)).Concat(setup.Roots).Concat(setup.Old))
            Own(path);
        return setup;
    }

    /// <summary>
    /// A path the mod may write or delete (engine.ps1's Get-OwnPath): below mods/ or scripts/, at least two parts deep,
    /// with no "..". Returns it with forward slashes; throws for any other.
    /// </summary>
    public static string Own(string relative)
    {
        var rel = relative.Replace('\\', '/').Trim('/');
        var parts = rel.Split('/');
        if (parts.Length < 2 || parts.Any(x => x is "" or "." or "..") || rel.Contains(':')
            || !(parts[0].Equals("mods", StringComparison.OrdinalIgnoreCase) || parts[0].Equals("scripts", StringComparison.OrdinalIgnoreCase)))
            throw new InvalidDataException("This path does not belong to the mod: " + relative);
        return rel;
    }

    /// <summary>The SHA-256 values a sha256sum list gives, by path (forward slashes, as listed).</summary>
    public static Dictionary<string, string> ReadSums(string text)
    {
        var sums = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (Match m in Regex.Matches(text, @"^([0-9a-fA-F]{64})[ \t]+\*?(?:\./)?(.+?)[ \t]*\r?$", RegexOptions.Multiline))
            sums[m.Groups[2].Value.Replace('\\', '/')] = m.Groups[1].Value.ToLowerInvariant();
        return sums;
    }

    /// <summary>
    /// Reads the ZIP: its setup and every file of each part, checked against setup.json's counts and sizes and listed in
    /// SHA256SUMS.txt (setup.json itself must match its line). Nothing is written.
    /// </summary>
    public static Plan Read(string zipPath)
    {
        using var zip = ZipFile.OpenRead(zipPath);
        var prefix = Prefix(zip) ?? throw new InvalidDataException("This is not a ZIP with installer/setup.json, bin and SHA256SUMS.txt.");
        var sumsEntry = zip.GetEntry(prefix + "SHA256SUMS.txt")!;
        if (sumsEntry.Length > 8 * 1024 * 1024) throw new InvalidDataException("SHA256SUMS.txt is too large.");
        Dictionary<string, string> sums;
        using (var reader = new StreamReader(sumsEntry.Open())) sums = ReadSums(reader.ReadToEnd());

        var setupEntry = zip.GetEntry(prefix + "installer/setup.json")!;
        if (setupEntry.Length > 1024 * 1024) throw new InvalidDataException("setup.json is too large.");
        string setupText;
        using (var reader = new StreamReader(setupEntry.Open())) setupText = reader.ReadToEnd();
        if (!sums.TryGetValue("installer/setup.json", out var setupSha) || setupSha != Sha(System.Text.Encoding.UTF8.GetBytes(setupText)) && setupSha != Sha(setupEntry))
            throw new InvalidDataException("installer/setup.json does not match SHA256SUMS.txt, so the ZIP was changed after it was made.");
        var setup = ParseSetup(setupText);

        var bin = prefix + "bin/";
        var files = zip.Entries.Where(e => e.FullName.StartsWith(bin, StringComparison.Ordinal) && !e.FullName.EndsWith('/')).ToList();
        var first = new List<Item>();
        var last = new List<Item>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        long total = 0;
        foreach (var part in setup.Parts.Where(p => !p.Elsewhere))
        {
            var mine = new List<ZipArchiveEntry>();
            foreach (var folder in part.Folders)
            {
                var start = bin + Own(folder) + "/";
                mine.AddRange(files.Where(e => e.FullName.StartsWith(start, StringComparison.Ordinal)));
            }
            foreach (var pattern in part.Files)
            {
                var rel = Own(pattern);
                var dir = bin + rel[..rel.LastIndexOf('/')] + "/";
                var leaf = new Regex("^" + Regex.Escape(rel[(rel.LastIndexOf('/') + 1)..]).Replace(@"\*", "[^/]*").Replace(@"\?", "[^/]") + "$",
                    RegexOptions.IgnoreCase);
                mine.AddRange(files.Where(e => e.FullName.StartsWith(dir, StringComparison.Ordinal) && leaf.IsMatch(e.FullName[dir.Length..])));
            }
            long bytes = mine.Sum(e => e.Length);
            if (mine.Count != part.Count || bytes != part.Bytes)
                throw new InvalidDataException(mine.Count != part.Count
                    ? $"The download is not complete: '{part.Name}' has {mine.Count} of {part.Count} files. Download it again."
                    : $"The download is not complete: '{part.Name}' has {bytes:N0} of {part.Bytes:N0} bytes. Download it again.");
            foreach (var e in mine)
            {
                var target = Own(e.FullName[bin.Length..]);
                if (!seen.Add(target)) continue;
                var listed = "bin/" + target;
                if (!sums.TryGetValue(listed, out var sha))
                    throw new InvalidDataException($"{listed} is not in SHA256SUMS.txt, so it cannot be checked.");
                var item = new Item(e.FullName, target, e.Length, sha);
                // The main scripts go last, after everything they load (engine.ps1).
                if (Regex.IsMatch(target, @"^scripts/[^/]+\.luau$", RegexOptions.IgnoreCase)) last.Add(item); else first.Add(item);
                total += e.Length;
            }
        }
        return new Plan(setup, prefix, first.Concat(last).ToList(), total);
    }

    /// <summary>What the creator's GitHub release says about this ZIP.</summary>
    public sealed record AuthorResult(bool Matches, string Repo, string? Tag, string? Uploader, string? Newest, string Text);

    /// <summary>
    /// Compares <paramref name="zipSha256"/> with the files the creator uploaded to their GitHub releases (GitHub's own
    /// digest of each upload). Matches: the ZIP is exactly a release of theirs, uploaded by the repository's owner. Not a
    /// match: the ZIP is not one they released. Null when it could not be asked (offline, or GitHub's request limit).
    /// </summary>
    public static async Task<AuthorResult?> AuthorCheckAsync(HttpClient http, string repo, string zipSha256, CancellationToken ct = default)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, $"https://api.github.com/repos/{repo}/releases?per_page=100");
            request.Headers.UserAgent.ParseAdd("AmericasLauncher");
            request.Headers.Accept.ParseAdd("application/vnd.github+json");
            using var response = await http.SendAsync(request, ct);
            if (!response.IsSuccessStatusCode) return null;
            return Judge(await response.Content.ReadAsStringAsync(ct), repo, zipSha256);
        }
        catch (Exception e) when (e is HttpRequestException or IOException or JsonException or TaskCanceledException) { return null; }
    }

    public static AuthorResult Judge(string releasesJson, string repo, string zipSha256)
    {
        using var doc = JsonDocument.Parse(releasesJson);
        var owner = repo.Split('/')[0];
        string? newest = null;
        if (doc.RootElement.ValueKind == JsonValueKind.Array)
            foreach (var r in doc.RootElement.EnumerateArray())
            {
                if (r.TryGetProperty("draft", out var d) && d.ValueKind == JsonValueKind.True) continue;
                var tag = r.TryGetProperty("tag_name", out var t) ? t.GetString() : null;
                var pre = r.TryGetProperty("prerelease", out var p) && p.ValueKind == JsonValueKind.True;
                if (newest == null && !pre) newest = tag;
                if (!r.TryGetProperty("assets", out var assets) || assets.ValueKind != JsonValueKind.Array) continue;
                foreach (var a in assets.EnumerateArray())
                {
                    var digest = a.TryGetProperty("digest", out var dg) && dg.ValueKind == JsonValueKind.String ? dg.GetString() ?? "" : "";
                    if (!digest.Equals("sha256:" + zipSha256, StringComparison.OrdinalIgnoreCase)) continue;
                    var uploader = a.TryGetProperty("uploader", out var u) && u.TryGetProperty("login", out var login) ? login.GetString() : null;
                    if (!string.Equals(uploader, owner, StringComparison.OrdinalIgnoreCase))
                        return new(false, repo, tag, uploader, newest,
                            $"The ZIP is in release {tag} of github.com/{repo}, but it was uploaded by {uploader}, not by {owner}.");
                    return new(true, repo, tag, uploader, newest,
                        $"The ZIP is exactly release {tag} of github.com/{repo}, uploaded by {uploader} (GitHub's SHA-256 of their upload matches).");
                }
            }
        return new(false, repo, null, null, newest,
            $"The ZIP matches none of the files {owner} uploaded to github.com/{repo}'s releases, so it is not one of their releases. " +
            "It may have been changed or re-packed by someone else. Download it from the creator's GitHub release.");
    }

    /// <summary>
    /// Puts <paramref name="plan"/> into the runner folder <paramref name="root"/> (engine.ps1's Invoke-Install): checks
    /// space, takes out what older versions left, copies every file (each checked against SHA256SUMS.txt as it is written;
    /// an unchanged file is skipped), gives VISE room for the names, links data/ttdb to the game when the pictures need it,
    /// keeps Real Miami Radio off and records the version. Returns the files now in place and the folders it made.
    /// </summary>
    public static (List<PortwatchInstalledFile> Files, List<string> Folders, List<string> Notes) Install(string zipPath, Plan plan, string root,
        string? gameDir, Action<string>? progress = null, CancellationToken ct = default)
    {
        var setup = plan.Setup;
        var notes = new List<string>();
        if (!File.Exists(Path.Combine(root, "vise_core.dll"))) throw new InvalidOperationException("This runner has no VISE. Install VISE for it first.");
        foreach (var plugin in setup.Parts.Where(p => !p.Elsewhere).SelectMany(p => p.Needs).Distinct(StringComparer.OrdinalIgnoreCase))
            if (!File.Exists(Path.Combine(root, "plugins", plugin)))
                notes.Add($"This runner has no VISE plugin {plugin}, which the mod needs. Update VISE for it.");
        if (setup.AfterFolder is { Length: > 0 } after && !Directory.Exists(Path.Combine(root, after)))
            throw new InvalidOperationException(setup.AfterText is { Length: > 0 } text ? text : $"Install the mod that makes {after} first.");

        string Full(string rel) => Path.Combine(root, rel.Replace('/', Path.DirectorySeparatorChar));
        var wanted = new HashSet<string>(plan.Items.Select(i => Full(i.Target)), OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal);
        long need = plan.Items.Sum(i => i.Size - (File.Exists(Full(i.Target)) ? new FileInfo(Full(i.Target)).Length : 0));
        try
        {
            var free = new DriveInfo(Path.GetPathRoot(Path.GetFullPath(root))!).AvailableFreeSpace;
            if (need + 200L * 1024 * 1024 > free)
                throw new IOException($"Not enough space: this needs {(need + 200L * 1024 * 1024 - free) / (1024.0 * 1024 * 1024):0.0} GB more.");
        }
        catch (ArgumentException) { /* a drive the system cannot tell: copying will say */ }

        // Take away what older versions left behind: the old names, files no longer in a part's folders, folders no part has.
        progress?.Invoke("Removing old files...");
        foreach (var old in setup.Old) { DeleteFile(Full(Own(old))); DeleteFolder(Full(Own(old))); }
        foreach (var folder in setup.Parts.Where(p => !p.Elsewhere).SelectMany(p => p.Folders))
        {
            var dir = Full(Own(folder));
            if (Directory.Exists(dir))
                foreach (var file in Directory.GetFiles(dir, "*", SearchOption.AllDirectories))
                    if (!wanted.Contains(file)) DeleteFile(file);
        }
        foreach (var r in setup.Roots)
        {
            var dir = Full(Own(r));
            if (!Directory.Exists(dir)) continue;
            foreach (var file in Directory.GetFiles(dir)) if (!wanted.Contains(file)) DeleteFile(file);
            var partFolders = setup.Parts.SelectMany(p => p.Folders).Select(f => Own(f)).ToHashSet(StringComparer.OrdinalIgnoreCase);
            foreach (var sub in Directory.GetDirectories(dir))
                if (!partFolders.Contains(Own(r) + "/" + Path.GetFileName(sub))) DeleteFolder(sub);
        }

        // Copy. Each file is written beside its place, checked against its listed SHA-256 and then moved in.
        var made = new List<string>();
        var done = new List<PortwatchInstalledFile>();
        using var zip = ZipFile.OpenRead(zipPath);
        long copied = 0;
        var lastShown = -1;
        foreach (var item in plan.Items)
        {
            ct.ThrowIfCancellationRequested();
            var to = Full(item.Target);
            var shown = (int)(copied * 100 / Math.Max(1, plan.Bytes));
            if (shown != lastShown) { lastShown = shown; progress?.Invoke($"Copying... {shown}%"); }
            copied += item.Size;
            if (File.Exists(to) && new FileInfo(to).Length == item.Size && FileSha(to) == item.Sha256)
            {
                done.Add(new(to, item.Sha256.ToUpperInvariant()));
                continue;
            }
            for (var dir = Path.GetDirectoryName(to)!; !Directory.Exists(dir); dir = Path.GetDirectoryName(dir)!) made.Add(dir);
            Directory.CreateDirectory(Path.GetDirectoryName(to)!);
            var part = to + ".al-part";
            string sha;
            using (var input = zip.GetEntry(item.Entry)!.Open())
            using (var output = File.Create(part))
            using (var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256))
            {
                var buffer = new byte[1 << 20];
                int n;
                while ((n = input.Read(buffer, 0, buffer.Length)) > 0)
                {
                    hash.AppendData(buffer, 0, n);
                    output.Write(buffer, 0, n);
                }
                sha = Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant();
            }
            if (sha != item.Sha256)
            {
                DeleteFile(part);
                throw new InvalidDataException($"{item.Target} does not match SHA256SUMS.txt, so the ZIP was changed after it was made. Download it again.");
            }
            if (File.Exists(to)) File.SetAttributes(to, FileAttributes.Normal);
            File.Move(part, to, overwrite: true);
            done.Add(new(to, sha.ToUpperInvariant()));
        }

        progress?.Invoke("Settings...");
        if (setup.Parts.Any(p => p.Names && !p.Elsewhere) && SetViseNames(Path.Combine(root, "vise.ini")))
            notes.Add("vise.ini: VISE now keeps 4,096 names (text_label_max_overrides) in 2,048 KiB.");
        // The picture loader looks for data/ttdb next to the runner's exe.
        var ttdb = Path.Combine(root, "data", "ttdb");
        if (!Directory.Exists(ttdb) && !File.Exists(ttdb))
        {
            var source = gameDir is { Length: > 0 } ? Path.Combine(gameDir, "data", "ttdb") : null;
            if (source != null && Directory.Exists(source))
            {
                Directory.CreateDirectory(Path.Combine(root, "data"));
                if (OperatingSystem.IsWindows())
                    notes.Add($"Link {ttdb} to {source} if the pictures do not show (the creator's Install.bat makes that link).");
                else
                {
                    Directory.CreateSymbolicLink(ttdb, source);
                    notes.Add("Linked data/ttdb to the game's, so the pictures load.");
                }
            }
            else notes.Add("The game's data/ttdb was not found. If the pictures do not show, check Settings > Game folder.");
        }
        if (setup.Radio)
        {
            var live = Path.Combine(root, "scripts", "real_miami_radio.luau");
            if (File.Exists(live))
            {
                Directory.CreateDirectory(Path.Combine(root, "scripts", ".disabled"));
                File.Move(live, Path.Combine(root, "scripts", ".disabled", "real_miami_radio.luau"), overwrite: true);
                notes.Add("Real Miami Radio was turned off, because it can crash the game while loading. Your music files are untouched.");
            }
        }
        SetInstalled(Path.Combine(root, "real-florida-setup.json"), setup);
        foreach (var name in new[] { "RealPlaces_BySFXenzo.asi", "RealBrands_BySFXenzo.asi" })
            if (File.Exists(Path.Combine(root, "mods", name))) notes.Add($"The old mod mods/{name} is still there and can crash the game. Remove it.");
        return (done, made.Distinct().ToList(), notes);
    }

    /// <summary>
    /// Gives VISE 4,096 places for names and a 2,048 KiB store in [vise] (engine.ps1's Set-ViseNames); a larger value the
    /// player set stays, and every other line is untouched. True when the file changed.
    /// </summary>
    public static bool SetViseNames(string ini)
    {
        var enc = System.Text.Encoding.Latin1;
        var text = File.Exists(ini) ? File.ReadAllText(ini, enc) : "";
        var nl = text.Contains("\r\n") || text.Length == 0 ? "\r\n" : "\n";
        var lines = Regex.Split(text, "\r?\n").ToList();
        const string bom = "ï»¿";
        int start = -1, end = -1;
        for (var i = 0; i < lines.Count; i++)
        {
            var t = lines[i].Replace(bom, "").Trim();
            var m = Regex.Match(t, @"^\[(.+)\]$");
            if (!m.Success) continue;
            if (start >= 0) { end = i; break; }
            if (m.Groups[1].Value.Trim() == "vise") start = i;
        }
        if (start < 0)
        {
            lines.Insert(0, "[vise]");
            start = 0;
            end = 1;
            if (lines.Count > 1 && lines[1].StartsWith(bom, StringComparison.Ordinal)) lines[1] = lines[1][bom.Length..];
        }
        if (end < 0) end = lines.Count;
        while (end > start + 1 && lines[end - 1].Trim().Length == 0) end--;
        var changed = false;
        foreach (var (key, value) in new[] { ("text_label_max_overrides", 4096L), ("text_label_store_kib", 2048L) })
        {
            var found = false;
            for (var i = start + 1; i < end; i++)
            {
                var m = Regex.Match(lines[i].Trim(), $@"^{key}\s*=\s*(\d+)");
                if (!m.Success) continue;
                found = true;
                if (long.Parse(m.Groups[1].Value) < value) { lines[i] = $"{key} = {value}"; changed = true; }
            }
            if (!found) { lines.Insert(end, $"{key} = {value}"); end++; changed = true; }
        }
        if (changed) File.WriteAllText(ini, string.Join(nl, lines), enc);
        return changed;
    }

    /// <summary>Records the version in real-florida-setup.json, as the creator's installer does, so it sees it too.</summary>
    private static void SetInstalled(string file, Setup setup)
    {
        var all = new Dictionary<string, string>();
        try
        {
            if (File.Exists(file) && !setup.Whole)
                all = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(file)) ?? new();
        }
        catch (JsonException) { }
        all[setup.Id] = setup.Version;
        File.WriteAllText(file, JsonSerializer.Serialize(all, new JsonSerializerOptions { WriteIndented = true }));
    }

    public static string FileSha(string path)
    {
        using var fs = File.OpenRead(path);
        return Convert.ToHexString(SHA256.HashData(fs)).ToLowerInvariant();
    }

    private static string Sha(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();

    private static string Sha(ZipArchiveEntry entry)
    {
        using var s = entry.Open();
        return Convert.ToHexString(SHA256.HashData(s)).ToLowerInvariant();
    }

    private static void DeleteFile(string path)
    {
        if (!File.Exists(path)) return;
        File.SetAttributes(path, FileAttributes.Normal);
        File.Delete(path);
    }

    private static void DeleteFolder(string path)
    {
        if (!Directory.Exists(path)) return;
        // A link is removed, never what it points to.
        if (new DirectoryInfo(path).LinkTarget != null) { Directory.Delete(path); return; }
        Directory.Delete(path, recursive: true);
    }
}
