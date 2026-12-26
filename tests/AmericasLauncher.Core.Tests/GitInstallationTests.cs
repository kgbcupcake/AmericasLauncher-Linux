// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>The launcher's git lookup, which every git command (download, update, health check) goes through.</summary>
public sealed class GitInstallationTests
{
    [Fact]
    public async Task Git_is_found_on_Linux_without_touching_the_registry()
    {
        if (OperatingSystem.IsWindows()) return;
        // Before: Registry.CurrentUser is null on Linux and the lookup threw NullReferenceException.
        var git = await GitInstallation.FindAsync(CancellationToken.None);
        Assert.NotNull(git);
        Assert.Equal("git", Path.GetFileName(git));
    }

    [Fact]
    public void A_colon_separated_path_is_searched_in_order()
    {
        var root = Directory.CreateTempSubdirectory();
        try
        {
            var first = Directory.CreateDirectory(Path.Combine(root.FullName, "a")).FullName;
            var second = Directory.CreateDirectory(Path.Combine(root.FullName, "b")).FullName;
            File.WriteAllText(Path.Combine(second, "git"), "");
            Assert.Equal(Path.Combine(second, "git"),
                GitInstallation.FindOnPath($"relative:{first}:{second}", ':', "git"));
            Assert.Null(GitInstallation.FindOnPath(first, ':', "git"));
            Assert.Null(GitInstallation.FindOnPath(null, ':', "git"));
        }
        finally { root.Delete(recursive: true); }
    }
}
