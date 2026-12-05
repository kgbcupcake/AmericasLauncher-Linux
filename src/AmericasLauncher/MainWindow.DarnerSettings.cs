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
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using AmericasLauncher.Controls;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>Darner page: Game Settings, read from and written to the game's own darner-settings.txt.</summary>
public partial class MainWindow
{
    // ---- Darner: DLSS settings (the game's own settings file) -----------------------------------

    /// <summary>The Series S scene sizes and the DLSS mode of each: one choice (1080 = DLAA, 720 = Quality, ...).</summary>
    private static readonly (string Size, string Mode)[] NvSeriesSModes =
        { ("1080", "dlaa"), ("720", "quality"), ("626", "balanced"), ("540", "performance"), ("360", "ultraperformance") };

    private bool _nvLoading;
    private bool _nvDirty;

    /// <summary>%LOCALAPPDATA%\darner\darner-settings.txt (or VICTORY_HOME), the file the game's F1 menu saves to.</summary>
    private static string NvSettingsPath()
    {
        var home = Environment.GetEnvironmentVariable("VICTORY_HOME");
        var dir = !string.IsNullOrWhiteSpace(home)
            ? home
            : Path.Combine(Platforms.Current.RunnerLocalAppData, "darner");   // Linux: inside the Wine prefix
        return Path.Combine(dir, "darner-settings.txt");
    }

    /// <summary>KEY=value lines of the file (the last one of a key wins); a missing file is empty.</summary>
    private static Dictionary<string, string> NvReadSettings()
    {
        var d = new Dictionary<string, string>(StringComparer.Ordinal);
        try
        {
            var path = NvSettingsPath();
            if (!File.Exists(path)) return d;
            foreach (var line in File.ReadAllLines(path))
            {
                var i = line.IndexOf('=');
                if (i <= 0) continue;
                var key = line[..i].Trim();
                if (key.StartsWith("DARNER_", StringComparison.Ordinal)) d[key] = line[(i + 1)..].Trim();
            }
        }
        catch { /* unreadable: the defaults are shown */ }
        return d;
    }

    private static string NvSelectedTag(ComboBox box) =>
        (box.SelectedItem as ComboBoxItem)?.Tag as string ?? "";

    private static void NvSelectTag(ComboBox box, string tag, string fallback)
    {
        foreach (var o in box.Items)
            if (o is ComboBoxItem it && string.Equals(it.Tag as string, tag, StringComparison.Ordinal))
            {
                box.SelectedItem = it;
                return;
            }
        if (tag != fallback) NvSelectTag(box, fallback, fallback);
    }

    private static string NvSizeForMode(string mode) =>
        NvSeriesSModes.FirstOrDefault(m => m.Mode == mode).Size ?? "720";

