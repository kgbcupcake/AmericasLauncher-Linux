// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>Deleting a runner frees its source place all at once, so Update Source can install it again.</summary>
public sealed class RunnerFolderRemovalTests
{
    [Fact]
    public void A_removed_source_leaves_its_place_free_and_older_leftovers_are_cleared()
    {
        var sources = Directory.CreateTempSubdirectory("al-sources-").FullName;
        try
        {
            var vodka = Path.Combine(sources, "vodka");
            Directory.CreateDirectory(Path.Combine(vodka, ".git", "objects"));
            File.WriteAllText(Path.Combine(vodka, ".git", "objects", "pack"), "x");
            File.WriteAllText(Path.Combine(vodka, "README.md"), "x");
            // What an earlier removal could not delete yet.
            var leftover = Path.Combine(sources, ".al-removed-old-12345678");
            Directory.CreateDirectory(leftover);
            File.WriteAllText(Path.Combine(leftover, "f"), "x");
            var other = Path.Combine(sources, "darner");
            Directory.CreateDirectory(other);

            RunnerService.RemoveRunnerFolder(vodka);

            Assert.False(Directory.Exists(vodka));
            Assert.False(Directory.Exists(leftover));
            Assert.True(Directory.Exists(other));
            Assert.Equal(new[] { "darner" }, Directory.EnumerateFileSystemEntries(sources).Select(Path.GetFileName).ToArray());

            RunnerService.RemoveRunnerFolder(vodka);   // not there: nothing to do
        }
        finally { Directory.Delete(sources, recursive: true); }
    }
}

/// <summary>A source folder left by an uninstall that kept saves takes a fresh checkout beside them.</summary>
public sealed class KeptLeftoverTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("kept-leftover-").FullName;

    public void Dispose() => Directory.Delete(_root, recursive: true);

    [Fact]
    public void Only_kept_player_files_make_a_leftover()
    {
        Directory.CreateDirectory(Path.Combine(_root, "data", "profile"));
        File.WriteAllText(Path.Combine(_root, "data", "profile", "anything.bin"), "x");
        File.WriteAllText(Path.Combine(_root, "slot1.sav"), "x");
        Assert.True(AmericasLauncher.Services.RunnerCleanup.IsKeptLeftover(_root));

        File.WriteAllText(Path.Combine(_root, "Cargo.toml"), "x");
        Assert.False(AmericasLauncher.Services.RunnerCleanup.IsKeptLeftover(_root));
    }

    [Fact]
    public void A_git_checkout_is_never_a_leftover()
    {
        Directory.CreateDirectory(Path.Combine(_root, ".git"));
        Directory.CreateDirectory(Path.Combine(_root, "saves"));
        Assert.False(AmericasLauncher.Services.RunnerCleanup.IsKeptLeftover(_root));
    }
}
