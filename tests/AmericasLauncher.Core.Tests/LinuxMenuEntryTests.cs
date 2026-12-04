// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

public sealed class LinuxMenuEntryTests
{
    private const string Exe = "/home/someone/.local/opt/americas-launcher/AmericasLauncher";

    private const string Old = """
        [Desktop Entry]
        Type=Application
        Name=Americas Launcher
        Exec="/home/someone/.local/opt/americas-launcher/AmericasLauncher"
        Icon=americas-launcher
        StartupWMClass=AmericasLauncher

        """;

    [Fact]
    public void An_entry_of_an_older_version_gets_the_two_actions()
    {
        var updated = LinuxMenuEntry.WithActions(Old, Exe)!;
        var lines = updated.Split('\n');
        Assert.Equal("Actions=PlayDarner;PlaySelected;", lines[Array.IndexOf(lines, "StartupWMClass=AmericasLauncher") + 1]);
        Assert.Contains("[Desktop Action PlayDarner]\nName=Play with Darner\nExec=\"" + Exe + "\" --launch darner\n", updated);
        Assert.EndsWith("[Desktop Action PlaySelected]\nName=Play with the runner chosen on the Launch page\nExec=\"" + Exe + "\" --launch\n", updated);
        Assert.StartsWith(Old.TrimEnd('\n'), updated);
    }

    [Fact]
    public void An_entry_that_has_actions_is_left_alone()
    {
        Assert.Null(LinuxMenuEntry.WithActions(LinuxMenuEntry.WithActions(Old, Exe)!, Exe));
        Assert.Null(LinuxMenuEntry.WithActions(Old.Replace("Icon=", "Actions=Mine;\nIcon="), Exe));
    }

    [Fact]
    public void The_entry_of_another_install_is_left_alone()
    {
        Assert.Null(LinuxMenuEntry.WithActions(Old, "/opt/americas-launcher/AmericasLauncher"));
        Assert.Null(LinuxMenuEntry.WithActions("Name=No group\nExec=\"" + Exe + "\"\n", Exe));
    }

    [Fact]
    public void The_actions_key_goes_into_the_main_group_when_another_group_follows()
    {
        var updated = LinuxMenuEntry.WithActions(Old + "[X-Other]\nKey=1\n", Exe)!;
        Assert.True(updated.IndexOf("Actions=", StringComparison.Ordinal) < updated.IndexOf("[X-Other]", StringComparison.Ordinal));
    }
}
