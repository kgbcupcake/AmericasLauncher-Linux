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

/// <summary>The Release Notes page, and what happens when a page is chosen in the sidebar.</summary>
public partial class MainWindow
{
    // ---- Release Notes: every release note ---------------------------------------------------------------------------------

    private bool _releaseNotesLoaded;

    private void LoadReleaseNotes()
    {
        if (_releaseNotesLoaded) return;
        _releaseNotesLoaded = true;
        try
        {
            var asm = typeof(MainWindow).Assembly;
            var notes = asm.GetManifestResourceNames()
                .Where(n => n.StartsWith("relnotes/", StringComparison.Ordinal) && n.EndsWith(".md", StringComparison.OrdinalIgnoreCase))
                .Select(n =>
                {
                    var tag = Path.GetFileNameWithoutExtension(n["relnotes/".Length..]);
                    Version.TryParse(tag.TrimStart('v', 'V'), out var v);
                    return (Name: n, Tag: tag, Version: v ?? new Version(0, 0));
                })
                .OrderByDescending(n => n.Version)
                .ToList();

            foreach (var note in notes)
            {
                using var stream = asm.GetManifestResourceStream(note.Name);
                if (stream == null) continue;
                using var reader = new StreamReader(stream);
                var lines = new List<string>();
                foreach (var raw in reader.ReadToEnd().Split('\n'))
                {
                    var line = raw.TrimEnd('\r');
                    if (line.StartsWith("Installation:", StringComparison.OrdinalIgnoreCase) ||
                        line.StartsWith("Disclaimer:", StringComparison.OrdinalIgnoreCase) ||
                        line.StartsWith("What's new", StringComparison.OrdinalIgnoreCase)) continue;
                    line = line.Replace("**", "").Replace("`", "");
                    var trimmed = line.TrimStart();
                    if (trimmed.StartsWith("- "))
                        line = new string(' ', line.Length - trimmed.Length) + "•  " + trimmed[2..];
                    lines.Add(line);
                }
                var body = string.Join(Environment.NewLine, lines).Trim();

                ReleaseNotesPanel.Children.Add(new TextBlock
                {
                    Text = note.Tag,
                    FontSize = 15,
                    FontWeight = FontWeight.Bold,
                    Foreground = Dialogs.Hex("#F8FAFC"),
                    Margin = new Thickness(0, 10, 0, 4)
                });
                ReleaseNotesPanel.Children.Add(new TextBlock
                {
                    Text = body,
                    FontSize = 12.5,
                    TextWrapping = TextWrapping.Wrap,
                    Foreground = Dialogs.Hex("#CBD5E1")
                });
            }
        }
        catch { /* release notes are optional */ }
    }

