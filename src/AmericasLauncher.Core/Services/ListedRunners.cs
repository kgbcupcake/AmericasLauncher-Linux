// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Models;

namespace AmericasLauncher.Services;

/// <summary>A runner the launcher lists on the Runners page for the user to add themselves. Never added, selected or installed on its own.</summary>
/// <param name="Description">The card's text: what it is, honestly, in a sentence or two.</param>
/// <param name="LinuxOnly">Listed on Linux only (its build script and tuning are for Linux and Proton).</param>
public sealed record ListedRunner(
    string Name, string GitUrl, string Description, IReadOnlyList<string> BuildCommands, string Exe, string LaunchArgs,
    string BasedOn, bool LinuxOnly)
{
    /// <summary>The repository without scheme and ".git" ("git.gtahub.st/owner/name"), as RunnerProfile.RepoLabel shows it.</summary>
    public string RepoLabel => new RunnerProfile { GitUrl = GitUrl }.RepoLabel;

    /// <summary>The card's small heading: its base runner, and "Linux only" for one listed on Linux alone.</summary>
    public string Tag => (RunnerBase.RunnerFor(BasedOn) is { } based ? "BASED ON " + RunnerBase.NameOf(based).ToUpperInvariant() : "OWN RUNNER")
                         + (LinuxOnly ? " · LINUX ONLY" : "");
}

/// <summary>
/// Runners listed on the Runners page, opt-in. Adding one makes an ordinary custom runner ("custom-" + a new id) with
/// these values, so it is installed, built, run (its CNF-custom-&lt;id&gt; run folder, its base runner's saves, mods and
/// settings page) and removed exactly like a repository the user added by URL. A listed runner the user already has as
/// a custom runner (the same repository, with or without ".git" or a trailing slash) is not listed: their own entry is
/// the one entry, and nothing of it is changed.
/// </summary>
public static class ListedRunners
{
    public static readonly ListedRunner VodkaLinux = new(
        Name: "VODKA Linux",
        GitUrl: "https://git.gtahub.st/googlebing/Vodka_Linux",
        Description: "VODKA tuned for Linux and Proton: translators on the fast cores, the graphics heap in card memory, " +
                     "v0.9.1 frame pacing. Installs the tested profile-guided build.",
        // linux/fetch-release.sh installs the latest release's checksum-verified PGO vodka.exe and shader-replace, and
        // builds from source with cargo xwin itself when the checkout's code differs from that release.
        BuildCommands: ["bash linux/fetch-release.sh"],
        Exe: "target/x86_64-pc-windows-msvc/release/vodka.exe",
        LaunchArgs: "run \"{gameExe}\" --execute",
        BasedOn: RunnerBase.Vodka,
        LinuxOnly: true);

    /// <summary>VODKA Continued: its releases have vodka-continued-win64.zip (vodka-continued.exe), checked against SHA256SUMS.txt.</summary>
    public static readonly ListedRunner VodkaContinued = new(
        Name: "VODKA Continued",
        GitUrl: "https://git.gtahub.st/ClemEsBot1/vodka-continued",
        Description: "A maintained version of VODKA, with lower memory use and a new launcher of its own. " +
                     "Installs its newest ready-made release.",
        // Install takes the release (RunnerService.InstallLatestReleaseAsync); this builds it only when there is none.
        BuildCommands: CustomRunnerDefaults.BuildCommands(),
        Exe: @"target\release\vodka-continued.exe",
        LaunchArgs: CustomRunnerDefaults.LaunchArgs,
        BasedOn: RunnerBase.Vodka,
        LinuxOnly: false);

    /// <summary>Tequila: its releases have tequila-win64.zip (tequila.exe and its shader-replace folder), checked against SHA256SUMS.txt.</summary>
    public static readonly ListedRunner Tequila = new(
        Name: "Tequila",
        GitUrl: "https://github.com/recompdev/tequila",
        Description: "Based on VODKA, focused on clean visuals, smooth frame pacing and stability on NVIDIA RTX cards. " +
                     "Has a launcher of its own. Installs its newest ready-made release.",
        BuildCommands: CustomRunnerDefaults.BuildCommands(),
        Exe: @"target\release\tequila.exe",
        LaunchArgs: CustomRunnerDefaults.LaunchArgs,
        BasedOn: RunnerBase.Vodka,
        LinuxOnly: false);

    public static readonly IReadOnlyList<ListedRunner> All = [VodkaLinux, VodkaContinued, Tequila];

    /// <summary>"https://Host/Owner/Name.git/" and "host/owner/name" are the same repository: no scheme, ".git" or trailing slash, any case.</summary>
    public static string RepoKey(string? url)
    {
        var key = (url ?? "").Trim();
        var scheme = key.IndexOf("://", StringComparison.Ordinal);
        if (scheme >= 0) key = key[(scheme + 3)..];
        key = key.TrimEnd('/');
        if (key.EndsWith(".git", StringComparison.OrdinalIgnoreCase)) key = key[..^4].TrimEnd('/');
        return key.ToLowerInvariant();
    }

    public static bool SameRepository(string? a, string? b) => RepoKey(a) is { Length: > 0 } key && key == RepoKey(b);

    /// <summary>The user's runner for this repository (any branch), or null when they have none.</summary>
    public static RunnerProfile? Existing(ListedRunner listed, IEnumerable<RunnerProfile> profiles) =>
        profiles.FirstOrDefault(p => p != null && p.IsCustom && SameRepository(p.GitUrl, listed.GitUrl));

    /// <summary>The listed runners to offer: for this platform, and not already one of the user's runners.</summary>
    public static IReadOnlyList<ListedRunner> Offered(IEnumerable<RunnerProfile> profiles, bool linux)
    {
        var list = profiles.ToList();
        return All.Where(r => (!r.LinuxOnly || linux) && Existing(r, list) == null).ToList();
    }

    /// <summary>A new custom runner with the listed values; <paramref name="dependencies"/> are the custom runner template's.</summary>
    public static RunnerProfile CreateProfile(ListedRunner listed, IEnumerable<Dependency> dependencies) => new()
    {
        Id = "custom-" + Guid.NewGuid().ToString("N"),
        Name = listed.Name,
        GitUrl = listed.GitUrl,
        Dependencies = dependencies.ToList(),
        BuildCommands = listed.BuildCommands.ToList(),
        Exe = listed.Exe,
        LaunchArgs = listed.LaunchArgs,
        BasedOn = listed.BasedOn,
        Notes = listed.Description,
    };
}
