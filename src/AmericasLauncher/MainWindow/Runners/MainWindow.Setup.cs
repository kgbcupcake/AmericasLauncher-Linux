// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using AmericasLauncher.Platform;
using System.IO;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

public partial class MainWindow
{
    // ---- Custom Runners: rename (Launch page, pencil on the card) -----------------------------------------------

    private void ApplyCustomRunnerNames()
    {
        foreach (var p in _profiles.Where(p => p.IsCustom))
            if (_config.CustomRunnerNames.TryGetValue(p.Id, out var name) && !string.IsNullOrWhiteSpace(name))
                p.Name = name;
    }

    internal async void RenameRunner_Click(object? sender, RoutedEventArgs e)
    {
        e.Handled = true;   // not a click on the card
        if (sender is not Button { Tag: RunnerProfile profile } || !profile.IsCustom) return;
        var name = await AskText("Rename runner", "Name for this Custom Runner:", profile.Name);
        if (name == null) return;
        name = name.Trim();
        if (name.Length == 0) return;
        if (name.Length > 40) name = name[..40];
        profile.Name = name;
        _config.CustomRunnerNames[profile.Id] = name;
        _configService.Save(_config);
        UpdateOneClickState();
    }

    /// <summary>A small window in the launcher's colours with one text box. Null when cancelled.</summary>
    private async Task<string?> AskText(string title, string label, string initial)
    {
        var box = new TextBox
        {
            Text = initial, Background = Hex("#131823"), Foreground = Hex("#F8FAFC"), CaretBrush = Hex("#F8FAFC"),
            BorderBrush = Hex("#2E3A52"), Padding = new Thickness(10, 8, 10, 8), FontSize = 13, MaxLength = 40
        };
        string? result = null;
        var win = NewDialog(title, 420, 190);
        var ok = new Button { Content = "OK", Theme = Dialogs.Theme("PatriotBlueButton"), Padding = new Thickness(22, 8, 22, 8), IsDefault = true, Margin = new Thickness(0, 0, 8, 0) };
        var cancel = new Button { Content = "Cancel", Theme = Dialogs.Theme("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        ok.Click += (_, _) => { result = box.Text; win.Close(); };
        cancel.Click += (_, _) => win.Close();
        win.Content = DialogLayout(new Control[] { Txt(label), box }, ok, cancel);
        win.Opened += (_, _) => { box.Focus(); box.SelectAll(); };
        await Dialogs.ShowAsync(win, this);
        return result;
    }

    private static IBrush Hex(string hex) => Dialogs.Hex(hex);

    private static TextBlock Txt(string text, double size = 13, string color = "#CBD5E1") => new()
    {
        Text = text, FontSize = size, Foreground = Hex(color), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 8)
    };

    private static Window NewDialog(string title, double width, double height) => Dialogs.NewWindow(title, width, height);

    private static Control DialogLayout(IEnumerable<Control> body, params Button[] buttons) => Dialogs.Layout(body, buttons);

    // ---- Home > Quick Play --------------------------------------------------------------------------------------

    private bool _oneClickUpdateReady;   // the button says "Update" (a check found something)

    private RunnerProfile? OneClickProfile =>
        string.IsNullOrEmpty(_config.OneClickRunnerId) ? null : _profiles.FirstOrDefault(p => p.Id == _config.OneClickRunnerId);

    /// <summary>True when the setup is Darner with one kept build chosen (not "whatever darner.exe is in the game folder").</summary>
    private bool OneClickHasBuild => OneClickProfile is { } p && IsNvidiaProfile(p) && _config.OneClickBuildSha.Length > 0;

    /// <summary>The Darner build of the setup; null when the setup names none, or when that build is no longer kept.</summary>
    private RunnerBuild? OneClickBuild => OneClickHasBuild ? NvBuilds.Find(_config.OneClickBuildSha) : null;

    /// <summary>The runner as Quick Play and New Setup name it: Darner is "Darner", with its build when one is chosen.</summary>
    private string OneClickRunnerName(RunnerProfile profile, RunnerBuild? build, string keptName = "")
    {
        if (!IsNvidiaProfile(profile)) return profile.Name;
        var name = build?.Name ?? keptName;
        return name.Length == 0 ? "Darner" : $"{Localizer.T("Darner build")}: {name}";
    }

    private void UpdateOneClickState()
    {
        if (OneClickInfoText == null) return;
        var p = OneClickProfile;
        var has = p != null;
        var nvidia = p != null && IsNvidiaProfile(p);
        OneClickInfoText.Text = has
            ? string.Format(Localizer.T("Runner: {0}. Check Update, Build, then Play."),
                OneClickRunnerName(p!, OneClickBuild, OneClickHasBuild ? _config.OneClickBuildName : ""))
            : "Set up once: pick a runner and its settings. After that it is just Check Update, Build and Play.";
        OneClickSetupButton.IsVisible = !(has);
        OneClickCheckButton.IsVisible = OneClickBuildButton.IsVisible = OneClickPlayButton.IsVisible = has;
        OneClickCheckButton.Content = _oneClickUpdateReady ? "Update" : "Check Update";
        OneClickBuildButton.IsEnabled = has && !nvidia;
        ToolTip.SetTip(OneClickBuildButton, nvidia ? "Darner has nothing to build: Update downloads darner.exe." : null);
        OneClickChangeButton.IsEnabled = has;
        OneClickDeleteButton.IsEnabled = has;
        if (!has) OneClickStatusText.Text = "";
        ApplyPlayLock();
    }

    internal void OneClickGear_Click(object? sender, RoutedEventArgs e) => OneClickMenu.IsOpen = !OneClickMenu.IsOpen;

    internal async void OneClickDelete_Click(object? sender, RoutedEventArgs e)
    {
        OneClickMenu.IsOpen = false;
        if (OneClickProfile == null) return;
        if (await LocBox.Show("Delete the Quick Play setup? Installed runners and their settings are kept.", "Delete Setup",
                MessageBoxButton.OKCancel, MessageBoxImage.Question) != MessageBoxResult.OK) return;
        _config.OneClickRunnerId = "";
        _config.OneClickBuildSha = _config.OneClickBuildName = "";
        _configService.Save(_config);
        _oneClickUpdateReady = false;
        UpdateOneClickState();
    }

    internal void OneClickChange_Click(object? sender, RoutedEventArgs e)
    {
        OneClickMenu.IsOpen = false;
        if (OneClickProfile is { } p) _ = ShowRunnerSettingsPopup(p, finishSetup: false);
    }

    /// <summary>New Setup: pick a runner, then its settings in a pop-up; Save finishes the setup.</summary>
    internal async void OneClickNewSetup_Click(object? sender, RoutedEventArgs e)
    {
        OneClickMenu.IsOpen = false;
        if (OneClickProfile != null &&
            await LocBox.Show("Start a new setup? It replaces the current one.", "New Setup", MessageBoxButton.OKCancel, MessageBoxImage.Question) != MessageBoxResult.OK)
            return;

        // The Darner builds that are kept come first (the one in use on top, as on the Darner page), each as its own
        // line; then the runners of the Launch page. Darner without a kept build is one line: Update downloads it.
        var choices = new List<(RunnerProfile Runner, RunnerBuild? Build)>();
        if (_profiles.FirstOrDefault(IsNvidiaProfile) is { } darner)
        {
            var active = NvActiveBuild();
            var builds = NvBuilds.Builds
                .OrderByDescending(b => b == active)
                .ThenByDescending(b => NvSortKey(b.Name), StringComparer.OrdinalIgnoreCase)
                .ToList();
            if (builds.Count == 0) choices.Add((darner, null));
            else choices.AddRange(builds.Select(b => (darner, (RunnerBuild?)b)));
        }
        choices.AddRange(_profiles.Where(p => !IsNvidiaProfile(p)).Select(p => (p, (RunnerBuild?)null)));

        var list = new ListBox
        {
            Background = Hex("#131823"), Foreground = Hex("#F8FAFC"), BorderBrush = Hex("#2E3A52"), FontSize = 13, Height = 260
        };
        foreach (var (runner, build) in choices)
            list.Items.Add(new ListBoxItem
            {
                Content = build == null ? OneClickRunnerName(runner, null) : $"{Localizer.T("Darner build")}: {Localizer.T(NvBuildLine(build))}",
                Tag = (runner, build)
            });
        list.SelectedIndex = 0;
        (RunnerProfile Runner, RunnerBuild? Build)? picked = null;
        void Pick()
        {
            if ((list.SelectedItem as ListBoxItem)?.Tag is not ValueTuple<RunnerProfile, RunnerBuild?> choice) return;
            picked = choice;
        }
        var win = NewDialog("New Setup", 460, 440);
        var next = new Button { Content = "Next", Theme = Dialogs.Theme("PatriotBlueButton"), Padding = new Thickness(22, 8, 22, 8), IsDefault = true, Margin = new Thickness(0, 0, 8, 0) };
        var cancel = new Button { Content = "Cancel", Theme = Dialogs.Theme("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        next.Click += (_, _) => { Pick(); if (picked != null) win.Close(); };
        cancel.Click += (_, _) => win.Close();
        list.DoubleTapped += (_, _) => { Pick(); if (picked != null) win.Close(); };
        win.Content = DialogLayout(new Control[] { Txt("1. Choose the runner for Quick Play:", 14, "#F8FAFC"), list }, next, cancel);
        await Dialogs.ShowAsync(win, this);
        if (picked is { } chosen) await ShowRunnerSettingsPopup(chosen.Runner, finishSetup: true, chosen.Build);
    }

    /// <summary>
    /// Shows the runner's own settings (the same controls as on the Nvidia page, or in Settings) in a pop-up: the controls are
    /// moved into the pop-up and put back when it closes. "Save" saves them, closes the pop-up and, for a new setup, finishes it.
    /// </summary>
    private async Task ShowRunnerSettingsPopup(RunnerProfile profile, bool finishSetup, RunnerBuild? build = null)
    {
        Expander host;
        string title;
        if (IsNvidiaProfile(profile))
        {
            host = NvSettingsExpander;
            title = "Darner: DLSS settings";
            LoadNvidiaSettings();
        }
        else if (profile.IsCustom)
        {
            host = CustomRunnersExpander;
            title = $"{profile.Name}: Custom Runner settings";
        }
        else
        {
            host = RunnerSettingsExpander;
            title = $"{profile.Name}: Recommended settings & Launch options";
            _launchOptionsTarget = profile;
            LoadLaunchOptionsEditor();
        }

        if (host.Content is not Control content) return;
        host.Content = null;

        var scroller = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Content = content };
        var save = new Button
        {
            Content = finishSetup ? "Save and finish setup" : "Save and close", Theme = Dialogs.Theme("PatriotBlueButton"),
            Padding = new Thickness(22, 8, 22, 8), Margin = new Thickness(0, 0, 8, 0)
        };
        var cancel = new Button { Content = "Cancel", Theme = Dialogs.Theme("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        var win = NewDialog(title, 940, 760);
        win.MinWidth = 700;
        var grid = new Grid { Margin = new Thickness(20) };
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.Children.Add(scroller);
        var bar = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 14, 0, 0) };
        bar.Children.Add(save);
        bar.Children.Add(cancel);
        Grid.SetRow(bar, 1);
        grid.Children.Add(bar);
        win.Content = grid;

        var saved = false;
        save.Click += async (_, _) =>
        {
            if (!await SaveRunnerSettings(profile)) return;
            saved = true;
            win.Close();
        };
        cancel.Click += (_, _) => win.Close();
        win.Closed += (_, _) =>
        {
            scroller.Content = null;   // the controls go back where they were
            host.Content = content;
        };
        await Dialogs.ShowAsync(win, this);

        if (saved && finishSetup)
        {
            _config.OneClickRunnerId = profile.Id;
            _config.OneClickBuildSha = build?.Sha256 ?? "";
            _config.OneClickBuildName = build?.Name ?? "";
            _configService.Save(_config);
            _oneClickUpdateReady = false;
            if (!IsNvidiaProfile(profile)) RunnerBox.SelectedItem = _launchProfiles.FirstOrDefault(p => p.Id == profile.Id);
            UpdateOneClickState();
            OneClickStatusText.Text = "Setup saved. Press Check Update.";
        }
    }

    /// <summary>Saves what the pop-up shows; false (pop-up stays open) when something is missing.</summary>
    private async Task<bool> SaveRunnerSettings(RunnerProfile profile)
    {
        if (IsNvidiaProfile(profile))
        {
            // Locked until the game ran once (it creates the settings file): then there is nothing to save yet.
            if (NvSettingsBody.IsEnabled) NvSaveSettings_Click(this, new RoutedEventArgs());
            return true;
        }
        if (profile.IsCustom)
        {
            var (box, _) = CustomUi(profile.Id);
            if (string.IsNullOrWhiteSpace(box?.Text))
            {
                await LocBox.Show("Enter the GitHub URL of this Custom Runner first.", "Custom Runner", MessageBoxButton.OK, MessageBoxImage.Information);
                return false;
            }
            SaveCustomUrl(profile.Id);
            return true;
        }
        FlushLaunchOptionsSave();
        return true;
    }

    // Check Update / Update ------------------------------------------------------------------------------------

    internal async void OneClickCheck_Click(object? sender, RoutedEventArgs e)
    {
        if (OneClickProfile is not { } p) return;

        if (_oneClickUpdateReady)
        {
            _oneClickUpdateReady = false;
            UpdateOneClickState();
            if (IsNvidiaProfile(p))
            {
                NvidiaNavButton.IsChecked = true;
                NvidiaInstall_Click(this, new RoutedEventArgs());
            }
            else
            {
                RunnerBox.SelectedItem = _launchProfiles.FirstOrDefault(x => x.Id == p.Id);
                LaunchNavButton.IsChecked = true;   // the log is on the Launch page
                if (_config.ReviewBeforeBuild) UpdateSource_Click(this, new RoutedEventArgs());
                else Install_Click(this, new RoutedEventArgs());
            }
            return;
        }

        OneClickCheckButton.IsEnabled = false;
        OneClickStatusText.Text = "Checking...";
        try
        {
            if (OneClickHasBuild)
            {
                // One build was chosen for this setup: a newer release would not be the build the setup starts.
                OneClickStatusText.Text = OneClickBuild is { } pinned
                    ? string.Format(Localizer.T("This setup uses the build \"{0}\". There is nothing to update."), pinned.Name)
                    : string.Format(Localizer.T("The build \"{0}\" is no longer kept. Use the gear > New Setup."), _config.OneClickBuildName);
            }
            else if (IsNvidiaProfile(p))
            {
                if (!NvidiaInstalled) { _oneClickUpdateReady = true; OneClickStatusText.Text = "darner.exe is not downloaded yet. Press Update."; }
                else
                {
                    var latest = (await GetLatestNvidiaAsync()).Tag;
                    if (latest.Length == 0) OneClickStatusText.Text = "Could not read the latest release.";
                    else if (!string.Equals(latest, _config.NvidiaTag, StringComparison.OrdinalIgnoreCase))
                    { _oneClickUpdateReady = true; OneClickStatusText.Text = $"A new release is available ({latest}). Press Update."; }
                    else OneClickStatusText.Text = $"Up to date (release {latest}).";
                }
            }
            else if (IsMissingCustomUrl(p))
            {
                OneClickStatusText.Text = "This Custom Runner has no GitHub URL yet. Use the gear > Change Settings.";
            }
            else
            {
                var st = await _runners.CheckForUpdateAsync(p);
                switch (st)
                {
                    case UpdateStatus.UpToDate: OneClickStatusText.Text = "Up to date."; break;
                    case UpdateStatus.UpdateAvailable: _oneClickUpdateReady = true; OneClickStatusText.Text = "A new release is available. Press Update."; break;
                    case UpdateStatus.NotInstalled: _oneClickUpdateReady = true; OneClickStatusText.Text = "Not installed yet. Press Update to download it, then Build."; break;
                    default: OneClickStatusText.Text = "Could not check (offline or git missing)."; break;
                }
            }
        }
        catch (Exception ex)
        {
            OneClickStatusText.Text = "Could not check: " + ex.Message;
        }
        finally
        {
            OneClickCheckButton.IsEnabled = true;
            UpdateOneClickState();
        }
    }

    internal void OneClickBuild_Click(object? sender, RoutedEventArgs e)
    {
        if (OneClickProfile is not { } p || IsNvidiaProfile(p)) return;
        RunnerBox.SelectedItem = _launchProfiles.FirstOrDefault(x => x.Id == p.Id);
        LaunchNavButton.IsChecked = true;
        Install_Click(this, new RoutedEventArgs());   // Build with Review Before Build on, else download and build
    }

    internal async void OneClickPlay_Click(object? sender, RoutedEventArgs e)
    {
        if (OneClickProfile is not { } p) return;
        if (IsNvidiaProfile(p))
        {
            if (OneClickHasBuild)
            {
                if (OneClickBuild is not { } build)
                {
                    OneClickStatusText.Text = string.Format(Localizer.T("The build \"{0}\" is no longer kept. Use the gear > New Setup."), _config.OneClickBuildName);
                    return;
                }
                // The setup's build goes into the game folder first (it asks when that build was never preloaded).
                if (!(NvidiaInstalled && NvBuilds.ActiveFor(NvidiaExe) == build)) await NvUseBuildAsync(build);
                if (!(NvidiaInstalled && NvBuilds.ActiveFor(NvidiaExe) == build)) return;
            }
            NvidiaNavButton.IsChecked = true;
            NvidiaFramegen_Click(this, new RoutedEventArgs());
            return;
        }
        RunnerBox.SelectedItem = _launchProfiles.FirstOrDefault(x => x.Id == p.Id);
        LaunchNavButton.IsChecked = true;
        Launch_Click(this, new RoutedEventArgs());
    }
}
