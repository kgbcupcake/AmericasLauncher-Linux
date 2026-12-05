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
        var updated = LinuxMenuEntry.Updated(Old, Exe)!;
        var lines = updated.Split('\n');
        Assert.Equal("Actions=PlayDarner;PlaySelected;", lines[Array.IndexOf(lines, "StartupWMClass=AmericasLauncher") + 1]);
        Assert.Contains("[Desktop Action PlayDarner]\nName=Play with Darner\nExec=\"" + Exe + "\" --launch darner\n", updated);
        Assert.EndsWith("[Desktop Action PlaySelected]\nName=Play with the runner chosen on the Launch page\nExec=\"" + Exe + "\" --launch\n", updated);
        Assert.StartsWith(Old.TrimEnd('\n'), updated);
    }

    [Fact]
    public void An_entry_that_has_actions_is_left_alone()
    {
        Assert.Null(LinuxMenuEntry.Updated(LinuxMenuEntry.Updated(Old, Exe)!, Exe));
        Assert.Null(LinuxMenuEntry.Updated(Old.Replace("Icon=", "Actions=Mine;\nIcon="), Exe));
    }

    [Fact]
    public void The_entry_of_another_install_is_left_alone()
    {
        Assert.Null(LinuxMenuEntry.Updated(Old, "/opt/americas-launcher/AmericasLauncher"));
        Assert.Null(LinuxMenuEntry.Updated("Name=No group\nExec=\"" + Exe + "\"\n", Exe));
    }

    [Fact]
    public void The_actions_key_goes_into_the_main_group_when_another_group_follows()
    {
        var updated = LinuxMenuEntry.Updated(Old + "[X-Other]\nKey=1\n", Exe)!;
        Assert.True(updated.IndexOf("Actions=", StringComparison.Ordinal) < updated.IndexOf("[X-Other]", StringComparison.Ordinal));
    }

    private const string Starter = "/home/someone/.local/opt/americas-launcher/start.sh";

    [Fact]
    public void An_entry_that_starts_the_program_itself_starts_through_the_start_script()
    {
        var updated = LinuxMenuEntry.Updated(Old, Exe, Starter)!;
        Assert.Contains("\nExec=\"" + Starter + "\"\n", updated);
        Assert.Contains("Exec=\"" + Starter + "\" --launch darner\n", updated);
        Assert.DoesNotContain(Exe, updated);
        // The entry v2.2.3 and v2.2.4 wrote: it has the actions, started with the program itself.
        var withActions = LinuxMenuEntry.Updated(Old, Exe)!;
        var moved = LinuxMenuEntry.Updated(withActions, Exe, Starter)!;
        Assert.Equal(withActions.Replace(Exe, Starter), moved);
        // Up to date: nothing left to do.
        Assert.Null(LinuxMenuEntry.Updated(moved, Exe, Starter));
        Assert.Null(LinuxMenuEntry.Updated(Old, "/opt/americas-launcher/AmericasLauncher", "/opt/americas-launcher/start.sh"));
    }

    [Fact]
    public void An_unquoted_Exec_is_moved_too()
    {
        var plain = "[Desktop Entry]\nExec=/opt/al/AmericasLauncher\nActions=Mine;\n";
        Assert.Equal("[Desktop Entry]\nExec=\"/opt/al/start.sh\"\nActions=Mine;\n", LinuxMenuEntry.Updated(plain, "/opt/al/AmericasLauncher", "/opt/al/start.sh"));
    }
}