    private async void Nav_Checked(object? sender, RoutedEventArgs e)
    {
        if (LaunchView == null || PortStatusView == null || RunnersView == null || SettingsView == null || NvidiaView == null || FoxHoundView == null || CnfView == null || VodkaView == null || HomeView == null || ReleaseNotesView == null || SessionsView == null || SaveBackupView == null || SaveView == null || ModsView == null || InstalledModsView == null || FoldersView == null || SixMView == null || AmericasMView == null) return;
        // Avalonia raises Checked before it unchecks the group's other buttons (WPF does it the other way
        // round), so the page that was open would stay visible: uncheck the others first.
        if (sender is RadioButton clicked)
            foreach (var other in new[] { HomeNavButton, ReleaseNotesNavButton, LaunchNavButton, NvidiaNavButton, FoxHoundNavButton, CnfNavButton, VodkaNavButton, SaveNavButton,
                         ModsNavButton, InstalledModsNavButton, FoldersNavButton, SixMNavButton, AmericasMNavButton, SaveBackupNavButton, SessionsNavButton, PortStatusNavButton, RunnersNavButton, SettingsNavButton })
                if (other != clicked) other.IsChecked = false;
        if (sender is RadioButton opened) UnfoldNavSectionOf(opened);   // a page opened from elsewhere shows where it is
        FlushLaunchOptionsSave();   // an edit made just before leaving Settings is saved
        RefreshUpdateBadges();      // a runner installed or updated on the page that was open
        HomeView.IsVisible = HomeNavButton.IsChecked == true;
        if (HomeNavButton.IsChecked == true) { UpdateOneClickState(); UpdateHomePlayTime(); }
        ReleaseNotesView.IsVisible = ReleaseNotesNavButton.IsChecked == true;
        if (ReleaseNotesNavButton.IsChecked == true) LoadReleaseNotes();
        SaveView.IsVisible = SaveNavButton.IsChecked == true;
        if (SaveNavButton.IsChecked == true) { RefreshSavePage(); RefreshVictorySavePage(); RefreshAutoSavePage(); }
        ModsView.IsVisible = ModsNavButton.IsChecked == true;
        if (ModsNavButton.IsChecked == true) { RefreshMfgPanel(); RefreshWsPanel(); }
        InstalledModsView.IsVisible = InstalledModsNavButton.IsChecked == true;
        if (InstalledModsNavButton.IsChecked == true) _ = RefreshInstalledModsPageAsync();
        FoldersView.IsVisible = FoldersNavButton.IsChecked == true;
        if (FoldersNavButton.IsChecked == true)
        {
            RefreshModsPage();
            RefreshVictoryModsPage();
            RefreshRunnerModCards();
        }
        LaunchView.IsVisible = LaunchNavButton.IsChecked == true;
        if (LaunchNavButton.IsChecked == true) _ = RefreshPortwatchLaunchCatalogAsync();
        SixMView.IsVisible = SixMNavButton.IsChecked == true;
        if (SixMNavButton.IsChecked == true) UpdateSixMPage();
        AmericasMView.IsVisible = AmericasMNavButton.IsChecked == true;
        if (AmericasMNavButton.IsChecked == true) UpdateAmericasMPage();
        NvidiaView.IsVisible = NvidiaNavButton.IsChecked == true;
        if (NvidiaNavButton.IsChecked == true) { UpdateNvidiaState(); LoadNvidiaSettings(); }
        if (NvidiaNavButton.IsChecked == true || LaunchNavButton.IsChecked == true) _ = RefreshChecksAsync();
        FoxHoundView.IsVisible = FoxHoundNavButton.IsChecked == true;
        if (FoxHoundNavButton.IsChecked == true) { UpdateFoxHoundState(); LoadFoxSettings(); }
        CnfView.IsVisible = CnfNavButton.IsChecked == true;
        VodkaView.IsVisible = VodkaNavButton.IsChecked == true;
        if (VodkaNavButton.IsChecked == true) UpdateVodkaPage();
        if (CnfNavButton.IsChecked == true || SaveNavButton.IsChecked == true || FoldersNavButton.IsChecked == true) MigrateCnfCommunityInstall();
        if (CnfNavButton.IsChecked == true) ShowCnfRunner();
        if (SaveNavButton.IsChecked == true || FoldersNavButton.IsChecked == true) RefreshCnfPaths();
        if (ModsNavButton.IsChecked == true)
        {
            EnsureModInstallerCards();
            OnModsPageShown();
        }
        SaveBackupView.IsVisible = SaveBackupNavButton.IsChecked == true;
        if (SaveBackupNavButton.IsChecked == true) _ = RefreshSaveBackupPageAsync();
        SessionsView.IsVisible = SessionsNavButton.IsChecked == true;
        if (SessionsNavButton.IsChecked == true) RefreshSessionsPage();
        PortStatusView.IsVisible = PortStatusNavButton.IsChecked == true;
        RunnersView.IsVisible = RunnersNavButton.IsChecked == true;
        SettingsView.IsVisible = SettingsNavButton.IsChecked == true;
        if (Localizer.Translating) LocalizerScreen.ApplyAll();

        if (PortStatusNavButton.IsChecked == true && !_portLoadedOnce)
        {
            _portLoadedOnce = true;
            await LoadPortStatusAsync();
        }

        if (SettingsNavButton.IsChecked == true)
        {
            LoadLaunchOptionsEditor();
            await RefreshStorageAsync();
        }
    }

    // Settings > Launch Options: the runner shown in the editor and its variable rows. Changes save automatically.
    private readonly LaunchOptionsStore _launchStore;
    private RunnerProfile? _launchOptionsRunner;   // the runner whose rows the editor shows
    private RunnerProfile? _launchOptionsTarget;   // set by a card's gear: show this one next
    private readonly System.Collections.ObjectModel.ObservableCollection<EnvVarRow> _envRows = new();
    private bool _loadingLaunchOptions;
    private DispatcherTimer? _launchOptionsSaveTimer;
}
