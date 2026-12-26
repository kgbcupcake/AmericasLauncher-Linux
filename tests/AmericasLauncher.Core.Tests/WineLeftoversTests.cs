// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>Only a start.exe that Proton left behind (adopted by systemd) for a runner's exe is found.</summary>
public sealed class WineLeftoversTests
{
    private const string Vodka = "/home/u/.local/share/AmericasLauncher/prefix/drive_c/users/steamuser/AppData/Local/CNF-Vodka/vodka.exe";

    private static void Proc(string root, int pid, int ppid, string comm, params string[] args)
    {
        var dir = Path.Combine(root, pid.ToString());
        Directory.CreateDirectory(dir);
        File.WriteAllText(Path.Combine(dir, "cmdline"), string.Join('\0', args) + "\0");
        File.WriteAllText(Path.Combine(dir, "stat"), $"{pid} ({comm}) S {ppid} {pid} {pid} 0 -1 4194304");
        File.WriteAllText(Path.Combine(dir, "comm"), comm + "\n");
    }

    [Fact]
    public void An_orphaned_start_of_a_runner_is_found_and_a_running_one_is_not()
    {
        var root = Directory.CreateTempSubdirectory("proc-").FullName;
        try
        {
            Proc(root, 3408, 1, "systemd", "/usr/lib/systemd/systemd", "--user");
            Proc(root, 500, 1, "python3", "python3", "proton", "run");
            // Left behind 10 hours ago: adopted by the user's systemd.
            Proc(root, 672639, 3408, "start.exe", "start.exe", "/exec", Vodka, "run", @"C:\Games\game\game_scarlett_master.exe");
            // Adopted by init.
            Proc(root, 700, 1, "start.exe", "start.exe", "/exec", Vodka);
            // A game that runs: its parent is still Proton.
            Proc(root, 501, 500, "start.exe", "start.exe", "/exec", Vodka);
            // Another program's leftover is not ours to close.
            Proc(root, 800, 3408, "start.exe", "start.exe", "/exec", "/home/u/Games/other/bin/other.exe");
            // A start.exe with no program.
            Proc(root, 900, 3408, "start.exe", "start.exe", "/exec");

            var found = WineLeftovers.FindOrphanedStarts([Vodka], root);

            Assert.Equal([700, 672639], found.Order());
        }
        finally { Directory.Delete(root, recursive: true); }
    }

    [Fact]
    public void Nothing_is_found_without_runners()
    {
        Assert.Empty(WineLeftovers.FindOrphanedStarts([], "/proc"));
    }
}
