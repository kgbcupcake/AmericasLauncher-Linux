// SPDX-License-Identifier: GPL-2.0-only
using System.Security.Cryptography;

namespace AmericasLauncher.Services;

/// <summary>
/// PengVIn: a native Linux runner shared over Radicle, with a signed installer and a launcher of its own.
/// What the launcher needs to find it, set Radicle up for it and follow its installer.
/// </summary>
public static class PengvinService
{
    public const string RepositoryId = "z2K8fticzSEZb5PF9YDFk2GHY3V3b";
    public const string PageUrl = "https://radicle.network/nodes/iris.radicle.network/rad:" + RepositoryId;
    public const string RadicleInstallCommand = "curl -sSfL https://radicle.dev/install | sh";

    /// <summary>The SHA-256 of the bundled assets/pengvin/install.sh (see its README).</summary>
    public const string InstallerSha256 = "c8f01fa4fc72405e6fd2b3161da3a048f7a77160a9ff798e6f73b634456ac7bf";

    /// <summary>PengVIn builds only for x86-64 Linux.</summary>
    public static bool Available => OperatingSystem.IsLinux() && System.Runtime.InteropServices.RuntimeInformation.OSArchitecture
        == System.Runtime.InteropServices.Architecture.X64;

    /// <summary>True for PortWatch's PengVIn card: its id, or a repository naming PengVIn's Radicle id.</summary>
    public static bool IsPengvin(string? id, string? repo) =>
        string.Equals(id, "pengvin", StringComparison.OrdinalIgnoreCase)
        || (repo?.Contains(RepositoryId, StringComparison.OrdinalIgnoreCase) ?? false);

    /// <summary>$XDG_DATA_HOME, or ~/.local/share when it is unset or relative (as PengVIn's installer reads it).</summary>
    public static string DataHome(Func<string, string?> env, string home)
    {
        var data = env("XDG_DATA_HOME");
        return string.IsNullOrEmpty(data) || !Path.IsPathRooted(data) ? Path.Combine(home, ".local", "share") : data;
    }

    /// <summary>Where PengVIn's installer keeps its builds.</summary>
    public static string DataDir(Func<string, string?> env, string home) => Path.Combine(DataHome(env, home), "PengVIn");

    /// <summary>The installed program PengVIn's launcher and updates run from.</summary>
    public static string ExePath(Func<string, string?> env, string home) => Path.Combine(DataDir(env, home), "current", "pengvin");

    public static string? InstalledExe()
    {
        if (!Available) return null;
        var exe = ExePath(Environment.GetEnvironmentVariable, Home);
        return File.Exists(exe) ? exe : null;
    }

    private static string Home => Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

    /// <summary>Radicle's home: $RAD_HOME, or ~/.radicle.</summary>
    public static string RadicleHome(Func<string, string?> env, string home) =>
        env("RAD_HOME") is { Length: > 0 } rad ? rad : Path.Combine(home, ".radicle");

    /// <summary>
    /// The rad program: the one Radicle's installer puts in its home first (a launcher started from the menu may
    /// not have it on PATH), then PATH.
    /// </summary>
    public static string? FindRadicle(Func<string, string?> env, string home, Func<string, bool> exists)
    {
        var own = Path.Combine(RadicleHome(env, home), "bin", "rad");
        if (exists(own)) return own;
        foreach (var dir in (env("PATH") ?? "").Split(':', StringSplitOptions.RemoveEmptyEntries))
        {
            var rad = Path.Combine(dir, "rad");
            if (Path.IsPathRooted(dir) && exists(rad)) return rad;
        }
        return null;
    }

    public static string? FindRadicle() => FindRadicle(Environment.GetEnvironmentVariable, Home, File.Exists);

    /// <summary>A Radicle identity exists: `rad auth` wrote its key.</summary>
    public static bool HasIdentity(Func<string, string?> env, string home, Func<string, bool> exists) =>
        exists(Path.Combine(RadicleHome(env, home), "keys", "radicle.pub"));

    public static bool HasIdentity() => HasIdentity(Environment.GetEnvironmentVariable, Home, File.Exists);

    /// <summary>
    /// An alias Radicle accepts (1 to 32 characters, no whitespace or control characters) that also passes safely as
    /// one quoted argument: no quote marks or backslashes.
    /// </summary>
    public static bool ValidAlias(string alias) =>
        alias.Length is >= 1 and <= 32 && !alias.Any(c => char.IsWhiteSpace(c) || char.IsControl(c) || c is '"' or '\\' or '\'');

    /// <summary>The stage of a `::pengvin::stage [detail]` line the installer prints with --progress, or null for other output.</summary>
    public static string? ProgressStage(string line)
    {
        const string prefix = "::pengvin::";
        if (!line.StartsWith(prefix, StringComparison.Ordinal)) return null;
        var rest = line[prefix.Length..].Trim();
        var space = rest.IndexOf(' ');
        return space < 0 ? rest : rest[..space];
    }

    /// <summary>What a card shows for an installer stage.</summary>
    public static string StageText(string stage) => stage switch
    {
        "sync" => "Fetching…",
        "https" => "Downloading…",
        "cached" => "Fetching…",
        "verify" => "Verifying…",
        "build" => "Building…",
        "install" => "Installing…",
        "confirm" => "Checking…",
        _ => "Installing…"
    };

    /// <summary>
    /// The installer's own reason for stopping: it names the tool to install (with the command for the distribution)
    /// or the step that failed, as the last line it prints before exiting.
    /// </summary>
    public static string? FailureReason(IReadOnlyList<string> lines)
    {
        for (var i = lines.Count - 1; i >= 0; i--)
        {
            var line = lines[i].Trim();
            if (line.Length == 0 || line.StartsWith("::pengvin::", StringComparison.Ordinal)) continue;
            return line;
        }
        return null;
    }

    public static bool InstallerMatches(string path)
    {
        try
        {
            using var stream = File.OpenRead(path);
            return Convert.ToHexStringLower(SHA256.HashData(stream)) == InstallerSha256;
        }
        catch (IOException) { return false; }
        catch (UnauthorizedAccessException) { return false; }
    }

    /// <summary>Free bytes on the drive that will hold PengVIn's build (its nearest existing folder), or null.</summary>
    public static long? FreeBytes(string folder)
    {
        try
        {
            var dir = new DirectoryInfo(folder);
            while (dir is { Exists: false }) dir = dir.Parent;
            if (dir == null) return null;
            var path = dir.ResolveLinkTarget(returnFinalTarget: true)?.FullName ?? dir.FullName;
            return new DriveInfo(path).AvailableFreeSpace;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            return null;
        }
    }

    /// <summary>The first build needs room for PengVIn's sources, its Rust build and the installed copy.</summary>
    public const long RecommendedFreeBytes = 40L << 30;
}
