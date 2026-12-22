// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Larp Based > VODKA (and Vodka-RDNA): VODKA's game options as checkboxes, as upstream v3.4's Game Settings has them.
/// Upstream writes them into its launch options; here VODKA is started from Larp Based's own start plan, so each choice
/// is kept per runner in the config and put into that start (CnfService.ApplyVodkaOptions). A box never touched leaves
/// the variable to VODKA, and shows what VODKA does then.
/// </summary>
public partial class MainWindow
{
    private string CnfVodkaKey => _cnfCustom is { } customPage ? customPage.Id : CnfIsVodkaRdna ? "vodka-rdna" : "vodka";

    private const string WeatherFixKey = "LARP_WEATHER_FIX";

    /// <summary>
    /// The shown VODKA-family runner's choices (null when none were made). With VarIable Weather Everywhere in its mods
    /// folder the Weather fix is off whatever was chosen: the two would fight over the weather (upstream does the same).
    /// </summary>
    private IReadOnlyDictionary<string, bool>? CnfVodkaChoices
    {
        get
        {
            var chosen = _config.VodkaOptions.GetValueOrDefault(CnfVodkaKey);
            if (!CnfIsVodka || !VarIableLocksWeatherFix()) return chosen;
            var locked = new Dictionary<string, bool>(chosen ?? new Dictionary<string, bool>()) { [WeatherFixKey] = false };
            return locked;
        }
    }

    private void ShowVodkaOptions()
    {
        if (CnfVodkaOptionsSection == null) return;
        CnfVodkaOptionsSection.IsVisible = true;
        CnfVodkaOptionsGrid.Children.Clear();
        if (CnfVodkaOptionsSection.Children.OfType<TextBlock>().FirstOrDefault() is { } heading)
            heading.Text = Localizer.T(CnfIsVodka ? "VODKA options" : CnfPerformance.Name + " options");
        if (!CnfIsVodka)
        {
            ShowRunnerGameOptions();
            return;
        }

        var choices = CnfVodkaChoices;
        var owned = CnfPresetOwnedKeys;
        var options = CnfService.VodkaOptions.Where(o => !(CnfIsVodkaRdna && o.Key == CnfService.VodkaRainFixKey))
            .Select(o => (o.Key, o.Label, On: CnfService.VodkaOptionOn(o, choices), Tip: o.Key))
            .Append((CnfService.VodkaSkipIntroKey, "Skip intro",
                choices != null && choices.TryGetValue(CnfService.VodkaSkipIntroKey, out var skip) && skip, CnfService.VodkaSkipIntroArg));
        foreach (var (key, label, on, tip) in options)
        {
            var box = new CheckBox
            {
                Content = PresetTagged(Localizer.T(label), owned.Contains(key)), IsChecked = on, FontSize = 12.5, Margin = new Thickness(0, 0, 12, 6),
            };
            ToolTip.SetTip(box, tip);
            if (key == WeatherFixKey && VarIableLocksWeatherFix())
            {
                box.IsEnabled = false;
                ToolTip.SetTip(box, Localizer.T("Turned off while VarIable Weather Everywhere is installed for this runner (Mods page)."));
            }
            box.IsCheckedChanged += (_, _) =>
            {
                SetVodkaOption(key, label, box.IsChecked == true);
                Avalonia.Threading.Dispatcher.UIThread.Post(ShowVodkaOptions);   // the Preset tags follow the change
            };
            CnfVodkaOptionsGrid.Children.Add(box);
        }
    }

    /// <summary>The options grid of a runner other than VODKA: the shared larp game options its installed exe reads.</summary>
    private void ShowRunnerGameOptions()
    {
        var reads = CnfExeReads;
        var options = CnfService.GameOptionsFor(reads);
        if (options.Length == 0)
        {
            CnfVodkaOptionsGrid.Children.Add(new TextBlock
            {
                Text = Localizer.T(reads == null ? "Install this runner to see the options its exe reads." : "This build reads none of the shared larp options."),
                FontSize = 12, Foreground = ThemeBrush("TextDimBrush"), TextWrapping = Avalonia.Media.TextWrapping.Wrap,
            });
            return;
        }
        var choices = _config.VodkaOptions.GetValueOrDefault(CnfOptionsKey);
        foreach (var option in options)
        {
            var box = new CheckBox
            {
                Content = Localizer.T(option.Label), IsChecked = CnfService.VodkaOptionOn(option, choices), FontSize = 12.5, Margin = new Thickness(0, 0, 12, 6),
            };
            ToolTip.SetTip(box, option.Key);
            var captured = option;
            box.IsCheckedChanged += (_, _) => SetVodkaOption(captured.Key, captured.Label, box.IsChecked == true);
            CnfVodkaOptionsGrid.Children.Add(box);
        }
    }

    private void SetVodkaOption(string key, string label, bool on)
    {
        if (!_config.VodkaOptions.TryGetValue(CnfOptionsKey, out var choices))
            _config.VodkaOptions[CnfOptionsKey] = choices = new Dictionary<string, bool>();
        if (choices.TryGetValue(key, out var was) && was == on) return;
        choices[key] = on;
        _configService.Save(_config);
        CnfLog($"{CnfRunnerName}: {label} {(on ? "on" : "off")}. It applies from the next start.");
        ShowCnfPresets();
    }
}