    /// <summary>Shows what the settings file holds (the game's own defaults for what it does not hold).</summary>
    private void LoadNvidiaSettings()
    {
        if (NvDlssBox == null) return;
        // The file is created by the game's first run: without it the settings stay locked.
        var exists = File.Exists(NvSettingsPath());
        NvSettingsBody.IsEnabled = exists;
        NvSettingsLockText.IsVisible = !(exists);
        if (!exists) { NvSettingsStatus.Text = ""; return; }
        if (_nvDirty) return;
        var d = NvReadSettings();
        string Get(string key, string def) => d.TryGetValue(key, out var v) ? v : def;

        _nvLoading = true;
        try
        {
            var dlss = Get("DARNER_MENU_DLSS", "quality");
            NvSelectTag(NvDlssBox, dlss, "quality");
            var fg = Get("DARNER_MENU_FRAMEGEN", "0");
            NvSelectTag(NvFramegenBox, fg == "1" ? "2" : fg, "0");   // "1" is from an older file: 2x
            NvSelectTag(NvFgTypeBox, Get("DARNER_MENU_FG_TYPE", "auto"), "auto");
            NvSelectTag(NvFpsBox, Get("DARNER_MENU_FPS", "1000"), "1000");
            NvSelectTag(NvConsoleBox, Get("DARNER_MENU_CONSOLE", "series-x"), "series-x");
            NvSelectTag(NvXResBox, Get("DARNER_MENU_RES", "1440"), "1440");
            NvSelectTag(NvSResBox, Get("DARNER_MENU_S_RES", NvSizeForMode(dlss)), "720");
            NvSelectTag(NvModelBox, Get("DARNER_DLSS_PRESET", ""), "");
            NvSelectTag(NvTexQualityBox, Get("DARNER_TEXTURE_QUALITY", "full"), "full");
            NvMfgCheck.IsChecked = Get("DARNER_MFG_UNLOCKER", "") == "1";
            NvFpsLineCheck.IsChecked = Get("DARNER_FPS_LINE", "1") != "0";
            NvPanelCheck.IsChecked = Get("DARNER_PANEL", "0") == "1";
            NvFullscreenCheck.IsChecked = Get("DARNER_FULLSCREEN", "") == "1";
            NvMouseCheck.IsChecked = Get("DARNER_MOUSE_CAPTURE", "") == "1";
            NvMnkCheck.IsChecked = Get("DARNER_MNK", "") == "1";
            LoadNvOther(d);
            NvUpdatePictureRows();
        }
        finally { _nvLoading = false; }
        NvSettingsStatus.Text = "Loaded from " + Win(NvSettingsPath());
    }

    internal void NvSettingsExpander_Expanded(object? sender, RoutedEventArgs e) => LoadNvidiaSettings();

    /// <summary>The default mouse and keyboard keys (bindings.ini); the game's F1 > KEY BINDINGS changes them.</summary>
    internal async void NvKeybinds_Click(object? sender, RoutedEventArgs e)
    {
        await new KeybindsWindow(Path.GetDirectoryName(NvSettingsPath()) ?? "").ShowDialog(this);
    }

    // ---- Darner: "Other settings" (the rest of the game's F1 menu) ---------------------------------

    private readonly Dictionary<string, Control> _nvOtherControls = new();

    /// <summary>Builds the controls of every F1 menu setting that has no control of its own above.</summary>
    private void BuildNvOtherSettings()
    {
        var gray = new SolidColorBrush(Color.FromRgb(0x94, 0xA3, 0xB8));
        foreach (var group in NvOtherSettings.All.GroupBy(d => d.Group))
        {
            NvOtherPanel.Children.Add(new TextBlock
            {
                Text = group.Key,
                FontSize = 12.5,
                FontWeight = FontWeight.Bold,
                Foreground = Brushes.White,
                Margin = new Thickness(0, 8, 0, 8)
            });
            var wrap = new WrapPanel();
            foreach (var def in group) wrap.Children.Add(BuildNvOtherRow(def, gray));
            NvOtherPanel.Children.Add(wrap);
        }
    }

    private static bool NvIsSwitch(NvOtherSetting def) =>
        !def.IsText && def.Values.Length == 2 &&
        def.Values.Any(v => v.Label == "On") && def.Values.Any(v => v.Label == "Off");

    private Control BuildNvOtherRow(NvOtherSetting def, IBrush labelBrush)
    {
        if (NvIsSwitch(def))
        {
            var box = new CheckBox
            {
                Content = def.Label,
                [ToolTip.TipProperty] = def.Hint,
                Width = 270,
                Margin = new Thickness(0, 0, 24, 10),
                FontSize = 13
            };
            box.IsCheckedChanged += NvSetting_Changed;
            _nvOtherControls[def.Key] = box;
            return box;
        }

        var panel = new StackPanel { Margin = new Thickness(0, 0, 24, 12), Width = 270 };
        panel.Children.Add(new TextBlock
        {
            Text = def.Label.ToUpperInvariant(),
            FontSize = 11.5,
            FontWeight = FontWeight.SemiBold,
            Foreground = labelBrush,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 0, 4),
            [ToolTip.TipProperty] = def.Hint
        });

