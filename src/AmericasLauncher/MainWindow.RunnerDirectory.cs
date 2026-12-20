// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Runners page: removing runners that no longer work, restoring them, and adding a Custom Runner.
/// A removed built-in runner is only left out of the lists (its files stay on disk); a removed Custom Runner frees its slot.
/// </summary>
public partial class MainWindow
{
    private bool IsRunnerHidden(RunnerProfile p) =>
        p.IsCustom ? !IsCustomSlotUsed(p.Id) : _config.HiddenRunnerIds.Contains(p.Id, StringComparer.OrdinalIgnoreCase);

    /// <summary>A Custom Runner slot is shown once it was added or got a GitHub URL (in Settings, say).</summary>
    private bool IsCustomSlotUsed(string id) =>
        _config.AddedCustomRunners.Contains(id, StringComparer.OrdinalIgnoreCase) || !string.IsNullOrWhiteSpace(CustomUrl(id));

    /// <summary>Builds the Launch list and the Runners page sections again from the config. Keeps the selection when it can.</summary>
    private void RefreshRunnerLists()
    {
        var selectedId = Selected?.Id ?? _config.SelectedRunnerId;
        var visible = _profiles.Where(p => !IsRunnerHidden(p)).ToList();

        _launchProfiles.Clear();
        _launchProfiles.AddRange(visible.Where(p => !IsNvidiaProfile(p)));
        RunnerBox.ItemsSource = null;
        RunnerBox.ItemsSource = _launchProfiles;
        RunnerBox.SelectedItem = _launchProfiles.FirstOrDefault(p => p.Id == selectedId) ?? _launchProfiles.FirstOrDefault();
        RenderPortwatchRunnerCards();

        var nvidiaShown = visible.Any(IsNvidiaProfile);
        NvidiaNavButton.IsVisible = nvidiaShown;
        if (!nvidiaShown && NvidiaNavButton.IsChecked == true) RunnersNavButton.IsChecked = true;   // its page was open

        if (RunnersView is not { } page) return;
        page.RunnersBuiltInList.ItemsSource = visible.Where(p => !p.IsCustom).ToList();   // the Darner one too
        page.RunnersCustomList.ItemsSource = visible.Where(p => p.IsCustom).ToList();
        var removed = _profiles.Where(p => !p.IsCustom && IsRunnerHidden(p)).ToList();
        page.RunnersRemovedList.ItemsSource = removed;
        page.RunnersRemovedSection.IsVisible = removed.Count > 0;
        page.AddCustomRunnerButton.IsVisible = CustomIds.Any(id => !IsCustomSlotUsed(id));
        page.CustomRunnersEmptyText.IsVisible = !visible.Any(p => p.IsCustom);
    }

