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

    /// <summary>The runner of a profile as the list names it: the runner's name on the Launch page.</summary>
    private string ProfileRunnerName(PlayProfile profile) =>
        _launchProfiles.FirstOrDefault(p => p.Id == profile.RunnerId)?.Name ?? profile.RunnerId;

    private Control ProfileRow(PlayProfile profile)
    {
        var parts = new List<string> { ProfileRunnerName(profile) };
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
        profile.UseGameMode = _config.UseGameMode;
        profile.UseGamescope = _config.UseGamescope;
        profile.GamescopeArgs = _config.GamescopeArgs;
        profile.ProtonVersion = _config.ProtonVersion;
        profile.Switches = StartSwitches.From(_config);
    }

    private async Task UpdateProfileAsync(PlayProfile profile)
    {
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
    /// Puts a profile in place: its start tools, and its runner chosen on the Launch page. Null when all is in place, else why not (nothing is started then).
    /// </summary>
    private string? ApplyProfile(PlayProfile profile)
    {
        if (GameRunningHere) return "Stop the game first.";
        var runner = _launchProfiles.FirstOrDefault(p => p.Id == profile.RunnerId);
        if (runner == null) return $"There is no runner \"{profile.RunnerId}\" any more.";
        if (!RunnerInstalled(runner)) return $"{runner.Name} is not installed.";

        if (!string.IsNullOrWhiteSpace(profile.ProtonVersion) && OperatingSystem.IsLinux() &&
            LinuxPlatform.ResolveProtonDir(profile.ProtonVersion, LinuxPlatform.InstalledProtons()) == null)
            return $"Its Proton \"{profile.ProtonVersion}\" is no longer on this PC. Install it in Settings > Linux > Manage Proton, or press Update on the profile.";

        // The start tools last: a profile that cannot be put in place leaves them as they were.
        void ApplyTools()
        {
            _config.UseGameMode = profile.UseGameMode;
            _config.UseGamescope = profile.UseGamescope;
            _config.GamescopeArgs = profile.GamescopeArgs;
            if (profile.ProtonVersion != null) _config.ProtonVersion = profile.ProtonVersion;
            profile.Switches?.ApplyTo(_config);
            _configService.Save(_config);
            InitLinuxSettings();
        }

        RunnerBox.SelectedItem = runner;
        ApplyTools();
        return null;
    }

    private async Task PlayProfileAsync(PlayProfile profile)
    {
        if (ApplyProfile(profile) is { } problem)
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
        LaunchNavButton.IsChecked = true;
        Log($"Profile: {profile.Name}");
        await LaunchGameAsync();
        if (_launchCts == null) _autoLaunch = null;   // it did not start (the log says why): the launcher stays open
    }
}
