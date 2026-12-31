// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using AmericasLauncher.Controls;
using AmericasLauncher.Models;
using AmericasLauncher.Services;
using System.IO;

namespace AmericasLauncher;

/// <summary>
/// CNF's "3. Game settings": the options of the game's F10 menu. Picture is shown directly, Untested under Other settings.
/// Each change is written into the game's settings.ini (data\TITLE_ID\settings.ini) at once, like the game's own menu does.
/// </summary>
public partial class MainWindow
{
    private const string CnfPictureSection = "picture";
    private const string CnfUntestedSection = "untested";

    private readonly Dictionary<string, ComboBox> _cnfCombos = new();
    private bool _cnfLoading;
    private readonly List<Control> _cnfVodkaRows = new();   // VODKA's own picture options, shown for the VODKA family only

    /// <summary>The title's data folder (data\TITLE_ID), where settings.ini and saves are. Null until the game has made it.</summary>
    /// <remarks>Resolved through <see cref="CnfGameData"/>, the data Play passes, never from the runner's folder alone.</remarks>
    private string? CnfTitleFolder() => TryCnfGameData(out _) is { } data ? RunnerGameData.TitleFolder(data.DataRoot) : null;

    private void BuildCnfSettings()
    {
        if (CnfPicturePanel == null || _cnfCombos.Count > 0) return;
        foreach (var s in CnfSettings.Picture) CnfPicturePanel.Children.Add(BuildCnfRow(s, CnfPictureSection));
        foreach (var s in CnfSettings.VodkaPicture)
        {
            var row = BuildCnfRow(s, CnfPictureSection);
            _cnfVodkaRows.Add(row);
            CnfPicturePanel.Children.Add(row);
        }
        foreach (var s in CnfSettings.Untested) CnfOtherPanel.Children.Add(BuildCnfRow(s, CnfUntestedSection));
    }

    private Control BuildCnfRow(CnfSetting s, string section)
    {
        var panel = new StackPanel { Margin = new Thickness(0, 0, 24, 12), Width = 270 };
        var label = new TextBlock
        {
            Text = s.Label.ToUpperInvariant(),
            FontSize = 11.5,
            FontWeight = FontWeight.SemiBold,
            Foreground = Hex("#94A3B8"),
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 0, 4)
        };
        ToolTip.SetTip(label, s.Hint);
        panel.Children.Add(label);

