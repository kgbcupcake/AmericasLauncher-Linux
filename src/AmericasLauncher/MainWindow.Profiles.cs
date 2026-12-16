// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using System.IO;
using AmericasLauncher.Models;
using AmericasLauncher.Platform;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Home > Profiles: named ways to start the game (<see cref="PlayProfile"/>). A profile is saved from what is set
/// up right now; Play puts its runner, build, Game Settings and start tools in place and starts the game.
/// "--profile NAME" on the command line does the same.
/// </summary>
public partial class MainWindow
{
    /// <summary>The application menu's entry lists the profiles as right-click actions ("Play: NAME"): brought up to date.</summary>
    private void RefreshProfileMenu()
    {
        var names = _config.Profiles.Select(p => p.Name).ToList();
        _ = Task.Run(() => LinuxMenuEntry.Refresh(names));
    }

    private void RefreshProfiles()
    {
        if (ProfilesPanel == null) return;
        ProfilesPanel.Children.Clear();
        ProfilesEmptyText.IsVisible = _config.Profiles.Count == 0;
        foreach (var profile in _config.Profiles)
            ProfilesPanel.Children.Add(ProfileRow(profile));
    }

    /// <summary>The runner of a profile as the list names it: "Darner", or the runner's name on the Launch page.</summary>
    private string ProfileRunnerName(PlayProfile profile) =>
        profile.RunnerId == PlayProfile.DarnerId ? "Darner"
        : _launchProfiles.FirstOrDefault(p => p.Id == profile.RunnerId)?.Name ?? profile.RunnerId;

    private Control ProfileRow(PlayProfile profile)
    {
        var parts = new List<string> { ProfileRunnerName(profile) };
        if (profile.RunnerId == PlayProfile.DarnerId && profile.BuildSha.Length > 0)
            parts.Add(NvBuilds.Find(profile.BuildSha)?.Name ?? profile.BuildName);
        if (profile.ToolsText() is { Length: > 0 } tools) parts.Add(tools);

        var text = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        text.Children.Add(new TextBlock
        {
            Text = profile.Name, FontSize = 13.5, FontWeight = FontWeight.SemiBold, Foreground = Dialogs.Hex("#F8FAFC"),
            TextTrimming = TextTrimming.CharacterEllipsis
        });
        text.Children.Add(new TextBlock
        {
            Text = string.Join("  ·  ", parts), FontSize = 11.5, Foreground = Dialogs.Hex("#94A3B8"),
            TextTrimming = TextTrimming.CharacterEllipsis, Margin = new Thickness(0, 3, 0, 0)
        });

        Button Small(string label, string theme, string tip, Func<Task> click)
        {
            var button = new Button
            {
                Content = label, Theme = Dialogs.Theme(theme), Padding = new Thickness(12, 5, 12, 5), Margin = new Thickness(8, 0, 0, 0),
                VerticalAlignment = VerticalAlignment.Center, [ToolTip.TipProperty] = tip
            };
            button.Click += async (_, _) => await click();
            return button;
        }
        var buttons = new StackPanel { Orientation = Orientation.Horizontal };
        buttons.Children.Add(Small("Play", "PlayButton", "Puts this profile's runner, build, Game Settings and start tools in place and starts the game.",
            () => PlayProfileAsync(profile)));
        buttons.Children.Add(Small("Update", "SecondaryButton", "Saves what is set up right now into this profile.", () => UpdateProfileAsync(profile)));
        buttons.Children.Add(Small("Rename", "SecondaryButton", "Gives this profile another name.", () => RenameProfileAsync(profile)));
        buttons.Children.Add(Small("Delete", "SecondaryButton", "Deletes this profile. Builds and settings stay as they are.", () => DeleteProfileAsync(profile)));

        // The buttons under the text: beside it they left no room for the build's name.
        buttons.Margin = new Thickness(-8, 8, 0, 0);
        var grid = new StackPanel();
        grid.Children.Add(text);
        grid.Children.Add(buttons);
        return new Border
        {
            Background = Dialogs.Hex("#141822"), BorderBrush = Dialogs.Hex("#273145"), BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(8), Padding = new Thickness(12, 10), Margin = new Thickness(0, 0, 0, 6), Child = grid
        };
    }

    /// <summary>What is set up right now, for the runner <paramref name="runnerId"/>, written into <paramref name="profile"/>.</summary>
    private void FillProfile(PlayProfile profile, string runnerId)
    {
        profile.RunnerId = runnerId;
        profile.UseMangoHud = _config.UseMangoHud;
        profile.UseGameMode = _config.UseGameMode;
        profile.UseGamescope = _config.UseGamescope;
        profile.GamescopeArgs = _config.GamescopeArgs;
        profile.ProtonVersion = _config.ProtonVersion;
        profile.Switches = StartSwitches.From(_config);
        profile.BuildSha = profile.BuildName = "";
        profile.DarnerSettings = null;
        if (runnerId != PlayProfile.DarnerId) return;
        if (NvActiveBuild() is { } build) (profile.BuildSha, profile.BuildName) = (build.Sha256, build.Name);
        // Game Settings that are changed on screen but not saved belong to the profile too.
        if (_nvDirty && NvSettingsBody.IsEnabled) NvSaveSettings_Click(this, new RoutedEventArgs());
        try
        {
            var file = NvSettingsPath();
            if (File.Exists(file)) profile.DarnerSettings = File.ReadAllText(file);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* the profile leaves Game Settings as they are */ }
    }

