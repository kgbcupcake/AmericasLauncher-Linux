// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;
using Xunit;

namespace AmericasLauncher.Core.Tests;

/// <summary>
/// VODKA Linux runs from a folder that links to VODKA's (CNF-Vodka): mods go into VODKA's folder even when VODKA's own
/// vodka.exe is not there (VODKA was uninstalled, or never installed).
/// </summary>
public sealed class PortwatchForkRunnerTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("al-pwfork-").FullName;

    public void Dispose() => Directory.Delete(_root, recursive: true);

    private PortwatchRunner Vodka(bool usedByFork) =>
        new("vodka", "VODKA", Path.Combine(_root, "vodka.exe"), Path.Combine(_root, "mods"), UsedByFork: usedByFork);

    [Fact]
    public void A_folder_in_use_by_a_runner_based_on_it_is_installed_without_its_exe()
    {
        Assert.False(Vodka(usedByFork: false).Installed);
        Assert.True(Vodka(usedByFork: true).Installed);
        File.WriteAllText(Path.Combine(_root, "vodka.exe"), "MZ");
        Assert.True(Vodka(usedByFork: false).Installed);
        Assert.False(new PortwatchRunner("vodka", "VODKA", "vodka.exe", null, UsedByFork: true).Installed);   // not a full path
    }

    [Fact]
    public void Its_mods_go_into_the_base_runners_folder()
    {
        var dll = Vodka(usedByFork: true).Destination("mods/BriansMarina.dll");
        Assert.Equal(Path.Combine(_root, "mods", "BriansMarina.dll"), dll);
        Assert.Throws<IOException>(() => Vodka(usedByFork: false).Destination("mods/BriansMarina.dll"));
    }
}
