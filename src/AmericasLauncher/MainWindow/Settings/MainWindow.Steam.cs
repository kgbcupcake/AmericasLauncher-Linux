// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using AmericasLauncher.Controls;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Settings > Steam: Add to Steam writes a non-Steam shortcut to every Steam account on this PC.
///   - "The launcher": the shortcut opens the launcher, and the runner is picked inside it.
///   - a runner: the shortcut starts the launcher with --launch RUNNER (its checks, save guard, Now Playing and play
///     time run as on Play). Its name is "Americas Launcher - (RUNNER)" (or "GAME - (RUNNER)" with
///     Show the game's name in Steam on: Steam shows it to friends), and each runner gets its own shortcut.
///   - a runner with "Steam starts the runner itself" (upstream PR #1221, issue #972): the shortcut starts a script
///     (Services/SteamDirect.cs) with the command line, Wine prefix, settings and environment Play builds, so Steam
///     starts the game process itself and its overlay and recording reach it. The launcher is not involved in that
///     start. Offered for runners Play starts through LaunchService, not Larp Based ones (they have their own page).
/// Steam rewrites its shortcuts file while it runs, so it has to be closed while the shortcut is written.
/// </summary>
public partial class MainWindow
{
    private const string SteamCaption = "Add to Steam";

    /// <summary>A choice of Play in Steam starts: the launcher alone (Id ""), a runner profile, or a Larp Based runner.</summary>
    private sealed record SteamChoice(string Id, string Name, RunnerProfile? Profile, CnfRunner? Cnf)
    {
        public override string ToString() => Name;
    }

    private bool _steamFilling;

    /// <summary>The id --launch takes for a Larp Based runner (MainWindow.Preflight.cs, LarpLaunchRunner).</summary>
    private static string LarpLaunchId(CnfRunner runner) => runner switch
    {
        CnfRunner.Lmb => "lmb", CnfRunner.Vodka => "vodka", CnfRunner.VodkaRdna => "vodka-rdna", CnfRunner.Community => "larpcity",
        CnfRunner.Gimzzy => "gimzzy", CnfRunner.Bogdy => "bogdy", CnfRunner.MiniXs => "minixs", _ => "cnf",
    };

    /// <summary>
    /// A runner the direct start can start: one Play starts through LaunchService. Not a runner based on a Larp Based
    /// one (VODKA Linux): Play starts it from that runner's page, with its own run folder, data and pipeline cache
    /// (CNF-RUNNER\cache), which a LaunchService start does not use, so every pipeline would be built again.
    /// </summary>
    private static bool CanStartDirect(RunnerProfile? profile) =>
        profile != null && !IsLeila(profile) && !string.Equals(profile.Id, "nvidia", StringComparison.OrdinalIgnoreCase)
        && RunnerBase.RunnerOf(profile) == null;

    private List<SteamChoice> SteamChoices()
    {
        var choices = new List<SteamChoice> { new("", "The launcher (pick the runner in it)", null, null) };
        choices.AddRange(_launchProfiles.Where(p => RunnerInstalled(p) && !string.Equals(p.Id, "nvidia", StringComparison.OrdinalIgnoreCase))
            .Select(p => new SteamChoice(p.Id, p.Name, p, null)));
        choices.AddRange(Enum.GetValues<CnfRunner>().Where(CnfInstalledFor)
            .Select(c => new SteamChoice(LarpLaunchId(c), CnfDisplayName(c), null, c)));
        return choices;
    }

    private void FillSteamSettings()
    {
        if (SteamRunnerBox == null) return;
        _steamFilling = true;
        try
        {
            SteamRunnerBox.Items.Clear();
            var choices = SteamChoices();
            foreach (var choice in choices) SteamRunnerBox.Items.Add(choice);
            SteamRunnerBox.SelectedItem = choices.FirstOrDefault(c => string.Equals(c.Id, _config.SteamRunnerId, StringComparison.OrdinalIgnoreCase))
                                          ?? choices[0];
            SteamDirectToggle.IsChecked = _config.SteamDirect;
            SteamShowGameNameToggle.IsChecked = _config.SteamShowGameName;
        }
        finally { _steamFilling = false; }
        UpdateSteamText();
    }

    internal void SteamRunner_Changed()
    {
        if (_steamFilling || SteamRunnerBox.SelectedItem is not SteamChoice choice) return;
        _config.SteamRunnerId = choice.Id;
        _configService.Save(_config);
        UpdateSteamText();
    }

    internal void SteamShowGameName_Changed()
    {
        if (_steamFilling) return;
        _config.SteamShowGameName = SteamShowGameNameToggle.IsChecked == true;
        _configService.Save(_config);
        UpdateSteamText();
    }

    /// <summary>
    /// The first part of a runner's shortcut name: the game's own name only when the player turned that on, else
    /// "Americas Launcher". Steam shows the name to the player's friends and on their profile.
    /// </summary>
    private string SteamNamePrefix() => _config.SteamShowGameName ? SteamGameName() : "Americas Launcher";

    internal void SteamDirect_Changed()
    {
        if (_steamFilling) return;
        _config.SteamDirect = SteamDirectToggle.IsChecked == true;
        _configService.Save(_config);
        UpdateSteamText();
    }

