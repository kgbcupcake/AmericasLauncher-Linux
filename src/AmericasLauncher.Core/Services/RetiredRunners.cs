// SPDX-License-Identifier: GPL-2.0-only
using System.Collections;
using System.IO;
using AmericasLauncher.Models;

namespace AmericasLauncher.Services;

/// <summary>
/// What "Add runner" and a community runner's Install start from: a repository built with cargo into victory.exe,
/// started with run "GAME" --execute. The player changes any of it in the Add runner dialog.
/// </summary>
public static class CustomRunnerDefaults
{
    public static List<Dependency> Dependencies() =>
    [
        new() { Name = "Git", WingetId = "Git.Git", Check = "command:git" },
        new()
        {
            Name = "Visual Studio Build Tools (C++)", WingetId = "Microsoft.VisualStudio.2022.BuildTools", Check = "vsbuildtools",
            WingetOverride = "--wait --passive --norestart --add Microsoft.VisualStudio.Workload.VCTools --includeRecommended",
        },
        new() { Name = "Rust (rustup)", WingetId = "Rustlang.Rustup", Check = "command:rustup" },
    ];

    public static List<string> BuildCommands() =>
    [
        "rustup toolchain install stable-x86_64-pc-windows-msvc --profile minimal",
        "cargo +stable-x86_64-pc-windows-msvc build --release --workspace",
    ];

    public const string Exe = @"target\release\victory.exe";
    public const string LaunchArgs = "run \"{gameExe}\" --execute";

    /// <summary>A profile with these values: the starting point of the Add runner dialog.</summary>
    public static RunnerProfile Template() => new()
    {
        Dependencies = Dependencies(), BuildCommands = BuildCommands(), Exe = Exe, LaunchArgs = LaunchArgs,
    };
}

/// <summary>
/// The runners this launcher used to list itself (ReVIctory, VIctory - SandBar, Leila, Darner, and the Custom Runner 1-3
/// slots). Runners now come from PortWatch's list or Add runner. Once, on the first start of this version, each one the
/// player had installed becomes one of their own runners, so nothing they set up is lost:
/// <list type="bullet">
/// <item>a runner in the launcher's own folders (sources\ID, releases\ID) has those folders renamed to its new id, and its
/// settings stored under the old id are moved with it;</item>
/// <item>Leila and Darner, downloaded into a folder the player picked, have that exe copied in as the installed release,
/// so they update like any other runner. The player's folder is left as it is.</item>
/// </list>
/// A runner that was not installed, or that the player had removed, is just gone.
/// </summary>
public static class RetiredRunners
{
    /// <param name="CopyFrom">For a runner kept outside the launcher's folders: the exe to copy in, or null.</param>
    /// <param name="Tag">The release that copy came from, when known.</param>
    /// <param name="MoveSettings">Settings kept under the old id are moved. Off for Darner: "nvidia" means NVIDIA elsewhere.</param>
    public sealed record Retired(string Id, string Name, string GitUrl, List<string> BuildCommands, string Exe, string LaunchArgs,
        string? CopyFrom = null, string Tag = "", bool MoveSettings = true);

    /// <summary>The retired runners the player had set up, read from their settings (nothing on disk is checked here).</summary>
    public static List<Retired> Candidates(AppConfig config)
    {
        List<string> VictoryBuild() => ["cargo build --locked --release -p victory"];
        var list = new List<Retired>
        {
            new("revictory", "ReVIctory", "https://github.com/ReTerryDavis/ReVIctory.git", VictoryBuild(), CustomRunnerDefaults.Exe,
                CustomRunnerDefaults.LaunchArgs),
            new("sandbar", "VIctory - SandBar", "https://github.com/SandBar-developer/VIctory-SandBar.git", VictoryBuild(),
                CustomRunnerDefaults.Exe, "play \"{gameExe}\""),
            // Both were started with no arguments: they find the game themselves.
            new("leila", "Leila", "https://github.com/tshadofr/Leila.git", [], "leila.exe", "",
                Folder(config.LeilaFolder, "leila.exe"), config.LeilaTag),
            new("nvidia", "Darner", "https://codefloe.com/TrustNo1/Darner.git", [], "darner.exe", "",
                Folder(config.NvidiaFolder, "darner.exe"), config.NvidiaTag, MoveSettings: false),
        };
        foreach (var (id, url) in new[] { ("custom", config.CustomRunnerGitUrl), ("custom2", config.CustomRunner2GitUrl),
                     ("custom3", config.CustomRunner3GitUrl) })
        {
            if (string.IsNullOrWhiteSpace(url)) continue;
            var name = config.CustomRunnerNames.TryGetValue(id, out var n) && !string.IsNullOrWhiteSpace(n) ? n
                : "Custom Runner " + (id == "custom" ? "1" : id[^1..]);
            list.Add(new(id, name, url.Trim(), CustomRunnerDefaults.BuildCommands(), CustomRunnerDefaults.Exe, CustomRunnerDefaults.LaunchArgs));
        }
        return list;
    }

    private static string? Folder(string folder, string exe) => string.IsNullOrWhiteSpace(folder) ? null : Path.Combine(folder, exe);

