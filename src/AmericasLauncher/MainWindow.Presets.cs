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
/// Preset page: Quality / Balanced / Performance cards that set several of a runner's start settings at once, kept per
/// runner. It writes the same settings the Launch page and the Larp Based page use (ConsoleMode, CnfQuickPlayConsoleMode,
/// Resolution, RunnerGpu), so the runners start with them without any change to how they are started.
/// </summary>
public partial class MainWindow
{
    /// <summary>A runner of the Preset page. Launch: a runner of the Launch page (Id); otherwise a Larp Based runner (Cnf).</summary>
    private sealed record PresetRunner(string Key, string Name, RunnerProfile? Launch, CnfRunner? Cnf, string CnfKey)
    {
        public bool HasConsole => Cnf != null || Launch is { SupportsConsole: true };
        /// <summary>The Larp Based runners that take LARP_RESOLUTION (the picture size of the Larp Based page).</summary>
        public bool HasResolution => CnfKey is "vodka" or "vodka-rdna" or "minixs" or "gimzzy";
        public bool HasGpu => Launch != null;
    }

    private static readonly (CnfRunner Runner, string Key, string Name)[] PresetCnfRunners =
    [
        (CnfRunner.Lmb, "lmb", "Larp More Better"), (CnfRunner.Community, "community", "Larpcity"), (CnfRunner.Vodka, "vodka", "VODKA"),
        (CnfRunner.VodkaRdna, "vodka-rdna", "Vodka-RDNA"), (CnfRunner.MiniXs, "minixs", "MiniXS"), (CnfRunner.Gimzzy, "gimzzy", "Gimzzy"),
        (CnfRunner.Bogdy, "victory-bogdy", "VIctory - Bogdy"), (CnfRunner.Original, "original", "Original CNF"),
    ];

    private readonly Dictionary<string, Bitmap?> _presetImages = new();
    private List<PresetRunner> _presetRunners = new();
    private string? _presetRunnerKey;
    private long? _presetCardMib;
    private bool _presetCardMibRead;
    private bool _presetLoading;

    private PresetRunner? CurrentPresetRunner => _presetRunners.FirstOrDefault(r => r.Key == _presetRunnerKey);

    private void RefreshPresetPage()
    {
        if (PresetView == null) return;
        _config.RunnerPresets ??= new();
        _presetRunners = _launchProfiles.Where(p => !IsXcl(p) && RunnerInstalled(p))
            .Select(p => new PresetRunner("launch:" + p.Id, p.Name, p, null, ""))
            .Concat(PresetCnfRunners.Where(c => CnfInstalledFor(c.Runner))
                .Select(c => new PresetRunner("cnf:" + c.Key, c.Name, null, c.Runner, c.Key)))
            .Where(r => r.HasConsole || r.HasResolution || r.HasGpu)
            .ToList();
        if (CurrentPresetRunner == null) _presetRunnerKey = _presetRunners.FirstOrDefault()?.Key;
        _presetLoading = true;
        PresetView.PresetEveryRunnerBox.IsChecked = _config.PresetOnEveryRunner;
        _presetLoading = false;
        if (!_presetCardMibRead)
        {
            _presetCardMibRead = true;
            _ = ReadPresetCardMemoryAsync();
        }
        ShowPresetRunner();
    }

    /// <summary>The card's memory, for Balanced's "automatic by card"; read once, the page is shown again when it is known.</summary>
    private async Task ReadPresetCardMemoryAsync()
    {
        _presetCardMib = await GraphicsMemory.TotalMibAsync();
        if (_presetCardMib != null && PresetView?.IsVisible == true) ShowPresetRunner();
    }