    /// <summary>True (after saying so) while a background preload has another build in the game folder: a profile saved now would keep that one.</summary>
    private async Task<bool> ProfilesWaitForPreloadAsync()
    {
        if (!_nvQueueRunning) return false;
        await LocBox.Show("A shader preload is running on the Darner page. Wait for it to finish, or press Stop there, then save the profile.",
            "Profiles", MessageBoxButton.OK, MessageBoxImage.Information);
        return true;
    }

    internal async void ProfileSave_Click(object? sender, RoutedEventArgs e)
    {
        if (await ProfilesWaitForPreloadAsync()) return;
        // Every runner on the Runners page, installed or not: Play says what is missing when the profile is started.
        // The installed ones first, so the first choice is one that can start the game.
        var runners = new List<(string Id, string Name, bool Installed)>();
        if (NvidiaNavButton.IsVisible) runners.Add((PlayProfile.DarnerId, "Darner", NvidiaInstalled));
        runners.AddRange(_launchProfiles.Select(p => (p.Id, p.Name, RunnerInstalled(p))));
        runners = runners.OrderBy(r => r.Installed ? 0 : 1).ToList();
        if (runners.Count == 0)
        {
            await LocBox.Show("Install a runner first: a profile is saved from a setup that can start the game.", "Profiles",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var name = new TextBox
        {
            Text = "", Background = Hex("#131823"), Foreground = Hex("#F8FAFC"), CaretBrush = Hex("#F8FAFC"),
            BorderBrush = Hex("#2E3A52"), Padding = new Thickness(10, 8, 10, 8), FontSize = 13, MaxLength = 40
        };
        var runner = new ComboBox { Theme = Dialogs.Theme("ModernComboBox"), HorizontalAlignment = HorizontalAlignment.Stretch };
        foreach (var (id, shown, _) in runners) runner.Items.Add(new ComboBoxItem { Content = shown, Tag = id });
        runner.SelectedIndex = 0;
        var ok = false;
        var win = NewDialog("New profile", 460, 330);
        var save = new Button { Content = "Save", Theme = Dialogs.Theme("PatriotBlueButton"), Padding = new Thickness(22, 8, 22, 8), IsDefault = true, Margin = new Thickness(0, 0, 10, 0) };
        var cancel = new Button { Content = "Cancel", Theme = Dialogs.Theme("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        save.Click += (_, _) => { ok = true; win.Close(); };
        cancel.Click += (_, _) => win.Close();
        win.Content = DialogLayout(new Control[]
        {
            Txt("Name:"), name, Txt("Runner:"), runner,
            Txt("The profile keeps what is set up right now: the start tools of Settings > Linux and, for Darner, the build in use and its Game Settings.", 12, "#94A3B8")
        }, save, cancel);
        win.Opened += (_, _) => name.Focus();
        await Dialogs.ShowAsync(win, this);
        var chosen = (name.Text ?? "").Trim();
        if (!ok || chosen.Length == 0 || (runner.SelectedItem as ComboBoxItem)?.Tag is not string runnerId) return;
        if (PlayProfile.Find(_config.Profiles, chosen) != null)
        {
            await LocBox.Show($"There is a profile named \"{chosen}\" already. Press Update on it, or choose another name.", "Profiles",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var profile = new PlayProfile { Name = chosen };
        FillProfile(profile, runnerId);
        _config.Profiles.Add(profile);
        _configService.Save(_config);
        RefreshProfiles();
        RefreshProfileMenu();
    }

    private async Task UpdateProfileAsync(PlayProfile profile)
    {
        if (await ProfilesWaitForPreloadAsync()) return;
        if (await LocBox.Show($"Save what is set up right now into \"{profile.Name}\"?", "Profiles", MessageBoxButton.YesNo, MessageBoxImage.Question)
            != MessageBoxResult.Yes) return;
        FillProfile(profile, profile.RunnerId);
        _configService.Save(_config);
        RefreshProfiles();
        RefreshProfileMenu();
    }

    private async Task RenameProfileAsync(PlayProfile profile)
    {
        var name = (await AskText("Rename the profile", "Name:", profile.Name))?.Trim();
        if (string.IsNullOrEmpty(name) || name == profile.Name) return;
        if (PlayProfile.Find(_config.Profiles, name) is { } other && other != profile)
        {
            await LocBox.Show($"There is a profile named \"{name}\" already. Press Update on it, or choose another name.", "Profiles",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        profile.Name = name;
        _configService.Save(_config);
        RefreshProfiles();
        RefreshProfileMenu();
    }

    private async Task DeleteProfileAsync(PlayProfile profile)
    {
        if (await LocBox.Show($"Delete the profile \"{profile.Name}\"?", "Profiles", MessageBoxButton.YesNo, MessageBoxImage.Question)
            != MessageBoxResult.Yes) return;
        _config.Profiles.Remove(profile);
        _configService.Save(_config);
        RefreshProfiles();
        RefreshProfileMenu();
    }

    /// <summary>
    /// Puts a profile in place: start tools, and for Darner the build and its Game Settings; for another runner, it is
    /// chosen on the Launch page. Null when all is in place, else why not (nothing is started then).
    /// </summary>
    private async Task<string?> ApplyProfileAsync(PlayProfile profile)
    {
        if (GameRunningHere || _nvidiaBusy || _nvidiaRunning) return "Stop the game (or the preload) first.";
        RunnerProfile? runner = null;
        RunnerBuild? build = null;
        if (profile.RunnerId == PlayProfile.DarnerId)
        {
            if (profile.BuildSha.Length > 0)
            {
                build = NvBuilds.Find(profile.BuildSha);
                if (build == null) return $"Its build \"{profile.BuildName}\" is no longer kept. Choose a build on the Darner page and press Update on the profile.";
            }
            else if (!NvidiaInstalled) return "darner.exe is not installed yet. Click Install on the Darner page.";
        }
        else
        {
            runner = _launchProfiles.FirstOrDefault(p => p.Id == profile.RunnerId);
            if (runner == null) return $"There is no runner \"{profile.RunnerId}\" any more.";
            if (!RunnerInstalled(runner)) return $"{runner.Name} is not installed.";
        }

        if (!string.IsNullOrWhiteSpace(profile.ProtonVersion) && OperatingSystem.IsLinux() &&
            LinuxPlatform.ResolveProtonDir(profile.ProtonVersion, LinuxPlatform.InstalledProtons()) == null)
            return $"Its Proton \"{profile.ProtonVersion}\" is no longer on this PC. Install it in Settings > Linux > Manage Proton, or press Update on the profile.";

        // The start tools last: a profile that cannot be put in place (its build was not switched to, its Game
        // Settings could not be written) leaves them as they were.
        void ApplyTools()
        {
            _config.UseMangoHud = profile.UseMangoHud;
            _config.UseGameMode = profile.UseGameMode;
            _config.UseGamescope = profile.UseGamescope;
            _config.GamescopeArgs = profile.GamescopeArgs;
            if (profile.ProtonVersion != null) _config.ProtonVersion = profile.ProtonVersion;
            profile.Switches?.ApplyTo(_config);
            _configService.Save(_config);
            InitLinuxSettings();
        }

        if (runner != null)
        {
            RunnerBox.SelectedItem = runner;
            ApplyTools();
            return null;
        }
        if (build != null && !(NvidiaInstalled && NvBuilds.ActiveFor(NvidiaExe) == build))
        {
            await NvUseBuildAsync(build);
            if (!(NvidiaInstalled && NvBuilds.ActiveFor(NvidiaExe) == build)) return $"The build \"{build.Name}\" was not put in use.";
        }
        if (profile.DarnerSettings != null)
        {
            try
            {
                var file = NvSettingsPath();
                Directory.CreateDirectory(Path.GetDirectoryName(file)!);
                if (!File.Exists(file) || File.ReadAllText(file) != profile.DarnerSettings)
                {
                    File.WriteAllText(file + ".part", profile.DarnerSettings);
                    File.Move(file + ".part", file, overwrite: true);
                }
                LoadNvidiaSettings();
                _nvDirty = false;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                return "Its Game Settings could not be written: " + ex.Message;
            }
        }
        ApplyTools();
        return null;
    }

    private async Task PlayProfileAsync(PlayProfile profile)
    {
        if (await ApplyProfileAsync(profile) is { } problem)
        {
            await LocBox.Show($"\"{profile.Name}\" was not started. {problem}", "Profiles", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        StartProfile(profile);
    }

    /// <summary>Starts the game with the runner of a profile that is in place; the session that follows carries its name.</summary>
    private async void StartProfile(PlayProfile profile)
    {
        _sessionProfile = profile.Name;
        if (profile.RunnerId == PlayProfile.DarnerId)
        {
            NvidiaNavButton.IsChecked = true;
            NvidiaLog($"Profile: {profile.Name}");
            NvidiaFramegen_Click(this, new RoutedEventArgs());
            return;
        }
        LaunchNavButton.IsChecked = true;
        Log($"Profile: {profile.Name}");
        await LaunchGameAsync();
        if (_launchCts == null) _autoLaunch = null;   // it did not start (the log says why): the launcher stays open
    }
}
