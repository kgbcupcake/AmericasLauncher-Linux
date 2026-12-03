// SPDX-License-Identifier: GPL-2.0-only
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>An unpacked Xbox Series game found on disk: its folder and the exe its MicrosoftGame.config names.</summary>
public sealed record FoundGame(string Folder, string Exe, string Name);

/// <summary>
/// Finds unpacked Xbox Series (GDK) games: folders with a MicrosoftGame.config (any capitalisation) whose executable
/// exists, or a game_scarlett*.exe. Used by Settings > Find game and when a game folder is chosen.
/// </summary>
public static partial class GameLocator
{
    [GeneratedRegex(@"<Executable\b[^>]*\bName\s*=\s*""([^""]+)""", RegexOptions.IgnoreCase)]
    private static partial Regex ExecutableName();

    [GeneratedRegex(@"\bOverrideDisplayName\s*=\s*""([^""]+)""|<DisplayName>([^<]+)</DisplayName>", RegexOptions.IgnoreCase)]
    private static partial Regex DisplayName();

    // Big folders that never hold an unpacked game (a Wine prefix's Windows folder, caches, source trees).
    private static readonly HashSet<string> Skip = new(StringComparer.OrdinalIgnoreCase)
    {
        "windows", "proc", "sys", "dev", "node_modules", ".git", ".cache", ".local", ".cargo", ".rustup", ".nuget",
        ".steam", "steamapps", "shadercache", "dosdevices", "target", "obj", "bin", "lost+found", "snap", "flatpak",
    };

    /// <summary>The game in <paramref name="folder"/> itself, or null.</summary>
    public static FoundGame? Inspect(string folder)
    {
        try
        {
            if (!Directory.Exists(folder)) return null;
            var files = Directory.EnumerateFiles(folder).ToList();
            var config = files.FirstOrDefault(f => Path.GetFileName(f).Equals("MicrosoftGame.config", StringComparison.OrdinalIgnoreCase));
            if (config != null)
            {
                var text = File.ReadAllText(config);
                foreach (Match m in ExecutableName().Matches(text))
                {
                    // On Linux the name may differ in case from the file on disk.
                    var exe = files.FirstOrDefault(f => Path.GetFileName(f).Equals(m.Groups[1].Value, StringComparison.OrdinalIgnoreCase));
                    if (exe == null) continue;
                    var d = DisplayName().Match(text);
                    var name = d.Success ? (d.Groups[1].Success ? d.Groups[1].Value : d.Groups[2].Value).Trim() : GameName(folder);
                    return new FoundGame(folder, exe, name);
                }
            }
            var scarlett = files.FirstOrDefault(f =>
                Path.GetFileName(f).StartsWith("game_scarlett", StringComparison.OrdinalIgnoreCase) &&
                Path.GetExtension(f).Equals(".exe", StringComparison.OrdinalIgnoreCase));
            return scarlett == null ? null : new FoundGame(folder, scarlett, GameName(folder));
        }
        catch { return null; }   // unreadable folder
    }

    /// <summary>The game in <paramref name="folder"/> or in a folder up to <paramref name="depth"/> levels below it.</summary>
    public static FoundGame? FindIn(string folder, int depth = 2) =>
        Search([folder], depth, CancellationToken.None).FirstOrDefault();

    /// <summary>Every game under <paramref name="roots"/>, at most <paramref name="depth"/> folders deep.</summary>
    public static List<FoundGame> Search(IEnumerable<string> roots, int depth, CancellationToken ct)
    {
        var found = new List<FoundGame>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var root in roots.Where(Directory.Exists)) Walk(root, depth);
        return found;

        void Walk(string dir, int left)
        {
            if (ct.IsCancellationRequested) return;
            string real;
            try { real = new DirectoryInfo(dir).ResolveLinkTarget(true)?.FullName ?? Path.GetFullPath(dir); }
            catch { return; }
            if (!seen.Add(real)) return;   // a link back to a folder already searched
            if (Inspect(dir) is { } game)
            {
                found.Add(game);
                return;   // a game's own subfolders hold no other game
            }
            if (left == 0) return;
            IEnumerable<string> subdirs;
            try { subdirs = Directory.EnumerateDirectories(dir).ToList(); }
            catch { return; }
            foreach (var sub in subdirs)
            {
                var name = Path.GetFileName(sub);
                if (Skip.Contains(name) || name.StartsWith('.') && name is not ".wine") continue;
                Walk(sub, left - 1);
            }
        }
    }

    /// <summary>Where unpacked games usually are: other drives and the home folder.</summary>
    public static IEnumerable<string> DefaultRoots()
    {
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        if (OperatingSystem.IsWindows())
        {
            foreach (var drive in DriveInfo.GetDrives().Where(d => d.IsReady && d.DriveType is DriveType.Fixed or DriveType.Removable))
                yield return drive.RootDirectory.FullName;
            yield break;
        }
        yield return "/mnt";
        yield return "/media";
        yield return Path.Combine("/run/media", Environment.UserName);
        yield return home;
    }

    /// <summary>
    /// True when <paramref name="folder"/> is a Wine prefix (Lutris, Proton, Bottles), not a game:
    /// it has drive_c and system.reg.
    /// </summary>
    public static bool IsWinePrefix(string folder) =>
        Directory.Exists(Path.Combine(folder, "drive_c")) && File.Exists(Path.Combine(folder, "system.reg"));

    // "…/Grand Theft Auto VI/game" is named after the folder above "game".
    private static string GameName(string folder)
    {
        var name = Path.GetFileName(folder.TrimEnd('/', '\\'));
        return name.Equals("game", StringComparison.OrdinalIgnoreCase)
            ? Path.GetFileName(Path.GetDirectoryName(folder.TrimEnd('/', '\\')) ?? name) ?? name
            : name;
    }
}
