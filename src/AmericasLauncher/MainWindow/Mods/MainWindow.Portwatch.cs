// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Interactivity;
using System.Diagnostics;
using System.IO;
using AmericasLauncher.Controls;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// The Mods page hosts <see cref="PortwatchBrowser"/> inside the main window. Only the runners that
/// are really installed and whose mods or plugins folder is not a game, saves or launcher folder are offered. A mod the
/// launcher has an installer for is started with that installer when the player picks it; the catalog cannot supply a command.
/// </summary>
public partial class MainWindow
{
    private PortwatchBrowser? _portwatchBrowser;

    private bool ModInstallBusy => _keroseneBusy || _achBusy || _radioBusy || _menyooBusy || _trueKeysBusy || _wsBusy || _mfgBusy || _homesteadBusy || SaveBackupGameRunning;

    private async Task ShowPortwatchPageAsync()
    {
        if (_portwatchBrowser != null)
        {
            _portwatchBrowser.RefreshInstalled();
            return;
        }
        var browser = new PortwatchBrowser(PortwatchRunners, CheckPortwatchRunner, BuiltInInstalled, BuiltInRemoveAsync,
            installVise: runner => InstallViseAsync(runner.Name, Path.GetDirectoryName(runner.Exe)!),
            favourites: _config.PortwatchFavourites, saveFavourites: () => _configService.Save(_config),
            installBuiltIn: InstallPortwatchBuiltInAsync, runCreatorSetup: RunCreatorSetupAsync);
        _portwatchBrowser = browser;
        ModsView.FindControl<ContentControl>("PortwatchBrowserHost")!.Content = browser;
        InstalledModsView.FindControl<ContentControl>("PortwatchUpdatesHost")!.Content = browser.BuildUpdateControls();
        Activated += (_, _) => browser.RefreshInstalled();
        browser.InstallingChanged += installing => IsEnabled = !installing;
        browser.InstalledChanged += () => { if (InstalledModsView.IsVisible) RefreshInstalledModsCards(); };
        Closing += async (_, args) =>
        {
            if (!browser.IsBusy) { browser.Close(); return; }
            args.Cancel = true;
            browser.Close();
            await browser.Completion;
            Close();
        };
        await browser.InitializeAsync();
    }

