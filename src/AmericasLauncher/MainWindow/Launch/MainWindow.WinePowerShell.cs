// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using AmericasLauncher.Controls;
using AmericasLauncher.Platform;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Set up PowerShell in Wine, in the ··· menu of a Windows launcher the player added (Linux only): some multiplayer
/// launchers run their setup and join steps as PowerShell scripts, which Wine and Proton cannot run on their own
/// (Services/WinePowerShell.cs). Kept from the SixM page, which was dropped with the other built-in MP launchers.
/// </summary>
public partial class MainWindow
{
    /// <summary>
    /// Windows PowerShell in the runners' Wine prefix (WinePowerShell): PowerShell 7 (asked first: Microsoft's MSI,
    /// about 100 MB, from GitHub), powershell.exe and Get-CimInstance through Wine's WMI. Returns true when it is ready.
    /// </summary>
    private async Task<bool> WinePowerShellAsync(string prefix, string title, Action<string> note)
    {
        if (WinePowerShell.Ready(prefix)) return true;
        try
        {
            if (!WinePowerShell.PwshInstalled(prefix))
            {
                var ask = string.Format(Localizer.T("{0} may run its steps as Windows PowerShell scripts, and the runners' Wine prefix has no PowerShell. Add it now? The launcher downloads Microsoft's PowerShell {1} ({2} MB, once) from GitHub and installs it into the prefix."),
                    title, WinePowerShell.Version, WinePowerShell.MsiMegabytes);
                if (await LocBox.Show(ask, title, MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return false;
                note(Localizer.T("Downloading PowerShell..."));
                var msi = await WinePowerShell.DownloadMsiAsync(SharedHttp, Path.Combine(Paths.Root, "powershell"),
                    (done, total) => note(Localizer.T("Downloading PowerShell...") + "  " + (total is > 0 ? $"{done * 100 / total}%" : $"{done / 1048576} MB")));
                note(Localizer.T("Installing PowerShell into the Wine prefix..."));
                CnfLog($"Installing PowerShell {WinePowerShell.Version} into the Wine prefix from {msi}");
                await WineRunAsync("msiexec.exe", $@"/quiet /i ""{Win(msi)}"" ENABLE_PSREMOTING=1 REGISTER_MANIFEST=1", Path.GetDirectoryName(msi)!, TimeSpan.FromMinutes(10));
                if (!WinePowerShell.PwshInstalled(prefix))
                    throw new InvalidOperationException(Localizer.T("PowerShell's installer finished, but pwsh.exe is not in the prefix."));
            }
            WinePowerShell.InstallFiles(prefix);
            await WineRegAsync(@"add ""HKCU\Software\Wine\DllOverrides"" /v powershell.exe /d native /f", Paths.Root);
            CnfLog("PowerShell is ready in the Wine prefix (powershell.exe and Get-CimInstance through Wine's WMI).");
            note("");
            return WinePowerShell.Ready(prefix);
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException or InvalidOperationException
                                      or System.Net.Http.HttpRequestException or TaskCanceledException)
        {
            note("");
            await LocBox.Show(Localizer.T("PowerShell was not added to the Wine prefix:") + " " + ex.Message, title, MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }
    }

    /// <summary>Runs Wine's reg.exe in the prefix with <paramref name="args"/>; a failure is only logged.</summary>
    private Task WineRegAsync(string args, string workDir) => WineRunAsync("reg.exe", args, workDir, TimeSpan.FromMinutes(2));

    /// <summary>Runs a Windows program in the prefix and waits for it (at most <paramref name="limit"/>); a failure is only logged.</summary>
    private async Task WineRunAsync(string exe, string args, string workDir, TimeSpan limit)
    {
        try
        {
            var psi = Platforms.Current.ExeStartInfo(exe, args, workDir);
            psi.RedirectStandardOutput = psi.RedirectStandardError = true;
            using var p = Process.Start(psi)!;
            var output = Task.WhenAll(p.StandardOutput.ReadToEndAsync(), p.StandardError.ReadToEndAsync());
            using var timeout = new CancellationTokenSource(limit);
            await p.WaitForExitAsync(timeout.Token);
            await output;
        }
        catch (Exception e) when (e is OperationCanceledException or System.ComponentModel.Win32Exception or InvalidOperationException)
        {
            CnfLog($"{exe} in the Wine prefix failed: " + e.Message);
        }
    }
}
