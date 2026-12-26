// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using AmericasLauncher.Models;
using AmericasLauncher.Platform;

namespace AmericasLauncher.Services;

/// <summary>How a launcher the player added (AppConfig.Launchers) is started.</summary>
internal static class CustomLaunchers
{
    /// <summary>Windows programs: run through Proton (umu-run) in the launcher's prefix on Linux.</summary>
    internal static bool IsWindowsProgram(string path) =>
        Path.GetExtension(path).ToLowerInvariant() is ".exe" or ".bat" or ".cmd" or ".msi";

    /// <summary>
    /// Linux: a file that is neither a Windows program nor a script the launcher can run with its interpreter, and that
    /// may not be run as it is (an AppImage or a program copied without its execute bit).
    /// </summary>
    internal static bool NeedsExecuteBit(string path)
    {
        if (OperatingSystem.IsWindows() || IsWindowsProgram(path) || Interpreter(path) != null) return false;
        return (File.GetUnixFileMode(path) & UnixFileMode.UserExecute) == 0;
    }

    /// <summary>Lets the owner run the file (chmod u+x). False when it cannot be changed.</summary>
    internal static bool AllowExecute(string path)
    {
        if (OperatingSystem.IsWindows()) return true;
        try
        {
            File.SetUnixFileMode(path, File.GetUnixFileMode(path) | UnixFileMode.UserExecute);
            return true;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return false; }
    }

    /// <summary>The interpreter of a script that need not be executable: bash for .sh, python3 for .py.</summary>
    private static string? Interpreter(string path) => Path.GetExtension(path).ToLowerInvariant() switch
    {
        ".sh" => "bash",
        ".py" => "python3",
        _ => null,
    };

    /// <summary>
    /// The start of <paramref name="launcher"/>, or null with the reason in <paramref name="problem"/>. Its own folder is
    /// the working folder. <paramref name="windowsStart"/> starts a Windows program on Linux (Proton, see
    /// IPlatform.ExeStartInfo); <paramref name="findTool"/> finds bash and python3.
    /// </summary>
    internal static ProcessStartInfo? StartInfo(CustomLauncher launcher, bool onWindows, Func<string, string?> findTool,
        Func<string, string, string, ProcessStartInfo> windowsStart, out string problem)
    {
        problem = "";
        var path = launcher.Path;
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
        {
            problem = $"{launcher.Name} is not there any more: {path}. Remove it and add it again.";
            return null;
        }
        var folder = Path.GetDirectoryName(path)!;
        var args = launcher.Arguments ?? "";

        if (onWindows)
            return new ProcessStartInfo(path, args) { WorkingDirectory = folder, UseShellExecute = true };

        if (IsWindowsProgram(path)) return windowsStart(path, args, folder);

        ProcessStartInfo psi;
        if (Interpreter(path) is { } name && !IsExecutable(path))
        {
            if (findTool(name) is not { } interpreter)
            {
                problem = $"{launcher.Name} is a script for {name}, which is not installed. Install it with your package manager.";
                return null;
            }
            psi = new ProcessStartInfo(interpreter) { ArgumentList = { path } };
        }
        else if (IsExecutable(path)) psi = new ProcessStartInfo(path);
        else
        {
            problem = $"{launcher.Name} may not be run as a program: {path}. Remove it and add it again to allow it.";
            return null;
        }
        psi.WorkingDirectory = folder;
        psi.UseShellExecute = false;
        foreach (var arg in CommandLine.Split(args)) psi.ArgumentList.Add(arg);
        return psi;
    }

    private static bool IsExecutable(string path) =>
        OperatingSystem.IsWindows() || (File.GetUnixFileMode(path) & UnixFileMode.UserExecute) != 0;
}
