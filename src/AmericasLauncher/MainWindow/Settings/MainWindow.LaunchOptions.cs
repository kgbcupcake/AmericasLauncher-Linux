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

/// <summary>Settings: each runner's Launch Options (arguments and environment variables).</summary>
public partial class MainWindow
{
    /// <summary>
    /// Fills the runner dropdown with every runner and shows one runner's settings: the one already shown, else
    /// the runner selected on the Launch page, else the first one. The list is read each time Settings opens:
    /// the Launch page's runners, every Darner build this PC keeps, FoxHound and the Custom Runners.
    /// A runner that is not installed yet is listed too: its options are kept for when it is.
    /// </summary>
    private void LoadLaunchOptionsEditor()
    {
        FlushLaunchOptionsSave();
        LaunchEnvRows.ItemsSource = _envRows;

        var installed = _launchProfiles.Where(p => !IsCustomId(p.Id))
            .Concat(DarnerLaunchEntries())
            .Append(_foxHoundEntry)
            .Concat(_launchProfiles.Where(p => IsCustomId(p.Id)))
            .ToList();
        var requested = _launchOptionsTarget;
        _launchOptionsTarget = null;
        var target = installed.FirstOrDefault(p => p.Id == requested?.Id)
                     ?? installed.FirstOrDefault(p => p.Id == _launchOptionsRunner?.Id)
                     ?? installed.FirstOrDefault(p => p.Id == Selected?.Id)
                     ?? installed.FirstOrDefault();

        _loadingLaunchOptions = true;
        LaunchOptionsRunnerBox.ItemsSource = installed;
        LaunchOptionsRunnerBox.SelectedItem = target;
        _loadingLaunchOptions = false;

        var enabled = target != null;
        LaunchOptionsRunnerBox.IsEnabled = LaunchOptionsArgsBox.IsEnabled = enabled;
        AddEnvRowButton.IsEnabled = PasteEnvListButton.IsEnabled = RemoveAllEnvRowsButton.IsEnabled = enabled;

        if (target == null)
        {
            _launchOptionsRunner = null;
            _loadingLaunchOptions = true;
            ClearEnvRows();
            LaunchOptionsArgsBox.Text = "";
            _loadingLaunchOptions = false;
            UpdateEnvRowsEmptyText();
            SetLaunchOptionsStatus("No runners are installed yet. Install one on the Launch page first.", Brushes.LightSlateGray);
            UpdateRecommendedText();
            return;
        }

        ShowLaunchOptions(target);
    }

    /// <summary>Launch options are kept under this id for FoxHound (it is a program of its own, not in runners.json).</summary>
    private const string FoxHoundOptionsId = "foxhound";

    private readonly RunnerProfile _foxHoundEntry = new() { Id = FoxHoundOptionsId, Name = "FoxHound" };

    /// <summary>The id a Darner build's launch options are kept under: each build has its own.</summary>
    private static string DarnerOptionsId(RunnerBuild? build) => build == null ? "nvidia" : "nvidia:" + build.Sha256;

    private static bool IsDarnerOptionsId(string? id) =>
        id != null && (id.Equals("nvidia", StringComparison.OrdinalIgnoreCase) || id.StartsWith("nvidia:", StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// One dropdown entry for each Darner build the launcher keeps (read from the build list, in the Darner page's
    /// order: the build in use first), or a single "Darner" entry while there is no build yet.
    /// </summary>
    private List<RunnerProfile> DarnerLaunchEntries()
    {
        var active = NvActiveBuild();
        var entries = NvBuilds.Builds
            .OrderByDescending(b => b == active)
            .ThenByDescending(b => NvSortKey(b.Name), StringComparer.OrdinalIgnoreCase)
            .Select(b => new RunnerProfile { Id = DarnerOptionsId(b), Name = "Darner: " + b.Name })
            .ToList();
        if (entries.Count == 0) entries.Add(new RunnerProfile { Id = DarnerOptionsId(null), Name = "Darner" });
        return entries;
    }

    /// <summary>Loads one runner's saved launch options into the editor.</summary>
    private void ShowLaunchOptions(RunnerProfile profile)
    {
        _launchOptionsRunner = profile;
        UpdateRecommendedText();   // the recommended settings shown are this runner's
        var options = _launchStore.Get(profile.Id);

        _loadingLaunchOptions = true;
        ClearEnvRows();
        if (options != null)
            foreach (var (name, value) in options.Env) AddEnvRow(name, value);
        LaunchOptionsArgsBox.Text = options?.ExtraArgs ?? "";
        _loadingLaunchOptions = false;

        UpdateEnvRowsEmptyText();
        if (_launchStore.LoadProblem is { } problem)
            SetLaunchOptionsStatus(problem, Brushes.Orange);
        else
            SetLaunchOptionsStatus(DescribeLaunchOptions(options), Brushes.LightSlateGray);
    }

    /// <summary>The gear on a runner card: opens Settings with that runner's launch options (or Custom Runner settings).</summary>
    internal void OpenRunnerSettings_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: RunnerProfile profile }) return;
        e.Handled = true;

