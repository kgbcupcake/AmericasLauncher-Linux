// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using AmericasLauncher.Models;
using AmericasLauncher.Platform;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// The runner page for a custom runner based on VODKA or Vodka-RDNA (RunnerProfile.BasedOn): the page of its base runner,
/// but its own. Its name and repository, Play starts its own exe, Install builds it from its source, and its game options,
/// Performance switches, resolution and watchdog choice are kept under its own id. It shares the base runner's folder
/// (saves, mods, DLSS, FSR, Streamline, cache), so the saves and mods of that runner load in it.
/// </summary>
public partial class MainWindow
{
    /// <summary>The custom runner the page shows, or null when it shows one of the launcher's own (<see cref="CnfActive"/>).</summary>
    private RunnerProfile? _cnfCustom;

    /// <summary>The id of the custom runner whose game is running, null for one of the launcher's own.</summary>
    private string? _cnfRunningCustom;

    /// <summary>The save profile key of the shown runner: a custom runner's own id (as Library > Profiles has it), else "cnf-" + its key.</summary>
    private string CnfSaveProfileKey => RunnerGameData.ProfileKey(_cnfCustom?.Id, CnfRunnerKey);

    /// <summary>
    /// Where the shown runner's game keeps its data: what its Folder line, Profile pill and Game settings show and
    /// what Play passes (LARP_DATA_DIR). Throws as <see cref="SaveProfilePaths.SelectedDataRoot"/> does.
    /// </summary>
    private RunnerGameData.Target CnfGameData => RunnerGameData.Resolve(_config, _cnfCustom?.Id, CnfRunnerKey, CnfFolderPath);

    /// <summary><see cref="CnfGameData"/>, or null (with the reason) when its selected profile is missing or unsafe.</summary>
    private RunnerGameData.Target? TryCnfGameData(out string? error)
    {
        error = null;
        try { return CnfGameData; }
        catch (Exception ex) when (ex is InvalidDataException or IOException) { error = ex.Message; return null; }
    }

    /// <summary>Opens the page of a custom runner based on VODKA or Vodka-RDNA. False when it is based on none.</summary>
    private bool CnfSelectCustom(RunnerProfile profile)
    {
        if (RunnerBase.RunnerOf(profile) is not { } runner) return false;
        if (_cnfBusy) return true;   // an install is working: the page stays as it is
        CnfSelectRunner(runner);     // clears notes and any custom runner shown before
        _cnfCustom = profile;
        _cnfLatestTag = null;
        ShowCnfRunner();
        CnfNavButton.IsChecked = true;
        return true;
    }

    /// <summary>The folder a custom runner runs from (ForkRunFolder), beside its base runner's.</summary>
    private static string CustomRunFolder(RunnerProfile profile) => Path.Combine(Platforms.Current.RunnerLocalAppData, ForkRunFolder.FolderName(profile.Id));

    /// <summary>The replacement shaders its build made (target\shader-replace), or null when it made none.</summary>
    private static string? CustomShaderFolder(RunnerProfile profile) => RunnerService.ShaderFolder(profile);

    private static string CustomPageRepoUrl(RunnerProfile profile)
    {
        var url = (profile.GitUrl ?? "").Trim();
        return url.EndsWith(".git", StringComparison.OrdinalIgnoreCase) ? url[..^4] : url;
    }

    private string CustomPageDescription(RunnerProfile profile)
    {
        var baseName = RunnerBase.RunnerOf(profile) is { } runner ? RunnerBase.NameOf(runner) : "VODKA";
        return $"Your runner, from {profile.RepoLabel}. Install downloads its newest published release, or builds it from its source when the repository publishes none; Check for updates looks for something newer. " +
               $"Play starts its own {Path.GetFileName(profile.Exe.Replace('\\', '/'))} with the settings on this page, " +
               $"and with everything in {baseName}'s folder below: saves, mods, VISE and its plugins, DLSS, FSR and Streamline.";
    }

    private static string CustomPageStatus(RunnerProfile profile) => profile.HealthState switch
    {
        RunnerHealthState.UpdateAvailable => "Built. An update is available: click Install to build it.",
        RunnerHealthState.Broken => "Built, but its repository could not be reached.",
        _ => "Built from its source" + (string.IsNullOrWhiteSpace(profile.Branch) ? "." : $" ({profile.Branch}).")
    };

    /// <summary>
    /// Install on the page, as the Runners page does: the repository's newest published release when there is one,
    /// else its source (or its new commits), built. Stop install on Play > Runners stops it.
    /// </summary>
    private async Task CustomPageInstallAsync(RunnerProfile profile)
    {
        if (_cnfBusy || _cnfRunning || _installCts != null) return;
        var cts = new CancellationTokenSource();
        _installCts = cts;
        _installingId = profile.Id;
        _cnfBusy = true;
        _cnfNote = "Installing " + profile.Name + "...";
        UpdateCnfState();
        try
        {
            var ok = await _runners.InstallLatestReleaseAsync(profile, ReleaseHttp, CnfLog, cts.Token)
                ?? (_config.ReviewBeforeBuild
                    ? await _runners.BuildAsync(profile, _config, CnfLog, cts.Token)
                    : await _runners.InstallOrUpdateAsync(profile, _config, CnfLog, cts.Token));
            _cnfNote = ok ? null : "The install did not finish. Check the messages below.";
            if (ok) CnfLog("Done. " + profile.Name + " is ready to play.");
        }
        catch (OperationCanceledException) when (cts.IsCancellationRequested)
        {
            CnfLog($"[..] Stopped. {profile.Name} was not installed. Install starts again where it stopped.");
            _cnfNote = "Stopped.";
        }
        catch (Exception ex)
        {
            CnfLog("ERROR: " + ex.Message);
            _cnfNote = "The install did not finish. Check the messages below.";
        }
        finally
        {
            _installCts = null;
            _installingId = null;
            cts.Dispose();
            _cnfBusy = false;
            SyncCardInstallState(profile, RunnerInstalled(profile), checkedUpstream: true);
            UpdateCnfState();
        }
        await CheckAllRunnersHealthAsync();
        UpdateCnfState();
    }

    /// <summary>Check for updates on the page: whether the runner's repository has commits its build does not.</summary>
    private async Task CustomPageCheckAsync(RunnerProfile profile)
    {
        _cnfBusy = true;
        _cnfNote = "Checking for updates...";
        UpdateCnfState();
        try
        {
            await CheckAllRunnersHealthAsync();
            _cnfNote = profile.HealthState switch
            {
                RunnerHealthState.UpdateAvailable => "An update is available. Click Install to build it.",
                RunnerHealthState.Broken => "Its repository could not be reached.",
                RunnerHealthState.NotInstalled => "Not built yet. Click Install.",
                _ => "Up to date.",
            };
        }
        catch (Exception ex)
        {
            _cnfNote = "Could not check for updates: " + ex.Message;
        }
        finally
        {
            _cnfBusy = false;
            UpdateCnfState();
        }
    }
}