    /// <summary>The profile the old runner had, for <see cref="RunnerService"/>'s paths.</summary>
    public static RunnerProfile OldProfile(Retired r) => new()
    {
        Id = r.Id, Name = r.Name, GitUrl = r.GitUrl, BuildCommands = r.BuildCommands.ToList(), Exe = r.Exe, LaunchArgs = r.LaunchArgs,
    };

    /// <summary>
    /// Runs once (<see cref="AppConfig.RetiredRunnersMigrated"/>). <paramref name="installedExe"/> says where an old runner's
    /// exe is when it is installed in the launcher's folders (null when it is not). Returns what it did, for the log.
    /// The caller saves the settings and the launch options afterwards.
    /// </summary>
    public static List<string> Migrate(AppConfig config, string runnersRoot, Func<RunnerProfile, string?> installedExe,
        LaunchOptionsStore? launchOptions)
    {
        var done = new List<string>();
        if (config.RetiredRunnersMigrated) return done;
        config.CustomRunners ??= new();
        foreach (var r in Candidates(config))
        {
            if (config.HiddenRunnerIds.Contains(r.Id, StringComparer.OrdinalIgnoreCase)) continue;   // the player removed it
            var copy = r.CopyFrom is { } from && File.Exists(from) ? from : null;
            var exe = copy ?? installedExe(OldProfile(r));
            if (exe == null) continue;

            var profile = new RunnerProfile
            {
                Id = "custom-" + Guid.NewGuid().ToString("N"),
                Name = r.Name, GitUrl = r.GitUrl,
                Dependencies = r.BuildCommands.Count == 0
                    ? CustomRunnerDefaults.Dependencies().Where(d => d.Check == "command:git").ToList()
                    : CustomRunnerDefaults.Dependencies(),
                BuildCommands = r.BuildCommands.ToList(), Exe = r.Exe, LaunchArgs = r.LaunchArgs,
                BasedOn = RunnerBase.None, Notes = "Custom GitHub repository",
            };
            try
            {
                if (copy != null) CopyIn(copy, Path.Combine(runnersRoot, "releases", profile.Id), r, profile);
                else
                {
                    foreach (var kind in new[] { "sources", "releases" })
                    {
                        var old = Path.Combine(runnersRoot, kind, r.Id);
                        if (Directory.Exists(old)) Directory.Move(old, Path.Combine(runnersRoot, kind, profile.Id));
                    }
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                done.Add($"[!!] {r.Name} could not be moved to Your runners ({ex.Message}). Its files are where they were: add it again with Add runner.");
                continue;
            }

            config.CustomRunners.Add(profile);
            if (r.MoveSettings) MoveSettings(config, r.Id, profile.Id);
            if (Same(config.SelectedRunnerId, r.Id)) config.SelectedRunnerId = profile.Id;
            if (Same(config.SteamRunnerId, r.Id)) config.SteamRunnerId = profile.Id;
            if (r.MoveSettings && launchOptions?.Get(r.Id) is { } options) launchOptions.Set(profile.Id, options);
            done.Add($"[ok] {r.Name} is now one of Your runners" + (copy != null ? $" (its {r.Exe} was copied from {Path.GetDirectoryName(copy)})." : "."));
        }
        config.RetiredRunnersMigrated = true;
        return done;
    }

    private static bool Same(string? a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);

    /// <summary>The exe as the runner's installed release (<see cref="RunnerService.ReadRelease"/> reads it back).</summary>
    private static void CopyIn(string exe, string releaseDir, Retired r, RunnerProfile profile)
    {
        Directory.CreateDirectory(releaseDir);
        File.Copy(exe, Path.Combine(releaseDir, r.Exe), overwrite: false);
        File.WriteAllLines(Path.Combine(releaseDir, RunnerService.ReleaseStateFile),
        [
            $"tag={r.Tag}", $"exe={r.Exe}", $"asset={r.Exe}", "prerelease=0", "active=1", $"url={profile.GitUrl}",
        ]);
    }

    /// <summary>Every setting stored under the old runner id (keys of AppConfig's maps, entries of its id lists, save
    /// profiles) is moved to the new id. A value the new id already has is kept.</summary>
    internal static void MoveSettings(AppConfig config, string oldId, string newId)
    {
        foreach (var property in typeof(AppConfig).GetProperties().Where(p => p.CanRead))
        {
            switch (property.GetValue(config))
            {
                case IDictionary map when map.GetType().GetGenericArguments() is [{ } key, _] && key == typeof(string):
                    var found = map.Keys.Cast<string>().FirstOrDefault(k => Same(k, oldId));
                    if (found == null) break;
                    if (!map.Contains(newId)) map[newId] = map[found];
                    map.Remove(found);
                    break;
                case List<string> ids:
                    for (var i = 0; i < ids.Count; i++)
                        if (Same(ids[i], oldId)) ids[i] = newId;
                    break;
            }
        }
        foreach (var saveProfile in config.SaveProfiles.Where(s => Same(s.RunnerId, oldId))) saveProfile.RunnerId = newId;
    }
}