        var combo = new ComboBox { Width = 260, HorizontalAlignment = HorizontalAlignment.Left, Theme = Dialogs.Theme("ModernComboBox") };
        ToolTip.SetTip(combo, s.Hint);
        foreach (var (value, text) in s.Values)
            combo.Items.Add(new ComboBoxItem { Tag = value, Content = text });
        combo.SelectedIndex = 0;
        combo.SelectionChanged += (_, _) =>
        {
            if (!_cnfLoading && combo.SelectedItem is ComboBoxItem { Tag: string value })
                CnfWriteSetting(s.Key, section, value);
        };
        _cnfCombos[s.Key] = combo;
        panel.Children.Add(combo);
        return panel;
    }

    /// <summary>Shows what settings.ini holds (the game's default for what it does not hold). Disabled until the title's folder exists.</summary>
    private void LoadCnfSettings()
    {
        if (CnfSettingsStatusText == null) return;
        BuildCnfSettings();
        LoadCnfLaunchOptions();
        foreach (var row in _cnfVodkaRows) row.IsVisible = CnfIsVodka;
        var title = CnfTitleFolder();
        CnfPicturePanel.IsEnabled = title != null;
        CnfOtherExpander.IsEnabled = title != null;
        if (TryCnfGameData(out var profileError) == null)
        {
            CnfSettingsStatusText.Text = profileError;
            return;
        }
        if (title == null)
        {
            CnfSettingsStatusText.Text = "Not found yet. Start CNF once, so its data\\TITLE_ID folder is made, then open this page again.";
            return;
        }

        var file = Path.Combine(title, "settings.ini");
        Dictionary<string, string> values;
        string text;
        try
        {
            text = File.Exists(file) ? File.ReadAllText(file) : "";
            values = CnfService.ParseIniValues(text);
        }
        catch (Exception ex)
        {
            CnfSettingsStatusText.Text = "settings.ini could not be read: " + ex.Message;
            return;
        }
        // Upstream v3.5.0 (PR #997): a build that writes "; Values: ..." above its keys shows exactly its own options.
        // The fixed lists stay for a file without these comments (an older build, or none yet).
        if (ShowAnnotatedCnfSettings(file, text))
        {
            CnfSettingsStatusText.Text = "These are the options of this build's own settings.ini. Changes are written to " + Win(file) + " at once. Some take effect at the next start.";
            return;
        }
        _cnfLoading = true;
        try
        {
            foreach (var s in CnfSettings.Picture.Concat(CnfSettings.VodkaPicture).Concat(CnfSettings.Untested))
            {
                if (!_cnfCombos.TryGetValue(s.Key, out var box)) continue;
                var value = values.TryGetValue(s.Key, out var v) ? v : s.Default;
                var index = Array.FindIndex(s.Values, x => x.Value == value);
                box.SelectedIndex = index < 0 ? 0 : index;
            }
        }
        finally { _cnfLoading = false; }
        CnfSettingsStatusText.Text = "Changes are written to " + Win(file) + " at once. Some take effect at the next start.";
    }

    private readonly List<Control> _cnfAnnotatedRows = new();

    /// <summary>
    /// Builds the rows from the annotated entries of settings.ini, hiding the fixed rows. False (fixed rows shown again)
    /// when the file has no annotations. The resolution is left out for the runners whose own Resolution picker is
    /// passed at the start (LARP_RESOLUTION), which wins over the file.
    /// </summary>
    private bool ShowAnnotatedCnfSettings(string file, string text)
    {
        foreach (var row in _cnfAnnotatedRows) (row.Parent as Panel)?.Children.Remove(row);
        _cnfAnnotatedRows.Clear();
        var annotated = CnfIni.Rows(text).Where(r => r.Setting != null)
            .GroupBy(r => (r.Section, r.Key)).Select(g => g.Last()).ToList();
        var ownResolution = true;   // every runner's Resolution box is passed at its start
        if (ownResolution) annotated.RemoveAll(r => r.Key == "resolution");
        var fixedRows = CnfPicturePanel.Children.Concat(CnfOtherPanel.Children).ToList();
        foreach (var row in fixedRows) row.IsVisible = annotated.Count == 0 && (!_cnfVodkaRows.Contains(row) || CnfIsVodka);
        if (annotated.Count == 0) return false;
        foreach (var row in annotated)
        {
            var control = BuildAnnotatedCnfRow(file, row);
            _cnfAnnotatedRows.Add(control);
            (row.Section == CnfPictureSection ? CnfPicturePanel : CnfOtherPanel).Children.Add(control);
        }
        return true;
    }

    private Control BuildAnnotatedCnfRow(string file, CnfIni.Row row)
    {
        var setting = row.Setting!;
        var (section, key) = (row.Section, row.Key);
        var stored = row.Value;
        var panel = new StackPanel { Margin = new Thickness(0, 0, 24, 12), Width = 270 };
        var label = new TextBlock
        {
            Text = setting.Label.ToUpperInvariant(), FontSize = 11.5, FontWeight = FontWeight.SemiBold, Foreground = Hex("#94A3B8"),
            TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 4)
        };
        ToolTip.SetTip(label, setting.Hint);
        panel.Children.Add(label);
        bool Save(string value)
        {
            try
            {
                CnfIni.Save(file, section, key, value, stored);
                stored = value;
                CnfSettingsStatusText.Text = $"{key} = {value} written to settings.ini.";
                return true;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or InvalidOperationException)
            {
                CnfSettingsStatusText.Text = "Not written: " + ex.Message;
                return false;
            }
        }
        if (setting.FreeForm || (section == "layer" && key == "pipeline_cache_dir"))
        {
            // A value of the user's own, such as a folder: typed, then applied.
            var line = new DockPanel { Width = 260, HorizontalAlignment = HorizontalAlignment.Left };
            var apply = new Button { Content = "Apply", Theme = Dialogs.Theme("SecondaryButton"), Margin = new Thickness(6, 0, 0, 0) };
            DockPanel.SetDock(apply, Dock.Right);
            var field = new TextBox { Text = stored };
            ToolTip.SetTip(field, setting.Hint);
            apply.Click += (_, _) =>
            {
                var value = (field.Text ?? "").Trim();
                if (value.Length == 0) value = "default";
                if (value != stored && !Save(value)) field.Text = stored;
            };
            line.Children.Add(apply);
            line.Children.Add(field);
            panel.Children.Add(line);
            return panel;
        }
        var combo = new ComboBox { Width = 260, HorizontalAlignment = HorizontalAlignment.Left, Theme = Dialogs.Theme("ModernComboBox") };
        ToolTip.SetTip(combo, setting.Hint);
        foreach (var (value, text) in setting.Values) combo.Items.Add(new ComboBoxItem { Tag = value, Content = text });
        if (!setting.Values.Any(v => v.Value == stored)) combo.Items.Add(new ComboBoxItem { Tag = stored, Content = stored });
        combo.SelectedItem = combo.Items.OfType<ComboBoxItem>().First(i => (string)i.Tag! == stored);
        combo.SelectionChanged += (_, _) =>
        {
            if (combo.SelectedItem is not ComboBoxItem { Tag: string value } || value == stored) return;
            if (!Save(value)) combo.SelectedItem = combo.Items.OfType<ComboBoxItem>().First(i => (string)i.Tag! == stored);
        };
        panel.Children.Add(combo);
        return panel;
    }

    private void CnfWriteSetting(string key, string section, string value)
    {
        var title = CnfTitleFolder();
        if (title == null) return;
        var file = Path.Combine(title, "settings.ini");
        try
        {
            var text = CnfService.SetIniValue(File.Exists(file) ? File.ReadAllText(file) : "", section, key, value);
            var temp = file + ".new";
            File.WriteAllText(temp, text);
            File.Move(temp, file, overwrite: true);
            CnfSettingsStatusText.Text = $"{key} = {value} written to settings.ini.";
        }
        catch (Exception ex)
        {
            CnfSettingsStatusText.Text = "Not written: " + ex.Message;
        }
    }

    /// <summary>
    /// The keys of options.ini (upstream v3.4.5's launch options in Game Settings), with the values its comments name.
    /// Only the keys this port's own start reads for the shown runner are offered (CnfService.PlanStart and PlanGimzzyStart):
    /// on Linux the package's launch.ps1 does not run, so another key would be written and never used.
    /// </summary>
    private void LoadCnfLaunchOptions()
    {
        if (CnfLaunchPanel == null) return;
        CnfLaunchPanel.Children.Clear();
        CnfLaunchExpander.IsVisible = false;
        if (CnfIsVodka || CnfIsMiniXs) return;
        var file = Path.Combine(CnfFolderPath, "options.ini");
        if (!File.Exists(file)) return;
        string[] read = CnfIsGimzzy
            ? ["frame_rate", "stream_budget", "recording_threads", "keyboard", "shader_wait", "ray_tracing", "graphics", "detailed_log"]
            : ["frame_rate", "stream_budget"];
        List<CnfLaunchOptions.Option> options;
        try { options = CnfLaunchOptions.Read(File.ReadAllText(file)); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return; }
        foreach (var option in options.Where(o => read.Contains(o.Key.ToLowerInvariant())))
            CnfLaunchPanel.Children.Add(BuildCnfLaunchRow(file, option));
        CnfLaunchExpander.IsVisible = CnfLaunchPanel.Children.Count > 0;
    }

    private Control BuildCnfLaunchRow(string file, CnfLaunchOptions.Option option)
    {
        var hint = "options.ini, read at each Play. " + option.Hint;
        var panel = new StackPanel { Margin = new Thickness(0, 0, 24, 12), Width = 270 };
        var label = new TextBlock
        {
            Text = Localizer.T(option.Label).ToUpperInvariant(), FontSize = 11.5, FontWeight = FontWeight.SemiBold,
            Foreground = Hex("#94A3B8"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 4),
        };
        ToolTip.SetTip(label, hint);
        panel.Children.Add(label);
        var stored = option.Value;

        void Save(string value)
        {
            value = value.Trim();
            if (value.Length == 0 || value.Equals(stored, StringComparison.OrdinalIgnoreCase)) return;
            try
            {
                CnfIni.Save(file, "", option.Key, value, stored, StringComparison.OrdinalIgnoreCase);
                stored = value;
                CnfSettingsStatusText.Text = $"{option.Key} = {value} written to options.ini. It applies from the next Play.";
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
            {
                CnfSettingsStatusText.Text = "Not written: " + ex.Message;
            }
        }

        if (option.FreeForm)
        {
            var box = new TextBox { Width = 260, HorizontalAlignment = HorizontalAlignment.Left, Text = option.Value,
                Watermark = string.Join(", ", option.Choices) };
            ToolTip.SetTip(box, hint);
            box.LostFocus += (_, _) => Save(box.Text ?? "");
            box.KeyDown += (_, e) => { if (e.Key == Avalonia.Input.Key.Enter) Save(box.Text ?? ""); };
            panel.Children.Add(box);
        }
        else
        {
            var combo = new ComboBox { Width = 260, HorizontalAlignment = HorizontalAlignment.Left, Theme = Dialogs.Theme("ModernComboBox") };
            ToolTip.SetTip(combo, hint);
            foreach (var choice in option.Choices) combo.Items.Add(new ComboBoxItem { Tag = choice, Content = choice });
            combo.SelectedIndex = Math.Max(0, Array.FindIndex(option.Choices, c => c.Equals(option.Value, StringComparison.OrdinalIgnoreCase)));
            combo.SelectionChanged += (_, _) => { if (combo.SelectedItem is ComboBoxItem { Tag: string v }) Save(v); };
            panel.Children.Add(combo);
        }
        return panel;
    }
}