        // A fork of VODKA (or Vodka-RDNA) has its own runner page, shaped like that runner's.
        if (CnfSelectCustom(profile)) return;

        if (IsCustomId(profile.Id))
        {
            if (SettingsNavButton.IsChecked != true) SettingsNavButton.IsChecked = true;
            CustomRunnersExpander.IsExpanded = true;
            Dispatcher.UIThread.Post(() => CustomRunnerCard.BringIntoView(), DispatcherPriority.Loaded);
            return;
        }

        FlushLaunchOptionsSave();
        _launchOptionsTarget = profile;   // the editor switches to it when it next loads

        if (SettingsNavButton.IsChecked == true) LoadLaunchOptionsEditor();
        else SettingsNavButton.IsChecked = true;   // Nav_Checked loads the editor
        RunnerSettingsExpander.IsExpanded = true;
        Dispatcher.UIThread.Post(() => LaunchOptionsCard.BringIntoView(), DispatcherPriority.Loaded);
    }

    internal void LaunchOptionsRunner_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_loadingLaunchOptions || LaunchOptionsRunnerBox.SelectedItem is not RunnerProfile profile) return;
        if (profile.Id == _launchOptionsRunner?.Id) return;
        FlushLaunchOptionsSave();   // the previous runner's last edit is saved before switching
        ShowLaunchOptions(profile);
    }

    private EnvVarRow AddEnvRow(string name = "", string value = "")
    {
        var row = new EnvVarRow { Name = name, Value = value };
        row.PropertyChanged += EnvRow_PropertyChanged;
        _envRows.Add(row);
        UpdateEnvRowsEmptyText();
        return row;
    }

    private void ClearEnvRows()
    {
        foreach (var row in _envRows) row.PropertyChanged -= EnvRow_PropertyChanged;
        _envRows.Clear();
    }

    private void UpdateEnvRowsEmptyText()
    {
        var empty = _envRows.Count == 0;
        LaunchEnvEmptyText.IsVisible = empty;
        LaunchEnvHeader.IsVisible = !(empty);
    }

    private void EnvRow_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(EnvVarRow.Name) or nameof(EnvVarRow.Value)) ScheduleLaunchOptionsSave();
    }

    internal void LaunchOptionsArgs_TextChanged(object sender, TextChangedEventArgs e) =>
        ScheduleLaunchOptionsSave();

    internal void AddEnvRow_Click(object? sender, RoutedEventArgs e) => AddEnvRow();

    internal void RemoveEnvRow_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: EnvVarRow row }) return;
        row.PropertyChanged -= EnvRow_PropertyChanged;
        _envRows.Remove(row);
        UpdateEnvRowsEmptyText();
        ScheduleLaunchOptionsSave();
    }

    internal async void RemoveAllEnvRows_Click(object? sender, RoutedEventArgs e)
    {
        if (_launchOptionsRunner is not { } profile || _envRows.Count == 0) return;
        var answer = await LocBox.Show(this, $"Remove all {_envRows.Count} environment variable(s) for {profile.Name}?",
            "Remove all variables", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (answer != MessageBoxResult.Yes) return;
        ClearEnvRows();
        UpdateEnvRowsEmptyText();
        ScheduleLaunchOptionsSave();
    }

    /// <summary>Adds NAME=value lines from the clipboard; a name that already has a row gets the new value.</summary>
    internal async void PasteEnvList_Click(object? sender, RoutedEventArgs e)
    {
        string text;
        try { text = (Clipboard == null ? null : await Avalonia.Input.Platform.ClipboardExtensions.TryGetTextAsync(Clipboard)) ?? ""; }
        catch { text = ""; }

        var env = LaunchOptionsService.ParseEnv(text, out var errors);
        if (env.Count == 0)
        {
            SetLaunchOptionsStatus("Nothing to paste: copy lines like NAME=value first.", Brushes.IndianRed);
            return;
        }

        // Drop empty rows left from "Add variable" so the pasted list is not split by blanks.
        foreach (var blank in _envRows.Where(r => r.Name.Trim() == "" && r.Value.Trim() == "").ToList())
        {
            blank.PropertyChanged -= EnvRow_PropertyChanged;
            _envRows.Remove(blank);
        }

        foreach (var (name, value) in env)
        {
            var existing = _envRows.FirstOrDefault(r => string.Equals(r.Name.Trim(), name, StringComparison.OrdinalIgnoreCase));
            if (existing != null) existing.Value = value;
            else AddEnvRow(name, value);
        }

        UpdateEnvRowsEmptyText();
        FlushLaunchOptionsSave(force: true);
        if (errors.Count > 0)
            SetLaunchOptionsStatus(LaunchOptionsStatusText.Text + $" Skipped {errors.Count} line(s). {errors[0]}", Brushes.Orange);
    }

    /// <summary>Copies the variables as NAME=value lines (what Paste list reads), plus the extra arguments as a comment.</summary>
    internal async void CopyEnvList_Click(object? sender, RoutedEventArgs e)
    {
        var rows = _envRows.Where(r => r.Name.Trim() != "").ToList();
        var args = (LaunchOptionsArgsBox.Text ?? "").Trim();
        if (rows.Count == 0 && args == "")
        {
            SetLaunchOptionsStatus("Nothing to copy yet.", Brushes.LightSlateGray);
            return;
        }

        var sb = new System.Text.StringBuilder();
        if (_launchOptionsRunner != null) sb.Append("# ").Append(_launchOptionsRunner.Name).AppendLine(" launch options");
        if (args != "") sb.Append("# Extra arguments: ").AppendLine(args);
        foreach (var row in rows) sb.Append(row.Name.Trim()).Append('=').AppendLine(row.Value);

        try
        {
            if (Clipboard != null) await Clipboard.SetTextAsync(sb.ToString());
            SetLaunchOptionsStatus($"Copied {rows.Count} variable(s) to the clipboard.", Brushes.LimeGreen);
        }
        catch (Exception ex)
        {
            SetLaunchOptionsStatus("Could not copy: " + ex.Message, Brushes.IndianRed);
        }
    }

    /// <summary>Saves shortly after the last change, so typing does not write the file on every key.</summary>
    private void ScheduleLaunchOptionsSave()
    {
        if (_loadingLaunchOptions || _launchOptionsRunner == null) return;
        if (_launchOptionsSaveTimer == null)
        {
            _launchOptionsSaveTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(400) };
            _launchOptionsSaveTimer.Tick += (_, _) => FlushLaunchOptionsSave(force: true);
        }
        _launchOptionsSaveTimer.Stop();
        _launchOptionsSaveTimer.Start();
    }

    /// <summary>Saves now if a save is waiting (or always, with <paramref name="force"/>).</summary>
    private void FlushLaunchOptionsSave(bool force = false)
    {
        var pending = _launchOptionsSaveTimer?.IsEnabled == true;
        _launchOptionsSaveTimer?.Stop();
        if (pending || force) SaveLaunchOptions();
    }

    /// <summary>
    /// Saves the rows that are valid. A row with a missing, invalid or repeated name is marked and left out,
    /// and the status line says why. A fully empty row is ignored.
    /// </summary>
    private void SaveLaunchOptions()
    {
        if (_launchOptionsRunner is not { } profile) return;

        var env = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var problems = 0;
        string? firstProblem = null;
        for (var i = 0; i < _envRows.Count; i++)
        {
            var row = _envRows[i];
            var name = row.Name.Trim();
            var value = row.Value;   // used exactly as typed: spaces can matter in a value

            if (name == "" && value.Trim() == "") { row.Error = null; continue; }
            if (name == "") row.Error = "Add a name.";
            else if (!LaunchOptionsService.IsValidName(name)) row.Error = "A name cannot contain =.";
            else if (env.ContainsKey(name)) row.Error = "This name is already in a row above.";
            else if (LaunchOptionsService.CheckValue(value) is { } valueProblem) row.Error = valueProblem;
            else { env[name] = value; row.Error = null; continue; }

            problems++;
            firstProblem ??= $"Row {i + 1}: {row.Error}";
        }

        var options = new RunnerLaunchOptions { Env = env, ExtraArgs = (LaunchOptionsArgsBox.Text ?? "").Trim() };
        _launchStore.Set(profile.Id, options);
        if (_launchStore.Save() is { } saveError)
        {
            SetLaunchOptionsStatus("Not saved: " + saveError, Brushes.IndianRed);
            return;
        }

        var saved = "Saved. " + DescribeLaunchOptions(options);
        if (_launchStore.TakeNotice() is { } notice)
            SetLaunchOptionsStatus($"{saved} {notice}", Brushes.Orange);
        else if (problems > 0)
            SetLaunchOptionsStatus($"{saved} {problems} row(s) skipped. {firstProblem}", Brushes.Orange);
        else
            SetLaunchOptionsStatus(saved, Brushes.LimeGreen);
    }

    private static string DescribeLaunchOptions(RunnerLaunchOptions? options)
    {
        if (options is not { IsEmpty: false }) return "No launch options. It starts normally.";
        var text = $"{options.Env.Count} variable(s)";
        if (!string.IsNullOrWhiteSpace(options.ExtraArgs)) text += $", arguments: {options.ExtraArgs.Trim()}";
        return text + ".";
    }

    private void SetLaunchOptionsStatus(string text, IBrush color)
    {
        LaunchOptionsStatusText.Text = text;
        LaunchOptionsStatusText.Foreground = color;
    }
}
