// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// VISE into any runner: the newest official release (ViseBundle), installed by VISE's own installer, then checked
/// with its doctor. Portwatch's plugin mods and Leonida Exchange ask for it on a runner that does not have it yet.
/// </summary>
public partial class MainWindow
{
    private bool _viseBusy;

    /// <summary>
    /// Installs (or updates) VISE beside <paramref name="exeDir"/>, the folder of <paramref name="runnerName"/>'s exe.
    /// Returns true when VISE's installer finished. Its output goes to <paramref name="log"/> (the launcher log when null).
    /// </summary>
    internal async Task<bool> InstallViseAsync(string runnerName, string exeDir, Action<string>? log = null,
        ViseBundle.Release? selectedRelease = null)
    {
        log ??= line => Log("[VISE] " + line);
        if (_viseBusy) { log("VISE is already being installed. Wait until it has finished."); return false; }
        if (AnyGameRunning)
        {
            await LocBox.Show("Close the game first.", "VISE", MessageBoxButton.OK, MessageBoxImage.Information);
            return false;
        }
        var python = ModFindTool("python3") ?? ModFindTool("python");
        if (python == null)
        {
            const string missing = "VISE's installer is a Python 3 program, and Python 3 was not found. Install python3 from your distribution, then try again.";
            log(missing);
            await LocBox.Show(missing, "VISE", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }
        _viseBusy = true;
        var work = Directory.CreateTempSubdirectory("al-vise-").FullName;
        try
        {
            var release = selectedRelease ?? await ViseBundle.LatestAsync(NvidiaHttp);
            log($"Downloading VISE {release.Tag} (official Windows runner bundle, for Proton)...");
            var bundle = await ViseBundle.DownloadAsync(NvidiaHttp, release, work);
            log("Checked against the SHA-256 GitHub gives for it.");
            var bogdyMenu = ViseBundle.HasBundledViceHook(exeDir);
            if (bogdyMenu) log("Bogdy Menu's own ViceHook takes F4 and Insert from VISE: VISE's installer moves it into mods_disabled_external.");
            log($"Installing VISE {release.Tag} into {runnerName} ({exeDir})...");
            var code = await ProcessRunner.RunInteractiveAsync(ViseBundle.InstallStartInfo(python, bundle, exeDir, bogdyMenu), log, _ => { }, closeInput: true);
            if (code != 0)
            {
                log($"VISE's installer stopped (exit code {code}). Nothing it could not finish was left changed.");
                return false;
            }
            log("Checking the install (vise-manage doctor)...");
            await ProcessRunner.RunInteractiveAsync(ViseBundle.DoctorStartInfo(python, bundle, exeDir), log, _ => { }, closeInput: true);
            log($"VISE {release.Tag} is installed for {runnerName}. The game is started with xinput1_4=n,b so Wine loads it.");
            return true;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            log("VISE could not be installed: " + ex.Message);
            return false;
        }
        finally
        {
            _viseBusy = false;
            try { Directory.Delete(work, recursive: true); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* a temporary folder */ }
        }
    }
}