    private void ShowPresetRunner()
    {
        var view = PresetView;
        var runner = CurrentPresetRunner;
        view.PresetEmptyText.IsVisible = runner == null;
        view.PresetCards.IsVisible = view.PresetRows.IsVisible = view.PresetNoteText.IsVisible =
            view.PresetEveryRunnerBox.IsVisible = view.PresetDefaultButton.IsVisible = view.PresetTag.IsVisible = runner != null;
        BuildPresetChips();
        if (runner == null) return;

        var matching = RunnerPreset.Matching(_config.RunnerPresets.GetValueOrDefault(runner.Key), PresetConsoleOf(runner),
            runner.HasResolution ? PresetResolutionOf(runner) : null, _presetCardMib);
        BuildPresetCards(matching);
        view.PresetNoteText.Text = matching == null
            ? $"{runner.Name} uses its own settings (Custom). Pick a card to change several of them at once, or fine-tune each row below."
            : $"{runner.Name} uses {PresetTitle(matching.Name)}. Each runner keeps its own preset; you can still fine-tune each row below.";
        view.PresetTagText.Text = $"{runner.Name} · {(matching == null ? "Custom" : PresetTitle(matching.Name))}";

        _presetLoading = true;
        try
        {
            view.PresetConsoleRow.IsVisible = runner.HasConsole;
            if (runner.HasConsole)
            {
                view.PresetConsoleHint.Text = runner.Cnf != null
                    ? "Series S asks less of the card (less video memory); Series X is sharper and heavier. Used by Quick Play."
                    : "Series S asks less of the card (less video memory); Series X is sharper and heavier.";
                FillPresetBox(view.PresetConsoleBox, PresetConsoleOf(runner), runner.Cnf != null
                    ? [("", "Ask when I play"), ("x", "Xbox Series X"), ("s", "Xbox Series S")]
                    : [("off", "Off (runner's default)"), ("x", "Xbox Series X"), ("s", "Xbox Series S")]);
            }
            view.PresetResolutionRow.IsVisible = runner.HasResolution;
            if (runner.HasResolution)
                FillPresetBox(view.PresetResolutionBox, PresetResolutionOf(runner),
                    RunnerResolutions.Select(r => r.Tag == "default" ? (r.Tag, "The game's (default)") : r).ToArray());
            view.PresetGpuRow.IsVisible = runner.HasGpu && !IsLeila(runner.Launch!);
            if (view.PresetGpuRow.IsVisible)
                FillPresetBox(view.PresetGpuBox, GpuFor(runner.Launch), [("off", "Off (default)"), ("nvidia", "NVIDIA"), ("amd", "AMD")]);
        }
        finally { _presetLoading = false; }
    }

    private static string PresetTitle(string upper) => upper[..1] + upper[1..].ToLowerInvariant();

    private static void FillPresetBox(ComboBox box, string value, (string Tag, string Label)[] items)
    {
        box.Items.Clear();
        foreach (var (tag, label) in items) box.Items.Add(new ComboBoxItem { Tag = tag, Content = label });
        box.SelectedItem = box.Items.OfType<ComboBoxItem>().FirstOrDefault(i => string.Equals(i.Tag as string, value, StringComparison.OrdinalIgnoreCase))
                           ?? box.Items[0];
    }

    private void BuildPresetChips()
    {
        var chips = PresetView.PresetRunnerChips;
        chips.Children.Clear();
        foreach (var runner in _presetRunners)
        {
            var on = runner.Key == _presetRunnerKey;
            var chip = new Button
            {
                Content = runner.Name,
                Padding = new Thickness(14, 7),
                CornerRadius = new CornerRadius(16),
                FontWeight = FontWeight.SemiBold,
                Cursor = new Cursor(StandardCursorType.Hand),
                Background = ThemeBrush(on ? "PressedBrush" : "PanelBrush"),
                BorderBrush = ThemeBrush(on ? "AccentBrush" : "BorderBrush"),
                BorderThickness = new Thickness(on ? 2 : 1),
                Foreground = ThemeBrush(on ? "TextBrightBrush" : "TextDimBrush"),
            };
            chip.Click += (_, _) => { _presetRunnerKey = runner.Key; ShowPresetRunner(); };
            chips.Children.Add(chip);
        }
    }

    private void BuildPresetCards(RunnerPreset? matching)
    {
        var cards = PresetView.PresetCards;
        cards.Children.Clear();
        foreach (var preset in RunnerPreset.All)
        {
            var on = preset == matching;
            var subtitle = preset.Console == "auto" && _presetCardMib is { } mib
                ? $"Series {preset.ConsoleFor(mib).ToUpperInvariant()} · picked for your {mib / 1024} GB card"
                : preset.Subtitle;
            var text = new StackPanel
            {
                VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(14, 0, 14, 10),
                Children =
                {
                    new TextBlock { Text = preset.Name, FontSize = 22, FontWeight = FontWeight.Bold, Foreground = Brushes.White },
                    new TextBlock { Text = subtitle, FontSize = 12, Foreground = new SolidColorBrush(Color.FromRgb(0xDD, 0xDD, 0xDD)), TextTrimming = TextTrimming.CharacterEllipsis },
                },
            };
            var shade = new Border
            {
                Background = new LinearGradientBrush
                {
                    StartPoint = new RelativePoint(0, 1, RelativeUnit.Relative), EndPoint = new RelativePoint(0, 0.2, RelativeUnit.Relative),
                    GradientStops = { new GradientStop(Color.FromArgb(0xE0, 0, 0, 0), 0), new GradientStop(Color.FromArgb(0, 0, 0, 0), 1) },
                },
            };
            var grid = new Grid();
            if (PresetImage(preset.Image) is { } image)
                grid.Children.Add(new Image { Source = image, Stretch = Stretch.UniformToFill, VerticalAlignment = VerticalAlignment.Top });
            grid.Children.Add(shade);
            grid.Children.Add(text);
            var card = new Border
            {
                Height = 128, CornerRadius = new CornerRadius(10), ClipToBounds = true, Child = grid,
                BorderBrush = on ? ThemeBrush("AccentBrush") : Brushes.Transparent, BorderThickness = new Thickness(2),
                Cursor = new Cursor(StandardCursorType.Hand), Margin = new Thickness(0, 0, 0, 2),
            };
            ToolTip.SetTip(card, $"Use {PresetTitle(preset.Name)} for {CurrentPresetRunner?.Name}");
            card.PointerPressed += (_, e) =>
            {
                if (e.GetCurrentPoint(card).Properties.IsLeftButtonPressed) ApplyPreset(preset);
            };
            cards.Children.Add(card);
        }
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
        catch (Exception ex) when (ex is IOException or FileNotFoundException or ArgumentException) { }
        return _presetImages[name] = bitmap;
    }

