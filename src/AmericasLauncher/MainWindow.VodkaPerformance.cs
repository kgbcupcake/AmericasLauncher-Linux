// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Larp Based > VODKA > Performance: VODKA's pipeline and video memory variables (CnfService.VodkaPerformanceOptions) as
/// checkboxes, with profiles (CnfService.VodkaProfiles) that set them together. Like the options grid, each choice is kept
/// per runner in the config and put into the next start by CnfService.ApplyVodkaOptions; a profile only sets the choices.
/// </summary>
public partial class MainWindow
{
    private const string CustomProfileId = "custom";

    internal async void CnfPerformance_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (!CnfIsVodka || CnfIsVodkaRdna) return;
        var choices = _config.VodkaOptions.GetValueOrDefault(CnfVodkaKey);
        var loading = true;
        var boxes = new Dictionary<string, CheckBox>();

        var profileBox = new ComboBox { MinWidth = 280, Margin = new Thickness(0, 0, 0, 6) };
        foreach (var p in CnfService.VodkaProfiles) profileBox.Items.Add(new ComboBoxItem { Tag = p.Id, Content = Localizer.T(p.Name) });
        profileBox.Items.Add(new ComboBoxItem { Tag = CustomProfileId, Content = Localizer.T("Custom") });
        var description = Txt("", 12, "#94A3B8");

        void ShowProfile()
        {
            var match = CnfService.MatchingVodkaProfile(_config.VodkaOptions.GetValueOrDefault(CnfVodkaKey));
            var id = match?.Id ?? CustomProfileId;
            loading = true;
            profileBox.SelectedItem = profileBox.Items.OfType<ComboBoxItem>().First(i => (string?)i.Tag == id);
            loading = false;
            description.Text = Localizer.T(match?.Description ?? "Your own mix of the options below.");
        }

        foreach (var option in CnfService.VodkaPerformanceOptions)
        {
            var box = new CheckBox
            {
                Content = Localizer.T(option.Label), IsChecked = CnfService.VodkaOptionOn(option, choices),
                FontSize = 13, Margin = new Thickness(0, 0, 0, 8), Foreground = Hex("#E2E8F0"),
            };
            ToolTip.SetTip(box, option.Key + (option.DefaultOn ? " (on in VODKA unless turned off)" : " (off in VODKA unless turned on)"));
            var captured = option;
            box.IsCheckedChanged += (_, _) =>
            {
                if (loading) return;
                SetVodkaOption(captured.Key, captured.Label, box.IsChecked == true);
                ShowProfile();
            };
            boxes[option.Key] = box;
        }

        profileBox.SelectionChanged += (_, _) =>
        {
            if (loading || profileBox.SelectedItem is not ComboBoxItem { Tag: string id } || id == CustomProfileId) return;
            var profile = CnfService.VodkaProfiles.First(p => p.Id == id);
            // The default profile forgets the choices, so VODKA is left to itself; the others set every performance option.
            if (!_config.VodkaOptions.TryGetValue(CnfVodkaKey, out var saved)) _config.VodkaOptions[CnfVodkaKey] = saved = new Dictionary<string, bool>();
            loading = true;
            foreach (var option in CnfService.VodkaPerformanceOptions)
            {
                if (profile.Choices.TryGetValue(option.Key, out var on)) saved[option.Key] = on;
                else saved.Remove(option.Key);
                boxes[option.Key].IsChecked = CnfService.VodkaOptionOn(option, profile.Choices);
            }
            loading = false;
            _configService.Save(_config);
            description.Text = Localizer.T(profile.Description);
            CnfLog($"{CnfRunnerName}: performance profile {profile.Name}. It applies from the next start.");
        };

        var close = new Button { Content = "Close", Theme = Dialogs.Theme("PatriotBlueButton"), Padding = new Thickness(18, 8), IsDefault = true, IsCancel = true };
        var win = NewDialog($"{CnfRunnerName} Performance", 640, 0);
        close.Click += (_, _) => win.Close();
        var body = new List<Control>
        {
            Txt("VODKA's tuning options, from its README. Some are experimental: if the game stutters or runs out of memory, go back to " +
                "the VODKA default. Changes apply from the next start. Motion blur has no variable: use F10 in the game.", 12.5, "#94A3B8"),
            Txt("Profile", 12, "#94A3B8"),
            profileBox,
            description,
        };
        var list = new StackPanel();
        foreach (var group in CnfService.VodkaPerformanceOptions.GroupBy(o => o.Group))
        {
            list.Children.Add(new TextBlock
            {
                Text = Localizer.T(group.Key).ToUpperInvariant(), FontSize = 10.5, FontWeight = Avalonia.Media.FontWeight.Bold,
                Foreground = Hex("#64748B"), Margin = new Thickness(0, 10, 0, 6),
            });
            foreach (var option in group) list.Children.Add(boxes[option.Key]);
        }
        body.Add(new ScrollViewer { MaxHeight = 380, Content = list });
        win.Content = DialogLayout(body, close);
        ShowProfile();
        await Dialogs.ShowAsync(win, this);
    }
}
