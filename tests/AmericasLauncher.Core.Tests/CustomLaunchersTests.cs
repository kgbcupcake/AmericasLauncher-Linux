// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using AmericasLauncher.Models;
using AmericasLauncher.Services;
using Xunit;

namespace AmericasLauncher.Core.Tests;

/// <summary>Launchers the player adds to Play > Launchers: how each kind of file is started.</summary>
public sealed class CustomLaunchersTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("al-launchers-").FullName;

    public void Dispose() => Directory.Delete(_root, recursive: true);

    private string Make(string name, bool executable = false)
    {
        var path = Path.Combine(_root, name);
        File.WriteAllText(path, "x");
        if (executable && !OperatingSystem.IsWindows())
            File.SetUnixFileMode(path, File.GetUnixFileMode(path) | UnixFileMode.UserExecute);
        return path;
    }

    private static ProcessStartInfo? Start(string path, string args, out string problem, Func<string, string?>? findTool = null) =>
        CustomLaunchers.StartInfo(new CustomLauncher { Name = "Mine", Path = path, Arguments = args }, onWindows: false,
            findTool ?? (t => "/usr/bin/" + t),
            (exe, a, folder) => new ProcessStartInfo("umu-run") { ArgumentList = { exe, a }, WorkingDirectory = folder }, out problem);

    [Fact]
    public void A_windows_exe_goes_through_the_windows_start()
    {
        var exe = Make("vodka-launcher.exe");
        var psi = Start(exe, "--gui", out _)!;
        Assert.Equal("umu-run", psi.FileName);
        Assert.Equal([exe, "--gui"], psi.ArgumentList);
        Assert.Equal(_root, psi.WorkingDirectory);
    }

    [Fact]
    public void A_script_without_execute_bit_runs_with_its_interpreter()
    {
        var script = Make("start.sh");
        var psi = Start(script, "one \"two words\"", out _)!;
        Assert.Equal("/usr/bin/bash", psi.FileName);
        Assert.Equal([script, "one", "two words"], psi.ArgumentList);
        Assert.False(CustomLaunchers.NeedsExecuteBit(script));
    }

    [Fact]
    public void A_missing_interpreter_is_reported()
    {
        Assert.Null(Start(Make("tool.py"), "", out var problem, _ => null));
        Assert.Contains("python3", problem);
    }

    [Fact]
    public void An_executable_program_runs_as_it_is()
    {
        if (OperatingSystem.IsWindows()) return;
        var app = Make("Thing.AppImage", executable: true);
        var psi = Start(app, "", out _)!;
        Assert.Equal(app, psi.FileName);
        Assert.Empty(psi.ArgumentList);
    }

    [Fact]
    public void A_program_that_may_not_run_is_allowed_on_request()
    {
        if (OperatingSystem.IsWindows()) return;
        var app = Make("Thing.AppImage");
        Assert.True(CustomLaunchers.NeedsExecuteBit(app));
        Assert.Null(Start(app, "", out var problem));
        Assert.Contains("may not be run", problem);
        Assert.True(CustomLaunchers.AllowExecute(app));
        Assert.False(CustomLaunchers.NeedsExecuteBit(app));
        Assert.NotNull(Start(app, "", out _));
    }

    [Fact]
    public void A_launcher_that_is_gone_is_reported()
    {
        Assert.Null(Start(Path.Combine(_root, "gone.exe"), "", out var problem));
        Assert.Contains("not there any more", problem);
    }
}