    private string PresetConsoleOf(PresetRunner runner)
    {
        if (runner.Cnf != null) return _config.CnfQuickPlayConsoleMode.GetValueOrDefault(runner.CnfKey, "");
        var id = runner.Launch!.Id;
        if (_config.ConsoleMode.TryGetValue(id, out var m) && m is "x" or "s" or "off") return m;
        return _config.SeriesS.GetValueOrDefault(id) ? "s" : "off";
    }

    private string PresetResolutionOf(PresetRunner runner) => _config.Resolution.GetValueOrDefault(runner.CnfKey, "default");

    private void SetPresetConsole(PresetRunner runner, string mode)
    {
        if (!runner.HasConsole) return;
        if (runner.Cnf != null)
        {
            if (mode is "s" or "x") _config.CnfQuickPlayConsoleMode[runner.CnfKey] = mode;
            else _config.CnfQuickPlayConsoleMode.Remove(runner.CnfKey);
            return;
        }
        _config.ConsoleMode[runner.Launch!.Id] = mode is "s" or "x" ? mode : "off";
        _config.SeriesS.Remove(runner.Launch.Id);   // the old Series S choice is replaced by ConsoleMode
    }

    private void ApplyPreset(RunnerPreset preset)
    {
        if (CurrentPresetRunner is not { } current) return;
        var targets = _config.PresetOnEveryRunner ? _presetRunners : [current];
        foreach (var runner in targets)
        {
            SetPresetConsole(runner, preset.ConsoleFor(_presetCardMib));
            if (runner.HasResolution) _config.Resolution[runner.CnfKey] = preset.Resolution;
            _config.RunnerPresets[runner.Key] = preset.Id;
        }
        _configService.Save(_config);
        AfterPresetChange();
    }

    /// <summary>The other pages show the new settings, and this page shows which card still matches.</summary>
    private void AfterPresetChange()
    {
        UpdateConsoleState();
        UpdateGpuState();
        ShowPresetRunner();
    }

    internal void PresetConsoleChanged()
    {
        if (_presetLoading || CurrentPresetRunner is not { } runner || PresetView.PresetConsoleBox.SelectedItem is not ComboBoxItem { Tag: string mode }) return;
        if (mode == PresetConsoleOf(runner)) return;
        SetPresetConsole(runner, mode);
        _configService.Save(_config);
        AfterPresetChange();
    }

    internal void PresetResolutionChanged()
    {
        if (_presetLoading || CurrentPresetRunner is not { HasResolution: true } runner
            || PresetView.PresetResolutionBox.SelectedItem is not ComboBoxItem { Tag: string size }) return;
        if (size == PresetResolutionOf(runner)) return;
        _config.Resolution[runner.CnfKey] = size;
        _configService.Save(_config);
        AfterPresetChange();
    }

    internal void PresetGpuChanged()
    {
        if (_presetLoading || CurrentPresetRunner is not { Launch: { } profile } || PresetView.PresetGpuBox.SelectedItem is not ComboBoxItem { Tag: string gpu }) return;
        if (gpu == GpuFor(profile)) return;
        _config.RunnerGpu[profile.Id] = gpu;
        _configService.Save(_config);
        AfterPresetChange();
    }

    internal void PresetEveryRunnerChanged()
    {
        if (_presetLoading) return;
        _config.PresetOnEveryRunner = PresetView.PresetEveryRunnerBox.IsChecked == true;
        _configService.Save(_config);
    }

    /// <summary>Back to default: the runner's rows go back to what it starts with when nothing was chosen.</summary>
    internal void PresetDefault_Click()
    {
        if (CurrentPresetRunner is not { } runner) return;
        _config.RunnerPresets.Remove(runner.Key);
        if (runner.Cnf != null) _config.CnfQuickPlayConsoleMode.Remove(runner.CnfKey);
        if (runner.HasResolution) _config.Resolution.Remove(runner.CnfKey);
        if (runner.Launch is { } profile)
        {
            _config.ConsoleMode.Remove(profile.Id);
            _config.SeriesS.Remove(profile.Id);
            _config.RunnerGpu.Remove(profile.Id);
        }
        _configService.Save(_config);
        AfterPresetChange();
    }
}
