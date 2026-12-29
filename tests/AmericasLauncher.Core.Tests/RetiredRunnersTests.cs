// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>
/// The runners the launcher used to list itself become the player's own on the first start of this version, when they
/// were installed: files, settings and the selection go with them; nothing else is touched.
/// </summary>
public sealed class RetiredRunnersTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("retired-runners-").FullName;

    public void Dispose() => Directory.Delete(_root, recursive: true);

    private string Runners => Path.Combine(_root, "runners");

    /// <summary>A source build in the launcher's own folder, as RunnerService.ExePath would find it.</summary>
    private string Built(string id)
    {
        var exe = Path.Combine(Runners, "sources", id, "target", "release", "victory.exe");
        Directory.CreateDirectory(Path.GetDirectoryName(exe)!);
        File.WriteAllText(exe, "MZ " + id);
        return exe;
    }

    private string? InstalledIn(RunnerProfile old)
    {
        var exe = Path.Combine(Runners, "sources", old.Id, "target", "release", "victory.exe");
        return File.Exists(exe) ? exe : null;
    }

    private LaunchOptionsStore Store() => LaunchOptionsStore.Load(Path.Combine(_root, "launch-options.json"));

    [Fact]
    public void An_installed_source_runner_keeps_its_files_settings_and_selection()
    {
        Built("revictory");
        var config = new AppConfig { SelectedRunnerId = "revictory" };
        config.RunnerGpu["revictory"] = "nvidia";
        config.PlayTime["revictory"] = new PlayTimeEntry { Name = "ReVIctory", Seconds = 3600 };
        config.FavoriteRunnerIds.Add("revictory");
        config.SaveProfiles.Add(new SaveProfile { RunnerId = "revictory", Name = "Main" });
        var store = Store();
        store.Set("revictory", new RunnerLaunchOptions { ExtraArgs = "--fast" });

        var log = RetiredRunners.Migrate(config, Runners, InstalledIn, store);

        var mine = Assert.Single(config.CustomRunners);
        Assert.StartsWith("custom-", mine.Id);
        Assert.Equal(("ReVIctory", "https://github.com/ReTerryDavis/ReVIctory.git"), (mine.Name, mine.GitUrl));
        Assert.Equal(["cargo build --locked --release -p victory"], mine.BuildCommands);
        Assert.Equal("run \"{gameExe}\" --execute", mine.LaunchArgs);
        // The build moved with it: nothing is downloaded or built again.
        Assert.True(File.Exists(Path.Combine(Runners, "sources", mine.Id, "target", "release", "victory.exe")));
        Assert.False(Directory.Exists(Path.Combine(Runners, "sources", "revictory")));
        Assert.Equal(mine.Id, config.SelectedRunnerId);
        Assert.Equal("nvidia", config.RunnerGpu[mine.Id]);
        Assert.False(config.RunnerGpu.ContainsKey("revictory"));
        Assert.Equal(3600, config.PlayTime[mine.Id].Seconds);
        Assert.Equal([mine.Id], config.FavoriteRunnerIds);
        Assert.Equal(mine.Id, config.SaveProfiles[0].RunnerId);
        Assert.Equal("--fast", store.Get(mine.Id)?.ExtraArgs);
        Assert.Contains(log, l => l.Contains("ReVIctory is now one of Your runners"));
        Assert.True(config.RetiredRunnersMigrated);
    }

    [Fact]
    public void A_runner_that_was_not_installed_or_was_removed_is_just_gone()
    {
        Built("sandbar");
        var config = new AppConfig { SelectedRunnerId = "sandbar" };
        config.HiddenRunnerIds.Add("sandbar");   // the player removed it from the launcher

        Assert.Empty(RetiredRunners.Migrate(config, Runners, InstalledIn, null));
        Assert.Empty(config.CustomRunners);
        Assert.True(File.Exists(Path.Combine(Runners, "sources", "sandbar", "target", "release", "victory.exe")));   // left alone
        Assert.True(config.RetiredRunnersMigrated);
    }

    [Fact]
    public void Leila_and_darner_are_copied_in_as_their_installed_release_and_the_players_folder_stays()
    {
        var leilaFolder = Path.Combine(_root, "Leila");
        var darnerFolder = Path.Combine(_root, "Darner");
        Directory.CreateDirectory(leilaFolder);
        Directory.CreateDirectory(darnerFolder);
        File.WriteAllText(Path.Combine(leilaFolder, "leila.exe"), "MZ leila");
        File.WriteAllText(Path.Combine(darnerFolder, "darner.exe"), "MZ darner");
        var config = new AppConfig { LeilaFolder = leilaFolder, LeilaTag = "v1.2", NvidiaFolder = darnerFolder, NvidiaTag = "v2026.12.20" };
        config.RunnerGpu["nvidia"] = "amd";   // "nvidia" is Darner's old id here, but means NVIDIA elsewhere: not moved

        RetiredRunners.Migrate(config, Runners, _ => null, null);

        Assert.Equal(["Leila", "Darner"], config.CustomRunners.Select(p => p.Name));
        foreach (var (profile, exe, tag) in new[] { (config.CustomRunners[0], "leila.exe", "v1.2"), (config.CustomRunners[1], "darner.exe", "v2026.12.20") })
        {
            Assert.Equal(exe, profile.Exe);
            Assert.Empty(profile.BuildCommands);
            Assert.Equal("", profile.LaunchArgs);
            Assert.Equal(["Git"], profile.Dependencies.Select(d => d.Name));   // nothing is built: no Rust
            var release = Path.Combine(Runners, "releases", profile.Id);
            Assert.True(File.Exists(Path.Combine(release, exe)));
            var state = File.ReadAllLines(Path.Combine(release, RunnerService.ReleaseStateFile));
            Assert.Contains($"tag={tag}", state);
            Assert.Contains($"exe={exe}", state);
            Assert.Contains("active=1", state);
        }
        Assert.True(File.Exists(Path.Combine(leilaFolder, "leila.exe")));
        Assert.True(File.Exists(Path.Combine(darnerFolder, "darner.exe")));
        Assert.Equal("amd", config.RunnerGpu["nvidia"]);
    }

    [Fact]
    public void An_old_custom_runner_slot_keeps_its_name_and_repository()
    {
        Built("custom2");
        var config = new AppConfig { CustomRunner2GitUrl = "https://github.com/someone/fork", CustomRunner3GitUrl = "https://github.com/x/y" };
        config.CustomRunnerNames["custom2"] = "My fork";

        RetiredRunners.Migrate(config, Runners, InstalledIn, null);

        var mine = Assert.Single(config.CustomRunners);   // custom3 has a URL but was never built
        Assert.Equal(("My fork", "https://github.com/someone/fork"), (mine.Name, mine.GitUrl));
        Assert.Equal(CustomRunnerDefaults.BuildCommands(), mine.BuildCommands);
        Assert.True(Directory.Exists(Path.Combine(Runners, "sources", mine.Id)));
    }

    [Fact]
    public void It_runs_once()
    {
        Built("revictory");
        var config = new AppConfig();
        RetiredRunners.Migrate(config, Runners, InstalledIn, null);
        Built("revictory");   // as if it were there again
        Assert.Empty(RetiredRunners.Migrate(config, Runners, InstalledIn, null));
        Assert.Single(config.CustomRunners);
    }
}
