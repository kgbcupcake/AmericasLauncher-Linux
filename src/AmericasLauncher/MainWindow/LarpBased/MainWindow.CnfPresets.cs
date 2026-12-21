// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Larp Based > a runner's Preset cards: Quality / Balanced / Performance set the runner's Quick Play console, its
/// resolution (VODKA, MiniXS, Gimzzy), VODKA's hardware ray tracing and, for VODKA, the Video memory and pipeline
/// switches of its Performance window and two effects (RunnerPreset). They write the same settings as the controls of
/// the page, so a card stays lit only while those still match it, and the switches it owns carry a "Preset" tag.
/// </summary>
public partial class MainWindow
{
    private readonly Dictionary<string, Bitmap?> _presetImages = new();
    private long? _presetCardMib;
    private bool _presetCardMibRead;

    private bool CnfPresetHasResolution => true;   // every runner has the Resolution box now

    /// <summary>VODKA itself (not Vodka-RDNA) has the Performance window whose switches a preset sets too.</summary>
    private bool CnfPresetPerformance => CnfIsVodka && !CnfIsVodkaRdna;

    /// <summary>The preset the shown runner still matches, or null (Custom).</summary>
    private RunnerPreset? CnfMatchingPreset => RunnerPreset.Matching(
        (_config.RunnerPresets ??= new()).GetValueOrDefault(CnfRunnerKey),
        _config.CnfQuickPlayConsoleMode.GetValueOrDefault(CnfRunnerKey, ""),
        CnfPresetHasResolution ? CnfResolution : null, _presetCardMib,
        CnfIsVodka ? _config.VodkaOptions.GetValueOrDefault(CnfVodkaKey) : null, CnfIsVodka, CnfPresetPerformance);

    /// <summary>The VODKA switches the shown runner's preset owns, for their "Preset" tag; empty when it is Custom.</summary>
    private IReadOnlySet<string> CnfPresetOwnedKeys => CnfIsVodka && CnfMatchingPreset is { } p
        ? p.VodkaTargets(_presetCardMib, CnfPresetPerformance).Keys.ToHashSet()
        : new HashSet<string>();

    /// <summary>A switch's label, with a small "Preset" tag when the runner's preset owns it.</summary>
    private object PresetTagged(string label, bool owned)
    {
        if (!owned) return label;
        return new StackPanel
        {
            Orientation = Orientation.Horizontal, Spacing = 8,
            Children =
            {
                new TextBlock { Text = label, VerticalAlignment = VerticalAlignment.Center },
                new Border
                {
                    Background = ThemeBrush("HoverBrush"), CornerRadius = new CornerRadius(5), Padding = new Thickness(6, 1),
                    VerticalAlignment = VerticalAlignment.Center,
                    Child = new TextBlock { Text = Localizer.T("Preset"), FontSize = 10.5, FontWeight = FontWeight.SemiBold, Foreground = ThemeBrush("AccentBrush") },
                },
            },
        };
    }

    private void ShowCnfPresets()
    {
        if (CnfView?.CnfPresetPanel is not { } panel) return;
        panel.IsVisible = true;   // as on VODKA's page, for every runner and before it is installed too
        if (!_presetCardMibRead)
        {
            _presetCardMibRead = true;
            _ = ReadPresetCardMemoryAsync();
        }
        var matching = CnfMatchingPreset;
        var sets = CnfPresetPerformance ? "the console, resolution, ray tracing, video memory and pipelines, and two effects"
            : CnfIsVodka ? "the console, resolution and ray tracing"
            : CnfPresetHasResolution ? "the console and resolution" : "the Quick Play console";
        CnfView.CnfPresetNoteText.Text = matching == null
            ? $"Sets {sets} in one pick (hover a card for the list). {CnfRunnerName} uses its own settings now (Custom)."
            : $"Sets {sets} in one pick. {CnfRunnerName} uses {PresetTitle(matching.Name)}; the switches it sets are tagged Preset, and changing one makes it Custom.";

        var cards = CnfView.CnfPresetCards;
        cards.Children.Clear();
        foreach (var preset in RunnerPreset.All)
            cards.Children.Add(PresetCard(preset, preset == matching));
    }

    /// <summary>The card's memory, for Balanced; read once, and the cards are shown again when it is known.</summary>
    private async Task ReadPresetCardMemoryAsync()
    {
        _presetCardMib = await GraphicsMemory.TotalMibAsync();
        if (_presetCardMib != null) ShowCnfPresets();
    }

    private static string PresetTitle(string upper) => upper[..1] + upper[1..].ToLowerInvariant();

