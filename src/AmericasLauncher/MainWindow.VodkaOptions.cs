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
    private string CnfVodkaKey => CnfIsVodkaRdna ? "vodka-rdna" : "vodka";

    /// <summary>The shown VODKA-family runner's choices (null when none were made).</summary>
    private IReadOnlyDictionary<string, bool>? CnfVodkaChoices => _config.VodkaOptions.GetValueOrDefault(CnfVodkaKey);

    private void ShowVodkaOptions()
    {
        if (CnfVodkaOptionsSection == null) return;
        CnfVodkaOptionsSection.IsVisible = CnfIsVodka;
        CnfVodkaOptionsGrid.Children.Clear();
        if (!CnfIsVodka) return;

        var choices = CnfVodkaChoices;
        var options = CnfService.VodkaOptions.Where(o => !(CnfIsVodkaRdna && o.Key == CnfService.VodkaRainFixKey))
            .Select(o => (o.Key, o.Label, On: CnfService.VodkaOptionOn(o, choices), Tip: o.Key))
            .Append((CnfService.VodkaSkipIntroKey, "Skip intro",
                choices != null && choices.TryGetValue(CnfService.VodkaSkipIntroKey, out var skip) && skip, CnfService.VodkaSkipIntroArg));
        foreach (var (key, label, on, tip) in options)
        {
            var box = new CheckBox
            {
                Content = Localizer.T(label), IsChecked = on, FontSize = 12.5, Margin = new Thickness(0, 0, 12, 6),
            };
            ToolTip.SetTip(box, tip);
            box.IsCheckedChanged += (_, _) => SetVodkaOption(key, label, box.IsChecked == true);
            CnfVodkaOptionsGrid.Children.Add(box);
        }
    }

    private void SetVodkaOption(string key, string label, bool on)
    {
        if (!_config.VodkaOptions.TryGetValue(CnfVodkaKey, out var choices))
            _config.VodkaOptions[CnfVodkaKey] = choices = new Dictionary<string, bool>();
        if (choices.TryGetValue(key, out var was) && was == on) return;
        choices[key] = on;
        _configService.Save(_config);
        CnfLog($"{CnfRunnerName}: {label} {(on ? "on" : "off")}. It applies from the next start.");
    }
}