    private async Task InstallPortwatchBuiltInAsync(string name)
    {
        if (ModInstallBusy)
        {
            await LocBox.Show("Wait for the current operation or game to finish.", "Mods", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        switch (name)
        {
            case "Menyoo DX12": await MenyooInstallAsync(); break;
            case "Kerosene": await KeroseneInstallAsync(null); break;
            case "World Smith": await WsInstallLatestAsync(); break;
            case "SumoNoir Achievements": await AchievementsInstallLatestAsync(); break;
            case "Custom Radio": await RadioRunAsync("/install"); break;
            case "MFG Unlocker": await MfgInstallLatestAsync(); break;
            case "Leonida Exchange": await LeonidaInstallAsync(null); break;
            default:
                if (ReleaseModCard(name) is { } card) await ReleaseModInstallAsync(card, update: false);
                break;
        }
        RefreshCnfPaths();
    }

    /// <summary>A release-mod card on the Mods page by its title (Modmee Character Editor, VarIable Weather Everywhere).</summary>
    private ReleaseModState? ReleaseModCard(string title) => _releaseMods.FirstOrDefault(s => s.Mod.Title == title);

    /// <summary>The runners a mod with its own installer in the launcher is installed in, found the way its Mods card finds them.</summary>
    private IReadOnlyList<string> BuiltInInstalled(string name) => name switch
    {
        "Menyoo DX12" => MenyooInstalled().Select(t => t.Name).ToList(),
        "Kerosene" => KeroseneInstalled().Select(t => t.Name).ToList(),
        "Custom Radio" => RadioInstalled().Select(t => t.Name).ToList(),
        "World Smith" => WsInstalledRunners().Select(WsRunnerName).ToList(),
        "SumoNoir Achievements" => AchievementsInstalledRunners().Select(AchievementsRunnerName).ToList(),
        "MFG Unlocker" => MfgInstalledRunners().Select(MfgRunnerName).ToList(),
        "Leonida Exchange" => LeonidaInstalled().Select(m => m.Runner).ToList(),
        _ => ReleaseModCard(name) is { } card ? ReleaseModInstalled(card.Mod).Select(t => t.Name).ToList() : []
    };

    /// <summary>Runs the Delete of that mod's own card (it asks first and says what it removes).</summary>
    private async Task BuiltInRemoveAsync(string name)
    {
        if (ModInstallBusy)
        {
            await LocBox.Show("Wait for the current operation or game to finish.", "Mods", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        switch (name)
        {
            case "Menyoo DX12": await MenyooRunAsync("uninstall"); break;
            case "Kerosene": await KeroseneDeleteAsync(); break;
            case "Custom Radio": await RadioRunAsync("/uninstall"); break;
            case "World Smith": WsDelete_Click(null, new RoutedEventArgs()); break;
            case "SumoNoir Achievements": await AchievementsDeleteAsync(); break;
            case "MFG Unlocker": MfgDelete_Click(null, new RoutedEventArgs()); break;
            case "Leonida Exchange": await LeonidaDeleteAsync(); break;
            default:
                if (ReleaseModCard(name) is { } card) await ReleaseModDeleteAsync(card);
                break;
        }
        RefreshCnfPaths();
    }

    /// <summary>The runner for a Portwatch build when nothing is busy and no copy of it runs, else null.</summary>
    private PortwatchRunner? CheckPortwatchRunner(string build)
    {
        if (ModInstallBusy) return null;
        var installed = PortwatchRunners();
        var runner = installed.FirstOrDefault(r => r.Build == build);
        if (runner == null) return null;
        // A runner started outside the launcher can be using the same mods folder.
        foreach (var other in installed)
        {
            if (other != runner && (runner.Mods == null || !runner.Mods.Equals(other.Mods, StringComparison.OrdinalIgnoreCase))) continue;
            try
            {
                if (Process.GetProcessesByName(Path.GetFileNameWithoutExtension(other.Exe)).Length > 0) return null;
            }
            catch (InvalidOperationException) { /* the list of processes could not be read: do not block */ }
        }
        return runner;
    }

    private static bool PwAtOrUnder(string path, string root)
    {
        try
        {
            var p = Path.GetFullPath(path).TrimEnd(Path.DirectorySeparatorChar);
            var r = Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar);
            var cmp = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
            return p.Equals(r, cmp) || p.StartsWith(r + Path.DirectorySeparatorChar, cmp);
        }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException) { return true; }
    }

    private IReadOnlyList<PortwatchRunner> PortwatchRunners()
    {
        var runners = new List<PortwatchRunner>();
        // A custom location must not turn a game, saves or launcher folder into a plugin destination.
        var guarded = new List<string?>
        {
            _config.GameFolder, string.IsNullOrWhiteSpace(_config.GameExe) ? null : Path.GetDirectoryName(_config.GameExe),
            Environment.GetEnvironmentVariable("LARP_DATA_DIR"), Environment.GetEnvironmentVariable("VICTORY_DATA_DIR"), Environment.GetEnvironmentVariable("DARNER_DATA_DIR"),
        };
        bool Protected(string target) =>
            guarded.Any(g => !string.IsNullOrWhiteSpace(g) && (PwAtOrUnder(target, g) || PwAtOrUnder(g, target)))
            || (PwAtOrUnder(target, AppContext.BaseDirectory) && !(Paths.IsPortable && PwAtOrUnder(target, Paths.DataHome)));

        // installed: the runner is there although its exe may not be (VODKA's folder, used by VODKA Linux).
        void Add(string build, string name, string exe, string? folder, bool installed = false)
        {
            if (!Path.IsPathFullyQualified(exe) || !Path.GetExtension(exe).Equals(".exe", StringComparison.OrdinalIgnoreCase) || !(installed || File.Exists(exe))) return;
            exe = Path.GetFullPath(exe);
            var bin = Path.GetDirectoryName(exe)!;
            // Plugins load from beside the executable; they need VISE there.
            var plugins = !Protected(Path.Combine(bin, "plugins")) && !Protected(Path.Combine(bin, "scripts"));
            if (folder != null && Protected(folder)) folder = null;
            // A runner without VISE is listed too: a mod that needs VISE offers to install it there first.
            if (folder == null && !plugins) return;
            runners.Add(new(build, name, exe, folder, plugins, UsedByFork: installed && !File.Exists(exe)));
        }

        // Portwatch calls LarpCity "cnf"; its "larp" entry is Smoothlarp, not Original CNF.
        foreach (var t in ModTargets())
        {
            var exe = Path.Combine(t.ExeDir, t.Exe);
            switch (t.Name)
            {
                case "Larpcity (Community)": Add("cnf", "LarpCity (Community)", exe, t.ModsDir); break;
                case "Larp More Better": Add("lmb", t.Name, exe, t.ModsDir); break;
                case "VODKA": Add("vodka", t.Name, exe, t.ModsDir, t.UsedByFork); break;
                case "Vodka-RDNA": Add("vodka-rdna", t.Name, exe, t.ModsDir, t.UsedByFork); break;
                // Portwatch spells Gimzzy's build "gimmzy".
                case "Gimzzy": Add("gimmzy", t.Name, exe, t.ModsDir); break;
                case "VIctory - Bogdy": Add("victory-bogdy", t.Name, exe, t.ModsDir); break;
                case "MiniXS": Add("minixs", t.Name, exe, t.ModsDir); break;
                // Original CNF does not load a generic mods folder: it needs a working plugin loader.
                case "Original CNF": Add("cnf-original", t.Name, exe, null); break;
            }
        }
        // A shared executable or plugin directory cannot be targeted independently.
        return runners.Where(r => runners.Count(x => x.Build == r.Build || string.Equals(x.Exe, r.Exe, StringComparison.OrdinalIgnoreCase)) == 1)
            .Select(r => runners.Any(x => x != r && string.Equals(Path.GetDirectoryName(x.Exe), Path.GetDirectoryName(r.Exe), StringComparison.OrdinalIgnoreCase)) ? r with { AllowPlugins = false } : r)
            .Where(r => r.Mods != null || r.AllowPlugins).ToList();
    }
}
