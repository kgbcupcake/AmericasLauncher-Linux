// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Services;

/// <summary>The programs that come with a runner but are not the runner: installers, crash handlers, updaters.</summary>
public static class HelperPrograms
{
    /// <summary>An installer, crash handler or updater that comes with a program.</summary>
    public static bool IsHelperExe(string name)
    {
        var n = name.ToLowerInvariant();
        return n.StartsWith("unins") || n.StartsWith("vc_redist") || n.Contains("setup") || n.Contains("installer")
               || n.Contains("crashpad") || n.Contains("crash_handler") || n.Contains("updater");
    }
}