        if (def.IsText)
        {
            var text = new TextBox
            {
                Width = 260,
                HorizontalAlignment = HorizontalAlignment.Left,
                [ToolTip.TipProperty] = def.Hint,
                FontSize = 13
            };
            text.Theme = Dialogs.Theme("ModernTextBox");
            text.TextChanged += (_, _) => { if (!_nvLoading && IsLoaded) _nvDirty = true; };
            _nvOtherControls[def.Key] = text;
            panel.Children.Add(text);
            return panel;
        }

        var combo = new ComboBox { Width = 260, HorizontalAlignment = HorizontalAlignment.Left, [ToolTip.TipProperty] = def.Hint };
        combo.Theme = Dialogs.Theme("ModernComboBox");
        foreach (var (value, label) in def.Values)
            combo.Items.Add(new ComboBoxItem { Tag = value, Content = label });
        combo.SelectedIndex = 0;
        combo.SelectionChanged += NvSetting_Changed;
        _nvOtherControls[def.Key] = combo;
        panel.Children.Add(combo);
        return panel;
    }

    /// <summary>Shows what the settings file holds for the other settings (the game's own default for what it does not hold).</summary>
    private void LoadNvOther(Dictionary<string, string> file)
    {
        foreach (var def in NvOtherSettings.All)
        {
            if (!_nvOtherControls.TryGetValue(def.Key, out var control)) continue;
            var value = file.TryGetValue(def.Key, out var v) ? v : def.Default;
            // The game's own reading: water light is on unless "0"; an empty shadow lift is 0.
            if (def.Key == "DARNER_WATER_LIGHT" && value != "0") value = "";
            if (def.Key == "DARNER_SHADOW_LIFT" && value == "") value = "0";

            switch (control)
            {
                case CheckBox box:
                    box.IsChecked = value == def.Values.First(x => x.Label == "On").Value;
                    break;
                case TextBox text:
                    text.Text = value;
                    break;
                case ComboBox combo:
                    NvSelectTag(combo, value, def.Default);
                    break;
            }
        }
    }

    /// <summary>The key / value / game-default triples of the other settings, for the settings file.</summary>
    private IEnumerable<(string Key, string Value, string Default)> NvOtherWanted()
    {
        foreach (var def in NvOtherSettings.All)
        {
            if (!_nvOtherControls.TryGetValue(def.Key, out var control)) continue;
            string value = control switch
            {
                CheckBox box =>
                    def.Values.First(x => x.Label == (box.IsChecked == true ? "On" : "Off")).Value,
                TextBox text =>
                    (text.Text ?? "").Replace("\r", "").Replace("\n", "").Trim(),
                ComboBox combo => NvSelectedTag(combo),
                _ => def.Default
            };
            yield return (def.Key, value, def.Default);
        }
    }

    private void NvUpdatePictureRows()
    {
        var s = NvSelectedTag(NvConsoleBox) == "series-s";
        NvSResRow.IsVisible = s;
        NvXResRow.IsVisible = !(s);
    }

    internal void NvSetting_Changed(object? sender, RoutedEventArgs e)
    {
        if (!_nvLoading && IsLoaded) _nvDirty = true;
    }

    /// <summary>On Series S the picture size and the DLSS mode are one setting: DLSS sets the size, the size sets DLSS.</summary>
    internal void NvDlss_Changed(object? sender, RoutedEventArgs e)
    {
        if (_nvLoading || !IsLoaded) return;   // (also skips the events of InitializeComponent)
        _nvDirty = true;
        if (NvSelectedTag(NvConsoleBox) != "series-s") return;
        _nvLoading = true;
        try { NvSelectTag(NvSResBox, NvSizeForMode(NvSelectedTag(NvDlssBox)), "720"); }
        finally { _nvLoading = false; }
    }

    internal void NvSRes_Changed(object? sender, RoutedEventArgs e)
    {
        if (_nvLoading || !IsLoaded) return;   // (also skips the events of InitializeComponent)
        _nvDirty = true;
        if (NvSelectedTag(NvConsoleBox) != "series-s") return;
        var size = NvSelectedTag(NvSResBox);
        var dlssOff = NvSelectedTag(NvDlssBox) == "off";
        // DLSS off is the game's own 720; 720 picked then leaves it off.
        if (dlssOff && size == "720") return;
        var mode = NvSeriesSModes.FirstOrDefault(m => m.Size == size).Mode;
        if (mode == null) return;
        _nvLoading = true;
        try { NvSelectTag(NvDlssBox, mode, "quality"); }
        finally { _nvLoading = false; }
    }

    internal void NvConsole_Changed(object? sender, RoutedEventArgs e)
    {
        if (_nvLoading || !IsLoaded) return;   // (also skips the events of InitializeComponent)
        _nvDirty = true;
        NvUpdatePictureRows();
    }

    /// <summary>Writes the settings above into darner-settings.txt; every other line of the file stays as it is.</summary>
    internal void NvSaveSettings_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            var dlss = NvSelectedTag(NvDlssBox);
            var series = NvSelectedTag(NvConsoleBox);
            // (key, value, the value the game assumes when the key is missing: then a missing key stays missing)
            var wanted = new List<(string Key, string Value, string Default)>
            {
                ("DARNER_MENU_DLSS", dlss, "quality"),
                ("DARNER_MENU_FRAMEGEN", NvSelectedTag(NvFramegenBox), "0"),
                ("DARNER_MENU_FG_TYPE", NvSelectedTag(NvFgTypeBox), "auto"),
                ("DARNER_MFG_UNLOCKER", NvMfgCheck.IsChecked == true ? "1" : "", ""),
                ("DARNER_MENU_FPS", NvSelectedTag(NvFpsBox), "1000"),
                ("DARNER_FPS_LINE", NvFpsLineCheck.IsChecked == true ? "1" : "0", "1"),
                ("DARNER_PANEL", NvPanelCheck.IsChecked == true ? "1" : "0", "0"),
                ("DARNER_FULLSCREEN", NvFullscreenCheck.IsChecked == true ? "1" : "", ""),
                ("DARNER_MOUSE_CAPTURE", NvMouseCheck.IsChecked == true ? "1" : "", ""),
                ("DARNER_MNK", NvMnkCheck.IsChecked == true ? "1" : "", ""),
                ("DARNER_MENU_CONSOLE", series, "series-x"),
                ("DARNER_DLSS_PRESET", NvSelectedTag(NvModelBox), ""),
                ("DARNER_TEXTURE_QUALITY", NvSelectedTag(NvTexQualityBox), "full")
            };
            if (series == "series-s")
                wanted.Add(("DARNER_MENU_S_RES", NvSelectedTag(NvSResBox), NvSizeForMode(dlss)));
            else
                wanted.Add(("DARNER_MENU_RES", NvSelectedTag(NvXResBox), "1440"));

            wanted.AddRange(NvOtherWanted());

            var path = NvSettingsPath();
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            var lines = File.Exists(path) ? File.ReadAllLines(path).ToList() : new List<string>();

            foreach (var (key, value, def) in wanted)
            {
                var found = false;
                for (var i = 0; i < lines.Count; i++)
                {
                    var eq = lines[i].IndexOf('=');
                    if (eq <= 0 || lines[i][..eq].Trim() != key) continue;
                    lines[i] = key + "=" + value;
                    found = true;
                }
                if (!found && value != def) lines.Add(key + "=" + value);
            }
            if (lines.Count == 0 || !lines.Any(l => l.Trim().Length > 0))
                lines.Insert(0, "# Saved by the F1 menu; applied over the play settings at every start (an empty value: unset).");

            File.WriteAllText(path, string.Join("\r\n", lines) + "\r\n", new System.Text.UTF8Encoding(false));
            _nvDirty = false;
            NvSettingsStatus.Text = "Saved. Applies at the next start of darner.exe.";
            NvidiaLog("Settings saved to " + path);
        }
        catch (Exception ex)
        {
            NvSettingsStatus.Text = "Could not save: " + ex.Message;
        }
    }
}
