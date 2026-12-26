// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>A runner's game found among the running processes by its exe and the two folders above it.</summary>
public sealed class GameProcessScanTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("proc-test-").FullName;

    public void Dispose() => Directory.Delete(_root, recursive: true);

    private const string Vodka = "/home/me/.local/share/AmericasLauncher/prefix/drive_c/users/steamuser/AppData/Local/CNF-Vodka/vodka.exe";

    [Theory]
    [InlineData(@"C:\users\steamuser\AppData\Local\CNF-Vodka\vodka.exe", true)]
    [InlineData(@"c:\USERS\steamuser\appdata\local\cnf-vodka\VODKA.EXE", true)]
    [InlineData(Vodka, true)]
    [InlineData(@"C:\users\steamuser\AppData\Local\CNF-Vodka-RDNA\vodka.exe", false)]
    [InlineData(@"C:\Games\vodka.exe", false)]
    [InlineData("vodka.exe", false)]
    [InlineData("/usr/bin/bash", false)]
    public void The_exe_and_two_folders_above_it_must_match(string arg, bool same) =>
        Assert.Equal(same, GameProcessScan.SameExe(arg, Vodka));

    [Fact]
    public void A_process_whose_command_starts_with_the_exe_is_found()
    {
        Directory.CreateDirectory(Path.Combine(_root, "self"));
        Directory.CreateDirectory(Path.Combine(_root, "100"));
        File.WriteAllText(Path.Combine(_root, "100", "cmdline"), "/usr/bin/bash\0-c\0true\0");
        Directory.CreateDirectory(Path.Combine(_root, "4242"));
        File.WriteAllText(Path.Combine(_root, "4242", "cmdline"), "C:\\users\\steamuser\\AppData\\Local\\CNF-Vodka\\vodka.exe\0run\0game.exe\0");

        var hit = GameProcessScan.Find([Vodka], _root);

        Assert.NotNull(hit);
        Assert.Equal(4242, hit!.Pid);
        Assert.Equal(Vodka, hit.Exe);
        Assert.Null(GameProcessScan.Find(["/x/y/CNF-Larp/bin/larp.exe"], _root));
    }
}
