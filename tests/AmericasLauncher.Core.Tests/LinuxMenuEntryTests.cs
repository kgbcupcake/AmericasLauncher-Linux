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
    public void An_entry_of_an_older_version_gets_the_action()
    {
        var updated = LinuxMenuEntry.Updated(Old, Exe)!;
        var lines = updated.Split('\n');
        Assert.Equal("Actions=PlaySelected;", lines[Array.IndexOf(lines, "StartupWMClass=AmericasLauncher") + 1]);
        Assert.DoesNotContain("Darner", updated);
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
        Assert.Contains("Exec=\"" + Starter + "\" --launch\n", updated);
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

    [Fact]
    public void Each_profile_gets_a_right_click_action_and_a_changed_list_replaces_them()
    {
        var entry = LinuxMenuEntry.Updated(Old, Exe, Starter)!;
        var two = LinuxMenuEntry.WithProfiles(entry, Starter, ["Evening", "Bench \"1440p\" 100% $HOME"]);
        Assert.Contains("\nActions=PlaySelected;Profile1;Profile2;\n", two);
        Assert.Contains("[Desktop Action Profile1]\nName=Play: Evening\nExec=\"" + Starter + "\" --profile \"Evening\"\n", two);
        Assert.EndsWith("Exec=\"" + Starter + "\" --profile \"Bench \\\"1440p\\\" 100%% \\$HOME\"\n", two);

        var one = LinuxMenuEntry.WithProfiles(two, Starter, ["Night"]);
        Assert.Contains("\nActions=PlaySelected;Profile1;\n", one);
        Assert.Contains("Name=Play: Night", one);
        Assert.DoesNotContain("Evening", one);
        Assert.DoesNotContain("Profile2", one);
        Assert.Contains("[Desktop Action PlaySelected]", one);

        // No profiles: the entry is as it was before any were added, and adding the same again changes nothing.
        Assert.Equal(entry, LinuxMenuEntry.WithProfiles(one, Starter, []));
        Assert.Equal(two, LinuxMenuEntry.WithProfiles(two, Starter, ["Evening", "Bench \"1440p\" 100% $HOME"]));
    }

    [Fact]
    public void The_menu_lists_eight_profiles_at_most_and_keeps_the_users_own_actions()
    {
        var mine = LinuxMenuEntry.Updated(Old, Exe, Starter)!.Replace("Actions=PlaySelected;", "Actions=Mine;PlaySelected;") + "\n[Desktop Action Mine]\nName=Mine\nExec=true\n";
        var many = LinuxMenuEntry.WithProfiles(mine, Starter, Enumerable.Range(1, 12).Select(n => "P" + n).ToList());
        Assert.Contains("Actions=Mine;PlaySelected;Profile1;Profile2;Profile3;Profile4;Profile5;Profile6;Profile7;Profile8;\n", many);
        Assert.DoesNotContain("Profile9", many);
        Assert.Contains("[Desktop Action Mine]\nName=Mine\nExec=true\n", many);
    }

    [Fact]
    public void An_entry_is_this_installs_own_by_what_it_starts()
    {
        Assert.True(LinuxMenuEntry.IsOwn(Old, Exe, null));
        Assert.True(LinuxMenuEntry.IsOwn(LinuxMenuEntry.Updated(Old, Exe, Starter)!, Exe, Starter));
        Assert.False(LinuxMenuEntry.IsOwn(Old, "/opt/al/AmericasLauncher", "/opt/al/start.sh"));
        Assert.False(LinuxMenuEntry.IsOwn("Exec=\"" + Exe + "\"\n", Exe, null));
    }

    /// <summary>The "Play with Darner" action of older versions goes; the user's own actions stay.</summary>
    [Fact]
    public void The_old_darner_action_is_taken_out()
    {
        const string withDarner = Old + "Actions=PlayDarner;PlaySelected;Mine;\n\n[Desktop Action PlayDarner]\nName=Play with Darner\n" +
            "Exec=\"" + Exe + "\" --launch darner\n\n[Desktop Action PlaySelected]\nName=Play with the runner chosen on the Launch page\n" +
            "Exec=\"" + Exe + "\" --launch\n\n[Desktop Action Mine]\nName=Mine\nExec=true\n";
        var updated = LinuxMenuEntry.Updated(withDarner.Replace(Old + "Actions", Old.TrimEnd('\n') + "\nActions"), Exe)!;
        Assert.DoesNotContain("Darner", updated);
        Assert.Contains("\nActions=PlaySelected;Mine;\n", updated);
        Assert.Contains("[Desktop Action Mine]\nName=Mine\nExec=true\n", updated);
        Assert.Null(LinuxMenuEntry.Updated(updated, Exe));   // nothing more to do

        // An entry whose only action was Darner's gets the launcher's own instead of an empty list.
        var only = Old.TrimEnd('\n') + "\nActions=PlayDarner;\n\n[Desktop Action PlayDarner]\nName=Play with Darner\nExec=\"" + Exe + "\" --launch darner\n";
        var fixedUp = LinuxMenuEntry.Updated(only, Exe)!;
        Assert.DoesNotContain("Darner", fixedUp);
        Assert.Contains("\nActions=PlaySelected;\n", fixedUp);
    }
}
