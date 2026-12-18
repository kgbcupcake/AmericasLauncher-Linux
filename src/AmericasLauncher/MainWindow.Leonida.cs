// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using AmericasLauncher.Controls;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Mods page: Leonida Exchange (upstream v3.4.8). Install asks the runner, Update gives the installed runners the newest
/// release, Delete removes what the launcher installed and puts back what it replaced. The runners are the ones
/// upstream offers it for; VISE 0.6.0 comes with it, so nothing else has to be installed first.
/// </summary>
public partial class MainWindow
{
    private const string LeonidaTitle = "Leonida Exchange";
    /// <summary>Every runner it can be installed for: each one gets VISE first when it does not have it.</summary>
    private string[] LeonidaRunnerNames => ModTargets().Select(t => t.Name).ToArray();

    private bool _leonidaBusy;
    private string? _leonidaLatest;
    private ModCardHandles? _leonida;

    private List<ModTarget> LeonidaTargets() => ModTargetsWithExe().Where(t => LeonidaRunnerNames.Contains(t.Name)).ToList();

    private List<LeonidaPackage.Manifest> LeonidaInstalled() =>
        LeonidaRunnerNames.Select(LeonidaPackage.LoadManifest).OfType<LeonidaPackage.Manifest>().ToList();

    private void BuildLeonidaCard()
    {
        _leonida = BuildModCard(LeonidaTitle,
            "A stock market on the phone: buy and sell shares of the city's companies, follow the news and the charts. Runs on VISE: Install asks which runner it is for and puts the official VISE there first when the runner does not have it (Kerosene keeps working), then Leonida's own files, checked against their SHA-256. Delete removes Leonida's files and keeps VISE for your other mods; saves and LeonidaExchange.history are kept.",
            LeonidaPackage.PageUrl, () => LeonidaInstallAsync(null), () => LeonidaInstallAsync(LeonidaInstalled().Select(m => m.Runner).ToList()),
            LeonidaDeleteAsync);
        _modRefreshers.Add(RefreshLeonida);
        RefreshLeonida();
    }

    private void RefreshLeonida()
    {
        if (_leonida == null) return;
        var installed = LeonidaInstalled();
        _leonida.Install.IsEnabled = !_leonidaBusy;
        _leonida.Update!.IsEnabled = !_leonidaBusy && installed.Count > 0;
        _leonida.Delete.IsEnabled = !_leonidaBusy && installed.Count > 0;
        _leonida.Runners.Text = installed.Count == 0 ? Localizer.T("Not installed for any runner.")
            : string.Format(Localizer.T("Installed for: {0}"), string.Join(", ", installed.Select(m => $"{m.Runner} ({m.Tag})")));
        _leonida.Status.Text = _leonidaBusy ? Localizer.T("Working...") : ModLatestText(installed.FirstOrDefault()?.Tag, _leonidaLatest);
        _leonida.Status.IsVisible = _leonida.Status.Text.Length > 0;
    }

    /// <summary>Install (asks the runner) or Update (<paramref name="runners"/>, the installed ones) with the newest release.</summary>
    private async Task LeonidaInstallAsync(List<string>? runners)
    {
        if (_leonidaBusy) return;
        List<ModTarget> targets;
        if (runners == null)
        {
            var pick = await AskModInstallAsync("Install " + LeonidaTitle, LeonidaTargets(), ask: $"Which runner is {LeonidaTitle} for?");
            if (pick == null) return;
            targets = [pick.Value.Target];
        }
        else targets = LeonidaTargets().Where(t => runners.Contains(t.Name)).ToList();
        if (targets.Count == 0) return;
        if (AnyGameRunning)
        {
            await LocBox.Show("Close the game first.", LeonidaTitle, MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        _leonidaBusy = true;
        RefreshLeonida();
        var work = Directory.CreateTempSubdirectory("al-leonida-").FullName;
        var failures = new List<string>();
        try
        {
            var release = await LeonidaPackage.LatestAsync(NvidiaHttp);
            _leonidaLatest = release.Tag;
            Log($"[{LeonidaTitle}] Downloading {release.Tag}...");
            var package = await LeonidaPackage.DownloadAsync(NvidiaHttp, release, work);
            Log($"[{LeonidaTitle}] Downloaded and checked against its SHA-256 digest.");
            foreach (var t in targets)
            {
                try
                {
                    if (ViseBundle.InstalledVersion(t.ExeDir) is not { } vise || vise < new Version(0, 8, 0))
                    {
                        Log($"[{LeonidaTitle}] {t.Name} needs VISE 0.8 or newer: installing the official VISE first.");
                        if (!await InstallViseAsync(t.Name, t.ExeDir)) throw new InvalidOperationException("VISE was not installed. The log says why.");
                    }
                    await Task.Run(() => LeonidaPackage.Install(package, t.Name, t.ExeDir, release.Tag, line => Log($"[{LeonidaTitle}] {line}")));
                    Log($"[{LeonidaTitle}] {release.Tag} installed for {t.Name}. Start Story Mode and open the phone.");
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException or InvalidDataException or System.Text.Json.JsonException)
                {
                    Log($"[{LeonidaTitle}] {t.Name}: {ex.Message}");
                    failures.Add($"{t.Name}: {ex.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            failures.Add(ex.Message);
        }
        finally
        {
            try { Directory.Delete(work, recursive: true); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* temp folder */ }
            _leonidaBusy = false;
            RefreshLeonida();
        }
        if (failures.Count > 0)
            await LocBox.Show(LeonidaTitle + " could not be installed:\n\n" + string.Join("\n\n", failures), LeonidaTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
    }

    private async Task LeonidaDeleteAsync()
    {
        if (_leonidaBusy) return;
        var installed = LeonidaInstalled().Select(m => m.Runner).ToList();
        if (installed.Count == 0) return;
        if (AnyGameRunning)
        {
            await LocBox.Show("Close the game first.", LeonidaTitle, MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (await LocBox.Show($"Remove {LeonidaTitle} from: " + string.Join(", ", installed) +
                "? The files it added are deleted and the files it replaced are put back. Saves and LeonidaExchange.history are kept.",
                LeonidaTitle, MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return;
        var errors = new List<string>();
        foreach (var name in installed)
        {
            try { Log($"[{LeonidaTitle}] " + LeonidaPackage.Delete(name)); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { errors.Add($"{name}: {ex.Message}"); }
        }
        RefreshLeonida();
        if (errors.Count > 0)
            await LocBox.Show(string.Join("\n", errors), LeonidaTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
    }
}