    private Border PresetCard(RunnerPreset preset, bool on)
    {
        var subtitle = preset.Subtitle(_presetCardMib, CnfPresetHasResolution, CnfIsVodka);
        var grid = new Grid();
        if (PresetImage(preset.Image) is { } image)
            grid.Children.Add(new Image { Source = image, Stretch = Stretch.UniformToFill, VerticalAlignment = VerticalAlignment.Top });
        grid.Children.Add(new Border
        {
            Background = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 1, RelativeUnit.Relative), EndPoint = new RelativePoint(0, 0.15, RelativeUnit.Relative),
                GradientStops = { new GradientStop(Color.FromArgb(0xE6, 0, 0, 0), 0), new GradientStop(Color.FromArgb(0, 0, 0, 0), 1) },
            },
        });
        grid.Children.Add(new StackPanel
        {
            VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(12, 0, 12, 9),
            Children =
            {
                new TextBlock { Text = preset.Name, FontSize = 20, FontWeight = FontWeight.Bold, Foreground = Brushes.White },
                new TextBlock { Text = subtitle, FontSize = 11.5, Foreground = new SolidColorBrush(Color.FromRgb(0xDD, 0xDD, 0xDD)), TextTrimming = TextTrimming.CharacterEllipsis },
            },
        });
        var card = new Border
        {
            Height = 112, CornerRadius = new CornerRadius(10), ClipToBounds = true, Child = grid,
            BorderBrush = on ? ThemeBrush("AccentBrush") : Brushes.Transparent, BorderThickness = new Thickness(2),
            Cursor = new Cursor(StandardCursorType.Hand),
        };
        var lines = preset.Describe(_presetCardMib, CnfPresetHasResolution, CnfIsVodka, CnfPresetPerformance).Select(l => "• " + l);
        ToolTip.SetTip(card, $"{PresetTitle(preset.Name)} sets:\n{string.Join('\n', lines)}\n\nEverything else is left as it is. Applies from the next start.");
        card.PointerPressed += (_, e) =>
        {
            if (e.GetCurrentPoint(card).Properties.IsLeftButtonPressed) ApplyCnfPreset(preset);
        };
        return card;
    }

    private Bitmap? PresetImage(string name)
    {
        if (_presetImages.TryGetValue(name, out var cached)) return cached;
        Bitmap? bitmap = null;
        try
        {
            using var stream = AssetLoader.Open(new Uri($"avares://AmericasLauncher/assets/port-status/{name}.png"));
            bitmap = Bitmap.DecodeToWidth(stream, 640);
        }
        catch (Exception ex) when (ex is IOException or ArgumentException) { }
        return _presetImages[name] = bitmap;
    }

    private static string ConsoleText(string mode) => mode switch { "s" => "Series S", "x" => "Series X", _ => "ask" };

    private void ApplyCnfPreset(RunnerPreset preset)
    {
        if (!CnfInstalled) return;
        var changes = new List<string>();

        var console = preset.ConsoleFor(_presetCardMib);
        var wasConsole = _config.CnfQuickPlayConsoleMode.GetValueOrDefault(CnfRunnerKey, "");
        if (wasConsole != console) changes.Add($"Quick Play {ConsoleText(wasConsole)} → {ConsoleText(console)}");
        _config.CnfQuickPlayConsoleMode[CnfRunnerKey] = console;

        if (CnfPresetHasResolution)
        {
            var was = CnfResolution;
            if (!string.Equals(was, preset.Resolution, StringComparison.OrdinalIgnoreCase))
                changes.Add($"Resolution {(was == "default" ? "the game's" : was)} → {(preset.Resolution == "default" ? "the game's" : preset.Resolution)}");
            _config.Resolution[CnfResolutionKey] = preset.Resolution;
        }

        if (CnfIsVodka)
        {
            if (!_config.VodkaOptions.TryGetValue(CnfVodkaKey, out var choices))
                _config.VodkaOptions[CnfVodkaKey] = choices = new Dictionary<string, bool>();
            foreach (var (key, target) in preset.VodkaTargets(_presetCardMib, CnfPresetPerformance))
            {
                var option = RunnerPreset.VodkaOption(key);
                var before = CnfService.VodkaOptionOn(option, choices);
                if (target is { } on) choices[key] = on; else choices.Remove(key);
                var after = CnfService.VodkaOptionOn(option, choices);
                if (before != after) changes.Add($"{option.Label} {(before ? "on" : "off")} → {(after ? "on" : "off")}");
            }
        }

        _config.RunnerPresets[CnfRunnerKey] = preset.Id;
        _configService.Save(_config);
        CnfLog(changes.Count == 0
            ? $"{CnfRunnerName}: preset {PresetTitle(preset.Name)}. Everything it sets was already that way."
            : $"{CnfRunnerName}: preset {PresetTitle(preset.Name)}, from the next start: {string.Join("; ", changes)}.");
        RefreshCnfExtras();
    }

    internal void CnfPresetDefault_Click()
    {
        _config.RunnerPresets.Remove(CnfRunnerKey);
        _config.CnfQuickPlayConsoleMode.Remove(CnfRunnerKey);
        if (CnfPresetHasResolution) _config.Resolution.Remove(CnfResolutionKey);
        if (CnfIsVodka && _config.VodkaOptions.TryGetValue(CnfVodkaKey, out var choices))
            foreach (var key in RunnerPreset.All[0].VodkaTargets(null, CnfPresetPerformance).Keys) choices.Remove(key);
        _configService.Save(_config);
        CnfLog($"{CnfRunnerName}: the settings the presets set are back to their defaults. It applies from the next start.");
        RefreshCnfExtras();
    }
}