    internal async void RemoveRunner_Click(object? sender, RoutedEventArgs e)
    {
        e.Handled = true;   // not a click on the card
        if (sender is not Button { Tag: RunnerProfile profile }) return;

        if (profile.IsCustom)
        {
            var question = string.Format(Localizer.T("Remove the Custom Runner \"{0}\"? Its GitHub URL and name are cleared and the slot is free again. Files it downloaded or built stay on disk."), profile.Name);
            if (await LocBox.Show(question, "Runners", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
            _config.AddedCustomRunners.RemoveAll(id => string.Equals(id, profile.Id, StringComparison.OrdinalIgnoreCase));
            _config.CustomRunnerNames.Remove(profile.Id);
            SetCustomUrl(profile.Id, "");
            profile.GitUrl = "";
            profile.Name = DefaultCustomName(profile.Id);
            var (box, status) = CustomUi(profile.Id);
            if (box != null) box.Text = "";
            if (status != null) status.Text = "";
        }
        else
        {
            var question = string.Format(Localizer.T("Remove \"{0}\" from the launcher? It leaves the Launch list. Files it downloaded or built stay on disk, and you can restore it on this page."), profile.Name);
            if (await LocBox.Show(question, "Runners", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
            if (!_config.HiddenRunnerIds.Contains(profile.Id, StringComparer.OrdinalIgnoreCase))
                _config.HiddenRunnerIds.Add(profile.Id);
        }
        _configService.Save(_config);
        RefreshRunnerLists();
        UpdateOneClickState();
    }

    internal void RestoreRunner_Click(object? sender, RoutedEventArgs e)
    {
        e.Handled = true;
        if (sender is not Button { Tag: RunnerProfile profile }) return;
        _config.HiddenRunnerIds.RemoveAll(id => string.Equals(id, profile.Id, StringComparison.OrdinalIgnoreCase));
        _configService.Save(_config);
        RefreshRunnerLists();
        UpdateOneClickState();
    }

    internal async void AddCustomRunner_Click(object? sender, RoutedEventArgs e)
    {
        var id = CustomIds.FirstOrDefault(c => !IsCustomSlotUsed(c));
        if (id == null)
        {
            await LocBox.Show("All three Custom Runner slots are in use. Remove one first.", "Runners", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var profile = _profiles.FirstOrDefault(p => string.Equals(p.Id, id, StringComparison.OrdinalIgnoreCase));
        if (profile == null) return;

        var answer = await AskCustomRunner(DefaultCustomName(id));
        if (answer is not var (name, url)) return;

        _config.AddedCustomRunners.Add(id);
        _config.CustomRunnerNames[id] = name;
        profile.Name = name;
        var (box, _) = CustomUi(id);
        if (box != null) box.Text = url;
        SaveCustomUrl(id);   // saves the config, sets the profile's URL and refreshes the lists
        UpdateOneClickState();
    }

    private static string DefaultCustomName(string id) => id.ToLowerInvariant() switch
    {
        "custom2" => "Custom Runner 2",
        "custom3" => "Custom Runner 3",
        _ => "Custom Runner 1"
    };

    /// <summary>Name and GitHub URL of a new Custom Runner. Null when cancelled.</summary>
    private async Task<(string Name, string Url)?> AskCustomRunner(string initialName)
    {
        TextBox NewBox(string text, string watermark, int max) => new()
        {
            Text = text, Watermark = watermark, MaxLength = max, Background = Hex("#131823"), Foreground = Hex("#F8FAFC"),
            CaretBrush = Hex("#F8FAFC"), BorderBrush = Hex("#2E3A52"), Padding = new Thickness(10, 8, 10, 8), FontSize = 13,
            Margin = new Thickness(0, 0, 0, 12)
        };
        var nameBox = NewBox(initialName, "Name", 40);
        var urlBox = NewBox("", "https://github.com/owner/repository", 300);
        var error = Txt("", 12, "#F87171");
        error.IsVisible = false;

        (string, string)? result = null;
        var win = NewDialog("Add custom runner", 480, 300);
        var ok = new Button { Content = "Add", Theme = Dialogs.Theme("PatriotBlueButton"), Padding = new Thickness(22, 8, 22, 8), IsDefault = true, Margin = new Thickness(0, 0, 8, 0) };
        var cancel = new Button { Content = "Cancel", Theme = Dialogs.Theme("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        ok.Click += (_, _) =>
        {
            var name = (nameBox.Text ?? "").Trim();
            var url = (urlBox.Text ?? "").Trim();
            if (name.Length == 0 || !Uri.TryCreate(url, UriKind.Absolute, out var uri) || (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp))
            {
                error.Text = Localizer.T("Enter a name and the repository's web address (https://...).");
                error.IsVisible = true;
                return;
            }
            result = (name, url);
            win.Close();
        };
        cancel.Click += (_, _) => win.Close();
        win.Content = DialogLayout(new Control[] { Txt("Name"), nameBox, Txt("GitHub URL"), urlBox, error }, ok, cancel);
        win.Opened += (_, _) => { urlBox.Focus(); };
        await Dialogs.ShowAsync(win, this);
        return result;
    }
}
