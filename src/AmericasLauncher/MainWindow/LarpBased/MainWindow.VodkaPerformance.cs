// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Runner settings > Performance: the shown runner's documented tuning variables (CnfService.PerformanceFor: VODKA,
/// Vodka-RDNA, Larpcity, Gimzzy) as checkboxes, with profiles that set them together. Like VODKA's options grid, each
/// choice is kept per runner in the config (VodkaOptions, under the runner's key) and put into the next start
/// (CnfService.ApplyVodkaOptions / ApplyPerformanceOptions); a profile only sets the choices. The controls are rendered
/// in the runner settings page, not in a separate window.
/// </summary>
public partial class MainWindow
{
    private const string CustomProfileId = "custom";

    /// <summary>The shown runner's Performance page, or null when it documents no tuning variables.</summary>
    private CnfService.RunnerPerformance? CnfPerformance => CnfService.PerformanceFor(CnfActive);

    /// <summary>The key the shown runner's switch choices are kept under (for VODKA and Vodka-RDNA the same as CnfVodkaKey).</summary>
    private string CnfOptionsKey => CnfRunnerKey;

    internal void CnfPerformance_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (CnfPerformance is not { } page) return;
        var key = CnfOptionsKey;
        var choices = _config.VodkaOptions.GetValueOrDefault(key);
        var loading = true;
        var boxes = new Dictionary<string, CheckBox>();

        var profileBox = new ComboBox { MinWidth = 280, Margin = new Thickness(0, 0, 0, 6) };
        foreach (var p in page.Profiles) profileBox.Items.Add(new ComboBoxItem { Tag = p.Id, Content = Localizer.T(p.Name) });
        profileBox.Items.Add(new ComboBoxItem { Tag = CustomProfileId, Content = Localizer.T("Custom") });
        var description = Txt("", 12, "#94A3B8");

        // The switches the runner's preset owns carry a "Preset" tag, shown again after every change here.
        void TagPresetSwitches()
        {
            var owned = CnfPresetOwnedKeys;
            foreach (var option in page.Options)
                if (boxes.TryGetValue(option.Key, out var b)) b.Content = PresetTagged(Localizer.T(option.Label), owned.Contains(option.Key));
        }

        void ShowProfile()
        {
            TagPresetSwitches();
            var match = CnfService.MatchingProfile(page, _config.VodkaOptions.GetValueOrDefault(key));
            var id = match?.Id ?? CustomProfileId;
            loading = true;
            profileBox.SelectedItem = profileBox.Items.OfType<ComboBoxItem>().First(i => (string?)i.Tag == id);
            loading = false;
            description.Text = Localizer.T(match?.Description ?? "Your own mix of the options below.");
        }

        foreach (var option in page.Options)
        {
            var box = new CheckBox
            {
                Content = Localizer.T(option.Label), IsChecked = CnfService.VodkaOptionOn(option, choices),
                FontSize = 13, Margin = new Thickness(0, 0, 0, 8), Foreground = Hex("#E2E8F0"),
            };
            var also = option.Also is { Count: > 0 } a ? ", with " + string.Join(", ", a.Keys) : "";
            ToolTip.SetTip(box, option.Key + also + (option.DefaultOn ? $" (on in {page.Name} unless turned off)" : $" (off in {page.Name} unless turned on)"));
            var captured = option;
            box.IsCheckedChanged += (_, _) =>
            {
                if (loading) return;
                SetVodkaOption(captured.Key, captured.Label, box.IsChecked == true);
                ShowProfile();
                ShowVodkaOptions();
            };
            boxes[option.Key] = box;
        }

        profileBox.SelectionChanged += (_, _) =>
        {
            if (loading || profileBox.SelectedItem is not ComboBoxItem { Tag: string id } || id == CustomProfileId) return;
            var profile = page.Profiles.First(p => p.Id == id);
            // The default profile forgets the choices, so the runner is left to itself; the others set every performance option.
            if (!_config.VodkaOptions.TryGetValue(key, out var saved)) _config.VodkaOptions[key] = saved = new Dictionary<string, bool>();
            loading = true;
            foreach (var option in page.Options)
            {
                if (profile.Choices.TryGetValue(option.Key, out var on)) saved[option.Key] = on;
                else saved.Remove(option.Key);
                boxes[option.Key].IsChecked = CnfService.VodkaOptionOn(option, profile.Choices);
            }
            loading = false;
            _configService.Save(_config);
            description.Text = Localizer.T(profile.Description);
            CnfLog($"{CnfRunnerName}: performance profile {profile.Name}. It applies from the next start.");
            ShowCnfPresets();
            ShowVodkaOptions();
            TagPresetSwitches();
        };

        var profileCard = new StackPanel { Spacing = 7 };
        profileCard.Children.Add(new TextBlock { Text = "PROFILE", FontSize = 10, FontWeight = Avalonia.Media.FontWeight.Bold, Foreground = Hex("#FF2C93") });
        profileCard.Children.Add(profileBox);
        profileCard.Children.Add(description);
        // A runner with only its default has nothing to pick between: no Profile card.
        var body = page.Profiles.Length > 1 ? new List<Control> { CnfToolOptionCard(profileCard) } : new List<Control>();
        foreach (var group in page.Options.GroupBy(o => o.Group))
        {
            var groupCard = new StackPanel { Spacing = 7 };
            groupCard.Children.Add(new TextBlock
            {
                Text = Localizer.T(group.Key).ToUpperInvariant(), FontSize = 10.5, FontWeight = Avalonia.Media.FontWeight.Bold,
                Foreground = Hex("#64748B"), Margin = new Thickness(0, 10, 0, 6),
            });
            foreach (var option in group) groupCard.Children.Add(boxes[option.Key]);
            body.Add(CnfToolOptionCard(groupCard));
        }
        var close = CnfToolActionButton("Back to runner settings");
        close.Click += (_, _) => CnfToolDetailPanel.IsVisible = false;
        body.Add(new StackPanel { Orientation = Avalonia.Layout.Orientation.Horizontal, Children = { close } });
        ShowProfile();
        ShowCnfToolPage(page.Name + " performance",
            $"Tune {page.Name}'s pipelines, memory and processor use with the switches its own documentation describes. Changes apply from the next start; revert to the default if performance becomes unstable.", body);
    }
}