    private void UpdateSteamText(string? result = null)
    {
        if (SteamText == null) return;
        var choice = SteamRunnerBox.SelectedItem as SteamChoice;
        var canDirect = CanStartDirect(choice?.Profile);
        SteamDirectRow.IsVisible = canDirect;
        var direct = canDirect && SteamDirectToggle.IsChecked == true;
        var steam = SteamShortcuts.SteamDir();
        SteamText.Text = result ?? (steam == null
            ? "Steam was not found on this PC (its folder in ~/.local/share/Steam, ~/.steam or the Flatpak)."
            : choice == null || choice.Id.Length == 0
                ? "The shortcut opens the launcher. Close Steam before you press Add to Steam."
                : direct
                    ? $"The shortcut starts {choice.Name} itself, as Play does now. Add it again after you change its settings. Close Steam first."
                    : $"The shortcut opens the launcher and starts {choice.Name} right away. Close Steam before you press Add to Steam.");
    }

    private string SteamGameName()
    {
        try
        {
            if (!string.IsNullOrWhiteSpace(_config.GameExe) && File.Exists(_config.GameExe)
                && GameIdentity.Detect(_config.GameExe, _config.GameFolder).Name is { Length: > 0 } name)
                return name;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        return "GTA VI";
    }

    private static string Quoted(string path) => "\"" + path + "\"";

    internal async void AddToSteam_Click()
    {
        var choice = SteamRunnerBox.SelectedItem as SteamChoice ?? new SteamChoice("", "The launcher", null, null);
        if (SteamShortcuts.SteamDir() is not { } steam)
        {
            await LocBox.Show("Steam was not found on this PC. Start Steam once and sign in, then try again.", SteamCaption,
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (SteamShortcuts.IsRunning())
        {
            await LocBox.Show("Steam is running. It rewrites its shortcuts while it runs, so close it first (Steam > Exit), then press Add to Steam again.",
                SteamCaption, MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        AddToSteamButton.IsEnabled = false;
        try
        {
            string exe, startDir, name, options = "";
            var note = "";
            if (_config.SteamDirect && CanStartDirect(choice.Profile) && choice.Profile is { } profile)
            {
                if (!RunnerInstalled(profile))
                {
                    await LocBox.Show($"{profile.Name} is not installed. Install it first.", SteamCaption, MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (string.IsNullOrWhiteSpace(_config.GameFolder) || string.IsNullOrWhiteSpace(_config.GameExe))
                {
                    await LocBox.Show("Choose the Game Folder and Game Exe in Settings first.", SteamCaption, MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                var start = await _launcher.PrepareStartAsync(profile, _config.GameFolder, _config.GameExe, Log,
                    options: _launchStore.Get(profile.Id) ?? new RunnerLaunchOptions(),
                    consoleMode: ConsoleModeFor(profile), gpu: GpuFor(profile), useRecommended: _config.UseRecommended,
                    saveDataRoot: SaveProfilePaths.SelectedDataRoot(_config, profile.Id));
                var script = SteamDirect.WriteScript(profile.Id, profile.Name, start);
                exe = Quoted(script);
                startDir = Quoted(start.WorkingDirectory is { Length: > 0 } dir ? dir : Path.GetDirectoryName(script)!);
                name = $"{SteamNamePrefix()} - ({profile.Name}, direct)";
                note = $"\n\nSteam starts {script}, which starts {profile.Name} as Play does now. The launcher does not open: its checks before a start, " +
                       "save protection, Now Playing and play time are skipped. Add it again after you change the runner's settings.";
                Log($"Steam: the shortcut starts {script}");
            }
            else
            {
                var program = SteamDirect.LauncherProgram();
                exe = Quoted(program);
                startDir = Quoted(Path.GetDirectoryName(program)!);
                if (choice.Id.Length == 0) name = "Americas Launcher";
                else
                {
                    name = $"{SteamNamePrefix()} - ({choice.Name})";
                    options = "--launch " + choice.Id;
                }
            }

            var icon = SteamDirect.LauncherIcon(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile));
            // A launcher shortcut for a runner replaces that runner's direct one (and its script goes), so the
            // library does not keep a start that is no longer wanted.
            var replaces = new List<string>();
            var oldScript = choice.Profile is { } runner ? SteamDirect.ScriptPath(runner.Id) : null;
            if (oldScript != null && !exe.Contains(oldScript, StringComparison.Ordinal)) replaces.Add(Quoted(oldScript));
            var result = await Task.Run(() => SteamShortcuts.AddShortcut(steam, exe, startDir, name, options, icon, replaces));
            if (oldScript != null && replaces.Count > 0 && result.Errors.Count == 0)
                try { File.Delete(oldScript); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
            var lines = new List<string>();
            if (result.Added > 0) lines.Add($"Added \"{name}\" to {result.Added} Steam account(s).");
            if (result.Updated > 0) lines.Add($"Updated \"{name}\" in {result.Updated} Steam account(s).");
            if (result.Added == 0 && result.Updated == 0 && result.Errors.Count == 0) lines.Add("No Steam account was found. Start Steam once and sign in.");
            lines.AddRange(result.Errors);
            var text = string.Join("\n", lines) + (result.Added + result.Updated > 0 ? note : "");
            UpdateSteamText(lines.FirstOrDefault());
            await LocBox.Show(text, SteamCaption, MessageBoxButton.OK,
                result.Errors.Count > 0 ? MessageBoxImage.Warning : MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            await LocBox.Show("The shortcut could not be added: " + ex.Message, SteamCaption, MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally { AddToSteamButton.IsEnabled = true; }
    }
}
